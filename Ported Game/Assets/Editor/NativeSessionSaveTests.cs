using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSessionSaveTests
{
    private sealed class Host : ISys4NativeGraphicsOwnerHost,ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost,ISys4NativeBgmFadeBackend
    {
        internal uint Physical=1000;
        internal int Samples,InputQueries,AudioCalls,AppliedInputs,Restores,Releases;
        internal readonly List<uint> Sleeps=new();
        public Sys4NativeGraphicsWaitState GraphicsState {get;}
        public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
        internal readonly Sys4NativeDeviceInput Device=new(false,false);
        internal Host(Sys4Vm vm,bool fresh=false){GraphicsState=new(vm.TransitionState);ConfiguredViewState=fresh?new(GraphicsState):vm.RecoverStaticNativeViewPrefix(GraphicsState);}
        public bool BindingsAvailable=>Device.BindingsAvailable;
        public bool TryBindScanCode(int action,int scan,out string error)=>Device.TryBindScanCode(action,scan,out error);
        public bool TryBindMouse(int action,int index,out string error)=>Device.TryBindMouse(action,index,out error);
        internal uint Sample(){Samples++;var value=Physical;Physical+=16;return value;}
        public bool QueryGraphicsPending()=>GraphicsState.QueryPending();
        public bool QueryMoviesPending()=>false;
        public int ReadEffectSkipOnClick()=>0;
        public void RequestForceCompletion()=>GraphicsState.RequestForceCompletion();
        public void UpdateForcedManagers()=>throw new InvalidOperationException("No physical manager in idle save fixture");
        public void CompleteMovieEffects()=>throw new InvalidOperationException("No movie effects in idle save fixture");
        public int SelectedTargetB548=>-1;
        public int OuterCompositeB61C=>0;
        public int DeviceMode48C=>0;
        public int OverlayB634=>0;
        public int PhysicalBeginScene()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public int PhysicalEndScene()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void SelectTarget(int id)=>throw new InvalidOperationException("Idle save fixture must not select physical target");
        public void SaveAndResetOuterMatrix()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void RestoreOuterMatrix()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void UpdateConfiguredView()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void UpdateQueuedWork(uint now,Sys4NativeGraphicsWaitState state)=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void UpdateRecordAndDraw(int id,uint now,Sys4NativeGraphicsWaitState state)=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void DrawOverlay()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void PublishTarget38()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void PresentBackbuffer()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public void ClearQueuedWork()=>throw new InvalidOperationException("Idle save fixture must not rasterize");
        public uint ReadHeldActionMask(){InputQueries++;return 0;}
        public uint ReadFlaggedActionMask(){InputQueries++;return 0;}
        public uint ReadConsumingActionMask(){InputQueries++;return 0;}
        public uint ReadRawMouseHeldMask(){InputQueries++;return 0;}
        public void ConsumeEdges(){InputQueries++;}
        public void SuppressNextMouseEvent(){InputQueries++;}
        public int ReadStoredBaseVolume(){AudioCalls++;return 10000;}
        public void SetBaseAndPhysicalVolume(int volume){AudioCalls++;}
        public void StoreBaseVolume(int volume){AudioCalls++;}
        public void ApplyPhysicalVolume(int volume){AudioCalls++;}
        public void Start(int id,int loop){AudioCalls++;}
        public bool IsPlaying(){AudioCalls++;return false;}
        public void Stop(){AudioCalls++;}
    }
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        RunFreshBindings(vfs,output);
        var checks=0;var hosts=new List<Host>();var foreignRecords=false;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native session save: "+label);}
        WorkspaceNativePresentationBindings Factory(Sys4Vm vm,bool replay)
        {
            var host=new Host(vm){Physical=replay?4000000u:1000u};hosts.Add(host);
            var queue=new Sys4NativeSurfaceTransitionQueue(host.GraphicsState);
            var pass=new Sys4NativeRangeRenderPass(foreignRecords?new Sys4RenderState():vm.RenderState,new(0,0,0),host.GraphicsState,host);
            return new(host,queue,pass,_=>throw new InvalidOperationException("Idle save fixture must not prepare target"),
                host,host,()=>true,host.Sample,host.Sleeps.Add,()=>true,host.Sleeps.Add,
                _=>host.AppliedInputs++,()=>{if(host.GraphicsState.ManagerPassActive)throw new InvalidOperationException("Partial manager checkpoint");},
                ()=>host.Restores++,()=>host.Releases++);
        }
        GameSession Session()=>new(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true,NativePresentationFactory=Factory};
        var session=Session();WorkspaceSaveService.LoadQuick(session,vfs);
        var rng=session.Prologue!.Vm.RandomState;
        var activation=session.RecordedInputs.Count;var legacyTime=session.Prologue.Vm.TimerState.VirtualTimeMilliseconds;
        session.ApplyHostEvent(WorkspaceHostEventKind.ActivateNativePresentation);
        Check(session.NativeTimingJournal?.ActivationInput==activation&&session.Prologue.Vm.TimerState.VirtualTimeMilliseconds==legacyTime,"activation preserves clock origin and records boundary");
        Check(session.RecordedHostEvents.Last().Kind==WorkspaceHostEventKind.ActivateNativePresentation&&
            session.RecordedHostEvents.Last().InputIndex==activation&&hosts.Last().Samples==1&&hosts.Last().InputQueries==0&&hosts.Last().AudioCalls==0,"complete activation samples only initial clock and appends one event");
        for(var n=0;n<4;n++)Check(session.Tick(default).Status==GameTickStatus.Advanced,"idle recorded tick advances without legacy time injection");
        var live=hosts.Last();
        Check(live.AppliedInputs==4&&session.Prologue.Vm.RandomState==rng,"live input supplied once per tick; idle RNG unchanged");
        var saveRoot=Path.Combine(WorkspaceSaveService.SaveDirectory,"AgentTests","native-session-"+Directory.GetParent(output)!.Name+"-"+Path.GetFileName(output));Directory.CreateDirectory(saveRoot);
        var first=Path.Combine(saveRoot,"checkpoint.kps");var second=Path.Combine(saveRoot,"resaved.kps");
        if(File.Exists(first)||File.Exists(second))throw new InvalidOperationException("Fresh native save evidence required");
        WorkspaceSaveService.Save(session,vfs,first);
        using(var reader=new BinaryReader(File.OpenRead(first))){reader.ReadBytes(System.Text.Encoding.ASCII.GetByteCount("KAMIPORTSAVE"));reader.ReadInt32();Check(reader.ReadInt32()==5,"native checkpoint writes version5");}
        var final=session.Prologue.Vm.CaptureGlobalDataSnapshot();var savedTime=session.Prologue.Vm.TimerState.VirtualTimeMilliseconds;
        var samplesBefore=live.Samples;var inputsBefore=live.InputQueries;var audioBefore=live.AudioCalls;
        var restored=Session();WorkspaceSaveService.Load(restored,vfs,first);var fresh=hosts.Last();
        Check(restored.NativeTimingJournal!=null&&restored.Prologue!.Vm.TimerState.NativeClockEnabled,"fresh native checkpoint restores coupled policy");
        Check(restored.Prologue!.Vm.TimerState.VirtualTimeMilliseconds==savedTime&&restored.Prologue.Vm.RandomState==rng&&
            restored.Prologue.Vm.CaptureGlobalDataSnapshot().Integers.OrderBy(p=>p.Key).SequenceEqual(final.Integers.OrderBy(p=>p.Key)),"fresh clock and every global integer match checkpoint");
        Check(fresh.ConfiguredViewState.First428==live.ConfiguredViewState.First428&&fresh.ConfiguredViewState.Count42C==live.ConfiguredViewState.Count42C,
            "fresh version5 policy preserves reached prefix range without default reset");
        for(var n=0;n<185;n++)Check(fresh.ConfiguredViewState.RecordWord(4*n)==live.ConfiguredViewState.RecordWord(4*n),"fresh version5 static raw view word"+n);
        Check(fresh.Samples==1&&fresh.InputQueries==0&&fresh.AudioCalls==0&&fresh.AppliedInputs==0&&fresh.Restores==1,
            "replay uses no physical clock/input/audio calls; one sample and live restoration occur only after outcome validation");
        Check(live.Samples==samplesBefore&&live.InputQueries==inputsBefore&&live.AudioCalls==audioBefore,"fresh replay does not touch original live backend");
        WorkspaceSaveService.Save(restored,vfs,second);var twice=Session();WorkspaceSaveService.Load(twice,vfs,second);
        Check(twice.Prologue!.Vm.TimerState.VirtualTimeMilliseconds==savedTime&&twice.Prologue.Vm.RandomState==rng,
            "save immediately after rebase replays end-boundary observation without pause aging");
        var next=twice.Tick(default);Check(next.Status==GameTickStatus.Advanced&&hosts.Last().AppliedInputs==1,"restored stable proxies resume live recording");
        var missingFactory=new GameSession(vfs){InteractiveMessageWaits=true};var rejected=false;
        try{WorkspaceSaveService.Load(missingFactory,vfs,first);}catch(InvalidDataException error)when(error.Message.Contains("factory")){rejected=true;}
        Check(rejected&&missingFactory.Prologue==null,"version5 without complete prepared factory rejects before startup/replay");
        var invalid=Session();WorkspaceSaveService.LoadQuick(invalid,vfs);foreignRecords=true;
        var eventsBefore=invalid.RecordedHostEvents.Count;rejected=false;
        try{invalid.ApplyHostEvent(WorkspaceHostEventKind.ActivateNativePresentation);}catch(InvalidOperationException){rejected=true;}
        var invalidHost=hosts.Last();foreignRecords=false;
        Check(rejected&&!invalid.Prologue!.Vm.TimerState.NativeClockEnabled&&invalid.Prologue.Vm.CanPromoteNativeInputBank&&
            invalid.RecordedHostEvents.Count==eventsBefore&&invalid.NativeTimingJournal==null&&invalidHost.Samples==0&&
            invalidHost.InputQueries==0&&invalidHost.AudioCalls==0&&invalidHost.Releases==1,"invalid factory graph rejects before clock sample, activation event or partial publication and releases owner");
        invalid.ReturnToTitle();
        var clockObservations=session.NativeTimingJournal!.Count;
        session.ReturnToTitle();restored.ReturnToTitle();twice.ReturnToTitle();
        Check(hosts.All(h=>h.Releases==1),"session disposal releases each prepared owner exactly once");
        var report=new Report{checks=checks,activationInput=activation,inputs=session.RecordedInputs.Count,
            clockObservations=clockObservations,savePaths=new[]{first,second}};
#if UNITY_EDITOR
        var json=JsonUtility.ToJson(report,true);
#else
        var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true,IncludeFields=true});
