using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeQueueProgressTests
{
    internal static void Run(string fixture,string output)
    {
        var clocks=File.ReadAllBytes(Path.Combine(fixture,"input-clocks.bin"));
        var alphas=File.ReadAllBytes(Path.Combine(fixture,"input-alphas.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0/results-0.bin"));
        if(clocks.Length%20!=0||alphas.Length%4!=0||oracle.Length!=(clocks.Length/20+alphas.Length/4)*16)
            throw new InvalidOperationException("Incomplete native queue arithmetic fixture");
        var checks=0;var row=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException($"Queue arithmetic row{row}: {name}");}
        for(var offset=0;offset<clocks.Length;offset+=20,row++)
        {
            var clock=BitConverter.ToUInt32(clocks,offset);
            var command=new Sys4NativeSurfaceTransitionQueue.Command(0,BitConverter.ToInt32(clocks,offset+4),
                BitConverter.ToInt32(clocks,offset+8),BitConverter.ToInt32(clocks,offset+12),73,0,0,0,0);
            var pending=Sys4NativeQueueProgress.Pending(command,clock,BitConverter.ToInt32(clocks,offset+16));
            var progress=Sys4NativeQueueProgress.Progress24(command,clock,pending);
            Check((pending?1u:0u)==BitConverter.ToUInt32(oracle,row*16),"signed pending");
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(progress))==BitConverter.ToUInt32(oracle,row*16+4),"staged progress bits");
            Check(Sys4NativeQueueProgress.FallbackArgb24(progress)==BitConverter.ToUInt32(oracle,row*16+8),"fallback ARGB");
        }
        for(var offset=0;offset<alphas.Length;offset+=4,row++)
        {
            var bits=BitConverter.ToInt32(alphas,offset);
            Check(Sys4NativeQueueProgress.FallbackArgb24(BitConverter.Int32BitsToSingle(bits))==BitConverter.ToUInt32(oracle,row*16+8),"standalone alpha bits");
        }
        var c=new Sys4NativeSurfaceTransitionQueue.Command(1,100,40,80,73,0,0,0,0);
        uint digest=0;for(var n=0;n<1000;n++)digest^=Sys4NativeQueueProgress.FallbackArgb24(Sys4NativeQueueProgress.Progress24(c,180,true));
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<100000;n++)digest^=Sys4NativeQueueProgress.FallbackArgb24(Sys4NativeQueueProgress.Progress24(c,180,true));
        var bytes=GC.GetAllocatedBytesForCurrentThread()-allocated;watch.Stop();Check(bytes==0,"prewarmed helper allocation");
        File.WriteAllText(Path.Combine(output,"native-queue-progress-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,clockCases=clocks.Length/20,alphaCases=alphas.Length/4,allocationBytes=bytes,
            calls=100000,elapsedMs=watch.Elapsed.TotalMilliseconds,digest,
            scope="Explicit24-bit arithmetic against retained owned x86 oracle; helper cost only, no gameplay/frame/native-video acceptance"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
