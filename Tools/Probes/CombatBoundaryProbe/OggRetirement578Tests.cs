using System.Text.Json;
using Kamidori.Scripting;

internal static class OggRetirement578Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var observed=new List<string>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Retirement578: "+name);}
        Exception Fails(Action action,string name)
        {try{action();}catch(Exception e){observed.Add(name+": "+e);return e;}throw new InvalidOperationException("Expected failure: "+name);}
        bool Contains(Exception e,Exception expected)=>ReferenceEquals(e,expected)||
            (e is AggregateException aggregate&&aggregate.InnerExceptions.Any(x=>Contains(x,expected)))||
            (e.InnerException!=null&&Contains(e.InnerException,expected));
        var retired=new List<int>();var pending=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        Check(!Task.WaitAll(new Task[]{pending.Task},0),"framework returns false for unresolved zero-deadline join; ignoring it cannot prove retirement");
        Check(Fails(()=>Sys4OwnedTaskRetirement.JoinAndRetire(new[]{Task.FromResult(1),pending.Task},0,retired.Add),"pending join") is TimeoutException&&retired.Count==0,"pending work prevents all sibling cleanup");
        pending.SetResult(2);Sys4OwnedTaskRetirement.JoinAndRetire(new[]{Task.FromResult(1),pending.Task},0,retired.Add);
        Check(retired.SequenceEqual(new[]{1,2}),"settled success cleanup in owned order");
        retired.Clear();var taskFailure=new InvalidDataException("owned synthetic task failure");var cleanupFailure=new InvalidOperationException("owned synthetic cleanup failure");
        var canceled=Task.FromCanceled<int>(new CancellationToken(true));
        var failure=Fails(()=>Sys4OwnedTaskRetirement.JoinAndRetire(new[]{Task.FromResult(3),Task.FromException<int>(taskFailure),canceled,Task.FromResult(4)},0,n=>{retired.Add(n);if(n==3)throw cleanupFailure;}),"settled task and cleanup failures");
        Check(retired.SequenceEqual(new[]{3,4}),"fault/cancellation and first cleanup failure do not skip successful siblings");
        Check(Contains(failure,taskFailure)&&Contains(failure,cleanupFailure)&&((AggregateException)failure).Flatten().InnerExceptions.Any(x=>x is TaskCanceledException),"task, cancellation and cleanup failures retained together");
        Sys4OwnedTaskRetirement.JoinAndRetire(Array.Empty<Task<int>>(),0,_=>throw new Exception("unreachable"));
        Check(Fails(()=>Sys4OwnedTaskRetirement.JoinAndRetire(Array.Empty<Task<int>>(),-1,_=>{}),"negative deadline") is ArgumentOutOfRangeException,"negative admin deadline rejected");

        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);
        using var bank=new Sys4NativeDirectSoundBank(protocol,_=>{}); // Never booted; no device/decoder.
        var resource=new Sys4NativePcmResource(1,"owned synthetic task",Array.Empty<byte>());int starts=0;
        var empty=new Sys4NativeOggPreparedStreams(()=>{starts++;throw new Exception("must not allocate");},_=>{},0);
        empty.Dispose();empty.Dispose();Check(empty.RetirementCompleted,"empty stream retirement succeeds idempotently");
        Check(Fails(()=>empty.CreateCodec(),"codec after retirement") is ObjectDisposedException&&starts==0,"closed streams reject codec allocation before factory");
        Check(Fails(()=>empty.Prepare(resource,bank,1),"prepare after retirement") is ObjectDisposedException&&starts==0,"closed streams reject preparation before factory");

        using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        var factoryFailure=new InvalidOperationException("controlled factory failure before worker acquisition");
        var streams=new Sys4NativeOggPreparedStreams(()=>{Interlocked.Increment(ref starts);entered.Set();if(!release.Wait(5000))throw new TimeoutException("owned factory release deadline");throw factoryFailure;},_=>{},0);
        var preparation=streams.PrepareWithCompletion(resource,bank,1);
        try
        {
            Check(entered.Wait(5000),"preparation entered owned factory");
            var timeout=Fails(streams.Dispose,"stream pending retirement");
            Check(timeout is TimeoutException&&!streams.RetirementCompleted,"pending streams never report successful retirement");
            Check(Contains(Fails(streams.Dispose,"repeat stream retirement"),timeout),"stream caches original retirement failure");
            int before=starts;Check(Fails(()=>streams.CreateCodec(),"codec after failed retirement") is ObjectDisposedException&&starts==before,"failed retirement remains closed without worker creation");
            release.Set();Check(SpinWait.SpinUntil(()=>preparation.IsCompleted,5000),"owned factory settles within bound");
            Check(ReferenceEquals(Fails(()=>preparation.GetAwaiter().GetResult(),"preparation result"),factoryFailure)&&streams.Readiness()==(1,0,0,1),"exact factory failure and task remain observable");
            Check(Contains(Fails(streams.Dispose,"settled stream repeat"),timeout)&&!streams.RetirementCompleted,"late settlement does not erase prior timeout or retry retirement");
        }
        finally{release.Set();}
        var faulted=new Sys4NativeOggPreparedStreams(()=>throw factoryFailure,_=>{},0);
        var faultTask=faulted.PrepareWithCompletion(resource,bank,1);Check(SpinWait.SpinUntil(()=>faultTask.IsCompleted,5000),"second factory settles");
        Check(Contains(Fails(faulted.Dispose,"already faulted stream"),factoryFailure)&&!faulted.RetirementCompleted,"already faulted preparation cannot silently retire");

        using var poolEntered=new ManualResetEventSlim();using var poolRelease=new ManualResetEventSlim();int poolStarts=0;
        var pool=new Sys4NativeOggWorkerPool(()=>{Interlocked.Increment(ref poolStarts);poolEntered.Set();if(!poolRelease.Wait(5000))throw new TimeoutException("owned pool factory release deadline");throw factoryFailure;},0);
        try
        {
            Check(poolEntered.Wait(5000),"pool start enters controlled factory");
            Check(Fails(()=>pool.Take(),"pending Take") is TimeoutException&&pool.Readiness().Unclaimed==2,"timed-out Take retains both original and next worker task");
            var timeout=Fails(pool.Dispose,"pending pool retirement");
            Check(timeout is TimeoutException&&!pool.RetirementCompleted&&pool.Readiness().Unclaimed==2,"pool pending retirement retains every task");
            int before=poolStarts;Check(Fails(()=>pool.Take(),"Take after failed retirement") is ObjectDisposedException&&poolStarts==before,"closed pool cannot start another task");
            poolRelease.Set();Check(SpinWait.SpinUntil(()=>pool.Readiness().Pending==0,5000),"both pool factories settle");
            Check(pool.Readiness()==(2,0,2)&&Contains(Fails(pool.Dispose,"settled pool repeat"),timeout)&&!pool.RetirementCompleted,"both faulted tasks retained and original failure cached");
        }
        finally{poolRelease.Set();}
        var faultPool=new Sys4NativeOggWorkerPool(()=>throw factoryFailure,0);
        Check(SpinWait.SpinUntil(()=>faultPool.Readiness().Pending==0,5000),"faulted pool factory settles");
        Check(Contains(Fails(faultPool.Dispose,"already faulted pool"),factoryFailure)&&faultPool.Readiness()==(1,0,1)&&!faultPool.RetirementCompleted,"settled pool failure remains owned and visible");
        File.WriteAllText(Path.Combine(output,"ogg-retirement578.json"),JsonSerializer.Serialize(new{status="PASS",checks,observed,scope="Managed host ownership/admin deadlines only. Controlled factories fail before worker acquisition; no malformed media, codec/native exceptions, devices, subprocesses or native timing proof. Successful sibling cleanup independently exercises generic task owner with numeric tokens."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} owned task retirement checks");
    }
}
