#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// 669K development-only frame journal (opt-in --canonical-frame-journal <file>, FIELD development profile): one row per host Update with the
// interval since the previous Update's end (full Unity frame: render, GUI blit, present and this Update), the Update/VM/presentation split
// measured by Sys4CanonicalUnityView, whether the presentation gate ran, the VM's active script/stop offset, and (669L) the native raster
// calls (Sys4RasterTiming) plus the present boundary (BeforePresent: capture readback, flip, Unity upload; native Present) since the previous
// Update. Managed record work is the remainder of presentMs. A per-script summary is rewritten every 10 s and at release.
// Measurement only: no VM, input, clock or presentation effect; not native timing or frame-budget acceptance.
internal sealed class Sys4CanonicalFrameJournal : IDisposable
{
    internal const double TargetMilliseconds = 1000.0 / 60, HardMilliseconds = 33.0;
    private sealed class Phase
    {
        internal int Updates, Presented, Over16, Over33;
        internal double WallMs, VmMs, PresentMs, MaxInterval, BeforePresentMs, NativePresentMs;
        internal readonly double[] OpMs = new double[Sys4RasterTiming.Names.Length];
        internal readonly long[] OpCalls = new long[Sys4RasterTiming.Names.Length];
        internal readonly List<float> Intervals = new();      // every Update interval
        internal readonly List<float> PresentIntervals = new(); // interval between presentation-gate passes
    }
    private readonly StreamWriter rows;
    private readonly string summaryPath;
    private readonly Dictionary<string, Phase> phases = new();
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private double previousEnd = -1, previousPresent = -1, lastFlush, lastSummary;
    private bool disposed;
    private readonly long[] lastTicks = (long[])Sys4RasterTiming.Ticks.Clone(), lastCalls = (long[])Sys4RasterTiming.Calls.Clone();
    private readonly double[] opMs = new double[Sys4RasterTiming.Names.Length];
    private readonly long[] opCalls = new long[Sys4RasterTiming.Names.Length];
    private long lastBefore = Sys4RasterTiming.BeforePresentTicks, lastPresent = Sys4RasterTiming.PresentTicks;
    private readonly long[] lastPhase = (long[])Sys4RasterTiming.PhaseTicks.Clone();
    private long lastVisited = Sys4RasterTiming.RecordsVisited, lastDrawn = Sys4RasterTiming.RecordsDrawn;
    private readonly long[] lastRecord = (long[])Sys4RecordDrawTiming.Ticks.Clone(), lastRecordCalls = (long[])Sys4RecordDrawTiming.Calls.Clone();
    internal long Rows { get; private set; }

