using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Controller classification only: real VM traces, input journal and frame
// procedure stay unchanged. A worker poll is not another route decision.
internal static class CanonicalRoutePass570
{
    internal static bool IsEmptyShortSleepPoll(Sys4VmTrace trace)
        =>trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0xc8&&
          trace.StopLabel=="native-short-sleep-pending"&&trace.FrameExecutedInstructionCount==0;

    // Route administrative accounting only. VM/manager/text clocks and pixels
    // can progress on these passes; the host still ticks/presents/journals them.
    // Message waits deliberately stay counted/observed: fixture input advances
    // them. Instruction-bearing requests and completion passes are not polls.
    internal static bool IsPassiveNarrativePoll(Sys4VmTrace trace)
        =>trace.StopReason==Sys4VmStopReason.Waiting&&trace.FrameExecutedInstructionCount==0&&
          trace.StopLabel is "native-timed-text-pending" or "native-graphics-wait-pending" or
            "native-wait-pending" or "native-transition-pending" or "native-manager-pending";

    internal static bool IsAuthoredShortSleep(Sys4VmTrace trace,int offset)
        =>trace.StopOpcode==0xc8&&trace.StopByteOffset==offset&&
          ((trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="native-short-sleep-completed")||
           (trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-short-sleep-pending"&&trace.FrameExecutedInstructionCount>0));

    internal static Sys4InputSnapshot Snapshot(Sys4InputState input)
        =>new Sys4InputSnapshot(input.IsAvailable,input.PhysicalLeftButtonDown,input.PhysicalRightButtonDown,
            input.SwapMouseButtons,input.CursorX,input.CursorY);

    internal static bool IsMenuCallbackWait(Sys4VmTrace trace,int callbacks,int offset)
        =>callbacks==0&&IsAuthoredShortSleep(trace,offset);
}
}
