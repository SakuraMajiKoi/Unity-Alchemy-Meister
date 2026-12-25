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
        private readonly Sys4NativeDirectSoundBank bank;
        private readonly int constructed;
        private readonly Action<IDisposable>? retire;
        private readonly Func<bool>? refilling; // a recording (968) names the thread role itself
        private int current;
        internal Decoder(Sys4NativeOggInitialization owner, ISys4NativeOggDecodeCodec codec, Sys4NativeDirectSoundBank bank, Action<IDisposable>? retire, Func<bool>? refilling)
        {
            this.retire = retire; this.refilling = refilling; this.owner = owner; this.codec = codec; this.bank = bank;
            current = constructed = codec.ReadKnownPrecision() == Sys4NativePcmPrecision.Single24 ? 24 : 53;
        }
        // Native x87 control state is per thread: the 0048A570 worker runs at
        // CW027F (actual476/370), main-thread prefill/initialization at the
        // main context, else the codec's explicitly constructed context.
        private void Context()
        {
            int bits = (refilling != null ? refilling() : bank.IsWorkerThread) ? 53 : bank.MainThreadPrecision switch
            {
                null => constructed,
                Sys4NativePcmPrecision.Single24 => 24,
                Sys4NativePcmPrecision.Double53 => 53,
                _ => throw new NotSupportedException("Unproven main-thread x87 context.")
            };
            if (bits == current) return;
            var precision = codec as ISys4NativeOggPrecisionOwner ?? throw new NotSupportedException("Codec owner cannot select its x87 context.");
            precision.SetOwnedPrecision(bits); current = bits;
        }
        public object? Initialize(Sys4NativeResourceCursor resource) { Context(); return owner.Initialize(resource); }
        public int DecodeNext() { Context(); return owner.DecodeNext(); }
        public int ReadLength() => owner.ReadLength();
        public byte[] ReadData() => owner.ReadData();
        public void Rewind() { Context(); ((ISys4NativeSoundStreamDecoder)owner).Rewind(); }
        // Native deleting destructor (46DD20) retires codec state;the owned
        // transport then proves logical retirement of the worker owner.
        public void Destroy() { owner.Destroy(); if (codec is IDisposable owned) { if (retire != null) retire(owned); else owned.Dispose(); } }
    }

    private readonly Sys4NativeDirectSoundBank bank;
    private readonly Func<ISys4NativeOggDecodeCodec> codec;
    private readonly Action<string> diagnostic;
    private Sys4NativeDirectSoundChannel? pending;
    // Known resource length for 0046D350 (per load; supplied by the resource owner).
    internal Func<int>? ResourceLength { get; set; }
    // Optional: ends the transport of a destroyed decoder; Dispose when null.
    internal Action<IDisposable>? RetireCodec { get; set; }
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
        var device = pending ?? throw new NotSupportedException("Sound decoder without its channel device.");
        if (signature == 0x46464952u) { var wave = new Sys4NativeWavePcm(diagnostic); device.Decoder = wave; return wave; } //004901F0.
        if (signature != 0x5367674fu) throw new NotSupportedException("AOGG Sound decoder family is not implemented.");
        var length = ResourceLength ?? throw new NotSupportedException("Sound resource length provenance is absent.");
        var decoder = CreateOggDecoder(codec(), length, bank, RetireCodec);
        device.Decoder = decoder;
        return decoder;
    }

    // The OggS decoder exactly as a load constructs it (also used by prepared-stream recording, 535, so both run the same wrapper and x87 context selection).
    internal static ISys4NativeSoundOwnedDecoder CreateOggDecoder(ISys4NativeOggDecodeCodec transport, Func<int> length, Sys4NativeDirectSoundBank bank, Action<IDisposable>? retire = null, Func<bool>? refilling = null)
        => new Decoder(new Sys4NativeOggInitialization(transport, length), transport, bank, retire, refilling);

    public int SetPrimaryFormat(object format) => bank.SetPrimaryFormat(format);
    public void ReportPrimaryFormatFailure(int result) => diagnostic("Sound:PrimaryFormat:" + result.ToString("X8"));
    public void ReportUnknownHeader(uint signature) => diagnostic("Sound:UnknownHeader:" + signature.ToString("X8"));
    public void ReportDecoderFailure() => diagnostic("Sound:DecoderFailure");
}
}
