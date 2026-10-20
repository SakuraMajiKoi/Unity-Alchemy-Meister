using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

internal static class CanonicalGameStart585Tests
{
    internal sealed class Harness
    {
        internal readonly CanonicalStartup583Tests.Harness Start=new();
        internal readonly List<Sys4InputSnapshot> Inputs=new();
        internal readonly List<string> Order=new();
        internal readonly CanonicalGameStartRoute585 Route;
        internal int Policies;
        internal Sys4Vm Vm=>Start.Vm;
        internal Harness(int callbackLimit=3,int releaseLimit=2,bool failPolicy=false,bool failInput=false)
        {
            Start.EnterTransition();Start.Flags=0;Start.Route.Step(Start.Idle());for(int i=0;i<64;i++)Start.Route.Step(Start.Idle());
            FillMenu();
            Route=new(Vm,input=>{Order.Add("input");if(failInput)throw new InvalidOperationException("EXPECTED input sink failure");Inputs.Add(input);},
                ()=>{Order.Add("policy");Policies++;if(failPolicy)throw new InvalidOperationException("EXPECTED creation policy failure");},callbackLimit,releaseLimit,()=>Start.Callbacks,()=>Start.Flags);
        }
        internal void FillMenu()
        {
            Vm.SetLocalInteger(0,37);for(uint i=1;i<=4;i++)Vm.SetLocalInteger(i,0);
            for(uint i=0;i<37;i++)
            {
                Vm.SetLocalInteger(5+4*i,0);Vm.SetLocalInteger(6+4*i,20);Vm.SetLocalInteger(7+4*i,0);Vm.SetLocalInteger(8+4*i,20);
                Vm.SetLocalInteger(0x195+i,100+30*(int)i);Vm.SetLocalInteger(0x1f9+i,200);
            }
        }
        internal void Begin()=>Route.BeginFromVerifiedMenu(Start.Route,Start.Idle());
        internal void Hover(){Start.Callbacks++;Vm.SetLocalInteger(0x3ed,Route.X);Vm.SetLocalInteger(0x3ee,Route.Y);Route.Step(Start.Idle());}
        internal void Press(){Start.Callbacks++;Vm.SetLocalInteger(0x3f2,1);Route.Step(Start.Idle());}
        internal Sys4VmTrace Transition(uint op=0x24,int offset=0x67ac)=>Start.Trace("GAMESTART.BIN",offset,op,Sys4VmStopReason.Waiting,"native-transition-requested");
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var refusals=new List<string>();
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GameStart585: "+name);}
        void Reject(Action action,string text)
        {
            bool rejected=false;try{action();}catch(InvalidOperationException e){refusals.Add(e.ToString());rejected=e.Message.Contains(text);}
            Check(rejected,"expected refusal: "+text);
        }
        var h=new Harness();h.Begin();
        Check(h.Route.X==110&&h.Route.Y==210&&h.Inputs.Count==1&&h.Inputs[0].CursorX==110&&h.Inputs[0].CursorY==210,"Start point derived from37separated authored-layout fixture rectangles");
        Check(h.Order.SequenceEqual(new[]{"policy","input"})&&h.Policies==1,"creation policy installed once before first staged pointer");
        Check(h.Vm.InputState.CursorX==21&&h.Vm.InputState.CursorY==34&&!h.Vm.InputState.PhysicalLeftButtonDown,"begin stages move without VM input mutation");
        for(int i=0;i<5000;i++){h.Route.Step(h.Start.Empty());h.Route.Step(h.Start.Trace(label:"movie-host-work",executed:0));}
        Check(h.Route.Current==CanonicalGameStartRoute585.Stage.Hover&&h.Inputs.Count==1,"empty and movie worker polls do not consume callback guard");
        h.Hover();Check(h.Route.Current==CanonicalGameStartRoute585.Stage.Press&&h.Inputs.Count==2&&h.Inputs[1].PhysicalLeftButtonDown,"actual observation callback and hover locals gate staged press");
        h.Route.Step(h.Start.Idle());Check(h.Inputs.Count==2,"unchanged callback count emits no duplicate input");
        h.Press();Check(h.Route.Current==CanonicalGameStartRoute585.Stage.Release&&h.Inputs.Count==3&&!h.Inputs[2].PhysicalLeftButtonDown,"press latch gates exactly one release");
        h.Route.Step(h.Start.Idle());h.Vm.SetLocalInteger(0x3f4,1);
        Check(h.Route.Step(h.Transition())&&h.Route.Completed,"exact0x24@67AC request and release locals complete");
        Check(h.Route.Step(h.Start.Trace(reason:Sys4VmStopReason.Completed))&&h.Policies==1&&h.Inputs.Count==3,"completed controller inert");
        Check(h.Vm.FrameCount==0&&h.Vm.TimerState.VirtualTimeMilliseconds==0&&h.Inputs.All(x=>x.IsAvailable&&!x.PhysicalRightButtonDown&&x.HeldActionMask==0&&x.TriggeredActionMask==0&&x.WheelDelta==0),"pointer-only staging, no VM tick or clock aging");
        Reject(h.Begin,"one-shot");
        var noStart=new Harness();Reject(()=>noStart.Route.Step(noStart.Start.Idle()),"unavailable");
        var wrongVm=new Harness();var other=new Harness();Reject(()=>wrongVm.Route.BeginFromVerifiedMenu(other.Start.Route,wrongVm.Start.Idle()),"same VM");Check(wrongVm.Policies==0&&wrongVm.Inputs.Count==0,"wrong VM refused before capability/input");
        var incomplete=new Harness();var notDone=new CanonicalStartupRoute583(incomplete.Vm,_=>{},3);Reject(()=>incomplete.Route.BeginFromVerifiedMenu(notDone,incomplete.Start.Idle()),"same VM");
        var wrongCount=new Harness();wrongCount.Vm.SetLocalInteger(0,36);Reject(wrongCount.Begin,"37item");
        var overlap=new Harness();overlap.Vm.SetLocalInteger(0x196,100);Reject(overlap.Begin,"overlaps");Check(overlap.Policies==0&&overlap.Inputs.Count==0,"ambiguous entry refused before capability or input");
        var held=new Harness();held.Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,0,0));Reject(held.Begin,"buttons/actions");
        var policyFail=new Harness(failPolicy:true);Reject(policyFail.Begin,"creation policy failure");Reject(policyFail.Begin,"one-shot");Check(policyFail.Policies==1&&policyFail.Inputs.Count==0,"failed capability never retried or input staged");
        var inputFail=new Harness(failInput:true);Reject(inputFail.Begin,"input sink failure");Reject(()=>inputFail.Route.Step(inputFail.Start.Idle()),"previously failed");Check(inputFail.Policies==1,"input sink failure retains prior capability without reenable");
        var hoverFail=new Harness();hoverFail.Begin();hoverFail.Start.Callbacks++;Reject(()=>hoverFail.Route.Step(hoverFail.Start.Idle()),"hover latch");Check(hoverFail.Inputs.Count==1&&hoverFail.Route.Current==CanonicalGameStartRoute585.Stage.Failed,"wrong hover never emits press and latches failure");
        var pressFail=new Harness();pressFail.Begin();pressFail.Hover();pressFail.Start.Callbacks++;Reject(()=>pressFail.Route.Step(pressFail.Start.Idle()),"press latch");Check(pressFail.Inputs.Count==2,"wrong press never emits release");
        var timeout=new Harness(callbackLimit:1);timeout.Begin();timeout.Route.Step(timeout.Start.Idle());Reject(()=>timeout.Route.Step(timeout.Start.Idle()),"callback administrative");
        var releaseTimeout=new Harness(releaseLimit:1);releaseTimeout.Begin();releaseTimeout.Hover();releaseTimeout.Press();releaseTimeout.Start.Callbacks++;releaseTimeout.Route.Step(releaseTimeout.Start.Idle());Reject(()=>releaseTimeout.Route.Step(releaseTimeout.Start.Idle()),"release administrative");
        var wrongTransition=new Harness();wrongTransition.Begin();wrongTransition.Hover();wrongTransition.Press();wrongTransition.Vm.SetLocalInteger(0x3f4,1);Reject(()=>wrongTransition.Route.Step(wrongTransition.Transition(0x25)),"transition0x24");
        var wrongRelease=new Harness();wrongRelease.Begin();wrongRelease.Hover();wrongRelease.Press();Reject(()=>wrongRelease.Route.Step(wrongRelease.Transition()),"release latch");
        var terminal=new Harness();terminal.Begin();Reject(()=>terminal.Route.Step(terminal.Start.Trace(reason:Sys4VmStopReason.Completed)),"terminal trace");
        var wrongScript=new Harness();wrongScript.Begin();Reject(()=>wrongScript.Route.Step(wrongScript.Start.Trace()),"stay in GAMESTART");
        var delayedRelease=new Harness(callbackLimit:4000,releaseLimit:16);delayedRelease.Begin();delayedRelease.Hover();delayedRelease.Press();
        for(int i=0;i<17;i++)delayedRelease.Route.Step(delayedRelease.Start.Idle());
        Check(delayedRelease.Route.Current==CanonicalGameStartRoute585.Stage.Release,"awaiting release callback does not consume postcallback transition guard");
        Check(delayedRelease.Route.ReleaseCallbackWaits==17&&delayedRelease.Route.ReleaseTransitionWaits==0&&delayedRelease.Route.LastCallbackCount==delayedRelease.Route.ReleaseCallbackMark,"callback/transition wait counters retain distinct observed provenance");
        delayedRelease.Start.Callbacks++;delayedRelease.Vm.SetLocalInteger(0x3f4,1);Check(delayedRelease.Route.Step(delayedRelease.Transition()),"later callback/latch progresses to exact transition");
        var releaseCallbackTimeout=new Harness(callbackLimit:2);releaseCallbackTimeout.Begin();releaseCallbackTimeout.Hover();releaseCallbackTimeout.Press();releaseCallbackTimeout.Route.Step(releaseCallbackTimeout.Start.Idle());releaseCallbackTimeout.Route.Step(releaseCallbackTimeout.Start.Idle());Reject(()=>releaseCallbackTimeout.Route.Step(releaseCallbackTimeout.Start.Idle()),"release callback administrative");
        File.WriteAllText(Path.Combine(output,"gamestart585.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusals,scope="Synthetic37item geometry, sameVM prerequisite, capability-before-input order, staged mouse callback latches/transition identity, fail-once exceptions/guards. No native assets/creator allocation/VM execution/Unity/realroute/timing acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} focused GameStart controller checks");
    }
}
