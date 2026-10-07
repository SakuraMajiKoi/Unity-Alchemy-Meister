#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using Kamidori.Scripting;

internal static class NativeGlyphRasterTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin")))||input.Length!=4+512*928||oracle.Length!=4+512*768)throw new InvalidOperationException("Native glyph oracle incomplete.");
        var pixels=new byte[768];var bitmap=new byte[96];var checks=0;var comparisons=0;
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Native glyph: "+reason);}
        for(var test=0;test<512;test++)
        {
            var at=4+test*928;int I(int n)=>BitConverter.ToInt32(input,at+n*4);
            Buffer.BlockCopy(input,at+64,bitmap,0,96);Buffer.BlockCopy(input,at+160,pixels,0,768);
            Sys4NativeGlyphRaster.Draw(pixels,16,12,new Sys4NativeSourceRectangle(I(8),I(9),I(10),I(11)),I(2),I(3),I(4),I(5),I(6),I(7),I(0),I(1),bitmap,unchecked((uint)I(12)));
            for(var p=0;p<pixels.Length;p+=4){comparisons++;Check(pixels.AsSpan(p,4).SequenceEqual(oracle.AsSpan(4+test*768+p,4)),"complete native mono/gray4/gray8 source RGBA and clipping");}
        }
        Check(Sys4NativeGlyphRaster.BlendRgba(0x7f332211,0x665544,251)>>24==251,"native alpha is max rather than alpha-over");
        Check(Sys4NativeGlyphRaster.BlendRgba(0x00332211,0x665544,127)==0x7f665544,"transparent destination discards hiddenRGB");
        var bounds=new Sys4NativeSourceRectangle(0,0,16,12);Array.Fill(bitmap,(byte)64);
        void Draw()=>Sys4NativeGlyphRaster.Draw(pixels,16,12,bounds,8,6,0,6,3,8,6,8,bitmap,0x123456);
        for(var n=0;n<100;n++)Draw();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<times.Length;n++){var started=Stopwatch.GetTimestamp();Draw();times[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"warm native glyph kernel has zero allocation and bounded immediate cost");
        var before=(byte[])pixels.Clone();bitmap[0]=65;var invalidCoverage=false;try{Draw();}catch(NotSupportedException){invalidCoverage=true;}Check(invalidCoverage&&pixels.AsSpan().SequenceEqual(before),"invalid GDI bitmap coverage gates before partial writes");
        File.WriteAllText(Path.Combine(output,"native-glyph-raster-tests.json"),"{\"status\":\"PASS\",\"cases\":512,\"checks\":"+checks+",\"pixels\":"+comparisons+",\"allocationBytes\":"+allocation+",\"p95Ms\":"+times[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"scope\":\"Required native32-bit numeric bitmap/metric/bounds/color byte kernel versus x86 and independent oracle; actual font/GDI/B610/text/movie/factory/video/gameplay acceptance separate\"}");
    }
}
