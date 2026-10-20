#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// Portable host side of owned transport protocol version1 for the pinned public
// x86 codec bridge, served by the owned native x86 worker489. Codec pointers stay
// in the worker; resource reads, cursor, decode protocol and S16 conversion stay
// managed. Synchronous per-call RPC is not an audio-refill scheduling policy.
// Explicit per-call x87 context selection for the owned codec state.
internal interface ISys4NativeOggPrecisionOwner { void SetOwnedPrecision(int bits); }

internal sealed class Sys4NativeOggCodecWorker : ISys4NativeOggDecodeCodec, ISys4NativeOggPrecisionOwner, IDisposable
{
    // Owned transport IDs and bounds; not SYS4 opcodes or native timing constants.
    private const int Magic = 0x474F4747, Version = 1, Maximum = 1024 * 1024, SafetyTimeoutMs = 30000;
    internal const string PinnedCodecSha256 = "665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97";
    private readonly Process process;
    private readonly BinaryWriter writer;
    private readonly BinaryReader reader;
    private readonly Task<string> stderr;
    private readonly Timer watchdog;
    private readonly object gate = new object();
    private readonly byte[] scratch = new byte[4096];
    private readonly Action<string> diagnostic;
    private int sequence;
    private bool retired, failed, timedOut;
    private Sys4NativePcmPrecision precision;
    internal int? RetiredOwnerCount { get; private set; }
    // Diagnostic transport accounting across all workers (count and Stopwatch ticks of completed exchanges); measurement only, no behaviour depends on it.
    private static long exchangeCount, exchangeTicks;
    internal static long ExchangeCount => Interlocked.Read(ref exchangeCount);
    internal static long ExchangeTicks => Interlocked.Read(ref exchangeTicks);
    // Per-operation split of the same accounting (index = transport operation ID, 0..63).
    internal static readonly long[] OperationCount = new long[64], OperationTicks = new long[64];

    internal static Sys4NativeOggCodecWorker Start(string worker, string workerSha256, string codec, int bits, Action<string> diagnostic)
        => new Sys4NativeOggCodecWorker(worker, workerSha256, codec, null, bits, diagnostic);

    // Fixture mode enables owned fixture writers confined to an explicit root.
    internal static Sys4NativeOggCodecWorker StartFixture(string worker, string workerSha256, string codec, string fixtureRoot, int bits, Action<string> diagnostic)
        => new Sys4NativeOggCodecWorker(worker, workerSha256, codec, fixtureRoot ?? throw new ArgumentNullException(nameof(fixtureRoot)), bits, diagnostic);

    private Sys4NativeOggCodecWorker(string worker, string workerSha256, string codec, string? fixtureRoot, int bits, Action<string> diagnostic)
    {
        if (bits != 24 && bits != 53) throw new NotSupportedException("Explicit codec precision required.");
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
        precision = bits == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53;
        worker = Path.GetFullPath(worker); codec = Path.GetFullPath(codec);
        if (!string.Equals(Sha256(worker), workerSha256, StringComparison.OrdinalIgnoreCase)) throw new NotSupportedException("Codec worker identity differs from its pin.");
        if (Sha256(codec) != PinnedCodecSha256) throw new NotSupportedException("Public codec bridge identity differs from its pin.");
        var arguments = Quote(codec) + " " + bits.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (fixtureRoot != null) arguments += " " + Quote(Path.GetFullPath(fixtureRoot));
        var start = new ProcessStartInfo(worker, arguments)
        {
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
            WorkingDirectory = Path.GetDirectoryName(worker) ?? string.Empty,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
        };
        process = Sys4OwnedProcessStart.Start(start) ?? throw new InvalidOperationException("Owned worker failed to start.");
        stderr = process.StandardError.ReadToEndAsync();
        writer = new BinaryWriter(process.StandardInput.BaseStream, Encoding.UTF8, true);
        reader = new BinaryReader(process.StandardOutput.BaseStream, Encoding.UTF8, true);
        watchdog = new Timer(_ => Expire(), null, Timeout.Infinite, Timeout.Infinite);
        try { if (Invoke(0) != 4) throw new InvalidDataException("Worker architecture mismatch."); }
        catch { lock (gate) Abort(); throw; }
    }

    private static string Sha256(string path)
    {
        using (var hash = SHA256.Create())
        using (var stream = File.OpenRead(path))
            return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", string.Empty);
    }

