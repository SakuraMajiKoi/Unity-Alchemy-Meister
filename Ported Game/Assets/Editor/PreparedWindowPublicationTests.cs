#nullable enable
using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class PreparedWindowPublicationTests
{
    private sealed class Host:ISys4NativeRangeRenderHost,ISys4NativeRawRecordOwner,ISys4NativeConfiguredViewOwner,ISys4NativeTargetClearHost
    {
        internal readonly Sys4NativeRecordRegistry Registry;internal readonly Sys4NativeGraphicsWaitState Manager;
        internal readonly Sys4PreparedTargetRaster Raster;internal readonly Sys4PreparedNativeRenderTargets Targets;
        internal readonly Sys4PreparedConfiguredViewHost View;internal readonly Sys4PreparedRecordRasterHost Draw;internal readonly Sys4NativeDeviceSceneState Scene;
        internal readonly Sys4PreparedWindowPublication Publication;internal readonly ulong BackbufferKey;internal readonly byte[] BeforePresent;
        internal bool Diagnostic=true;internal int Presents,Begins,Ends,Publications;
        private readonly Func<int> present,recover;private readonly Action<int> failure;
        internal Host(Sys4NativeRecordRegistry registry,Sys4NativeGraphicsWaitState manager,Sys4PreparedTargetRaster raster,Sys4PreparedNativeRenderTargets targets,Sys4PreparedConfiguredViewHost view,Sys4PreparedRecordRasterHost draw,Sys4NativeDeviceSceneState scene,ulong key,byte[] pixels,int width,int height)
        {Registry=registry;Manager=manager;Raster=raster;Targets=targets;View=view;Draw=draw;Scene=scene;BackbufferKey=key;BeforePresent=pixels;Publication=new Sys4PreparedWindowPublication(targets,raster,scene,draw,()=>width,()=>height);present=()=>{Presents++;return raster.PresentDeviceBackbuffer();};recover=()=>throw new NotSupportedException("Native reset owner remains required");failure=result=>throw new InvalidOperationException("Present HRESULT "+result);}
        public Sys4NativeRecordRegistry NativeRecordRegistry=>Registry;public Sys4NativeConfiguredViewState ConfiguredViewState=>View.State;
        public int SelectedTargetB548=>Targets.SelectedSourceId??throw new InvalidOperationException();public int OuterCompositeB61C=>0;public int DeviceMode48C=>1;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return Raster.BeginScene();}public int PhysicalEndScene(){Ends++;return Raster.EndScene();}
        public void SelectTarget(int id)=>Targets.SelectCurrent(id);public void ClearSelectedTargetAndDepth()=>Targets.ClearSelected();
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>View.Update(Manager.ClockB56C);public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){if(clock!=Manager.ClockB56C||!ReferenceEquals(manager,Manager))throw new InvalidOperationException();}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>Draw.DrawForManager(id);
        public void DrawOverlay()=>throw new NotSupportedException();public void PublishTarget38(){Publications++;Publication.Publish();}
        public void PresentBackbuffer(){if(Diagnostic)Raster.Read(BackbufferKey,BeforePresent);if(!Sys4NativeDevicePresent.Execute(Scene,present,recover,failure))throw new InvalidOperationException("Native window Present failed");}
        public void ClearQueuedWork(){}
    }
    internal static void Run(string output)
        =>Run(output,null);
    internal static void Run(string output,Sys4NativeDeviceParameters? parameters)
        =>Run(output,parameters,null);
    internal static void Run(string output,Sys4NativeDeviceParameters? parameters,int? scratchLevel)
    {
        int checks=0,pixels=0;double maxMs=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Window publication308: "+label);}
        var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
        var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var windowMatrix=(uint[])identity.Clone();var state=new Sys4NativeConfiguredViewState(manager);state.SetRange(1,1);state.SetTranslation(3,2,0);
        var view=new Sys4PreparedConfiguredViewHost(state,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using(var raster=parameters.HasValue?new Sys4PreparedTargetRaster(parameters.Value):new Sys4PreparedTargetRaster())
        {
            const ulong backbufferKey=100;var target=raster.PrepareDeviceBackbufferForSetup(backbufferKey);var width=target.Width;var height=target.Height;
            if(!parameters.HasValue)raster.PrepareNativeDepth(width,height);raster.SelectNativeTarget(backbufferKey,target);var projection=new uint[16];raster.CaptureSelectedProjectionForSetup(backbufferKey,target,projection);
            var sprite=new Sys4PreparedSpriteRasterHost(raster,backbufferKey,target,projection,16,10,identity,true);sprite.PrepareSelectedDestinationForSetup(backbufferKey,target);
            Sys4PreparedNativeRenderTargets? targets=null;
            Sys4NativeSpriteDrawFacts Capture(int id)=>new Sys4NativeSpriteDrawFacts(0,targets!.SelectedSourceId??throw new InvalidOperationException(),0,0,false,false,new Sys4NativeWindowGeometry(1,1,0,0,1,1),windowMatrix,identity,identity,identity);
            var draw=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,Capture);var writer=new Sys4PreparedNativeSurfaceWriter(registry.Surfaces,draw,raster);targets=new Sys4PreparedNativeRenderTargets(registry.Surfaces,draw,raster);targets.BindBackbufferForSetup(backbufferKey,target);
            var creator=new Sys4PreparedNativeSurfaceCreation(registry.Surfaces,draw,raster,writer,targets);
            // Explicit valid native kind2 fallback fixture exercises nonopaque
            // source alpha; real capability capture306 remains separate.
            var profile=parameters.HasValue?raster.CaptureNativeDeviceProfileForSetup(parameters.Value.Format):new Sys4NativeDeviceProfile(0,22,1,-1);var opaque=parameters.HasValue&&profile.OpaqueCapability464;
            if(scratchLevel.HasValue)
            {
                var plan=new Sys4NativeTargetBootstrap(profile,scratchLevel.Value,width,height,width,height,1);
                var bootstrap=new Sys4PreparedNativeScratchBootstrap(registry.Surfaces,draw,raster,targets,creator,plan,opaque,36,37,38);bootstrap.Initialize();
                Check(bootstrap.FieldB6C8==1&&bootstrap.FieldB6CC==1&&bootstrap.FieldB6D0==1&&targets.SelectedSourceId==-1,"native resource initialization flags and selected backbuffer");
                foreach(int slot in new[]{36,37,38})
                {
                    var source=raster.PreparedSource((ulong)slot);Check(registry.Surfaces.TryReadTextSource(slot,out var current)&&current!=null&&current.NativeKind418==(slot==38?2:plan.ScratchKind)&&current.Width==width&&current.Height==height,"canonical scratch/window geometry/kind");
                    Check(source.PixelsDefined==(slot==38)&&source.NativeRenderTargetKind==(slot==38?2:plan.ScratchKind),"only native window38 cleared; scratch contents remain undefined");
                    Check(registry.Surfaces.TryReadCreatedFlag728(slot,out var created)&&created==1&&registry.Surfaces.TryReadResourceIdentity(slot,out var resource)&&resource==-1,"native created/resource metadata");
                }
                bool rejected=false;try{bootstrap.Initialize();}catch(InvalidOperationException){rejected=true;}Check(rejected,"cold resource stage cannot overwrite retained epochs");
            }
            else{creator.PrepareTarget32(38,width,height,2,38,opaque);registry.Surfaces.PrepareCreator(creator);Check(registry.Surfaces.CreateForCommand(38,width,height,2),"native source38 creation");}
            raster.SelectNativeTarget(38,raster.PreparedTarget(38));sprite.PrepareSelectedDestinationForSetup(38,raster.PreparedTarget(38));targets.SelectCurrent(-1);
            var rgba=new byte[width*height*4];for(int n=0;n<rgba.Length;n+=4){var p=n/4;rgba[n]=(byte)(p*7+19);rgba[n+1]=(byte)(p*11+31);rgba[n+2]=(byte)(p*13+47);rgba[n+3]=(byte)(p*17);}
            raster.PrepareSource(80,width,height,Math.Max(width,height),rgba);var bounds=new Sys4NativeSourceRectangle(0,0,width,height);var geometry=registry.Surfaces.CaptureForSetup(80,width,height,bounds);draw.PrepareSource(80,80,raster.PreparedSource(80),Math.Max(width,height),geometry);
            registry.EnsureForCommand(1).SetDraw(80,0,0,width,height,0,0,0);
            var before=new byte[rgba.Length];var expected=new byte[rgba.Length];var scene=new Sys4NativeDeviceSceneState(0,0,0);
            var host=new Host(registry,manager,raster,targets,view,draw,scene,backbufferKey,before,width,height);var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,scene,manager,host);
            var revision=registry.StructuralRevision;var rng=vm.RandomState;manager.ObserveClock(1000);
            for(int sample=0;sample<4;sample++)
            {
                Array.Copy(identity,windowMatrix,16);float scale=sample==0?1:.5f,left=sample==0?0:2,top=sample==0?0:3;
                windowMatrix[0]=windowMatrix[5]=unchecked((uint)BitConverter.SingleToInt32Bits(scale));windowMatrix[12]=unchecked((uint)BitConverter.SingleToInt32Bits(left));windowMatrix[13]=unchecked((uint)BitConverter.SingleToInt32Bits(top));
                var clip=sample==2?new Sys4NativeSourceRectangle(3,2,width-4,height-3):sample==3?new Sys4NativeSourceRectangle(4,4,4,10):bounds;
                registry.Surfaces.WriteBoundsExisting(38,clip);targets.SelectCurrent(38);targets.ClearSelected();targets.SelectCurrent(-1);
                Check(range.ExecuteFrame(1000),"full range redirects38, renders, publishes and Presents");
                Check(targets.SelectedSourceId==-1&&scene.Active458==0&&scene.Nesting45C==0&&scene.Ended460==1&&!manager.ManagerPassActive,"window publication complete scene/target/manager tail");
                targets.SelectCurrent(-1);targets.ClearSelected();
                if(clip.Right>clip.Left&&clip.Bottom>clip.Top)
                    raster.RenderTarget(backbufferKey,38,new[]{new Sys4PreparedTargetRaster.Draw{Source=38,X=clip.Left,Y=clip.Top,Width=clip.Right-clip.Left,Height=clip.Bottom-clip.Top,Left=left+clip.Left*scale,Top=top+clip.Top*scale,M11=scale,M22=scale,Argb=uint.MaxValue,Blend=2}});
                raster.Read(backbufferKey,expected);for(int n=0;n<before.Length;n++)Check(before[n]==expected[n],"direct native window matrix/crop/copy equals independent physical quad; no inherited record translation");pixels+=width*height;
                raster.SelectTarget(backbufferKey); //Restore sampler state after independent reference draw.
                Check(registry.StructuralRevision==revision&&registry.Count==1,"direct source publication fabricates no retained record");
            }
            Array.Copy(identity,windowMatrix,16);registry.Surfaces.WriteBoundsExisting(38,bounds);host.Diagnostic=false;
            for(int n=0;n<32;n++)range.ExecuteFrame(1000);
            var uploads=raster.SourcePreparationCount;var grids=draw.PreparedPayloadCount;var times=new double[128];var allocated=GC.GetAllocatedBytesForCurrentThread();
            for(int n=0;n<times.Length;n++){var start=Stopwatch.GetTimestamp();range.ExecuteFrame(1000);times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            Check(GC.GetAllocatedBytesForCurrentThread()==allocated&&raster.SourcePreparationCount==uploads&&draw.PreparedPayloadCount==grids,"warm full range/window publication/actual Present zero allocation/upload/grid");Array.Sort(times);maxMs=times[times.Length-1];Check(maxMs<=16.67,"scoped complete window publication budget");
            Check(host.Presents==164&&host.Publications==164&&host.Begins==164&&host.Ends==164&&vm.RandomState==rng&&vm.RandomModuloCount==0&&registry.Count==1,"all complete native frames retain lifecycle and RNG");
        }
        var name=scratchLevel.HasValue?"prepared-native-scratch-bootstrap310-level"+scratchLevel.Value+"-tests.json":parameters.HasValue?"prepared-window-publication309-fullsize-tests.json":"prepared-window-publication308-tests.json";
        var scope=parameters.HasValue?"Full authored logical size and recovered windowed COPY/automatic D16 parameters, real captured464, full range/window publication/Present. Matrix/crop fixtures remain explicit; full startup/reset/source-font-clock save/factory/video/gameplay remain gates":"Recovered full range redirect38/direct publication/backbuffer/Present, window matrix/crop/ONE-ZERO and no inherited record transform. Explicit synthetic geometry/capability fallback; native startup/reset/source-font-clock save/factory/video/gameplay remain gates";
        if(scratchLevel.HasValue)scope="Actual shared canonical scratch36/37/window38 resource branch481D70, created metadata/undefined scratch versus cleared window and B6C8/B6CC/B6D0. Shader level"+scratchLevel.Value+". "+scope;
        File.WriteAllText(Path.Combine(output,name),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"comparisons\":4,\"warmFrames\":128,\"allocationBytes\":0,\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameMaxMs\":"+maxMs.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\""+scope+"\"}");
    }
}
