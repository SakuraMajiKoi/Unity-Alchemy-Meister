#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Legacy
{

// Accepted legacy presentation renderer. Native259 proves selected ANSI LOGFONTA,
// DISPLAY information DC, exact signed widths/weights and possible per-character
// aspect font substitution. Its Unicode defaults and64/alpha-over arithmetic
// remain legacy behavior; native prepared font/glyph path is separate.
internal static class Sys4GlyphRasterizer
{
    internal static (int Left,int Top,int Right,int Bottom) LastDrawBounds { get; private set; }
    internal static int CacheMissCount { get; private set; }
    private sealed class BlendProducts
    {
        internal readonly int[] Red=new int[256],Green=new int[256],Blue=new int[256];
    }
    // Presentation cache budget: 64 * three 256-entry product arrays (192KiB).
    // Eviction changes cost only; every color still uses the same integer kernel.
    private const int BlendColorCacheCapacity=64;
    private static readonly Dictionary<uint,BlendProducts> BlendColors=new();
    private static readonly int[] CoverageAlpha=CreateCoverageAlpha();
    private static int[] CreateCoverageAlpha()
    {
        var values=new int[256];
        for(var coverage=0;coverage<values.Length;coverage++)values[coverage]=Math.Min(255,coverage*255/64);
        return values;
    }
    private static BlendProducts ColorProducts(uint color)
    {
        color&=0xffffff;
        if(BlendColors.TryGetValue(color,out var cached))return cached;
        if(BlendColors.Count>=BlendColorCacheCapacity)BlendColors.Clear();
        var products=new BlendProducts();
        for(var coverage=0;coverage<CoverageAlpha.Length;coverage++)
        {
            var alpha=CoverageAlpha[coverage];
            products.Red[coverage]=(int)(color&255)*alpha;
            products.Green[coverage]=(int)((color>>8)&255)*alpha;
            products.Blue[coverage]=(int)((color>>16)&255)*alpha;
        }
        BlendColors.Add(color,products);return products;
    }
    private const uint GgoGray8Bitmap = 6;
    private const uint ShiftJisCharset = 128;
    private const uint OutDefaultPrecision = 0;
    private const uint ClipDefaultPrecision = 0;
    private const uint AntialiasedQuality = 4;
    private const uint DefaultPitch = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct Fixed
    {
        public short Fract;
        public short Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Mat2
    {
        public Fixed E11;
        public Fixed E12;
        public Fixed E21;
        public Fixed E22;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct GlyphMetrics
    {
        public uint BlackBoxX;
        public uint BlackBoxY;
        public Point GlyphOrigin;
        public short CellIncX;
        public short CellIncY;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private struct TextMetric
    {
        public int Height;
        public int Ascent;
        public int Descent;
        public int InternalLeading;
        public int ExternalLeading;
        public int AveCharWidth;
        public int MaxCharWidth;
        public int Weight;
        public int Overhang;
        public int DigitizedAspectX;
        public int DigitizedAspectY;
        public char FirstChar;
        public char LastChar;
        public char DefaultChar;
        public char BreakChar;
        public byte Italic;
        public byte Underlined;
        public byte StruckOut;
        public byte PitchAndFamily;
        public byte CharSet;
    }

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr handle);

    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr handle);

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFontW(int height, int width, int escapement, int orientation,
        int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outputPrecision,
        uint clipPrecision, uint quality, uint pitchAndFamily, string faceName);

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetTextMetricsW(IntPtr hdc, out TextMetric metric);

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetGlyphOutlineW(IntPtr hdc, uint character, uint format,
        out GlyphMetrics metrics, uint bufferSize, byte[]? buffer, ref Mat2 matrix);

    private sealed class FontGlyphs
    {
        internal int Ascent;
        internal readonly Dictionary<char,(GlyphMetrics Metrics,byte[] Bitmap)> Glyphs=new();
    }
    // Immutable GDI results, keyed by every selected font parameter. Native
    // handles remain draw-local and are always restored/deleted in finally.
    private static readonly Dictionary<(string Face,int Size,int Weight),FontGlyphs> GlyphCache=new();

    internal static void PrepareCode()
    {
        _=CoverageAlpha.Length; // Own pure cache initialization; no glyph/GDI call.
        Kamidori.Runtime.BattleCodePreparation.PreparePresentation(typeof(Sys4GlyphRasterizer));
    }

    internal static void PrepareGlyphs(string text,string face,int size,int weight)
    {
        // Zero-sized owned canvas performs no pixel writes or presentation.
        // Draw's identical GDI font/metric/bitmap path fills only immutable caches.
        Draw(Array.Empty<Color32>(),0,0,new Sys4TextDrawCommand(0,0,0,text,false,0,0,0,
            size,face,0,0,0,0,weight,0));
    }

    public static bool Draw(Color32[] pixels, int width, int height, Sys4TextDrawCommand command)
    {
        LastDrawBounds=(width,height,0,0);
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || string.IsNullOrEmpty(command.Text) ||
            command.FontSize == 0 || string.IsNullOrWhiteSpace(command.FontFace))
            return false;

        var fontKey=(command.FontFace,Math.Abs(command.FontSize),command.FontWeight>0?command.FontWeight:400);
        if(GlyphCache.TryGetValue(fontKey,out var cached))
        {
            var complete=true;
            foreach(var character in command.Text)
                if(!cached.Glyphs.ContainsKey(character)){complete=false;break;}
            if(complete)
            {
                var cursor=command.X;
                foreach(var character in command.Text)
                {
                    var glyph=cached.Glyphs[character];
                    if(glyph.Bitmap.Length!=0)BlendDecoratedGlyph(pixels,width,height,cursor,command.Y,
                        cached.Ascent,glyph.Metrics,glyph.Bitmap,command);
                    cursor+=glyph.Metrics.CellIncX;
                }
                return true;
            }
        }
        CacheMissCount++;
        var dc = CreateCompatibleDC(IntPtr.Zero);
        if (dc == IntPtr.Zero)
            return false;
        var font = CreateFontW(-Math.Abs(command.FontSize), 0, 0, 0,
            command.FontWeight > 0 ? command.FontWeight : 400, 0, 0, 0, ShiftJisCharset,
            OutDefaultPrecision, ClipDefaultPrecision, AntialiasedQuality, DefaultPitch,
            command.FontFace);
        if (font == IntPtr.Zero)
        {
            DeleteDC(dc);
            return false;
        }

        var previous = SelectObject(dc, font);
        try
        {
            if (!GetTextMetricsW(dc, out var textMetric))
                return false;
            if(cached==null){cached=new FontGlyphs{Ascent=textMetric.Ascent};GlyphCache.Add(fontKey,cached);}
            var matrix = new Mat2
            {
                E11 = new Fixed { Value = 1 },
                E22 = new Fixed { Value = 1 }
            };
            var cursorX = command.X;
            foreach (var character in command.Text)
            {
                if(cached.Glyphs.TryGetValue(character,out var glyph))
                {
                    if(glyph.Bitmap.Length!=0)BlendDecoratedGlyph(pixels,width,height,cursorX,command.Y,
                        cached.Ascent,glyph.Metrics,glyph.Bitmap,command);
                    cursorX+=glyph.Metrics.CellIncX;continue;
                }
                var required = GetGlyphOutlineW(dc, character, GgoGray8Bitmap, out var metrics,
                    0, null, ref matrix);
                if (required == uint.MaxValue)
                    continue;
                if (required != 0)
                {
                    var bitmap = new byte[required];
                    if (GetGlyphOutlineW(dc, character, GgoGray8Bitmap, out metrics,
                            required, bitmap, ref matrix) != uint.MaxValue)
                    {
                        cached.Glyphs.Add(character,(metrics,bitmap));
                        BlendDecoratedGlyph(pixels, width, height, cursorX, command.Y,
                            textMetric.Ascent, metrics, bitmap, command);
                    }
                }
                else cached.Glyphs.Add(character,(metrics,Array.Empty<byte>()));
                cursorX += metrics.CellIncX;
            }
            return true;
        }
        finally
        {
            if (previous != IntPtr.Zero)
                SelectObject(dc, previous);
            DeleteObject(font);
            DeleteDC(dc);
        }
    }

    private static void BlendDecoratedGlyph(Color32[] destination, int width, int height,
        int originX, int originY, int ascent, GlyphMetrics metrics, byte[] bitmap,
        Sys4TextDrawCommand command)
    {
        // Native 0x00460250 draws field +0x554 before +0x550. Effect 1 applies the
        // exact +0x568/+0x56C displacement once. Effect 3 rotates those two radii
        // around the glyph, integer-converts each point, then draws the primary glyph.
        // CONFIG2 supplies (0,0)/effect 1 for None and (1,1)/effect 3 otherwise.
        if (command.NativeField55C == 1)
        {
            BlendGlyph(destination, width, height, originX + command.LayoutFirst,
                originY + command.LayoutSecond, ascent, metrics, bitmap,
                command.SecondaryColorBgr);
        }
        else if (command.NativeField55C == 3)
        {
            DrawEllipticEffect(destination, width, height, originX, originY, ascent,
                metrics, bitmap, command.SecondaryColorBgr,
                command.LayoutFirst, command.LayoutSecond);
        }

        BlendGlyph(destination, width, height, originX, originY, ascent, metrics, bitmap,
            command.PrimaryColorBgr);
    }

    private static void DrawEllipticEffect(Color32[] destination, int width, int height,
        int originX, int originY, int ascent, GlyphMetrics metrics, byte[] bitmap,
        uint colorBgr, int radiusX, int radiusY)
    {
        if (radiusX == 0 && radiusY == 0)
        {
            BlendGlyph(destination, width, height, originX, originY, ascent, metrics,
                bitmap, colorBgr);
            return;
        }

        // 0x00460250 uses degrees [0,360), step 360/(sqrt(rx+ry)*8), and
        // 0x0045DEC0 converts sin/cos offsets by adding/subtracting 0.5 before
        // integer conversion. Constants are native memory at 0x57D2B4/B8/C0.
        var radiusSum = radiusX + radiusY;
        if (radiusSum <= 0)
            return;
        var step = 360.0 / (Math.Sqrt(radiusSum) * 8.0);
        for (var angleDegrees = 0.0; angleDegrees < 360.0; angleDegrees += step)
        {
            var angle = angleDegrees * Math.PI / 180.0;
            var x = (int)Math.Round(Math.Sin(angle) * radiusX,
                MidpointRounding.AwayFromZero);
            var y = (int)Math.Round(Math.Cos(angle) * radiusY,
                MidpointRounding.AwayFromZero);
            BlendGlyph(destination, width, height, originX + x, originY + y, ascent,
                metrics, bitmap, colorBgr);
        }
    }

    public static int MeasureAdvance(string text, int fontSize, string fontFace, int fontWeight)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || string.IsNullOrEmpty(text) ||
            fontSize == 0 || string.IsNullOrWhiteSpace(fontFace))
            return 0;
        var dc = CreateCompatibleDC(IntPtr.Zero);
        if (dc == IntPtr.Zero)
            return 0;
        var font = CreateFontW(-Math.Abs(fontSize), 0, 0, 0, fontWeight > 0 ? fontWeight : 400,
            0, 0, 0, ShiftJisCharset, OutDefaultPrecision, ClipDefaultPrecision,
            AntialiasedQuality, DefaultPitch, fontFace);
        if (font == IntPtr.Zero)
        {
            DeleteDC(dc);
            return 0;
        }
        var previous = SelectObject(dc, font);
        try
        {
            var matrix = new Mat2 { E11 = new Fixed { Value = 1 }, E22 = new Fixed { Value = 1 } };
            var advance = 0;
            foreach (var character in text)
            {
                GetGlyphOutlineW(dc, character, GgoGray8Bitmap, out var metrics, 0, null, ref matrix);
                advance += metrics.CellIncX;
            }
            return advance;
        }
        finally
        {
            if (previous != IntPtr.Zero)
                SelectObject(dc, previous);
            DeleteObject(font);
            DeleteDC(dc);
        }
    }

    private static void BlendGlyph(Color32[] destination, int width, int height, int originX,
        int originY, int ascent, GlyphMetrics metrics, byte[] bitmap, uint colorBgr)
    {
        var glyphWidth = checked((int)metrics.BlackBoxX);
        var glyphHeight = checked((int)metrics.BlackBoxY);
        var stride = (glyphWidth + 3) & ~3;
        var left = originX + metrics.GlyphOrigin.X;
        var top = originY + ascent - metrics.GlyphOrigin.Y;
        var clippedLeft=Math.Max(0,left);var clippedTop=Math.Max(0,top);
        var clippedRight=Math.Min(width,left+glyphWidth);var clippedBottom=Math.Min(height,top+glyphHeight);
        if(clippedLeft<clippedRight&&clippedTop<clippedBottom)
        {
            var bounds=LastDrawBounds;
            LastDrawBounds=(Math.Min(bounds.Left,clippedLeft),Math.Min(bounds.Top,clippedTop),
                Math.Max(bounds.Right,clippedRight),Math.Max(bounds.Bottom,clippedBottom));
        }
        var products=ColorProducts(colorBgr);
        for (var row = 0; row < glyphHeight; row++)
        for (var column = 0; column < glyphWidth; column++)
        {
            var x = left + column;
            var y = top + row;
            if ((uint)x >= width || (uint)y >= height)
                continue;
            var coverage = bitmap[row * stride + column];
            if (coverage == 0)
                continue;
            var index = (height - y - 1) * width + x;
            destination[index]=BlendPixel(destination[index],coverage,products);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Color32 BlendPixel(Color32 existing,byte coverage,BlendProducts products)
    {
        var alpha=CoverageAlpha[coverage];var inverse=255-alpha;
        return new Color32((byte)((products.Red[coverage]+existing.r*inverse)/255),
            (byte)((products.Green[coverage]+existing.g*inverse)/255),
            (byte)((products.Blue[coverage]+existing.b*inverse)/255),
            (byte)Math.Min(255,alpha+existing.a*inverse/255));
    }
    internal static int VerifyBlendProductsForTest()
    {
        var checks=0;
        foreach(var color in new[]{0u,0xffffffu,0x334477u,0x123456u,uint.MaxValue,0xab987654u})
        for(var coverage=0;coverage<256;coverage++)
        for(var value=0;value<256;value++)
        {
            var existing=new Color32((byte)value,(byte)(255-value),(byte)(value^128),(byte)value);
            var alpha=Math.Min(255,coverage*255/64);var inverse=255-alpha;
            var expected=new Color32((byte)(((color&255)*alpha+existing.r*inverse)/255),
                (byte)((((color>>8)&255)*alpha+existing.g*inverse)/255),
                (byte)((((color>>16)&255)*alpha+existing.b*inverse)/255),
                (byte)Math.Min(255,alpha+existing.a*inverse/255));
            var actual=BlendPixel(existing,(byte)coverage,ColorProducts(color));
            if(!actual.Equals(expected))throw new InvalidOperationException("Glyph product lookup changes blend rounding/alpha.");
            checks++;
        }
        return checks;
    }
}
}
