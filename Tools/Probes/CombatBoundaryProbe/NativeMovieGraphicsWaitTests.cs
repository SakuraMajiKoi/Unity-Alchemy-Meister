using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeMovieGraphicsWaitTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native movie graphics wait: "+name);}
        var renderer=new Sys4RenderState();renderer.CreateTexture(43,1,1,0);
        var binding=renderer.BindMoviePixelSource(43,"native-wait",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
        var owner=renderer.MovieState.BindPreparedMovie(43,13419,true);
        var completed=new TaskCompletionSource<int>();
        var life=new Sys4PreparedMovieLifecycle(renderer,owner,binding,()=>completed.Task,()=>Task.CompletedTask);
        Check(!owner.NativePendingStart424&&owner.NativeStart42C==0&&owner.NativeDelay428==0&&owner.NativeScheduledFlags430==0&&
            owner.NativeRetainedFlags440==null,"constructor initializes scheduled fields but does not invent retained440 flags");
        var rejected=false;
        try{life.QueryNativeGraphicsWaitPending();}catch(NotSupportedException){rejected=true;}
        Check(rejected,"uninitialized retained word remains an explicit unreached contract");
        var words=Enumerable.Range(0,16).Concat(new[]{int.MinValue,int.MaxValue,-1,-2}).ToArray();
        foreach(var scheduled in words)
        foreach(var retained in words)
        foreach(var pending in new[]{false,true})
        foreach(var playing in new[]{false,true})
        {
            owner.NativePendingStart424=pending;owner.NativeScheduledFlags430=scheduled;
            owner.NativeRetainedFlags440=retained;owner.IsPlaying=playing;
            var selected=pending?scheduled:retained;
            var expected=(selected&1)==0&&(selected&4)!=0;
            Check(life.QueryNativeGraphicsWaitPending()==expected,"scheduled/retained bit4-and-not-bit1 predicate independent of playing state");
            Check(owner.NativePendingStart424==pending&&owner.NativeScheduledFlags430==scheduled&&
                owner.NativeRetainedFlags440==retained&&owner.IsPlaying==playing,"native query mutates no ownership or flags");
        }
        owner.NativePendingStart424=false;owner.IsPlaying=false;
        Check(life.Schedule(4,50)&&owner.NativePendingStart424&&owner.NativeScheduledFlags430==4&&owner.NativeDelay428==50&&owner.NativeStart42C==0,
            "schedule publishes native owner fields");
        Check(life.QueryNativeGraphicsWaitPending(),"scheduled effect pending before backend Run");
        Check(!life.AdvanceStart(100,true)&&owner.NativeStart42C==100&&life.PendingStart,"delay preserves scheduled pending");
        Check(life.AdvanceStart(150,true)&&life.Starting&&!life.PendingStart,"Run submission clears scheduled424 before acknowledgment");
        rejected=false;
        try{life.QueryNativeGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"transport barrier prevents query during blocking native Run");
        completed.SetResult(0);Check(life.CompleteStart()&&owner.NativeRetainedFlags440==4&&life.QueryNativeGraphicsWaitPending(),
            "Run copies submitted flags to retained440 before wait query");
        renderer.MovieState.StopBackendPlayback(43);
        Check(life.QueryNativeGraphicsWaitPending(),"retained effect flags remain pending despite stopped43C");
        // Rebinding the same owner retains native fields. Stale coordinator
        // retirement must not clear the newer source's scheduled424 word.
        life.Schedule(0,75);
        var nextBinding=renderer.BindMoviePixelSource(43,"native-wait-rebind",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
        var same=renderer.MovieState.BindPreparedMovie(43,13419,true);
        var next=new Sys4PreparedMovieLifecycle(renderer,same,nextBinding,()=>{},()=>Task.CompletedTask);
        Check(ReferenceEquals(owner,same)&&next.PendingStart&&next.ScheduledFlags==0&&next.DelayMilliseconds==75&&next.RetainedFlags==4,
            "native fields stay with reused movie owner across source epochs");
        life.Retire(0).GetAwaiter().GetResult();
        Check(next.IsCurrent&&next.PendingStart&&next.RetainedFlags==4&&!life.QueryNativeGraphicsWaitPending(),
            "stale lifecycle retires its backend only; newer pending field survives");
        next.Retire(0).GetAwaiter().GetResult();
        Check(!next.QueryNativeGraphicsWaitPending()&&!renderer.MovieState.TryGet(43,out _),"retired owner cannot retain wait");
        File.WriteAllText(Path.Combine(output,"native-movie-graphics-wait-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionWaitActivated=false,
            scope="Kamidori00404EC0 scheduled/retained flags selection, constructor initialization boundaries, shared movie record fields, backend barrier and source epoch retirement",
            remaining="cached manager-pass publication, native69350 audio/stop-minus0.001 seek/pending Run, recorded physical/session policy and rendered comparison"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
