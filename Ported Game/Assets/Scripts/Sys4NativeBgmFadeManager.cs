using System;

namespace Kamidori.Scripting
{
// Native200 periodic fade and4000 voice restoration branch. Actual clock and
// voice completion queries are supplied; no invented ticks or clip-ready proxy.
internal sealed class Sys4NativeBgmFadeManager
{
    private readonly Sys4NativeBgmFade fade;
    private readonly Sys4TransitionState flags;
    private readonly Sys4NativeDeadlineTimer timer=new Sys4NativeDeadlineTimer();
    internal uint Origin=>timer.Origin;
    internal int Duration=>timer.Duration;
    internal Sys4NativeBgmFadeManager(Sys4NativeBgmFade fade,Sys4TransitionState flags)
    {this.fade=fade??throw new ArgumentNullException(nameof(fade));this.flags=flags??throw new ArgumentNullException(nameof(flags));}
    private Sys4NativeBgmFadeManager(Sys4NativeBgmFade fade,Sys4TransitionState flags,Sys4NativeDeadlineTimer capturedTimer)
        :this(fade,flags){timer=capturedTimer;}
    // Only these native flags are read/written by this manager: skip override,
    // periodic fade200 and voice restoration4000. Other host state is separate.
    internal const uint CandidateControlMask730=0x08004200u;
    internal sealed class Snapshot730
    {
        internal readonly Sys4NativeBgmFade.Snapshot727 Fade;
        internal readonly Sys4NativeDeadlineTimer.Snapshot730 Timer;
        internal readonly uint ControlFlags;
        internal Snapshot730(Sys4NativeBgmFadeManager source)
        {Fade=source.fade.CaptureForCandidate727();Timer=source.timer.CaptureForCandidate730();
            ControlFlags=source.flags.NativeControlFlags&CandidateControlMask730;}
    }
    // Caller must hold its execution/capture lease. No backend, clock or voice
    // callback is sampled. This is observed managed state, not native-load proof.
    internal Snapshot730 CaptureForCandidate730()=>new Snapshot730(this);
    internal sealed class Candidate730
    {
        internal readonly Sys4NativeBgmFade Fade;
        internal readonly Sys4TransitionState Flags;
        internal readonly Sys4NativeBgmFadeManager Manager;
        internal Candidate730(Snapshot730 snapshot,ISys4NativeBgmFadeBackend backend)
        {
            Fade=Sys4NativeBgmFade.CreateIsolatedCandidate727(snapshot.Fade,backend);
            Flags=new Sys4TransitionState();Flags.SetNativeControlFlag(snapshot.ControlFlags);
            Manager=new Sys4NativeBgmFadeManager(Fade,Flags,Sys4NativeDeadlineTimer.CreateIsolatedCandidate730(snapshot.Timer));
        }
    }
    internal static Candidate730 CreateIsolatedCandidate730(Snapshot730 snapshot,ISys4NativeBgmFadeBackend backend)
    {
        if(snapshot==null)throw new ArgumentNullException(nameof(snapshot));
        return new Candidate730(snapshot,backend);
    }
    // Proposed development binding into the candidate's EXISTING flags owner.
    // Observed managed fields only; not native preservation/clock provenance.
    internal static (Sys4NativeBgmFade Fade,Sys4NativeBgmFadeManager Manager) CreateObservedBinding750(
        Snapshot730 snapshot,ISys4NativeBgmFadeBackend backend,Sys4TransitionState flags,int savedTrack)
    {
        if(snapshot==null||flags==null)throw new ArgumentNullException();
        var observed=Sys4NativeBgmFade.CreateIsolatedCandidate727(snapshot.Fade,backend);
        observed.DesiredTrack=savedTrack; //40FAA0 restores40C; never transplant caller track.
        var manager=new Sys4NativeBgmFadeManager(observed,flags,Sys4NativeDeadlineTimer.CreateIsolatedCandidate730(snapshot.Timer));
        flags.ClearNativeControlFlag(CandidateControlMask730);
        flags.SetNativeControlFlag(snapshot.ControlFlags);
        return (observed,manager);
    }
    internal void StartAuthored(int target,int rawDuration,Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x08000000u)!=0)
        {fade.Start(target,rawDuration);fade.Advance(100);return;}
        flags.SetNativeControlFlag(0x200);
        timer.Start(clock(),rawDuration<1000?rawDuration/10:rawDuration/100);
        fade.Start(target,rawDuration<1000?10:1);
    }
    internal bool TryBeginVoiceRestoration(Func<bool> actualVoiceEnded,int field72094,int field72098,Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x4000u)==0)return false;
        // Native queries playback BEFORE the remaining field/flag guards.
        if(!actualVoiceEnded()||field72094==0||(flags.NativeControlFlags&0x200u)!=0||(field72098&1)!=0)
            return false;
        flags.ClearNativeControlFlag(0x4000);flags.SetNativeControlFlag(0x200);
        timer.Start(clock(),10);fade.Start(10000,1);return true;
    }
    internal bool Advance(Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x200u)==0)return false;
        var elapsed=timer.PollPeriodic(clock());
        if(elapsed<0)return false;
        if(!fade.Advance(elapsed))flags.ClearNativeControlFlag(0x200);
        return true;
    }
}
}
