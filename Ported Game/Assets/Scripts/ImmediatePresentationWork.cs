#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
public static class ImmediatePresentationWork
{
    // Operational bound, not authored timing. First battle's restored FIELD
    // needs 427 consecutive 500-instruction slices (CombatC3Compact/BurstProof).
    // Round to the next power of two; exhaustion still fails before publication.
    private const int MaximumContinuationTicks = 512;

    public static bool IsUnprovedOwnershipBoundary(string name) =>
        name is "AIM.BIN" or "BUNKI.BIN" ||
        (name != "SC4500.BIN" && name.Length>2 && char.IsDigit(name[2]) &&
         name.StartsWith("SC", StringComparison.OrdinalIgnoreCase) &&
         name.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase));

    // FIELD -> SELACT -> calculation helpers is immediate construction. Only
    // VM waits terminate that construction; a different active helper does not.
    // Keep individual logical ticks journaled, and never repeat input edges.
    public static int Drain(GameSession session, Sys4InputSnapshot input,
        bool ownedAtTickStart, ref GameTickResult result)
    {
        if (!ownedAtTickStart) return 0;
        using var integerPins=session.Prologue?.Vm.PinIntegerBuffersForImmediateWork();
        var held = new Sys4InputSnapshot(input.IsAvailable, input.PhysicalLeftButtonDown,
            input.PhysicalRightButtonDown, input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask, 0);
        var ticks = 0;
        while (result.Status != GameTickStatus.Terminal &&
               result.Trace.StopReason == Sys4VmStopReason.StepLimit &&
               !IsUnprovedOwnershipBoundary(result.Trace.ActiveScriptName))
        {
            if (ticks == MaximumContinuationTicks)
                throw new InvalidOperationException($"Immediate presentation work exceeded the FIELD continuation safeguard at {result.Trace.ActiveScriptName}/0x{result.Trace.StopByteOffset:X}.");
            result = session.Tick(held);
            ticks++;
        }
        return ticks;
    }
}
}
