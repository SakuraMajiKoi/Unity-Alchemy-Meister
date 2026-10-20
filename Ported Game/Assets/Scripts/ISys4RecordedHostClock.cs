#nullable enable
namespace Kamidori.Scripting
{
// Internal policy boundary. Production activation requires a recorded save-policy
// switch; a host must provide observations and actual authored sleep requests.
internal enum Sys4ClockOperation : byte
{ Manager, SleepOrigin, SystemClock, ClockSample, InputTimer, ShortSleep, CompletionTail, WaitCompletion,
  ModalSleep=25, TimedBranchSleep=28 } //25 preserves existing WorkspaceHostClockJournal purpose0..24.
internal interface ISys4RecordedHostClock
{
    ulong Time { get; }
    uint Observe(Sys4ClockOperation operation);
    void Sleep(Sys4ClockOperation operation,int milliseconds);
    bool ShortSleepCompleted();
}
}
