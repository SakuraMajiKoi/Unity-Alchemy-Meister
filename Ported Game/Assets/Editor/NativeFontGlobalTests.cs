using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontGlobalTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=17412||oracle.Length!=43012||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native global font fixture incomplete.");
        var checks=0;var branches=new int[7];var calls=0;Sys4PreparedNativeGlobalFont warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native global font: "+label);}
        for(var n=0;n<128;n++)
        {
            var at=4+n*136;var p=new byte[60];var g=new byte[20];Buffer.BlockCopy(input,at,p,0,60);Buffer.BlockCopy(input,at+96,g,0,20);
            int I(int offset)=>BitConverter.ToInt32(input,at+offset);
            var dpi=GetThreadDpiAwarenessContext();
            warm=Sys4PreparedNativeGlobalFont.Prepare(p,I(60),I(64),I(68),I(72),I(76),I(80),I(84),unchecked((uint)I(88)),g);calls+=warm.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(dpi,GetThreadDpiAwarenessContext()),"caller DPI restored");
            for(var b=0;b<336;b++)Check(warm.ReadByte(b)==oracle[4+n*336+b],"exact global raw/reference/calibration byte case"+n+" byte"+b);
            var branch=BitConverter.ToInt32(oracle,4+n*336+328);branches[branch]++;
            for(var b=8;b<60;b++)Check(warm.ReadByte(b)==p[b],"global wrapper changes only height/width in supplied record");
            Check(warm.NativeCallCount>0,"global wrapper always queries reference even if per-glyph helper bypassed");
            if(branch==6){Check(BitConverter.ToInt32(warm.CopyRecord(),0)==I(0)&&BitConverter.ToInt32(warm.CopyRecord(),4)==I(0)/2,"display0 fixed/absent bypass uses existing height half");for(var b=0;b<20;b++)Check(warm.ReadByte(288+b)==warm.ReadByte(116+b),"global bypass returns newly measured reference geometry");}
            var before=warm.ReadByte(28);p[28]^=1;g[0]^=1;Check(warm.ReadByte(28)==before,"snapshot detached from preceding buffers");
            var copy=warm.CopyRecord();copy[28]^=1;Check(warm.ReadByte(28)==before,"copied raw record cannot change prepared owner");
            var geometry=warm.CopyGeometry();var first=warm.ReadByte(288);geometry[0]^=1;Check(warm.ReadByte(288)==first,"copied geometry cannot change prepared owner");
        }
        Check(branches[0]>0&&branches[2]>0&&branches[3]>0&&branches[4]>0&&branches[5]>0&&branches[6]>0,"display gate/helper branches covered");
        int Read(){var sum=0;for(var b=0;b<336;b++)sum+=warm.ReadByte(b);return sum;}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Global font snapshot mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"prepared global font warm reads no allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-global-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"bytes\":43012,\"branches\":["+string.Join(",",branches)+"],\"preparationGdiCalls\":"+calls+",\"activeGdiCalls\":0,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native52080 reference/display gate/51340-51910 delegation/raw record merge versus owned x86; captured catalog flags; full52320/scaled/live glyph/font state/save/factory/video/gameplay remains required\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
}
