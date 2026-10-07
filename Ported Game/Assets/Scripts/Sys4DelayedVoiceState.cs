#nullable enable
using System;

namespace Kamidori.Scripting
{

public readonly struct Sys4DelayedVoiceSnapshot
{
    public bool Active { get; }
    public uint StartMilliseconds { get; }
    public uint DelayMilliseconds { get; }
    public int ResourceId { get; }
    public int LoopMode { get; }
    public bool SuppressPresentation { get; }
    public Sys4DelayedVoiceSnapshot(bool active, uint startMilliseconds, uint delayMilliseconds,
        int resourceId, int loopMode, bool suppressPresentation)
    {
        Active = active; StartMilliseconds = startMilliseconds; DelayMilliseconds = delayMilliseconds;
        ResourceId = resourceId; LoopMode = loopMode; SuppressPresentation = suppressPresentation;
    }
}

// SYS4433 voice manager +41C..42C. Single replacement request, not a queue.
public sealed class Sys4DelayedVoiceState
{
    public bool Active { get; private set; }
    public uint StartMilliseconds { get; private set; }
    public uint DelayMilliseconds { get; private set; }
    public int ResourceId { get; private set; }
    public int LoopMode { get; private set; }
    public bool SuppressPresentation { get; private set; }
    public int ScheduleCount { get; private set; }
    public int DispatchCount { get; private set; }

    public void Schedule(int resourceId, int loopMode, int rawDelay, bool suppressPresentation)
    {
        ResourceId = resourceId; LoopMode = loopMode;
        DelayMilliseconds = unchecked((uint)rawDelay);
        Active = true; StartMilliseconds = 0;
        SuppressPresentation = suppressPresentation;
        ScheduleCount++;
    }

    // 004900F0 only clears +41C, retaining every other field.
    public void Cancel() => Active = false;

    public bool Advance(uint now, Sys4VoiceTextPlaybackState voice, Sys4AudioState audio)
    {
        if (!Active) return false;
        // Preserve native zero sentinel, including repeated initialization at clock 0.
        if (StartMilliseconds == 0) StartMilliseconds = now;
        if (unchecked(now - StartMilliseconds) < DelayMilliseconds) return false;
        Active = false;
        DispatchCount++;
        voice.ClearDelayedPlaybackFlags();
        return voice.DispatchIndexedVoice(ResourceId, LoopMode, SuppressPresentation, audio);
    }

    public Sys4DelayedVoiceSnapshot Capture() => new(Active, StartMilliseconds, DelayMilliseconds,
        ResourceId, LoopMode, SuppressPresentation);
    public void Restore(Sys4DelayedVoiceSnapshot snapshot)
    {
        Active = snapshot.Active; StartMilliseconds = snapshot.StartMilliseconds;
        DelayMilliseconds = snapshot.DelayMilliseconds; ResourceId = snapshot.ResourceId;
        LoopMode = snapshot.LoopMode; SuppressPresentation = snapshot.SuppressPresentation;
    }
}
}
