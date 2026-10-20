using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Controlled observations test the fixture controller only. No native execution,
// clock, resource, presentation or authored script correctness is inferred.
internal static class CanonicalStartup583Tests
{
    internal sealed class Harness
    {
        internal readonly Sys4Vm Vm=new();
        internal readonly List<Sys4InputSnapshot> Inputs=new();
        internal int Callbacks,Frames=100;
        internal uint Flags=8;
        internal readonly CanonicalStartupRoute583 Route;
        internal Harness(int limit=3)
        {
            foreach(uint i in new uint[]{0x31,0x32,0x33,0x35})Vm.SetLocalInteger(i,0);
            Vm.SetLocalInteger(0x39,21);Vm.SetLocalInteger(0x3a,34);
            Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,21,34));
            Route=new(Vm,Inputs.Add,limit,()=>Callbacks,()=>Flags,()=>Frames);
        }
        internal Sys4VmTrace Trace(string script="TITLE.BIN",int offset=1052,uint op=0xc8,
            Sys4VmStopReason reason=Sys4VmStopReason.StepLimit,string label="native-short-sleep-completed",int executed=1,int depth=2)
            =>new(0,0,0,executed,offset,reason,op,offset,label,0,0,0,0,0,0,0,0,0,
                Vm.RenderState,Vm.TransitionState,Vm.AudioState,Vm.InputState,Vm.TimerState,Vm.TextState,
                0,0,0,0,0,0,depth,depth,null,script);
        internal Sys4VmTrace Empty()=>Trace(reason:Sys4VmStopReason.Waiting,label:"native-short-sleep-pending",executed:0);
        internal Sys4VmTrace Transition(int depth=2)=>Trace("GAMESTART.BIN",0xac8,0x25,Sys4VmStopReason.Waiting,"native-transition-requested",depth:depth);
        internal Sys4VmTrace Idle()=>Trace("GAMESTART.BIN",0xc34);
        internal void Begin()=>Route.BeginFromVerifiedTitleHover(Trace(),21,34);
        internal void Press(){Callbacks++;Vm.SetLocalInteger(0x35,1);Route.Step(Trace());}
        internal void EnterTransition(){Begin();Press();Callbacks++;Route.Step(Transition());}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var refusals=new List<string>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Startup583: "+name);}
        void Reject(Action action,string message)
        {
            bool rejected=false;try{action();}catch(InvalidOperationException e){refusals.Add(e.ToString());rejected=e.Message.Contains(message);}
            Check(rejected,"expected refusal: "+message);
        }
        var h=new Harness();h.Begin();
        Check(h.Inputs.Count==1&&h.Inputs[0].PhysicalLeftButtonDown&&!h.Vm.InputState.PhysicalLeftButtonDown,"press staged without VM input mutation");
        for(int i=0;i<5000;i++)h.Route.Step(h.Empty());
        Check(h.Route.Current==CanonicalStartupRoute583.Stage.TitlePress&&h.Inputs.Count==1,"empty C8 polls do not consume callback guard or emit input");
        h.Route.Step(h.Trace());h.Press();
        Check(h.Inputs.Count==2&&!h.Inputs[1].PhysicalLeftButtonDown&&h.Inputs.All(x=>x.IsAvailable&&!x.PhysicalRightButtonDown&&x.HeldActionMask==0&&x.TriggeredActionMask==0&&x.WheelDelta==0),"callback emits exactly one pointer-only release");
        h.Route.Step(h.Trace());Check(h.Route.Current==CanonicalStartupRoute583.Stage.TitleRelease,"release waits for callback");
        h.Callbacks++;h.Route.Step(h.Transition());
        for(int i=0;i<5000;i++)h.Route.Step(h.Transition());
        Check(h.Route.Current==CanonicalStartupRoute583.Stage.Transition,"unpaced zero-progress polls do not consume presentation guard");
        h.Frames+=400;h.Route.Step(h.Transition());h.Flags=0;h.Route.Step(h.Idle());
        Check(h.Route.Current==CanonicalStartupRoute583.Stage.GameStartIdle,"400 actual presentation deltas accepted");
        for(int i=0;i<63;i++){h.Route.Step(h.Empty());h.Route.Step(h.Trace(label:"movie-host-work",executed:0));h.Route.Step(h.Idle());}
        Check(!h.Route.Completed&&h.Route.GameStartIdlePasses==63,"empty and blocked movie passes cannot satisfy64 idle boundaries");
        Check(h.Route.Step(h.Idle())&&h.Route.Completed&&h.Route.GameStartIdlePasses==64,"exact64 authored GAMESTART idle boundaries complete");
        Check(h.Route.Step(h.Trace(reason:Sys4VmStopReason.Completed))&&h.Inputs.Count==2,"completed controller inert");
        Check(h.Vm.FrameCount==0&&h.Vm.TimerState.VirtualTimeMilliseconds==0&&!h.Vm.InputState.PhysicalLeftButtonDown,"controller never ticks VM, ages time or applies staged input");
        Reject(()=>h.Begin(),"one-shot");
        var notStarted=new Harness();Reject(()=>notStarted.Route.Step(notStarted.Trace()),"must begin");
        var wrongHover=new Harness();wrongHover.Vm.SetLocalInteger(0x31,1);Reject(wrongHover.Begin,"hover locals");
        var held=new Harness();held.Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,21,34));Reject(held.Begin,"buttons/actions up");
        var badScript=new Harness();Reject(()=>badScript.Route.BeginFromVerifiedTitleHover(badScript.Idle(),21,34),"TITLE idle");
        var timeout=new Harness(2);timeout.Begin();timeout.Route.Step(timeout.Trace());timeout.Route.Step(timeout.Trace());Reject(()=>timeout.Route.Step(timeout.Trace()),"callback administrative pass guard");
        var latch=new Harness();latch.Begin();latch.Callbacks++;Reject(()=>latch.Route.Step(latch.Trace()),"press latch");
        var depth=new Harness();depth.Begin();depth.Press();depth.Callbacks++;Reject(()=>depth.Route.Step(depth.Transition(1)),"depth2");
        var terminal=new Harness();terminal.Begin();Reject(()=>terminal.Route.Step(terminal.Trace(reason:Sys4VmStopReason.Completed)),"terminal VM");
        var epoch=new Harness();epoch.EnterTransition();epoch.Frames--;Reject(()=>epoch.Route.Step(epoch.Transition()),"frame epoch changed");
        var limit=new Harness();limit.EnterTransition();limit.Frames+=401;Reject(()=>limit.Route.Step(limit.Transition()),"presentation guard exceeded");
        var idleScript=new Harness();idleScript.EnterTransition();idleScript.Flags=0;idleScript.Route.Step(idleScript.Idle());Reject(()=>idleScript.Route.Step(idleScript.Trace()),"GAMESTART idle");
        var flags=new Harness();flags.EnterTransition();flags.Flags=0;flags.Route.Step(flags.Idle());for(int i=0;i<63;i++)flags.Route.Step(flags.Idle());flags.Flags=1;Reject(()=>flags.Route.Step(flags.Idle()),"host flags must be clear");
        // Independent review counterexample: final frame clears bit8. It must
        // still be included in epoch validation and the400-presentation bound.
        var final=new Harness();final.EnterTransition();final.Frames+=400;final.Route.Step(final.Transition());final.Frames++;final.Flags=0;
        Reject(()=>final.Route.Step(final.Idle()),"presentation guard exceeded");
        var finalEpoch=new Harness();finalEpoch.EnterTransition();finalEpoch.Frames--;finalEpoch.Flags=0;Reject(()=>finalEpoch.Route.Step(finalEpoch.Idle()),"frame epoch changed");
        var idleFlags=new Harness();idleFlags.EnterTransition();idleFlags.Flags=0;idleFlags.Route.Step(idleFlags.Idle());idleFlags.Flags=1;Reject(()=>idleFlags.Route.Step(idleFlags.Idle()),"host flags must be clear");
        File.WriteAllText(Path.Combine(output,"startup583.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusals,scope="Synthetic controlled observations for pure startup controller; callback/input staging, transition frame guard and64 idle boundaries. No native/script/Unity/live timing/route acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} controlled startup controller checks");
    }
}
