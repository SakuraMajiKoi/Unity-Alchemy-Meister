#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof of the portable codec transport489: production-mode
// owned native x86 worker, unchanged managed Ogg init/decode/resource/quantizer.
// No scene, asset, audio device, clock adoption or production factory.
internal static class NativeOggCodecWorkerProbe
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        private readonly byte[] bytes; internal int Position, Reads, Closes;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value, int origin) { Position = origin == 0 ? value : checked(Position + value); return (uint)Position; }
        public bool Read(byte[] output, int count, out uint read) { int n = Math.Min(count, bytes.Length - Position); Buffer.BlockCopy(bytes, Position, output, 0, n); Position += n; Reads++; read = (uint)n; return true; }
        public bool Close() { Closes++; return true; }
    }
    [Serializable] private sealed class Gold { public string[] integerHashes = Array.Empty<string>(); }
    [Serializable] private sealed class Row { public int fixture, initial, decode, epoch, nativeIndex, bytes, blocks; public string integerHash = ""; }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_PORTABLE_CODEC_TRANSPORT";
        public int cases, streams, checks, totalBytes, publications;
        public string editorVersion = Application.unityVersion;
        public int hostPointerBytes = IntPtr.Size;
        public Row[] rows = Array.Empty<Row>();
        public string scope = "Unity editor Mono host to production-mode owned native x86 worker489 and pinned public codec;16 accepted475 contexts,32 S16 streams versus native473. No physical audio,refill scheduling,canonical factory,persistence,gameplay timing or C3 acceptance.";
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
        string output = Argument(args, "-codecWorkerArtifacts"), worker = Argument(args, "-codecWorker"), workerSha = Argument(args, "-codecWorkerSha");
        string dll = Argument(args, "-codecDll"), fixtures = Argument(args, "-codecFixtures");
        var gold = JsonUtility.FromJson<Gold>(File.ReadAllText(Argument(args, "-codecGold")));
        var result = new Result(); var rows = new System.Collections.Generic.List<Row>();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("Codec transport Unity contract:" + why); }
        Check(IntPtr.Size == 8 && gold.integerHashes.Length == 64, "64-bit Unity host and native473 gold");
        bool rejected = false;
        try { Sys4NativeOggCodecWorker.Start(worker, new string('0', 64), dll, 24, _ => { }).Dispose(); } catch (NotSupportedException) { rejected = true; }
        Check(rejected, "worker identity pin rejects before launch");
        for (int f = 0; f < 4; f++) foreach (int initial in new[] { 24, 53 }) foreach (int decode in new[] { 24, 53 })
        {
            string name = "owned-" + (f < 2 ? "stereo" : "silence") + "-" + (f % 2 == 0 ? 24 : 53) + ".ogg"; byte[] encoded = File.ReadAllBytes(Path.Combine(fixtures, name));
            using (var codec = Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, initial, _ => { }))
            {
                uint caller = codec.ReadWord();
                Check(caller == 0x027F, "recorded474 caller control word");
                rejected = false;
                try { codec.WriteOwnedFixture(Path.Combine(output, "forbidden.ogg")); } catch (NotSupportedException) { rejected = true; }
                Check(rejected && !File.Exists(Path.Combine(output, "forbidden.ogg")), "production worker refuses fixture writers");
                var handle = new Handle(encoded); var cursor = new Sys4NativeResourceCursor(handle, 0, () => throw new Exception("invalid close"));
                var owner = new Sys4NativeOggInitialization(codec, () => encoded.Length);
                Check(owner.Initialize(cursor) is Sys4NativeOggPcmFormat, "genuine managed initialization");
                codec.SetOwnedPrecision(decode);
                for (int epoch = 0; epoch < 2; epoch++)
                {
                    using (var pcm = new MemoryStream())
                    {
                        int blocks = 0, status;
                        while ((status = owner.DecodeNext()) != 0) { if (++blocks > 256) throw new Exception("bounded stream"); byte[] data = owner.ReadData(); Check(data.Length == owner.ReadLength(), "known written prefix"); pcm.Write(data, 0, data.Length); }
                        byte[] actual = pcm.ToArray(); string integerHash = Hash(actual);
                        int index = f * 16 + (initial == 24 ? 0 : 8) + (decode == 24 ? 0 : 4) + 2 + epoch;
                        Check(integerHash == gold.integerHashes[index], "native473 S16 context hash");
                        Check(codec.ReadWord() == caller && codec.LiveFlags == 1 && owner.Initialized26FC == 0 && owner.Eof26D0 == 1 && owner.HasPcm26D4 == 1 && cursor.Active42C == 0, "EOF fields and restored caller context");
                        rows.Add(new Row { fixture = f, initial = initial, decode = decode, epoch = epoch, nativeIndex = index, integerHash = integerHash, bytes = actual.Length, blocks = blocks });
                        result.streams++; result.totalBytes += actual.Length; result.publications += blocks;
                        if (epoch == 0) Check(owner.Rewind() != null && codec.ReadKnownPrecision() == (decode == 24 ? Sys4NativePcmPrecision.Single24 : Sys4NativePcmPrecision.Double53) && codec.LiveFlags == 63, "rewind reconstructs at current decode context");
                    }
                }
                owner.Destroy(); Check(handle.Closes == 1 && codec.LiveFlags == 0 && !cursor.HandlePresent, "managed owner cleanup");
                codec.Dispose(); Check(codec.RetiredOwnerCount == 0, "worker logical retirement");
            }
            result.cases++;
        }
        result.rows = rows.ToArray();
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-codec489.json"), JsonUtility.ToJson(result, true));
        Debug.Log("PASS portable codec transport Unity host:" + result.checks + " checks");
    }
}
}
