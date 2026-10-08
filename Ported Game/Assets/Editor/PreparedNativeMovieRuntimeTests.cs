using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class PreparedNativeMovieRuntimeTests
{
    private sealed class ModalInput:ISys4NativeFlaggedInputHost
    {
        internal int Polls;
        public uint ReadConsumingActionMask(){Polls++;return Polls==1?0x10u:0u;}
        public uint ReadHeldActionMask()=>throw new InvalidOperationException("Modal backend used held input.");
        public uint ReadFlaggedActionMask()=>throw new InvalidOperationException("Modal backend used skip input.");
        public void ConsumeEdges()=>throw new InvalidOperationException("Modal backend discarded pending bits.");
    }
    internal static void Run(string root,string output,IReadOnlyVfs vfs,Sys4Vm vm,
        Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
        Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,
        Sys4NativeRecordMatrices record,Func<bool> render,int restoreWidth,int restoreHeight,bool direct=false,bool modal=false)
    {
        const int width=304,height=304,slot=80;
        var helper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe");
        var checks=0;void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Canonical real movie runtime: "+label);}
        var rng=vm.RandomState;var textureCount=vm.RenderState.Textures.Count;var revision=vm.RenderState.MoviePixelRevision;
        var readback=new byte[width*height*4];var initial=new byte[readback.Length];
        for(var at=0;at<initial.Length;at++)initial[at]=unchecked((byte)(at*11+3));
        var maxFrame=0.0;var maxDetail="";var frames=0;var publications=0;var runs=0;var eofs=0;
        foreach(var flags in new[]{4,6})
        {
            // Separate prepared raster identities for delayed and direct Run cases in one process.
            var sourceKey=(ulong)((modal?11500:direct?10500:9500)+flags);
            raster.PrepareMutableSource(sourceKey,width,height,initial);var token=raster.PreparedSource(sourceKey);
            var geometry=sources.CaptureForSetup(slot,width,height,new Sys4NativeSourceRectangle(0,0,width,height));geometry.InitializeCreated(width,height,0);
            var payload=host.PrepareSourcePayload(sourceKey,token,width);host.BindSourcePayload(slot,payload,geometry);writer.BindForSetup(slot,geometry,payload);
            record.SetDraw(slot,0,0,width,height,0,0,0);
            var runtime=new Sys4PreparedBattleMovieRuntime(vm,vfs,helper,true,false);
            var clocks=0;runtime.EnableNativeGraphicsWait(()=>{clocks++;return 1000u;});runtime.EnableCanonicalPictures(sources,writer);
            try
            {
                var prepared=runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,width,height)});
                if(!prepared.Wait(10000))throw new TimeoutException("Canonical real movie preparation deadline");prepared.GetAwaiter().GetResult();
                var version=token.ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
                runtime.Load(13419,slot);
                Check(token.ContentVersion==version&&runtime.PublishedFrameCount==0,"decoded preroll does not invent native RenderSample/ready/texture mutation");
                raster.ReadSource(sourceKey,token,readback);Check(readback.AsSpan().SequenceEqual(initial),"existing texture survives native Load before real rendered callback");
                runtime.Configure(slot,flags,vm.AudioState);
                if(direct){
                    runtime.SubmitNativeDirectStart(slot,flags);
                    Check(runtime.DirectStartPending&&runtime.HasPendingHostWork,"direct Run uses explicit acknowledgment barrier");
                    var rejected=false;try{runtime.QueryNativeFrameSignals(out _,out _);}catch(InvalidOperationException){rejected=true;}
                    Check(rejected&&token.ContentVersion==version,"direct Run does not publish partial frame signals or fabricated preroll pixels");
                    var directDeadline=Stopwatch.StartNew();
                    while(!runtime.CompleteNativeDirectStart()){
                        if(directDeadline.ElapsedMilliseconds>10000)throw new TimeoutException("Direct native Run acknowledgment deadline");
                        Thread.Sleep(1);
                    }
                    Check(vm.RenderState.MovieState.TryGet(slot,out var directOwner)&&directOwner.IsPlaying&&directOwner.NativeRetainedFlags440==flags&&!directOwner.NativePendingStart424&&directOwner.NativeStart42C==0&&directOwner.NativeDelay428==0,"direct completed Run retains constructor scheduling fields and exact flags/status");
                    Check(vm.RenderState.MovieState.NativePresence9F6EC==1&&!runtime.DirectStartPending,"direct completion marks native presence before first movie manager pass");
                }else runtime.Schedule(slot,flags,0);
                var watch=Stopwatch.StartNew();var sawPending=false;var sawPicture=false;var barriers=0;
                var modalInput=new ModalInput();var modalCallbacks=new Sys4NativeInputCallbacks();modalCallbacks.AccumulatePendingMask(0x82);
                var modalSleeps=0;var modalPass=new Sys4NativeModalMoviePass(runtime,modalInput,modalCallbacks,()=>{Thread.Sleep(0);modalSleeps++;});
                var modalFlags=0x2040u;var modalCancelled=false;
                while(runtime.EofCount==0)
                {
                    var beforeRun=runtime.RunCount;var beforeEof=runtime.EofCount;
                    var began=Stopwatch.GetTimestamp();runtime.Update(0,true);
                    var updateMs=(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency;
                    if(runtime.HasPendingHostWork)
                    {
                        var rejected=false;try{runtime.QueryNativeFrameSignals(out _,out _);}catch(InvalidOperationException){rejected=true;}
                        Check(rejected,"real Run barrier rejects partial frame signals");barriers++;
                    }
                    else
                    {
                        runtime.QueryNativeFrameSignals(out var picture,out var busy);
                        Check(!busy,"serialized GPU publication completes before native copy sample");sawPicture|=picture;
                        sawPending|=((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending();
                        if(picture){Check(render(),"real callback/EOF canonical frame available in completed pass");frames++;}
                    }
                    var frameMs=(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency;
                    if(frameMs>maxFrame){maxFrame=frameMs;maxDetail="flags="+flags+" updateMs="+updateMs.ToString("R",CultureInfo.InvariantCulture)+" frameMs="+frameMs.ToString("R",CultureInfo.InvariantCulture)+" beforeRun="+beforeRun+" Run="+runtime.RunCount+" beforeEOF="+beforeEof+" EOF="+runtime.EofCount+" hostWork="+runtime.HasPendingHostWork;}
                    if(modal&&!modalCancelled&&sawPicture&&!runtime.HasPendingHostWork&&runtime.EofCount==0)
                    {
                        Check(((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending(),"real pre-EOF manager captures modal pending before click");
                        var cancelDeadline=Stopwatch.StartNew();var volume=vm.RenderState.MovieState.Movies[slot].RequestedSoundVolume;
                        while(true){
                            var modalBegan=Stopwatch.GetTimestamp();
                            var complete=modalPass.Advance(modalFlags,0,true,true,out modalFlags,out _);
                            var modalMs=(Stopwatch.GetTimestamp()-modalBegan)*1000.0/Stopwatch.Frequency;
                            if(modalMs>maxFrame){maxFrame=modalMs;maxDetail="native modal host pass flags="+flags+" completed="+complete+" frameMs="+modalMs.ToString("R",CultureInfo.InvariantCulture);}
                            if(complete)break;
                            Check(modalFlags==0x2040&&modalPass.Active,"real cancellation retains host flags across query/seek barrier");
                            if(cancelDeadline.ElapsedMilliseconds>10000)throw new TimeoutException("Native modal exact-stop seek acknowledgment deadline");
                            Thread.Sleep(1);
                        }
                        Check(modalFlags==0x2040&&modalInput.Polls==1&&modalCallbacks.PendingMask==0x82&&modalSleeps==1&&runtime.RunCount==1,"completed real modal cancellation preserves unrelated input/flags, one poll and no extra Run");
                        Check(vm.RenderState.MovieState.Movies[slot].RequestedSoundVolume==volume,"modal exact-stop cancellation does not apply effect mute");
                        modalCancelled=true;
                    }
                    if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Canonical real movie EOF deadline");
                    Thread.Sleep(1);
                }
                Check(sawPending&&sawPicture&&(direct||barriers>0)&&runtime.RunCount==1&&runtime.EofCount==1&&runtime.PublishedFrameCount>=(modal?1:2),
                    "real muted native Run, changing callbacks, captured wait and fresh EOF");
                Check(token.ContentVersion==version+(ulong)runtime.PublishedFrameCount+((flags&3)==2?0ul:1ul)&&
                    raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,
                    "one source publication per real callback and native EOF clear; no active upload/grid");
                raster.ReadSource(sourceKey,token,readback);
                if((flags&3)!=2)
                {
                    for(var at=0;at<readback.Length;at++)Check(readback[at]==0,"native non-retained EOF full transparent black");
                    Check(sources.TryReadCreatedFlag728(slot,out var created)&&created==1,"native EOF clear marks728");
                }
                else for(var at=3;at<readback.Length;at+=4)Check(readback[at]==255,"retained actual last RGB24 picture remains opaque");
                runtime.Update(0,true);runtime.QueryNativeFrameSignals(out var readyAfter,out var busyAfter);
                Check(!readyAfter&&!busyAfter&&!((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending(),"next retired-bank pass clears sampled signals");
                if(modal){
                    Check(modalCancelled&&modalPass.Advance(modalFlags,0,true,false,out modalFlags,out var serviced)&&serviced&&modalFlags==0x40&&modalSleeps==2&&modalInput.Polls==1,"actual EOF removes owner before next modal pass clears2000 with exact Sleep0");
                }
                var evidence=runtime.TimingEvidence;
                Check(evidence.Count==2&&evidence[0].StartsWith("movie_audio=load1:",StringComparison.Ordinal)&&evidence[1].StartsWith("movie_timing=load1:",StringComparison.Ordinal)&&evidence[1].Contains(direct?"start_clock0:delay0:":"start_clock1000:delay0:"),"deferred diagnostic evidence preserves exact direct/delayed onset fields and event order");
                publications+=runtime.PublishedFrameCount;runs+=runtime.RunCount;eofs+=runtime.EofCount;
            }
            catch(Exception error)
            {
                File.WriteAllText(Path.Combine(output,modal?"native-movie-modal359-failure.log":direct?"native-movie-direct358-failure.log":"native-movie-runtime-failure.log"),error.ToString());
                throw;
            }
            finally
            {
                var retirement=runtime.RetireAsync();if(!retirement.Wait(15000))throw new TimeoutException("Canonical real runtime retirement deadline");retirement.GetAwaiter().GetResult();
            }
        }
        File.WriteAllText(Path.Combine(output,modal?"native-movie-modal359-frame-max.log":direct?"native-movie-direct358-frame-max.log":"native-movie-runtime-frame-max.log"),maxDetail+" RNG="+(vm.RandomState==rng)+" textures="+(vm.RenderState.Textures.Count==textureCount)+" revision="+(vm.RenderState.MoviePixelRevision==revision));
        Check(maxFrame<=16.67&&vm.RandomState==rng&&vm.RenderState.Textures.Count==textureCount&&vm.RenderState.MoviePixelRevision==revision,
            "scoped completed real movie frame budget and unchanged RNG/legacy owners");
        record.SetDraw(64,0,0,restoreWidth,restoreHeight,0,0,0);
        File.WriteAllText(Path.Combine(output,modal?"native-movie-modal359-physical-tests.json":direct?"native-movie-direct358-physical-tests.json":"native-movie-runtime-physical-tests.json"),
            "{\"status\":\"PASS\",\"cases\":2,\"checks\":"+checks+",\"RunCount\":"+runs+",\"EofCount\":"+eofs+
            ",\"PublishedFrameCount\":"+publications+",\"renderedFrames\":"+frames+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameMaxMs\":"+maxFrame.ToString("R",CultureInfo.InvariantCulture)+
            ",\"modalCancellationCases\":"+(modal?2:0)+",\"scope\":\"Explicit prepared canonical runtime real muted native Run/callback/new-picture/interlock/wait/EOF retain-clear/next-pass retirement. Modal mode additionally tests actual fresh StopTime/exact-stop seek, input bit10 and retained-bank2000 release; host pass calls included in budget, async acknowledgment gaps separate. No VM20F installation, production236/factory/save/video/cadence/audio/full gameplay acceptance.\"}");
    }
}
