#nullable enable
using System;

namespace Kamidori.Scripting
{
// Explicit shared library state for0046D9F0. No library revision, samples or
// FPU profile are supplied implicitly by this protocol.
internal interface ISys4NativeOggDecodeCodec : ISys4NativeOggInitializationCodec
{
    void ConsumeFrames(int frames); //005482E0; return ignored.
    int PcmOut(out float[][] channels); //00548280.
    int Synthesis(); //00548B50.
    void BlockIn(); //00547C40; return ignored.
    int PageEof(); //00546B90.
    Sys4NativePcmPrecision ReadKnownPrecision();
    void ReportCorruptPage(); //0046DA6D, opaque diagnostic.
    void ReportClipping(); //0046DCAD, uses codec frame ordinal.
}

internal sealed partial class Sys4NativeOggInitialization : ISys4NativeSoundStreamDecoder
{
    internal int? DecodedFrames26D8 { get; private set; }
    internal int? OutputLength26DC { get; private set; }
    // Only the written prefix is observable. Managed allocation does not
    // establish initialization of native's8192-byte output tail.
    private byte[] knownPcm = Array.Empty<byte>();

    public int DecodeNext()
    {
        var decode = codec as ISys4NativeOggDecodeCodec
            ?? throw new NotSupportedException("Native Ogg decode codec state is uncaptured.");
        if (!HasPcm26D4.HasValue || !Eof26D0.HasValue)
            throw new NotSupportedException("Native Ogg decode initialization is uncaptured.");
        OutputLength26DC = 0;
        if (HasPcm26D4 != 0)
        {
            decode.ConsumeFrames(DecodedFrames26D8
                ?? throw new NotSupportedException("Native Ogg prior frame count is uncaptured."));
            goto Pcm;
        }
        if (Eof26D0 != 0) return 1; // Initial/post-read EOF differs from first EOF return.
        goto Page;

    Pcm:
        var available = decode.PcmOut(out var samples);
        if (available > 0)
        {
            var frames = Math.Min(available, FrameTarget2408);
            DecodedFrames26D8 = frames;
            var channels = codec.Channels;
            if (channels <= 0 || frames < 0 || samples == null || samples.Length != channels)
                throw new NotSupportedException("Native Ogg PCM sample allocation is uncaptured.");
            var bytes = checked(frames * channels * 2);
            var output = bytes == 0 ? Array.Empty<byte>() : new byte[bytes];
            var clipped = false;
            // Zero frames load no sample and execute no conversion/FPU call.
            var written = frames == 0 ? 0 : Sys4NativePcmQuantization.Convert(samples, frames, decode.ReadKnownPrecision(), output, out clipped);
            if (clipped) decode.ReportClipping();
            knownPcm = output;
            OutputLength26DC = written; HasPcm26D4 = 1;
            return 1;
        }
        goto Packet;

    Packet:
        var packet = codec.PacketOut();
        if (packet < 0) goto Packet;
        if (packet == 0)
        {
            if (decode.PageEof() != 0) goto Eof;
            goto Page;
        }
        if (decode.Synthesis() == 0) decode.BlockIn();
        goto Pcm; // Synthesis failure still queries PCM.

    Page:
        if (Eof26D0 != 0) { HasPcm26D4 = 0; return 1; }
        var page = codec.PageOut();
        if (page < 0) { decode.ReportCorruptPage(); goto Page; }
        if (page > 0) { codec.PageIn(); goto Packet; } // Unlike init, any positive page result.
        var source = resource ?? throw new NotSupportedException("Native Ogg input resource is uncaptured.");
        // Native reserves input before acquiring resource's cursor gate.
        var storage = codec.ReserveInput4096();
        if (storage == null || storage.Length < 4096 || Remaining26E0 < 0)
            throw new NotSupportedException("Native Ogg input count/allocation is uncaptured.");
        var handle = source.Acquire();
        uint read;
        try
        {
            var count = Math.Min(Remaining26E0, 4096);
            handle.Read(storage, count, out read); // BOOL ignored, count is authoritative.
            if (read > (uint)count) throw new NotSupportedException("Native Ogg input count exceeds known allocation.");
            Remaining26E0 = unchecked(Remaining26E0 - (int)read);
        }
        finally { source.Release(); }
        codec.CommitInput(read); // Release precedes commit, even at EOF.
        if (read == 0) goto Eof;
        HasPcm26D4 = 0;
        goto Page;

    Eof:
        Eof26D0 = 1;
        Cleanup(); // Native retains HasPCM and prior frame count through cleanup.
        return 0;
    }

    public int ReadLength() => OutputLength26DC
        ?? throw new NotSupportedException("Native Ogg output length is uncaptured.");
    public byte[] ReadData()
    {
        var bytes = ReadLength();
        if (bytes == 0) return Array.Empty<byte>();
        if (bytes < 0 || knownPcm.Length != bytes)
            throw new NotSupportedException("Native Ogg PCM output provenance is uncaptured.");
        return knownPcm;
    }
    void ISys4NativeSoundStreamDecoder.Rewind() { Rewind(); }
}
}
