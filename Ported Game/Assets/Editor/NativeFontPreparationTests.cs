#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;

internal static class NativeFontPreparationTests
{
    internal static void Run(string fixture, string output, bool gpu = false)
    {
        var input = File.ReadAllBytes(Path.Combine(fixture, "input.bin"));
        var oracle = File.ReadAllBytes(Path.Combine(fixture, "repeat-0.bin"));
        if (!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture, "repeat-1.bin"))) ||
            input.Length != 4 + 12 * 124 || BitConverter.ToInt32(oracle, 0) != 12)
            throw new InvalidOperationException("Selected ANSI font oracle incomplete.");
        var checks = 0; var cases = 0; var bitmapBytes = 0; var pixels = 0; var rendered = 0;
        void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException("Native font: " + reason); }
        var at = 4; var formats = new[] { 1, 5, 6 }; var characters = new uint[16];
        var seed = new byte[16384]; var actual = new byte[16384]; var expected = new byte[16384]; var other = new byte[16384];
        for (var p = 0; p < 4096; p++)
        { seed[p*4]=(byte)(p*29);seed[p*4+1]=(byte)(p*13);seed[p*4+2]=(byte)(p*7);seed[p*4+3]=(byte)(p%4==0?0:p%4==1?1:p%4==2?127:255); }
        var bounds = new Sys4NativeSourceRectangle(3, 2, 61, 62);
        Sys4PreparedNativeFont? warm = null;
        using (var raster = gpu ? new Sys4PreparedTargetRaster() : null)
        {
            if (raster != null) { raster.PrepareMutableSource(1,64,64,seed);raster.PrepareTarget(10,64,64);raster.PrepareTarget(11,64,64); }
            var draw = new[] { new Sys4PreparedTargetRaster.Draw { Source=1, Width=64, Height=64, M11=1, M22=1, Argb=uint.MaxValue } };
            var referenceDraw = new[] { new Sys4PreparedTargetRaster.Draw { Source=2, Width=64, Height=64, M11=1, M22=1, Argb=uint.MaxValue } };
            for (var f = 0; f < 12; f++)
            {
                var profile = new byte[60]; Buffer.BlockCopy(input,4+f*124,profile,0,60);
                for(var c=0;c<16;c++)characters[c]=BitConverter.ToUInt32(input,4+f*124+60+c*4);
                var font = Sys4PreparedNativeFont.Prepare(profile,characters,formats); warm ??= font;
                Check(font.CopySelectedLogFont().AsSpan().SequenceEqual(profile),"exact60-byte signed font packet retained");
                Check(font.CopyTextMetrics().AsSpan().SequenceEqual(oracle.AsSpan(at,56)),"all ANSI text metrics match owned x86");at+=56;
                Check(font.GlyphCount==48 && font.Ascent>0,"all formats and numeric packed characters prepared");
                profile[0]^=255; Check(!font.CopySelectedLogFont().AsSpan().SequenceEqual(profile),"profile is immutable from caller");
                foreach(var character in characters)foreach(var format in formats)
                {
                    var glyph=font.GetGlyph(character,format);var length=BitConverter.ToInt32(oracle,at+20);
                    Check(glyph.CopyMetrics().AsSpan().SequenceEqual(oracle.AsSpan(at,20)),"all native glyph metrics match x86");at+=24;
                    Check(glyph.CopyBitmap().AsSpan().SequenceEqual(oracle.AsSpan(at,length)),"every GDI bitmap byte including row padding matches x86");bitmapBytes+=length;at+=length;
                    Buffer.BlockCopy(oracle,at,expected,0,expected.Length);at+=expected.Length;
                    Buffer.BlockCopy(seed,0,actual,0,seed.Length);
                    if(glyph.HasBitmap)Sys4NativeGlyphRaster.Draw(actual,64,64,bounds,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,9,48,format,glyph.Stride,glyph.Bitmap,0x2f72ca);
                    for(var p=0;p<4096;p++){pixels++;Check(actual.AsSpan(p*4,4).SequenceEqual(expected.AsSpan(p*4,4)),"complete GDI-produced/native-blended oracle pixels");}
                    if(raster!=null)
                    {
                        var token=raster.PreparedSource(1);raster.BeginSourceWrite(1,token);raster.WriteSourceRgba(1,token,0,0,64,64,seed);
                        var packet=new Sys4NativeGlyphPacket(format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,9,48,bounds);
                        if(glyph.HasBitmap)raster.DrawSourceGlyph(1,token,packet,glyph.Bitmap,0x2f72ca);raster.EndSourceWrite(1,token);raster.ReadSource(1,token,actual);
                        Check(actual.AsSpan().SequenceEqual(expected),"actual locked GPU texture receives exact GDI/native glyph bytes");
                        raster.PrepareSource(2,64,64,0,expected);raster.Clear(10);raster.Clear(11);raster.Render(10,draw);raster.Render(11,referenceDraw);
                        raster.Read(10,actual);raster.Read(11,other);Check(actual.AsSpan().SequenceEqual(other),"complete rendered frame matches separately prepared x86 oracle");rendered++;
                    }
                    cases++;
                }
            }
            Check(at==oracle.Length,"complete oracle consumed");
            var immutableBitmap=warm!.GetGlyph(0x30,6).CopyBitmap();if(immutableBitmap.Length!=0)immutableBitmap[0]^=255;
            Check(!ReferenceEquals(immutableBitmap,warm.GetGlyph(0x30,6).Bitmap),"public bitmap copy cannot mutate prepared glyph");
            var missing=false;try{warm.GetGlyph(0x42,6);}catch(InvalidOperationException){missing=true;}Check(missing,"unprepared glyph gates without GDI fallback");
            Check(Sys4PreparedNativeFont.SelectFormat(0,1)==1&&Sys4PreparedNativeFont.SelectFormat(1,0)==5&&Sys4PreparedNativeFont.SelectFormat(-1,1)==6,"native format flags use exact equality and nonzero branches");
            var fontCalls=warm.NativeCallCount;var uploads=raster?.SourcePreparationCount??0;var tokenWarm=raster?.PreparedSource(1);
            void Frame()
            {
                var g=warm.GetGlyph(0x30,6);
                if(raster==null)return;
                raster.BeginSourceWrite(1,tokenWarm!);raster.WriteSourceRgba(1,tokenWarm!,0,0,64,64,seed);
                raster.DrawSourceGlyph(1,tokenWarm!,new Sys4NativeGlyphPacket(6,g.Stride,g.Width,g.Height,g.OriginX,g.OriginY,9,48,bounds),g.Bitmap,0x2f72ca);
                raster.EndSourceWrite(1,tokenWarm!);raster.Clear(10);raster.Render(10,draw);
            }
            for(var n=0;n<100;n++)Frame();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();Frame();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);
            Check(allocation==0&&fontCalls==warm.NativeCallCount&&(raster?.SourcePreparationCount??0)==uploads&&times[121]<=16.67,"warm lookup/glyph frame preserves cache and16.67ms/zero allocation");
            File.WriteAllText(Path.Combine(output,gpu?"native-font-gpu-tests.json":"native-font-preparation-tests.json"),
                "{\"status\":\"PASS\",\"fonts\":12,\"cases\":"+cases+",\"checks\":"+checks+",\"bitmapBytes\":"+bitmapBytes+",\"pixels\":"+pixels+",\"renderedComparisons\":"+rendered+",\"samples\":128,\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"activeUploadDelta\":0,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Explicit selected ANSI LOGFONTA/metrics/bitmap preparation versus owned x86/Python oracle; GPU when requested. Script font/aspect/substitution/55C/204/205/B610 producer joining/factory/video/gameplay acceptance separate\"}");
        }
    }
}
