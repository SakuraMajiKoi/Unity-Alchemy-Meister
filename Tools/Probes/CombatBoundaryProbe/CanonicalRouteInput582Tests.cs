using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalRouteInput582Tests
{
    private sealed class Vfs:IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("No route input fixture asset IO");
        public VfsEntry Resolve(string id)=>throw new Exception("No route input fixture asset IO");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("No route input fixture asset IO");
    }
    private sealed class Owner:ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}=new Vfs();public Sys4Vm Vm{get;}internal int Applied,Steps,Retired;
        internal Owner(Sys4Vm vm){Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input){Applied++;Vm.InputState.ApplyHostSnapshot(input);}
        public Sys4VmTrace StepFrame(int budget){Steps++;return Vm.StepFrame(budget);}
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new Exception("Input-only test must not present");
        public void Dispose(){Retired++;}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var expectedFailures=new List<string>();
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("RouteInput582: "+label);}
        var raw=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);raw[0x20]=0x1c;var header=Sys4Header.Parse(raw);
        Sys4Instruction I(int at,uint op,params Sys4Argument[] args)=>new(at,op,"owned numeric input fixture",args);
        var hit=I(60,0x12e,new(3,7),new(9,0),new(0,15),new(0,30),new(9,100),new(9,200),new(9,300),new(0,1));
        var script=new Sys4Script(header,new[]{hit,I(128,0xc8,new Sys4Argument(0,1)),I(140,0x108,new Sys4Argument(3,8)),I(152,0xc8,new Sys4Argument(0,1)),I(164,0x108,new Sys4Argument(3,8)),I(176,0xc8,new Sys4Argument(0,1)),I(188,2)},192);
        void SyntheticClock(Sys4Vm vm)
        {
            // Existing570synthetic immediate-clock contract. Not actual native
            // observations or persistence: explicit C8 pass yields only.
            var clock=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{},()=>true,_=>throw new Exception("Unexpected synthetic tail"));
            vm.TimerState.AttachNativeClock(clock.Clock.Bind(()=>0));
        }
        Sys4Vm Prepare()
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"OWNED_INPUT582.BIN");
            for(uint i=0;i<4;i++)vm.SetLocalInteger(i,0);
            vm.SetLocalInteger(100,0);vm.SetLocalInteger(101,10);vm.SetLocalInteger(102,0);vm.SetLocalInteger(103,10);
            vm.SetLocalInteger(200,10);vm.SetLocalInteger(300,25);vm.SetGlobalInteger(7,-1);
            vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,101,202));SyntheticClock(vm);return vm;
        }
        bool At(Sys4Vm vm,int x,int y,bool down){vm.InputState.ReadPosition(out var px,out var py);return px==x&&py==y&&vm.InputState.PhysicalLeftButtonDown==down;}

        var vm=Prepare();var trace=new RouteTrace(vm);var emitted=new List<Sys4InputSnapshot>();var next=Sys4InputSnapshot.AvailableIdle;
        var click=new RouteTableClick("deferred owned table",new[]{15,30},0,1,value=>{emitted.Add(value);next=value;});
        var owner=new Owner(vm);var game=new GameSession(owner.Vfs,1){InstructionLimitPerFrame=100,FrameLimit=10};game.AttachCanonicalOwner(owner);
        try
        {
            click.Step(vm,trace,0);
            Check(emitted.Count==1&&!emitted[0].PhysicalLeftButtonDown&&At(vm,101,202,false),"move stages next input without VM mutation");
            Check(game.NativeInputOrdinal==0&&owner.Applied==0&&owner.Steps==0,"controller cannot apply input or step session");
            var first=game.Tick(next);Check(first.Status==GameTickStatus.Advanced&&vm.LastRectangleHitResult==0&&vm.LastRectangleHitX==15&&vm.LastRectangleHitY==30,"actual numeric rectangle instruction supplies independent hit result");
            click.Step(vm,trace,1);Check(emitted.Count==2&&emitted[1].PhysicalLeftButtonDown&&At(vm,15,30,false),"press remains staged after observed rectangle hit");
            game.Tick(next);Check(At(vm,15,30,true),"next GameSession tick applies recorded press");
            click.Step(vm,trace,2);Check(emitted.Count==3&&!emitted[2].PhysicalLeftButtonDown&&At(vm,15,30,true),"release waits for actual mouse-read instruction and remains staged");
            game.Tick(next);click.Step(vm,trace,3);
            Check(click.Complete&&At(vm,15,30,false)&&emitted.Count==3,"second actual mouse read confirms release without extra input");
            Check(game.NativeInputOrdinal==3&&game.RecordedInputs.Count==3&&owner.Applied==3&&owner.Steps==3,"one ordinal/journal entry/application/VM pass at each boundary");
            Check(!game.CanonicalWorkPending&&game.CanonicalContinuationCount==0,"explicit authored yields permit each next input; generic budget gate unchanged");
            Check(game.RecordedInputs.SequenceEqual(emitted),"every emitted pointer snapshot is exactly the next recorded input");
            Check(emitted.All(x=>x.IsAvailable&&!x.PhysicalRightButtonDown&&!x.SwapMouseButtons&&x.HeldActionMask==0&&x.TriggeredActionMask==0&&x.WheelDelta==0),"pointer route invents no native action masks/right button/wheel");
            int before=owner.Steps;click.Step(vm,trace,4);Check(emitted.Count==3&&owner.Steps==before,"completed controller inert");
        }
        finally{trace.Detach();game.EndCanonicalSession();}
        Check(owner.Retired==1,"input-only fixture owner retired once");

        var compatibility=Prepare();var compatibilityTrace=new RouteTrace(compatibility);
        try{new RouteTableClick("existing immediate Editor default",new[]{15,30},0,1).Step(compatibility,compatibilityTrace,0);Check(At(compatibility,15,30,false),"omitted sink retains original immediate behavior");}
        finally{compatibilityTrace.Detach();}
        var wrong=Prepare();var wrongTrace=new RouteTrace(wrong);int wrongEmissions=0;
        try
        {
            var bad=new RouteTableClick("owned mismatch",new[]{15,30},1,1,_=>wrongEmissions++);bad.Step(wrong,wrongTrace,0);wrong.StepFrame(100);
            bool rejected=false;try{bad.Step(wrong,wrongTrace,1);}catch(InvalidOperationException e){expectedFailures.Add(e.ToString());rejected=e.Message.Contains("reports entry 0 instead of 1");}
            Check(rejected&&wrongEmissions==1&&!wrong.InputState.PhysicalLeftButtonDown,"wrong actual hit result fails before emitting a press");
        }
        finally{wrongTrace.Detach();}

        var field=new Sys4Vm();var fieldScript=new Sys4Script(header,new[]{I(0x5284,0xc8,new Sys4Argument(0,1)),I(0x5290,2)},0x5294);
        field.StartRootScript(fieldScript,"FIELD.BIN");field.SetLocalInteger(0x2ee4,24);
        for(uint q=0;q<24;q++)
        {
            for(uint k=0;k<4;k++)field.SetLocalInteger(0xfa4+4*q+k,k==1||k==3?10:0);
            field.SetLocalInteger(4+q,q==22||q==23?100:1000+(int)q*20);field.SetLocalInteger(0x7d4+q,q==23?210:200);
        }
        field.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,501,502));SyntheticClock(field);var fieldTrace=new RouteTrace(field);
        try
        {
            var fieldStop=field.StepFrame(100);Check(fieldStop.StopReason is Sys4VmStopReason.StepLimit or Sys4VmStopReason.Waiting&&fieldStop.ActiveScriptName=="FIELD.BIN"&&fieldStop.StopOpcode==0xc8&&fieldStop.StopByteOffset==0x5284,"owned numeric FIELD gate supplied; no native wait claim");
            var values=new List<Sys4InputSnapshot>();var keys=new Sys4NativeDeviceInput(false,false);
            var route=new CanonicalFieldBattleRoute(field,fieldTrace,keys,Array.Empty<Sys4ResolvedScript>(),values.Add);
            int frames=field.FrameCount;var time=field.TimerState.VirtualTimeMilliseconds;
            Check(!route.Step(fieldStop,0)&&values.Count==1&&values[0].CursorX==105&&values[0].CursorY==215,"FIELD tutorial selects unique below-actor table cell through staged sink");
            Check(At(field,501,502,false)&&field.FrameCount==frames&&field.TimerState.VirtualTimeMilliseconds==time,"FIELD controller does not mutate VM input, step or age clock");
            var immediate=new CanonicalFieldBattleRoute(field,fieldTrace,keys,Array.Empty<Sys4ResolvedScript>());immediate.Step(fieldStop,0);
            Check(At(field,105,215,false),"FIELD default preserves same derived point and immediate Editor behavior");
        }
        finally{fieldTrace.Detach();}
        var passiveVm=Prepare();var passiveTrace=new RouteTrace(passiveVm);var passiveInputs=new List<Sys4InputSnapshot>();var stagedNext=Sys4InputSnapshot.AvailableIdle;
        var passiveClick=new RouteTableClick("explicit unpaced guard accounting",new[]{15,30},0,1,value=>{passiveInputs.Add(value);stagedNext=value;});
        var passiveOwner=new Owner(passiveVm);var passiveGame=new GameSession(passiveOwner.Vfs,1){InstructionLimitPerFrame=100,FrameLimit=10};passiveGame.AttachCanonicalOwner(passiveOwner);
        try
        {
            for(int i=0;i<5000;i++)passiveClick.Step(passiveVm,passiveTrace,0,countAdministrativePass:false);
            Check(passiveInputs.Count==1&&At(passiveVm,101,202,false),"5000passive controller calls neither expire guard nor apply staged move");
            passiveGame.Tick(stagedNext);passiveClick.Step(passiveVm,passiveTrace,1,false);passiveGame.Tick(stagedNext);passiveClick.Step(passiveVm,passiveTrace,2,false);passiveGame.Tick(stagedNext);passiveClick.Step(passiveVm,passiveTrace,3,false);
            Check(passiveClick.Complete&&passiveInputs.Count==3&&passiveGame.RecordedInputs.SequenceEqual(passiveInputs),"excluding administrative count preserves exact move/press/release decisions and next-input journal");
        }
        finally{passiveTrace.Detach();passiveGame.EndCanonicalSession();}
        var legacy=Prepare();var legacyTrace=new RouteTrace(legacy);
        try
        {
            var legacyClick=new RouteTableClick("legacy default guard",new[]{15,30},0,1);for(int i=0;i<4000;i++)legacyClick.Step(legacy,legacyTrace,i);
            bool refused=false;try{legacyClick.Step(legacy,legacyTrace,4000);}catch(InvalidOperationException e){expectedFailures.Add(e.ToString());refused=e.Message.Contains("within 4000 passes");}
            Check(refused,"omitted accounting option preserves historical default4000pass refusal");
        }
        finally{legacyTrace.Detach();}
        var locked=new Sys4Vm();locked.SetLocalInteger(0x2f5a,1);var lockedTrace=new RouteTrace(locked);
        try
        {
            var keys=new Sys4NativeDeviceInput(false,false);var sequence=new RouteKeySequence("passive locked key sequence",new[]{4},keys);
            var focus=new RouteMenuFocus("passive locked menu",1,0x2f57,0x2f5a,keys);
            var fieldKeys=new RouteFieldKeys("passive locked FIELD",new[]{1},new Dictionary<int,int[]>{{1,new[]{0,0}}},keys,_=>new[]{0,0});
            for(int i=0;i<20001;i++){sequence.Step(locked,lockedTrace,0,false);focus.Step(locked,lockedTrace,0,false);fieldKeys.Step(locked,lockedTrace,0,false);}
            Check(!sequence.Complete&&!focus.Complete&&!fieldKeys.Complete&&locked.FrameCount==0,"key/menu/FIELD guards forward passive accounting while retaining locked state and no VM ticks");
        }
        finally{lockedTrace.Detach();}
        // 593: actual592 staged BUNKI move and tutorial release at the same
        // next-input ordinal. Exercise those overlapping predicates using owned
        // numeric instructions; never invent a hit result or alter VM internals.
        var overlap=new Sys4Vm();SyntheticClock(overlap);
        var overlapTrace=new RouteTrace(overlap);var overlapInputs=new List<Sys4InputSnapshot>();var passInputs=new List<Sys4InputSnapshot>();
        var overlapRoute=new CanonicalFieldBattleRoute(overlap,overlapTrace,new Sys4NativeDeviceInput(false,false),Array.Empty<Sys4ResolvedScript>(),value=>{passInputs.Add(value);overlapInputs.Add(value);},false);
        int overlapPass=0;
        void ObserveOverlap(Sys4VmTrace stop)
        {
            Check(stop.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"owned overlap VM remains healthy: "+stop.StopLabel);
            passInputs.Clear();overlapRoute.Step(stop,overlapPass++);
            Check(passInputs.Count<=1,"one next-input snapshot per overlapping tutorial/BUNKI route pass");
            if(passInputs.Count==1)overlap.InputState.ApplyHostSnapshot(passInputs[0]);
        }
        try
        {
            // FIELD hit requires 24 actual rows, with only row23 hittable here.
            var hitField=I(0x5290,0x12e,new(3,7),new(9,0),new(0,105),new(0,215),new(9,0xfa4),new(9,4),new(9,0x7d4),new(0,24));
            var fieldOwned=new Sys4Script(header,new[]{I(0x5284,0xc8,new Sys4Argument(0,1)),hitField,I(0x52d4,0xc8,new Sys4Argument(0,1)),I(0x52e0,0x108,new Sys4Argument(3,8)),I(0x52ec,0xc8,new Sys4Argument(0,1)),I(0x52f8,0x108,new Sys4Argument(3,8)),I(0x5304,0xc8,new Sys4Argument(0,1)),I(0x5310,2)},0x5314);
            overlap.StartRootScript(fieldOwned,"FIELD.BIN");
            overlap.SetLocalInteger(0x2ee4,24);
            for(uint q=0;q<24;q++){for(uint k=0;k<4;k++)overlap.SetLocalInteger(0xfa4+4*q+k,k==1||k==3?10:0);overlap.SetLocalInteger(4+q,q==22||q==23?100:1000+(int)q*20);overlap.SetLocalInteger(0x7d4+q,q==23?210:200);}
            for(int i=0;i<16&&overlapInputs.Count<4;i++)ObserveOverlap(overlap.StepFrame(100));
            Check(overlapInputs.Count==4&&overlapInputs[^1].PhysicalLeftButtonDown,"tutorial second press reached using actual hit/mouse instructions: inputs="+overlapInputs.Count+" events="+string.Join("/",overlapRoute.Events));
            // Exactly one rectangle event before tutorial completion; later
            // passes only read buttons. Requiring another hit would invent
            // readiness that actual594 never observed.
            var bunkiOwned=new Sys4Script(header,new[]{I(0xCC8,0xc8,new Sys4Argument(0,1)),I(0xCD4,0x108,new Sys4Argument(3,8)),I(0xCE0,0x12e,new(3,7),new(9,0),new(0,0),new(0,0),new(9,0x39),new(9,0x11),new(9,0x25),new(0,1)),I(0xD24,0xc8,new Sys4Argument(0,1)),I(0xD30,0x108,new Sys4Argument(3,8)),I(0xD3C,0xc8,new Sys4Argument(0,1)),I(0xD48,0x12e,new(3,7),new(9,0),new(0,320),new(0,205),new(9,0x39),new(9,0x11),new(9,0x25),new(0,1)),I(0xD8C,0xc8,new Sys4Argument(0,1)),I(0xD98,0x108,new Sys4Argument(3,8)),I(0xDA4,0xc8,new Sys4Argument(0,1)),I(0xDB0,2)},0xDB4);
            overlap.StartRootScript(bunkiOwned,"BUNKI.BIN");overlap.SetGlobalInteger(0x136f85,1);
            overlap.SetLocalInteger(0,10);overlap.SetLocalInteger(1,20);
            overlap.SetLocalInteger(0x39,0);overlap.SetLocalInteger(0x3a,40);overlap.SetLocalInteger(0x3b,0);overlap.SetLocalInteger(0x3c,10);overlap.SetLocalInteger(0x11,300);overlap.SetLocalInteger(0x25,200);
            var bunkiGate=overlap.StepFrame(100);ObserveOverlap(bunkiGate);
            // Execute the next input read and hit, then report the real authored
            // BUNKI wait site (the fixture checks that site, not our test offsets).
            overlap.StepFrame(100);
            // Only the gate metadata is controlled; RouteTrace and hit/mouse
            // observations above come from the actual owned VM instructions.
            var bunkiNext=new Sys4VmTrace(0,0,0,1,0xCC8,Sys4VmStopReason.StepLimit,0xc8,0xCC8,"native-short-sleep-completed",0,0,0,0,0,0,0,0,0,
                overlap.RenderState,overlap.TransitionState,overlap.AudioState,overlap.InputState,overlap.TimerState,overlap.TextState,0,0,0,0,0,0,0,0,null,"BUNKI.BIN");
            ObserveOverlap(bunkiNext);
            Check(passInputs.Count==1&&!passInputs[0].PhysicalLeftButtonDown&&passInputs[0].CursorX==105&&passInputs[0].CursorY==215,"tutorial release owns its next boundary before BUNKI movement");
            Check(!overlapRoute.Events.Any(x=>x.Contains(":bunki-move:")),"no BUNKI move before the post-release read");
            Check(At(overlap,105,215,false),"tutorial release applied before later BUNKI processing");
            overlap.StepFrame(100);ObserveOverlap(bunkiNext);
            Check(overlapRoute.Events.Any(x=>x.Contains(":tutorial-done:")),"observed post-release read completes tutorial");
            Check(passInputs.Count==1&&passInputs[0].CursorX==330&&passInputs[0].CursorY==225&&!passInputs[0].PhysicalLeftButtonDown,"retain the earlier BUNKI rectangle readiness; no invented second rectangle event after tutorial release");
            Check(overlapRoute.Events.FindIndex(x=>x.Contains(":tutorial-release:2"))<overlapRoute.Events.FindIndex(x=>x.Contains(":bunki-move:")),"tutorial release precedes BUNKI move in controller event order");
            int moveEmissions=overlapInputs.Count,moveFrames=overlap.FrameCount;
            for(int i=0;i<13;i++)ObserveOverlap(bunkiNext);
            Check(overlapInputs.Count==moveEmissions&&overlap.FrameCount==moveFrames&&!overlap.InputState.PhysicalLeftButtonDown,"stale pre-move readiness cannot press and diagnostic calls do not tick the VM");
            overlap.StepFrame(100);ObserveOverlap(bunkiNext);
            Check(overlap.LastRectangleHitResult==0&&overlap.LastRectangleHitX==320&&overlap.LastRectangleHitY==205&&passInputs.Count==1&&passInputs[0].PhysicalLeftButtonDown,"fresh actual post-move rectangle hit at window-local point permits one BUNKI press");
            overlap.StepFrame(100);ObserveOverlap(bunkiNext);
            Check(passInputs.Count==1&&!passInputs[0].PhysicalLeftButtonDown&&At(overlap,330,225,false),"later actual button read permits distinct BUNKI release boundary");
        }
        finally{overlapTrace.Detach();}
        File.WriteAllText(Path.Combine(output,"route-input582.json"),JsonSerializer.Serialize(new{status="PASS",checks,expectedFailures,emissions=emitted.Select(x=>new{x.CursorX,x.CursorY,x.PhysicalLeftButtonDown}),scope="Managed numeric VM/GameSession input-boundary proof, actual rectangle/mouse-read instructions, deferred move/press/release and FIELD tutorial sink propagation; original immediate defaults retained. No assets/native device/helper/Unity/rendering/real route/native timing acceptance; full BUNKI/forecast/nested route integration remains separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} shared route input boundary checks");
    }
}
