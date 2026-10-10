using System.Diagnostics;
using System.Text;
using Kamidori.Scripting;

// Internal transport candidate only. Synchronous RPC is not a gameplay/audio policy.
internal sealed class OwnedOggWorker474 : ISys4NativeOggDecodeCodec, IDisposable
{
    const int Magic = 0x474F4747, Version = 1, Maximum = 1024 * 1024, SafetyTimeoutMs = 30000;
    readonly Process process;
    readonly BinaryWriter writer;
    readonly BinaryReader reader;
    readonly object gate = new();
    readonly byte[] scratch = new byte[4096];
    readonly Action<string> diagnostic;
    readonly Task<string> stderr;
    int sequence;
    bool retired, failed;
    Sys4NativePcmPrecision precision;
    internal int? RetiredOwnerCount { get; private set; }
    internal OwnedOggWorker474(string worker, string dll, string artifactRoot, int bits, Action<string> diagnostic)
    {
        if (bits != 24 && bits != 53) throw new NotSupportedException("Explicit codec precision required.");
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
        precision = bits == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53;
        var start = new ProcessStartInfo("C:/Program Files (x86)/dotnet/dotnet.exe")
        { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string argument in new[] { Path.GetFullPath(worker), Path.GetFullPath(dll), bits.ToString(), Path.GetFullPath(artifactRoot) }) start.ArgumentList.Add(argument);
        process = Process.Start(start) ?? throw new InvalidOperationException("Owned worker failed to start.");
        stderr = process.StandardError.ReadToEndAsync();
        writer = new BinaryWriter(process.StandardInput.BaseStream, Encoding.UTF8, true);
        reader = new BinaryReader(process.StandardOutput.BaseStream, Encoding.UTF8, true);
        try { if (Invoke(0) != 4) throw new InvalidDataException("Worker architecture mismatch."); }
        catch { Abort(); throw; }
    }
    void RequireAlive()
    {
        if (retired) throw new ObjectDisposedException(nameof(OwnedOggWorker474));
        if (failed) throw new InvalidOperationException("Owned codec transport failed.");
    }
    void Abort()
    {
        failed = true;
        if (!process.HasExited) process.Kill();
        if (!process.WaitForExit(SafetyTimeoutMs)) throw new InvalidOperationException("Owned worker termination not proven.");
    }
    BinaryReader Exchange(int operation, int argument = 0, byte[]? payload = null)
    {
        lock (gate)
        {
            RequireAlive(); payload ??= Array.Empty<byte>();
            if (payload.Length > Maximum) throw new NotSupportedException("Owned transport payload bound.");
            try
            {
                int request = ++sequence;
                writer.Write(Magic); writer.Write(Version); writer.Write(request); writer.Write(operation); writer.Write(argument); writer.Write(payload.Length); writer.Write(payload); writer.Flush();
                var read = Task.Run(() =>
                {
                    if (reader.ReadInt32() != Magic || reader.ReadInt32() != Version || reader.ReadInt32() != request) throw new InvalidDataException("Owned response identity mismatch.");
                    int status = reader.ReadInt32(), size = reader.ReadInt32();
                    if (size < 0 || size > Maximum || status < 0 || status > 2) throw new InvalidDataException("Owned response capability invalid.");
                    byte[] data = reader.ReadBytes(size); if (data.Length != size) throw new EndOfStreamException();
                    return (status, data);
                });
                if (!read.Wait(SafetyTimeoutMs)) throw new TimeoutException("Owned worker response timeout.");
                var reply = read.GetAwaiter().GetResult();
                if (reply.status == 2) throw new NotSupportedException("Owned codec capability/phase rejected.");
                if (reply.status == 1) throw new InvalidOperationException("Owned codec reservation/lifetime rejected.");
                return new BinaryReader(new MemoryStream(reply.data), Encoding.UTF8);
            }
            catch (NotSupportedException) { throw; }
            catch (InvalidOperationException) when (!process.HasExited) { throw; }
            catch { Abort(); throw new InvalidOperationException("Owned codec transport lost; no output accepted."); }
        }
    }
    int Invoke(int operation, int argument = 0, byte[]? payload = null)
    { using var result = Exchange(operation, argument, payload); int value = result.ReadInt32(); if (result.BaseStream.Position != result.BaseStream.Length) throw new InvalidDataException("Unexpected response bytes."); return value; }
    static byte[] Payload(Action<BinaryWriter> write)
    { using var data = new MemoryStream(); using (var writer = new BinaryWriter(data, Encoding.UTF8, true)) write(writer); return data.ToArray(); }
    internal uint ReadWord() => unchecked((uint)Invoke(29));
    internal uint LiveFlags => unchecked((uint)Invoke(30));
    internal int OwnerCount => Invoke(31);
    internal bool HasPcmChannel(int index) => Invoke(32, index) == 1;
    internal int WriteOwnedFixture(string path) => Invoke(33, payload: Payload(w => w.Write(path)));
    internal int WriteOwnedSignal(string path) => Invoke(34, payload: Payload(w => w.Write(path)));
    internal int WriteSignalReference(string source, string output, int initial, int decode) => Invoke(35, payload: Payload(w => { w.Write(source); w.Write(output); w.Write(initial); w.Write(decode); }));
    internal int SignalStateCount => Invoke(36);
    internal void SetOwnedPrecision(int bits)
    {
        RequireAlive(); if (bits != 24 && bits != 53) throw new NotSupportedException("Explicit24/53 precision required.");
        Invoke(28, bits); precision = bits == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53;
    }
    public void InitializeSync() => Invoke(1);
    public byte[] ReserveInput4096() { Invoke(2); return scratch; }
    public void CommitInput(uint bytes)
    {
        RequireAlive(); if (bytes > 4096) throw new NotSupportedException("Input transfer bound.");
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
        using var reply = Exchange(24); int count = reply.ReadInt32(), channels = reply.ReadInt32();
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
    public int Synthesis() => Invoke(25);
    public void BlockIn() => Invoke(26);
    public int PageEof() => Invoke(27);
    public Sys4NativePcmPrecision ReadKnownPrecision() { RequireAlive(); return precision; }
    public void EmitInfoDiagnostics() => diagnostic("info");
    public void EmitCleanupDiagnostic() => diagnostic("cleanup");
    public void ReportHeaderFailure(int branch) => diagnostic("header:" + branch.ToString("X8"));
    public void ReportCorruptPage() => diagnostic("corrupt");
    public void ReportClipping() => diagnostic("clip");
    internal void TerminateOwnedWorkerForTest() { lock (gate) { RequireAlive(); Abort(); } }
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
            writer.Dispose(); reader.Dispose(); process.Dispose(); retired = true;
            if (!stderr.IsCompleted) throw new InvalidOperationException("Owned stderr lifetime incomplete.");
        }
    }
}
