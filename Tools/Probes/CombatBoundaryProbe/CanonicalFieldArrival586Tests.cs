using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

internal static class CanonicalFieldArrival586Tests
{
    private sealed class Harness:IDisposable
    {
        internal readonly CanonicalGameStart585Tests.Harness Start=new();
        internal readonly List<Sys4InputSnapshot> Inputs=new();internal readonly List<bool> Edges=new();
        internal readonly Sys4ResolvedScript Aim;internal readonly CanonicalFieldArrival586 Route;
        internal int Frames=10;internal uint Flags=8;
        internal Sys4Vm Vm=>Start.Vm;
        internal Harness()
        {
            Start.Begin();Start.Hover();Start.Press();Vm.SetLocalInteger(0x3f4,1);Start.Route.Step(Start.Transition());
            var raw=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);raw[0x20]=0x1c;
            var script=new Sys4Script(Sys4Header.Parse(raw),new[]{new Sys4Instruction(0x488,0x135,"owned bit latch",new[]{new Sys4Argument(3,90),new Sys4Argument(0,0)}),new Sys4Instruction(0x490,2,"return",Array.Empty<Sys4Argument>())},0x494);
            Aim=new(17524,"AIM.BIN",script);Route=new(Vm,Aim,Inputs.Add,Edges.Add,()=>Flags,()=>Frames);
        }
        internal void Begin()=>Route.BeginFromStartRequest(Start.Route,Start.Transition());
        internal Sys4VmTrace Trace(string script="SC_OWNED.BIN",int offset=1,uint op=0xc8,string label="native-short-sleep-completed",Sys4VmStopReason reason=Sys4VmStopReason.StepLimit,int executed=1)
            =>Start.Start.Trace(script,offset,op,reason,label,executed);
        internal Sys4VmTrace AimWait()=>Trace("AIM.BIN",0x3fc);
        internal Sys4VmTrace FieldWait()=>Trace("FIELD.BIN",0x5284);
        internal void Continue(){Begin();Flags=0;Route.Step(Trace(label:"native-transition-completed"));}
        internal Sys4VmTrace ExecuteAim(Sys4Script? script=null)
        {Vm.StartRootScript(script??Aim.Script,"AIM.BIN");return Vm.StepFrame(1);}
        public void Dispose()=>Route.Dispose();
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var refusals=new List<string>();
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("FieldArrival586: "+name);}
        void Reject(Action action,string text)
        {
            bool rejected=false;try{action();}catch(InvalidOperationException e){refusals.Add(e.ToString());rejected=e.Message.Contains(text);}
            Check(rejected,"expected refusal: "+text);
        }
        using var h=new Harness();h.Begin();Check(h.Route.SubscriptionActive,"exact managed-instruction observer attached once");
        for(int i=0;i<5000;i++)h.Route.Step(h.Trace(label:"native-transition-pending",reason:Sys4VmStopReason.Waiting));
        Check(h.Route.Current==CanonicalFieldArrival586.Stage.Fade,"zero-progress fade polls do not consume presentation limit");
        h.Frames+=2000;h.Route.Step(h.Trace());h.Flags=0;h.Route.Step(h.Trace());
        Check(h.Route.Current==CanonicalFieldArrival586.Stage.Continuation,"final fade completion after2000presentation deltas accepted");
        h.Route.Step(h.Trace(label:"native-message-wait-requested"));
        for(int i=0;i<39;i++)h.Route.Step(h.Trace(label:"native-message-wait-pending"));Check(h.Edges.Count==0,"first message waits39fixture pending passes");
        h.Route.Step(h.Trace(label:"native-message-wait-pending"));Check(h.Edges.SequenceEqual(new[]{true})&&h.Inputs.Count==0,"40th pending pass queues device edge only");
        h.Route.Step(h.Trace(label:"native-message-wait-pending"));Check(h.Edges.Count==1,"additional pending pass does not duplicate down edge");
        h.Route.Step(h.Trace(label:"native-message-wait-completed"));h.Route.Step(h.Trace(label:"native-message-wait-requested"));h.Route.Step(h.Trace(label:"native-message-wait-pending"));Check(h.Edges.Count==2,"later message waits first pending pass");
        h.Route.Step(h.Trace(label:"native-message-wait-pending"));h.Route.Step(h.Trace(label:"native-message-wait-completed"));
        Check(h.Edges.SequenceEqual(new[]{true,false,true,false})&&h.Route.MessageWaits==2&&h.Route.MessageClicks==2,"exact first40/later2fixture edge and completion sequence");
        int before=h.Route.ContinuationPasses;
        for(int i=0;i<5000;i++){h.Route.Step(h.Start.Start.Empty());h.Route.Step(h.Trace(label:"movie-host-work",executed:0));}
        Check(h.Route.ContinuationPasses==before,"empty C8 and movie worker polls never consume continuation guard");
        h.Route.Step(h.FieldWait());Check(!h.Route.Completed,"FIELD before AIM release cannot complete route");
        var early=h.ExecuteAim();Check(early.StopReason==Sys4VmStopReason.StepLimit&&!h.Route.AimLatched&&h.Vm.TryGetGlobalInteger(90,out var bits)&&bits==1,"actual managed bit instruction executes but cannot latch before AIM press");
        h.Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,71,83));h.Route.Step(h.AimWait());
        Check(h.Route.AimPressed&&h.Inputs.Count==1&&h.Inputs[0].CursorX==71&&h.Inputs[0].CursorY==83&&h.Inputs[0].PhysicalLeftButtonDown&&!h.Vm.InputState.PhysicalLeftButtonDown,"AIM press is next pointer snapshot, not direct VM mutation");
        var wrong=new Sys4Script(h.Aim.Script.Header,h.Aim.Script.Instructions,h.Aim.Script.InstructionDataEnd);
        h.ExecuteAim(wrong);Check(!h.Route.AimLatched,"same name/offset/opcode/instruction reference under different script cannot latch");
        var exact=h.ExecuteAim();Check(h.Route.AimLatched&&exact.StopReason==Sys4VmStopReason.StepLimit&&!Sys4Vm.IsNativeIntegerKernelOpcode(0x135),"exact prepared script135instruction observed without BeforeInstruction hook");
        h.Route.Step(h.AimWait());Check(h.Route.AimReleased&&h.Inputs.Count==2&&!h.Inputs[1].PhysicalLeftButtonDown,"observed exact latch stages one AIM release");
        Check(h.Route.Step(h.FieldWait())&&h.Route.Completed&&!h.Route.SubscriptionActive,"authored FIELD wait after release completes and detaches");
        Check(h.Route.Step(h.Trace(reason:Sys4VmStopReason.Completed))&&h.Inputs.Count==2,"completed controller inert");h.Route.Dispose();h.Route.Dispose();
        using var final=new Harness();final.Begin();final.Frames+=2000;final.Route.Step(final.Trace());final.Frames++;final.Flags=0;Reject(()=>final.Route.Step(final.Trace()),"presentation guard");Check(!final.Route.SubscriptionActive,"final fade guard failure detaches observer");
        using var epoch=new Harness();epoch.Begin();epoch.Frames--;epoch.Flags=0;Reject(()=>epoch.Route.Step(epoch.Trace()),"epoch changed");
        using var identity=new Harness();using var other=new Harness();Reject(()=>identity.Route.BeginFromStartRequest(other.Start.Route,identity.Start.Transition()),"sameVM");Check(!identity.Route.SubscriptionActive,"wrong prerequisite never subscribes");
        using var badRequest=new Harness();Reject(()=>badRequest.Route.BeginFromStartRequest(badRequest.Start.Route,badRequest.Trace()),"exact Start transition");
        using var stopped=new Harness();stopped.Continue();stopped.Route.Step(stopped.AimWait());Reject(()=>stopped.Route.Step(stopped.Trace(reason:Sys4VmStopReason.Completed)),"terminal");stopped.ExecuteAim();Check(!stopped.Route.AimLatched&&!stopped.Route.SubscriptionActive,"failed controller observer really detached from VM event");
        using var disposed=new Harness();disposed.Continue();disposed.Route.Step(disposed.AimWait());disposed.Dispose();disposed.ExecuteAim();Check(!disposed.Route.AimLatched&&!disposed.Route.SubscriptionActive,"explicit disposal really removes VM observer");Reject(()=>disposed.Route.Step(disposed.AimWait()),"unavailable");
        using var aimTimeout=new Harness();aimTimeout.Continue();for(int i=0;i<2000;i++)aimTimeout.Route.Step(aimTimeout.AimWait());Reject(()=>aimTimeout.Route.Step(aimTimeout.AimWait()),"AIM latch guard");
        using var continuationTimeout=new Harness();continuationTimeout.Continue();for(int i=0;i<40000;i++)continuationTimeout.Route.Step(continuationTimeout.Trace());Reject(()=>continuationTimeout.Route.Step(continuationTimeout.Trace()),"continuation administrative");
        using var passive=new Harness();passive.Continue();int active=passive.Route.ContinuationPasses;
        for(int i=0;i<40001;i++)passive.Route.Step(passive.Trace(label:"native-timed-text-pending",reason:Sys4VmStopReason.Waiting,executed:0));
        Check(passive.Route.ContinuationPasses==active,"timed text polling does not spend authored continuation progress budget");
        Check(passive.Route.PassiveNarrativePolls==40001&&passive.Vm.FrameCount==0,"passive poll accounting does not step VM");
        foreach(var label in new[]{"native-timed-text-pending","native-graphics-wait-pending","native-wait-pending","native-transition-pending","native-manager-pending"})
        {
            Check(CanonicalRoutePass570.IsPassiveNarrativePoll(passive.Trace(label:label,reason:Sys4VmStopReason.Waiting,executed:0)),"known zero-instruction passive route poll: "+label);
            Check(!CanonicalRoutePass570.IsPassiveNarrativePoll(passive.Trace(label:label,reason:Sys4VmStopReason.Waiting,executed:1)),"instruction-bearing request stays counted: "+label);
            Check(!CanonicalRoutePass570.IsPassiveNarrativePoll(passive.Trace(label:label,executed:0)),"StepLimit is not silently classified as waiting: "+label);
        }
        Check(!CanonicalRoutePass570.IsPassiveNarrativePoll(passive.Trace(label:"native-message-wait-pending",reason:Sys4VmStopReason.Waiting,executed:0)),"message wait remains observable for fixture input");
        Check(!CanonicalRoutePass570.IsPassiveNarrativePoll(passive.Trace(label:"native-timed-text-revealed",executed:0)),"native completion remains counted route progress");
        File.WriteAllText(Path.Combine(output,"field-arrival586.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusals,scope="Controlled traces for pure fade/message/AIM/FIELD fixture; actual owned synthetic managed135instruction/event identity and unsubscribe proof. No assets/native integer kernel/native timing/actualscript/Unity/realroute/creator allocation acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} FIELD arrival controller checks");
    }
}
