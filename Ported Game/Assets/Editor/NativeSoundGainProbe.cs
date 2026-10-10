#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof of0048ACD0/0048BA50 gain491 under Unity Mono's own
// Math.Log: exhaustive proof tables plus real DirectSound SetVolume readback.
internal static class NativeSoundGainProbe
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    private sealed class Handle : ISys4NativeResourceHandle
    {
        private readonly byte[] bytes; private int position;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value, int origin) { position = origin == 0 ? value : checked(position + value); return (uint)position; }
        public bool Read(byte[] output, int count, out uint read) { int n = Math.Min(count, bytes.Length - position); Buffer.BlockCopy(bytes, position, output, 0, n); position += n; read = (uint)n; return true; }
        public bool Close() => true;
    }
    [Serializable] private sealed class Tables { public int[] pc24_sse2 = new int[0], pc53_sse2 = new int[0]; }
    [Serializable] private sealed class Proof { public Tables tables = new Tables(); }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_NATIVE_SOUND_GAIN";
        public int compared, checks;
        public string editorVersion = Application.unityVersion;
        public int hostPointerBytes = IntPtr.Size;
        public int[] physical24 = new int[0], physical53 = new int[0];
        public string scope = "Unity editor Mono:managed0048ACD0 attenuation equals exact PC24/PC53 SSE2 proof tables for v=0..100000 and real DirectSound SetVolume readback. Live main-thread context caller-supplied. No audible audio,canonical startup,persistence or gameplay.";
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
        string output = Argument(args, "-gainArtifacts"), worker = Argument(args, "-codecWorker"), workerSha = Argument(args, "-codecWorkerSha"), dll = Argument(args, "-codecDll");
        byte[] encoded = File.ReadAllBytes(Argument(args, "-gainFixture"));
        var proof = JsonUtility.FromJson<Proof>(File.ReadAllText(Argument(args, "-gainProof")));
        var result = new Result();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("Gain Unity contract:" + why); }
        Check(IntPtr.Size == 8 && proof.tables.pc24_sse2.Length == Sys4NativeSoundGain.ProvenMaximum + 1 && proof.tables.pc53_sse2.Length == Sys4NativeSoundGain.ProvenMaximum + 1, "64-bit host and proof tables");
        foreach (var context in new[] { Sys4NativePcmPrecision.Single24, Sys4NativePcmPrecision.Double53 })
        {
            var table = context == Sys4NativePcmPrecision.Single24 ? proof.tables.pc24_sse2 : proof.tables.pc53_sse2;
            for (int v = 0; v < table.Length; v++)
            {
                if (!Sys4NativeSoundGain.TryAttenuation(10000, v, context, out int a) || a != table[v]) throw new Exception("Gain Unity contract:" + context + " v" + v + " managed " + a + " proof " + table[v]);
                result.compared++;
            }
        }
        var diagnostics = new List<string>();
        IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        Check(window != IntPtr.Zero, "owned hidden window");
        try
        {
            Sys4NativeDirectSoundBank? bank = null;
            var protocol = new Sys4NativeSoundBankProtocol((c, s) => throw new Exception("bounds"), (c, m) => throw new Exception("readiness"), (c, v) => bank!.ApplyVolume(c, v));
            bank = new Sys4NativeDirectSoundBank(protocol, diagnostics.Add);
            Check(bank.LoadLibrary() == 1 && bank.Bootstrap(window, 1, 0) == 1, "physical bootstrap");
            var factory = new Sys4NativeOggSoundFactory(bank, () => Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, 24, s => { }), diagnostics.Add) { ResourceLength = () => encoded.Length };
            var volumes = new[] { 0, 2643, 6191, 5000, 10000 };
            foreach (var context in new[] { Sys4NativePcmPrecision.Single24, Sys4NativePcmPrecision.Double53 })
            {
                bank.MainThreadPrecision = context;
                protocol.StoreBaseVolume(0, 10000);
                Check(protocol.Load(0, new Sys4NativeResourceCursor(new Handle(encoded), 0, () => throw new Exception("close")), factory) == 1, "load with retained base gain");
                var device = bank.ReadDevice(0) ?? throw new Exception("device");
                var read = new int[volumes.Length];
                for (int k = 0; k < volumes.Length; k++)
                {
                    Check(protocol.SetBaseAndPhysicalVolume(0, volumes[k]) == 1 && device.DiagnosticVolume(out read[k]) == 0, "physical apply");
                    Sys4NativeSoundGain.TryAttenuation(10000, volumes[k], context, out int want);
                    Check(read[k] == want, "DirectSound readback equals proof value");
                }
                if (context == Sys4NativePcmPrecision.Single24) result.physical24 = read; else result.physical53 = read;
                Check(protocol.Unload(0) == 1, "physical unload");
            }
            Check(result.physical24[1] == -1919 && result.physical53[1] == -1920 && result.physical24[2] == -692 && result.physical53[2] == -691, "context-dependent physical attenuations");
            bank.Dispose();
            Check(!bank.WorkerAlive && bank.WorkerFailure == null && diagnostics.Count == 0, "clean retirement");
        }
        finally { DestroyWindow(window); }
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-gain491.json"), JsonUtility.ToJson(result, true));
        Debug.Log("PASS native Sound gain Unity host:" + result.compared + " values," + result.checks + " checks");
    }
}
}
