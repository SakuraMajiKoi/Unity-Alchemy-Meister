using Kamidori.Runtime;
using Kamidori.Scripting;

static class MovieStartAcknowledgmentProof
{
    public static async Task<object> Run()
    {
        var checks=0;void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
        (Sys4RenderState R,Sys4MovieRecord O,Sys4MovieSurfaceBinding B) Prepare()
        {
            var r=new Sys4RenderState();r.CreateTexture(43,1,1,0);
            var b=r.BindMoviePixelSource(43,"ack-proof",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            return(r,r.MovieState.BindPreparedMovie(43,13419,true),b);
        }
        foreach(var hr in new[]{0,unchecked((int)0x80004005)})
        {
            var p=Prepare();var completed=new TaskCompletionSource<int>();var submitted=0;
            var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{submitted++;return completed.Task;},()=>Task.CompletedTask);
            var writes=new List<int>();var audio=new Sys4PreparedMovieAudio(p.R.MovieState,p.O,writes.Add);
            var bank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(audio,life)});
            Check(!life.TryReadAudioFlags(out _)&&life.RetainedFlags==null,"Invented pre-start retained flags");
            life.Schedule(0x40000,0);
            Check(life.TryReadAudioFlags(out var flags)&&flags.Pending&&flags.Effective==0x40000,"Pending flags differ");
            Check(bank.UpdateEnabled(2,0,()=>throw new Exception("unexpected dependency"))==1&&!p.O.SoundEnabled,"Pending routing differs");
            Check(life.Publish(p.B.Key,new byte[]{1,2,3,255}),"Prepared picture blocked");
            Check(life.AdvanceStart(10,true)&&submitted==1&&life.Starting&&!life.PendingStart&&!p.O.IsPlaying&&p.R.QuerySurfaceMovieStatus(43)==0,"Submission published playing");
            Check(!life.CompleteStart()&&!life.TryReadAudioFlags(out _)&&life.RetainedFlags==null,"Incomplete Run acknowledged");
            Check(!life.ObserveNonloopPosition(1,1),"EOF before acknowledgment");
            var rejected=false;try{life.Schedule(0,0);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&life.Starting,"Overlapping schedule accepted");
            writes.Clear();var reads=0;
            Check(bank.UpdateCategoryVolume(2,5000,()=>{reads++;return 10000;},()=>4)==0&&bank.UpdateEnabled(2,1,()=>4)==0,"Starting propagation did not defer");
            Check(bank.DeferredUpdateCount==2&&bank.DrainDeferredUpdates()==0&&reads==0&&writes.Count==0,"Deferred operand read/write occurred");
            completed.SetResult(hr);
            Check(!p.O.IsPlaying&&life.RetainedFlags==null,"Background completion mutated host");
            Check(life.CompleteStart()&&p.O.IsPlaying&&p.R.QuerySurfaceMovieStatus(43)==1&&life.CompletedRunHresult==hr,"Completed HRESULT contract differs");
            Check(life.TryReadAudioFlags(out flags)&&!flags.Pending&&flags.Effective==0x40000,"Retained flags differ");
            Check(bank.DrainDeferredUpdates()==2&&reads==1&&p.O.RequestedSoundVolume==5000&&p.O.SoundEnabled&&writes.Count==1&&writes[0]==-1000,"Deferred update order differs");
            Check(!life.CompleteStart()&&!life.AdvanceStart(11,true)&&submitted==1,"Acknowledgment repeated");
            life.Schedule(0x20000,0);
            Check(life.TryReadAudioFlags(out flags)&&flags.Pending&&flags.Effective==0x20000,"Pending flags did not override retained");
            await life.Retire(2);
        }
        foreach(var invalidate in new[]{"retire","owner-rebind","pixel-rebind"})
        {
            var p=Prepare();var completion=new TaskCompletionSource<int>();var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>completion.Task,()=>Task.CompletedTask);
            var audio=new Sys4PreparedMovieAudio(p.R.MovieState,p.O,null);
            var bank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(audio,life)});
            life.Schedule(2,0);life.AdvanceStart(1,true);
            bank.UpdateEnabled(1,0,()=>1);
            if(invalidate=="retire")await life.Retire(2);
            if(invalidate=="owner-rebind")p.R.MovieState.BindPreparedMovie(43,13419,true);
            if(invalidate=="pixel-rebind")p.R.BindMoviePixelSource(43,"new-source",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            completion.SetResult(0);
            Check(!life.CompleteStart()&&life.RetainedFlags==null&&!p.O.IsPlaying,"Late acknowledgment affected invalid source");
            // Pixel rebinding alone leaves an audio owner current; flag access must
            // reject mismatched lifecycle rather than apply through unrelated pixels.
            if(invalidate=="pixel-rebind")
            {
                var rejected=false;try{bank.DrainDeferredUpdates();}catch(InvalidOperationException){rejected=true;}
                Check(rejected,"Invalid lifecycle supplied audio flags");
            }
            else Check(bank.DrainDeferredUpdates()==0&&bank.DeferredUpdateCount==0,"Stale deferred update survived");
            await life.Retire(2);
        }
        foreach(var cancelled in new[]{false,true})
        {
            var p=Prepare();var completion=new TaskCompletionSource<int>();var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>completion.Task,()=>Task.CompletedTask);
            life.Schedule(0,0);life.AdvanceStart(1,true);
            if(cancelled)completion.SetCanceled();else completion.SetException(new IOException("research transport failure"));
            var rejected=false;try{life.CompleteStart();}catch(Exception e)when(e is IOException or TaskCanceledException){rejected=true;}
            Check(rejected&&life.Starting&&!p.O.IsPlaying&&life.RetainedFlags==null,"Transport failure claimed completed native Run");
            await life.Retire(0);
        }
        {
            var p=Prepare();var q=Prepare();var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>Task.FromResult(0),()=>Task.CompletedTask);
            var rejected=false;try{_ = new Sys4MovieAudioPropagation.Entry(new Sys4PreparedMovieAudio(q.R.MovieState,q.O,null),life);}catch(ArgumentException){rejected=true;}
            Check(rejected,"Foreign same-slot owner accepted");await life.Retire(0);
        }
        {
            var p=Prepare();var completion=new TaskCompletionSource<int>();var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>completion.Task,()=>Task.CompletedTask);
            var audio=new Sys4PreparedMovieAudio(p.R.MovieState,p.O,null);
            var bank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(audio,life)});
            life.Schedule(0x20000,0);life.AdvanceStart(1,true);
            for(var i=0;i<64;i++)bank.UpdateEnabled(1,0,()=>4);
            var rejected=false;try{bank.UpdateEnabled(1,1,()=>4);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&bank.DeferredUpdateCount==64&&p.O.SoundEnabled,"Bounded queue dropped/partially applied update");
            completion.SetResult(0);life.CompleteStart();
            Check(bank.DrainDeferredUpdates()==64&&bank.DeferredUpdateCount==0&&!p.O.SoundEnabled,"Bounded queue did not preserve accepted updates");
            await life.Retire(0);
        }
        return new{status="PASS",checks,contract="completed-Run:HRESULT-ignored:host-commit:real-flags:ordered-defer:late-source-reject:transport-error-visible"};
    }
}
