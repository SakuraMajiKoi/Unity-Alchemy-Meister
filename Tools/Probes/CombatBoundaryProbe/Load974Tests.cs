#nullable enable
using System.Diagnostics;
using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Scripting;

// 974: what a load no longer waits for, and what it prepares differently. Counts, hashes and times only.
internal static class Load974Tests
{
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok){failures.Add(why);Console.WriteLine("FAIL "+why);}}
    private static bool Until(Func<bool> done,int ms=8000){var w=Stopwatch.StartNew();while(!done()){if(w.ElapsedMilliseconds>ms)return false;Thread.Sleep(2);}return true;}
    private static void Done(string name)
    {Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"974 "+name+" checks="+checks+" failures="+failures.Count);if(failures.Count!=0)Environment.ExitCode=1;}

    // The end of a replaced device: nobody waits, the pictures of the new one stay, the next retirement waits for the old one.
    internal static void Devices()
    {
        var parameters=Sys4CanonicalDeviceStack.QueryParameters();var pixels=new byte[1024*1024*4];for(int n=0;n<pixels.Length;n++)pixels[n]=(byte)(n*31>>3);
        Sys4PreparedTargetRaster Make(){var r=Sys4PreparedTargetRaster.CreateCanonical971(parameters,1,0);for(ulong k=1;k<=24;k++)r.PrepareSource(k,1024,1024,(k&1)==0?0:256,pixels);return r;}
        bool Whole(Sys4PreparedTargetRaster r)
        {foreach(ulong k in new ulong[]{1,2,24}){var t=r.PreparedSource(k);var b=new byte[t.Width*t.Height*4];r.ReadSource(k,t,b);if(!b.AsSpan().SequenceEqual(pixels))return false;}return true;}
        var one=Make();var two=Make();int ended=Sys4RasterDevices971.Ended;
        using(Sys4RasterDevices971.Handover()){one.Dispose();}
        Check(Sys4RasterDevices971.Ended==ended,"the handover does not wait for the end of the old device");
        Check(Whole(two),"the pictures of the new session, while the old device ends");
        Check(Until(()=>Sys4RasterDevices971.Ended==ended+1),"the old device ends by itself");Check(Whole(two),"and after it");
        // Each picture is larger than one step, and the last one goes together with the device: 24 pictures are 23 counted steps.
        Check(Sys4RasterDevices971.Steps974==23,"in steps: "+Sys4RasterDevices971.Steps974);
        var three=Make();ended=Sys4RasterDevices971.Ended;using(Sys4RasterDevices971.Handover())two.Dispose();
        three.Dispose();Check(Sys4RasterDevices971.Ended==ended+2&&Sys4RasterDevices971.Made==Sys4RasterDevices971.Ended,"the end of the process leaves no device: made "+Sys4RasterDevices971.Made+" ended "+Sys4RasterDevices971.Ended);
        // Helper processes of the old session: the same, and their failure is told at the next retirement, after everything has ended.
        var four=Make();var five=Make();var release=new ManualResetEventSlim();ended=Sys4RasterDevices971.Ended;
        Check(!Sys4RasterDevices971.After974(()=>{}),"outside a handover the caller waits itself");
        using(Sys4RasterDevices971.Handover()){Check(Sys4RasterDevices971.After974(()=>{release.Wait(5000);throw new InvalidOperationException("helper974");}),"taken during a handover");four.Dispose();}
        Thread.Sleep(60);Check(Sys4RasterDevices971.Ended==ended,"the device ends after the helpers of its session");release.Set();
        string told="";try{five.Dispose();}catch(InvalidOperationException e){told=e.Message;}
        Check(told=="helper974","the failure of a helper is told: "+told);Check(Until(()=>Sys4RasterDevices971.Ended>=ended+1),"and the devices have ended");
        Sys4RasterDevices971.DiagnosticWhole974=true;var six=Make();var seven=Make();using(Sys4RasterDevices971.Handover())six.Dispose();seven.Dispose();
        Check(Sys4RasterDevices971.Failures==0,"no device job failed: "+Sys4RasterDevices971.Failures);Done("devices");
    }
    // The integer bank of a save in one piece against word by word.
    internal static void Integers()
    {
        var random=new Random(974);
        foreach(var (cells,saved) in new[]{(1,0),(1,1),(63,20),(64,64),(65,65),(5000,4999),(70001,33333)})
        {
            var words=new byte[saved*4];random.NextBytes(words);var slow=new Sys4IntegerCells();slow.FillRange(0,cells,0);
            var span=MemoryMarshal.Cast<byte,int>(words.AsSpan());for(int n=0;n<saved;n++)slow[(uint)n]=span[n];
            var fast=Sys4IntegerCells.Dense974(cells,words);Check(fast!=null,"made "+cells);if(fast==null)continue;
            bool Same(){if(fast.Count!=slow.Count||fast.NativeValues.Length!=slow.NativeValues.Length||!fast.NativePresence.AsSpan().SequenceEqual(slow.NativePresence))return false;return fast.SequenceEqual(slow);}
            Check(Same(),"same cells, presence and order: "+cells+"/"+saved);
            foreach(uint at in new[]{0u,(uint)cells,(uint)cells+5,1u<<24,uint.MaxValue}){fast[at]=slow[at]=random.Next();}
            fast.FillRange((uint)cells/2,cells,7);slow.FillRange((uint)cells/2,cells,7);Check(Same(),"and after later writes: "+cells+"/"+saved);
        }
        Check(Sys4IntegerCells.Dense974(2,new byte[12])==null&&Sys4IntegerCells.Dense974(2,new byte[3])==null&&Sys4IntegerCells.Dense974(0,Array.Empty<byte>())==null,"other cases go word by word");Done("integers");
    }
}
