#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 3 (Doc/ProductionActivationInventory.md step 8): the canonical movie owner on top of the device stack.
// Order proven by the canonical route: prepared movie runtime (helper executable injected) -> native graphics wait on the VM manager clock ->
// canonical pictures through the device stack's private writer -> opening source preparation (bounded) -> fresh native recording journal ->
// VM movie runtime + native modal attach. Battle-entry preparation (528) and the blocked-host-pass rule are the host policies GameSession shares.
internal sealed class Sys4CanonicalMovieStack : IDisposable
{
    internal sealed class ConstructionCleanupFailure : AggregateException
    {
        internal Sys4PreparedBattleMovieRuntime PartialRuntime {get;}
        internal ConstructionCleanupFailure(Sys4PreparedBattleMovieRuntime runtime,Exception setup,Exception cleanup)
            :base("Movie construction and retirement both failed.",setup,cleanup) { PartialRuntime=runtime; }
    }
    private static readonly List<Sys4PreparedBattleMovieRuntime> failedConstructionRetirements=new();
    internal Sys4PreparedBattleMovieRuntime Runtime { get; }
    internal WorkspaceMovieJournal Journal { get; }

    private Sys4CanonicalMovieStack(Sys4PreparedBattleMovieRuntime runtime, WorkspaceMovieJournal journal) { Runtime = runtime; Journal = journal; }

    internal static Sys4CanonicalMovieStack Create(Sys4CanonicalSessionCore core, Sys4CanonicalDeviceStack device, IReadOnlyVfs vfs, string helperExecutable,
        IReadOnlyList<Sys4BattleMovieCatalog.Source> openingSources, int preparationDeadlineMilliseconds, bool profileFrameCosts)
    {
        if (core == null) throw new ArgumentNullException(nameof(core));
        if (device == null) throw new ArgumentNullException(nameof(device));
        var vm = core.Vm;
        var runtime = new Sys4PreparedBattleMovieRuntime(vm, vfs, helperExecutable, true, false) { ProfileNativeFrameCosts = profileFrameCosts };
        try
        {
            runtime.EnableNativeGraphicsWait(vm.TimerState.ObserveNativeManager);
            runtime.EnableCanonicalPictures(core.Registry.Surfaces, device.Writer);
            var prepared = runtime.PrepareSourcesAsync(openingSources);
            if (!prepared.Wait(preparationDeadlineMilliseconds)) throw new TimeoutException("Owned opening movie preparation deadline");
            prepared.GetAwaiter().GetResult();
            var journal = new WorkspaceMovieJournal();
            vm.MovieRuntime = journal.RecordFreshNative(vm, vfs, runtime);
            vm.AttachNativeModalMovieRuntime((ISys4NativeDirectMovieRuntime)vm.MovieRuntime);
            return new Sys4CanonicalMovieStack(runtime, journal);
        }
        catch(Exception setup) { RetireFailedConstruction(runtime,setup);throw; }
    }

    // The injected completion is a focused failure-contract seam; ordinary
    // callers retire the actual runtime. Never release a failed runtime's device.
    internal static void RetireFailedConstruction(Sys4PreparedBattleMovieRuntime runtime,Exception setup,Func<System.Threading.Tasks.Task>? retire=null)
    {
        try
        {
            var completion=retire==null?runtime.RetireAsync():retire();
            if(!completion.Wait(15000))throw new TimeoutException("Owned movie retirement deadline");
            completion.GetAwaiter().GetResult();
        }
        catch(Exception cleanup)
        {
            failedConstructionRetirements.Add(runtime);
            throw new ConstructionCleanupFailure(runtime,setup,cleanup);
        }
    }

    // One battle-entry preparation: the BTANINIT current-unit sources, each with the wall time the entry waited for it (0 when prepared ahead), or the failure that
    // stopped it.
    internal sealed class BattlePreparation
    {
        internal int EntryOffset;
        internal IReadOnlyList<Sys4BattleMovieCatalog.Source> Sources = Array.Empty<Sys4BattleMovieCatalog.Source>();
        internal readonly List<(Sys4BattleMovieCatalog.Source Source, double Milliseconds, string? Error)> PerSource = new();
        internal double Milliseconds;
        internal int PreparedAhead; // sources already complete when BTL's entry instruction executed (541)
    }

