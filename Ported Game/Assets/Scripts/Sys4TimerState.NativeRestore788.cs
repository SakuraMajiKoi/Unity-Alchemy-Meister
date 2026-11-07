#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4TimerState
{
    // Witnessed current canonical caller time, not a reconstructed save epoch.
    // Data's saved seconds still complete through raw WinMM at source entry.
    internal void AdoptObservedRestoreOrigin788(ulong observed)
    {
        if(_nativeClock!=null||VirtualTimeMilliseconds!=0||_yieldRequested||NativeSleepPending||NativeShortSleepPending||CallbackRegistrationCount!=0)
            throw new InvalidOperationException("Observed restore origin requires its unused private clock owner.");
        VirtualTimeMilliseconds=observed;
    }
}
}

