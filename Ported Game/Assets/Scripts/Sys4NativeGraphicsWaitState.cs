#nullable enable
using System;

namespace Kamidori.Scripting
{
// Kamidori004079B0/00407A30/00489C40. This is the graphics manager's
// retained state, not a duration inferred from a battle or a host frame.
internal sealed partial class Sys4NativeGraphicsWaitState
{
    private readonly Sys4TransitionState owner;
    // Embedded graphics owner begins at host+4A884: B578/B580/B584/B588
    // alias 55DFC/55E04/55E08/55E0C. Never keep two copies of those words.
    internal Sys4NativeGraphicsWaitState(Sys4TransitionState? control=null)=>owner=control??new Sys4TransitionState();
    internal uint ClockB56C { get; private set; }
    internal uint PreviousClockB570 {get;private set;}
    internal bool ManagerPassActive {get;private set;}
    internal int DirtyB574 { get; private set; }
    internal int ForceB578 { get=>owner.NativeField55DFC; private set=>owner.NativeField55DFC=value; }
    internal int PendingB57C { get; private set; }
    internal uint OriginB580 { get=>unchecked((uint)owner.NativeField55E04); private set=>owner.NativeField55E04=unchecked((int)value); }
    internal int DelayB584 { get=>owner.NativeField55E08; private set=>owner.NativeField55E08=value; }
    internal uint FlagsB588 { get=>unchecked((uint)owner.NativeField55E0C); private set=>owner.NativeField55E0C=unchecked((int)value); }

    //00484330 resets retained objects, not the whole graphics manager.
    internal void ResetRecordManager()
    {
        DirtyB574=0;ForceB578=0;OriginB580=0;DelayB584=0;
        if((FlagsB588&0x10000)!=0)FlagsB588=0;
    }

    internal void SetDelay(int delay) { OriginB580=0; DelayB584=delay; }
    internal void SetFlags(uint flags) => FlagsB588=flags;
    internal void ObserveClock(uint clock) => ClockB56C=clock;
    internal void CaptureManagerClock(uint clock){PreviousClockB570=ClockB56C;ClockB56C=clock;}
    internal bool IsOwnedBy(Sys4TransitionState control)=>ReferenceEquals(owner,control);
    //00478D80 writes B574 only when a command record is first initialized.
    internal void MarkCommandCreated()=>DirtyB574=1;

    internal bool QueryPending()
    {
        if(DelayB584!=0)
        {
            DirtyB574=1;
            if(OriginB580==0)OriginB580=ClockB56C;
            if(ClockB56C<=unchecked(OriginB580+(uint)DelayB584)&&ForceB578!=1)return true;
            OriginB580=0;DelayB584=0;
        }
        if((FlagsB588&0x10000)!=0&&PendingB57C==0)FlagsB588=0;
        return PendingB57C!=0;
    }

    internal void RequestForceCompletion()
    {
        if((FlagsB588&2)!=0)return;
        ForceB578=1;OriginB580=0;DelayB584=0;
    }

    // A failed native device begin leaves these fields untouched. The caller
    // must not consume force or lose pending effects until a pass can execute.
    internal bool BeginManager(bool deviceAvailable)
    {
        if(!deviceAvailable)return false;
        DirtyB574=0;PendingB57C=0;ManagerPassActive=true;return true;
    }
    internal bool ForceAppliesToRecord(int nativeField2D0)
        =>ForceB578==1&&(nativeField2D0&1)==0;
    internal void ReportFiniteRecord(uint recordFlags,int nativeField2D0,bool finiteChannelPending)
    {
        //00489C40 draws only active/non-suppressed records.00479170 excludes
        // detached +2D0 bit1 channels from the wait owner. Ambient flag4 does
        // not suppress finite pending inside00479170.
        if((recordFlags&0x10001)!=1)return;
        if((recordFlags&2)!=0)
        {
            DirtyB574=1;
            if(finiteChannelPending&&(nativeField2D0&1)==0)PendingB57C=1;
        }
    }
    internal void ReportOtherManagerPending(bool pending)
    {if(pending){PendingB57C=1;DirtyB574=1;}}
    // Embedded configured view calls79170 without ordinary layer active filtering.
    internal void ReportEmbeddedFiniteRecord(bool pending)
    {DirtyB574=1;if(pending)PendingB57C=1;}
    internal void ReportQueuedPending(bool pending){if(pending)PendingB57C=1;}
    internal void FinishQueuedWork(){if(PendingB57C!=0||ForceB578!=0)DirtyB574=1;}
    internal void EndManager() {ForceB578=0;ManagerPassActive=false;}
}

// The host supplies reached manager operations. Physical input is handled by
// the VM's existing recorded input owner; movie activity is not guessed from
// retained textures or pending decoder work.
internal interface ISys4NativeGraphicsWaitHost
{
    bool QueryGraphicsPending();
    bool QueryMoviesPending();
    int ReadEffectSkipOnClick();
    void RequestForceCompletion();
    void UpdateForcedManagers();
    void CompleteMovieEffects();
}

// Queue/range activation needs the same retained pending/dirty owner queried
// by21C, not merely another instance sharing the transition force words.
internal interface ISys4NativeGraphicsOwnerHost : ISys4NativeGraphicsWaitHost
{
    Sys4NativeGraphicsWaitState GraphicsState {get;}
}
}