    // 528 battle movies (BTL 0x1F8@0x10CB8 creates local B, 0x236@0x10D24 loads 0x3B6E2B[...] into it): before BTL's entry instruction executes, the host
    // prepares the current units' BTANINIT movie families (Sys4BattleMovieCatalog.CurrentUnitSources). A source failing its deadline fails closed.
    // 541: sources prepare in a bounded queue (BattlePreparationConcurrency sources, two leases each, in flight; 528 Explore4: 16 bridges at once missed the
    // 10 s first-frame deadline). The wait is mostly the helper's graph pause completing (about 2 s on four of the eight first-battle sources), not CPU.
    // Speculative start: ObserveBattleCandidates (host, once per pass outside BTL) reads the same globals CALCDMG writes for the forecast and queues their
    // sources ahead of the battle. Host cache only: no VM, script, clock or native-visible state changes; BTL entry still computes its own source set,
    // adopts the prepared ones and waits for the rest exactly as before.
    internal const int BattlePreparationConcurrency = 3;
    private Sys4BattleMovieCatalog? battleCatalog;
    private Sys4Vm? battleVm;
    private readonly List<Sys4BattleMovieCatalog.Source> battleQueue = new();
    private readonly List<(Sys4BattleMovieCatalog.Source Source, System.Threading.Tasks.Task Ready, long StartedAt)> battleInFlight = new();
    private long candidateSignature;
    internal int SpeculativeQueued { get; private set; }
    internal int SpeculativeSets { get; private set; }
    internal string FirstSpeculativeSet { get; private set; } = "";

    internal void AttachBattleEntryPreparation(Sys4Vm vm, Sys4Script btl, Func<Sys4Script> btaninit, int perSourceDeadlineMilliseconds,
        Action<BattlePreparation>? starting = null, Action<BattlePreparation>? finished = null)
    {
        if (btl == null || btl.Instructions.Count == 0) throw new ArgumentException("BTL entry instruction required.", nameof(btl));
        var entry = btl.Instructions[0];
        var catalog = battleCatalog = new Sys4BattleMovieCatalog(btaninit()); battleVm = vm;
        // Observed on the managed path (ManagedInstruction keeps the native integer kernel enabled elsewhere). BTL's entry is an integer instruction the kernel could
        // execute unobserved, so BTL runs entirely on the managed path: every execution of its entry is seen, as with the former BeforeInstruction hook.
        vm.ObserveScriptOnManagedPath(btl);
        vm.ManagedInstruction += (_, instruction) =>
        {
            if (!ReferenceEquals(instruction, entry)) return;
            var watch = Stopwatch.StartNew();
            var preparation = new BattlePreparation { EntryOffset = entry.ByteOffset, Sources = catalog.CurrentUnitSources(vm) };
            starting?.Invoke(preparation);
            // The battle's own sources go first; queued speculative sources not needed now stay behind them.
            battleQueue.RemoveAll(q => preparation.Sources.Any(s => Same(s, q)));
            battleQueue.InsertRange(0, preparation.Sources.Where(s => !Runtime.HasPool(s)));
            var pending = new List<Sys4BattleMovieCatalog.Source>();
            foreach (var source in preparation.Sources)
            {
                var ready = Runtime.HasPool(source) ? Runtime.SourceReady(source) : null;
                if (ready != null && ready.IsCompleted && !ready.IsFaulted && !ready.IsCanceled) { preparation.PreparedAhead++; preparation.PerSource.Add((source, 0, null)); }
                else pending.Add(source);
            }
            try
            {
                while (pending.Count > 0)
                {
                    PumpBattleQueue();
                    var waits = battleInFlight.Where(f => pending.Any(s => Same(s, f.Source))).ToList();
                    foreach (var source in pending.Where(s => Runtime.HasPool(s) && !battleInFlight.Any(f => Same(f.Source, s))).ToList())
                        waits.Add((source, Runtime.SourceReady(source), Stopwatch.GetTimestamp())); // pooled earlier, completed or failed since
                    if (waits.Count == 0) throw new InvalidOperationException("BTL movie source neither prepared nor queued.");
                    var oldest = waits.Min(w => w.StartedAt);
                    var left = perSourceDeadlineMilliseconds - (Stopwatch.GetTimestamp() - oldest) * 1000.0 / Stopwatch.Frequency;
                    if (left <= 0 || System.Threading.Tasks.Task.WaitAny(waits.Select(w => w.Ready).ToArray(), (int)Math.Ceiling(left)) < 0)
                        throw new TimeoutException("BTL movie preparation deadline");
                    foreach (var done in waits.Where(w => w.Ready.IsCompleted).ToList())
                    {
                        done.Ready.GetAwaiter().GetResult();
                        foreach (var s in pending.Where(s => Same(s, done.Source)).ToList()) { pending.Remove(s); preparation.PerSource.Add((s, Math.Round(watch.Elapsed.TotalMilliseconds), null)); }
                    }
                }
            }
            catch (Exception e)
            {
                foreach (var s in pending) preparation.PerSource.Add((s, Math.Round(watch.Elapsed.TotalMilliseconds), e.GetBaseException().Message));
                preparation.Milliseconds = Math.Round(watch.Elapsed.TotalMilliseconds); finished?.Invoke(preparation); throw;
            }
            preparation.Milliseconds = Math.Round(watch.Elapsed.TotalMilliseconds);
            finished?.Invoke(preparation);
        };
    }

