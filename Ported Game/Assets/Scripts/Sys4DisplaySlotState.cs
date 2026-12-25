#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{
public sealed class Sys4DisplaySlotEvent
{
    public int Channel { get; }
    public uint EventCode { get; }
    public int Slot { get; }
    public int Value { get; }

    internal Sys4DisplaySlotEvent(int channel, uint eventCode, int slot, int value)
    {
        Channel = channel;
        EventCode = eventCode;
        Slot = slot;
        Value = value;
    }
}

public sealed class Sys4DisplaySlotState
{
    private readonly List<Sys4DisplaySlotEvent> _events = new();
    private readonly Dictionary<int, bool> _pendingByChannel = new();
    private readonly Dictionary<int, int> _requestedValues = new();
    private readonly Dictionary<int, Sys4ChannelFieldPair> _channelFields = new();
    private readonly List<Sys4VoicePlaybackEvent> _voiceEvents = new();

    public int CurrentChannel { get; private set; }
    public int RequestCount { get; private set; }
    public int PendingClearCount { get; private set; }
    public int GatedSkipCount { get; private set; }
    public int ChannelFieldWriteCount { get; private set; }
    public int LastChannelFieldWrite { get; private set; }
    public int VoiceEventRequestCount { get; private set; }
    public IReadOnlyList<Sys4VoicePlaybackEvent> VoiceEvents => _voiceEvents;
    public Sys4VoicePlaybackEvent? LatestVoiceEvent => _voiceEvents.Count == 0 ? null : _voiceEvents[^1];
    public IReadOnlyList<Sys4DisplaySlotEvent> Events => _events;
    public Sys4DisplaySlotEvent? LatestEvent => _events.Count == 0 ? null : _events[^1];

    public void SetCurrentChannel(int channel) => CurrentChannel = channel;
    public void SetPending(int channel, bool pending) => _pendingByChannel[channel] = pending;
    public bool IsPending(int channel) => _pendingByChannel.TryGetValue(channel, out var pending) && pending;
    public bool TryGetRequestedValue(int slot, out int value) => _requestedValues.TryGetValue(slot, out value);
    public bool TryGetChannelFields(int channel, out Sys4ChannelFieldPair pair) =>
        _channelFields.TryGetValue(channel, out pair!);

    internal void RecordGatedSkip() => GatedSkipCount++;

    internal void Enqueue(int slot, int value)
    {
        var channel = CurrentChannel;
        var eventCode = 0x20000000u;
        if (IsPending(channel))
        {
            eventCode = 0x20000001u;
            _pendingByChannel[channel] = false;
            PendingClearCount++;
        }

        _events.Add(new Sys4DisplaySlotEvent(channel, eventCode, slot, value));
        _requestedValues[slot] = value;
        RequestCount++;
    }

    internal void SetChannelFields(int channel, int nativeFieldMinus10, int nativeFieldMinus0C)
    {
        var resolvedChannel = channel == 0 ? CurrentChannel : channel;
        _channelFields[resolvedChannel] = new Sys4ChannelFieldPair(nativeFieldMinus10, nativeFieldMinus0C);
        LastChannelFieldWrite = resolvedChannel;
        ChannelFieldWriteCount++;
    }

    internal void EnqueueVoice(int channel, int voiceId, int loopMode = 0)
    {
        var resolvedChannel = channel == 0 ? CurrentChannel : channel;
        var eventCode = 0x40000000u;
        if (IsPending(resolvedChannel))
        {
            eventCode = 0x40000001u;
            _pendingByChannel[resolvedChannel] = false;
            PendingClearCount++;
        }
        _voiceEvents.Add(new Sys4VoicePlaybackEvent(resolvedChannel, eventCode, voiceId, loopMode));
        VoiceEventRequestCount++;
    }
}

public sealed class Sys4VoicePlaybackEvent
{
    public int Channel { get; }
    public uint EventCode { get; }
    public int VoiceId { get; }
    public int LoopMode { get; }

    internal Sys4VoicePlaybackEvent(int channel, uint eventCode, int voiceId, int loopMode)
    {
        LoopMode = loopMode;
        Channel = channel;
        EventCode = eventCode;
        VoiceId = voiceId;
    }
}

public sealed class Sys4ChannelFieldPair
{
    public int NativeFieldMinus10 { get; }
    public int NativeFieldMinus0C { get; }

    internal Sys4ChannelFieldPair(int nativeFieldMinus10, int nativeFieldMinus0C)
    {
        NativeFieldMinus10 = nativeFieldMinus10;
        NativeFieldMinus0C = nativeFieldMinus0C;
    }
}
}
