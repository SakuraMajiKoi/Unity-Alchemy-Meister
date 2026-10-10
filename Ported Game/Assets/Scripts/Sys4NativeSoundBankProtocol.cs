#nullable enable
using System;

namespace Kamidori.Scripting
{
internal interface ISys4NativeSoundBankChannel
{
    int Playing2460 { get; }
    int Start(int mode);
    int Stop();
    int Resume();
    void SeekTime(int milliseconds);
    int Refill(int notification);
}
internal interface ISys4NativeSoundOwnedBankChannel : ISys4NativeSoundBankChannel
{
    void Destroy();
}
internal interface ISys4NativeSoundLoadDecoder
{
    object? Initialize(Sys4NativeResourceCursor resource);
}
internal interface ISys4NativeSoundLoadChannel : ISys4NativeSoundOwnedBankChannel
{
    void AdoptDecoder(ISys4NativeSoundLoadDecoder? decoder);
    int PrepareBuffer(object format);
}
internal interface ISys4NativeSoundLoadFactory
{
    ISys4NativeSoundLoadChannel? CreateChannel(int channel, Sys4NativeSoundBankGate gate);
    ISys4NativeSoundLoadDecoder? CreateDecoder(uint signature);
    int SetPrimaryFormat(object format);
    void ReportPrimaryFormatFailure(int result);
    void ReportUnknownHeader(uint signature);
    void ReportDecoderFailure();
}

// Captured Sound constructor and wrapper/worker/load protocol. Factory owns
// real resource allocation, decoding, gain, device bootstrap and persistence.
// The caller owns native thread affinity; wrappers do not add locks absent
// from0048AAE0/AB80/AC50/ABF0. Worker callbacks own each reentrant gate.
internal sealed class Sys4NativeSoundBankProtocol : ISys4NativeSoundPlayingQuery
{
    internal const int ChannelCount = 13;
    private readonly ISys4NativeSoundBankChannel?[] channels = new ISys4NativeSoundBankChannel?[ChannelCount];
    private readonly Sys4NativeSoundBankGate[] gates = new Sys4NativeSoundBankGate[ChannelCount];
    private readonly int[] baseVolumes = new int[ChannelCount];
    private readonly int[] pendingSeek = new int[ChannelCount];
    private readonly Action<int, bool> reportInvalid;
    private readonly Action<int, int> reportUnavailable;
    private readonly Func<int, int, int> applyVolume;
    internal int Disabled538 { get; set; }
    // 0048A620 constructor-known: master530=10000, per-channel53C=0. Writers unassessed.
    internal int Master530 { get; } = 10000;
    private readonly int[] gainBypass53C = new int[ChannelCount];
    internal int ReadGainBypass(int channel) { RequireCaptured(channel); return gainBypass53C[channel]; }
    internal bool Control408Present { get; set; }
    internal int PrimaryFormatSet414 { get; private set; } //0048A620: zero.

    internal Sys4NativeSoundBankProtocol(Action<int, bool> reportInvalid,
        Action<int, int> reportUnavailable, Func<int, int, int> applyVolume)
    {
        this.reportInvalid = reportInvalid ?? throw new ArgumentNullException(nameof(reportInvalid));
        this.reportUnavailable = reportUnavailable ?? throw new ArgumentNullException(nameof(reportUnavailable));
        this.applyVolume = applyVolume ?? throw new ArgumentNullException(nameof(applyVolume));
        //0048A620, descending construction: gates, base4FC=10000,
        // pending570=0, bank5A4=null, counters710=0. No device readiness.
        for (var i = ChannelCount - 1; i >= 0; i--) { gates[i] = new Sys4NativeSoundBankGate(); baseVolumes[i] = 10000; }
    }

    private static void RequireCaptured(int channel)
    {
        if ((uint)channel >= ChannelCount)
            throw new NotSupportedException("Native Sound bank allocation is uncaptured for this channel.");
    }
    private bool SignedIndex(int channel)
    {
        if (channel < 0) RequireCaptured(channel);
        if (channel < ChannelCount) return true;
        reportInvalid(channel, false); return false;
    }

    // Only an identified producer may adopt fields. This does not execute or
    // imitate0048AF80 resource replacement. Unload/load must use these gates.
    internal void AdoptKnownChannel(int channel, ISys4NativeSoundBankChannel? owner)
    {
        RequireCaptured(channel);
        lock (gates[channel].Sync) { channels[channel] = owner; }
    }
    internal void AdoptKnownPendingSeek(int channel, int milliseconds)
    { RequireCaptured(channel); pendingSeek[channel] = milliseconds; }
    internal int ReadPendingSeek(int channel) { RequireCaptured(channel); return pendingSeek[channel]; }
    internal ISys4NativeSoundBankChannel? ReadKnownChannel(int channel) { RequireCaptured(channel); return channels[channel]; }
    internal int ReadCounter(int channel) { RequireCaptured(channel); return gates[channel].Counter; }
    internal Sys4NativeSoundBankGate ReadGate(int channel) { RequireCaptured(channel); return gates[channel]; }
    internal int ReadBaseVolume(int channel) { RequireCaptured(channel); return baseVolumes[channel]; }
    internal void StoreBaseVolume(int channel, int volume)
    { RequireCaptured(channel); baseVolumes[channel] = volume; }

    //0048B2F0: invalid index precedes suppression; write precedes suppression.
    internal int SetBaseAndPhysicalVolume(int channel, int volume)
    {
        if (!SignedIndex(channel)) return 0;
        baseVolumes[channel] = volume;
        return Disabled538 != 0 ? 1 : applyVolume(channel, volume);
    }

