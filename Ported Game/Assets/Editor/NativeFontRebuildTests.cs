using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontRebuildTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=46468||oracle.Length!=42628||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native font rebuild oracle incomplete.");
        var checks=0;var nativeCalls=0;Sys4PreparedNativeFontRebuild warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native font rebuild: "+label);}
        for(var n=0;n<96;n++)
        {
            var at=4+n*484;var flags=BitConverter.ToUInt32(input,at);var previous=new byte[4][];var next=new byte[4][];
            for(var r=0;r<4;r++){previous[r]=new byte[60];next[r]=new byte[60];Buffer.BlockCopy(input,at+4+r*60,previous[r],0,60);Buffer.BlockCopy(input,at+244+r*60,next[r],0,60);}
            var layout=Sys4PreparedNativeMode0FontLayout.Prepare(next[0],next[1],24+n/16,false,0,1,1,0,0,Sys4NativeWindowPrecision.Single24);
            for(var r=0;r<4;r++)Check(layout.CopyRecord(r).AsSpan().SequenceEqual(next[r]),"owned fixture uses verified271 next records");
            var precedingDpi=GetThreadDpiAwarenessContext();
            warm=Sys4PreparedNativeFontRebuild.Prepare(flags,previous,layout);nativeCalls+=warm.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(precedingDpi,GetThreadDpiAwarenessContext()),"font preparation restores caller thread DPI context");
            for(var b=0;b<444;b++)Check(warm.ReadByte(b)==oracle[4+n*444+b],"exact selected metrics/reference geometry/retirement byte case"+n+" byte"+b);
            var expectedOwner=(flags&2)!=0?0:(flags&4)!=0?1:0;
            Check(warm.Observation(4)==expectedOwner,"rotated query retains actual preceding selected owner");
            Check(warm.CopyMetric(3).AsSpan().SequenceEqual(warm.CopyMetric(expectedOwner)),"rotated metric bytes are selected stock/old-primary bytes, not newly created rotated");
            Check(warm.Observation(3)==0&&warm.Observation(5)==0,"old/null/deleted rotated selection and failed restore return NULL");
            Check(warm.Observation(7)==0,"final current selection publishes original stock444 owner");
            var before=warm.ReadByte(0);previous[0][0]^=1;var copy=warm.CopyMetric(0);copy[0]^=1;Check(warm.ReadByte(0)==before,"prepared GDI packet immutable/detached");
        }
        int Read(){var sum=0;for(var b=0;b<444;b++)sum=unchecked(sum+warm.ReadByte(b));return sum;}
        var total=Read();for(var n=0;n<100;n++)Read();var calls=warm.NativeCallCount;var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=total||warm.NativeCallCount!=calls)throw new InvalidOperationException("Native prepared GDI packet changed or queried.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"active immutable metrics have no GDI/allocation");
        File.WriteAllText(Path.Combine(output,"native-font-rebuild-tests.json"),"{\"status\":\"PASS\",\"cases\":96,\"checks\":"+checks+",\"bytes\":42628,\"preparationGdiCalls\":"+nativeCalls+",\"activeGdiCalls\":0,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Exact bounded44FE00/52320 selected-font ownership/retirement/GDI preparation versus two owned x86 repeats; no active font-command integration/bootstrap/catalog/aspect/save/factory/video/gameplay acceptance\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr first,IntPtr second);
}
