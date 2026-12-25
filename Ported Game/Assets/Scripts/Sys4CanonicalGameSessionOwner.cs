#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// GameSession consumes the existing canonical owner graph. It never starts a second VM,
// transplants a legacy bootstrap, advances a synthetic clock or supplies legacy input latches.
internal interface ICanonicalGameSessionOwner : IDisposable
{
    IReadOnlyVfs Vfs { get; }
    Sys4Vm Vm { get; }
    void ApplyInput(Sys4InputSnapshot input);
    Sys4VmTrace StepFrame(int instructionBudget);
    Sys4CanonicalFrameHost.GatedResult? PresentFrame();
}

// 966: the rest of a Title start behind the authored wait of the disclaimer (LOGO 0x21C). The script, its passes and their number stay as they are:
// after a presented pass of that wait the owner thread runs steps for a few milliseconds. Some steps cannot be divided and take 20 to 100 ms, so steps
// run only while the picture stands still (between fade-in and fade-out), where a later pass is not seen. When the wait has ended, the next pass, which
// executes the first instruction after it, comes only after the last step.
internal sealed class Sys4StartOverlap966
{
    internal const double SliceMilliseconds=6; // host bound: with the pass itself below one 60 Hz frame
    private readonly Sys4StartRunner966 steps;private readonly Sys4CanonicalSession session;
    private bool waiting,ended,offered;private long endedAt;
    private readonly Action<int,int,uint,float,float,int> drawn;private long drawing,shown;private bool moved=true; // the draw commands of a pass
    internal int Passes{get;private set;}             // passes of the wait
    internal double HeldMilliseconds{get;private set;} // from the end of the wait to the last step
    internal int FinishedDuringPass{get;private set;}=-1; // pass of the wait in which the last step ran
    internal int RestoredTargets{get;private set;}
    // Real time of a pass of the wait, for a start that a person sees; 0 (automatic runs): as fast as the host runs them. The virtual clock of the
    // passes, and with it their number and pictures, is the same either way.
    internal double PassMilliseconds{get;set;}
    private double due=-1;private readonly System.Diagnostics.Stopwatch passClock=System.Diagnostics.Stopwatch.StartNew();
    // For the host, before it starts a pass: true while the next pass of the wait is not due yet. A pass that came late does not move the later ones.
    internal bool Early()
    {
        if(PassMilliseconds<=0||!waiting||ended)return false;
        double now=passClock.Elapsed.TotalMilliseconds;if(due<0)due=now+PassMilliseconds;
        if(now<due)return true;
        due+=PassMilliseconds;return false;
    }
    internal Sys4StartOverlap966(Sys4StartRunner966 steps,Sys4CanonicalSession session)
    {
        this.steps=steps;this.session=session;
        drawn=(id,source,argb,x,y,target)=>drawing=unchecked((((((drawing*31+id)*31+source)*31+argb)*31+x.GetHashCode())*31+y.GetHashCode())*31+target+1);
        if(steps.Pending){session.Host.DiagnosticDraw685+=drawn;steps.Last("draw-observer",()=>session.Host.DiagnosticDraw685-=drawn);}
    }
    internal bool Pending=>steps.Pending;
    internal bool WaitEnded=>ended;
    internal static bool IsWait(Sys4VmTrace trace)=>trace.StopOpcode==0x21C&&trace.StopReason==Sys4VmStopReason.Waiting&&
        trace.StopLabel is "native-graphics-wait-requested" or "native-graphics-wait-pending";
    internal void AfterPass(Sys4VmTrace trace)
    {
        if(IsWait(trace)){if(!ended){waiting=offered=true;Passes++;}}
        else if((waiting||trace.StopOpcode==0x21C)&&!ended){ended=true;endedAt=System.Diagnostics.Stopwatch.GetTimestamp();}
    }
    internal void AfterFrame(Sys4CanonicalFrameHost.GatedResult? frame)
    {
        if(!steps.Pending||!frame.HasValue)return;
        moved=drawing!=shown;shown=drawing;drawing=0;
        if(!offered||ended)return;offered=false;if(moved)return;
        Run(()=>steps.RunFor(SliceMilliseconds));
        if(!steps.Pending)FinishedDuringPass=Passes;
    }
    // For the host, before it starts a pass: true while the wait has ended and steps are left. No pass runs then, no input is taken and the last
    // complete picture stays.
    internal bool Hold(double milliseconds)
    {
        if(!ended||!steps.Pending)return false;
        Run(()=>steps.RunFor(milliseconds));Held();return steps.Pending;
    }
    // A caller without Hold: the rest at once.
    internal void BeforePass(){if(!ended||!steps.Pending)return;Run(()=>steps.RunToEnd());Held();}
    private void Held()=>HeldMilliseconds=(System.Diagnostics.Stopwatch.GetTimestamp()-endedAt)*1000.0/System.Diagnostics.Stopwatch.Frequency;
    // The selected target is state of the device between passes; a step that selects another one gives it back.
    private void Run(Action work)
    {
        var raster=session.Raster;var selected=raster.RequireSelectedTarget();
        work();
        if(raster.RequireSelectedTarget().Key!=selected.Key){raster.SelectNativeTarget(selected.Key,selected.Token);RestoredTargets++;}
    }
}

