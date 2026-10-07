#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;

// Owned synthetic source/target fixture. No window, backbuffer or queued work
// is substituted for the corresponding unrecovered production owner.
internal static class PreparedSelectedTargetVmTests
{
    private sealed class Clock:ISys4RecordedHostClock
    {
        public ulong Time=>17;
        internal uint Tick=1000;internal int Samples;
        public uint Observe(Sys4ClockOperation operation)
        {if(operation==Sys4ClockOperation.Manager)return Tick;if(operation!=Sys4ClockOperation.ClockSample)throw new InvalidOperationException("Unexpected fixture clock operation");Samples++;return ++Tick;}
        public void Sleep(Sys4ClockOperation operation,int milliseconds)=>throw new InvalidOperationException("Unexpected fixture sleep");
        public bool ShortSleepCompleted()=>true;
    }
    private sealed class Input:ISys4NativeFlaggedInputHost
    {public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}}
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {public int ReadStoredBaseVolume()=>10000;public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException();public void StoreBaseVolume(int value)=>throw new InvalidOperationException();public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException();public void Start(int id,int loop)=>throw new InvalidOperationException();public bool IsPlaying()=>false;public void Stop()=>throw new InvalidOperationException();}
    private sealed class Host:ISys4NativeRangeRenderHost,ISys4NativeRawRecordOwner,ISys4NativeConfiguredViewOwner,ISys4NativeTargetClearHost
    {
        internal readonly Sys4NativeRecordRegistry Registry;internal readonly Sys4NativeGraphicsWaitState Manager;
        internal readonly Sys4PreparedTargetRaster Raster;internal readonly Sys4PreparedConfiguredViewHost View;
        internal readonly Sys4PreparedRecordRasterHost Draw;internal readonly Sys4PreparedNativeRenderTargets Targets;
        internal readonly Sys4NativeSurfaceTransitionQueue Queue;internal int Begins,Ends,Visits,QueueClears;
        internal Host(Sys4NativeRecordRegistry registry,Sys4NativeGraphicsWaitState manager,Sys4PreparedTargetRaster raster,Sys4PreparedConfiguredViewHost view,Sys4PreparedRecordRasterHost draw,Sys4PreparedNativeRenderTargets targets,Sys4NativeSurfaceTransitionQueue queue)
        {Registry=registry;Manager=manager;Raster=raster;View=view;Draw=draw;Targets=targets;Queue=queue;}
        public Sys4NativeRecordRegistry NativeRecordRegistry=>Registry;
        public Sys4NativeConfiguredViewState ConfiguredViewState=>View.State;
        public int SelectedTargetB548=>Targets.SelectedSourceId??throw new InvalidOperationException("No current physical target owner");
        public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return Raster.BeginScene();}
        public int PhysicalEndScene(){Ends++;return Raster.EndScene();}
        public void SelectTarget(int slot)
        {
            if(slot<0)throw new NotSupportedException("Backbuffer owner remains required");
            if(!Registry.Surfaces.TryReadTextSource(slot,out var geometry)||geometry==null)throw new InvalidOperationException("Missing canonical target source");
            Targets.Select(slot,geometry);
        }
        public void ClearSelectedTargetAndDepth()=>Targets.ClearSelected();
        // Explicit fixture has disabled outer matrix and empty native queue.
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>View.Update(Manager.ClockB56C);
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager)
        {if(!ReferenceEquals(manager,Manager)||clock!=Manager.ClockB56C||Queue.Count!=0)throw new NotSupportedException("Unexpected queue owner/work");}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)
        {if(!ReferenceEquals(manager,Manager)||clock!=Manager.ClockB56C)throw new InvalidOperationException("Draw clock/owner mismatch");Visits++;Draw.DrawForManager(id);}
        public void DrawOverlay()=>throw new NotSupportedException("Overlay owner remains required");
        public void PublishTarget38()=>throw new NotSupportedException("Window publication remains required");
        public void PresentBackbuffer()=>throw new NotSupportedException("Backbuffer presentation remains required");
        public void ClearQueuedWork(){if(Queue.Count!=0)throw new NotSupportedException("Queued work remains required");QueueClears++;}
    }
    internal static void Run(string output)
    {
        int checks=0,pixels=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Selected target VM304: "+message);}
        var headerBytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);headerBytes[32]=0x1c;var header=Sys4Header.Parse(headerBytes);
        Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
        Sys4Script Command(int op,int[] values)
        {var args=new Sys4Argument[values.Length];for(int n=0;n<args.Length;n++)args[n]=L(values[n]);return new Sys4Script(header,new[]{new Sys4Instruction(60,(uint)op,"owned-target",args)},64+8*args.Length);}
        var vm=new Sys4Vm();vm.TimerState.AdvanceHostTime(17);vm.EnableNativeInputBankShadow();vm.StartRootScript(Command(0x1f6,Array.Empty<int>()),"OWNED_TARGET.BIN");
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
        var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var state=new Sys4NativeConfiguredViewState(manager);var view=new Sys4PreparedConfiguredViewHost(state,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using(var raster=new Sys4PreparedTargetRaster())
        {
            const ulong scratchKey=900;const int ordinarySlot=71;const ulong ordinaryKey=971;
            var slots=new[]{70,72,73};var sizes=new[]{(64,256),(64,512),(1024,576)};
            raster.PrepareTarget(scratchKey,64,256);raster.PrepareNativeDepth(1024,576);
            var projection=new uint[16];Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,0,0,64,256);
            var sprite=new Sys4PreparedSpriteRasterHost(raster,scratchKey,raster.PreparedTarget(scratchKey),projection,16,10,identity,true);
            Sys4PreparedNativeRenderTargets? targets=null;
            Sys4NativeSpriteDrawFacts Capture(int id)=>new Sys4NativeSpriteDrawFacts(1,targets!.SelectedSourceId??throw new InvalidOperationException(),0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
            var draw=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,Capture);
            var writer=new Sys4PreparedNativeSurfaceWriter(registry.Surfaces,draw,raster);
            targets=new Sys4PreparedNativeRenderTargets(registry.Surfaces,draw,raster);
            var creator=new Sys4PreparedNativeSurfaceCreation(registry.Surfaces,draw,raster,writer,targets);
            creator.Prepare(ordinarySlot,8,8,ordinaryKey);
            for(int n=0;n<slots.Length;n++)
            {var key=(ulong)(970+n*2);creator.PrepareTarget32(slots[n],sizes[n].Item1,sizes[n].Item2,1,key,false);raster.SelectNativeTarget(key,raster.PreparedTarget(key));sprite.PrepareSelectedDestinationForSetup(key,raster.PreparedTarget(key));}
            registry.Surfaces.PrepareCreator(creator);registry.Surfaces.PrepareWriter(writer);
            var queue=new Sys4NativeSurfaceTransitionQueue(manager);var host=new Host(registry,manager,raster,view,draw,targets,queue);
            var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,host);
            var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);var clock=new Clock();
            vm.AttachRecordedNativePresentation(clock,new Input(),new Bgm(),()=>true,wait,queue,_=>throw new InvalidOperationException("Unexpected movie manager"),range);
            void Execute(int op,params int[] args)
            {vm.StartRootScript(Command(op,args),"OWNED_TARGET.BIN");var trace=vm.StepFrame(1);Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand,"actual command "+op.ToString("X")+" accepted: "+trace.StopLabel);}
            var rng=vm.RandomState;Execute(0x1f8,ordinarySlot,8,8,0);Execute(0x20b,ordinarySlot,0,0,8,8,255,0x31577b);
            Execute(0x1fb,1,ordinarySlot,0,0,8,8,2,3);
            var uploads=raster.SourcePreparationCount;var grids=draw.PreparedPayloadCount;
            for(int n=0;n<slots.Length;n++)
            {
                var key=(ulong)(970+n*2);var target=raster.PreparedTarget(key);var bytes=new byte[target.Width*target.Height*4];
                Execute(0x1f8,slots[n],target.Width,target.Height,1);Check(!raster.PreparedSource(key).PixelsDefined,"fresh target content remains undefined");
                Execute(0x20d,slots[n]);Check(host.SelectedTargetB548==slots[n],"actual20D updates same physical selected owner");
                Execute(0x20e);raster.ReadSource(key,raster.PreparedSource(key),bytes);for(int b=0;b<bytes.Length;b++)Check(bytes[b]==0,"actual20E defines same sampled target source");pixels+=target.Width*target.Height;
                Execute(0x1f4);var samples=clock.Samples;Execute(0x20c);Check(clock.Samples==samples&&manager.ClockB56C==clock.Tick&&manager.PreviousClockB570==vm.TimerState.NativeField55DF4,"atomic actual20C retains raw shared clock");Execute(0x1f5);
                raster.ReadSource(key,raster.PreparedSource(key),bytes);
                for(int y=0;y<target.Height;y++)for(int x=0;x<target.Width;x++)
                {var inside=x>=2&&x<10&&y>=3&&y<11;var at=(y*target.Width+x)*4;Check(bytes[at]==(inside?0x31:0)&&bytes[at+1]==(inside?0x57:0)&&bytes[at+2]==(inside?0x7b:0)&&bytes[at+3]==(inside?255:0),"actual full20C source pixels and destination position");}pixels+=target.Width*target.Height;
                var before=clock.Samples;Execute(0x20c);Check(clock.Samples==before+1,"unheld20C samples once");
            }
            Check(host.Begins==6&&host.Ends==6&&host.Visits==6&&host.QueueClears==6&&!manager.ManagerPassActive,"full frames use actual scene/view/record/tail lifecycle");
            Check(raster.SourcePreparationCount==uploads&&draw.PreparedPayloadCount==grids&&vm.RandomState==rng&&vm.RandomModuloCount==0,"active command sequence preserves upload/grid/RNG");
            Check(vm.RenderState.CurrentRenderTargetId==null&&vm.RenderState.PresentCount==0,"native commands never mutate legacy target/publication owner");
        }
        File.WriteAllText(Path.Combine(output,"prepared-selected-target-vm304-tests.json"),"{\"status\":\"PASS\",\"targets\":3,\"frames\":6,\"checks\":"+checks+",\"pixels\":"+pixels+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual canonical1F8/20B/1FB/20D/20E/full20C, selected projection, source-target pixels, atomic clock and physical lifecycle; empty queue/disabled outer matrix fixture. Window/backbuffer/queued transitions/save/factory/video/gameplay remain gates\"}");
    }
}