    // Host, once per pass outside BTL: queue the current-unit sources as soon as their set is non-empty or changes, and keep the bounded queue moving.
    // Reads globals only.
    internal void ObserveBattleCandidates()
    {
        if (battleCatalog == null || battleVm == null) return;
        var sources = battleCatalog.CurrentUnitSources(battleVm);
        long signature = 17;
        foreach (var s in sources) signature = unchecked(signature * 31 + s.ResourceId * 1009L + s.Width * 7L + s.Height);
        if (sources.Count > 0 && signature != candidateSignature)
        {
            candidateSignature = signature; SpeculativeSets++;
            if (FirstSpeculativeSet.Length == 0) FirstSpeculativeSet = string.Join(",", sources.Select(s => s.ResourceId));
            foreach (var s in sources) if (!Runtime.HasPool(s) && !battleQueue.Any(q => Same(q, s))) { battleQueue.Add(s); SpeculativeQueued++; }
        }
        PumpBattleQueue();
    }

    private void PumpBattleQueue()
    {
        battleInFlight.RemoveAll(f => f.Ready.IsCompleted);
        while (battleInFlight.Count < BattlePreparationConcurrency && battleQueue.Count > 0)
        {
            var source = battleQueue[0]; battleQueue.RemoveAt(0);
            if (!Runtime.HasPool(source)) _ = Runtime.PrepareSourcesAsync(new[] { source });
            var ready = Runtime.SourceReady(source);
            if (!ready.IsCompleted) battleInFlight.Add((source, ready, Stopwatch.GetTimestamp()));
        }
    }

    private static bool Same(Sys4BattleMovieCatalog.Source a, Sys4BattleMovieCatalog.Source b) => a.ResourceId == b.ResourceId && a.Width == b.Width && a.Height == b.Height;

    // A pass that stopped on outstanding movie host work with no instruction executed (e.g. a 0x236 Run awaiting the helper's acknowledgment). Native Run blocks
    // the host before its next script/frame pass, so a host presents no frame, does not advance its clock and does not count the pass; it waits and passes again.
    internal static bool IsBlockedHostPass(Sys4VmTrace trace) => trace.StopLabel == "movie-host-work" && trace.FrameExecutedInstructionCount == 0;

    // Owned retirement (RetireAsync, bounded): retires every prepared bridge and helper process this stack started.
    public void Dispose()
    {
        var task = Runtime.RetireAsync();
        if (!task.Wait(15000)) throw new TimeoutException("Owned movie retirement deadline");
        task.GetAwaiter().GetResult();
    }
}

}
