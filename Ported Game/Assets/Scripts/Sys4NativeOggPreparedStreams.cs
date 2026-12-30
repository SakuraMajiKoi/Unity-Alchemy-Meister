#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// Eligible preparation of an Ogg stream's first buffer (milestone 535). A live PCM start (0048BD20) synchronously decodes three buffer quarters inside the VM pass; on this
// workstation the first TITLE BGM start spends about 56 ms in real Vorbis synthesis there. Preparation runs the same load/start decode ahead of time on its own owned worker:
// header read, the factory's own Decoder wrapper, Initialize, the 48BB00 buffer size and the real Sys4NativeSoundBufferPlayback.Start/Sys4NativeSoundStreamRefill code
// against an in-memory buffer, while a recording codec keeps every codec call with its inputs and results.
//
// At load time the factory hands the live decoder a ReplayCodec. The live decoder, cursor, protocol and buffers run unchanged; each codec call is answered from a transcript
// only if it matches that transcript's next entry exactly (operation, argument, input bytes; CommitInput carries the resource bytes, so content is verified too). When a
// transcript is exhausted the codec adopts the prepared worker, which executed exactly those calls. On any mismatch a fresh worker re-executes the calls matched so far and
// the live call proceeds on it. Results are therefore identical to an unprepared load by construction; only where the decode cost is paid moves.
internal sealed partial class Sys4NativeOggPreparedStreams : IDisposable
{
    private enum Op { Sync, Reserve, Commit, PageOut, PageSerial, InitStream, InitInfo, InitComments, PageIn, PacketOut, HeaderIn, Channels, Rate, InfoDiag, InitSynthesis, InitBlock,
        ClearStream, ClearBlock, ClearSynthesis, ClearComments, ClearInfo, CleanupDiag, ResetSync, ClearSyncStorage, HeaderFailure, Consume, PcmOut, Synthesis, BlockIn, PageEof,
        CorruptPage, Clipping, Precision }

    private sealed class Entry
    {
        internal Op Op; internal int Argument; internal byte[]? Input; internal int Result; internal float[][]? Pcm;
        internal bool Matches(Op op, int argument, byte[]? input)
            => Op == op && Argument == argument && (Input == null ? input == null : input != null && Input.AsSpan().SequenceEqual(input));
    }

    private sealed class Transcript
    {
        internal readonly List<Entry> Entries = new List<Entry>();
        internal Sys4NativeOggCodecWorker Worker = null!;
        internal Sys4NativePcmPrecision InitialPrecision;
        internal string Name = "";
        internal bool Claimed;
        // 968: a voice, read while its rest is still recorded. It keeps no worker and is never used up.
        internal bool Kept; private bool complete; internal long Bytes968;
        internal void Add(Entry e) { lock (Entries) { Entries.Add(e); Bytes968 += 64 + (e.Input?.Length ?? 0) + (e.Pcm == null || e.Pcm.Length == 0 ? 0 : e.Pcm.Length * e.Pcm[0].Length * 4L); if (Kept) System.Threading.Monitor.PulseAll(Entries); } }
        internal void Complete968() { lock (Entries) { complete = true; System.Threading.Monitor.PulseAll(Entries); } }
        internal Entry? At(int index)
        {
            if (!Kept) return index < Entries.Count ? Entries[index] : null;
            lock (Entries) { while (index >= Entries.Count && !complete) System.Threading.Monitor.Wait(Entries); return index < Entries.Count ? Entries[index] : null; }
        }
    }

    private readonly Func<Sys4NativeOggCodecWorker> fresh;
    private readonly Action<string> diagnostic;
    private readonly object gate = new object();
    private readonly List<Task<Transcript>> preparing = new List<Task<Transcript>>();
    private bool disposed;
    private bool retired;
    private Exception? retirementFailure;
    private readonly int retirementDeadlineMilliseconds;
    private static readonly List<object> failedRetirements=new List<object>();
    internal bool RetirementCompleted {get{lock(gate)return retired;}}
    internal int Prepared { get; private set; }
    internal int Adopted { get; private set; }
    internal int Rebuilt { get; private set; }
    internal int ReplayedCalls { get; private set; }
    internal readonly List<string> Outcomes = new List<string>();

    // fresh: an owned worker for each decoder (normally Sys4NativeOggWorkerPool.Take); diagnostic: the codec diagnostic sink the worker reports to.
    internal Sys4NativeOggPreparedStreams(Func<Sys4NativeOggCodecWorker> fresh, Action<string> diagnostic,int retirementDeadlineMilliseconds=30000)
    {
        this.fresh = fresh ?? throw new ArgumentNullException(nameof(fresh));
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
        if(retirementDeadlineMilliseconds<0)throw new ArgumentOutOfRangeException(nameof(retirementDeadlineMilliseconds));
        this.retirementDeadlineMilliseconds=retirementDeadlineMilliseconds;
    }

