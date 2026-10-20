using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
    // C-020: isolate host scheduling before an expensive canonical battle replay.
    // No game input, VFS, render target, clock owner or global EditorPrefs changes.
    public static class CanonicalHostCadenceProbe
    {
        [Serializable] private sealed class Sample
        {
            public string mode = "";
            public double[] gapsMs = Array.Empty<double>();
            public double medianMs, minMs, maxMs;
        }
        [Serializable] private sealed class Result
        {
            public string status = "RUNNING", failure = "", unityVersion = "";
            public int mainThread;
            public bool batchMode;
            public double targetHz = 60;
            public string scope = "Empty editor callback versus queued callback versus real-time main-thread pacing; no canonical workload or timing acceptance.";
            public List<Sample> samples = new List<Sample>();
        }
        private static readonly List<long> stamps = new List<long>();
        private static readonly Result result = new Result();
        private static string output = "";
        private static bool artifactAdmitted;
        private static int phase, warmup;
        private static long started;

        public static void Run()
        {
            try
            {
                var args = Environment.GetCommandLineArgs();
                var at = Array.IndexOf(args, "-canonicalCadenceArtifacts");
                if (at < 0 || at + 1 >= args.Length) throw new ArgumentException("Missing fresh artifact path");
                output = Path.GetFullPath(args[at + 1]);
                if (!Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any())
                    throw new InvalidOperationException("Requires an existing empty owned artifact directory");
                artifactAdmitted = true;
                result.unityVersion = Application.unityVersion;
                result.batchMode = Application.isBatchMode;
                result.mainThread = Thread.CurrentThread.ManagedThreadId;
                if (!result.batchMode || result.unityVersion != "6000.5.8f1") throw new InvalidOperationException("Pinned batch editor required");
                started = Stopwatch.GetTimestamp();
                EditorApplication.update += Update;
            }
            catch (Exception error) { Finish(error); }
        }

        private static void Update()
        {
            try
            {
                if (Thread.CurrentThread.ManagedThreadId != result.mainThread) throw new InvalidOperationException("Main-thread ownership changed");
                CheckDeadline();
                if (warmup++ < 16) return;
                stamps.Add(Stopwatch.GetTimestamp());
                if (phase == 1) EditorApplication.QueuePlayerLoopUpdate();
                if (stamps.Count < 65) return;
                Record(phase == 0 ? "editor-update" : "editor-update-queued");
                stamps.Clear();
                warmup = 0;
                if (phase++ == 0) return;

                // Each stamp is an actual wall-clock wake. Missed deadlines are
                // skipped; no virtual time or backdated/catch-up samples exist.
                var origin = Stopwatch.GetTimestamp();
                long frame = 0;
                while (stamps.Count < 129)
                {
                    CheckDeadline();
                    var due = origin + (long)(frame * (double)Stopwatch.Frequency / result.targetHz);
                    var now = Stopwatch.GetTimestamp();
                    if (now < due) { Thread.Sleep(1); continue; }
                    stamps.Add(now);
                    frame++;
                    var next = origin + (long)(frame * (double)Stopwatch.Frequency / result.targetHz);
                    if (next <= now) frame = (long)((now - origin) * result.targetHz / Stopwatch.Frequency) + 1;
                }
                Record("main-thread-paced-60hz");
                Finish(null);
            }
            catch (Exception error) { Finish(error); }
        }

        private static void Record(string mode)
        {
            var gaps = stamps.Skip(1).Select((stamp, i) => (stamp - stamps[i]) * 1000.0 / Stopwatch.Frequency).ToArray();
            var sorted = gaps.OrderBy(value => value).ToArray();
            result.samples.Add(new Sample { mode = mode, gapsMs = gaps, medianMs = (sorted[(sorted.Length - 1) / 2] + sorted[sorted.Length / 2]) / 2, minMs = sorted[0], maxMs = sorted[sorted.Length - 1] });
        }

        private static void CheckDeadline()
        {
            if ((Stopwatch.GetTimestamp() - started) / (double)Stopwatch.Frequency > 30) throw new TimeoutException("Cadence probe deadline");
        }

        private static void Finish(Exception error)
        {
            EditorApplication.update -= Update;
            result.status = error == null ? "PASS_MEASUREMENT_ONLY" : "FAIL";
            result.failure = error?.ToString() ?? "";
            var code = error == null ? 0 : 1;
            try
            {
                if (artifactAdmitted)
                    using (var stream = new FileStream(Path.Combine(output, "cadence.json"), FileMode.CreateNew, FileAccess.Write))
                    using (var writer = new StreamWriter(stream)) writer.Write(JsonUtility.ToJson(result, true));
            }
            catch (Exception writeError) { UnityEngine.Debug.LogException(writeError); code = 1; }
            finally
            {
                if (error != null) UnityEngine.Debug.LogException(error);
                EditorApplication.Exit(code);
            }
        }
    }
}
