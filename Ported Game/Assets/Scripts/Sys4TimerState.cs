#nullable enable
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{

public sealed partial class Sys4TimerState
{
    private bool _yieldRequested;
    internal bool HasYieldRequest => _yieldRequested;
    private ulong _nextCallbackTimeMilliseconds;
    internal uint NativeCallbackOrigin=>_nativeCallbackOrigin;
    internal ISys4RecordedHostClock? RecordedClock=>_nativeClock;
    // Sticky provenance for development resume. This is observed legacy-port
    // phase remapping, never a recovered historical native clock origin.
    internal bool UsesCompatibilityCallbackPhase {get;private set;}
    internal void AttachCompatibilityClockFromLegacyCallbackPhase(ISys4RecordedHostClock clock)
    {
        if(_nativeClock!=null)throw new System.InvalidOperationException("Compatibility clock already attached.");
        ValidateNativeClockOrigin(clock);
        // Restrict the bridge to a witnessed registered timer in the native
        // positive signed elapsed domain. Other histories need their own proof.
        if(CallbackRegistrationCount==0||CallbackTargetWordOffset<0||CallbackDuration>int.MaxValue||
            _nextCallbackTimeMilliseconds<CallbackDuration)
            throw new System.InvalidOperationException("Compatibility callback phase is unavailable.");
        var legacyOrigin=_nextCallbackTimeMilliseconds-CallbackDuration;
        if(VirtualTimeMilliseconds<legacyOrigin||VirtualTimeMilliseconds-legacyOrigin>int.MaxValue)
            throw new System.InvalidOperationException("Compatibility callback elapsed domain is unsupported.");
        AttachNativeClock(clock);
        // The recorded-clock contract returns normalized virtual DWORD time
        // (WorkspaceHostClockJournal.Clock.Observe), not raw host timeGetTime.
        // Preserve the port deadline at attachment. Sampling then subtracting
        // the old elapsed interval would incorrectly postpone it by setup time.
        UsesCompatibilityCallbackPhase=true;
        _nativeCallbackOrigin=unchecked((uint)legacyOrigin);
    }
    internal bool NativeClockEnabled{[MethodImpl(MethodImplOptions.AggressiveInlining)]get=>_nativeClock!=null;}
    internal bool IsNativeClock(ISys4RecordedHostClock clock)=>ReferenceEquals(_nativeClock,clock);
    internal void AttachNativeClock(ISys4RecordedHostClock clock)
    {
        ValidateNativeClockOrigin(clock);
        _nativeClock=clock;
        _nativeSleep??=new Sys4NativeDeadlineTimer();
    }
    internal void ValidateNativeClockOrigin(ISys4RecordedHostClock clock)
    {
        if(clock==null)throw new System.ArgumentNullException(nameof(clock));
        ValidateNativeClockOrigin(clock.Time);
    }
    internal void ValidateNativeClockOrigin(ulong time)
    {
        if(time!=VirtualTimeMilliseconds||_yieldRequested||NativeSleepPending||NativeShortSleepPending)
            throw new System.InvalidOperationException("Native clock activation must preserve an idle VM clock origin.");
    }
    private uint Observe(Sys4ClockOperation operation)
    {
        var now=_nativeClock!.Observe(operation);
        VirtualTimeMilliseconds=_nativeClock.Time;
        return now;
    }
    internal void BeginNativeHostPass()
    {if(_nativeClock!=null)Observe(Sys4ClockOperation.Manager);}
    internal uint ObserveNativeManager()=>Observe(Sys4ClockOperation.Manager);
    // The same recorded owner advances normalized VM time and returns the raw
    // DWORD for native Data's separately proved unsigned seconds calculation.
    // This does not synthesize an origin or install any restored Data fields.
    internal uint ObserveNativeDataRaw770(Sys4DataClockOperation770 operation)
    {
        if(_nativeClock is not ISys4RecordedRawHostClock770 raw)
            throw new System.InvalidOperationException("Recorded raw Data clock is unavailable.");
        var result=raw.ObserveRaw770(operation);
        VirtualTimeMilliseconds=_nativeClock.Time;
        return result;
    }
    internal uint ObserveNativeDataTransaction778(Sys4DataClockOperation770 operation,
        System.Action beforeSample,System.Action<uint> publish,System.Action fault)
    {
        var owner=_nativeClock;
        if(owner is not ISys4RecordedRawDataTransaction778 transaction)
            throw new System.InvalidOperationException("Recorded Data publication capability is unavailable.");
        void RequireOwner()
        {if(!ReferenceEquals(owner,_nativeClock))throw new System.InvalidOperationException("Data clock owner changed during publication.");}
        return transaction.ObserveData778(operation,()=>{RequireOwner();beforeSample();},(raw,time)=>
        {
            RequireOwner();
            VirtualTimeMilliseconds=time;
            publish(raw);
        },fault);
    }
    internal int TimedBranchOriginSamples742 {get;private set;}
    internal uint LastTimedBranchOrigin742 {get;private set;}
    // D5@42606A invokes44C8F0: sample timeGetTime now,before row sorting.
    // SleepOrigin is the existing restart/start timer observation purpose;
    // this does not invent or translate an original save's clock epoch.
    internal ulong ObserveNativeTimedBranchOrigin742()
    {
        if(_nativeClock==null)throw new System.InvalidOperationException("Timed origin requires its recorded clock.");
        LastTimedBranchOrigin742=Observe(Sys4ClockOperation.SleepOrigin);
        TimedBranchOriginSamples742++;
        return VirtualTimeMilliseconds;
    }
    // 004085D0: Sleep1 for a far record, Sleep(delay<50) before dispatch, Sleep0 after dispatch.
    // Sleep itself does not observe the clock; caller retains its pre-sleep elapsed sample.
    internal void SleepNativeTimedBranch(int milliseconds,bool yield)
    {
        if(_nativeClock==null||NativeSleepPending||NativeShortSleepPending||milliseconds is <0 or >=50)
            throw new System.InvalidOperationException("Timed manager sleep requires an idle recorded clock and duration0..49.");
        _nativeClock.Sleep(Sys4ClockOperation.TimedBranchSleep,milliseconds);
        LastSleepDuration=(uint)milliseconds;SleepRequestCount++;
        if(yield)_yieldRequested=true;
    }
    internal void SleepNativeModalZero()
    {
        if(_nativeClock==null||NativeSleepPending||NativeShortSleepPending)
            throw new System.InvalidOperationException("Native modal yield requires recorded idle clock owner.");
        _nativeClock.Sleep(Sys4ClockOperation.ModalSleep,0);
        //Sleep0 yields; it does not observe timeGetTime or advance virtual time.
    }
    //00411A40 per-pass Sleep(n<10) after a manager branch (e.g. 00411390 then Sleep(2)):
    //the same real short-sleep host as authored C8 short sleeps, without script yield bookkeeping.
    internal void SleepNativeHostShort(int milliseconds)
    {
        if(_nativeClock==null||NativeSleepPending||NativeShortSleepPending||milliseconds is <0 or >=10)
            throw new System.InvalidOperationException("Native host short sleep requires recorded idle clock owner.");
        _nativeClock.Sleep(Sys4ClockOperation.ShortSleep,milliseconds);
        NativeShortSleepPending=!_nativeClock.ShortSleepCompleted();
    }
    internal bool PollNativeShortSleep()
    {
        if(!NativeShortSleepPending)return true;
        if(!_nativeClock!.ShortSleepCompleted())return false;
        NativeShortSleepPending=false;
        return true;
    }
    internal bool PollNativeSleep()
    {
        if(!NativeSleepPending)return true;
        var result=_nativeSleep!.PollCompletion(Observe(Sys4ClockOperation.WaitCompletion),
            milliseconds=>_nativeClock!.Sleep(Sys4ClockOperation.CompletionTail,(int)milliseconds));
        if(result<0)return false;
        NativeSleepPending=false;
        return true;
    }
    internal void RecordSuppressedSleep()=>SuppressedSleepCount++;
    //0044C8C0/0044C950 on the recorded clock (same origin/poll/tail purposes as C8).
    internal uint ObserveNativeDeadlineOrigin()
    {
        if(_nativeClock==null)throw new System.InvalidOperationException("Native deadline timer requires recorded clock.");
        return Observe(Sys4ClockOperation.SleepOrigin);
    }
    internal int PollNativeDeadline(Sys4NativeDeadlineTimer timer)
    {
        if(_nativeClock==null||timer==null)throw new System.InvalidOperationException("Native deadline poll requires recorded clock.");
        return timer.PollCompletion(Observe(Sys4ClockOperation.WaitCompletion),
            milliseconds=>_nativeClock!.Sleep(Sys4ClockOperation.CompletionTail,(int)milliseconds));
    }

    //0044C9C0 periodic query (same deadline-timer object family/purpose as0044C950).
    internal int PollNativePeriodic(Sys4NativeDeadlineTimer timer)
    {
        if(_nativeClock==null||timer==null)throw new System.InvalidOperationException("Native periodic poll requires recorded clock.");
        return timer.PollPeriodic(Observe(Sys4ClockOperation.WaitCompletion));
    }

    public bool WaitsSuppressed { get; set; }
    public ulong VirtualTimeMilliseconds { get; private set; }
    public int SleepRequestCount { get; private set; }
    public int ShortSleepCount { get; private set; }
    public int ScheduledSleepCount { get; private set; }
    public int SuppressedSleepCount { get; private set; }
    public int CallbackRegistrationCount { get; private set; }
    public int CallbackDispatchCount { get; private set; }
    public uint LastSleepDuration { get; private set; }
    public uint CallbackDuration { get; private set; }
    public int CallbackTargetWordOffset { get; private set; } = -1;
    public uint NativeField55DF0 { get; private set; }
    public uint NativeField55DF4 { get; private set; }
    public int ClockSampleCount { get; private set; }
    public int DirectClockReadCount { get; private set; }
    // Keep legacy hot counters together; allocate deadline state only when the
    // recorded policy is explicitly attached.
    private ISys4RecordedHostClock? _nativeClock;
    private Sys4NativeDeadlineTimer? _nativeSleep;
    private uint _nativeCallbackOrigin;
    internal bool NativeSleepPending {get;private set;}
    internal bool NativeShortSleepPending {get;private set;}

    public void AdvanceHostTime(uint milliseconds)
    {
        if(_nativeClock!=null)throw new System.InvalidOperationException("Recorded native clock cannot accept invented elapsed time.");
        VirtualTimeMilliseconds += milliseconds;
    }

    // The embedded graphics clock is the same native 55DF0/55DF4 pair.
    // Journal Time is rebased VM time; Observe returns the native DWORD tick.
    internal void SampleNativeGraphicsClock(Sys4NativeGraphicsWaitState manager)
    {
        if(_nativeClock==null)throw new System.InvalidOperationException("Native graphics sample requires recorded clock.");
        var now=Observe(Sys4ClockOperation.ClockSample);
        manager.CaptureManagerClock(now);
        NativeField55DF4=manager.PreviousClockB570;
        NativeField55DF0=manager.ClockB56C;
        ClockSampleCount++;
    }

    public void SampleClock()
    {
        if(_nativeClock!=null)Observe(Sys4ClockOperation.ClockSample);
        NativeField55DF4 = NativeField55DF0;
        NativeField55DF0 = unchecked((uint)VirtualTimeMilliseconds);
        ClockSampleCount++;
    }

    public int ReadSystemClock()
    {
        if(_nativeClock!=null)Observe(Sys4ClockOperation.SystemClock);
        DirectClockReadCount++;
        return unchecked((int)VirtualTimeMilliseconds);
    }

    public void RequestSleep(int duration)
    {
        if (WaitsSuppressed)
        {
            SuppressedSleepCount++;
            return;
        }

        var milliseconds = unchecked((uint)duration);
        if(_nativeClock!=null&&duration<0)
            throw new System.ArgumentOutOfRangeException(nameof(duration),"Native DWORD sleep cancellation is not implemented.");
        LastSleepDuration = milliseconds;
        SleepRequestCount++;
        _yieldRequested = true;
        if (duration < 10)
            ShortSleepCount++;
        else
        {
            ScheduledSleepCount++;
        }
        if(_nativeClock==null)VirtualTimeMilliseconds += milliseconds;
        else if(duration<10)
        {
            _nativeClock.Sleep(Sys4ClockOperation.ShortSleep,duration);
            NativeShortSleepPending=!_nativeClock.ShortSleepCompleted();
        }
        else
        {
            _nativeSleep!.Start(Observe(Sys4ClockOperation.SleepOrigin),duration);
            NativeSleepPending=true;
        }
    }


    public void RegisterCallback(int duration, int targetWordOffset)
    {
        var milliseconds = unchecked((uint)duration);
        CallbackDuration = milliseconds == 0 ? 1u : milliseconds;
        CallbackTargetWordOffset = targetWordOffset;
        if(_nativeClock==null)_nextCallbackTimeMilliseconds = VirtualTimeMilliseconds + CallbackDuration;
        else _nativeCallbackOrigin=Observe(Sys4ClockOperation.InputTimer);
        CallbackRegistrationCount++;
    }

    internal void SetNativeCallbackTarget(int targetWordOffset)=>CallbackTargetWordOffset=targetWordOffset;

    internal bool TryDispatchNativeCallback(bool skip,out int targetWordOffset)
    {
        var now=Observe(Sys4ClockOperation.InputTimer);
        targetWordOffset=CallbackTargetWordOffset;
        if(unchecked((int)CallbackDuration)>unchecked((int)(now-_nativeCallbackOrigin))&&!skip)return false;
        // Native CD resets origin even when target is -1. It does not call
        // completion-tail or periodic timer helpers.
        _nativeCallbackOrigin=now;
        if(targetWordOffset==-1)return false;
        CallbackDispatchCount++;
        return true;
    }

    public bool TryDispatchCallback(out int targetWordOffset)
    {
        targetWordOffset = CallbackTargetWordOffset;
        if (targetWordOffset == -1 || VirtualTimeMilliseconds < _nextCallbackTimeMilliseconds)
            return false;
        // Native 0xCD resets the timer origin but retains the registered callback.
        _nextCallbackTimeMilliseconds = VirtualTimeMilliseconds + CallbackDuration;
        CallbackDispatchCount++;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TakeYieldRequest()
    {
        var requested = _yieldRequested;
        _yieldRequested = false;
        return requested;
    }
}
}