    //0048AAE0 uses unsigned bounds; unlike signed wrappers, negative is a
    // diagnosed invalid index. Disabled bypass precedes even index access.
    internal int Start(int channel, int mode)
    {
        if (Disabled538 != 0) return 1;
        if ((uint)channel >= ChannelCount) { reportInvalid(channel, true); return 0; }
        var owner = channels[channel];
        if (!Control408Present || owner == null) { reportUnavailable(channel, mode); return 0; }
        if (pendingSeek[channel] != 0)
        {
            owner.SeekTime(pendingSeek[channel]);
            pendingSeek[channel] = 0;
            owner = channels[channel] ?? throw new NotSupportedException("Native Sound start lost its known channel owner.");
        }
        return owner.Start(mode);
    }

    internal int Stop(int channel)
    {
        if (Disabled538 != 0) return 1;
        if (!SignedIndex(channel) || !Control408Present) return 0;
        return channels[channel]?.Stop() ?? 0;
    }
    internal int Resume(int channel)
    {
        if (Disabled538 != 0) return 1;
        if (!SignedIndex(channel) || !Control408Present) return 0;
        return channels[channel]?.Resume() ?? 0;
    }
    //0048ADA0: no disabled bypass. Absent device/channel succeeds without
    // destruction; existing pointer is checked again after owning the gate.
    internal int Unload(int channel)
    {
        if (!SignedIndex(channel)) return 0;
        if (!Control408Present || channels[channel] == null) return 1;
        lock (gates[channel].Sync)
        {
            gates[channel].Increment();
            try
            {
                var owner = channels[channel];
                if (owner != null)
                {
                    if (!(owner is ISys4NativeSoundOwnedBankChannel owned))
                        throw new NotSupportedException("Native Sound destruction owner is uncaptured.");
                    owned.Destroy();
                }
                channels[channel] = null;
            }
            finally { gates[channel].Decrement(); }
        }
        return 1;
    }

    //0048AF80: factory callbacks own decoder/resource/physical format state;
    // no inferred codec, primary buffer, allocation or readiness is supplied.
    internal int Load(int channel, Sys4NativeResourceCursor resource, ISys4NativeSoundLoadFactory factory)
    {
        if (resource == null) throw new ArgumentNullException(nameof(resource));
        if (factory == null) throw new ArgumentNullException(nameof(factory));
        if (Disabled538 != 0) { resource.Close(); return 1; }
        if (!SignedIndex(channel)) return 0;
        if (!Control408Present) { reportUnavailable(channel, 0); return 0; }
        var succeeded = false;
        lock (gates[channel].Sync)
        {
            gates[channel].Increment();
            try
            {
                if (channels[channel] != null)
                {
                    if (!(channels[channel] is ISys4NativeSoundOwnedBankChannel old))
                        throw new NotSupportedException("Native Sound replacement destruction owner is uncaptured.");
                    old.Destroy();
                }
                var replacement = factory.CreateChannel(channel, gates[channel]);
                channels[channel] = replacement;
                var signature = resource.ReadKnownHeader();
                // Authored native RIFF, OggS, AOGG little-endian markers.
                if (signature != 0x46464952u && signature != 0x5367674fu && signature != 0x47474f41u)
                    factory.ReportUnknownHeader(signature);
                else
                {
                    var decoder = factory.CreateDecoder(signature);
                    if (replacement == null)
                        throw new NotSupportedException("Native Sound load dereferences an uncaptured null channel allocation.");
                    replacement.AdoptDecoder(decoder);
                    if (decoder == null)
                        throw new NotSupportedException("Native Sound load dereferences an uncaptured null decoder allocation.");
                    var format = decoder.Initialize(resource);
                    if (format == null) factory.ReportDecoderFailure();
                    else
                    {
                        if (PrimaryFormatSet414 == 0)
                        {
                            PrimaryFormatSet414 = 1;
                            var result = factory.SetPrimaryFormat(format);
                            if (result != 0) factory.ReportPrimaryFormatFailure(result);
                        }
                        succeeded = replacement.PrepareBuffer(format) != 0;
                    }
                }
            }
            finally { gates[channel].Decrement(); }
        }
        if (!succeeded) { Unload(channel); return 0; }
        // Native applies gain after releasing gate/counter and ignores result.
        applyVolume(channel, baseVolumes[channel]);
        return 1;
    }
    public int Query(int channel)
    {
        if (Disabled538 != 0) return 0;
        if (!SignedIndex(channel) || !Control408Present) return 0;
        return channels[channel]?.Playing2460 ?? 0;
    }

    //0048A570: event52 exits before any gate/channel read. API wait errors
    // otherwise reach uncaptured native memory; reject instead of indexing it.
    internal bool DispatchNotification(uint waitResult)
    {
        if (waitResult == 52) return false;
        if (waitResult > 52) throw new NotSupportedException("Native Sound wait result has no captured channel.");
        var channel = (int)(waitResult >> 2);
        lock (gates[channel].Sync)
        {
            var owner = channels[channel];
            if (owner != null)
            {
                gates[channel].Increment();
                try { owner.Refill((int)(waitResult & 3)); }
                finally { gates[channel].Decrement(); }
            }
        }
        // Managed callback exceptions unwind the owned gate/counter rather
        // than claiming native exception cleanup equivalence.
        return true;
    }
}
}
