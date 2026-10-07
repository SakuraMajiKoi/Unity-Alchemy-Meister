using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeMovieEffectCompletionTests
{
    internal static async Task RunAsync(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native movie effect completion: "+name);}
        static (Sys4RenderState Renderer,Sys4MovieRecord Owner,Sys4PreparedMovieLifecycle Life) Make(Func<Task<int>> run,Func<Task>? retire=null)
        {
            var renderer=new Sys4RenderState();renderer.CreateTexture(43,1,1,0);
            var binding=renderer.BindMoviePixelSource(43,"native-effect",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            var owner=renderer.MovieState.BindPreparedMovie(43,13419,true);
            return(renderer,owner,new Sys4PreparedMovieLifecycle(renderer,owner,binding,run,retire??(()=>Task.CompletedTask)));
        }
        foreach(var flags in new[]{0,2,4,6,8,int.MinValue+4,int.MaxValue})
        foreach(var pending in new[]{false,true})
        foreach(var enabled in new[]{false,true})
        foreach(var stop in new[]{0.0,0.0005,0.001,1.23456789})
        {
            var calls=new List<string>();double? sought=null;var (renderer,owner,life)=Make(()=>{calls.Add("Run");return Task.FromResult(unchecked((int)0x80004005));});
            owner.NativePendingStart424=pending;owner.NativeScheduledFlags430=flags;owner.NativeRetainedFlags440=flags;
            owner.NativeDelay428=5000;owner.NativeStart42C=123;owner.SoundEnabled=enabled;
            var audio=new Sys4PreparedMovieAudio(renderer.MovieState,owner,_=>calls.Add("attenuation"));
            var effect=(flags&1)==0&&(flags&4)!=0;
            var task=life.CompleteNativeEffects(()=>{calls.Add("volume0");audio.SetVolume(0);},
                ()=>{calls.Add("StopQuery");return Task.FromResult(stop);},
                position=>{calls.Add("Seek");sought=position;return Task.CompletedTask;});
            Check(task.IsCompletedSuccessfully&&task.Result&&!life.NativeEffectsPending,"immediate operations complete in one host pass");
            var expected=new List<string>();
            if(effect){expected.Add("volume0");if(enabled)expected.Add("attenuation");expected.Add("StopQuery");expected.Add("Seek");}
            if(pending)expected.Add("Run");
            Check(calls.SequenceEqual(expected),"native flags select exact volume/query/seek/Run order");
            Check(sought==(effect?stop-0.001:(double?)null),"native double stop-minus0.001 seek, including negative positions, without quantization/clamp");
            Check(owner.RequestedSoundVolume==(effect?0:10000)&&owner.SoundEnabled==enabled,"68B40 stores requested volume; enabled470 unchanged");
            Check(!owner.NativePendingStart424&&owner.NativeDelay428==5000&&owner.NativeStart42C==123&&
                owner.IsPlaying==pending&&(!pending||owner.NativeRetainedFlags440==flags)&&
                (!pending||life.CompletedRunHresult==unchecked((int)0x80004005)),"pending Run bypasses delay and preserves clock fields; HRESULT ignored like native");
        }

        var query=new TaskCompletionSource<double>(TaskCreationOptions.RunContinuationsAsynchronously);
        var seek=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var run=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var entered=new List<string>();
        var (_,activeOwner,active)=Make(()=>{entered.Add("Run");return run.Task;});
        active.Schedule(4,5000);
        var completion=active.CompleteNativeEffects(()=>entered.Add("volume0"),()=>{entered.Add("StopQuery");return query.Task;},
            _=>{entered.Add("Seek");return seek.Task;});
        Check(active.NativeEffectsPending&&active.PendingStart&&entered.SequenceEqual(new[]{"volume0","StopQuery"}),"pending query holds whole operation");
        var rejected=false;try{active.Schedule(0,0);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"authored schedule cannot interleave blocked native operation");
        Check(!active.AdvanceNativeEffects()&&!activeOwner.IsPlaying,"incomplete reply executes no later backend command");
        query.SetResult(1.0);
        Check(entered.Count==2&&!activeOwner.IsPlaying,"background Stop reply publishes no host state");
        Check(!active.AdvanceNativeEffects()&&entered.Last()=="Seek"&&active.PendingStart,"host consumes query then waits for seek");
        seek.SetResult(true);
        Check(entered.Last()=="Seek"&&active.PendingStart,"background seek reply cannot start Run");
        Check(!active.AdvanceNativeEffects()&&entered.Last()=="Run"&&!active.PendingStart&&active.Starting&&!activeOwner.IsPlaying,
            "host clears pending before Run and waits acknowledgment");
        run.SetResult(0);
        Check(!activeOwner.IsPlaying&&!active.CompleteStart(),"background Run reply and ordinary poll cannot bypass native operation barrier");
        Check(active.AdvanceNativeEffects()&&completion.IsCompletedSuccessfully&&completion.Result&&activeOwner.IsPlaying&&active.RetainedFlags==4,
            "host publishes whole completed operation");

        foreach(var retirementStage in new[]{1,2,3})
        {
            var pendingQuery=new TaskCompletionSource<double>(TaskCreationOptions.RunContinuationsAsynchronously);
            var pendingSeek=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var pendingRun=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var retired=0;var submissions=new List<string>();
            var (renderer,owner,life)=Make(()=>{submissions.Add("Run");return pendingRun.Task;},()=>{retired++;return Task.CompletedTask;});
            life.Schedule(4,5000);
            var effect=life.CompleteNativeEffects(()=>{},()=>{submissions.Add("query");return pendingQuery.Task;},
                _=>{submissions.Add("seek");return pendingSeek.Task;});
            if(retirementStage>1){pendingQuery.SetResult(1);life.AdvanceNativeEffects();}
            if(retirementStage>2){pendingSeek.SetResult(true);life.AdvanceNativeEffects();}
            var count=submissions.Count;var retirement=life.Retire(0);
            Check(!retirement.IsCompleted&&retired==0&&!renderer.MovieState.TryGet(43,out _),"retirement removes canonical owner but retains outstanding backend lease");
            if(retirementStage==1)pendingQuery.SetResult(1);
            else if(retirementStage==2)pendingSeek.SetResult(true);
            else pendingRun.SetResult(0);
            await retirement.WaitAsync(TimeSpan.FromSeconds(5));
            Check(retired==1&&submissions.Count==count&&effect.IsCompletedSuccessfully&&!effect.Result&&!owner.IsPlaying,
                "retirement joins existing command and submits no later command or canonical playback");
        }
        var failureRetired=0;
        var (_,_,fault)=Make(()=>Task.FromResult(0),()=>{failureRetired++;return Task.CompletedTask;});fault.Schedule(4,0);
        var faulted=fault.CompleteNativeEffects(()=>{},()=>Task.FromException<double>(new IOException("owned transport fixture")),_=>Task.CompletedTask);
        Check(faulted.IsFaulted,"transport query failure visible");
        try{await fault.Retire(0);}catch(IOException){}
        Check(failureRetired==1,"failed operation still retires backend lease once");
        File.WriteAllText(Path.Combine(output,"native-movie-effect-completion-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="Kamidori69350 volume/query/double seek/pending Run contract, immediate and asynchronous ownership, host-only publication, HRESULT preservation, retirement/fault joining",
            remaining="physical backend seek control, manager-pass replay journal and atomic live timing/input/audio/session integration; no rendered native parity claim"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
