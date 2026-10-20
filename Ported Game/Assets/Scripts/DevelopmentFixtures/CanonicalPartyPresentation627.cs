#nullable enable
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Observation only: a script wait or a retained texture is insufficient proof
// of a newly drawn Party frame. Never drives the VM, clock or renderer.
internal static class CanonicalPartyPresentation627
{
    internal static bool IsDrawn(bool authoredEntryComplete,Sys4VmTrace pass,
        Sys4CanonicalFrameHost.GatedResult? frame)
        =>authoredEntryComplete&&pass.ActiveScriptName=="FELLOW.BIN"&&
          pass.StopOpcode==0xC8&&pass.StopByteOffset==0xEC0&&
          (pass.StopReason==Sys4VmStopReason.Waiting&&pass.StopLabel=="native-short-sleep-pending"||
           pass.StopReason==Sys4VmStopReason.StepLimit&&pass.StopLabel=="native-short-sleep-completed")&&
          frame.HasValue&&frame.Value.Drew;
}
}
