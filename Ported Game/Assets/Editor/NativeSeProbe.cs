#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof495: native SE manager (00489FB0/0048A0B0/0048A0E0/
// 0048A1A0/0048A1D0) behind Sys4AudioState 0xB4/0xB5/0xBA/0xB6 forwarding, on the
// shared physical Sound under explicit diagnostic mute. No title script.
internal static class NativeSeProbe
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
        public string status = "PASS_SCOPED_UNITY_NATIVE_SE";
        public int checks, startupSoundId, startupChannel, startupRing;
        public string startupResource = "", failureResource = "";
        public int[] attenuations = new int[0];
        public string editorVersion = Application.unityVersion;
        public string scope = "Unity editor Mono: native SE manager behind Sys4AudioState forwarding on real DirectSound with diagnostic mute;authentic startup sound0x3443 channel2 load/start/query/unload,unbound and enable414 returns,load-failure close/reject. No title script,audible output,persistence or gameplay.";
    }
    private static string Argument(string[] args, string name)
    {
        int index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 >= args.Length) throw new ArgumentException(name + " required.");
        return args[index + 1];
    }
    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        string output = Argument(args, "-seArtifacts"), worker = Argument(args, "-codecWorker"), workerSha = Argument(args, "-codecWorkerSha"), dll = Argument(args, "-codecDll");
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        var result = new Result();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("SE Unity contract:" + why); }
        var vfs = new LegacyGameVfs(Path.Combine(root, "Ported Game/Original Game"), Path.Combine(root, "Ported Game/Mods"), Path.Combine(root, "Ported Game/Remaster"));
        var catalog = new Sys4NativeVfsPcmCatalog(vfs);
        {   // Unbound SE (constructor/0048A0B0 absent) returns1 and changes nothing.
            var se = new Sys4NativeSeManager();
            Check(!se.Bound && se.Load(2, 0x3443) == 1 && se.ReadIdentity(2) == 0 && se.Start(2, 0) == 1 && se.Stop(2) == 1, "unbound SE returns1 without identity or Sound effects");
        }
        var attenuations = new List<int>(); var sound = new List<string>();
        IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        Check(window != IntPtr.Zero, "owned hidden window");
        try
        {
            Sys4NativeDirectSoundBank? bank = null;
            var protocol = new Sys4NativeSoundBankProtocol((c, s) => sound.Add("invalid:" + c), (c, m) => throw new Exception("readiness"), (c, v) => bank!.ApplyVolume(c, v));
            bank = new Sys4NativeDirectSoundBank(protocol, sound.Add) { DiagnosticMute = true, MainThreadPrecision = Sys4NativePcmPrecision.Single24 };
            bank.ObserveAttenuation = (c, a) => { lock (attenuations) attenuations.Add(a); };
            Check(Sys4NativeSoundBoot.Run(protocol, bank, Sys4NativeSoundPreferences.Resolve(k => null), window, new BootHost()) == 1, "canonical Sound boot");
            var factory = new Sys4NativeOggSoundFactory(bank, () => Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, 24, s => { }), sound.Add);
            var pcm = new Sys4NativeDirectSoundPcmSound(protocol, bank, factory, sound.Add);
            var se = new Sys4NativeSeManager(); se.Bind(new object(), pcm, catalog);
            var audio = new Sys4AudioState(); audio.AttachNativeSe(se); audio.AttachNativeSoundPlaying(protocol);
            result.startupSoundId = 0x3443; result.startupChannel = 2;
            result.startupResource = vfs.ResolveNumeric(0x3443).LogicalId;
            Check(audio.Play(0x3443, 2) && se.ReadIdentity(2) == 0x3443 && protocol.ReadKnownChannel(2) != null && protocol.Query(2) == 0, "0xB4 loads channel2 without starting and records native identity");
            var device = bank.ReadDevice(2) ?? throw new Exception("channel2 device");
            result.startupRing = device.RingBytes;
            Check(device.DiagnosticVolume(out int muted) == 0 && muted == -10000, "diagnostic mute holds physical level");
            audio.Restart(2, 0);
            Check(protocol.Query(2) == 1 && audio.QueryChannelPlaying(2), "0xB5 starts through0048A1A0 and native query reports playing");
            audio.Stop(2);
            Check(se.ReadIdentity(2) == 0 && protocol.ReadKnownChannel(2) == null && bank.ReadDevice(2) == null && !audio.QueryChannelPlaying(2), "0xB6 unloads through0048ADA0 and clears identity");
            Check(audio.Play(0x3443, 2), "reload");
            se.Enabled414 = 0; audio.Restart(2, 1);
            Check(protocol.Query(2) == 0, "enable414=0 makes0048A1A0 return1 without starting");
            se.Enabled414 = 1; audio.Restart(2, 1);
            Check(protocol.Query(2) == 1, "0xBA mode1 starts");
            audio.Stop(2);
            // A plain ID whose resource is not an RIFF/OggS/AOGG stream: native logs, unloads and throws.
            int scriptId = -1; for (int id = 0; id < 64; id++) if (vfs.ResolveNumeric(id).LogicalId.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase)) { scriptId = id; break; }
            Check(scriptId >= 0, "non-audio plain resource for failure path");
            result.failureResource = vfs.ResolveNumeric(scriptId).LogicalId;
            int logged = sound.Count; bool rejected = false;
            try { se.Load(3, scriptId); } catch (NotSupportedException) { rejected = true; }
            Check(rejected && sound.Count == logged + 1 && sound[sound.Count - 1].StartsWith("Sound:UnknownHeader:", StringComparison.Ordinal) && se.ReadIdentity(3) == 0 && protocol.ReadKnownChannel(3) == null, "unknown header logs,unloads,keeps identity and rejects");
            sound.RemoveAt(sound.Count - 1);
            result.attenuations = attenuations.ToArray();
            bank.Dispose();
            Check(!bank.WorkerAlive && bank.WorkerFailure == null && sound.Count == 0, "clean physical retirement");
        }
        finally { DestroyWindow(window); }
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-se495.json"), JsonUtility.ToJson(result, true));
        Debug.Log("PASS native SE Unity host:" + result.checks + " checks");
    }
}
}
