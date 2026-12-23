using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{
/// <summary>Immutable results of an explicitly selected native ANSI font. Prepare outside gameplay.</summary>
public sealed partial class Sys4PreparedNativeFont
{
    public sealed class Glyph
    {
        private sealed class ImmutableBitmaps939
        {
            internal readonly byte[] Normal,Shifted;
            internal ImmutableBitmaps939(byte[] source)
            {
                Normal=(byte[])source.Clone();Shifted=source.Length==0?Array.Empty<byte>():new byte[source.Length];
                //460820–460840: SAR DL,2 includes mono sign bits and padding.
                for(int n=0;n<Normal.Length;n++)Shifted[n]=unchecked((byte)((sbyte)Normal[n]>>2));
            }
            internal ImmutableBitmaps939(ImmutableBitmaps939 source)
            {Normal=(byte[])source.Normal.Clone();Shifted=(byte[])source.Shifted.Clone();}
        }
        private readonly ImmutableBitmaps939 bitmaps;
        private readonly byte[] metrics;
        private readonly int extentWidth, extentHeight;
        public int Format { get; }
        public bool HasBitmap => bitmaps.Normal.Length != 0;
        public (int Width,int Height) TextExtent => Format == 0 ? (extentWidth,extentHeight) : throw new InvalidOperationException("Native ANSI extent was not prepared for this glyph packet.");
        public int Width => BitConverter.ToInt32(metrics, 0);
        public int Height => BitConverter.ToInt32(metrics, 4);
        public int OriginX => BitConverter.ToInt32(metrics, 8);
        public int OriginY => BitConverter.ToInt32(metrics, 12);
        public int AdvanceX => BitConverter.ToInt16(metrics, 16);
        public int AdvanceY => BitConverter.ToInt16(metrics, 18);
        public int Stride => Format == 0 ? throw new InvalidOperationException("Native GGO0 is metrics only.") : Format == 1 ? checked(((Width + 31) / 32) * 4) : checked((Width + 3) & ~3);
        internal Glyph(int format, byte[] metricBytes, byte[] bitmap, int extentX = 0, int extentY = 0)
        {
            Format = format; metrics = (byte[])metricBytes.Clone(); bitmaps=new ImmutableBitmaps939(bitmap); extentWidth=extentX; extentHeight=extentY;
        }
        public byte[] CopyMetrics() => (byte[])metrics.Clone();
        public byte[] CopyBitmap() => (byte[])bitmaps.Normal.Clone();
        internal byte[] CopyArithmeticShiftBitmap939()=>(byte[])bitmaps.Shifted.Clone();
        internal int BitmapLength939=>bitmaps.Normal.Length;
        internal byte ReadBitmapByte939(int index,bool arithmetic=false)=>(arithmetic?bitmaps.Shifted:bitmaps.Normal)[index];
        private Glyph(Glyph source,bool shareImmutable)
        {
            Format=source.Format;metrics=source.CopyMetrics();bitmaps=shareImmutable?source.bitmaps:new ImmutableBitmaps939(source.bitmaps);
            extentWidth=source.extentWidth;extentHeight=source.extentHeight;
        }
        internal Glyph CloneCaptured935()=>new Glyph(this,false);
        internal Glyph CloneCaptured939()=>new Glyph(this,true);
        internal bool SharesBitmapStorage939(Glyph other)=>ReferenceEquals(bitmaps,other.bitmaps);
        // The only borrowed-array consumer is the existing read-only glyph
        // writer. It mutates its locked destination, never these input bytes.
        internal void Draw939(Sys4PreparedNativeSurfaceWriter writer,int slot,Sys4NativeSurfaceGeometry geometry,Sys4NativeGlyphPacket packet,uint color,bool arithmetic=false)
            =>writer.DrawGlyph(slot,geometry,packet,arithmetic?bitmaps.Shifted:bitmaps.Normal,color);
        internal void DrawToRaster939(Sys4PreparedTargetRaster raster,ulong key,Sys4PreparedTargetRaster.SourceToken token,Sys4NativeGlyphPacket packet,uint color,bool arithmetic=false)
            =>raster.DrawSourceGlyph(key,token,packet,arithmetic?bitmaps.Shifted:bitmaps.Normal,color);
    }

    private readonly byte[] profile, textMetrics;
    private readonly Dictionary<long, Glyph> glyphs;
    public int Ascent => BitConverter.ToInt32(textMetrics, 4);
    public int NativeCallCount { get; }
    public int GlyphCount => glyphs.Count;
    private Sys4PreparedNativeFont(byte[] selected, byte[] metrics, Dictionary<long, Glyph> prepared, int calls)
    { profile = selected; textMetrics = metrics; glyphs = prepared; NativeCallCount = calls; }
    public byte[] CopySelectedLogFont() => (byte[])profile.Clone();
    public byte[] CopyTextMetrics() => (byte[])textMetrics.Clone();

    // No fallback, font creation, GDI query, allocation, or mutation on the active draw route.
    public Glyph GetGlyph(uint packedAnsiCharacter, int format)
    {
        if (!glyphs.TryGetValue(Key(packedAnsiCharacter, format), out var glyph))
            throw new InvalidOperationException("Native selected font/glyph was not prepared.");
        return glyph;
    }
    internal bool HasGlyph953(uint character, int format) => glyphs.ContainsKey(Key(character, format));
    private static long Key(uint character, int format) => ((long)character << 32) | (uint)format;

    public static int SelectFormat(int native548, int native35584) => native548 == 0 ? 1 : native35584 == 1 ? 6 : 5;

    /// <summary>Exact selected LOGFONTA packet, packed GetGlyphOutlineA character words, formats0(metrics/extent)/1/5/6.</summary>
    public static Sys4PreparedNativeFont Prepare(byte[] selectedLogFont, uint[] packedAnsiCharacters, int[] formats)
    {
        ValidateQuery936(selectedLogFont,packedAnsiCharacters,formats);
        var facts = Sys4GdiFontFacts953.Current;
        if (facts != null) return PrepareFromFacts953(facts, selectedLogFont, packedAnsiCharacters, formats);
        var profile = (byte[])selectedLogFont.Clone();
        var prepared = new Dictionary<long, Glyph>();
        var metric = new byte[56];
        var calls = 0;
        // Original executable has no DPI opt-in. Preserve its GDI contract without changing Unity/window DPI.
        var previousDpi = SetThreadDpiAwarenessContext(new IntPtr(-1)); calls++;
        if(previousDpi==IntPtr.Zero)throw new InvalidOperationException("Native DPI-unaware GDI preparation context unavailable.");
        IntPtr dc=IntPtr.Zero,font = IntPtr.Zero, previous = IntPtr.Zero;
        try
        {
            dc = CreateICA("DISPLAY", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero); calls++;
            if (dc == IntPtr.Zero) throw new InvalidOperationException("Native DISPLAY information DC creation failed.");
            font = CreateFontIndirectA(Sys4GdiFontRequest953.Separate(profile)); calls++;
            if (font == IntPtr.Zero) throw new InvalidOperationException("Native selected ANSI font creation failed.");
            previous = SelectObject(dc, font); calls++;
            if (previous == IntPtr.Zero || previous == new IntPtr(-1))
                throw new InvalidOperationException("Native selected ANSI font binding failed.");
            calls++;
            if (!GetTextMetricsA(dc, metric)) throw new InvalidOperationException("Native ANSI font metrics failed.");
            var matrix = new Matrix { M11 = 0x10000, M22 = 0x10000 };
            foreach (var character in packedAnsiCharacters)
            foreach (var format in formats)
            {
                var key = Key(character, format);
                if (prepared.ContainsKey(key)) continue;
                var gm = new byte[20];
                calls++;
                var length = GetGlyphOutlineA(dc, character, (uint)format, gm, 0, null, ref matrix);
                if (length == uint.MaxValue || (format != 0 && length > 16 * 1024 * 1024))
                    throw new InvalidOperationException("Native ANSI glyph query failed or exceeded preparation bound.");
                var bitmap = format == 0 ? Array.Empty<byte>() : new byte[length];
                if (length != 0 && format != 0)
                {
                    calls++;
                    var actual = GetGlyphOutlineA(dc, character, (uint)format, gm, length, bitmap, ref matrix);
                    if (actual != length) throw new InvalidOperationException("Native ANSI glyph bitmap query changed size.");
                }
                var extentX=0;var extentY=0;
                if(format==0)
                {
                    // Native404DA0 initializes the trailing two bytes to zero, then measures strlen bytes.
                    var ansi=new byte[3];var characterLength=character<256?1:2;
                    ansi[0]=(byte)(characterLength==1?character:character>>8);if(characterLength==2)ansi[1]=(byte)character;
                    var extent=new byte[8];calls++;
                    if(!GetTextExtentPoint32A(dc,ansi,ansi[1]==0?1:2,extent))throw new InvalidOperationException("Native ANSI text extent query failed.");
                    extentX=BitConverter.ToInt32(extent,0);extentY=BitConverter.ToInt32(extent,4);
                }
                var glyph = new Glyph(format, gm, bitmap, extentX, extentY);
                if (glyph.Width < 0 || glyph.Height < 0 || (bitmap.Length != 0 && checked((long)glyph.Stride * glyph.Height) > bitmap.Length))
                    throw new InvalidOperationException("Native ANSI glyph packet dimensions exceed bitmap.");
                prepared.Add(key, glyph);
            }
        }
        finally
        {
            if (previous != IntPtr.Zero && previous != new IntPtr(-1)) { SelectObject(dc, previous); calls++; }
            if (font != IntPtr.Zero) { DeleteObject(font); calls++; }
            if(dc!=IntPtr.Zero){DeleteDC(dc); calls++;}
            calls++;
            if(SetThreadDpiAwarenessContext(previousDpi)==IntPtr.Zero)throw new InvalidOperationException("Native GDI preparation could not restore caller DPI context.");
        }
        return new Sys4PreparedNativeFont(profile, metric, prepared, calls);
    }

    // 953: the same packet from the preparation scope's GDI answers. NativeCallCount stays the length of
    // the native sequence above that produces this packet, so prepared packets are identical either way.
    private static Sys4PreparedNativeFont PrepareFromFacts953(Sys4GdiFontFacts953 facts, byte[] selectedLogFont, uint[] packedAnsiCharacters, int[] formats)
    {
        var font = facts.Get(selectedLogFont); var prepared = new Dictionary<long, Glyph>(); var calls = FactOpenCalls953;
        foreach (var character in packedAnsiCharacters)
        foreach (var format in formats)
        {
            var key = Key(character, format);
            if (!prepared.ContainsKey(key)) prepared.Add(key, FactGlyph953(facts, font, character, format, ref calls));
        }
        return new Sys4PreparedNativeFont(font.Raw, font.Metrics, prepared, calls);
    }
    // DPI, CreateIC, CreateFontIndirect, SelectObject, GetTextMetrics; then SelectObject, DeleteObject, DeleteDC, DPI.
    internal const int FactOpenCalls953 = 9;
    internal static Glyph FactGlyph953(Sys4GdiFontFacts953 facts, Sys4GdiFontFacts953.Font font, uint character, int format, ref int calls)
    {
        calls++; var outline = facts.Query(font, character, format, format == 0);
        if (outline.Length == uint.MaxValue) throw new InvalidOperationException("Native ANSI glyph query failed or exceeded preparation bound.");
        if (format == 0 || outline.Length != 0) calls++; // text extent, or the bitmap query
        var glyph = outline.Glyph;
        if (glyph == null)
        {
            glyph = new Glyph(format, outline.Gm, outline.Bitmap, outline.ExtentX, outline.ExtentY);
            if (glyph.Width < 0 || glyph.Height < 0 || (outline.Bitmap.Length != 0 && checked((long)glyph.Stride * glyph.Height) > outline.Bitmap.Length))
                throw new InvalidOperationException("Native ANSI glyph packet dimensions exceed bitmap.");
            outline.Glyph = glyph;
        }
        return glyph;
    }

    private static void ValidateQuery936(byte[] selectedLogFont,uint[] packedAnsiCharacters,int[] formats)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) throw new PlatformNotSupportedException();
        if (selectedLogFont == null || selectedLogFont.Length != 60 || Array.IndexOf(selectedLogFont, (byte)0, 28, 32) < 0)
            throw new ArgumentException("Native LOGFONTA requires 60 bytes and a terminated 32-byte face.");
        if (packedAnsiCharacters == null || formats == null || packedAnsiCharacters.Length == 0 || formats.Length == 0)
            throw new ArgumentException("Explicit native glyph preparation set required.");
        foreach (var character in packedAnsiCharacters)
            if (character == 0 || character > 65535) throw new ArgumentOutOfRangeException(nameof(packedAnsiCharacters));
        foreach (var format in formats)
            if (format != 0 && format != 1 && format != 5 && format != 6) throw new ArgumentOutOfRangeException(nameof(formats));
        if(Array.IndexOf(formats,0)>=0)
            foreach(var character in packedAnsiCharacters)
                if(character<0x20||character==0x7f)throw new NotSupportedException("Native configured control-character extents require deterministic captured GDI policy.");
    }

    /// <summary>GetTextExtentPoint32A of an exact single-byte ANSI string on the selected LOGFONTA (4590D0 whole-reading extent);
    /// same DPI-unaware DISPLAY information DC as <see cref="Prepare"/>. Preparation only.</summary>
    public static (int Width, int Height) MeasureAnsi(byte[] selectedLogFont, byte[] ansi)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) throw new PlatformNotSupportedException();
        if (selectedLogFont == null || selectedLogFont.Length != 60 || Array.IndexOf(selectedLogFont, (byte)0, 28, 32) < 0)
            throw new ArgumentException("Native LOGFONTA requires 60 bytes and a terminated 32-byte face.");
        if (ansi == null || ansi.Length == 0 || Array.IndexOf(ansi, (byte)0) >= 0) throw new ArgumentException("Explicit nonempty NUL-free ANSI string required.");
        var previousDpi = SetThreadDpiAwarenessContext(new IntPtr(-1));
        if (previousDpi == IntPtr.Zero) throw new InvalidOperationException("Native DPI-unaware GDI preparation context unavailable.");
        IntPtr dc = IntPtr.Zero, font = IntPtr.Zero, previous = IntPtr.Zero;
        try
        {
            dc = CreateICA("DISPLAY", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            if (dc == IntPtr.Zero) throw new InvalidOperationException("Native DISPLAY information DC creation failed.");
            font = CreateFontIndirectA(Sys4GdiFontRequest953.Separate(selectedLogFont));
            if (font == IntPtr.Zero) throw new InvalidOperationException("Native selected ANSI font creation failed.");
            previous = SelectObject(dc, font);
            if (previous == IntPtr.Zero || previous == new IntPtr(-1)) throw new InvalidOperationException("Native selected ANSI font binding failed.");
            var extent = new byte[8];
            if (!GetTextExtentPoint32A(dc, ansi, ansi.Length, extent)) throw new InvalidOperationException("Native ANSI string extent query failed.");
            return (BitConverter.ToInt32(extent, 0), BitConverter.ToInt32(extent, 4));
        }
        finally
        {
            if (previous != IntPtr.Zero && previous != new IntPtr(-1)) SelectObject(dc, previous);
            if (font != IntPtr.Zero) DeleteObject(font);
            if (dc != IntPtr.Zero) DeleteDC(dc);
            if (SetThreadDpiAwarenessContext(previousDpi) == IntPtr.Zero) throw new InvalidOperationException("Native GDI preparation could not restore caller DPI context.");
        }
    }

    [StructLayout(LayoutKind.Sequential)] private struct Matrix { public int M11, M12, M21, M22; }
    [DllImport("user32.dll", ExactSpelling = true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll", ExactSpelling = true, CharSet = CharSet.Ansi)]
    private static extern IntPtr CreateICA(string driver, IntPtr device, IntPtr output, IntPtr initData);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern IntPtr CreateFontIndirectA(byte[] logFont);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern IntPtr SelectObject(IntPtr dc, IntPtr value);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern bool DeleteObject(IntPtr value);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern bool GetTextMetricsA(IntPtr dc, [Out] byte[] metric);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern bool GetTextExtentPoint32A(IntPtr dc, byte[] text, int length, [Out] byte[] size);
    [DllImport("gdi32.dll", ExactSpelling = true)] private static extern uint GetGlyphOutlineA(IntPtr dc, uint character,
        uint format, [Out] byte[] metric, uint size, [Out] byte[] bitmap, ref Matrix matrix);
}
}
