using Kamidori.Scripting;
using Kamidori.Runtime;

static class MovieLifecycleProof
{
    public static async Task<object> Run()
    {
        var checks=0;void Check(bool value,string message){if(!value)throw new Exception(message);checks++;}
        const int surface=43,resource=13419;var bytes=new byte[]{1,2,3,255};
        (Sys4RenderState Renderer,Sys4MovieRecord Owner,Sys4MovieSurfaceBinding Binding) Prepare(bool available=true)
        {
            var r=new Sys4RenderState();r.CreateTexture(surface,1,1,0);
            var b=r.BindMoviePixelSource(surface,"synthetic",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,resource);
            return(r,r.MovieState.BindPreparedMovie(surface,resource,available),b);
        }
        foreach(var flags in new[]{0,2})
        {
            var p=Prepare();var starts=0;var retires=0;var backend=new TaskCompletionSource();
            Sys4PreparedMovieLifecycle? life=null;
            life=new(p.Renderer,p.Owner,p.Binding,()=>{Check(!life!.PendingStart,"Pending survived Run submission");starts++;},()=>{retires++;return backend.Task;});
            Check(life.Publish(p.Binding.Key,bytes),"Prepared picture rejected");
            Check(life.Schedule(flags,0)&&starts==0&&!p.Owner.IsPlaying,"Schedule started backend");
            Check(!life.AdvanceStart(100,false)&&life.StartMilliseconds==0&&life.PendingStart,"Suspension advanced clock");
            Check(!life.ObserveNonloopPosition(1,1),"Prepared owner completed before start");
            Check(life.AdvanceStart(100,true)&&starts==1&&p.Owner.IsPlaying&&p.Renderer.QuerySurfaceMovieStatus(surface)==1,"Zero delay failed first service");
            Check(!life.AdvanceStart(101,true)&&starts==1,"Start repeated");
            Check(!life.ObserveNonloopPosition(.9,1)&&life.IsCurrent,"Early EOF invented");
            Check(life.ObserveNonloopPosition(1,1)&&p.Owner.IsRetired&&!p.Renderer.MovieState.TryGet(surface,out _)&&p.Renderer.QuerySurfaceMovieStatus(surface)==0,"EOF retained owner/status");
            Check(!life.Publish(p.Binding.Key,bytes)&&!life.PendingStart&&retires==1&&!life.Retirement!.IsCompleted,"Cleanup blocked or publication survived");
            Check(p.Renderer.TextureCount==1&&p.Renderer.TextureCreateCount==1,"EOF deleted/reallocated canonical surface");
            var copy=new byte[4];
            Check(flags==2?p.Renderer.TryCopyMoviePixels(surface,copy)&&copy.SequenceEqual(bytes):p.Renderer.TryGetTexture(surface,out var texture)&&texture.SolidArgb==0&&!p.Renderer.TryCopyMoviePixels(surface,copy),"EOF clear/retain policy differs");
            Check(ReferenceEquals(life.Retire(flags),life.Retirement)&&retires==1,"Retirement repeated backend cleanup");
            backend.SetResult();await life.Retirement!;Check(life.Retirement!.IsCompletedSuccessfully,"Backend cleanup unjoined");
        }
        {
            var p=Prepare();var starts=0;var life=new Sys4PreparedMovieLifecycle(p.Renderer,p.Owner,p.Binding,()=>starts++,()=>Task.CompletedTask);
            life.Schedule(0,10);Check(!life.AdvanceStart(0,true)&&life.StartMilliseconds==0,"Zero sentinel differs");
            Check(!life.AdvanceStart(5,true)&&life.StartMilliseconds==5&&!life.AdvanceStart(14,true)&&life.AdvanceStart(15,true)&&starts==1,"Unsigned threshold differs");
            life.Schedule(0,10);Check(!life.AdvanceStart(uint.MaxValue-4,true)&&!life.AdvanceStart(4,true)&&life.AdvanceStart(5,true),"Clock wrap differs");
            life.Schedule(0,-1);Check(!life.AdvanceStart(1,true)&&!life.AdvanceStart(uint.MaxValue,true)&&life.AdvanceStart(0,true),"Raw negative delay differs");
            life.Schedule(0,100);life.AdvanceStart(5,true);life.Schedule(2,3);
            Check(life.StartMilliseconds==0&&!life.AdvanceStart(10,true)&&life.AdvanceStart(13,true)&&life.RetainedFlags==2,"Reschedule retained earlier start/flags");
            var rejected=false;try{life.Schedule(1,0);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&!life.PendingStart&&life.RetainedFlags==2,"Loop gate mutated state");
            rejected=false;try{life.ObserveNonloopPosition(double.NaN,1);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&life.IsCurrent,"Invalid query retired owner");await life.Retire(2);
        }
        {
            var p=Prepare();var starts=0;var retires=0;var life=new Sys4PreparedMovieLifecycle(p.Renderer,p.Owner,p.Binding,()=>starts++,()=>{retires++;return Task.CompletedTask;});
            life.Schedule(0,0);var oldEpoch=p.Owner.SourceEpoch;
            var newer=p.Renderer.MovieState.BindPreparedMovie(surface,resource,true);
            Check(!life.AdvanceStart(10,true)&&starts==0&&!life.Publish(p.Binding.Key,bytes),"Reloaded source started/published");
            await life.Retire(0);
            Check(retires==1&&!newer.IsRetired&&p.Renderer.MovieState.IsCurrentSource(newer,newer.SourceEpoch)&&newer.SourceEpoch>oldEpoch&&p.Renderer.IsMoviePixelBindingCurrent(p.Binding),"Stale cleanup damaged new source");
        }
        {
            var p=Prepare();var life=new Sys4PreparedMovieLifecycle(p.Renderer,p.Owner,p.Binding,()=>throw new Exception("unexpected-start"),()=>throw new IOException("synthetic-cleanup-failure"));
            life.Schedule(0,0);var retirement=life.Retire(2);
            Check(!life.PendingStart&&!life.IsCurrent&&p.Owner.IsRetired&&!life.Publish(p.Binding.Key,bytes),"Prepared cancellation survived");
            var rejected=false;try{await retirement;}catch(IOException){rejected=true;}
            Check(rejected&&ReferenceEquals(retirement,life.Retire(2)),"Cleanup failure hidden or retried");
        }
        {
            var p=Prepare(false);var starts=0;var life=new Sys4PreparedMovieLifecycle(p.Renderer,p.Owner,p.Binding,()=>starts++,()=>Task.CompletedTask);
            life.Schedule(0,0);Check(!life.AdvanceStart(1,true)&&!life.PendingStart&&starts==0&&!p.Owner.IsPlaying,"Absent control started or retained pending");await life.Retire(0);
        }
        return new{status="PASS",checks,contract="prepared-nonloop:unsigned-start:host-gate:immediate-invalidation:async-cleanup:owner-delete:surface-retain-clear"};
    }
}
