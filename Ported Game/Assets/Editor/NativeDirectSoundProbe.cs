#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof of the managed physical Sound owner490 against actual
// native485 observations. Owned hidden non-activating window, System32
// DirectSound, owned silence stream. No scene, Unity audio, focus or capture.
internal static class NativeDirectSoundProbe
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);

    private sealed class Handle : ISys4NativeResourceHandle
    {
        private readonly byte[] bytes; internal int Position, Closes;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value, int origin) { Position = origin == 0 ? value : checked(Position + value); return (uint)Position; }
        public bool Read(byte[] output, int count, out uint read) { int n = Math.Min(count, bytes.Length - Position); Buffer.BlockCopy(bytes, Position, output, 0, n); Position += n; read = (uint)n; return true; }
        public bool Close() { Closes++; return true; }
    }
    private sealed class Observed : ISys4NativeSoundLoadChannel
    {
        private readonly Sys4NativeSoundOwnedChannel owner; private readonly Sys4NativeSoundBankGate gate;
        internal readonly Sys4NativeDirectSoundChannel Device;
        internal readonly List<int> Quarters = new List<int>(), Before = new List<int>(), Threads = new List<int>();
        internal int Destroyed;
        internal Observed(Sys4NativeSoundOwnedChannel owner, Sys4NativeDirectSoundChannel device, Sys4NativeSoundBankGate gate) { this.owner = owner; Device = device; this.gate = gate; }
        public int Playing2460 => owner.Playing2460;
        public int Start(int mode) => owner.Start(mode);
        public int Stop() => owner.Stop();
        public int Resume() => owner.Resume();
        public void SeekTime(int milliseconds) => owner.SeekTime(milliseconds);
        public int Refill(int notification)
        {
            int before = gate.Counter; int result = owner.Refill(notification);
            lock (Quarters) { Quarters.Add(notification); Before.Add(before); Threads.Add(Thread.CurrentThread.ManagedThreadId); }
            return result;
        }
        public void Destroy() { owner.Destroy(); Destroyed++; }
        public void AdoptDecoder(ISys4NativeSoundLoadDecoder? decoder) => owner.AdoptDecoder(decoder);
        public int PrepareBuffer(object format) => owner.PrepareBuffer(format);
    }
    [Serializable] private sealed class NativeObservation { public int quarter, counterBefore, counterAfter; }
    [Serializable] private sealed class NativeRow { public int initial, flag, loop, mask; public string ringSha256 = ""; public NativeObservation[] observations = new NativeObservation[0]; }
    [Serializable] private sealed class NativeReport { public string encodedSha256 = ""; public NativeRow[] rows = new NativeRow[0]; }
    [Serializable] private sealed class Row { public int initial, loop, mask; public int[] sequence = new int[0], before = new int[0], after = new int[0]; public string ringSha256 = ""; }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_MANAGED_PHYSICAL_SOUND";
        public int cases, checks, notifications;
        public string editorVersion = Application.unityVersion;
        public int hostPointerBytes = IntPtr.Size;
        public Row[] rows = new Row[0];
        public string scope = "Unity editor Mono host:managed 0048A710/0048A7B0 bootstrap,0048A570 worker,0048BB00 physical channel,codec489 on owned silence versus native485 sequence/counters/ring/mask. Explicit diagnostic prezero,gain fixture,owned window and bank retirement order. No audible audio,Unity AudioSource,canonical startup,persistence,gameplay timing or C3.";
    }
    private static string Argument(string[] args, string name)
    {
        int index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 >= args.Length) throw new ArgumentException(name + " required.");
        return args[index + 1];
    }
    private static string Hash(byte[] data) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", string.Empty); }

    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        string output = Argument(args, "-physicalArtifacts"), worker = Argument(args, "-codecWorker"), workerSha = Argument(args, "-codecWorkerSha"), dll = Argument(args, "-codecDll");
        byte[] encoded = File.ReadAllBytes(Argument(args, "-physicalFixture"));
        var native = JsonUtility.FromJson<NativeReport>(File.ReadAllText(Argument(args, "-physicalNative")));
        var result = new Result(); var rows = new List<Row>();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("Physical Sound Unity contract:" + why); }
        Check(IntPtr.Size == 8 && Hash(encoded) == native.encodedSha256, "64-bit Unity host and pinned native485 silence stream");
        foreach (int initial in new[] { 24, 53 }) foreach (int loop in new[] { 0, 1 })
        {
            var sound = new List<string>(); var codecDiagnostics = new List<string>(); int volumes = 0;
            IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            Check(window != IntPtr.Zero && !IsWindowVisible(window), "owned hidden non-activating window");
            try
            {
                var protocol = new Sys4NativeSoundBankProtocol((c, s) => throw new Exception("Unexpected bank bounds"), (c, m) => throw new Exception("Unexpected readiness"), (c, v) => { volumes++; return 1; });
                var bank = new Sys4NativeDirectSoundBank(protocol, sound.Add);
                var after = new List<int>();
                bank.ObserveDispatch = (wait, done) => { if (done && wait < 52) lock (after) after.Add(protocol.ReadCounter((int)(wait >> 2))); };
                Check(bank.LoadLibrary() == 1 && bank.Bootstrap(window, 1, 0) == 1 && protocol.Control408Present && bank.CreatedEvents == 53 && bank.WorkerAlive && bank.WorkerPriority == System.Threading.ThreadPriority.Highest, "managed physical bootstrap");
                Sys4NativeOggCodecWorker? codec = null;
                var factory = new Sys4NativeOggSoundFactory(bank, () => codec = Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, initial, codecDiagnostics.Add), sound.Add);
                Observed? observed = null;
                factory.Wrap = (owner, device) => observed = new Observed(owner, device, protocol.ReadGate(0));
                factory.ResourceLength = () => encoded.Length;
                var handle = new Handle(encoded);
                Check(protocol.Load(0, new Sys4NativeResourceCursor(handle, 0, () => throw new Exception("Unknown close")), factory) == 1 && observed != null && codec != null && volumes == 1, "native load protocol on physical channel");
                Check(observed!.Device.RingBytes == 176400 && codec!.ReadWord() == 0x027F, "0048BB00 ring and codec caller context");
                observed.Device.DiagnosticReadRing(true);
                Check(protocol.Start(0, loop) == 1, "native start prefill and physical play");
                var watch = Stopwatch.StartNew();
                if (loop == 0) { while (observed.Playing2460 != 0 && watch.ElapsedMilliseconds < 15000) Thread.Sleep(5); }
                else { while (Count(observed) < 4 && watch.ElapsedMilliseconds < 15000) Thread.Sleep(5); Check(protocol.Stop(0) == 1, "explicit loop stop"); }
                Check(watch.ElapsedMilliseconds < 15000 && bank.WorkerFailure == null, "bounded completion without worker failure");
                watch.Reset(); watch.Start(); int pending;
                do { lock (observed.Quarters) lock (after) pending = observed.Quarters.Count - after.Count; if (pending != 0) Thread.Sleep(5); } while (pending != 0 && watch.ElapsedMilliseconds < 5000);
                Check(pending == 0, "every observed refill dispatch returned");
                var row = new Row { initial = initial, loop = loop };
                lock (observed.Quarters) { row.sequence = observed.Quarters.ToArray(); row.before = observed.Before.ToArray(); }
                lock (after) row.after = after.ToArray();
                byte[] ring = observed.Device.DiagnosticReadRing(false); row.ringSha256 = Hash(ring);
                foreach (var q in row.sequence) row.mask |= 1 << q;
                NativeRow? nativeRow = null; foreach (var r in native.rows) if (r.initial == initial && r.flag == 1 && r.loop == loop) nativeRow = r;
                Check(nativeRow != null && nativeRow.observations.Length == row.sequence.Length, "native485 row and notification count");
                for (int k = 0; k < row.sequence.Length; k++)
                    Check(row.sequence[k] == nativeRow!.observations[k].quarter && row.before[k] == nativeRow.observations[k].counterBefore && row.after[k] == nativeRow.observations[k].counterAfter, "native485 quarter and gate counters");
                Check(row.ringSha256 == nativeRow!.ringSha256 && row.mask == nativeRow.mask, "native485 settled ring hash and quarter mask");
                lock (observed.Quarters) foreach (var t in observed.Threads) Check(t != Thread.CurrentThread.ManagedThreadId, "refills on the managed Sound worker");
                Check(protocol.Unload(0) == 1 && observed.Destroyed == 1 && !observed.Device.BufferPresent && codec.RetiredOwnerCount == 0 && handle.Closes == 1, "physical unload and codec retirement");
                bank.Dispose();
                Check(!bank.WorkerAlive && bank.WorkerFailure == null && !protocol.Control408Present && sound.Count == 0, "worker retirement and clean bank release");
                rows.Add(row); result.notifications += row.sequence.Length; result.cases++;
            }
            finally { DestroyWindow(window); }
        }
        result.rows = rows.ToArray();
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-physical490.json"), JsonUtility.ToJson(result, true));
        UnityEngine.Debug.Log("PASS managed physical Sound Unity host:" + result.checks + " checks");
    }
    private static int Count(Observed observed) { lock (observed.Quarters) return observed.Quarters.Count; }
}
}
