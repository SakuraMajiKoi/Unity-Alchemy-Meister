#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Explicit development inputs, never inferred native constants or game globals.
internal sealed class Sys4CanonicalDevelopmentProfile
{
    internal readonly uint ConstructorMilliseconds,PassAdvanceMilliseconds;
    internal readonly bool AccelerateInitialization;
    internal readonly bool RecordInitializationObservations;
    internal readonly string Provenance;
    // 665 Debug Field Map: the authored debug script (DEBUGMAP/DEBUGMAP2) whose literal closure joins the cold closure; 0 = ordinary New Game route.
    internal int DebugFieldScript{get;set;}
    internal bool PrepareTownTransition{get;set;}
    internal bool PrepareWorkshopTransition{get;set;}
    internal bool PrepareMapTransition{get;set;}
    internal bool UseNativeType3{get;set;}
    internal bool PrepareRoomOverview689{get;set;}
    internal bool PrepareAppendix691{get;set;}
    internal bool PrepareGallery693{get;set;}
    internal bool PrepareReplay696{get;set;}
    internal bool PrepareReplayPlayback698{get;set;}
    internal bool SceneSafety964{get;set;} // the player's optional filter; default off
    internal bool DeferImages963{get;set;} // a start that ends at the Title: New Game pictures are prepared when they are needed
    // 667: restart after a native 0x009 engine reset (game over): the session starts with VM+5927C=0, so SYSTEM4 skips LOGO/OP.
    internal bool EngineResetRestart{get;set;}
    internal Sys4CanonicalDevelopmentProfile(uint constructorMilliseconds,uint passAdvanceMilliseconds,bool accelerateInitialization,string provenance,bool recordInitializationObservations=true)
    {
        if(passAdvanceMilliseconds==0||passAdvanceMilliseconds>int.MaxValue||string.IsNullOrWhiteSpace(provenance))throw new ArgumentException("Explicit supported development step and provenance required.");
        ConstructorMilliseconds=constructorMilliseconds;PassAdvanceMilliseconds=passAdvanceMilliseconds;
        AccelerateInitialization=accelerateInitialization;Provenance=provenance;
        RecordInitializationObservations=recordInitializationObservations;
    }
}

// One recorded clock/binding for initialization and live play. Only this opt-in
// development profile advances initialization without physical waits. No legacy
// checkpoint, owner reconstruction, arbitrary serialization or native-time claim.
internal sealed class Sys4CanonicalDevelopmentTiming
{
    // Reference observation transfers no clock/input ownership. Live handoff
    // continues to require an idle timer on the accelerated FIELD boundary.
    internal static bool CanObserveFieldBoundary(bool reference,bool yieldPending,bool sleepPending,bool shortSleepPending)
        =>reference||!(yieldPending||sleepPending||shortSleepPending);
    private readonly Func<uint> realSample;
    private readonly Action<uint> realShortSleep,realTail,realModal,realTimed;
    private readonly Func<bool> realShortCompleted;
    private readonly uint passAdvance;
    private readonly bool recordInitialization;
    private uint stamp,liveBase,liveOrigin;
    private bool accelerated,initializing=true;
    private bool recordingStopped;
    private WorkspaceHostClockJournal.Clock? recordedClock;
    internal bool IsInitializing=>initializing;
    internal bool IsAccelerated=>accelerated;
    internal Sys4CanonicalDevelopmentTiming(Sys4CanonicalDevelopmentProfile profile,Func<uint> sample,Action<uint> shortSleep,
        Func<bool> shortCompleted,Action<uint> tail,Action<uint> modal,Action<uint> timed)
    {
        if(profile==null||sample==null||shortSleep==null||shortCompleted==null||tail==null||modal==null||timed==null)
            throw new ArgumentNullException("Development timing requires explicit live host capabilities.");
        realSample=sample;realShortSleep=shortSleep;realShortCompleted=shortCompleted;realTail=tail;realModal=modal;realTimed=timed;
        passAdvance=profile.PassAdvanceMilliseconds;accelerated=profile.AccelerateInitialization;liveOrigin=realSample();
        recordInitialization=profile.RecordInitializationObservations;
    }
    internal void BeginInitializationPass(bool instructionContinuation,bool asynchronousHostBlocked)
    {
        if(!initializing)throw new InvalidOperationException("Initialization driver already detached.");
        if(accelerated&&!instructionContinuation&&!asynchronousHostBlocked)stamp=unchecked(stamp+passAdvance);
    }
    private uint Sample()=>accelerated?stamp:unchecked(liveBase+realSample()-liveOrigin);
    private void ShortSleep(uint ms){if(ms>=10)throw new ArgumentOutOfRangeException(nameof(ms));if(accelerated)stamp=unchecked(stamp+ms);else realShortSleep(ms);}
    private bool ShortCompleted()=>accelerated||realShortCompleted();
    private void Tail(uint ms){if(ms<1||ms>4)throw new ArgumentOutOfRangeException(nameof(ms));if(accelerated)stamp=unchecked(stamp+ms);else realTail(ms);}
    private void Modal(uint ms){if(accelerated){if(ms!=0)throw new ArgumentOutOfRangeException(nameof(ms));}else realModal(ms);}
    private void Timed(uint ms){if(ms>=50)throw new ArgumentOutOfRangeException(nameof(ms));if(accelerated)stamp=unchecked(stamp+ms);else realTimed(ms);}
    internal (WorkspaceHostClockJournal Journal,WorkspaceHostClockJournal.Clock Clock) Record(int input,ulong virtualOrigin)
    {
        if(recordedClock!=null)throw new InvalidOperationException("Development timing already has its recorded owner.");
        var result=WorkspaceHostClockJournal.Record(input,virtualOrigin,Sample,ShortSleep,ShortCompleted,Tail,Modal,Timed);
        recordedClock=result.Clock;
        if(!recordInitialization){recordedClock.StopRecordingForDevelopmentLive();recordingStopped=true;recordedClock.UseDataSource974(realSample);}
        return result;
    }
    internal void CompleteInitialization(Sys4TimerState timer)
    {
        if(!initializing||timer==null||recordedClock==null||!recordedClock.OwnsBinding(timer.RecordedClock)||timer.HasYieldRequest||timer.NativeSleepPending||timer.NativeShortSleepPending)
            throw new InvalidOperationException("FIELD handoff requires an idle recorded timer and an attached initialization driver.");
        var continuous=Sample();var origin=realSample();liveBase=continuous;liveOrigin=origin;
        if(!recordingStopped){recordedClock.StopRecordingForDevelopmentLive();recordingStopped=true;}
        accelerated=false;initializing=false;
    }
}
}
