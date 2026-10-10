#nullable enable
using System;

namespace Kamidori.Scripting
{
// 0048AF80 factory callbacks for the physical bank: owned channel on a physical
// channel device, OggS decoder on an explicit codec owner. RIFF/AOGG decoder
// families, gain mapping and canonical installation remain unimplemented.
internal sealed class Sys4NativeOggSoundFactory : ISys4NativeSoundLoadFactory
{
    private sealed class Decoder : ISys4NativeSoundOwnedDecoder
    {
        private readonly Sys4NativeOggInitialization owner;
        private readonly ISys4NativeOggDecodeCodec codec;
        internal Decoder(Sys4NativeOggInitialization owner, ISys4NativeOggDecodeCodec codec) { this.owner = owner; this.codec = codec; }
        public object? Initialize(Sys4NativeResourceCursor resource) => owner.Initialize(resource);
        public int DecodeNext() => owner.DecodeNext();
        public int ReadLength() => owner.ReadLength();
        public byte[] ReadData() => owner.ReadData();
        public void Rewind() => ((ISys4NativeSoundStreamDecoder)owner).Rewind();
        // Native deleting destructor (46DD20) retires codec state;the owned
        // transport then proves logical retirement of the worker owner.
        public void Destroy() { owner.Destroy(); (codec as IDisposable)?.Dispose(); }
    }

    private readonly Sys4NativeDirectSoundBank bank;
    private readonly Func<ISys4NativeOggDecodeCodec> codec;
    private readonly Action<string> diagnostic;
    private Sys4NativeDirectSoundChannel? pending;
    // Known resource length for 0046D350 (per load; supplied by the resource owner).
    internal Func<int>? ResourceLength { get; set; }
    // Optional observation wrapper for diagnostics; identity when null.
    internal Func<Sys4NativeSoundOwnedChannel, Sys4NativeDirectSoundChannel, ISys4NativeSoundLoadChannel>? Wrap { get; set; }

    internal Sys4NativeOggSoundFactory(Sys4NativeDirectSoundBank bank, Func<ISys4NativeOggDecodeCodec> codec, Action<string> diagnostic)
    {
        this.bank = bank ?? throw new ArgumentNullException(nameof(bank));
        this.codec = codec ?? throw new ArgumentNullException(nameof(codec));
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
    }

    public ISys4NativeSoundLoadChannel? CreateChannel(int channel, Sys4NativeSoundBankGate gate)
    {
        pending?.RetireUnprepared();
        pending = bank.CreateChannelDevice(channel);
        var owned = new Sys4NativeSoundOwnedChannel(pending, gate);
        return Wrap == null ? owned : Wrap(owned, pending);
    }

    public ISys4NativeSoundLoadDecoder? CreateDecoder(uint signature)
    {
        if (signature != 0x5367674fu) throw new NotSupportedException("RIFF/AOGG Sound decoder families are not implemented.");
        var device = pending ?? throw new NotSupportedException("Sound decoder without its channel device.");
        var length = ResourceLength ?? throw new NotSupportedException("Sound resource length provenance is absent.");
        var transport = codec();
        var decoder = new Decoder(new Sys4NativeOggInitialization(transport, length), transport);
        device.Decoder = decoder;
        return decoder;
    }

    public int SetPrimaryFormat(object format) => bank.SetPrimaryFormat(format);
    public void ReportPrimaryFormatFailure(int result) => diagnostic("Sound:PrimaryFormat:" + result.ToString("X8"));
    public void ReportUnknownHeader(uint signature) => diagnostic("Sound:UnknownHeader:" + signature.ToString("X8"));
    public void ReportDecoderFailure() => diagnostic("Sound:DecoderFailure");
}
}
