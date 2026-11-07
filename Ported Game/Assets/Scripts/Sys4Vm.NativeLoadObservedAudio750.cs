#nullable enable
using System;
using System.Threading;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Opt-in diagnostic only. Existing724 B7 refusal and normal-frame/adoption
    // guards do not consult ObservedLoadCallerBound750 and remain unconditional.
    internal void BindObservedLoadCaller750(Sys4NativeBgmFadeManager.Snapshot730 snapshot,
        ISys4NativeBgmFadeBackend backend,Func<uint> clock)
    {
        if(!nativeSaveCandidateIncomplete712||!ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||
            !NativeSavedCallbackStaged717||NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729)
            throw new InvalidOperationException("Observed audio requires its owning fresh blocked callback candidate.");
        AudioState.BindObservedLoadCaller750(snapshot,backend,TransitionState,clock);
    }
}
}
