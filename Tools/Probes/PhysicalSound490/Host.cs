using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

// Managed physical Sound owner490 versus actual native485 physical observations.
// Owned hidden non-activating window, System32 DirectSound, owned silence stream.
internal static class Host490
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll", SetLastError = true)] static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr window);

    sealed class Handle : ISys4NativeResourceHandle
    {
        readonly byte[] bytes; internal int Position, Reads, Closes;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value, int origin) { Position = origin == 0 ? value : checked(Position + value); return (uint)Position; }
        public bool Read(byte[] output, int count, out uint read) { int n = Math.Min(count, bytes.Length - Position); Buffer.BlockCopy(bytes, Position, output, 0, n); Position += n; Reads++; read = (uint)n; return true; }
        public bool Close() { Closes++; return true; }
    }
    sealed record Observation(int Quarter, int CounterBefore, long StartQpc, long EndQpc, uint Play, uint Write, int ManagedThread);
    // Typed worker observation forwarding the real channel entry (485 shape).
    sealed class Observed : ISys4NativeSoundLoadChannel
    {
        readonly Sys4NativeSoundOwnedChannel owner; readonly Sys4NativeDirectSoundChannel device; readonly Sys4NativeSoundBankGate gate;
        internal readonly List<Observation> Observations = new(); internal int Destroyed;
        internal Observed(Sys4NativeSoundOwnedChannel owner, Sys4NativeDirectSoundChannel device, Sys4NativeSoundBankGate gate) { this.owner = owner; this.device = device; this.gate = gate; }
        internal Sys4NativeSoundOwnedChannel Owner => owner; internal Sys4NativeDirectSoundChannel Device => device;
        public int Playing2460 => owner.Playing2460;
        public int Start(int mode) => owner.Start(mode);
        public int Stop() => owner.Stop();
        public int Resume() => owner.Resume();
        public void SeekTime(int milliseconds) => owner.SeekTime(milliseconds);
        public int Refill(int notification)
        {
            int before = gate.Counter; long start = Stopwatch.GetTimestamp();
            int result = owner.Refill(notification);
            long end = Stopwatch.GetTimestamp(); device.DiagnosticCursor(out uint play, out uint write);
            lock (Observations) Observations.Add(new Observation(notification, before, start, end, play, write, Environment.CurrentManagedThreadId));
            return result;
        }
        public void Destroy() { owner.Destroy(); Destroyed++; }
        public void AdoptDecoder(ISys4NativeSoundLoadDecoder? decoder) => owner.AdoptDecoder(decoder);
        public int PrepareBuffer(object format) => owner.PrepareBuffer(format);
    }
    static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));

    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 6 || IntPtr.Size != 8) return 2;
            string output = Path.GetFullPath(args[0]), dll = args[1], worker = args[2], workerSha = args[3], fixture = args[4]; Directory.CreateDirectory(output);
            using var nativeDoc = JsonDocument.Parse(File.ReadAllBytes(args[5])); var native = nativeDoc.RootElement;
            byte[] encoded = File.ReadAllBytes(fixture);
            int checks = 0, notifications = 0; var rows = new List<object>();
            void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException("Physical490:" + why); }
            Check(Hash(encoded) == native.GetProperty("encodedSha256").GetString(), "pinned native485 owned silence stream");
            foreach (int initial in new[] { 24, 53 }) foreach (int loop in new[] { 0, 1 })
            {
                var diagnostics = new List<string>(); var codecDiagnostics = new List<string>(); var volumes = new List<(int, int)>();
                // WS_EX_NOACTIVATE|WS_EX_TOOLWINDOW, WS_POPUP, never shown.
                IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                Check(window != IntPtr.Zero && !IsWindowVisible(window), "owned hidden non-activating window");
                try
                {
                    Sys4NativeSoundBankProtocol? protocolReference = null;
                    var protocol = new Sys4NativeSoundBankProtocol((_, _) => throw new Exception("Unexpected bank bounds"), (_, _) => throw new Exception("Unexpected readiness"),
                        (channel, volume) => { volumes.Add((channel, volume)); return 1; }); // Explicit gain fixture;physical mapping unassessed.
                    protocolReference = protocol;
                    var bank = new Sys4NativeDirectSoundBank(protocol, diagnostics.Add);
                    var after = new List<(uint Result, int Counter)>();
                    bank.ObserveDispatch = (result, done) => { if (done && result < 52) lock (after) after.Add((result, protocol.ReadCounter((int)(result >> 2)))); };
                    Check(bank.LoadLibrary() == 1 && bank.Bootstrap(window, 1, 0) == 1, "0048A710/0048A7B0 managed physical bootstrap");
                    Check(protocol.Control408Present && bank.CreatedEvents == 53 && bank.WorkerAlive && bank.WorkerPriority == ThreadPriority.Highest, "device,53 events and highest-priority worker");
                    Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Status>(bank.Silence410, Sys4DirectSoundCom.SlotStatus)(bank.Silence410, out uint silenceStatus);
                    Check((silenceStatus & 5) == 5, "silence secondary playing looping");
                    var codecs = new List<Sys4NativeOggCodecWorker>();
                    var factory = new Sys4NativeOggSoundFactory(bank, () => { var c = Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, initial, codecDiagnostics.Add); codecs.Add(c); return c; }, diagnostics.Add);
                    Observed? observed = null;
                    factory.Wrap = (owner, device) => observed = new Observed(owner, device, protocol.ReadGate(0));
                    factory.ResourceLength = () => encoded.Length;
                    var handle = new Handle(encoded); var resource = new Sys4NativeResourceCursor(handle, 0, () => throw new Exception("Unknown resource close"));
                    Check(protocol.Load(0, resource, factory) == 1 && observed != null, "native load protocol on physical channel");
                    Check(protocol.PrimaryFormatSet414 == 1 && volumes.Count == 1 && volumes[0] == (0, 10000), "first primary format and retained base gain after load");
                    var device = observed!.Device; var codec = codecs.Single();
                    Check(device.RingBytes == 176400 && device.BufferPresent && device.NotificationPresent, "0048BB00 physical ring and notification");
                    uint control = codec.ReadWord();
                    // Explicit 485 diagnostic boundary: whole-ring prezero before Play.
                    device.DiagnosticReadRing(true);
                    Check(protocol.Start(0, loop) == 1 && observed.Playing2460 == 1, "native start prefill and physical play");
                    var watch = Stopwatch.StartNew();
                    if (loop == 0) { while (observed.Playing2460 != 0 && watch.ElapsedMilliseconds < 15000) Thread.Sleep(5); }
                    else { while (observed.Observations.Count < 4 && watch.ElapsedMilliseconds < 15000) Thread.Sleep(5); Check(protocol.Stop(0) == 1, "explicit loop stop"); }
                    Check(watch.ElapsedMilliseconds < 15000 && bank.WorkerFailure == null, "bounded physical completion without worker failure");
                    // Bounded wait until each observed refill's worker dispatch has returned.
                    watch.Restart(); int pending;
                    do { lock (observed.Observations) lock (after) pending = observed.Observations.Count - after.Count; if (pending != 0) Thread.Sleep(5); } while (pending != 0 && watch.ElapsedMilliseconds < 5000);
                    Check(pending == 0, "every observed refill dispatch returned");
                    Observation[] seen; lock (observed.Observations) seen = observed.Observations.ToArray();
                    (uint Result, int Counter)[] returned; lock (after) returned = after.ToArray();
                    device.DiagnosticStatus(out uint status);
                    byte[] ring = device.DiagnosticReadRing(false);
                    Check(Array.TrueForAll(ring, b => b == 0) && (status & 1) == 0, "settled physical ring zero and stopped");
                    var sequence = seen.Select(o => o.Quarter).ToArray(); int mask = 0; foreach (var q in sequence) mask |= 1 << q;
                    var nativeRow = native.GetProperty("rows").EnumerateArray().Single(r => r.GetProperty("initial").GetInt32() == initial && r.GetProperty("flag").GetInt32() == 1 && r.GetProperty("loop").GetInt32() == loop);
                    var nativeSequence = nativeRow.GetProperty("observations").EnumerateArray().Select(o => o.GetProperty("quarter").GetInt32()).ToArray();
                    Check(sequence.SequenceEqual(nativeSequence), "actual notification sequence equals native485");
                    Check(returned.Length == seen.Length && returned.Select(x => (int)(x.Result & 3)).SequenceEqual(sequence) && returned.All(x => x.Result >> 2 == 0), "every observed refill came from a channel0 worker dispatch");
                    var nativeCounters = nativeRow.GetProperty("observations").EnumerateArray().Select(o => (o.GetProperty("counterBefore").GetInt32(), o.GetProperty("counterAfter").GetInt32())).ToArray();
                    Check(seen.All(o => o.ManagedThread != Environment.CurrentManagedThreadId) && seen.Select((o, k) => (o.CounterBefore, returned[k].Counter)).SequenceEqual(nativeCounters), "worker refills and gate counters before refill/after dispatch equal native485,including retained drain-stop decrement");
                    Check(Hash(ring) == nativeRow.GetProperty("ringSha256").GetString() && mask == nativeRow.GetProperty("mask").GetInt32(), "native485 settled ring hash and quarter mask");
                    Check(control == 0x027F && seen.All(o => o.Play < 176400 && o.Write < 176400), "codec caller context and cursor ranges");
                    Check(protocol.Unload(0) == 1 && observed.Destroyed == 1 && !device.BufferPresent && !device.NotificationPresent && codec.RetiredOwnerCount == 0 && handle.Closes == 1, "physical unload,codec logical retirement and resource close");
                    bank.Dispose();
                    Check(!bank.WorkerAlive && bank.WorkerFailure == null && !protocol.Control408Present && diagnostics.Count == 0, "event52 worker retirement and clean physical bank release:alive=" + bank.WorkerAlive + ",failure=" + bank.WorkerFailure?.Message + ",control=" + protocol.Control408Present + ",diagnostics=" + string.Join("|", diagnostics));
                    notifications += seen.Length;
                    rows.Add(new { initial, loop, control, codecDiagnostics, sequence, mask, ringSha256 = Hash(ring), nativeSequence, counters = seen.Select((o, k) => new[] { o.CounterBefore, returned[k].Counter }), cursors = seen.Select(o => new[] { o.Play, o.Write }), refillMicroseconds = seen.Select(o => (o.EndQpc - o.StartQpc) * 1e6 / Stopwatch.Frequency) });
                }
                finally { DestroyWindow(window); }
            }
            File.WriteAllText(Path.Combine(output, "physical490.json"), JsonSerializer.Serialize(new
            {
                status = "PASS_SCOPED_MANAGED_PHYSICAL_SOUND", cases = rows.Count, checks, notifications, rows,
                scope = "Managed 0048A710/0048A7B0 bootstrap,0048A570 worker,0048BB00 physical channel with codec489 on owned silence;native485 notification sequence,counter,ring hash and mask compared. Explicit diagnostic prezero,gain fixture,owned window and owned bank retirement order. No audible audio,canonical startup,persistence,gameplay timing,production or C3."
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS:managed physical Sound490 " + rows.Count + " cases," + notifications + " notifications," + checks + " checks"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.GetType().Name + ":" + e.Message); return 1; }
    }
}
