using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeDirectGlyphTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=14852||oracle.Length<13828||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Direct native glyph oracle incomplete.");
        var checks=0;var at=4;var calls=0;var calibrated=0;var modes=new int[3];var formats=new int[3];Sys4PreparedNativeDirectGlyph warm=null;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native direct glyph: "+label);}
        for(var n=0;n<128;n++)
        {
            var start=4+n*116;var p=new byte[60];var reference=new byte[20];Buffer.BlockCopy(input,start,p,0,60);Buffer.BlockCopy(input,start+96,reference,0,20);
            int I(int offset)=>BitConverter.ToInt32(input,start+offset);
            var dpi=GetThreadDpiAwarenessContext();
            warm=Sys4PreparedNativeDirectGlyph.Prepare(p,I(60),I(64),I(68),I(72),I(76),unchecked((uint)I(80)),I(84),unchecked((uint)I(88)),I(92),reference);calls+=warm.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(dpi,GetThreadDpiAwarenessContext()),"caller DPI restored");
            for(var b=0;b<80;b++)Check(warm.ReadByte(b)==oracle[at+b],"selected raw and current31424 byte case"+n);
            at+=80;var metrics=warm.Glyph.CopyMetrics();for(var b=0;b<20;b++)Check(metrics[b]==oracle[at++],"native GGO metric byte");
            Check((warm.Calibrated?1:0)==BitConverter.ToInt32(oracle,at),"51B70 ownership branch");at+=4;var length=BitConverter.ToInt32(oracle,at);at+=4;
            Check(warm.Glyph.BitmapLength939==length,"exact native bitmap length");
            for(var b=0;b<length;b++)Check(warm.Glyph.ReadBitmapByte939(b)==oracle[at++],"exact native glyph bitmap");
            for(var b=0;b<length;b++)Check(warm.Glyph.ReadBitmapByte939(b,true)==oracle[at++],"exact signed-SAR repeated bitmap");
            Check(warm.Calibrated==(I(84)==0&&I(64)!=0&&I(88)<256),"only enabled ASCII nonzero aspect calibrates");
            if(!warm.Calibrated)for(var b=0;b<60;b++)Check(warm.ReadByte(b)==p[b],"unadjusted primary for fullwidth/mode0/disabled calibration");
            if(warm.Calibrated)calibrated++;modes[I(64)]++;formats[I(92)==1?0:I(92)==5?1:2]++;
            var selectedFirst=warm.ReadByte(28);var referenceFirst=warm.ReadByte(60);p[28]^=1;reference[0]^=1;
            Check(warm.ReadByte(28)==selectedFirst&&warm.ReadByte(60)==referenceFirst,"input buffers detached");
            var copy=warm.CopySelectedRecord();copy[28]^=1;var geometry=warm.CopyCurrentReference();geometry[0]^=1;
            Check(warm.ReadByte(28)==selectedFirst&&warm.ReadByte(60)==referenceFirst,"copied records detached");
        }
        Check(at==oracle.Length&&calibrated>0&&calibrated<128&&Array.IndexOf(modes,0)<0&&Array.IndexOf(formats,0)<0,"all owned bytes/aspect/format branches covered");
        int Read(){var sum=0;for(var b=0;b<80;b++)sum+=warm.ReadByte(b);for(var b=0;b<warm.Glyph.BitmapLength939;b++)sum+=warm.Glyph.ReadBitmapByte939(b)+warm.Glyph.ReadBitmapByte939(b,true);return unchecked(sum+warm.Glyph.AdvanceX);}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var begin=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Direct glyph packet changed.");times[n]=(Stopwatch.GetTimestamp()-begin)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"zero allocation/active GDI warm packet reads");
        File.WriteAllText(Path.Combine(output,"native-direct-glyph-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"calibratedCases\":"+calibrated+",\"modes\":["+string.Join(",",modes)+"],\"formats\":["+string.Join(",",formats)+"],\"preparationGdiCalls\":"+calls+",\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Direct35598=0 uncached/decorated-miss selected GGO packet, not resident cache/VM/save/factory/video/gameplay acceptance\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
}
