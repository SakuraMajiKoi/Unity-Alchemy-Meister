#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
public static class ForecastHostClock
{
    public static bool OwnsClock(string scriptName) =>
        string.Equals(scriptName, "SELACT.BIN", StringComparison.OrdinalIgnoreCase);

    // Like FIELD's host clock, advance the authored millisecond polling clock
    // between display frames. Keep the sampled physical buttons through catch-up;
    // deliver triggered keyboard/controller edges only in the first logical tick.
    // Stop on ownership transfer: battle/scenario clocks require their own proof.
    public static int AdvanceMilliseconds(GameSession session, Sys4InputSnapshot input,
        int remainingMilliseconds, ref GameTickResult result)
    {
        var held = new Sys4InputSnapshot(input.IsAvailable, input.PhysicalLeftButtonDown,
            input.PhysicalRightButtonDown, input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask, 0);
        var ticks = 0;
        while (remainingMilliseconds-- > 0 && result.Status != GameTickStatus.Terminal &&
               OwnsClock(result.Trace.ActiveScriptName))
        {
            result = session.Tick(held);
            ticks++;
            ticks += ImmediatePresentationWork.Drain(session, held, true, ref result);
        }
        return ticks;
    }
}
}
