#nullable enable
using System;

namespace Kamidori.Scripting
{

// C3 gate-3 frame procedure (Doc/CanonicalGameSessionHost.md), milestone 530: the per-frame operations a host performs after a VM pass, on the canonical owners.
// - Blocked host pass: outstanding movie host work with no instruction executed; native Run blocks the host, so no frame, no clock advance, no counted pass.
// - Gated frame (00411A40 frame branch): at the captured manager clock, Sys4NativeFrameRenderGate decides from device/copy/view/host flags, dirty state, ambient layers and
//   the movie signals whether the range pass draws and presents; the current target selection is then reset.
// - Modal movie frames use the same gated frame with the movie runtime's new-picture signal (532; the former forced modal redraw is retired).
// The clock policy (recorded live clock in production, synthetic in the probe) stays with the caller (NativeFrame's capture callback runs only when a frame happens).
internal sealed class Sys4CanonicalFrameHost
{
    private readonly Sys4CanonicalSessionCore core;
    private readonly Sys4CanonicalDeviceStack device;
    private readonly Sys4NativeFrameRenderGate gate;

    internal readonly struct GatedResult
    {
        internal readonly bool Prepared, Requested, Drew, Dirty;
        internal GatedResult(bool prepared, bool requested, bool drew, bool dirty) { Prepared = prepared; Requested = requested; Drew = drew; Dirty = dirty; }
    }

    internal Sys4CanonicalFrameHost(Sys4CanonicalSessionCore core, Sys4CanonicalDeviceStack device)
    {
        this.core = core ?? throw new ArgumentNullException(nameof(core)); this.device = device ?? throw new ArgumentNullException(nameof(device));
        gate = new Sys4NativeFrameRenderGate(core.Manager, core.Vm.RenderState);
    }

    internal static bool IsBlockedHostPass(Sys4VmTrace trace) => Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||
        trace.StopReason==Sys4VmStopReason.Waiting&&(trace.StopLabel==Sys4Vm.NativeLoadHandoffLabel834||trace.StopLabel==Sys4Vm.NativeSaveCaptureLabel945);
    internal static bool IsInstructionBudgetPass(Sys4VmTrace trace)
        =>trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="step-limit";

    // Movie signals default to none: the canonical continuation (FIELD, scenarios, battle) passes none (open item: native new-picture/copy-interlock sampling there).
    internal GatedResult GatedFrame(uint capturedClock, bool copyInterlocked = false, bool newMoviePicture = false)
    {
        var vm = core.Vm;
        var drew = gate.ExecuteCapturedFrame(device.Range, capturedClock, 1, 0, vm.SceneControlState.NativeField9D73C, vm.NativeHostFlagsA5198, vm.NativeHostField635D8,
            copyInterlocked, newMoviePicture, out var prepared, out var requested);
        var dirty = core.Manager.DirtyB574 != 0;
        device.Targets.SelectCurrent(-1);
        return new GatedResult(prepared, requested, drew, dirty);
    }

    // The unified native frame (milestone 532): while the movie runtime has outstanding host work (a Run awaiting acknowledgment) the host is blocked and presents no
    // frame; otherwise the gated frame runs with the movie runtime's own new-picture/copy-interlock signals. capture is called only when a frame happens: it applies
    // the host's clock policy and returns the captured native manager clock. Evidence (Doc/CanonicalGameSessionHost.md, 532): during the opening graphics wait the gated
    // frame is byte-identical to a forced frame; during the LOGO modal movie it draws exactly once per newly published picture. Returns null when blocked.
    // 669V diagnostic (frame journal): the movie signals the last NativeFrame passed to the gate.
    internal static bool LastNewPicture, LastCopyInterlocked;
    internal GatedResult? NativeFrame(Kamidori.Runtime.Sys4PreparedBattleMovieRuntime? movies, Func<uint> capture)
    {
        if (capture == null) throw new ArgumentNullException(nameof(capture));
        var newPicture = false; var copyInterlocked = false;
        if (movies != null)
        {
            if (movies.HasPendingHostWork) return null;
            movies.QueryNativeFrameSignals(out newPicture, out copyInterlocked);
        }
        LastNewPicture = newPicture; LastCopyInterlocked = copyInterlocked;
        return GatedFrame(capture(), copyInterlocked, newPicture);
    }
}

}
