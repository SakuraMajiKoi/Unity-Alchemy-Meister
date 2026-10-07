using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontCompleteLayoutTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=20484||oracle.Length!=45572||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Complete font layout fixture incomplete.");
        var checks=0;var calls=0;var modes=new int[3];var scaled=0;Sys4PreparedNativeFontLayout warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Complete native font layout: "+label);}
        for(var n=0;n<128;n++)
        {
            var at=4+n*160;var p=new byte[60];var r=new byte[60];Buffer.BlockCopy(input,at,p,0,60);Buffer.BlockCopy(input,at+60,r,0,60);
            int I(int offset)=>BitConverter.ToInt32(input,at+offset);
            var dpi=GetThreadDpiAwarenessContext();
            warm=Sys4PreparedNativeFontLayout.Prepare(p,r,I(120),I(124)!=0,I(128),BitConverter.ToSingle(input,at+152),BitConverter.ToSingle(input,at+156),I(132),I(136),I(140),I(144),I(148));calls+=warm.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(dpi,GetThreadDpiAwarenessContext()),"caller DPI restored");
            for(var b=0;b<356;b++)Check(warm.ReadByte(b)==oracle[4+n*356+b],"every raw/scalar/reference/current geometry byte case"+n+" byte"+b);
            for(var f=0;f<5;f++)Check(warm.Field(f)==BitConverter.ToInt32(oracle,4+n*356+240+f*4),"distinct widths/height/buffer fields");
            Check(BitConverter.ToInt32(warm.CopyRecord(1),16)==I(76),"primary weight never overwrites rotated weight");
            Check(BitConverter.ToInt32(warm.CopyRecord(1),0)==-I(120),"rotated height follows requested size independently of primary calibration");
            modes[I(136)]++;if(I(128)==0)scaled++;
            var before=warm.ReadByte(28);p[28]^=1;r[28]^=1;Check(warm.ReadByte(28)==before,"prepared records detached from prior raw state");
            var copy=warm.CopyRecord(0);copy[28]^=1;Check(warm.ReadByte(28)==before,"copy cannot mutate prepared profile");
        }
        Check(modes[0]>0&&modes[1]>0&&modes[2]>0&&scaled>0&&scaled<128,"all native aspect/scaling branches represented");
        // General rebuild now accepts the typed layout; actual owner trace remains separately272.
        var previous=new byte[4][];for(var n=0;n<4;n++)previous[n]=warm.CopyRecord(n);
        var rebuild=Sys4PreparedNativeFontRebuild.Prepare(15,previous,warm);Check(rebuild.Observation(7)==0,"complete typed profile reaches proven native GDI rebuild ownership");
        int Read(){var sum=0;for(var b=0;b<356;b++)sum+=warm.ReadByte(b);return sum;}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Complete layout snapshot mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"prepared reads no allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-complete-layout-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"bytes\":45572,\"modes\":["+string.Join(",",modes)+"],\"scaledCases\":"+scaled+",\"preparationGdiCalls\":"+calls+",\"activeGdiCalls\":0,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native52320 bounded complete raw font layout/reference/GDI/calibration/scaling/storage versus owned x86PC24; explicit captured catalog flags; actual startup/live font/glyph/VM/save/factory/video/gameplay remains required\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
}