    // Windows command-line quoting for one argument (CRT/CommandLineToArgvW rules).
    private static string Quote(string value)
    {
        var text = new StringBuilder("\"");
        int slashes = 0;
        foreach (char c in value)
        {
            if (c == '\\') { slashes++; continue; }
            text.Append('\\', c == '"' ? slashes * 2 + 1 : slashes).Append(c); slashes = 0;
        }
        return text.Append('\\', slashes * 2).Append('"').ToString();
    }

    private void Expire()
    {
        timedOut = true;
        try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { }
    }

    private void RequireAlive()
    {
        if (retired) throw new ObjectDisposedException(nameof(Sys4NativeOggCodecWorker));
        if (failed) throw new InvalidOperationException("Owned codec transport failed.");
    }

    private void Abort()
    {
        failed = true;
        watchdog.Change(Timeout.Infinite, Timeout.Infinite);
        try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { }
        if (!process.WaitForExit(SafetyTimeoutMs)) throw new InvalidOperationException("Owned worker termination not proven.");
    }

    private BinaryReader Exchange(int operation, int argument = 0, byte[]? payload = null)
    {
        lock (gate)
        {
            RequireAlive(); payload = payload ?? new byte[0];
            if (payload.Length > Maximum) throw new NotSupportedException("Owned transport payload bound.");
            int status; byte[] data;
            try
            {
                int request = ++sequence; long began = Stopwatch.GetTimestamp();
                watchdog.Change(SafetyTimeoutMs, Timeout.Infinite);
                writer.Write(Magic); writer.Write(Version); writer.Write(request); writer.Write(operation); writer.Write(argument); writer.Write(payload.Length); writer.Write(payload); writer.Flush();
                if (reader.ReadInt32() != Magic || reader.ReadInt32() != Version || reader.ReadInt32() != request) throw new InvalidDataException("Owned response identity mismatch.");
                status = reader.ReadInt32(); int size = reader.ReadInt32();
                if (size < 0 || size > Maximum || status < 0 || status > 2) throw new InvalidDataException("Owned response capability invalid.");
                data = reader.ReadBytes(size); if (data.Length != size) throw new EndOfStreamException();
                watchdog.Change(Timeout.Infinite, Timeout.Infinite);
                var spent = Stopwatch.GetTimestamp() - began; Interlocked.Increment(ref exchangeCount); Interlocked.Add(ref exchangeTicks, spent);
                if ((uint)operation < 64u) { Interlocked.Increment(ref OperationCount[operation]); Interlocked.Add(ref OperationTicks[operation], spent); }
                if (timedOut) throw new TimeoutException("Owned worker response timeout.");
            }
            catch
            {
                Abort();
                throw new InvalidOperationException(timedOut ? "Owned codec worker timed out; no output accepted." : "Owned codec transport lost; no output accepted.");
            }
            if (status == 2) throw new NotSupportedException("Owned codec capability/phase rejected.");
            if (status == 1) throw new InvalidOperationException("Owned codec reservation/lifetime rejected.");
            return new BinaryReader(new MemoryStream(data), Encoding.UTF8);
        }
    }

    private int Invoke(int operation, int argument = 0, byte[]? payload = null)
    {
        using (var result = Exchange(operation, argument, payload))
        {
            int value = result.ReadInt32();
            if (result.BaseStream.Position != result.BaseStream.Length) throw new InvalidDataException("Unexpected response bytes.");
            return value;
        }
    }

    private static byte[] Payload(Action<BinaryWriter> write)
    {
        using (var data = new MemoryStream())
        {
            using (var writer = new BinaryWriter(data, Encoding.UTF8, true)) write(writer);
            return data.ToArray();
        }
    }

    internal uint ReadWord() => unchecked((uint)Invoke(29));
    internal uint LiveFlags => unchecked((uint)Invoke(30));
    internal int OwnerCount => Invoke(31);
    internal bool HasPcmChannel(int index) => Invoke(32, index) == 1;
    internal int WriteOwnedFixture(string path) => Invoke(33, payload: Payload(w => w.Write(path)));
    internal int WriteOwnedSignal(string path) => Invoke(34, payload: Payload(w => w.Write(path)));
    internal int WriteSignalReference(string source, string output, int initial, int decode) => Invoke(35, payload: Payload(w => { w.Write(source); w.Write(output); w.Write(initial); w.Write(decode); }));
    internal int SignalStateCount => Invoke(36);
    public void SetOwnedPrecision(int bits)
    {
        lock (gate) RequireAlive();
        if (bits != 24 && bits != 53) throw new NotSupportedException("Explicit24/53 precision required.");
        Invoke(28, bits); precision = bits == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53;
    }