internal sealed class Sys4CanonicalGameSessionOwner : ICanonicalGameSessionOwner
{
    // The old canonical Editor route enabled speculative movie preparation only
    // after its first controllable FIELD wait (FIELD C8@5284). Keep that authored
    // boundary, rather than scanning partially initialized startup globals.
    internal sealed class BattlePreparationPump
    {
        private readonly Action observe;
        private bool fieldReady;
        internal BattlePreparationPump(Action observe){this.observe=observe??throw new ArgumentNullException(nameof(observe));}
        internal void AfterFramePass(Sys4VmTrace trace,Sys4CanonicalFrameHost.GatedResult? frame)
        {
            // A completed non-drawing gate is eligible too: the previous
            // complete image stays visible. Waiting for Drew would starve
            // preparation during unchanged FIELD/forecast frames.
            if(!frame.HasValue)return;
            if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||Sys4CanonicalFrameHost.IsBlockedHostPass(trace)||
                trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))return;
            if(!fieldReady)
            {
                // Native short sleep can finish synchronously or yield to its
                // worker. An empty worker poll is not the authored entry pass.
                fieldReady=trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xC8&&trace.StopByteOffset==0x5284&&
                    ((trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="native-short-sleep-completed")||
                     (trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-short-sleep-pending"&&trace.FrameExecutedInstructionCount>0));
                return; // Editor route also starts observing on the next pass.
            }
            if(trace.ActiveScriptName!="BTL.BIN")observe();
        }
    }
    private readonly Sys4CanonicalSession prepared;
    private readonly Action<Sys4InputSnapshot> applyInput;
    private readonly Action retireOwnedResources;
    private readonly Func<int,Sys4VmTrace> stepFrame824;
    private Sys4VmTrace? last;
    private bool retired;
    private Exception? retirementFailure;
    private readonly BattlePreparationPump battlePreparation;
    private bool preparationPassPending;
    internal Sys4StartOverlap966? Start966{get;set;}
    public IReadOnlyVfs Vfs=>prepared.Vfs;
    public Sys4Vm Vm=>prepared.Core.Vm;

    // The bootstrap client retains an explicit retirement boundary for its owned Sound,
    // movie helpers and device. Borrowed VFS/input services are not inferred to be owned.
    internal Sys4CanonicalGameSessionOwner(Sys4CanonicalSession prepared,Action retireOwnedResources)
        :this(prepared,new Sys4CanonicalHostInput(prepared?.Core.Vm??throw new ArgumentNullException(nameof(prepared))).ApplySnapshot,retireOwnedResources) { }

    internal Sys4CanonicalGameSessionOwner(Sys4CanonicalSession prepared,Action<Sys4InputSnapshot> applyInput,Action retireOwnedResources,Func<int,Sys4VmTrace>? privateRestoreStep824=null)
    {
        this.prepared=prepared??throw new ArgumentNullException(nameof(prepared));
        this.applyInput=applyInput??throw new ArgumentNullException(nameof(applyInput));
        this.retireOwnedResources=retireOwnedResources??throw new ArgumentNullException(nameof(retireOwnedResources));
        stepFrame824=privateRestoreStep824??prepared.Core.Vm.StepFrame;
        if(prepared.Frames==null||prepared.Movies==null)throw new InvalidOperationException("Prepared canonical frame/movie owners required.");
        battlePreparation=new BattlePreparationPump(prepared.Movies.ObserveBattleCandidates);
    }
    private void RequireLive(){if(retired)throw new ObjectDisposedException(nameof(Sys4CanonicalGameSessionOwner));Vm.RequireRunning964();}
    public void ApplyInput(Sys4InputSnapshot input){RequireLive();applyInput(input);}
    public Sys4VmTrace StepFrame(int instructionBudget){RequireLive();Start966?.BeforePass();prepared.SaveOwner956?.BeforePass();preparationPassPending=false;last=stepFrame824(instructionBudget);preparationPassPending=true;Start966?.AfterPass(last);
        prepared.Cold.Images?.Deferred963?.AfterPass(last);
        // As before 962, an upload error leaves a restored VM faulted, like every other error of its pass.
        try{prepared.MenuImages957?.AfterPass962(last);}catch{Vm.FaultNativeRestoreConstruction790();throw;}
        prepared.AfterPass963(last);return last;}
    public Sys4CanonicalFrameHost.GatedResult? PresentFrame()
    {
        RequireLive();if(last==null)throw new InvalidOperationException("A canonical VM pass must precede its frame.");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(last))throw new InvalidOperationException("Canonical instruction work is incomplete; partial frame rejected.");
        if(last.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
            throw new InvalidOperationException("Failed/terminated canonical VM cannot publish a frame.");
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(last))return null;
        var result=prepared.Frames!.NativeFrame(prepared.Movies!.Runtime,()=>Vm.TimerState.ObserveNativeManager());
        // Measured shared work after the complete frame procedure (including
        // unchanged/non-drawing frames), outside fixture observers.
        if(result.HasValue&&preparationPassPending)
        {
            preparationPassPending=false;
            battlePreparation.AfterFramePass(last,result);
        }
        Start966?.AfterFrame(result);
        return result;
    }
    public void Dispose()
    {
        if(retired){if(retirementFailure!=null)throw new InvalidOperationException("Canonical retirement previously failed.",retirementFailure);return;}
        retired=true;
        try{retireOwnedResources();}catch(Exception e){retirementFailure=e;throw;}
    }
}
}
