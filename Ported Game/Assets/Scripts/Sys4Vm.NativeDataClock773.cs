#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // VM+4D7C is the native Data receiver of the existing current-data maps.
    // Unknown does not mean zero: no constructor/legacy virtual-clock epoch
    // is invented. These fields belong to this VM, never a second Data graph.
    private uint? nativeDataEpochSeconds773, nativeDataAccumulatedSeconds773, nativeDataReaderSeconds773;
    private bool nativeDataClockFaulted773;
    private ISys4RecordedHostClock? nativeDataClockOwner773;

    internal (uint? Epoch,uint? Accumulated,uint? Reader,bool Faulted) CaptureNativeDataClock773()
    {
        using var lease=EnterOwnerCapture();
        return (nativeDataEpochSeconds773,nativeDataAccumulatedSeconds773,nativeDataReaderSeconds773,nativeDataClockFaulted773);
    }

    private void RequireNativeDataClock773()
    {
        if(nativeDataClockFaulted773||nativeDataClockOwner773!=null&&!ReferenceEquals(nativeDataClockOwner773,TimerState.RecordedClock)||
            TimerState.RecordedClock is not ISys4RecordedRawDataTransaction778 raw||
            raw.RawSource770 is not (Sys4RawClockSource770.NativeWinmmTimeGetTime or Sys4RawClockSource770.SyntheticTest))
            throw new InvalidOperationException("Data bookkeeping requires its usable recorded raw-clock owner.");
    }

    // 4304C0: stores precede the fresh observation. Explicit opt-in only;
    // constructor/default development paths do not acquire a guessed epoch.
    // Version words/maps have separate owners and are not reset here.
    internal void InitializeNativeDataClock773()
    {
        using var lease=EnterOwnerCapture();RequireNativeDataClock773();
        if(nativeDataEpochSeconds773.HasValue||nativeDataAccumulatedSeconds773.HasValue||nativeDataReaderSeconds773.HasValue)
            throw new InvalidOperationException("Data clock initialization requires its fresh unknown owner.");
        TimerState.ObserveNativeDataTransaction778(Sys4DataClockOperation770.Initialization,()=>
        {
            nativeDataClockOwner773=TimerState.RecordedClock;
            nativeDataAccumulatedSeconds773=0;nativeDataReaderSeconds773=0;
        },raw=>nativeDataEpochSeconds773=raw/1000u,()=>nativeDataClockFaulted773=true);
    }

    // 4309C0's two successful numbered-reader branches stage header118 at410.
    // Called only while constructing a fresh blocked candidate. It does not
    // initialize408/40C or borrow an observed caller's epoch/shared maps.
    private void StageNativeDataReader773(Sys4NativeSaveSlot710 slot)
    {
        nativeDataReaderSeconds773=Sys4NativeSaveContainer710.U(slot.Container.Header.Span,0x118);
    }

    // 431090: copy410->40C, then sample a fresh DWORD uptime into408.
    // This component entry is not installed in the blocked source-entry
    // transition until its remaining effects and private clock are admitted.
    internal void CompleteNativeDataClock773()
    {
        using var lease=EnterOwnerCapture();RequireNativeDataClock773();
        if(!nativeDataReaderSeconds773.HasValue)
            throw new InvalidOperationException("Native Data reader time is unknown.");
        TimerState.ObserveNativeDataTransaction778(Sys4DataClockOperation770.Completion,()=>
        {
            nativeDataClockOwner773=TimerState.RecordedClock;
            nativeDataAccumulatedSeconds773=nativeDataReaderSeconds773;
        },raw=>nativeDataEpochSeconds773=raw/1000u,()=>nativeDataClockFaulted773=true);
    }

    // 430500: raw DWORD arithmetic, not unbounded Stopwatch elapsed time.
    // Returns a header word only; no serializer, disk write or load adoption.
    internal uint ObserveNativeDataSaveSeconds773()
    {
        using var lease=EnterOwnerCapture();RequireNativeDataClock773();
        if(!nativeDataEpochSeconds773.HasValue||!nativeDataAccumulatedSeconds773.HasValue)
            throw new InvalidOperationException("Native Data save clock fields are unknown.");
        uint result=0;
        TimerState.ObserveNativeDataTransaction778(Sys4DataClockOperation770.Save,()=>{},raw=>
            result=unchecked(raw/1000u+nativeDataAccumulatedSeconds773.Value-nativeDataEpochSeconds773.Value),
            ()=>nativeDataClockFaulted773=true);
        return result;
    }
}
}
