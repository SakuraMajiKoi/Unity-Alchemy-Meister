#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
public static class CombatHostClock
{
    // Reached first-battle owners, reviewed against original scripts. Helpers
    // finish through immediate draining; unrelated scenario roots remain gates.
    public static bool OwnsClock(string name) =>
        name is "BTL.BIN" or "COMMITBTL.BIN" or "ADDEXP.BIN" or "REWARD.BIN" or "ADDITEM.BIN" or "SC4500.BIN";

    public static int RemainingMilliseconds(int elapsed,ulong before,ulong after)
    {
        var consumed=after>before?after-before:1UL;
        return consumed>=(ulong)Math.Max(0,elapsed)?0:elapsed-(int)consumed;
    }

    public static int AdvanceMilliseconds(GameSession session, Sys4InputSnapshot input,
        int remainingMilliseconds, ref GameTickResult result)
        => AdvanceMilliseconds(session,input,remainingMilliseconds,ref result,out _);

    public static int AdvanceMilliseconds(GameSession session, Sys4InputSnapshot input,
        int remainingMilliseconds, ref GameTickResult result,out int unspentMilliseconds)
    {
        var held = new Sys4InputSnapshot(input.IsAvailable, input.PhysicalLeftButtonDown,
            input.PhysicalRightButtonDown, input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask, 0);
        var ticks = 0;
        while(remainingMilliseconds > 0 && result.Status != GameTickStatus.Terminal &&
              OwnsClock(result.Trace.ActiveScriptName))
        {
            // A reached C8 is an authored wait, not one catch-up millisecond.
            // Do not spend a fractional remainder on another full sleep.
            if(result.Trace.StopOpcode==0xC8 &&
                session.Prologue!.Vm.TimerState.LastSleepDuration>(uint)remainingMilliseconds)break;
            var before=session.Prologue!.Vm.TimerState.VirtualTimeMilliseconds;
            result = session.Tick(held);
            ticks++;
            ticks += ImmediatePresentationWork.Drain(session, held, true, ref result);
            remainingMilliseconds=RemainingMilliseconds(remainingMilliseconds,before,
                session.Prologue.Vm.TimerState.VirtualTimeMilliseconds);
        }
        unspentMilliseconds=remainingMilliseconds;
        return ticks;
    }
}
}
