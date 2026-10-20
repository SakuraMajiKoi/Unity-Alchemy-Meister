using System.Text.Json;
using Kamidori.Scripting;

internal static class OggPreparationReadiness549Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;void Check(bool x,string name){checks++;if(!x)throw new InvalidOperationException("Readiness549: "+name);}
        // Constructor-only managed owners: no library, device, decoder or worker is started.
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);
        var bank=new Sys4NativeDirectSoundBank(protocol,_=>{});
        using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();var calls=0;
        var streams=new Sys4NativeOggPreparedStreams(()=>{
            Interlocked.Increment(ref calls);entered.Set();
            if(!release.Wait(5000))throw new TimeoutException("Synthetic readiness release deadline");
            throw new InvalidOperationException("synthetic controlled worker-factory failure; no worker launched");
        },_=>{});
        try
        {
            Check(streams.Readiness()==(0,0,0,0),"empty metadata");
            streams.Prepare(new Sys4NativePcmResource(1,"synthetic numeric readiness resource",new byte[]{79,103,103,83}),bank,1);
            Check(entered.Wait(5000),"owned background task reaches supplied factory");
            Check(streams.Readiness()==(1,0,0,0),"pending remains pending without waiting");
            Check(streams.Readiness()==(1,0,0,0),"repeat getter preserves held metadata");
            Check(calls==1&&!release.IsSet,"getter did not restart or release work");
            Check(streams.Prepared==0&&streams.Adopted==0&&streams.Rebuilt==0&&streams.Outcomes.Count==0,"getter did not publish/claim/adopt a transcript");
        }
        finally{release.Set();}
        Check(SpinWait.SpinUntil(()=>streams.Readiness().Failed==1,5000),"controlled task failure visible as metadata");
        Check(streams.Readiness()==(1,0,0,1),"failed task is not a completed transcript");
        Check(calls==1&&streams.Outcomes.Count==0,"no implicit retry/claim/decoder result");
        var failedRetirement=false;try{streams.Dispose();}catch(AggregateException){failedRetirement=true;}
        Check(failedRetirement&&!streams.RetirementCompleted,"578 faulted preparation remains visible at retirement; no false success");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Held task readiness pending/failure/no-side-effect metadata only, supplied failing factory; no original/native/audio/device/codec process execution or gameplay latency proof"},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} preparation readiness metadata checks; no worker/audio execution");
    }
}
