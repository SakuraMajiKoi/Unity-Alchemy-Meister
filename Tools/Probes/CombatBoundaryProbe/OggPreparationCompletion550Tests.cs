using System.Text.Json;
using Kamidori.Scripting;

internal static class OggPreparationCompletion550Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool x,string name){checks++;if(!x)throw new InvalidOperationException("Completion550: "+name);}
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);var bank=new Sys4NativeDirectSoundBank(protocol,_=>{});
        using var enteredA=new ManualResetEventSlim();using var enteredB=new ManualResetEventSlim();using var releaseA=new ManualResetEventSlim();using var releaseB=new ManualResetEventSlim();
        var aError=new InvalidOperationException("synthetic source A factory outcome");var bError=new InvalidOperationException("synthetic source B factory outcome");var calls=0;
        var streams=new Sys4NativeOggPreparedStreams(()=>{
            var n=Interlocked.Increment(ref calls);
            if(n==1){enteredA.Set();if(!releaseA.Wait(5000))throw new TimeoutException("owned A release deadline");throw aError;}
            if(n==2){enteredB.Set();if(!releaseB.Wait(5000))throw new TimeoutException("owned B release deadline");throw bError;}
            throw new InvalidOperationException("synthetic legacy-void API outcome");
        },_=>{});
        Task? a=null,b=null;
        try
        {
            a=streams.PrepareWithCompletion(new Sys4NativePcmResource(1,"synthetic A",new byte[]{79,103,103,83}),bank,1);
            Check(enteredA.Wait(5000)&&!a.IsCompleted,"first task returned while exact source pending");
            b=streams.PrepareWithCompletion(new Sys4NativePcmResource(2,"synthetic B",new byte[]{79,103,103,83}),bank,1);
            Check(enteredB.Wait(5000)&&!b.IsCompleted,"second source independently pending");
            Check(!ReferenceEquals(a,b)&&streams.Readiness()==(2,0,0,0),"distinct source completions retained in owner");
            releaseA.Set();Check(SpinWait.SpinUntil(()=>a.IsCompleted,5000),"selected source completion visible");
            Check(a.IsFaulted&&!b.IsCompleted,"selected completion does not wait for unrelated source");
            var exact=false;try{a.GetAwaiter().GetResult();}catch(InvalidOperationException e){exact=ReferenceEquals(e,aError);}
            Check(exact,"selected task preserves actual supplied factory failure");
            Check(streams.Readiness()==(2,0,0,1)&&calls==2,"no hidden retry/adoption/all-source join");
            releaseB.Set();Check(SpinWait.SpinUntil(()=>b.IsCompleted,5000),"remaining owned source completes after its release");
            exact=false;try{b.GetAwaiter().GetResult();}catch(InvalidOperationException e){exact=ReferenceEquals(e,bError);}
            Check(exact&&b.IsFaulted,"second task retains own outcome");
            streams.Prepare(new Sys4NativePcmResource(3,"synthetic legacy source",new byte[]{79,103,103,83}),bank,1);
            Check(SpinWait.SpinUntil(()=>streams.Readiness().Failed==3,5000),"legacy void API starts same retained task path");
            Check(calls==3&&streams.Prepared==0&&streams.Adopted==0&&streams.Rebuilt==0&&streams.Outcomes.Count==0,"no decoder/worker result or transcript publication fabricated");
        }
        finally{releaseA.Set();releaseB.Set();}
        var failedRetirement=false;try{streams.Dispose();}catch(AggregateException e){failedRetirement=e.Flatten().InnerExceptions.Contains(aError)&&e.Flatten().InnerExceptions.Contains(bError);}
        Check(failedRetirement&&!streams.RetirementCompleted,"578 retirement preserves both exact task faults and cannot report success");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Exact per-source completion and independent pending tasks using controlled failing factory only; legacy void task ownership retained. No native/codec/audio/device process execution, successful media equality or gameplay timing proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} exact-source completion checks; no worker/audio execution");
    }
}
