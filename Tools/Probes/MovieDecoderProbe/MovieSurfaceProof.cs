using Kamidori.Scripting;
using Kamidori.Runtime;

static class MovieSurfaceProof
{
    public static object Run()
    {
        // Synthetic 2x2 surface, asymmetric RGBA oracle; no authored layout claim.
        const int surface=43,resource=13419;var checks=0;
        void Check(bool value,string message){if(!value)throw new Exception(message);checks++;}
        var renderer=new Sys4RenderState();renderer.CreateTexture(surface,2,2,0);
        var binding=renderer.BindMoviePixelSource(surface,"synthetic-source",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,resource);
        var original=new byte[]{1,2,3,255,4,5,6,255,7,8,9,255,10,11,12,255};var pixels=(byte[])original.Clone();
        Check(renderer.PublishMoviePixels(binding,binding.Key,pixels),"First publish rejected");pixels[0]=99;
        var copy=new byte[16];Check(renderer.TryCopyMoviePixels(surface,copy)&&copy.SequenceEqual(original),"Mutable input retained");
        copy[1]=88;renderer.TryCopyMoviePixels(surface,copy);Check(copy.SequenceEqual(original),"Mutable output retained");
        var wrong=new Sys4PreparedMovieFrames.Identity("other-source",binding.Key.PayloadSha256,resource,surface,binding.Key.SurfaceGeneration,2,2);
        Check(!renderer.PublishMoviePixels(binding,wrong,original),"Wrong source accepted");
        var malformedRejected=false;
        try{renderer.BindMoviePixelSource(surface,"synthetic-source","bad",resource);}catch(ArgumentException){malformedRejected=true;}
        Check(malformedRejected&&renderer.IsMoviePixelBindingCurrent(binding),"Failed bind damaged previous owner");
        var movies=renderer.MovieState;var owner=movies.BindPreparedMovie(surface,resource,true);var firstEpoch=owner.SourceEpoch;
        Check(movies.IsCurrentSource(owner,firstEpoch)&&!owner.IsPlaying&&!owner.IsRetired,"Prepared owner state differs");
        movies.SetPlaybackRate(surface,200);movies.BeginBackendPlayback(owner,firstEpoch);
        var reused=movies.BindPreparedMovie(surface,resource+1,true);var secondEpoch=reused.SourceEpoch;
        Check(ReferenceEquals(owner,reused)&&secondEpoch>firstEpoch&&owner.ResourceId==resource+1&&movies.RetirementCount==0,"Reload replaced owner or retained source epoch");
        Check(owner.IsPlaying&&owner.PlaybackRate==2&&renderer.QuerySurfaceMovieStatus(surface)==1,"Prepared bind invented playback/rate reset");
        Check(!movies.BeginBackendPlayback(owner,firstEpoch)&&!movies.StopBackendPlayback(owner,firstEpoch)&&owner.IsPlaying,"Old callback mutated reused owner");
        Check(movies.StopBackendPlayback(owner,secondEpoch)&&!owner.IsPlaying&&movies.IsCurrentSource(owner,secondEpoch),"Stop lost retained owner/source");
        Check(ReferenceEquals(owner,movies.BindPreparedMovie(surface,resource,true))&&owner.SourceEpoch>secondEpoch&&!owner.IsPlaying,"Stopped reload replaced owner");
        var liveEpoch=owner.SourceEpoch;movies.BeginBackendPlayback(owner,liveEpoch);
        var foreign=new Sys4RenderState();foreign.CreateTexture(surface,2,2,0);
        Check(!foreign.MovieState.BeginBackendPlayback(owner,liveEpoch),"Foreign owner callback accepted");
        var absentRejected=false;try{movies.BindPreparedMovie(surface+1,resource,true);}catch(InvalidOperationException){absentRejected=true;}
        Check(absentRejected&&movies.IsCurrentSource(owner,liveEpoch),"Failed prepared bind invalidated live source");
        Check(renderer.IsMoviePixelBindingCurrent(binding),"Status metadata invalidated allocation");
        var creates=renderer.TextureCreateCount;var next=renderer.BindMoviePixelSource(surface,"synthetic-source",binding.Key.PayloadSha256,resource);
        Check(next.Key.SurfaceGeneration>binding.Key.SurfaceGeneration&&renderer.TextureCreateCount==creates,"Rebind allocated surface or reused epoch");
        Check(!renderer.PublishMoviePixels(binding,binding.Key,original),"Old publisher survived rebind");
        Check(renderer.TryCopyMoviePixels(surface,copy)&&copy.SequenceEqual(original),"Rebind lost previous pixels");
        Check(renderer.PublishMoviePixels(next,next.Key,original),"Rebound publish failed");
        Check(renderer.RetireMoviePixels(next,2)&&renderer.TryCopyMoviePixels(surface,copy)&&copy.SequenceEqual(original),"Flag2 lost retained pixels");
        Check(!renderer.PublishMoviePixels(next,next.Key,original)&&renderer.QuerySurfaceMovieStatus(surface)==0,"Retired publisher/status survived");
        var clearing=renderer.BindMoviePixelSource(surface,"synthetic-source",next.Key.PayloadSha256,resource);
        Check(renderer.RetireMoviePixels(clearing,0)&&renderer.TryGetTexture(surface,out var cleared)&&cleared.SolidArgb==0&&renderer.TextureCreateCount==creates,"Completion did not clear transparent without delete");
        Check(!renderer.TryCopyMoviePixels(surface,copy),"Cleared movie payload survived");
        var lease=renderer.BindMoviePixelSource(surface,"synthetic-source",next.Key.PayloadSha256,resource);
        renderer.ReleaseTexture(surface);renderer.CreateTexture(surface,2,2,0);
        Check(!renderer.PublishMoviePixels(lease,lease.Key,original),"Released/reallocated publisher survived");
        Check(owner.IsRetired&&!owner.BackendInterfaceAvailable&&!movies.BeginBackendPlayback(owner,liveEpoch)&&!movies.StopBackendPlayback(owner,liveEpoch),"Retired owner callback survived release");
        var replacement=movies.BindPreparedMovie(surface,resource,true);
        Check(!ReferenceEquals(owner,replacement)&&replacement.SourceEpoch>liveEpoch&&movies.RetirementCount==1,"Recreated allocation resurrected retired owner");
        Check(!movies.StopBackendPlayback(owner,liveEpoch)&&movies.IsCurrentSource(replacement,replacement.SourceEpoch),"Old retirement stopped replacement");
        var fresh=renderer.BindMoviePixelSource(surface,"synthetic-source",next.Key.PayloadSha256,resource);
        var other=new Sys4RenderState();other.CreateTexture(surface,2,2,0);
        Check(!other.PublishMoviePixels(fresh,fresh.Key,original),"Foreign render owner accepted");
        renderer.PrepareScenarioSceneHandoff();renderer.RestoreScenarioFieldContext();
        Check(!renderer.PublishMoviePixels(fresh,fresh.Key,original),"Suspended publisher resurrected");
        return new{status="PASS",checks,contract="immutable-canonical-movie-pixels:publication-epochs:clear-retain-rebind-release-context"};
    }
}