    internal Sys4CanonicalFrameJournal(string file)
    {
        rows = new StreamWriter(new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false), 1 << 16);
        summaryPath = Path.ChangeExtension(file, ".summary.txt");
        Sys4CanonicalMenuImages957.DiagnosticWorst962 = default; // the load before this journal is not part of it
        rows.WriteLine("tMs\tintervalMs\tupdateMs\tvmMs\tpresentMs\tpresented\tstatus\tscript\tname\toffset\tstopLabel\tinstructions\tuser\tbeforePresentMs\tnativePresentMs\trasterOps\trangePhases\tframeGate");
    }

    private static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

    private int lastGc0 = GC.CollectionCount(0), lastGc1 = GC.CollectionCount(1), lastGc2 = GC.CollectionCount(2); private long lastVfsRead; private int lastOggRecords; private long lastHeap = GC.GetTotalMemory(false), lastMainAllocated = GC.GetAllocatedBytesForCurrentThread();
    private long lastMenuImages962 = Sys4CanonicalMenuImages957.DiagnosticAdopted962, lastMenuTicks962 = Sys4CanonicalMenuImages957.DiagnosticTicks962;
    private long lastPasses = Sys4NativeMovieWaitManagerPass.CompletedPasses, lastPicturePasses = Sys4NativeMovieWaitManagerPass.PicturePasses;
    internal void Record(double updateMs, double vmMs, double presentMs, bool presented, string status, Sys4VmTrace trace, bool user,
        Sys4CanonicalFrameHost.GatedResult? gate = null, uint hostFlags = 0, int host635D8 = 0, int view9D73C = 0, int hostPasses = 1)
    {
        if (disposed) return;
        var now = clock.Elapsed.TotalMilliseconds;
        var interval = previousEnd < 0 ? 0 : now - previousEnd; previousEnd = now;
        var name = trace.ActiveScriptName ?? "";
        rows.Write(F(now)); rows.Write('\t'); rows.Write(F(interval)); rows.Write('\t'); rows.Write(F(updateMs)); rows.Write('\t');
        rows.Write(F(vmMs)); rows.Write('\t'); rows.Write(F(presentMs)); rows.Write('\t'); rows.Write(presented ? '1' : '0'); rows.Write('\t');
        rows.Write(status); rows.Write('\t'); rows.Write(trace.ActiveScriptId?.ToString(CultureInfo.InvariantCulture) ?? "-1"); rows.Write('\t'); rows.Write(name); rows.Write('\t');
        rows.Write(trace.StopByteOffset.ToString("X", CultureInfo.InvariantCulture)); rows.Write('\t'); rows.Write(trace.StopLabel); rows.Write('\t');
        rows.Write(trace.FrameExecutedInstructionCount.ToString(CultureInfo.InvariantCulture)); rows.Write('\t'); rows.Write(user ? '1' : '0'); rows.Write('\t');
        var before = Ms(Sys4RasterTiming.BeforePresentTicks - lastBefore); var native = Ms(Sys4RasterTiming.PresentTicks - lastPresent);
        lastBefore = Sys4RasterTiming.BeforePresentTicks; lastPresent = Sys4RasterTiming.PresentTicks;
        rows.Write(F(before)); rows.Write('\t'); rows.Write(F(native)); rows.Write('\t');
        var first = true;
        for (var n = 0; n < lastTicks.Length; n++)
        {
            var dt = Sys4RasterTiming.Ticks[n] - lastTicks[n]; var dc = Sys4RasterTiming.Calls[n] - lastCalls[n];
            lastTicks[n] = Sys4RasterTiming.Ticks[n]; lastCalls[n] = Sys4RasterTiming.Calls[n];
            opMs[n] = Ms(dt); opCalls[n] = dc;
            if (dc == 0) continue;
            if (!first) rows.Write(';');
            first = false;
            rows.Write(Sys4RasterTiming.Names[n]); rows.Write(':'); rows.Write(F(opMs[n])); rows.Write('/'); rows.Write(dc.ToString(CultureInfo.InvariantCulture));
        }
        rows.Write('\t');
        for (var n = 0; n < lastPhase.Length; n++)
        {
            var dt = Sys4RasterTiming.PhaseTicks[n] - lastPhase[n]; lastPhase[n] = Sys4RasterTiming.PhaseTicks[n];
            rows.Write(Sys4RasterTiming.PhaseNames[n]); rows.Write(':'); rows.Write(F(Ms(dt))); rows.Write(';');
        }
        rows.Write("visited:"); rows.Write((Sys4RasterTiming.RecordsVisited - lastVisited).ToString(CultureInfo.InvariantCulture));
        rows.Write(";drawn:"); rows.Write((Sys4RasterTiming.RecordsDrawn - lastDrawn).ToString(CultureInfo.InvariantCulture));
        lastVisited = Sys4RasterTiming.RecordsVisited; lastDrawn = Sys4RasterTiming.RecordsDrawn;
        // Per-record draw stages (Sys4RecordDrawTiming: dispatch = whole copied-record callback; the rest are its sections).
        for (var n = 0; n < lastRecord.Length; n++)
        {
            var dt = Sys4RecordDrawTiming.Ticks[n] - lastRecord[n]; var dc = Sys4RecordDrawTiming.Calls[n] - lastRecordCalls[n];
            lastRecord[n] = Sys4RecordDrawTiming.Ticks[n]; lastRecordCalls[n] = Sys4RecordDrawTiming.Calls[n];
            if (dc == 0) continue;
            rows.Write(";rec_"); rows.Write(Sys4RecordDrawTiming.Names[n]); rows.Write(':'); rows.Write(F(Ms(dt))); rows.Write('/'); rows.Write(dc.ToString(CultureInfo.InvariantCulture));
        }
        // 669V: frame gate inputs/result (movie new-picture/copy-interlock signals, requested/drew/dirty, host flags A5198/635D8, view 9D73C) and the
        // movie manager passes completed (and those with a new picture) since the previous Update.
        rows.Write('\t');
        if (gate.HasValue)
        {
            rows.Write("np="); rows.Write(Sys4CanonicalFrameHost.LastNewPicture ? '1' : '0'); rows.Write(";ci="); rows.Write(Sys4CanonicalFrameHost.LastCopyInterlocked ? '1' : '0');
            rows.Write(";prep="); rows.Write(gate.Value.Prepared ? '1' : '0'); rows.Write(";req="); rows.Write(gate.Value.Requested ? '1' : '0');
            rows.Write(";drew="); rows.Write(gate.Value.Drew ? '1' : '0'); rows.Write(";dirty="); rows.Write(gate.Value.Dirty ? '1' : '0');
        }
        else rows.Write("nogate");
        rows.Write(";A5198="); rows.Write(hostFlags.ToString("X", CultureInfo.InvariantCulture)); rows.Write(";635D8="); rows.Write(host635D8.ToString(CultureInfo.InvariantCulture));
        rows.Write(";9D73C="); rows.Write(view9D73C.ToString(CultureInfo.InvariantCulture));
        rows.Write(";hostPasses="); rows.Write(hostPasses.ToString(CultureInfo.InvariantCulture));
        rows.Write(";passes="); rows.Write((Sys4NativeMovieWaitManagerPass.CompletedPasses - lastPasses).ToString(CultureInfo.InvariantCulture));
        rows.Write(";picPasses="); rows.Write((Sys4NativeMovieWaitManagerPass.PicturePasses - lastPicturePasses).ToString(CultureInfo.InvariantCulture));
        // 672: managed GC collections (generations 0/1/2) and managed heap change since the previous row, to attribute gaps outside Update.
        var gc0 = GC.CollectionCount(0); var gc1 = GC.CollectionCount(1); var gc2 = GC.CollectionCount(2); var heap = GC.GetTotalMemory(false);
        rows.Write(";gc="); rows.Write((gc0 - lastGc0).ToString(CultureInfo.InvariantCulture)); rows.Write('/'); rows.Write((gc1 - lastGc1).ToString(CultureInfo.InvariantCulture));
        rows.Write('/'); rows.Write((gc2 - lastGc2).ToString(CultureInfo.InvariantCulture)); rows.Write(";heapKB="); rows.Write(((heap - lastHeap) / 1024).ToString(CultureInfo.InvariantCulture));
        lastGc0 = gc0; lastGc1 = gc1; lastGc2 = gc2; lastHeap = heap;
        // 672C: bytes allocated by the Unity main thread since the previous row (heapKB also includes worker threads and collections).
        var mainAllocated = GC.GetAllocatedBytesForCurrentThread(); rows.Write(";mainKB="); rows.Write(((mainAllocated - lastMainAllocated) / 1024).ToString(CultureInfo.InvariantCulture)); lastMainAllocated = mainAllocated;
        // 672D: VFS whole-entry reads (KB) and prepared Ogg transcripts since the previous row (worker threads included).
        var vfsRead = System.Threading.Interlocked.Read(ref Kamidori.Vfs.VfsEntry.DiagnosticBytesRead); var oggRecords = Sys4NativeOggPreparedStreams.DiagnosticRecords;
        rows.Write(";vfsKB="); rows.Write(((vfsRead - lastVfsRead) / 1024).ToString(CultureInfo.InvariantCulture)); rows.Write(";ogg="); rows.Write((oggRecords - lastOggRecords).ToString(CultureInfo.InvariantCulture));
        lastVfsRead = vfsRead; lastOggRecords = oggRecords;
        // 962: menu images adopted since the previous row: number / ms / the longest one (ms:resource:width x height).
        var menuImages = Sys4CanonicalMenuImages957.DiagnosticAdopted962; var menuTicks = Sys4CanonicalMenuImages957.DiagnosticTicks962; var worst = Sys4CanonicalMenuImages957.DiagnosticWorst962;
        if (menuImages != lastMenuImages962)
        {
            rows.Write(";menuImages="); rows.Write((menuImages - lastMenuImages962).ToString(CultureInfo.InvariantCulture)); rows.Write('/'); rows.Write(F(Ms(menuTicks - lastMenuTicks962)));
            rows.Write('/'); rows.Write(F(Ms(worst.Ticks))); rows.Write(':'); rows.Write(worst.Resource.ToString(CultureInfo.InvariantCulture)); rows.Write(':'); rows.Write(worst.Width.ToString(CultureInfo.InvariantCulture)); rows.Write('x'); rows.Write(worst.Height.ToString(CultureInfo.InvariantCulture));
        }
        lastMenuImages962 = menuImages; lastMenuTicks962 = menuTicks; Sys4CanonicalMenuImages957.DiagnosticWorst962 = default;
        lastPasses = Sys4NativeMovieWaitManagerPass.CompletedPasses; lastPicturePasses = Sys4NativeMovieWaitManagerPass.PicturePasses;
        rows.WriteLine();
        Rows++;
        if (user && interval > 0)
        {
            if (!phases.TryGetValue(name, out var p)) phases.Add(name, p = new Phase());
            p.Updates++; p.WallMs += interval; p.VmMs += vmMs; p.PresentMs += presentMs; p.BeforePresentMs += before; p.NativePresentMs += native;
            for (var n = 0; n < opMs.Length; n++) { p.OpMs[n] += opMs[n]; p.OpCalls[n] += opCalls[n]; }
            p.Intervals.Add((float)interval); p.MaxInterval = Math.Max(p.MaxInterval, interval);
            if (interval > TargetMilliseconds) p.Over16++;
            if (interval > HardMilliseconds) p.Over33++;
            if (presented)
            {
                p.Presented++;
                if (previousPresent >= 0) p.PresentIntervals.Add((float)(now - previousPresent));
            }
        }
        if (presented) previousPresent = now;
        if (now - lastFlush > 1000) { rows.Flush(); lastFlush = now; }
        if (now - lastSummary > 10000) { WriteSummary(); lastSummary = now; }
    }

    private static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    private static double Percentile(List<float> values, double q)
    {
        if (values.Count == 0) return 0;
        var sorted = values.OrderBy(v => v).ToArray();
        var rank = (int)Math.Ceiling(q * sorted.Length) - 1; // nearest-rank
        return sorted[Math.Clamp(rank, 0, sorted.Length - 1)];
    }

    internal void WriteSummary()
    {
        var b = new StringBuilder();
        b.AppendLine("scope=669K/L development frame journal, user-controlled period only (after handoff); interval = time between consecutive host Update ends; presentedFps = presentation-gate passes / wall time in that script; raster ops = native call ms/calls per Update. Not native timing acceptance.");
        b.AppendLine("script\tupdates\tpresented\twallMs\tpresentedFps\tupdateIntervalP50\tupdateIntervalP95\tupdateIntervalMax\tpresentIntervalP50\tpresentIntervalP95\tover16.67\tover33\tmeanVmMs\tmeanPresentMs\tmeanBeforePresentMs\tmeanNativePresentMs\trasterOpsMeanMsPerUpdate");
        foreach (var (name, p) in phases.OrderByDescending(x => x.Value.WallMs))
        {
            double Mean(double v) => p.Updates > 0 ? v / p.Updates : 0;
            var ops = string.Join(";", Enumerable.Range(0, p.OpMs.Length).Where(n => p.OpCalls[n] > 0).OrderByDescending(n => p.OpMs[n])
                .Select(n => Sys4RasterTiming.Names[n] + ":" + F(Mean(p.OpMs[n])) + "/" + F(Mean(p.OpCalls[n]))));
            b.AppendLine(string.Join("\t", name.Length == 0 ? "(none)" : name, p.Updates, p.Presented, F(p.WallMs), F(p.WallMs > 0 ? p.Presented * 1000.0 / p.WallMs : 0),
                F(Percentile(p.Intervals, 0.5)), F(Percentile(p.Intervals, 0.95)), F(p.MaxInterval), F(Percentile(p.PresentIntervals, 0.5)), F(Percentile(p.PresentIntervals, 0.95)),
                p.Over16, p.Over33, F(Mean(p.VmMs)), F(Mean(p.PresentMs)), F(Mean(p.BeforePresentMs)), F(Mean(p.NativePresentMs)), ops));
        }
        var transform = Sys4NativeSpriteBatchState.TransformMemo; var drawMatrix = Sys4PreparedRecordRasterHost.DrawMatrixMemo;
        b.AppendLine("exactCaches spriteTransform hits=" + transform.Hits + " misses=" + transform.Misses + " verified=" + transform.Verified
            + " drawMatrix hits=" + drawMatrix.Hits + " misses=" + drawMatrix.Misses + " verified=" + drawMatrix.Verified
            + " viewProduct hits=" + Sys4PreparedRecordRasterHost.ViewProductMemo.Hits + " misses=" + Sys4PreparedRecordRasterHost.ViewProductMemo.Misses + " verified=" + Sys4PreparedRecordRasterHost.ViewProductMemo.Verified
            + " composition hits=" + Sys4PreparedRecordMatrixHost.CacheHits + " misses=" + Sys4PreparedRecordMatrixHost.CacheMisses + " verified=" + Sys4PreparedRecordMatrixHost.CacheVerified
            + " verify=" + Sys4ExactWordMemo.Verify);
        var temp = summaryPath + ".tmp";
        File.WriteAllText(temp, b.ToString(), new UTF8Encoding(false));
        if (File.Exists(summaryPath)) File.Delete(summaryPath);
        File.Move(temp, summaryPath);
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        try { rows.Flush(); WriteSummary(); }
        finally { rows.Dispose(); }
    }
}
}
