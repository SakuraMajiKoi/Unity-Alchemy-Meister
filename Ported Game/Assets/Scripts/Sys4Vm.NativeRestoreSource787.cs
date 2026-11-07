#nullable enable
using System;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreCallbackAttempted787,nativeRestoreSourceFaulted787;
    internal bool NativeRestoreCallbackReturned787{get;private set;}
    internal void FaultNativeRestoreConstruction790()
    {
        if(!nativeSaveCandidateIncomplete712)throw new InvalidOperationException("Only an incomplete restoration can be quarantined.");
        nativeRestoreSourceFaulted787=true;
    }
    internal void RequireNativeCallbackReturn787()
        =>RequireNativeCallbackReturnOwner788(false,null);
    private void RequireNativeCallbackReturnOwner788(bool attached,ISys4RecordedHostClock? clock)
    {
        RunNativeSaveInitialization718(0);
        if(nativeRestoreCallbackAttempted787||nativeRestoreSourceFaulted787||!NativeSavedCallbackStaged717||
            _returnStack.Count!=0||!_instructionsByOffset!.TryGetValue(_instructionPointer,out var at)||at.Opcode!=2||at.ArgumentCount!=0||
            nativeRestoreSound784==null||nativeRestoreSound784.Retired729||nativeRestoreMusicFaulted784||
            nativeRestoreControlFaulted785||nativeRestoreStateFaulted786||
            (attached?clock==null||!TimerState.IsNativeClock(clock)||!NativeRestoreCallerBound788:TimerState.NativeClockEnabled))
            throw new InvalidOperationException("Callback return requires its actual authored return and usable owned restoration services.");
    }
    internal void ExecuteNativeCallbackReturn788(IReadOnlyVfsResourceCatalog catalog,Func<uint,ReadOnlyMemory<byte>> resolve,ISys4RecordedHostClock clock)
    {
        RequireNativeCallbackReturnOwner788(true,clock);
        nativeRestoreCallbackAttempted787=true;
        try
        {
            using(var execution=EnterIntegerCaptureExecution())
            {StageNativeSaveCallbackReturn717(catalog,resolve);NativeInitializationInstructions718++;}
            CompleteNativeDataClock773();NativeRestoreCallbackReturned787=true;
        }
        catch{nativeRestoreSourceFaulted787=true;throw;}
    }
    internal void ExecuteNativeCallbackReturn787(IReadOnlyVfsResourceCatalog catalog,Func<uint,ReadOnlyMemory<byte>> resolve,ISys4RecordedHostClock clock)
    {
        RequireNativeCallbackReturn787();TimerState.ValidateNativeClockOrigin(clock);
        nativeRestoreCallbackAttempted787=true;
        try
        {
            TimerState.AttachNativeClock(clock);
            using(var execution=EnterIntegerCaptureExecution())
            {
                // 418360 parent-11 ->40F0C0 mode3. The existing713/717
                // transition starts the saved source at its authored entry,
                // retaining its local/return banks and saved redirect markers.
                StageNativeSaveCallbackReturn717(catalog,resolve);
                NativeInitializationInstructions718++;
            }
            // 40F0C0@40F4BF follows source/context restoration with431090.
            // Data's transaction acquires its own owner lease, outside the
            // interpreter lease; no reentrant capture or invented epoch.
            CompleteNativeDataClock773();
            NativeRestoreCallbackReturned787=true;
        }
        catch{nativeRestoreSourceFaulted787=true;throw;}
    }
}
}
