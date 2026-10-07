using System;
using System.IO;
using System.Collections.Generic;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static partial class NativeConfiguredViewVmTests
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 10000;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;}public void StoreBaseVolume(int volume){Calls++;}
        public void ApplyPhysicalVolume(int volume){Calls++;}public void Start(int soundId,int loopMode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}public void Stop(){Calls++;}
    }
    private sealed class RangeHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        internal readonly Sys4PreparedConfiguredViewHost View;internal readonly Sys4NativeGraphicsWaitState Manager;
        public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
        public Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
        internal int Begins,Visits;
        internal RangeHost(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry? records=null)
        {View=view;Manager=manager;ConfiguredViewState=state;NativeRecordRegistry=records;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return 0;}public int PhysicalEndScene()=>0;
        public void SelectTarget(int id)=>throw new InvalidOperationException("Unexpected synthetic target selection");
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView(){Visits++;View.Update(Manager.ClockB56C);}
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new InvalidOperationException("Unexpected synthetic record draw");
        public void DrawOverlay()=>throw new InvalidOperationException("Unexpected overlay");
        public void PublishTarget38()=>throw new InvalidOperationException("Unexpected target publication");
        public void PresentBackbuffer()=>throw new InvalidOperationException("Unexpected window presentation");
        public void ClearQueuedWork(){}
    }
    private static void RunRecordLifecycle(Sys4Header header,string output)
    {
        var checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native lifecycle VM: "+message);}
        Sys4Argument L(int v)=>new Sys4Argument(0,unchecked((uint)v));
        Sys4Script Script(int opcode,params Sys4Argument[] args)=>new Sys4Script(header,new[]{new Sys4Instruction(60,(uint)opcode,"numeric-record",args)},64+8*args.Length);
        foreach(var opcode in new[]{0x1f7,0x21d,0x214})
        {
            var vm=new Sys4Vm();vm.RenderState.Draw(1,7,0,0,1,1,0,0);var rng=vm.RandomState;
            vm.StartRootScript(Script(opcode,new Sys4Argument(99,0),new Sys4Argument(98,0)),"NATIVE_RECORD_OPERAND_ORDER.BIN");var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x62"),"second operand evaluated before first");
            Check(vm.EntryControlState.Progress==5&&vm.RenderState.TryGetLayer(1,out _),"progress published before failure; no record mutation");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"invalid record command preserves RNG");
        }
        var query=new Sys4Vm();query.StartRootScript(Script(0x215,L(0),new Sys4Argument(98,0)),"NATIVE_RECORD_QUERY_ORDER.BIN");query.StepFrame(1);
        Check(query.EntryControlState.Progress==5,"query progress precedes failed source evaluation");
        foreach(var count in new[]{int.MinValue,-1,0,1,2,int.MaxValue})
        {
            var vm=new Sys4Vm();vm.RenderState.Draw(int.MaxValue,7,0,0,1,1,0,0);vm.RenderState.Draw(int.MinValue,9,0,0,1,1,0,0);
            vm.SceneEntityState.SetScalar(int.MaxValue,7);vm.SceneEntityState.SetScalar(int.MinValue,9);
            vm.StartRootScript(Script(0x1f7,L(int.MaxValue),L(count)),"NATIVE_RECORD_SIGNED_ERASE.BIN");vm.StepFrame(1);
            Check(vm.RenderState.TryGetLayer(int.MaxValue,out _)==(count>1),"max key count<=1 erases once; wrapped positive range empty");
            Check(vm.SceneEntityState.TryGet(int.MaxValue,out _)==(count>1),"all scene fields match signed range");
            Check(vm.RenderState.TryGetLayer(int.MinValue,out _)&&vm.SceneEntityState.TryGet(int.MinValue,out _),"wrapped lower key never erased");
        }
        var normal=new Sys4Vm();foreach(var key in new[]{-3,-2,-1,0}){normal.RenderState.Draw(key,7,0,0,1,1,0,0);normal.SceneEntityState.SetScalar(key,7);}
        normal.StartRootScript(Script(0x1f7,L(-2),L(2)),"NATIVE_RECORD_NORMAL_ERASE.BIN");normal.StepFrame(1);
        Check(normal.RenderState.TryGetLayer(-3,out _)&&!normal.RenderState.TryGetLayer(-2,out _)&&!normal.RenderState.TryGetLayer(-1,out _)&&normal.RenderState.TryGetLayer(0,out _),"normal half-open signed erase");
        var missing=new Sys4Vm();missing.StartRootScript(Script(0x21d,L(99),L(2)),"NATIVE_RECORD_MISSING_COPY.BIN");var result=missing.StepFrame(1);
        Check(result.StopReason!=Sys4VmStopReason.InvalidOperand&&missing.EntryControlState.Progress==5&&missing.RenderState.LayerCopyFailureCount==1&&!missing.RenderState.TryGetLayer(2,out _),"missing copy remains nonfatal without destination");
        File.WriteAllText(Path.Combine(output,"native-record-lifecycle-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Actual VM operand/progress/error ordering and signed retirement; native raw production graph not installed\"}");
    }
    internal static void Run(Sys4Header header,string output)
    {
        RunNativePresentationCommands(header,output);
        RunWitnessedRawPrefix(header,output);
        RunRawRecordCommands(header,output);
        RunRecordLifecycle(header,output);
        int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native view VM: "+label);}
        uint Raw(float x)=>(uint)BitConverter.SingleToInt32Bits(x);
        Sys4Argument L(int x)=>new Sys4Argument(0,unchecked((uint)x));
        Sys4Argument F(float x)=>new Sys4Argument(1,Raw(x));
        Sys4Script Script(params (int opcode,Sys4Argument[] args)[] commands)
        {
            var instructions=new List<Sys4Instruction>();var at=60;
            foreach(var command in commands){instructions.Add(new Sys4Instruction(at,(uint)command.opcode,"numeric-view",command.args));at+=4+8*command.args.Length;}
            instructions.Add(new Sys4Instruction(at,2,"end",Array.Empty<Sys4Argument>()));
            return new Sys4Script(header,instructions.ToArray(),at+4);
        }
        var script=Script((0x229,new[]{L(-5),L(9),F(10.25f),F(20.5f),L(0)}),
            (0x22a,new[]{L(150),L(125),L(100)}),(0x22c,new[]{F(5.25f),L(-7),L(0)}),
            (0x22d,new[]{L(40),L(300),F(75),L(50),L(100)}),(0x22f,new[]{L(0),L(700),F(100.5f),L(30),L(0)}),
            (0x222,new[]{L(-5),L(9)}));
        var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"NATIVE_VIEW_VM.BIN");
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var state=new Sys4NativeConfiguredViewState(manager);
        var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?Raw(1):0;
        var window=new Sys4PreparedWindowPivotHost(state,manager,()=>1,
            ()=>throw new InvalidOperationException("Outer fixture unexpectedly queried selected target"),
            ()=>throw new InvalidOperationException("Outer fixture unexpectedly queried physical window"));
        var prepared=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(state,manager,identity,window);
        var rangeHost=new RangeHost(prepared,manager,state);
        var range=new Sys4NativeRangeRenderPass(vm.RenderState,new Sys4NativeDeviceSceneState(0,0,0),manager,rangeHost);
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
        var physicalBgm=new Bgm();var physicalClockCalls=0;
        var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>{physicalClockCalls++;return 1000u;},_=>throw new InvalidOperationException("Unexpected sleep"));
        var clock=journal.Bind(()=>0);var input=(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input());
        var bgm=journal.BindBgm(()=>0,physicalBgm);var beforeClock=physicalClockCalls;
        var foreignState=new Sys4NativeConfiguredViewState(new Sys4NativeGraphicsWaitState());
        var foreign=new Sys4NativeRangeRenderPass(vm.RenderState,new Sys4NativeDeviceSceneState(0,0,0),manager,new RangeHost(prepared,manager,foreignState));
        var rejected=false;
        try{vm.AttachRecordedNativePresentation(clock,input,bgm,()=>true,wait,queue,_=>{},foreign);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&!vm.TimerState.NativeClockEnabled&&vm.AudioState.NativeBgm==null&&physicalClockCalls==beforeClock&&physicalBgm.Calls==0,"foreign embedded view rejected atomically before physical callbacks");
        vm.AttachRecordedNativePresentation(clock,input,bgm,()=>true,wait,queue,_=>{},range);
        Check(vm.TimerState.NativeClockEnabled&&physicalClockCalls==beforeClock&&physicalBgm.Calls==0,"complete range/view bundle publishes without callbacks");
        var rng=vm.RandomState;
        vm.StepFrame(1);Check(state.First428==-5&&state.Count42C==9&&state.RecordWord(0x18)==Raw(10.25f)&&state.RecordWord(0x1c)==Raw(20.5f)&&vm.FieldRenderState.ViewSetupCount==0,"actual229 native numeric pivot and separate owner");
        vm.StepFrame(1);Check(state.RecordWord(0x6c)==Raw(1.5f)&&state.RecordWord(0x80)==Raw(1.25f)&&vm.FieldRenderState.NormalizedVectorWriteCount==0,"actual22A percentage scale");
        vm.StepFrame(1);Check(state.RecordWord(0x19c)==Raw(5.25f)&&state.RecordWord(0x1a0)==Raw(-7)&&vm.FieldRenderState.DirectVectorWriteCount==0,"actual22C float translation");
        vm.StepFrame(1);Check(state.RecordWord(0xac)==Raw(.75f)&&state.RecordWord(0xc0)==Raw(.5f)&&state.RecordWord(0x50)==300&&state.RecordWord(0x3c)==40&&state.RecordWord(0x34)==0,"actual22D target/delay/duration without global animation visit");
        vm.StepFrame(1);Check(state.RecordWord(0x1dc)==Raw(100.5f)&&state.RecordWord(0x58)==700&&state.RecordWord(0x50)==300&&state.RecordWord(0x34)==0,"actual22F shared start and retained other channel");
        manager.ObserveClock(1000);vm.StepFrame(1);
        Check(rangeHost.Begins==1&&rangeHost.Visits==1&&state.RecordWord(0x34)==1000&&manager.PendingB57C==1&&!manager.ManagerPassActive,"actual222 reached configured view starts channels at captured manager clock");
        var baseScale=prepared.MatrixWord(0);manager.ObserveClock(1200);vm.StepFrame(1);
        Check(state.RecordWord(0x34)==1000&&prepared.MatrixWord(0)==baseScale,"ordinary VM/end frame does not globally age configured view");
        vm.StartRootScript(Script((0x222,new[]{L(-5),L(9)})),"NATIVE_VIEW_SECOND_RANGE.BIN");vm.StepFrame(1);
        Check(state.PreparedWord(0,0)==Raw(Sys4NativeMatrixBlend.Coefficient24(1.5f,.75f,160,140,300))&&state.RecordWord(0x6c)==Raw(1.5f),"next reached range updates local weighted matrix without overwriting base");
        manager.RequestForceCompletion();manager.ObserveClock(1201);
        vm.StartRootScript(Script((0x222,new[]{L(-5),L(9)})),"NATIVE_VIEW_FORCE_RANGE.BIN");vm.StepFrame(1);
        Check(state.RecordWord(0x50)==0&&state.RecordWord(0x58)==0&&state.RecordWord(0x19c)==Raw(100.5f)&&manager.PendingB57C==0,"actual range force completes coupled embedded channels");
        vm.StartRootScript(Script((0x229,new[]{L(-10),L(5),new Sys4Argument(99,0),L(0),L(0)})),"NATIVE_VIEW_BAD_PIVOT.BIN");vm.StepFrame(1);
        Check(state.First428==-10&&state.Count42C==5&&state.RecordWord(0x6c)==Raw(1)&&state.RecordWord(0x18)==0,"native229 reset/range publication precedes failed numeric pivot evaluation");
        Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"view commands preserve RNG");
        var legacy=new Sys4Vm();legacy.StartRootScript(Script((0x229,new[]{L(1),L(5),L(10),L(20),L(0)}),(0x22a,new[]{L(150),L(125),L(100)})),"LEGACY_VIEW_VM.BIN");legacy.StepFrame(16);
        Check(legacy.FieldRenderState.ViewSetupCount==1&&legacy.FieldRenderState.NormalizedVectorWriteCount==1&&legacy.FieldRenderState.NormalizedXRaw==unchecked((int)Raw(1.5f)),"legacy integer view/replay owner remains intact");
        var beginsBeforeClear=rangeHost.Begins;
        vm.StartRootScript(Script((0x20e,Array.Empty<Sys4Argument>())),"NATIVE_UNPREPARED_DEPTH_CLEAR.BIN");
        var clearRejected=false;
        try{vm.StepFrame(1);}catch(InvalidOperationException exception){clearRejected=exception.Message.Contains("color/depth target owner");}
        Check(clearRejected&&vm.EntryControlState.Progress==1&&rangeHost.Begins==beginsBeforeClear&&vm.RenderState.LastClearedRenderTargetId==null,"unprepared native color/depth clear rejects before physical or legacy mutation");
        File.WriteAllText(Path.Combine(output,"native-configured-view-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Actual229/22A/22C/22D/22F/222 routing, atomic owner validation and legacy preservation with explicit synthetic device/pivot; no physical window/full gameplay/video/FPS proof\"}");
    }
}
