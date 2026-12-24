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
    public Sys4VmTrace StepFrame(int instructionBudget){RequireLive();prepared.SaveOwner956?.BeforePass();preparationPassPending=false;last=stepFrame824(instructionBudget);preparationPassPending=true;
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
