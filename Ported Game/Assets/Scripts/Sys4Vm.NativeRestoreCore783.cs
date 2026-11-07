#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreCoreClaimed783;
    internal Sys4NativeSavedRecordGraph723 ClaimNativeRestoreCore783()
    {
        RunNativeSaveInitialization718(0);
        if(nativeRestoreCoreClaimed783||nativeSaveGraphics722!=null||_nativeRangeRenderPass!=null||
            _nativeGraphicsWaitHost!=null||NativeInitializationInstructions718!=0||nativeSavedRecordGraph723==null||
            !nativeSavedRecordGraph723.CanMutate)
            throw new InvalidOperationException("Restore core requires its unused candidate/record owners before presentation or execution.");
        using var execution=EnterIntegerCaptureExecution();
        nativeRestoreCoreClaimed783=true; // A failed factory cannot retry against partially joined owners.
        return nativeSavedRecordGraph723;
    }
}
}
