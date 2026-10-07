using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class PreparedNativeMovieVmTests
{
    internal static void Run(string root,string output,IReadOnlyVfs vfs,Sys4Vm vm,
        Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
        Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,
        int restoreWidth,int restoreHeight)
    {
        const int slot=80,width=304,height=304;
        var checks=0;void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Native movie VM: "+label);}
        var header=Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN"));
        Sys4Argument L(int n)=>new Sys4Argument(0,unchecked((uint)n));
        Sys4VmTrace Execute(int opcode,params Sys4Argument[] args)
        {
            var instruction=new Sys4Instruction(60,(uint)opcode,"numeric-movie-owner",args);
            vm.StartRootScript(new Sys4Script(header,new[]{instruction},64+args.Length*8),"NATIVE_MOVIE_OWNER_FIXTURE.BIN");
            var watch=Stopwatch.StartNew();Sys4VmTrace trace;
            do
            {
                trace=vm.StepFrame(1);
                if(trace.FrameExecutedInstructionCount!=0||trace.StopReason!=Sys4VmStopReason.Waiting)return trace;
                if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Native movie VM instruction deadline");
                Thread.Sleep(1);
            }while(true);
        }
        void Good(int opcode,params Sys4Argument[] args)
        {
            var trace=Execute(opcode,args);
            Check(trace.FrameExecutedInstructionCount==1&&trace.StopReason!=Sys4VmStopReason.InvalidOperand&&
                trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,"actual native movie/source instruction executes");
        }
        var rng=vm.RandomState;var textureCount=vm.RenderState.Textures.Count;var revision=vm.RenderState.MoviePixelRevision;
        var previousRuntime=vm.MovieRuntime;
        var bytes=new byte[width*height*4];for(var n=0;n<bytes.Length;n++)bytes[n]=unchecked((byte)(n*13+9));
        raster.PrepareMutableSource(9800,width,height,bytes);var token=raster.PreparedSource(9800);
        var geometry=sources.CaptureForSetup(slot,width,height,new Sys4NativeSourceRectangle(0,0,width,height));geometry.InitializeCreated(width,height,0);
        var payload=host.PrepareSourcePayload(9800,token,width);host.BindSourcePayload(slot,payload,geometry);writer.BindForSetup(slot,geometry,payload);
        var released=0;var releaseVersion=0ul;
        sources.CaptureReleaseFactsForSetup(slot,-1,1,null,()=>
        {
            Check(!vm.RenderState.MovieState.TryGet(slot,out _)&&geometry.TryReadMovieStatus(out var status)&&status==0,
                "movie owner/status retired before source destructor");
            releaseVersion=token.ContentVersion;released++;host.RetireSourceBinding(slot,geometry);
        });
        var helper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe");
        var runtime=new Sys4PreparedBattleMovieRuntime(vm,vfs,helper,true,false);
        runtime.EnableNativeGraphicsWait(()=>1000u);runtime.EnableCanonicalPictures(sources,writer);
        vm.MovieRuntime=runtime;
        try
        {
            var preparation=runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,width,height)});
            if(!preparation.Wait(10000))throw new TimeoutException("Native movie VM preparation deadline");preparation.GetAwaiter().GetResult();
            var destination=new Sys4Argument(3,230);
            Good(0x23a,destination,L(slot));Check(vm.TryGetGlobalInteger(230,out var initial)&&initial==0&&vm.EntryControlState.Progress==5,"actual23A fresh source boolean/progress");
            var version=token.ContentVersion;
            Good(0x236,L(13419),L(slot),L(4),L(0));
            Check(vm.EntryControlState.Progress==9&&runtime.LoadCount==1&&token.ContentVersion==version&&
                vm.RenderState.MovieState.TryGet(slot,out var owner)&&owner.ResourceId==13419&&owner.NativePendingStart424,
                "actual236 same raw destination/owner/progress/read order and no preroll texture publication");
            Check(runtime.LoadedPayloadSha256(13419,slot)==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"actual236 effective VFS identity");
            Check(vm.RenderState.MovieState.NativePresence9F6EC==1,"actual236 sets native global presence after schedule");
            var watch=Stopwatch.StartNew();
            while(runtime.PublishedFrameCount==0||runtime.HasPendingHostWork)
            {
                runtime.Update(0,true);if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Native movie VM first frame deadline");Thread.Sleep(1);
            }
            Good(0x23a,destination,L(slot));
            Check(vm.TryGetGlobalInteger(230,out var active)&&active==1&&geometry.TryReadMovieStatus(out var status)&&status==1,
                "actual23A reads canonical destination42C after completed native Run");
            //Held B638 keeps source allocation but never prevents movie-first
            //detachment. Callback must not take manager EOF's pixel-clear path.
            var beforeRelease=token.ContentVersion;
            Good(0x1fa,L(slot));
            Check(!vm.RenderState.MovieState.TryGet(slot,out _)&&sources.IsCurrent(slot,geometry)&&
                geometry.TryReadMovieStatus(out status)&&status==0&&token.ContentVersion<=beforeRelease+1,
                "actual1FA movie first despite held source; no extra transparent EOF fill");
            Check(vm.RenderState.MovieState.NativePresence9F6EC==1,"source detachment does not retroactively clear manager presence");
            runtime.Update(0,true);
            Check(!runtime.HasPendingHostWork&&vm.RenderState.MovieState.NativePresence9F6EC==0,"following empty native scan clears retained presence");
            Good(0x23a,destination,L(slot));Check(vm.TryGetGlobalInteger(230,out active)&&active==0,"actual23A held allocation has stopped status");
            var retained=new byte[bytes.Length];raster.ReadSource(9800,token,retained);
            for(var at=3;at<retained.Length;at+=4)Check(retained[at]==255,"source detachment preserves actual opaque movie pixels; no EOF clear");
            sources.CaptureReleaseFactsForSetup(slot,-1,0,null,()=>
            {
                Check(!vm.RenderState.MovieState.TryGet(slot,out _)&&geometry.TryReadMovieStatus(out var stopped)&&stopped==0,"source destruction observes retired movie/status");
                releaseVersion=token.ContentVersion;released++;host.RetireSourceBinding(slot,geometry);
            });
            Good(0x1fa,L(slot));
            Check(released==1&&token.ContentVersion==releaseVersion&&sources.TryReadTextSource(slot,out var removed)&&removed==null,
                "actual1FA releases unlocked source exactly once without post-detach mutation");
            Good(0x23a,destination,L(slot));Check(vm.TryGetGlobalInteger(230,out active)&&active==0,"actual23A null source returns0");
            var invalid=Execute(0x236,L(13419),L(slot),L(4),L(0));
            Check(invalid.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==9&&
                vm.RenderState.MovieState.TryGet(slot,out var empty)&&empty.ResourceId==0&&!empty.BackendInterfaceAvailable,
                "actual236 absent destination fails after native owner allocation, before resource/load");
            vm.RenderState.MovieState.Retire(slot);
        }
        finally
        {
            var retirement=runtime.RetireAsync();if(!retirement.Wait(15000))throw new TimeoutException("Native movie VM retirement deadline");retirement.GetAwaiter().GetResult();
            vm.MovieRuntime=previousRuntime;
        }
        Check(vm.RandomState==rng&&vm.RenderState.Textures.Count==textureCount&&vm.RenderState.MoviePixelRevision==revision,
            "actual movie/source commands preserve RNG and legacy textures");
        //297: actual created-source replacement while a real movie is active.
        //Preparation owns GPU allocation; native1F8 leaves contents undefined.
        //A complete real RGB24 callback defines them without invented clear.
        var replacementChecks=0;void Replacement(bool yes,string label){replacementChecks++;if(!yes)throw new InvalidOperationException("Native movie recreate: "+label);}
        var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer);
        creator.Prepare(slot,width,height,9801);sources.PrepareCreator(creator);
        sources.CaptureReleaseFactsForSetup(slot,-1,0,null,null);
        var replacementRuntime=new Sys4PreparedBattleMovieRuntime(vm,vfs,helper,true,false);
        replacementRuntime.EnableNativeGraphicsWait(()=>1000u);replacementRuntime.EnableCanonicalPictures(sources,writer);
        vm.MovieRuntime=replacementRuntime;
        try
        {
            var preparation=replacementRuntime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,width,height)});
            if(!preparation.Wait(10000))throw new TimeoutException("Native recreate preparation deadline");preparation.GetAwaiter().GetResult();
            Good(0x1f8,L(slot),L(width),L(height),L(0));
            var createdToken=raster.PreparedSource(9801);var uploadCount=raster.SourcePreparationCount;var gridCount=host.PreparedPayloadCount;
            for(var cycle=0;cycle<2;cycle++)
            {
                Replacement(sources.TryReadTextSource(slot,out var current)&&current!=null&&current.TryReadMovieStatus(out var status)&&status==0&&!createdToken.PixelsDefined,
                    "actual1F8 fresh source42C0 and undefined native allocation");
                var version=createdToken.ContentVersion;
                Good(0x236,L(13419),L(slot),L(4),L(0));
                Replacement(!createdToken.PixelsDefined&&createdToken.ContentVersion==version,"actual236 never invents decoded preroll content");
                Replacement(vm.RenderState.MovieState.TryGet(slot,out var movie),"new current movie owner exists");
                var sourceEpoch=movie.SourceEpoch;
                var oldKey=new Sys4PreparedMovieFrames.Identity("recreate-owned-fixture",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419,slot,sourceEpoch,width,height);
                var oldPicture=new Sys4PreparedNativeMoviePicture(vm,movie,sources,current!,writer,oldKey,width,height);
                var published=replacementRuntime.PublishedFrameCount;var watch=Stopwatch.StartNew();
                while(replacementRuntime.PublishedFrameCount==published||replacementRuntime.HasPendingHostWork)
                {
                    replacementRuntime.Update(0,true);if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Native recreate first callback deadline");Thread.Sleep(1);
                }
                Replacement(createdToken.PixelsDefined&&current!.TryReadMovieStatus(out status)&&status==1,"real complete callback defines created content after native Run");
                var opaque=new byte[bytes.Length];raster.ReadSource(9801,createdToken,opaque);
                for(var at=3;at<opaque.Length;at+=4)Replacement(opaque[at]==255,"created source receives real complete opaque RGB24 sample");
                Good(0x1f8,L(slot),L(width),L(height),L(0));
                Replacement(movie.IsRetired&&!vm.RenderState.MovieState.TryGet(slot,out _)&&!sources.IsCurrent(slot,current!),
                    "actual1F8 detaches movie before replacing destination allocation owner");
                Replacement(sources.TryReadTextSource(slot,out var next)&&next!=null&&!ReferenceEquals(next,current)&&next.TryReadMovieStatus(out status)&&status==0&&!createdToken.PixelsDefined,
                    "replacement has fresh geometry/status and undefined contents without EOF fill");
                var after=createdToken.ContentVersion;
                Replacement(!oldPicture.PublishRgb24(oldKey,opaque)&&createdToken.ContentVersion==after,
                    "late callback from replaced movie/source epoch cannot mutate recycled GPU allocation");
                Replacement(raster.SourcePreparationCount==uploadCount&&host.PreparedPayloadCount==gridCount,
                    "prepared source replacement creates no active GPU texture/upload/grid");
            }
            Replacement(replacementRuntime.LoadCount==2&&replacementRuntime.RunCount==2&&replacementRuntime.EofCount==0,
                "two actual loads and native starts; explicit replacement never counts manager EOF");
            sources.TryReadTextSource(slot,out var finalGeometry);
            sources.CaptureReleaseFactsForSetup(slot,-1,0,null,()=>host.RetireSourceBinding(slot,finalGeometry!));
            Good(0x1fa,L(slot));Replacement(sources.TryReadTextSource(slot,out var absent)&&absent==null,"final created source released");
        }
        finally
        {
            var retirement=replacementRuntime.RetireAsync();if(!retirement.Wait(15000))throw new TimeoutException("Native recreate retirement deadline");retirement.GetAwaiter().GetResult();
            vm.MovieRuntime=previousRuntime;
        }
        Replacement(vm.RandomState==rng&&vm.RenderState.Textures.Count==textureCount&&vm.RenderState.MoviePixelRevision==revision,
            "replacement cycles preserve RNG and legacy texture state");
        File.WriteAllText(Path.Combine(output,"native-movie-recreate-physical-tests.json"),"{\"status\":\"PASS\",\"cases\":2,\"checks\":"+replacementChecks+",\"opaquePixels\":184832,\"LoadCount\":"+replacementRuntime.LoadCount+",\"RunCount\":"+replacementRuntime.RunCount+",\"EofCount\":"+replacementRuntime.EofCount+",\"scope\":\"Actual1F8/236 replacement with real muted RGB24 callbacks, fresh42C/undefined content, epoch rejection and no active upload/grid. Live236 reload without destruction, factory/save/video/full gameplay remain separate.\"}");
        record.SetDraw(64,0,0,restoreWidth,restoreHeight,0,0,0);
        File.WriteAllText(Path.Combine(output,"native-movie-vm-physical-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"sourceDestructors\":"+released+",\"scope\":\"Actual canonical236/23A/1FA native progress/source42C/null bool/movie-first locked and unlocked destruction. Real muted first callback and joined cleanup. Production factory/save/video/gameplay separate.\"}");
    }
}