    public void InitializeSync() => Invoke(1);
    public byte[] ReserveInput4096() { Invoke(2); return scratch; }
    public void CommitInput(uint bytes)
    {
        lock (gate) RequireAlive();
        if (bytes > 4096) throw new NotSupportedException("Input transfer bound.");
        var copy = new byte[bytes]; Buffer.BlockCopy(scratch, 0, copy, 0, copy.Length); Invoke(3, (int)bytes, copy);
    }
    public int PageOut() => Invoke(4);
    public int PageSerial() => Invoke(5);
    public void InitializeStream(int serial) => Invoke(6, serial);
    public void InitializeInfo() => Invoke(7);
    public void InitializeComments() => Invoke(8);
    public int PageIn() => Invoke(9);
    public int PacketOut() => Invoke(10);
    public int HeaderIn() => Invoke(11);
    public int Channels => Invoke(12);
    public uint Rate => unchecked((uint)Invoke(13));
    public void InitializeSynthesis() => Invoke(14);
    public void InitializeBlock() => Invoke(15);
    public void ClearStream() => Invoke(16);
    public void ClearBlock() => Invoke(17);
    public void ClearSynthesis() => Invoke(18);
    public void ClearComments() => Invoke(19);
    public void ClearInfo() => Invoke(20);
    public void ResetSync() => Invoke(21);
    public void ClearSyncStorage() => Invoke(22);
    public void ConsumeFrames(int frames) => Invoke(23, frames);
    public int PcmOut(out float[][] samples)
    {
        using (var reply = Exchange(24))
        {
            int count = reply.ReadInt32(), channels = reply.ReadInt32();
            if (channels < 0 || channels > 4096 || (count <= 0 && channels != 0) || (count > 0 && channels == 0)) throw new InvalidDataException("PCM channel capability invalid.");
            samples = new float[channels][];
            for (int channel = 0; channel < channels; channel++)
            {
                int frames = reply.ReadInt32(); if (frames != Math.Min(count, 4096 / channels)) throw new InvalidDataException("PCM frame capability invalid.");
                samples[channel] = new float[frames]; for (int frame = 0; frame < frames; frame++) samples[channel][frame] = reply.ReadSingle();
            }
            if (reply.BaseStream.Position != reply.BaseStream.Length) throw new InvalidDataException("Unexpected PCM bytes.");
            return count;
        }
    }
    public int Synthesis() => Invoke(25);
    public void BlockIn() => Invoke(26);
    public int PageEof() => Invoke(27);
    public Sys4NativePcmPrecision ReadKnownPrecision() { lock (gate) { RequireAlive(); return precision; } }
    public void EmitInfoDiagnostics() => diagnostic("info");
    public void EmitCleanupDiagnostic() => diagnostic("cleanup");
    public void ReportHeaderFailure(int branch) => diagnostic("header:" + branch.ToString("X8"));
    public void ReportCorruptPage() => diagnostic("corrupt");
    public void ReportClipping() => diagnostic("clip");
    internal void TerminateOwnedWorkerForTest() { lock (gate) { RequireAlive(); Abort(); } }
    // The managed input reservation ReserveInput4096 returns (no transport call), for a caller that filled another reservation first (prepared-stream adoption, 535).
    internal byte[] InputScratch => scratch;
    // Retires an owned worker whose codec state is intentionally abandoned (a prepared stream never adopted, 535): terminate the owned process, then release.
    internal void Discard() { lock (gate) { if (retired) return; if (!failed) Abort(); } Dispose(); }

    public void Dispose()
    {
        lock (gate)
        {
            if (retired) return;
            if (!failed)
            {
                int owners = Invoke(40);
                if (owners != 0 || !process.WaitForExit(SafetyTimeoutMs) || process.ExitCode != 0) { Abort(); throw new InvalidOperationException("Codec retirement not proven."); }
                RetiredOwnerCount = owners;
            }
            watchdog.Dispose(); writer.Dispose(); reader.Dispose();
            bool drained = stderr.Wait(SafetyTimeoutMs);
            process.Dispose(); retired = true;
            if (!drained) throw new InvalidOperationException("Owned stderr lifetime incomplete.");
        }
    }
}
}
