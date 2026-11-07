#nullable enable
using System;

namespace Kamidori.Scripting
{
// Clean-room timer arithmetic from the pinned Kamidori timer contracts.
// Callers supply the recorded uint clock and own any authored Sleep tail.
// This does not select a live clock or replace legacy checkpoint timing.
public sealed class Sys4NativeDeadlineTimer
{
    public uint Origin { get; private set; }
    public int Duration { get; private set; } = 1;
    public int NextTick { get; private set; } = 1;
    public int Elapsed { get; private set; }
    public int Lateness { get; private set; }
    public bool Disabled { get; set; }

    // Development-only isolated continuation evidence. Capture every field,
    // including the periodic quotient cursor; Start/Restart would lose it.
    // This does not assert that any native load path preserves the timer.
    internal sealed class Snapshot730
    {
        internal readonly uint Origin;
        internal readonly int Duration,NextTick,Elapsed,Lateness;
        internal readonly bool Disabled;
        internal Snapshot730(Sys4NativeDeadlineTimer source)
        {Origin=source.Origin;Duration=source.Duration;NextTick=source.NextTick;
            Elapsed=source.Elapsed;Lateness=source.Lateness;Disabled=source.Disabled;}
    }
    internal Snapshot730 CaptureForCandidate730()=>new Snapshot730(this);
    internal static Sys4NativeDeadlineTimer CreateIsolatedCandidate730(Snapshot730 snapshot)
    {
        if(snapshot==null)throw new ArgumentNullException(nameof(snapshot));
        return new Sys4NativeDeadlineTimer{Origin=snapshot.Origin,Duration=snapshot.Duration,
            NextTick=snapshot.NextTick,Elapsed=snapshot.Elapsed,Lateness=snapshot.Lateness,Disabled=snapshot.Disabled};
    }

    public void Start(uint now,int duration)
    {Origin=now;NextTick=1;SetDuration(duration);}
    public void Restart(uint now)
    {Origin=now;NextTick=1;}
    public void SetDuration(int duration)=>Duration=duration==0?1:duration;

    // Native 0044C9C0: equality does not fire; signed nonpositive duration
    // disables this periodic query. Keep elapsed even for a pending poll.
    public int PollPeriodic(uint now)
    {
        if(Disabled||Duration<=0)return -1;
        Elapsed=unchecked((int)(now-Origin));
        var deadline=unchecked(NextTick*Duration);
        if(unchecked(deadline-Elapsed)>=0)return -1;
        return Complete(deadline);
    }

    // Native 0044C950: remaining 1..4ms invokes an actual caller-owned Sleep
    // before completing. Do not turn look-ahead into early execution.
    public int PollCompletion(uint now,Action<uint> sleepTail)
    {
        if(sleepTail==null)throw new ArgumentNullException(nameof(sleepTail));
        if(Disabled)return -1;
        Elapsed=unchecked((int)(now-Origin));
        var deadline=unchecked(NextTick*Duration);
        var remaining=unchecked(deadline-Elapsed);
        if(remaining>=5)return -1;
        if(remaining>0)
        {
            sleepTail((uint)remaining);
            deadline=unchecked(NextTick*Duration);
            Elapsed=deadline;
        }
        return Complete(deadline);
    }

    private int Complete(int deadline)
    {
        Lateness=unchecked(Elapsed-deadline);
        var previous=NextTick;
        // C# retains division-by-zero/overflow failure instead of inventing
        // success for an invalid native timer state.
        var quotient=Elapsed/Duration;
        NextTick=unchecked(quotient+1);
        return unchecked(quotient-previous);
    }
}
}
