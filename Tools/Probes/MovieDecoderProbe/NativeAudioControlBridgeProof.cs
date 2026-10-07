using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

static class NativeAudioControlBridgeProof
{
    public static async Task Run(string root,string fixture,string executable,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(fixture));var entry=doc.RootElement.GetProperty("movieEntry");
        var resource=entry.GetProperty("resource").GetInt32();var surface=entry.GetProperty("surface").GetInt32();
        var width=entry.GetProperty("texture").GetProperty("Width").GetInt32();var height=entry.GetProperty("texture").GetProperty("Height").GetInt32();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
        var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));
        var key=new Sys4PreparedMovieFrames.Identity(source.Provenance,hash,resource,surface,1,width,height);
        var checks=0;void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
        var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var renderer=new Sys4RenderState();renderer.CreateTexture(surface,1,1,0);var owner=renderer.MovieState.BindPreparedMovie(surface,resource,true);
        var adapter=new Sys4PreparedMovieAudioWorkerProbe(renderer.MovieState,owner,bridge,key);
        var flags=new Sys4MovieAudioPropagation.Flags(true,0x40000,0x20000);
        var bank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(adapter.Audio,()=>flags)});
        var observations=new List<object>();
        try
        {
            var query=await bridge.ControlAsync(key,9);Check(query.Hresult==0&&query.AttenuationAfter==-10000&&!query.AudioAttempted&&query.AudioRestoreHresult==1,"Audio query differs");
            var active=await bridge.ControlAsync(key,8,0);Check(active.Hresult==unchecked((int)0x80070005)&&!active.AudioAttempted&&active.AttenuationAfter==null,"Paused experiment bypassed safety guard");
            await bridge.ControlAsync(key,4);
            var watch=Stopwatch.StartNew();
            Check(adapter.Audio.Configure(0x20000,()=>throw new Exception("Unexpected dependency"),_=>0,()=>10000,_=>5000),"Prepared audio failed");
            var configureSubmitMs=watch.Elapsed.TotalMilliseconds;
            Check(bank.UpdateEnabled(2,0,()=>4)==1,"Pending enable update failed");
            Check(bank.UpdateCategoryVolume(2,1,()=>10000,()=>4)==1&&owner.RequestedSoundVolume==1,"Disabled request lost");
            Check(bank.UpdateEnabled(2,1,()=>4)==1,"Reenable failed");
            Check(bank.UpdateCategoryVolume(2,7000,()=>5000,()=>4)==1,"Category request failed");
            Check(bank.UpdateMasterVolume(10000,()=>4,_=>10000)==1,"Master request failed");
            Check(adapter.RequestCount==6&&owner.RequestedSoundVolume==10000,"Backend requests changed requested state/count");
            var replies=await adapter.DrainAsync();var raw=new[]{10000,5000,0,1,3500,10000};
            for(var i=0;i<replies.Length;i++)
            {
                var reply=replies[i];Sys4MovieAudioPolicy.TryAttenuation(raw[i],out var attenuation);var valid=attenuation is >=-10000 and <=0;
                Check(reply.Hresult==(valid?0:unchecked((int)0x80070057))&&reply.AudioAttempted&&reply.AudioQueryHresult==0&&reply.AudioRestoreHresult==0&&
                    reply.AttenuationBefore==-10000&&reply.AttenuationAfter==(valid?attenuation:-10000)&&reply.AttenuationRestored==-10000,"Worker audio write/readback/restoration differs");
                observations.Add(new{raw=raw[i],attenuation,reply.Hresult,before=reply.AttenuationBefore,accepted=reply.AttenuationAfter,restored=reply.AttenuationRestored,workerMs=reply.WorkerMilliseconds});
            }
            Check(replies.Length==6&&ReferenceEquals(adapter.LastCompletedReply,replies[^1]),"Correlated observation differs");
            adapter.Audio.SetVolume(4000);renderer.MovieState.BindPreparedMovie(surface,resource,true);
            var requested=owner.RequestedSoundVolume;await adapter.DrainAsync();
            Check(adapter.LastCompletedReply==null&&!adapter.Audio.SetVolume(9999)&&owner.RequestedSoundVolume==requested,"Old source reply/publication changed rebound state");
            query=await bridge.ControlAsync(key,9);Check(query.AttenuationAfter==-10000&&bridge.Snapshot().RunCalls==0,"Audio request ran/unmuted graph");
            File.WriteAllText(Path.Combine(output,"audio-control-bridge.json"),JsonSerializer.Serialize(new{status="PASS",checks,configureSubmitMs,observations,requestedState="retained",activeExperiment="research-E_ACCESSDENIED",oldSource="rejected",runCalls=0},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{await bridge.RetireAsync();}

        var cancelling=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var r=new Sys4RenderState();r.CreateTexture(surface,1,1,0);var o=r.MovieState.BindPreparedMovie(surface,resource,true);
        var a=new Sys4PreparedMovieAudioWorkerProbe(r.MovieState,o,cancelling,key);
        for(var i=0;i<32;i++)a.Audio.SetVolume(0); // Silence is safe even in Paused state.
        var pending=a.DrainAsync();Check(!pending.IsCompleted,"Cancellation proof had no pending replies");
        r.MovieState.Retire(surface);var retirement=cancelling.RetireAsync();
        Check(a.LastCompletedReply==null&&!a.Audio.SetEnabled(true),"Retired audio published");
        var cancelled=false;try{await pending;}catch(TaskCanceledException){cancelled=true;}
        await retirement;Check(cancelled&&cancelling.Snapshot().RunCalls==0,"Queued audio cancellation/join failed");
        File.WriteAllText(Path.Combine(output,"audio-control-cancellation.json"),JsonSerializer.Serialize(new{status="PASS",queued=32,replies="cancelled",publication="disabled",runCalls=0,retirement="joined"}));

        var playing=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var state=new Sys4RenderState();state.CreateTexture(surface,width,height,0);
        var binding=state.BindMoviePixelSource(surface,key.SourceIdentity,hash,resource);
        var actor=state.MovieState.BindPreparedMovie(surface,resource,true);
        var held=new TaskCompletionSource<int>();Task<int>? actualRun=null;
        var lifecycle=new Sys4PreparedMovieLifecycle(state,actor,binding,()=>{actualRun=playing.StartCompletedAsync(key,0x20002);return held.Task;},()=>playing.RetireAsync());
        var sound=new Sys4PreparedMovieAudioWorkerProbe(state.MovieState,actor,playing,key);
        var actualBank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(sound.Audio,lifecycle)});
        try
        {
            var picture=new byte[width*height*4];var watch=Stopwatch.StartNew();
            Check(playing.CopyPreroll(key,picture,out _)&&lifecycle.Publish(binding.Key,picture),"Prepared live picture missing");
            var publishMs=watch.Elapsed.TotalMilliseconds;var pictureHash=Convert.ToHexString(SHA256.HashData(picture));
            lifecycle.Schedule(0x20002,0);watch.Restart();Check(lifecycle.AdvanceStart(1,true),"Live Run submit rejected");var submitMs=watch.Elapsed.TotalMilliseconds;
            Check(lifecycle.Starting&&!actor.IsPlaying&&lifecycle.RetainedFlags==null,"Live submission marked playing");
            actualBank.UpdateEnabled(1,0,()=>4);actualBank.UpdateCategoryVolume(1,5555,()=>10000,()=>4);
            Check(sound.RequestCount==0&&actualBank.DeferredUpdateCount==2,"Audio interleaved with native Run");
            var runHr=await actualRun!;
            Check(!actor.IsPlaying&&state.QuerySurfaceMovieStatus(surface)==0,"Native reader mutated host");
            held.SetResult(runHr);Check(lifecycle.CompleteStart()&&actor.IsPlaying&&lifecycle.RetainedFlags==0x20002,"Live acknowledgment rejected");
            async Task<Sys4PreparedMovieQueries.Position> QueryPosition()
            {
                var reply=await playing.ControlAsync(key,0).ConfigureAwait(false);
                return new(reply.Current,reply.Stop);
            }
            var fresh=new Sys4PreparedMovieQueries(state.MovieState,actor,lifecycle,()=>playing.PlaybackPass,QueryPosition);
            Check(fresh.Submit(),"Fresh live query rejected");await fresh.Pending!;
            Check(fresh.TryConsume(out var position,out var currentMs,out var stopMs)&&position.StopSeconds==.9970056&&stopMs==997&&currentMs>=0,"Fresh completed live query differs");
            Check(actualBank.DrainDeferredUpdates()==2&&actor.RequestedSoundVolume==5555&&!actor.SoundEnabled&&sound.RequestCount==1,"Actual retained flags/order differ");
            var replies=await sound.DrainAsync();Check(replies.Length==1&&replies[0].AttenuationRestored==-10000,"Live propagation unmuted graph");
            var muted=await playing.ControlAsync(key,9);Check(muted.AttenuationAfter==-10000,"Live Run mute lost");
            await lifecycle.Retire(2);Check(playing.Snapshot().RunCalls==1&&actor.IsRetired,"Live lifecycle did not join");
            File.WriteAllText(Path.Combine(output,"completed-run-bridge.json"),JsonSerializer.Serialize(new{status="PASS",publishMs,submitMs,pictureHash,runHr,currentSeconds=position.CurrentSeconds,stopSeconds=position.StopSeconds,currentMs,stopMs,retainedFlags=0x20002,updates=2,requested=5555,actualAttenuation=-10000,runCalls=1,retirement="joined"},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{await lifecycle.Retire(2);}

        var blocked=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var cancelState=new Sys4RenderState();cancelState.CreateTexture(surface,width,height,0);
        var cancelBinding=cancelState.BindMoviePixelSource(surface,key.SourceIdentity,hash,resource);
        var cancelOwner=cancelState.MovieState.BindPreparedMovie(surface,resource,true);
        var cancelLife=new Sys4PreparedMovieLifecycle(cancelState,cancelOwner,cancelBinding,()=>blocked.StartCompletedAsync(key,0),()=>blocked.RetireAsync());
        try
        {
            cancelLife.Schedule(0,0);cancelLife.AdvanceStart(1,true);
            var watch=Stopwatch.StartNew();while(blocked.Snapshot().Phase!=2&&watch.ElapsedMilliseconds<5000)await Task.Delay(1);
            Check(blocked.Snapshot().Phase==2&&cancelLife.Starting&&!cancelOwner.IsPlaying,"KMB2 blocked Run not reached");
            watch.Restart();var cleanup=cancelLife.Retire(0);var cancelSubmitMs=watch.Elapsed.TotalMilliseconds;
            Check(!cancelLife.IsCurrent&&cancelOwner.IsRetired&&!cancelLife.Publish(cancelBinding.Key,new byte[width*height*4]),"Blocked Run cancellation published");
            var runCancelled=false;try{await cancelLife.StartCompletion!;}catch(TaskCanceledException){runCancelled=true;}
            var observed=false;try{cancelLife.CompleteStart();}catch(TaskCanceledException){observed=true;}
            await cleanup;Check(runCancelled&&observed&&cancelLife.RetainedFlags==null&&blocked.Snapshot().RunCalls==1,"Canceled Run acknowledged native state");
            File.WriteAllText(Path.Combine(output,"completed-run-cancellation.json"),JsonSerializer.Serialize(new{status="PASS",cancelSubmitMs,runCalls=1,acknowledgment="cancelled",publication="disabled",retirement="joined"}));
        }
        finally{await cancelLife.Retire(0);}
    }
}