#endif
        File.WriteAllText(Path.Combine(output,"native-session-save-tests.json"),json);
    }
    internal static void RunFreshBindings(IReadOnlyVfs vfs,string output)
    {
        var checks=0;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native stable input bindings355: "+label);}
        var header=Sys4Header.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
        var instructions=new[]{new Sys4Instruction(60,0x10c,"keyboard",new[]{new Sys4Argument(0,0),new Sys4Argument(0,0x1c)}),new Sys4Instruction(80,0x10b,"mouse",new[]{new Sys4Argument(0,1),new Sys4Argument(0,1)}),new Sys4Instruction(100,2,"return",Array.Empty<Sys4Argument>())};
        var script=new Sys4Script(header,instructions,104);
        (Sys4Vm Vm,Host Host,WorkspaceNativePresentationRuntime Runtime) Fresh(WorkspaceHostClockJournal replay=null){
            var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"OWNED_BINDING355.BIN");
            var host=new Host(vm,true);var queue=new Sys4NativeSurfaceTransitionQueue(host.GraphicsState);
            var range=new Sys4NativeRangeRenderPass(vm.RenderState,new(0,0,0),host.GraphicsState,host);
            var bindings=new WorkspaceNativePresentationBindings(host,queue,range,_=>throw new InvalidOperationException("No target in binding fixture"),host,host,()=>true,host.Sample,host.Sleeps.Add,()=>true,host.Sleeps.Add,_=>host.AppliedInputs++,()=>{},()=>host.Restores++,()=>host.Releases++);
            return(vm,host,new WorkspaceNativePresentationRuntime(vm,bindings,()=>0,replay));
        }
        var live=Fresh();
        Check(live.Runtime.BindingsAvailable,"stable live proxy exposes native binding owner");
        var trace=live.Vm.StepFrame(10);
        File.WriteAllText(Path.Combine(output,"native-session-bindings355-frontier.txt"),trace.StopReason+"/"+trace.FrameExecutedInstructionCount+"/"+trace.StopOpcode+"/"+trace.StopByteOffset+"/"+trace.StopLabel);
        Check(trace.StopReason==Sys4VmStopReason.Completed&&trace.FrameExecutedInstructionCount==3,"both native binding instructions complete through session proxy and authored return");
        Check(live.Host.Device.MouseBinding(1)==1&&live.Host.Device.VirtualKeyBinding(0x0d)==0,"native keyboard/mouse binding reaches same live device owner");
        var count=live.Runtime.Journal.Count;var rng=live.Vm.RandomState;
        live.Runtime.ReadHeldActionMask();
        var replay=Fresh(live.Runtime.Journal);
        Check(replay.Runtime.BindingsAvailable,"stable replay proxy exposes explicit fresh native binding owner");
        var replayTrace=replay.Vm.StepFrame(10);
        Check(replayTrace.StopReason==Sys4VmStopReason.Completed&&replayTrace.FrameExecutedInstructionCount==3,"replayed native bindings complete without physical observation");
        Check(replay.Host.Device.MouseBinding(1)==1&&replay.Host.Device.VirtualKeyBinding(0x0d)==0&&replay.Host.InputQueries==0&&replay.Host.Samples==0&&replay.Host.AudioCalls==0,"fresh replay mutates only reconstructed bindings; no physical input/clock/audio");
        replay.Runtime.ReadHeldActionMask();replay.Runtime.RequireConsumed();
        Check(replay.Host.InputQueries==0&&replay.Vm.RandomState==rng,"replayed held query consumes journal and preserves RNG");
        Check(!replay.Runtime.TryBindScanCode(0,0x0d,out _)&&replay.Runtime.Journal.Count==live.Runtime.Journal.Count,"unknown native scan remains unsupported without new observations");
        replay.Runtime.Resume();
        Check(!replay.Runtime.IsReplay&&replay.Host.Restores==1&&replay.Host.Samples==1&&replay.Runtime.BindingsAvailable,"rebase restores live binding proxy without losing device owner");
        Check(replay.Runtime.TryBindMouse(2,0,out _)&&replay.Host.Device.MouseBinding(0)==2,"resumed proxy binds same fresh device owner");
        Check(live.Host.Device.MouseBinding(0)!=2&&live.Runtime.Journal.Count>=count,"replay/resume never mutate original live binding owner");
        live.Runtime.Dispose();replay.Runtime.Dispose();
        var rejected=false;try{replay.Runtime.TryBindMouse(0,0,out _);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&live.Host.Releases==1&&replay.Host.Releases==1,"retired binding proxy rejects mutation and releases once");
        File.WriteAllText(Path.Combine(output,"native-session-bindings355-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Fresh owned binding-only VM through stable session proxy; native10B/10C live/replay/resume, separate reconstructed device owner, no replay physical polling/RNG or guessed timestamps. Synthetic clock1000 fixture, no native checkpoint/gameplay acceptance\"}");
    }
    [Serializable] private sealed class Report
    {
        public string status="PASS",scope="Version5 activation, static raw view-prefix recovery and fresh idle replay with strict non-rendering host; legacy v1-v4 retained; no retained B5D0/window/production graphics/movie/audio acceptance";
        public int checks,activationInput,inputs,clockObservations;
        public string[] savePaths=Array.Empty<string>();
    }
}
