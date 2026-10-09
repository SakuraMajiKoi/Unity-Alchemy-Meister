#nullable enable
using System;

namespace Kamidori.Scripting
{
// Numeric library calls in0046D350/D7C0/D910. An implementation must supply
// the identified codec state; this interface supplies no substitute decoder.
internal interface ISys4NativeOggInitializationCodec
{
    void InitializeSync(); //00546E70, constructor only.
    byte[] ReserveInput4096(); //00546ED0.
    void CommitInput(uint bytes); //00546F50.
    int PageOut(); //00547090.
    int PageSerial(); //00546C40.
    void InitializeStream(int serial); //00546CA0.
    void InitializeInfo(); //005483D0.
    void InitializeComments(); //00548340.
    int PageIn(); //005470E0.
    int PacketOut(); //00547480.
    int HeaderIn(); //005489F0.
    int Channels { get; }
    uint Rate { get; }
    void EmitInfoDiagnostics(); // Native diagnostic callbacks; opaque in tests.
    void InitializeSynthesis(); //00547C10, return ignored.
    void InitializeBlock(); //005474A0, return ignored.
    void ClearStream(); //00546D10.
    void ClearBlock(); //005475D0.
    void ClearSynthesis(); //005479D0.
    void ClearComments(); //00548360.
    void ClearInfo(); //00548410.
    void EmitCleanupDiagnostic(); //0046D80B/005740F0.
    void ResetSync(); //00547350.
    void ClearSyncStorage(); //00546EA0, destruction.
    void ReportHeaderFailure(int nativeBranch);
}

internal sealed class Sys4NativeOggPcmFormat
{
    internal ushort Tag => 1;
    internal ushort Channels { get; }
    internal uint Rate { get; }
    internal uint AverageBytesPerSecond { get; }
    internal ushort BlockAlignment { get; }
    internal ushort Bits => 16;
    internal ushort ExtraSize => 0;
    internal Sys4NativeOggPcmFormat(int channels, uint rate)
    {
        Channels = unchecked((ushort)channels);
        Rate = rate;
        BlockAlignment = unchecked((ushort)(((uint)Channels * 16u) >> 3));
        AverageBytesPerSecond = unchecked((uint)BlockAlignment * rate);
    }
}

//0046D840/D350/D7C0/D910/D970 lifecycle. Codec callbacks, allocation/format
// provenance, actual synthesis/decode, FPU state and persistence stay separate.
internal sealed partial class Sys4NativeOggInitialization : ISys4NativeSoundLoadDecoder
{
    private readonly ISys4NativeOggInitializationCodec codec;
    private readonly Func<int> readKnownResourceLength430;
    private Sys4NativeResourceCursor? resource;
    internal int FrameTarget2408 { get; private set; } = 4096;
    internal int Remaining26E0 { get; private set; }
    internal int? RemainingSnapshot26E4 { get; private set; }
    internal int? Eof26D0 { get; private set; }
    internal int? HasPcm26D4 { get; private set; }
    internal int Initialized26FC { get; private set; }
    internal uint? Start2700 { get; private set; }
    internal Sys4NativeOggPcmFormat? Format { get; private set; }

    internal Sys4NativeOggInitialization(ISys4NativeOggInitializationCodec codec, Func<int> readKnownResourceLength430)
    {
        this.codec = codec ?? throw new ArgumentNullException(nameof(codec));
        this.readKnownResourceLength430 = readKnownResourceLength430 ?? throw new ArgumentNullException(nameof(readKnownResourceLength430));
        codec.InitializeSync(); // Only seven sync DWORDs are proved zero here.
    }

    private uint ReadInput(ISys4NativeResourceHandle handle)
    {
        var storage = codec.ReserveInput4096();
        var count = Math.Min(Remaining26E0, 4096); // Native signed comparison.
        if (count < 0 || storage == null || storage.Length < 4096)
            throw new NotSupportedException("Native Ogg input allocation/count is uncaptured.");
        handle.Read(storage, count, out var read); // Native ignores BOOL.
        if (read > (uint)count) throw new NotSupportedException("Native Ogg input read count exceeds captured allocation.");
        Remaining26E0 = unchecked(Remaining26E0 - (int)read);
        return read;
    }
    private object? Failure(int nativeBranch)
    { codec.ReportHeaderFailure(nativeBranch); return null; }

    public object? Initialize(Sys4NativeResourceCursor source)
    {
        Eof26D0 = 0;
        resource = source ?? throw new ArgumentNullException(nameof(source));
        var handle = source.Acquire();
        var released = false;
        try
        {
            Start2700 = handle.Seek(0, 1);
            Remaining26E0 = readKnownResourceLength430();
            codec.CommitInput(ReadInput(handle));
            if (codec.PageOut() != 1) return Failure(0x0046d422);
            codec.InitializeStream(codec.PageSerial());
            codec.InitializeInfo(); codec.InitializeComments();
            if (codec.PageIn() < 0) return Failure(0x0046d48d);
            if (codec.PacketOut() != 1) return Failure(0x0046d4d4);
            if (codec.HeaderIn() < 0) return Failure(0x0046d521);
            var secondary = 0;
            for (;;)
            {
                while (secondary < 2)
                {
                    var page = codec.PageOut();
                    if (page == 0) break;
                    if (page != 1) continue;
                    codec.PageIn(); // Secondary page-in return is ignored.
                    while (secondary < 2)
                    {
                        var packet = codec.PacketOut();
                        if (packet == 0) break;
                        if (packet < 0) return Failure(0x0046d789);
                        codec.HeaderIn(); // Secondary header-in return ignored.
                        secondary++;
                    }
                }
                //0046D5A5 executes even after both secondary headers arrived.
                var read = ReadInput(handle);
                if (read == 0 && secondary < 2) return Failure(0x0046d7a0);
                codec.CommitInput(read);
                if (secondary >= 2) break;
            }
            codec.EmitInfoDiagnostics();
            var channels = codec.Channels;
            if (channels == 0)
                throw new NotSupportedException("Native Ogg signed division by zero cannot be adopted.");
            FrameTarget2408 = 4096 / channels;
            codec.InitializeSynthesis(); codec.InitializeBlock();
            Format = new Sys4NativeOggPcmFormat(codec.Channels, codec.Rate);
            released = true; source.Release();
            HasPcm26D4 = 0; Initialized26FC = 1;
            RemainingSnapshot26E4 = Remaining26E0;
            return Format;
        }
        finally
        {
            if (!released) source.Release(); // Known failures release; adapter errors unwind safely.
        }
    }

    internal void Cleanup()
    {
        if (Initialized26FC == 0) return;
        codec.ClearStream(); codec.ClearBlock(); codec.ClearSynthesis();
        codec.ClearComments(); codec.ClearInfo(); codec.EmitCleanupDiagnostic(); codec.ResetSync();
        Initialized26FC = 0; // Other native fields retain their prior values.
    }
    internal object? Rewind()
    {
        Cleanup();
        var source = resource ?? throw new NotSupportedException("Native Ogg rewind resource binding is uncaptured.");
        var start = Start2700 ?? throw new NotSupportedException("Native Ogg rewind start position is uncaptured.");
        var handle = source.Acquire();
        try { handle.Seek(unchecked((int)start), 0); }
        finally { source.Release(); }
        return Initialize(source);
    }
    internal void Destroy()
    {
        Cleanup(); codec.ClearSyncStorage();
        var source = resource ?? throw new NotSupportedException("Native Ogg destruction resource binding is uncaptured.");
        source.Close(); // Native ignores invalid-close result.
    }
}
}