    // Starts the background preparation of one resolved PCM resource: the decode a fresh-channel load plus Start(mode) performs.
    internal void Prepare(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
        => _ = PrepareWithCompletion(resource, bank, mode);

    // Completion of this exact prepared source, not a wait for unrelated pending sources.
    // Same task remains owned by preparing and retains its original replay/retirement semantics.
    internal Task PrepareWithCompletion(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
    {
        if (resource == null) throw new ArgumentNullException(nameof(resource));
        if (bank == null) throw new ArgumentNullException(nameof(bank));
        lock (gate)
        {
            if (disposed) throw new ObjectDisposedException(nameof(Sys4NativeOggPreparedStreams));
            var copy = resource.CopyFresh();
            // 964: a RIFF resource (a replacement from a mod) has its own live decoder that never asks for a codec: nothing to prepare.
            var task = IsWave964(copy) ? Task.FromResult(new Transcript { Name = copy.LogicalId, Claimed = true }) : Task.Run(() => Record(copy, bank, mode));
            preparing.Add(task); sources964[task] = (resource.SourceId, resource.LogicalId, mode); return task;
        }
    }

    // 965: tracks that the start prepares without waiting for them. Nobody may ever play one of them, so a track that cannot be
    // prepared is logged once and does not fail the retirement (load, Title, exit). The task itself keeps its failure: each use
    // of it still fails. A worker that could not be discarded stays a failure at retirement.
    internal void AllowUnusedFailure965(IEnumerable<Task> started)
    {
        lock (gate) foreach (var task in started.OfType<Task<Transcript>>()) if (sources964.TryGetValue(task, out var source) && !unused965.ContainsKey(task)) unused965[task] = Settle965(task, source.Name);
    }
    private static async Task<Transcript> Settle965(Task<Transcript> task, string name)
    {
        try { return await task.ConfigureAwait(false); }
        catch (Exception setup) when (!(setup is RetainedWorker964))
        {
            Sys4HostNotice964.Write("SOUND965_START_DISCARDED source=" + name + " reason=" + setup.GetType().Name + ": " + setup.Message);
            return new Transcript { Name = name, Claimed = true }; // nothing to claim, no worker
        }
    }
    private readonly Dictionary<Task<Transcript>, Task<Transcript>> unused965 = new Dictionary<Task<Transcript>, Task<Transcript>>();

    // 964: optional work ahead of a live start. If it cannot be prepared (another container such as RIFF, a damaged file), the
    // live start decides the outcome with its ordinary code; the discarded preparation is logged once and is not a failure of
    // this owner. Its worker is already discarded then. A worker that could not be discarded stays a failure at retirement.
    internal void PrepareAhead964(Sys4NativePcmResource? resource, Sys4NativeDirectSoundBank bank, int mode)
    {
        if (resource == null) return;
        if (bank == null) throw new ArgumentNullException(nameof(bank));
        lock (gate)
        {
            if (disposed) throw new ObjectDisposedException(nameof(Sys4NativeOggPreparedStreams));
            // Used copies of a long session are forgotten here; their streams belong to the live decoders.
            foreach (var used in preparing.Where(t => t.Status == TaskStatus.RanToCompletion && t.Result.Claimed).ToArray()) { preparing.Remove(used); sources964.Remove(used); unused965.Remove(used); }
            var copy = resource.CopyFresh();
            var ahead = Sys4WorkerStart972.Run(() =>
            {
                try { return Record(copy, bank, mode); }
                catch (Exception setup) when (!(setup is RetainedWorker964))
                {
                    Sys4HostNotice964.Write("SOUND964_AHEAD_DISCARDED source=" + copy.LogicalId + " reason=" + setup.GetType().Name + ": " + setup.Message);
                    lock (gate) refused964.Add((resource.SourceId, resource.LogicalId, mode));
                    return new Transcript { Name = copy.LogicalId, Claimed = true }; // nothing to claim, no worker
                }
            });
            preparing.Add(ahead); sources964[ahead] = (resource.SourceId, resource.LogicalId, mode);
            // Every waiting copy owns a codec process. The oldest one beyond the bound ends on a worker; its task stays owned until then.
            var waiting = ahead964.Where(t => t.Status == TaskStatus.RanToCompletion && !t.Result.Claimed).ToArray();
            ahead964.RemoveAll(t => !preparing.Contains(t)); ahead964.Add(ahead);
            if (waiting.Length >= WaitingCopies964)
            {
                var old = waiting[0]; var transcript = old.Result; transcript.Claimed = true;
                ahead964.Remove(old); preparing.Remove(old); sources964.Remove(old); unused965.Remove(old); Released964++;
                preparing.Add(Sys4WorkerStart972.Run(() => { transcript.Worker.Discard(); return new Transcript { Name = transcript.Name, Claimed = true }; }));
            }
        }
    }
    // 972: the waiting or working copies of a resource that nobody will ask for: each ends its codec process on a worker. Its task stays owned until then.
    internal int Release972(Sys4NativePcmResource resource, int mode)
    {
        var key = (resource.SourceId, resource.LogicalId, mode);
        lock (gate)
        {
            if (disposed) return 0;
            var own = ahead964.Where(t => sources964.TryGetValue(t, out var source) && source == key && (t.Status == TaskStatus.RanToCompletion ? !t.Result.Claimed : !t.IsCompleted)).ToArray();
            foreach (var old in own)
            {
                ahead964.Remove(old); preparing.Remove(old); sources964.Remove(old); unused965.Remove(old); Released964++;
                if (old.Status == TaskStatus.RanToCompletion) old.Result.Claimed = true; // no decoder may take it now
                preparing.Add(Sys4WorkerStart972.Run(async () =>
                {
                    var transcript = await old.ConfigureAwait(false); // a worker that could not be discarded stays a failure of this owner
                    if (transcript.Worker != null) transcript.Worker.Discard();
                    return new Transcript { Name = transcript.Name, Claimed = true };
                }));
            }
            return own.Length;
        }
    }
    internal const int WaitingCopies964 = 6; // host bound: three for a place, the next ones of a story, one more choice
    private readonly List<Task<Transcript>> ahead964 = new List<Task<Transcript>>(); // in the order of their start
    internal int Released964 { get; private set; }
    private readonly Dictionary<Task<Transcript>, (int Id, string Name, int Mode)> sources964 = new Dictionary<Task<Transcript>, (int, string, int)>();
    private readonly HashSet<(int Id, string Name, int Mode)> refused964 = new HashSet<(int, string, int)>();
    // A copy of this resource that is in work or not taken yet. refused: an earlier one could not be prepared.
    internal bool HasSpare964(Sys4NativePcmResource resource, int mode, out bool refused)
    {
        var key = (resource.SourceId, resource.LogicalId, mode);
        lock (gate)
        {
            refused = refused964.Contains(key) || IsWave964(resource);
            return sources964.Any(p => p.Value == key && (p.Key.Status == TaskStatus.RanToCompletion ? !p.Key.Result.Claimed : !p.Key.IsCompleted));
        }
    }
    // The copy still in work for a resource of which no finished one waits; null otherwise.
    internal Task? Pending964(Sys4NativePcmResource resource, int mode)
    {
        var key = (resource.SourceId, resource.LogicalId, mode);
        lock (gate)
        {
            var own = sources964.Where(p => p.Value == key).Select(p => p.Key).ToArray();
            return own.Any(t => t.Status == TaskStatus.RanToCompletion && !t.Result.Claimed) ? null : own.FirstOrDefault(t => !t.IsCompleted);
        }
    }
    private static bool IsWave964(Sys4NativePcmResource resource) { var b = resource.SharedBytes; return b.Length >= 4 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'; }
    private sealed class RetainedWorker964 : AggregateException { internal RetainedWorker964(string message, params Exception[] failures) : base(message, failures) { } }

    // Waits for every started preparation (host setup, before the first frame).
    internal void Complete(int deadlineMilliseconds)
    {
        Task<Transcript>[] all; lock (gate) all = preparing.ToArray();
        if (!Task.WaitAll(all, deadlineMilliseconds)) throw new TimeoutException("Prepared Ogg stream deadline.");
        lock (gate) Prepared = all.Length;
    }

    // Held task metadata only; does not wait, claim, observe a fault result or advance a decoder.
    internal (int Started,int Complete,int Unclaimed,int Failed) Readiness()
    {
        lock(gate)
        {
            int complete=0,unclaimed=0,failed=0;
            foreach(var t in preparing){if(t.Status==TaskStatus.RanToCompletion){complete++;if(!t.Result.Claimed)unclaimed++;}else if(t.IsFaulted||t.IsCanceled)failed++;}
            return (preparing.Count,complete,unclaimed,failed);
        }
    }

    // Snapshot of exact owner/task metadata; no claim, wait, fault-result read or reservation.
    internal bool IsPendingOrUnclaimed(Task completion)
    {
        lock(gate)
        {
            if(disposed)return false;
            foreach(var task in preparing)
                if(ReferenceEquals(task,completion))
                    return task.Status==TaskStatus.RanToCompletion ? !task.Result.Claimed : !task.IsCompleted;
            return false;
        }
    }

    // The codec for the next live decoder.
    internal ISys4NativeOggDecodeCodec CreateCodec()
    {
        List<Transcript> candidates;
        lock (gate)
        {
            if(disposed)throw new ObjectDisposedException(nameof(Sys4NativeOggPreparedStreams));
            candidates = preparing.Where(t => t.Status == TaskStatus.RanToCompletion && !t.Result.Claimed).Select(t => t.Result).ToList();
        }
        return candidates.Count == 0 ? fresh() : new ReplayCodec(this, candidates);
    }

    internal static int DiagnosticRecords; // 672D: prepared transcripts recorded (any owner), sampled by the frame journal
    private Transcript Record(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
    {
        System.Threading.Interlocked.Increment(ref DiagnosticRecords);
        var again = resource.CopyFresh();
        var worker = fresh();
        try
        {
        var transcript = new Transcript { Worker = worker, InitialPrecision = worker.ReadKnownPrecision(), Name = resource.LogicalId };
        var recorded = FreshStart(resource, new RecordingCodec(transcript), bank, mode);
        // Dry replay of the finished transcript through a second fresh decoder on an independent copy (no worker, no registry): the identical logic must reproduce the identical
        // calls and buffer bytes, and the replay paths are compiled here, on this background thread, instead of inside the live VM pass.
        var replayed = FreshStart(again, new ReplayCodec(this, new List<Transcript> { transcript }, dry: true), bank, mode);
        if (!replayed.AsSpan().SequenceEqual(recorded)) throw new InvalidOperationException("Prepared stream dry replay differs from its recording.");
        return transcript;
        }
        catch(Exception setup)
        {
            try{worker.Discard();}
            catch(Exception cleanup)
            {
                var failure=new RetainedWorker964("Prepared codec work and cleanup both failed; worker retained.",setup,cleanup);
                lock(failedRetirements)failedRetirements.Add((worker,failure));throw failure;
            }
            throw;
        }
    }

    // 0048AF80 order: known header read, decoder, Initialize; 48BB00 buffer bytes; then the fresh-channel Start. Returns the in-memory buffer after Start.
    private static byte[] FreshStart(Sys4NativePcmResource resource, ISys4NativeOggDecodeCodec codec, Sys4NativeDirectSoundBank bank, int mode)
    {
        var cursor = new Sys4NativeResourceCursor(resource, 0, () => { });
        if (cursor.ReadKnownHeader() != 0x5367674fu) throw new NotSupportedException("Prepared stream is not an OggS resource.");
        var decoder = Sys4NativeOggSoundFactory.CreateOggDecoder(codec, () => resource.Length, bank);
        if (!(decoder.Initialize(cursor) is Sys4NativeOggPcmFormat format)) throw new NotSupportedException("Prepared stream initialization failed.");
        var bytes = unchecked((int)((format.AverageBytesPerSecond & 0x3fffffffu) << 1));
        var owner = new MemoryPlayback(bytes);
        var playback = new Sys4NativeSoundBufferPlayback(owner, bytes);
        owner.Stream = new Sys4NativeSoundStreamRefill(owner, decoder, playback, format.Bits);
        if (playback.Start(mode) != 1) throw new NotSupportedException("Prepared stream start failed.");
        return owner.Buffer;
    }

    private void Claimed(Transcript t, string outcome, bool adopted, bool rebuilt, int replayed)
    {
        lock (gate) { if (adopted) Adopted++; if (rebuilt) Rebuilt++; ReplayedCalls += replayed; Outcomes.Add(t.Name + ":" + outcome); }
    }

    private bool TryClaim(Transcript t) { lock (gate) { if (t.Claimed || disposed) return false; if (t.Kept) return true; t.Claimed = true; return true; } }

    // Unclaimed prepared workers are retired with their transcripts.
    public void Dispose()
    {
        Task<Transcript>[] all;
        lock (gate)
        {
            if(disposed)
            {
                if(retirementFailure!=null)throw new InvalidOperationException("Prepared stream retirement previously failed.",retirementFailure);
                if(!retired)throw new InvalidOperationException("Prepared stream retirement is still in progress.");
                return;
            }
            disposed = true; all = preparing.Select(t => unused965.TryGetValue(t, out var settled) ? settled : t).ToArray();
        }
        try
        {
        RetireKept968();
        // Include faulted/canceled tasks, not only still-running work. A timeout
        // cannot authorize disposal of the downstream bank/pool/window.
        Sys4OwnedTaskRetirement.JoinAndRetire(all,retirementDeadlineMilliseconds,
            transcript=>{if(!transcript.Claimed)Discard974(transcript.Worker);});
        lock(gate)retired=true;
        }
        catch(Exception failure)
        {
            lock(gate)retirementFailure=failure;
            lock(failedRetirements)failedRetirements.Add(this);throw;
        }
    }

    // 974: an unused worker is its own process; while another session takes over, nothing of this one waits until it is gone.
    private static void Discard974(Sys4NativeOggCodecWorker worker){if(!Sys4RasterDevices971.After974(worker.Discard))worker.Discard();}

    // In-memory stand-in for the channel's buffer during preparation: one contiguous lock region per request; playback succeeds.
    private sealed class MemoryPlayback : ISys4NativeSoundBufferPlayback, ISys4NativeSoundStreamBuffer
    {
        private readonly byte[] buffer;
        internal Sys4NativeSoundStreamRefill? Stream;
        internal byte[] Buffer => buffer;
        internal MemoryPlayback(int bytes) { buffer = new byte[bytes]; }
        public int StopBuffer() => 0;
        public int SetPositionZero() => 0;
        public void RewindDecoder() => throw new NotSupportedException("Prepared fresh start does not rewind.");
        public int Refill(int notification, Sys4NativeSoundBufferPlayback state) => Stream!.Refill(notification);
        public int PlayLoopingBuffer() => 0;
        public int RestoreBuffer() => 0;
        public void ReportFailure(int hresult) => throw new NotSupportedException("Prepared stream buffer failure " + hresult.ToString("X8"));
        public int Lock(int offset, int count, out Sys4NativeSoundBufferLock regions) { regions = new Sys4NativeSoundBufferLock(buffer, offset, count, 0); return 0; }
        public int Restore() => 0;
        public int Unlock(Sys4NativeSoundBufferLock regions) => 0;
    }

    // Forwards every call to the preparation worker and keeps it in the transcript. Diagnostic callbacks are recorded, not emitted (they are emitted when replayed).
    private sealed class RecordingCodec : ISys4NativeOggDecodeCodec, ISys4NativeOggPrecisionOwner
    {
        private readonly Transcript t; private readonly Sys4NativeOggCodecWorker w; private byte[]? reserved;
        internal RecordingCodec(Transcript transcript) { t = transcript; w = transcript.Worker; }
        private int Add(Op op, int argument, int result, byte[]? input = null, float[][]? pcm = null) { t.Add(new Entry { Op = op, Argument = argument, Input = input, Result = result, Pcm = pcm }); return result; }
        public void InitializeSync() { w.InitializeSync(); Add(Op.Sync, 0, 0); }
        public byte[] ReserveInput4096() { reserved = w.ReserveInput4096(); Add(Op.Reserve, 0, 0); return reserved; }
        public void CommitInput(uint bytes) { var input = reserved!.AsSpan(0, checked((int)bytes)).ToArray(); w.CommitInput(bytes); Add(Op.Commit, unchecked((int)bytes), 0, input); }
        public int PageOut() => Add(Op.PageOut, 0, w.PageOut());
        public int PageSerial() => Add(Op.PageSerial, 0, w.PageSerial());
        public void InitializeStream(int serial) { w.InitializeStream(serial); Add(Op.InitStream, serial, 0); }
        public void InitializeInfo() { w.InitializeInfo(); Add(Op.InitInfo, 0, 0); }
        public void InitializeComments() { w.InitializeComments(); Add(Op.InitComments, 0, 0); }
        public int PageIn() => Add(Op.PageIn, 0, w.PageIn());
        public int PacketOut() => Add(Op.PacketOut, 0, w.PacketOut());
        public int HeaderIn() => Add(Op.HeaderIn, 0, w.HeaderIn());
        public int Channels => Add(Op.Channels, 0, w.Channels);
        public uint Rate => unchecked((uint)Add(Op.Rate, 0, unchecked((int)w.Rate)));
        public void EmitInfoDiagnostics() => Add(Op.InfoDiag, 0, 0);
        public void InitializeSynthesis() { w.InitializeSynthesis(); Add(Op.InitSynthesis, 0, 0); }
        public void InitializeBlock() { w.InitializeBlock(); Add(Op.InitBlock, 0, 0); }
        public void ClearStream() { w.ClearStream(); Add(Op.ClearStream, 0, 0); }
        public void ClearBlock() { w.ClearBlock(); Add(Op.ClearBlock, 0, 0); }
        public void ClearSynthesis() { w.ClearSynthesis(); Add(Op.ClearSynthesis, 0, 0); }
        public void ClearComments() { w.ClearComments(); Add(Op.ClearComments, 0, 0); }
        public void ClearInfo() { w.ClearInfo(); Add(Op.ClearInfo, 0, 0); }
        public void EmitCleanupDiagnostic() => Add(Op.CleanupDiag, 0, 0);
        public void ResetSync() { w.ResetSync(); Add(Op.ResetSync, 0, 0); }
        public void ClearSyncStorage() { w.ClearSyncStorage(); Add(Op.ClearSyncStorage, 0, 0); }
        public void ReportHeaderFailure(int branch) => Add(Op.HeaderFailure, branch, 0);
        public void ConsumeFrames(int frames) { w.ConsumeFrames(frames); Add(Op.Consume, frames, 0); }
        public int PcmOut(out float[][] channels) { var count = w.PcmOut(out channels); Add(Op.PcmOut, 0, count, pcm: channels); return count; }
        public int Synthesis() => Add(Op.Synthesis, 0, w.Synthesis());
        public void BlockIn() { w.BlockIn(); Add(Op.BlockIn, 0, 0); }
        public int PageEof() => Add(Op.PageEof, 0, w.PageEof());
        public Sys4NativePcmPrecision ReadKnownPrecision() => w.ReadKnownPrecision();
        public void ReportCorruptPage() => Add(Op.CorruptPage, 0, 0);
        public void ReportClipping() => Add(Op.Clipping, 0, 0);
        public void SetOwnedPrecision(int bits) { w.SetOwnedPrecision(bits); Add(Op.Precision, bits, 0); }
    }

    // The live decoder's codec: verified transcript replay, then the adopted prepared worker; a fresh rebuilt worker on mismatch.
    private sealed class ReplayCodec : ISys4NativeOggDecodeCodec, ISys4NativeOggPrecisionOwner, IDisposable
    {
        private readonly Sys4NativeOggPreparedStreams owner;
        private List<Transcript> candidates;
        private readonly List<(Op Op, int Argument, byte[]? Input)> matched = new List<(Op, int, byte[]?)>();
        private readonly byte[] scratch = new byte[4096];
        private Sys4NativeOggCodecWorker? target;
        private Transcript? claimed;
        private Sys4NativePcmPrecision precision;
        private readonly bool dry; // preparation self-check: no registry claim, no adoption, no worker; a call past the transcript is an error
        private void Diag(string text) { if (!dry) owner.diagnostic(text); } // replayed callbacks are emitted once, by the live decoder

        internal ReplayCodec(Sys4NativeOggPreparedStreams owner, List<Transcript> candidates, bool dry = false)
        {
            this.owner = owner; this.candidates = candidates; this.dry = dry;
            precision = candidates[0].InitialPrecision; // every prepared worker is started by the same fresh-worker owner, before its recording
        }

        private static readonly Entry Cleared968 = new Entry();
        // One call: replayed while it matches a transcript, live on the current worker otherwise. Returns the recorded entry when replayed.
        private Entry? Step(Op op, int argument, byte[]? input)
        {
            if (target != null) return null;
            var index = matched.Count;
            var still = candidates.Where(t => !(t.Claimed && !ReferenceEquals(t, claimed)) && t.At(index)?.Matches(op, argument, input) == true).ToList();
            if (still.Count == 0)
            {
                if (dry) throw new InvalidOperationException("Prepared stream dry replay diverged from its recording at call " + index + ".");
                // 968: the end of a recorded voice clears codec state that only the recording had; no worker is needed for that.
                if (claimed != null && claimed.Kept && op is Op.ClearStream or Op.ClearBlock or Op.ClearSynthesis or Op.ClearComments or Op.ClearInfo or Op.ClearSyncStorage or Op.CleanupDiag or Op.ResetSync)
                { matched.Add((op, argument, input)); return Cleared968; }
                Rebuild(); return null;
            }
            candidates = still;
            // The first input commit identifies the resource by content: claim one transcript exclusively from here on.
            if (claimed == null && op == Op.Commit)
            {
                claimed = dry ? candidates[0] : candidates.FirstOrDefault(owner.TryClaim);
                if (claimed == null) { Rebuild(); return null; }
                candidates = new List<Transcript> { claimed };
            }
            var entry = candidates[0].At(index)!;
            matched.Add((op, argument, input));
            if (!dry && claimed != null && !claimed.Kept && matched.Count == claimed.Entries.Count) { target = claimed.Worker; owner.Claimed(claimed, "adopted", true, false, matched.Count); }
            return entry;
        }

        // A fresh owned worker re-executes the matched calls in order (state equal to a decoder that never used a transcript), then serves live calls.
        private void Rebuild()
        {
            var worker = owner.fresh();
            byte[]? reserved = null;
            foreach (var (op, argument, input) in matched)
            {
                switch (op)
                {
                    case Op.Sync: worker.InitializeSync(); break;
                    case Op.Reserve: reserved = worker.ReserveInput4096(); break;
                    case Op.Commit: input!.CopyTo(reserved!, 0); worker.CommitInput(unchecked((uint)argument)); break;
                    case Op.PageOut: worker.PageOut(); break;
                    case Op.PageSerial: worker.PageSerial(); break;
                    case Op.InitStream: worker.InitializeStream(argument); break;
                    case Op.InitInfo: worker.InitializeInfo(); break;
                    case Op.InitComments: worker.InitializeComments(); break;
                    case Op.PageIn: worker.PageIn(); break;
                    case Op.PacketOut: worker.PacketOut(); break;
                    case Op.HeaderIn: worker.HeaderIn(); break;
                    case Op.Channels: _ = worker.Channels; break;
                    case Op.Rate: _ = worker.Rate; break;
                    case Op.InitSynthesis: worker.InitializeSynthesis(); break;
                    case Op.InitBlock: worker.InitializeBlock(); break;
                    case Op.ClearStream: worker.ClearStream(); break;
                    case Op.ClearBlock: worker.ClearBlock(); break;
                    case Op.ClearSynthesis: worker.ClearSynthesis(); break;
                    case Op.ClearComments: worker.ClearComments(); break;
                    case Op.ClearInfo: worker.ClearInfo(); break;
                    case Op.ResetSync: worker.ResetSync(); break;
                    case Op.ClearSyncStorage: worker.ClearSyncStorage(); break;
                    case Op.Consume: worker.ConsumeFrames(argument); break;
                    case Op.PcmOut: worker.PcmOut(out _); break;
                    case Op.Synthesis: worker.Synthesis(); break;
                    case Op.BlockIn: worker.BlockIn(); break;
                    case Op.PageEof: worker.PageEof(); break;
                    case Op.Precision: worker.SetOwnedPrecision(argument); break;
                    default: break; // diagnostics were already emitted when replayed; they carry no codec state
                }
            }
            target = worker;
            if (claimed != null && claimed.Kept) owner.Claimed(claimed, "voice-rebuilt-after-" + matched.Count, false, true, matched.Count);
            else if (claimed != null) { owner.Claimed(claimed, "rebuilt-after-" + matched.Count, false, true, matched.Count); claimed.Worker.Discard(); }
            else owner.Claimed(new Transcript { Name = "(no transcript)" }, "rebuilt-after-" + matched.Count, false, true, matched.Count);
        }
        private bool reservedFromScratch; // the caller's current input reservation is the replay scratch, not the live worker's

        private int Value(Entry? e, Func<Sys4NativeOggCodecWorker, int> live) => e != null ? e.Result : live(target!);
        private void Act(Entry? e, Action<Sys4NativeOggCodecWorker> live) { if (e == null) live(target!); }

        public void InitializeSync() => Act(Step(Op.Sync, 0, null), w => w.InitializeSync());
        public byte[] ReserveInput4096()
        {
            if (Step(Op.Reserve, 0, null) != null) { reservedFromScratch = true; return scratch; }
            reservedFromScratch = false; return target!.ReserveInput4096();
        }
        public void CommitInput(uint bytes)
        {
            var count = checked((int)bytes);
            if (target == null)
            {
                var input = scratch.AsSpan(0, count).ToArray();
                if (Step(Op.Commit, unchecked((int)bytes), input) != null) return;
                // Rebuilt on this call: Rebuild re-executed the matched Reserve, so the live reservation is the new worker's; it receives the caller's bytes.
                input.CopyTo(target!.InputScratch, 0);
            }
            // Adopted at a Reserve entry: the caller filled the replay scratch; the adopted worker's reservation (already made while recording) receives those bytes.
            else if (reservedFromScratch) scratch.AsSpan(0, count).CopyTo(target.InputScratch);
            reservedFromScratch = false;
            target!.CommitInput(bytes);
        }
        public int PageOut() => Value(Step(Op.PageOut, 0, null), w => w.PageOut());
        public int PageSerial() => Value(Step(Op.PageSerial, 0, null), w => w.PageSerial());
        public void InitializeStream(int serial) => Act(Step(Op.InitStream, serial, null), w => w.InitializeStream(serial));
        public void InitializeInfo() => Act(Step(Op.InitInfo, 0, null), w => w.InitializeInfo());
        public void InitializeComments() => Act(Step(Op.InitComments, 0, null), w => w.InitializeComments());
        public int PageIn() => Value(Step(Op.PageIn, 0, null), w => w.PageIn());
        public int PacketOut() => Value(Step(Op.PacketOut, 0, null), w => w.PacketOut());
        public int HeaderIn() => Value(Step(Op.HeaderIn, 0, null), w => w.HeaderIn());
        public int Channels => Value(Step(Op.Channels, 0, null), w => w.Channels);
        public uint Rate => unchecked((uint)Value(Step(Op.Rate, 0, null), w => unchecked((int)w.Rate)));
        public void EmitInfoDiagnostics() { if (Step(Op.InfoDiag, 0, null) != null) Diag("info"); else target!.EmitInfoDiagnostics(); }
        public void InitializeSynthesis() => Act(Step(Op.InitSynthesis, 0, null), w => w.InitializeSynthesis());
        public void InitializeBlock() => Act(Step(Op.InitBlock, 0, null), w => w.InitializeBlock());
        public void ClearStream() => Act(Step(Op.ClearStream, 0, null), w => w.ClearStream());
        public void ClearBlock() => Act(Step(Op.ClearBlock, 0, null), w => w.ClearBlock());
        public void ClearSynthesis() => Act(Step(Op.ClearSynthesis, 0, null), w => w.ClearSynthesis());
        public void ClearComments() => Act(Step(Op.ClearComments, 0, null), w => w.ClearComments());
        public void ClearInfo() => Act(Step(Op.ClearInfo, 0, null), w => w.ClearInfo());
        public void EmitCleanupDiagnostic() { if (Step(Op.CleanupDiag, 0, null) != null) Diag("cleanup"); else target!.EmitCleanupDiagnostic(); }
        public void ResetSync() => Act(Step(Op.ResetSync, 0, null), w => w.ResetSync());
        public void ClearSyncStorage() => Act(Step(Op.ClearSyncStorage, 0, null), w => w.ClearSyncStorage());
        public void ReportHeaderFailure(int branch) { if (Step(Op.HeaderFailure, branch, null) != null) Diag("header:" + branch.ToString("X8")); else target!.ReportHeaderFailure(branch); }
        public void ConsumeFrames(int frames) => Act(Step(Op.Consume, frames, null), w => w.ConsumeFrames(frames));
        public int PcmOut(out float[][] channels)
        {
            var e = Step(Op.PcmOut, 0, null);
            if (e != null) { channels = e.Pcm!; return e.Result; }
            return target!.PcmOut(out channels);
        }
        public int Synthesis() => Value(Step(Op.Synthesis, 0, null), w => w.Synthesis());
        public void BlockIn() => Act(Step(Op.BlockIn, 0, null), w => w.BlockIn());
        public int PageEof() => Value(Step(Op.PageEof, 0, null), w => w.PageEof());
        public Sys4NativePcmPrecision ReadKnownPrecision() => target != null ? target.ReadKnownPrecision() : precision;
        public void ReportCorruptPage() { if (Step(Op.CorruptPage, 0, null) != null) Diag("corrupt"); else target!.ReportCorruptPage(); }
        public void ReportClipping() { if (Step(Op.Clipping, 0, null) != null) Diag("clip"); else target!.ReportClipping(); }
        public void SetOwnedPrecision(int bits)
        {
            if (Step(Op.Precision, bits, null) != null) { precision = bits == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53; return; }
            target!.SetOwnedPrecision(bits);
        }
        public void Dispose()
        {
            if (dry) return; // the dry decoder is dropped, never destroyed; the transcript's worker stays with the transcript
            if (target != null) { target.Dispose(); return; }
            if (claimed != null && claimed.Kept) return;
            // Retired before any mismatch or adoption: the claimed worker's state is ahead of this decoder's and is abandoned.
            if (claimed != null) { owner.Claimed(claimed, "retired-unadopted", false, false, matched.Count); claimed.Worker.Discard(); }
        }
    }
}
}
