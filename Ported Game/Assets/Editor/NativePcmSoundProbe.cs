#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof494: authored PCM table → 0046DF70 → 0044EAB0 plain
// catalog → physical channel11 under explicit diagnostic mute. Main-thread
// prefill at PC24 and 0048A570 worker refills at CW027F are compared with an
// independently sequenced offline decode. No audible output, no title script.
internal static class NativePcmSoundProbe
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    private sealed class BootHost : ISys4NativeSoundBootHost
    {
        public void ReportLibraryFailure(IntPtr window) => throw new Exception("library failure");
        public bool ConfirmDisableAfterBootstrapFailure(IntPtr window) => throw new Exception("bootstrap failure");
        public void ClearEngineFlag24() => throw new Exception("flag24");
        public void WriteStored(string key, int value) => throw new Exception("stored write");
    }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_NATIVE_PCM_SOUND";
        public int checks, ringBytes, prefillDecodeCalls, worker53DiffersFromAll24;
        public int[] attenuations = new int[0];
        public string resource = "", resourceSha256 = "", ringSha256 = "";
        public string editorVersion = Application.unityVersion;
        public string scope = "Unity editor Mono: authored music word36→0044EAB0 plain catalog→0048AF80/0048AAE0 channel11 on real DirectSound with diagnostic mute;full ring after first 0048A570 refill equals offline decode with main PC24 prefill then worker CW027F. Not audible,no title script,no persistence or gameplay.";
    }
    private static string Argument(string[] args, string name)
    {
        int index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 >= args.Length) throw new ArgumentException(name + " required.");
        return args[index + 1];
    }
    private static string Hash(byte[] data) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", string.Empty); }

    // Offline sequence: decode at 24 until the prefill target, then at 53.
    private static byte[] Offline(string worker, string sha, string dll, byte[] encoded, int prefill, int total, bool switchTo53, out int prefillCalls)
    {
        var output = new MemoryStream(); prefillCalls = 0;
        using (var codec = Sys4NativeOggCodecWorker.Start(worker, sha, dll, 24, s => { }))
        {
            var resource = new Sys4NativePcmResource(-1, "offline", encoded);
            var owner = new Sys4NativeOggInitialization(codec, () => encoded.Length);
            if (!(owner.Initialize(new Sys4NativeResourceCursor(resource, 0, () => throw new Exception("close"))) is Sys4NativeOggPcmFormat)) throw new Exception("offline init");
            bool switched = false;
            while (output.Length < total)
            {
                if (output.Length >= prefill && switchTo53 && !switched) { codec.SetOwnedPrecision(53); switched = true; }
                if (output.Length < prefill) prefillCalls++;
                if (owner.DecodeNext() == 0) throw new Exception("offline EOF before ring");
                var data = owner.ReadData(); output.Write(data, 0, owner.ReadLength());
            }
            owner.Destroy();
        }
        return output.ToArray().Take(total).ToArray();
    }

    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        string output = Argument(args, "-pcmArtifacts"), worker = Argument(args, "-codecWorker"), workerSha = Argument(args, "-codecWorkerSha"), dll = Argument(args, "-codecDll");
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        var result = new Result();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("PCM Sound Unity contract:" + why); }
        var vfs = new LegacyGameVfs(Path.Combine(root, "Ported Game/Original Game"), Path.Combine(root, "Ported Game/Mods"), Path.Combine(root, "Ported Game/Remaster"));
        var settings = vfs.ReadAllBytes("SYS4INI.BIN");
        Check(Hash(settings) == "0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652", "pinned authored SYS4INI identity");
        var music = Sys4IndexReader.ReadNativeMusic(settings);
        Check(music.PcmBackendWords.Count == 40 && music.PcmBackendWords[34] == 35, "authored PCM vector title36→word35");
        var tables = new Sys4NativePcmInitialMusicTables(music.PcmBackendWords);
        var catalog = new Sys4NativeVfsPcmCatalog(vfs);
        var attenuations = new List<int>(); var sound = new List<string>(); var codecDiagnostics = new List<string>();
        IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        Check(window != IntPtr.Zero, "owned hidden window");
        try
        {
            Sys4NativeDirectSoundBank? bank = null;
            var protocol = new Sys4NativeSoundBankProtocol((c, s) => throw new Exception("bounds"), (c, m) => throw new Exception("readiness"), (c, v) => bank!.ApplyVolume(c, v));
            bank = new Sys4NativeDirectSoundBank(protocol, sound.Add) { DiagnosticMute = true, MainThreadPrecision = Sys4NativePcmPrecision.Single24 };
            bank.ObserveAttenuation = (c, a) => { if (c == 11) lock (attenuations) attenuations.Add(a); };
            var dispatched = new List<uint>();
            bank.ObserveDispatch = (wait, done) => { if (done) lock (dispatched) dispatched.Add(wait); };
            Check(Sys4NativeSoundBoot.Run(protocol, bank, Sys4NativeSoundPreferences.Resolve(k => null), window, new BootHost()) == 1 && protocol.Control408Present, "canonical Sound boot with native defaults");
            var factory = new Sys4NativeOggSoundFactory(bank, () => Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, 24, codecDiagnostics.Add), sound.Add);
            var pcm = new Sys4NativeDirectSoundPcmSound(protocol, bank, factory, sound.Add);
            var backend = new Sys4NativePcmBgmBackend(tables) { MusicControl408 = catalog.ResourceManager };
            backend.Bind(pcm, catalog);
            backend.Start(36, 1);
            Check(backend.LastStartResult == 1 && backend.IsPlaying(), "0046DF70 start loads and plays channel11");
            byte[] early;
            var device = bank.ReadDevice(11) ?? throw new Exception("channel11 device");
            var gate = protocol.ReadGate(11);
            lock (gate.Sync) early = device.DiagnosticReadRing(false); // Same gate as worker refill.
            int ring = device.RingBytes; result.ringBytes = ring;
            Check(device.DiagnosticVolume(out int muted) == 0 && muted == -10000 && attenuations.SequenceEqual(new[] { 0 }), "base gain attenuation0 requested,physical buffer muted");
            var entry = vfs.ResolveNumeric(35); var encoded = entry.ReadAllBytes(); result.resource = entry.LogicalId; result.resourceSha256 = Hash(encoded);
            Check(entry.LogicalId.EndsWith("BGM036.OGG", StringComparison.OrdinalIgnoreCase), "word35 resolves BGM036");
            var expected = Offline(worker, workerSha, dll, encoded, ring / 4 * 3, ring, true, out int prefillCalls); result.prefillDecodeCalls = prefillCalls;
            Check(early.Take(ring / 4 * 3).SequenceEqual(expected.Take(ring / 4 * 3)), "main-thread PC24 prefill quarters equal offline decode");
            var watch = Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < 5000) { lock (dispatched) if (dispatched.Count(w => w >> 2 == 11) >= 1) break; Thread.Sleep(2); }
            byte[] full; int seen;
            lock (gate.Sync) { lock (dispatched) seen = dispatched.Count(w => w >> 2 == 11); full = device.DiagnosticReadRing(false); }
            Check(seen == 1 && dispatched.First(w => w >> 2 == 11) == 44, "exactly the first worker refill (channel11 quarter0) completed");
            Check(full.SequenceEqual(expected), "full ring after worker refill equals main24-prefill/worker53 offline sequence");
            result.ringSha256 = Hash(full);
            var all24 = Offline(worker, workerSha, dll, encoded, ring / 4 * 3, ring, false, out _);
            result.worker53DiffersFromAll24 = all24.SequenceEqual(expected) ? 0 : 1;
            backend.Stop();
            Check(!backend.IsPlaying() && protocol.Unload(11) == 1 && bank.ReadDevice(11) == null, "stop and unload channel11");
            result.attenuations = attenuations.ToArray();
            bank.Dispose();
            Check(!bank.WorkerAlive && bank.WorkerFailure == null && sound.Count == 0, "clean physical retirement");
        }
        finally { DestroyWindow(window); }
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-pcm494.json"), JsonUtility.ToJson(result, true));
        UnityEngine.Debug.Log("PASS native PCM Sound Unity host:" + result.checks + " checks");
    }
}
}
