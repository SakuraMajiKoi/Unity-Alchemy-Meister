using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
    // Synthetic buffers only: isolate diagnostic work without replaying the game.
    public static class CanonicalCaptureCostProbe
    {
        [Serializable] private sealed class Sample
        {
            public string mode = "", implementation = "", sha256 = "";
            public double[] costsMs = Array.Empty<double>();
            public double medianMs, minMs, maxMs;
        }
        [Serializable] private sealed class Result
        {
            public string status = "RUNNING", failure = "", unityVersion = "";
            public string scope = "Synthetic 1024x576 RGBA hashing/band/copy cost only; no game, raster read, presentation, native or route acceptance.";
            public int checks;
            public List<Sample> samples = new List<Sample>();
        }
        public static void Run()
        {
            var result = new Result(); string output = ""; bool admitted = false; int code = 1;
            var started = Stopwatch.StartNew();
            try
            {
                var args = Environment.GetCommandLineArgs(); var at = Array.IndexOf(args, "-canonicalCaptureCostArtifacts");
                if (at < 0 || at + 1 >= args.Length) throw new ArgumentException("Missing fresh artifact path");
                output = Path.GetFullPath(args[at + 1]);
                if (!Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any())
                    throw new InvalidOperationException("Requires an existing empty owned artifact directory");
                admitted = true; result.unityVersion = Application.unityVersion;
                if (!Application.isBatchMode || result.unityVersion != "6000.5.8f1") throw new InvalidOperationException("Pinned batch editor required");
                var pixels = new byte[1024 * 576 * 4]; var previous = new byte[pixels.Length];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = unchecked((byte)(i * 37 + (i >> 10)));
                var expected = "9b1925d4f54529851dd23541179cf63fbd58dc81bd863ba5369aaf2f7ca940e8";
                void Check(bool ok, string name) { result.checks++; if (!ok) throw new InvalidOperationException(name); }
                void Deadline() { if (started.Elapsed.TotalSeconds > 30) throw new TimeoutException("Synthetic capture cost deadline"); }
                string Hex(byte[] b) => BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
                void MeasureHash(string mode, Func<HashAlgorithm> factory)
                {
                    using (var hash = factory())
                    {
                        Check(Hex(hash.ComputeHash(Array.Empty<byte>())) == "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", mode + " empty digest");
                        Check(Hex(hash.ComputeHash(Encoding.ASCII.GetBytes("abc"))) == "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", mode + " abc digest");
                    }
                    string digest = "", implementation = "";
                    Measure(mode, () => { using (var hash = factory()) { implementation = hash.GetType().FullName; digest = Hex(hash.ComputeHash(pixels)); } }, () =>
                    { Check(digest == expected, mode + " synthetic frame digest"); }, implementation: () => implementation, digest: () => digest);
                }
                void Measure(string mode, Action action, Action verify, Func<string> implementation = null, Func<string> digest = null)
                {
                    action(); verify(); var costs = new double[9];
                    for (int i = 0; i < costs.Length; i++) { Deadline(); var atTick = Stopwatch.GetTimestamp(); action(); costs[i] = (Stopwatch.GetTimestamp() - atTick) * 1000.0 / Stopwatch.Frequency; verify(); }
                    var sorted = costs.OrderBy(x => x).ToArray();
                    result.samples.Add(new Sample { mode = mode, costsMs = costs, medianMs = sorted[4], minMs = sorted[0], maxMs = sorted[8], implementation = implementation?.Invoke() ?? "", sha256 = digest?.Invoke() ?? "" });
                }
                MeasureHash("SHA256.Create-per-frame", () => SHA256.Create());
                MeasureHash("SHA256CryptoServiceProvider-per-frame", () => new SHA256CryptoServiceProvider());
                string cngDigest = "";
                Measure("Windows-CNG-SHA256-per-frame", () => cngDigest = Hex(CanonicalCaptureFrameHash.ComputeSha256(pixels)),
                    () => Check(cngDigest == expected, "CNG synthetic frame digest"), implementation: () => "bcrypt.dll BCryptHash/SHA256", digest: () => cngDigest);
                Check(Hex(CanonicalCaptureFrameHash.ComputeSha256(Array.Empty<byte>())) == "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", "CNG empty digest");
                Check(Hex(CanonicalCaptureFrameHash.ComputeSha256(Encoding.ASCII.GetBytes("abc"))) == "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", "CNG abc digest");
                var bands = new[] { new CanonicalCaptureBandDifferences.Band(0, 0, 1024, 576), new CanonicalCaptureBandDifferences.Band(0, 0, 512, 480), new CanonicalCaptureBandDifferences.Band(512, 0, 1024, 480), new CanonicalCaptureBandDifferences.Band(0, 443, 1024, 576), new CanonicalCaptureBandDifferences.Band(364, 380, 620, 443), new CanonicalCaptureBandDifferences.Band(130, 505, 460, 560), new CanonicalCaptureBandDifferences.Band(565, 505, 895, 560), new CanonicalCaptureBandDifferences.Band(344, 96, 472, 264), new CanonicalCaptureBandDifferences.Band(540, 96, 680, 264) };
                var prefix = new long[1025]; var totals = new long[bands.Length];
                Measure("RGB-row-prefix-changed-frame", () => CanonicalCaptureBandDifferences.SumRgbAbsolute(pixels, previous, 1024, 576, bands, prefix, totals), () => Check(totals[0] == 225607680L, "whole RGB total"));
                Measure("buffer-copy-forward", () => Buffer.BlockCopy(pixels, 0, previous, 0, pixels.Length), () => Check(previous.SequenceEqual(pixels), "full copy equality"));
                using (var hash = SHA256.Create()) Check(Hex(hash.ComputeHash(pixels)) == expected, "synthetic input unchanged");
                result.status = "PASS_MEASUREMENT_ONLY"; code = 0;
            }
            catch (Exception error) { result.status = "FAIL"; result.failure = error.ToString(); UnityEngine.Debug.LogException(error); }
            finally
            {
                try
                {
                    if (admitted) using (var stream = new FileStream(Path.Combine(output, "capture-cost.json"), FileMode.CreateNew, FileAccess.Write))
                    using (var writer = new StreamWriter(stream)) writer.Write(JsonUtility.ToJson(result, true));
                }
                catch (Exception error) { UnityEngine.Debug.LogException(error); code = 1; }
                finally { EditorApplication.Exit(code); }
            }
        }
    }
}
