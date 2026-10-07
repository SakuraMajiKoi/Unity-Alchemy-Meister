#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedNativeBackbufferTests
{
    private sealed class Clock:ISys4RecordedHostClock
    {public ulong Time=>0;public uint Observe(Sys4ClockOperation operation)=>1000;public void Sleep(Sys4ClockOperation operation,int ms)=>throw new InvalidOperationException();public bool ShortSleepCompleted()=>true;}
    private sealed class Input:ISys4NativeFlaggedInputHost
    {public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}}
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {public int ReadStoredBaseVolume()=>10000;public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException();public void StoreBaseVolume(int value)=>throw new InvalidOperationException();public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException();public void Start(int id,int loop)=>throw new InvalidOperationException();public bool IsPlaying()=>false;public void Stop()=>throw new InvalidOperationException();}
    private sealed class Host:ISys4NativeRangeRenderHost,ISys4NativeRawRecordOwner,ISys4NativeConfiguredViewOwner,ISys4NativeTargetClearHost
    {
        internal readonly Sys4NativeRecordRegistry Registry;internal readonly Sys4NativeGraphicsWaitState Manager;internal readonly Sys4PreparedTargetRaster Raster;
        internal readonly Sys4PreparedNativeRenderTargets Targets;internal readonly Sys4PreparedConfiguredViewHost View;internal readonly Sys4PreparedRecordRasterHost Draw;internal readonly Sys4NativeDeviceSceneState Scene;
        internal readonly ulong BackbufferKey;internal readonly byte[] BeforePresent;internal int PresentCalls;internal string ClearOrder="";
        internal Host(Sys4NativeRecordRegistry registry,Sys4NativeGraphicsWaitState manager,Sys4PreparedTargetRaster raster,Sys4PreparedNativeRenderTargets targets,Sys4PreparedConfiguredViewHost view,Sys4PreparedRecordRasterHost draw,Sys4NativeDeviceSceneState scene,ulong key,byte[] pixels)
        {Registry=registry;Manager=manager;Raster=raster;Targets=targets;View=view;Draw=draw;Scene=scene;BackbufferKey=key;BeforePresent=pixels;}
        public Sys4NativeRecordRegistry NativeRecordRegistry=>Registry;public Sys4NativeConfiguredViewState ConfiguredViewState=>View.State;
        public int SelectedTargetB548=>Targets.SelectedSourceId??throw new InvalidOperationException("Unowned selected target");
        public int OuterCompositeB61C=>1;public int DeviceMode48C=>1;public int OverlayB634=>0;
        public int PhysicalBeginScene()=>Raster.BeginScene();public int PhysicalEndScene()=>Raster.EndScene();public void SelectTarget(int id)=>Targets.SelectCurrent(id);
        public void ClearSelectedTargetAndDepth(){ClearOrder+=SelectedTargetB548+",";Targets.ClearSelected();}
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>View.Update(Manager.ClockB56C);
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){if(!ReferenceEquals(manager,Manager)||clock!=Manager.ClockB56C)throw new InvalidOperationException();}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>Draw.DrawForManager(id);
        public void DrawOverlay()=>throw new NotSupportedException();public void PublishTarget38()=>throw new NotSupportedException("Window draw ownership remains required");
        public void PresentBackbuffer()
        {
            Raster.Read(BackbufferKey,BeforePresent); //Diagnostic capture BEFORE discard Present.
            if(!Sys4NativeDevicePresent.Execute(Scene,()=>{PresentCalls++;return Raster.PresentDeviceBackbuffer();},()=>throw new NotSupportedException("Native device reset remains required"),result=>throw new InvalidOperationException("Present HRESULT "+result)))throw new InvalidOperationException("Owned native Present failed");
        }
        public void ClearQueuedWork(){}
    }
    internal static void Run(string output)
    {
        int checks=0,pixels=0;void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("Backbuffer307: "+name);}
        const int lost=unchecked((int)0x88760868u);int calls=0,resets=0,failures=0;
        foreach(var state in new[]{new Sys4NativeDeviceSceneState(0,0,0),new Sys4NativeDeviceSceneState(1,2,1)})Check(!Sys4NativeDevicePresent.Execute(state,()=>{calls++;return 0;},()=>0,_=>failures++)&&calls==0,"native scene/ended guard before physical Present");
        var ended=new Sys4NativeDeviceSceneState(0,0,1);Check(Sys4NativeDevicePresent.Execute(ended,()=>{calls++;return 0;},()=>0,_=>failures++)&&calls==1&&ended.Ended460==1,"literal S_OK only and ended flag retained");
        calls=failures=0;Check(!Sys4NativeDevicePresent.Execute(ended,()=>{calls++;return 1;},()=>0,_=>failures++)&&calls==1&&failures==1,"positive nonzero Present result is native failure");
        calls=resets=0;Check(Sys4NativeDevicePresent.Execute(ended,()=>++calls<3?lost:0,()=>{resets++;return 0;},_=>throw new InvalidOperationException())&&calls==3&&resets==2,"lost device recovers/retries in native order");
        calls=resets=0;Check(!Sys4NativeDevicePresent.Execute(ended,()=>{calls++;return lost;},()=>{resets++;return 0;},_=>throw new InvalidOperationException())&&calls==10&&resets==10,"lost device bounded ten attempts");
        calls=resets=0;Check(!Sys4NativeDevicePresent.Execute(ended,()=>{calls++;return lost;},()=>{resets++;return 1;},_=>throw new InvalidOperationException())&&calls==1&&resets==1,"reset helper nonzero aborts immediately");
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[32]=0x1c;var header=Sys4Header.Parse(bytes);
        Sys4Script Command(int op,int[] values){var args=new Sys4Argument[values.Length];for(int n=0;n<args.Length;n++)args[n]=new Sys4Argument(0,unchecked((uint)values[n]));return new Sys4Script(header,new[]{new Sys4Instruction(60,(uint)op,"owned-backbuffer",args)},64+8*args.Length);}
        var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(Command(0x1f6,Array.Empty<int>()),"OWNED_BACKBUFFER.BIN");var rng=vm.RandomState;
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
        var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var stateView=new Sys4NativeConfiguredViewState(manager);var view=new Sys4PreparedConfiguredViewHost(stateView,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using(var raster=new Sys4PreparedTargetRaster())
        {
            const ulong backbufferKey=100;var target=raster.PrepareDeviceBackbufferForSetup(backbufferKey);raster.PrepareNativeDepth(target.Width,target.Height);
            raster.SelectNativeTarget(backbufferKey,target);var projection=new uint[16];raster.CaptureSelectedProjectionForSetup(backbufferKey,target,projection);
            var sprite=new Sys4PreparedSpriteRasterHost(raster,backbufferKey,target,projection,16,10,identity,true);sprite.PrepareSelectedDestinationForSetup(backbufferKey,target);
            Sys4PreparedNativeRenderTargets? targets=null;
            Sys4NativeSpriteDrawFacts Capture(int id)=>new Sys4NativeSpriteDrawFacts(1,targets!.SelectedSourceId??throw new InvalidOperationException(),0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
            var draw=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,Capture);var writer=new Sys4PreparedNativeSurfaceWriter(registry.Surfaces,draw,raster);targets=new Sys4PreparedNativeRenderTargets(registry.Surfaces,draw,raster);targets.BindBackbufferForSetup(backbufferKey,target);
            Check(!raster.HasPreparedSource(backbufferKey)&&target.Backbuffer&&target.AliasSource==null,"actual device backbuffer has no invented source texture");
            bool rejected=false;try{raster.PrepareTarget(backbufferKey,target.Width,target.Height);}catch(InvalidOperationException){rejected=true;}Check(rejected,"backbuffer owner cannot be replaced independently");
            var profile=raster.CaptureNativeDeviceProfileForSetup(raster.CaptureDeviceDisplayFormatForSetup());var creator=new Sys4PreparedNativeSurfaceCreation(registry.Surfaces,draw,raster,writer,targets);
            creator.PrepareTarget32(38,target.Width,target.Height,2,38,profile.OpaqueCapability464);creator.Prepare(80,4,4,80);registry.Surfaces.PrepareCreator(creator);registry.Surfaces.PrepareWriter(writer);targets.SelectCurrent(-1);
            var scene=new Sys4NativeDeviceSceneState(0,0,0);var before=new byte[target.Width*target.Height*4];var host=new Host(registry,manager,raster,targets,view,draw,scene,backbufferKey,before);
            var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,scene,manager,host);var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
            vm.AttachRecordedNativePresentation(new Clock(),new Input(),new Bgm(),()=>true,wait,queue,_=>throw new NotSupportedException(),range);
            void Execute(int op,params int[] values){vm.StartRootScript(Command(op,values),"OWNED_BACKBUFFER.BIN");var result=vm.StepFrame(1);Check(result.StopReason!=Sys4VmStopReason.InvalidOperand,"actual opcode "+op.ToString("X")+": "+result.StopLabel);}
            Execute(0x1f8,38,target.Width,target.Height,2);Execute(0x1f8,80,4,4,0);Execute(0x20b,80,0,0,4,4,255,0x31577b);Execute(0x1fb,1,80,0,0,4,4,2,3);
            foreach(int operand in new[]{-1,1000})
            {
                Execute(0x20d,operand);Check(targets.SelectedSourceId==-1,"actual unsigned backbuffer target operand uses actual surface");host.ClearOrder="";Execute(0x20e);Check(host.ClearOrder=="38,-1,"&&targets.SelectedSourceId==-1,"actual window20E native clear/restore sequence");
                raster.ReadSource(38,raster.PreparedSource(38),before);for(int n=0;n<before.Length;n++)Check(before[n]==(n%4==3&&profile.OpaqueCapability464?255:0),"window38 clears actual shared texture");pixels+=target.Width*target.Height;
                var version=raster.PreparedSource(38).ContentVersion;rejected=false;try{raster.RenderTarget(38,backbufferKey,new[]{new Sys4PreparedTargetRaster.Draw{Source=backbufferKey,Width=target.Width,Height=target.Height,M11=1,M22=1,Argb=uint.MaxValue}});}catch(InvalidOperationException){rejected=true;}
                Check(rejected&&raster.PreparedSource(38).ContentVersion==version&&targets.SelectedSourceId==-1,"backbuffer cannot masquerade as texture or mutate destination/selection");
                Execute(0x20c);for(int y=0;y<target.Height;y++)for(int x=0;x<target.Width;x++){var inside=x>=2&&x<6&&y>=3&&y<7;var at=(y*target.Width+x)*4;Check(before[at]==(inside?0x31:0)&&before[at+1]==(inside?0x57:0)&&before[at+2]==(inside?0x7b:0)&&before[at+3]==(inside||target.BackbufferFormat==22?255:0),"actual20C framebuffer BEFORE discard Present");}pixels+=target.Width*target.Height;
            }
            Check(host.PresentCalls==2&&scene.Ended460==1&&scene.Active458==0&&targets.SelectedSourceId==-1&&!manager.ManagerPassActive,"actual Present lifecycle and selected owner retained");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.RenderState.PresentCount==0&&vm.RenderState.CurrentRenderTargetId==null,"native backbuffer leaves RNG and legacy publication untouched");
        }
        File.WriteAllText(Path.Combine(output,"prepared-native-backbuffer307-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"presents\":2,\"scope\":\"Actual device backbuffer/current-surface identity, canonical20D/20E/full20C and before-discard pixels, native Present guards/retry order; synthetic outer1 fixture. Window38 draw/matrix/blend/native geometry/reset/bootstrap/save/factory/video/gameplay remain gates\"}");
    }
}
