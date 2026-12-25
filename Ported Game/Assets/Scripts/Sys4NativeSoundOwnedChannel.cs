#nullable enable
using System;

namespace Kamidori.Scripting
{
internal interface ISys4NativeSoundOwnedDecoder : ISys4NativeSoundLoadDecoder, ISys4NativeSoundStreamDecoder
{
    void Destroy();
}

// A device implementation must retain actual buffer/notification knownness.
// These capabilities do not construct a device, select a codec or invent clocks.
internal interface ISys4NativeSoundChannelDevice : ISys4NativeSoundBufferPlayback, ISys4NativeSoundStreamBuffer
{
    bool ControlPresent { get; }
    bool BufferPresent { get; }
    bool NotificationPresent { get; }
    int Prepare(object format, int bufferBytes);
    void BindRefill(Func<int, int> refill);
    void ReleaseBuffer();
    void ReleaseNotification();
}

// Fresh-channel healthy path of0048B400/48BB00,48BAB0/48BFC0.
// The bank supplies the same gate to load/start/refill/destruction. Physical
// setup, error outputs, transport and producer persistence remain explicit.
internal sealed class Sys4NativeSoundOwnedChannel : ISys4NativeSoundLoadChannel, ISys4NativeSoundLoopCount968
{
    private readonly ISys4NativeSoundChannelDevice device;
    private readonly Sys4NativeSoundBankGate gate;
    private ISys4NativeSoundOwnedDecoder? decoder;
    private Sys4NativeSoundBufferPlayback? playback;
    private Sys4NativeSoundStreamRefill? stream;
    private bool retired;

    internal Sys4NativeSoundOwnedChannel(ISys4NativeSoundChannelDevice device, Sys4NativeSoundBankGate gate)
    {
        this.device = device ?? throw new ArgumentNullException(nameof(device));
        this.gate = gate ?? throw new ArgumentNullException(nameof(gate));
    }

    internal Sys4NativeSoundBufferPlayback Playback => playback ?? throw new NotSupportedException("Sound buffer format is not prepared.");
    internal Sys4NativeSoundStreamRefill Stream => stream ?? throw new NotSupportedException("Sound stream is not prepared.");
    public int Playing2460 => playback?.Playing2460 ?? 0; //0048B400 explicitly writes zero.
    public int Loops2470 => playback?.Loops2470 ?? 0; //0048B4B0 writes zero.

    private void RequireLive()
    {
        if (retired) throw new ObjectDisposedException(nameof(Sys4NativeSoundOwnedChannel));
    }

    public void AdoptDecoder(ISys4NativeSoundLoadDecoder? owner)
    {
        RequireLive();
        if (decoder != null) throw new NotSupportedException("Replacing a decoder inside an existing channel is unassessed.");
        decoder = owner == null ? null : owner as ISys4NativeSoundOwnedDecoder
            ?? throw new NotSupportedException("Sound decoder lacks stream and destruction ownership.");
    }

    public int PrepareBuffer(object rawFormat)
    {
        RequireLive();
        // Re-preparation retains native fields not written by48BB00;until that
        // contract is implemented, reject before changing any existing owner.
        if (playback != null || device.BufferPresent || device.NotificationPresent)
            throw new NotSupportedException("Only fresh Sound channel preparation is implemented.");
        // 48BB00 reads format+8 (average bytes/sec) and +0xE (bits) from the
        // decoder's format: Ogg-built PCM or a WavePCM raw fmt chunk.
        uint average; int bits;
        if (rawFormat is Sys4NativeOggPcmFormat ogg) { average = ogg.AverageBytesPerSecond; bits = ogg.Bits; }
        else if (rawFormat is Sys4NativeRawWaveFormat wave) { average = wave.AverageBytesPerSecond; bits = wave.Bits; }
        else throw new NotSupportedException("Sound format provenance is not implemented.");
        var ownedDecoder = decoder ?? throw new NotSupportedException("Sound decoder is absent.");
        int bytes = unchecked((int)((average & 0x3fffffffu) << 1));
        playback = new Sys4NativeSoundBufferPlayback(device, bytes, gate);
        stream = new Sys4NativeSoundStreamRefill(device, ownedDecoder, playback, bits);
        device.BindRefill(stream.Refill);
        return device.Prepare(rawFormat, bytes);
    }

    public int Start(int mode) { RequireLive(); return Playback.Start(mode); }
    public int Stop() { RequireLive(); return Playback.Stop(); }
    public int Resume() { RequireLive(); return Playback.Resume(); }
    public int Refill(int notification) { RequireLive(); return Stream.Refill(notification); }
    public void SeekTime(int milliseconds)
    {
        RequireLive();
        throw new NotSupportedException("Sound seek-time producer is unassessed.");
    }

    public void Destroy()
    {
        RequireLive();
        //48BAB0 control gate affects physical retirement only.48BFC0 destroys
        // the adopted decoder afterward even when the control pointer is absent.
        if (device.ControlPresent)
        {
            if (device.BufferPresent) { Playback.Stop(); device.ReleaseBuffer(); }
            if (device.NotificationPresent) device.ReleaseNotification();
        }
        if (decoder != null) { decoder.Destroy(); decoder = null; }
        retired = true;
    }
}
}
