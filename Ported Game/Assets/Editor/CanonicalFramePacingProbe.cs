using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
    public static class CanonicalFramePacingProbe
    {
        [Serializable] private sealed class Sample
        {
            public string mode = "";
            public double[] gapsMs = Array.Empty<double>(), workMs = Array.Empty<double>();
            public double medianMs, minMs, maxMs, spanMeanMs, workMedianMs;
        }
        [Serializable] private sealed class Result
        {
            public string status = "RUNNING", failure = "", unityVersion = "";
            public string scope = "Actual Editor callback pacing with synthetic CNG/band/copy work only; no game/raster/native timing acceptance.";
            public int checks;
            public List<Sample> samples = new List<Sample>();
        }
        private static readonly Result result = new Result();
        private static readonly List<long> stamps = new List<long>();
        private static readonly List<double> costs = new List<double>();
        private static readonly byte[] pixels = new byte[1024 * 576 * 4], previous = new byte[1024 * 576 * 4];
        private static readonly long[] prefix = new long[1025], totals = new long[1];
        private static readonly CanonicalCaptureBandDifferences.Band[] bands = { new CanonicalCaptureBandDifferences.Band(0, 0, 1024, 576) };
        private static CanonicalProbeFramePacer pacer = new CanonicalProbeFramePacer();
        private static string output = "";
        private static bool admitted;
        private static int phase, warmup;
        private static long started, last;
        public static void Run()
        {
            try
            {
                var args = Environment.GetCommandLineArgs(); var at = Array.IndexOf(args, "-canonicalFramePacingArtifacts");
                if (at < 0 || at + 1 >= args.Length) throw new ArgumentException("Missing fresh artifact path");
                output = Path.GetFullPath(args[at + 1]);
                if (!Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any()) throw new InvalidOperationException("Existing empty owned artifact directory required");
                admitted = true; result.unityVersion = Application.unityVersion;
                if (!Application.isBatchMode || result.unityVersion != "6000.5.8f1") throw new InvalidOperationException("Pinned batch editor required");
                for (int i = 0; i < pixels.Length; i++) pixels[i] = unchecked((byte)(i * 37 + (i >> 10)));
                started = Stopwatch.GetTimestamp(); EditorApplication.update += Update;
            }
            catch (Exception error) { Finish(error); }
        }
        private static void Update()
        {
            try
            {
                if ((Stopwatch.GetTimestamp() - started) / (double)Stopwatch.Frequency > 30) throw new TimeoutException("Pacing probe deadline");
                if (warmup++ < 16) return;
                var now = Stopwatch.GetTimestamp();
                if (phase == 0)
                {
                    if (last != 0 && (now - last) * 1000.0 / Stopwatch.Frequency < 16.0) return;
                }
                else now = pacer.WaitForNext(false);
                last = now; stamps.Add(now);
                var workAt = Stopwatch.GetTimestamp(); byte[] digest = null;
                // Explicit synthetic workload, not a recovered game constant.
                for (int i = 0; i < 3; i++)
                {
                    digest = CanonicalCaptureFrameHash.ComputeSha256(pixels);
                    CanonicalCaptureBandDifferences.SumRgbAbsolute(pixels, previous, 1024, 576, bands, prefix, totals);
                }
                Buffer.BlockCopy(pixels, 0, previous, 0, pixels.Length);
                costs.Add((Stopwatch.GetTimestamp() - workAt) * 1000.0 / Stopwatch.Frequency);
                result.checks++;
                if (BitConverter.ToString(digest).Replace("-", "").ToLowerInvariant() != "9b1925d4f54529851dd23541179cf63fbd58dc81bd863ba5369aaf2f7ca940e8") throw new InvalidOperationException("Synthetic digest differs");
                if (stamps.Count < 129) return;
                var gaps = stamps.Skip(1).Select((t, i) => (t - stamps[i]) * 1000.0 / Stopwatch.Frequency).ToArray();
                var sorted = gaps.OrderBy(x => x).ToArray(); var work = costs.OrderBy(x => x).ToArray();
                result.samples.Add(new Sample { mode = phase == 0 ? "editor-minimum16ms" : "editor-deadline60hz", gapsMs = gaps, workMs = costs.ToArray(), medianMs = (sorted[63] + sorted[64]) / 2, minMs = sorted[0], maxMs = sorted[127], spanMeanMs = gaps.Average(), workMedianMs = work[64] });
                if (phase++ == 0) { stamps.Clear(); costs.Clear(); last = 0; warmup = 0; pacer = new CanonicalProbeFramePacer(); return; }
                Finish(null);
            }
            catch (Exception error) { Finish(error); }
        }
        private static void Finish(Exception error)
        {
            EditorApplication.update -= Update;
            result.status = error == null ? "PASS_MEASUREMENT_ONLY" : "FAIL"; result.failure = error?.ToString() ?? ""; var code = error == null ? 0 : 1;
            try { if (admitted) using (var f = new FileStream(Path.Combine(output, "frame-pacing.json"), FileMode.CreateNew, FileAccess.Write)) using (var w = new StreamWriter(f)) w.Write(JsonUtility.ToJson(result, true)); }
            catch (Exception writeError) { UnityEngine.Debug.LogException(writeError); code = 1; }
            finally { if (error != null) UnityEngine.Debug.LogException(error); EditorApplication.Exit(code); }
        }
    }
}
