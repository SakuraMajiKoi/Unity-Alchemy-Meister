#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{
public readonly struct Sys4DelayedChannelSnapshot
{
    public bool Active { get; }
    public uint Start { get; }
    public uint Delay { get; }
    public int LoopMode { get; }
    public Sys4DelayedChannelSnapshot(bool active, uint start, uint delay, int loopMode)
    { Active = active; Start = start; Delay = delay; LoopMode = loopMode; }
}

// SYS4433 SoundEffect +418/+440/+468/+490: ten scheduler slots. Playback
// still uses the separate thirteen-channel sound-buffer bank.
public sealed class Sys4DelayedChannelState
{
    public const int NativeScheduleCapacity = 10; // 0048A2E0 / 0048A3A0.
    private readonly Sys4DelayedChannelSnapshot[] _slots = new Sys4DelayedChannelSnapshot[NativeScheduleCapacity];
    public bool HasPendingWork { get; private set; }
    public int ScheduleCount { get; private set; }
    public int UpperBoundRejectedCount { get; private set; }
    public int DispatchCount { get; private set; }
    public IReadOnlyList<int> LastDispatchChannels { get; private set; } = Array.Empty<int>();
    public Sys4DelayedChannelSnapshot GetSlot(int channel) => _slots[channel];

    public bool Schedule(int channel, int loopMode, int rawDelay, out string? error)
    {
        error = null;
        if (channel < 0)
        {
            // Native signed guard permits out-of-bank memory writes. Their
            // neighboring ownership is unproved; fail rather than clamp/guess.
            error = "Negative delayed channel addresses unproved native memory outside scheduler bank.";
            return false;
        }
        if (channel >= NativeScheduleCapacity)
        {
            UpperBoundRejectedCount++; // Native logs/returns 0; opcode ignores return.
            return true;
        }
        _slots[channel] = new Sys4DelayedChannelSnapshot(true,0,unchecked((uint)rawDelay),loopMode);
        HasPendingWork = true;
        ScheduleCount++;
        return true;
    }

    public void Advance(uint now, Sys4AudioState audio)
    {
        if (!HasPendingWork) return;
        HasPendingWork = false;
        var dispatched = new List<int>();
        for (var channel = 0; channel < NativeScheduleCapacity; channel++)
        {
            var slot = _slots[channel];
            if (!slot.Active) continue;
            var start = slot.Start == 0 ? now : slot.Start;
            if (unchecked(now - start) < slot.Delay)
            {
                _slots[channel] = new Sys4DelayedChannelSnapshot(true,start,slot.Delay,slot.LoopMode);
                HasPendingWork = true;
                continue;
            }
            _slots[channel] = new Sys4DelayedChannelSnapshot(false,start,slot.Delay,slot.LoopMode);
            audio.Restart(channel,slot.LoopMode); // Existing loaded channel; no new resource.
            DispatchCount++;
            dispatched.Add(channel);
        }
        LastDispatchChannels = dispatched.ToArray();
    }

    public Sys4DelayedChannelSnapshot[] CaptureSlots() => _slots.ToArray();
    //0048A350 clears418..43C and4B8 only. It does not stop sound buffers
    //or reset retained440/468/490 scheduling operands.
    internal void CancelAll()
    {
        for(var channel=0;channel<NativeScheduleCapacity;channel++)
        {
            var slot=_slots[channel];
            _slots[channel]=new Sys4DelayedChannelSnapshot(false,slot.Start,slot.Delay,slot.LoopMode);
        }
        HasPendingWork=false;
    }
    public void RestoreSlots(IReadOnlyList<Sys4DelayedChannelSnapshot> slots, bool pendingWork)
    {
        if (slots.Count != NativeScheduleCapacity) throw new ArgumentException("Delayed channel snapshot must have ten slots.");
        for (var index = 0; index < slots.Count; index++) _slots[index] = slots[index];
        HasPendingWork = pendingWork;
    }
}
}
