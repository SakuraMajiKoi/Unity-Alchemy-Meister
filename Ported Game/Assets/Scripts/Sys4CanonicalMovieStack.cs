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
    internal bool RestoreFrameOnly817{get;}

    private Sys4CanonicalMovieStack(Sys4PreparedBattleMovieRuntime runtime, WorkspaceMovieJournal journal,bool restoreFrameOnly817=false) { Runtime = runtime; Journal = journal;RestoreFrameOnly817=restoreFrameOnly817; }

    // 973: the soundtrack of a movie is game audio; the hit sounds of an animated battle are in it (BTL@433A loads such a movie, 236). Its volume is the
    // native policy of Configure. Automated runs stay silent at the helper itself: the quiet mode mutes an operating system session only after that
    // session exists (Sys4CanonicalDiagnosticQuiet, every 30 frames). A host without Unity is a test and stays silent too.
    internal static bool? Silent973; // tests; null: decided by the host
    private static bool SilentHost973()
    {
        if(Silent973 is bool set)return set;
#if UNITY_5_3_OR_NEWER
        var args=Environment.GetCommandLineArgs();
        return Array.IndexOf(args,"-batchmode")>=0||Array.IndexOf(args,"--canonical-diagnostic-quiet")>=0||Array.IndexOf(args,"--canonical-title-restore836-startup-test")>=0;
#else
        return true;
#endif
    }
    private static Sys4PreparedBattleMovieRuntime Runtime973(Sys4Vm vm,IReadOnlyVfs vfs,string helperExecutable)
    {
        var runtime=new Sys4PreparedBattleMovieRuntime(vm,vfs,helperExecutable,SilentHost973(),false);
#if UNITY_5_3_OR_NEWER
        runtime.Ran973=UnityEngine.Debug.Log; // one line for each movie that runs
#endif
        return runtime;
    }

    // Fresh empty backend for a separately validated restored nonmovie frame.
    // No opening sources, fresh-root journal or modal VM attachment is granted.
    internal static Sys4CanonicalMovieStack CreateRestoreFrameOnly817(Sys4CanonicalSessionCore core,Sys4CanonicalDeviceStack device,IReadOnlyVfs vfs,Sys4CanonicalRuntimeFiles files)
    {
        if(core==null||device==null||vfs==null||files==null)throw new ArgumentNullException();
        var runtime=Runtime973(core.Vm,vfs,files.MovieHelper);runtime.ProfileNativeFrameCosts=true;
        try
        {
            runtime.EnableNativeGraphicsWait(core.Vm.TimerState.ObserveNativeManager);
            runtime.EnableCanonicalPictures(core.Registry.Surfaces,device.Writer);
            if(runtime.CurrentPlaybackCount!=0||runtime.HasPendingHostWork)throw new InvalidOperationException("Fresh restore movie backend is not empty/idle.");
            return new Sys4CanonicalMovieStack(runtime,WorkspaceMovieJournal.CreateRestoreFrameOnly817(),true);
        }
        catch(Exception setup){RetireFailedConstruction(runtime,setup);throw;}
    }

    // 963: the same backend then plays the authored 0x236 movies of ordinary play. No modal (0x20F) attachment.
    internal ISys4MovieRuntime AttachRestoredPlayback963(Sys4Vm vm,IReadOnlyVfs vfs)
    {
        if(!RestoreFrameOnly817||vm==null||vm.MovieRuntime!=null)throw new InvalidOperationException("Restored playback requires the restore movie owner of this VM.");
        return vm.MovieRuntime=Journal.RecordRestored963(vm,vfs,Runtime);
    }

    internal static Sys4CanonicalMovieStack Create(Sys4CanonicalSessionCore core, Sys4CanonicalDeviceStack device, IReadOnlyVfs vfs, string helperExecutable,
        IReadOnlyList<Sys4BattleMovieCatalog.Source> openingSources, int preparationDeadlineMilliseconds, bool profileFrameCosts, Sys4PreparedBattleMovieRuntime? started963 = null, bool wait966 = true)
    {
        if (core == null) throw new ArgumentNullException(nameof(core));
        if (device == null) throw new ArgumentNullException(nameof(device));
        var vm = core.Vm;
        // 963: a runtime whose bridges were started earlier (Start963) holds the same sources; the request below then only joins them.
        var runtime = started963 ?? Runtime973(vm, vfs, helperExecutable);
        runtime.ProfileNativeFrameCosts = profileFrameCosts;
        try
        {
            runtime.EnableNativeGraphicsWait(vm.TimerState.ObserveNativeManager);
            runtime.EnableCanonicalPictures(core.Registry.Surfaces, device.Writer);
            // 966: attaching needs untouched root owners, not finished movies. The caller then waits before the script can reach the first one.
            var prepared = runtime.PrepareSourcesAsync(openingSources);
            if (wait966 && !prepared.Wait(preparationDeadlineMilliseconds)) throw new TimeoutException("Owned opening movie preparation deadline");
            if (wait966) prepared.GetAwaiter().GetResult();
            var journal = new WorkspaceMovieJournal();
            vm.MovieRuntime = journal.RecordFreshNative(vm, vfs, runtime);
            vm.AttachNativeModalMovieRuntime((ISys4NativeDirectMovieRuntime)vm.MovieRuntime);
            return new Sys4CanonicalMovieStack(runtime, journal);
        }
        catch(Exception setup) { RetireFailedConstruction(runtime,setup);throw; }
    }

    // 963: starts the helper bridges of the opening sources while the main thread plans pictures. Worker and helper process work only: no movie is
    // loaded or run, and the VM's movie owners are bound in Create, at the same point as before. The caller retires the runtime when Create is not reached.
    internal static Sys4PreparedBattleMovieRuntime Start963(Sys4Vm vm, IReadOnlyVfs vfs, string helperExecutable, IReadOnlyList<Sys4BattleMovieCatalog.Source> sources, out System.Threading.Tasks.Task ready)
    {
        var runtime = Runtime973(vm, vfs, helperExecutable);
        ready = runtime.PrepareSourcesAsync(sources);
        return runtime;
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

    // 669I: BTL also loads movies outside the entry set: its cut-in tables (Sys4BattleMovieCatalog cut-in sites, planned at entry with the participants) and
    // the BTANINIT row BTL selects at run time (G[3B3B61]). BTANINIT's entry instruction is observed the same way as BTL's: when it starts, its row's sources are
    // admitted and awaited under the same per-source deadline, before the slot columns BTL's movie loads read are written (RowPreparations).
    internal readonly List<BattlePreparation> RowPreparations = new();
    internal void AttachBattleEntryPreparation(Sys4Vm vm, Sys4Script btl, Func<IReadOnlyList<Sys4Script>> btaninits, int perSourceDeadlineMilliseconds,
        Action<BattlePreparation>? starting = null, Action<BattlePreparation>? finished = null, Sys4Script? btaninitScript = null)
    {
        if (btl == null || btl.Instructions.Count == 0) throw new ArgumentException("BTL entry instruction required.", nameof(btl));
        var entry = btl.Instructions[0];
        var catalog = battleCatalog = new Sys4BattleMovieCatalog(btaninits(), btl); battleVm = vm;
        // Observed on the managed path (ManagedInstruction keeps the native integer kernel enabled elsewhere). BTL's entry is an integer instruction the kernel could
        // execute unobserved, so BTL runs entirely on the managed path: every execution of its entry is seen, as with the former BeforeInstruction hook.
        vm.ObserveScriptOnManagedPath(btl);
        var rowEntry = btaninitScript != null && btaninitScript.Instructions.Count > 0 ? btaninitScript.Instructions[0] : null;
        if (btaninitScript != null) vm.ObserveScriptOnManagedPath(btaninitScript);
        vm.ManagedInstruction += (_, instruction) =>
        {
            if (ReferenceEquals(instruction, entry))
            {
                // 669O: BTL entry no longer blocks on every map unit's families (a port superset: 24 sources on the generated map, a 30 s stall). Native BTL
                // loads movies only at its BTANINIT row and its two cut-in sites; those points wait for their exact sources below. Here the candidates only
                // move to the front of the background queue; music preparation (starting) is unchanged.
                var watch = Stopwatch.StartNew();
                var preparation = new BattlePreparation { EntryOffset = entry.ByteOffset, Sources = catalog.CurrentUnitSources(vm) };
                starting?.Invoke(preparation);
                Prioritize(preparation.Sources);
                foreach (var source in preparation.Sources)
                {
                    var ready = Runtime.HasPool(source) ? Runtime.SourceReady(source) : null;
                    if (ready != null && ready.IsCompleted && !ready.IsFaulted && !ready.IsCanceled) preparation.PreparedAhead++;
                }
                PumpBattleQueue();
                preparation.Milliseconds = Math.Round(watch.Elapsed.TotalMilliseconds);
                finished?.Invoke(preparation);
            }
            else if (catalog.CutInCreates.Contains(instruction))
            {
                var watch = Stopwatch.StartNew();
                var preparation = new BattlePreparation { EntryOffset = instruction.ByteOffset, Sources = catalog.CutInSourceAt(vm, instruction) };
                RowPreparations.Add(preparation);
                AwaitBattleSources(preparation, watch, perSourceDeadlineMilliseconds, null);
            }
            else if (rowEntry != null && ReferenceEquals(instruction, rowEntry))
            {
                var watch = Stopwatch.StartNew();
                var preparation = new BattlePreparation { EntryOffset = -1, Sources = catalog.CurrentRowSources(vm) };
                RowPreparations.Add(preparation);
                AwaitBattleSources(preparation, watch, perSourceDeadlineMilliseconds, null);
            }
        };
    }

    private void AwaitBattleSources(BattlePreparation preparation, Stopwatch watch, int perSourceDeadlineMilliseconds, Action<BattlePreparation>? finished)
    {
        Prioritize(preparation.Sources);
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

    // The given sources go first; queued speculative sources not needed now stay behind them.
    private void Prioritize(IReadOnlyList<Sys4BattleMovieCatalog.Source> sources)
    {
        battleQueue.RemoveAll(q => sources.Any(s => Same(s, q)));
        battleQueue.InsertRange(0, sources.Where(s => !Runtime.HasPool(s)));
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
        bool helpers = Runtime.OnlyHelpersLeft974; var task = Runtime.RetireAsync();
        if (helpers && Sys4RasterDevices971.After974(task)) return; // while another session takes over; the next retirement waits for it
        if (!task.Wait(15000)) throw new TimeoutException("Owned movie retirement deadline");
        task.GetAwaiter().GetResult();
    }
}

}
