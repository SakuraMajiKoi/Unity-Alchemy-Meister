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
// Workspace policy identifiers, not native opcode constants. Data's native
// DWORD timeGetTime samples must retain the uptime epoch (R15), while existing
// Observe continues to return normalized virtual time. Unavailable/accelerated
// clocks cannot gain raw provenance merely by exposing their last sample.
internal enum Sys4DataClockOperation770 : byte
{ Initialization=30,Completion=31,Save=32 }
internal enum Sys4RawClockSource770 : byte
{ Unavailable=0,NativeWinmmTimeGetTime=1,SyntheticTest=2 }
internal interface ISys4RecordedRawHostClock770
{
    Sys4RawClockSource770 RawSource770 {get;}
    uint ObserveRaw770(Sys4DataClockOperation770 operation);
}
// Data's native stores precede the sample; publication and terminal failure
// must finish before the owned host can retire. Internal single-owner protocol,
// not a general callback scheduler or a new persistence/journal format.
internal interface ISys4RecordedRawDataTransaction778 : ISys4RecordedRawHostClock770
{
    uint ObserveData778(Sys4DataClockOperation770 operation,System.Action beforeSample,
        System.Action<uint,ulong> publish,System.Action fault);
}
}
