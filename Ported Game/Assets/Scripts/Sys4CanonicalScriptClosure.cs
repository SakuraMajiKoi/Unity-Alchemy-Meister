#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 5 (Doc/ProductionActivationInventory.md step 6): the first-battle script closure, in the canonical route's order:
// cached external resolver -> reached root INITCONFIG call (SYSTEM4 call-script @0x684) -> authored preloads (0x06) under the script-load guard ->
// literal SYSTEM4 calls up to the INIT2 call (@0x92C) and the INIT2 literal call closure -> LOGO/OP/INIT/TITLE -> GAMESTART and FIELD (SYSTEM4 @0x1C08)
// closure to a fixpoint over literal calls, authored global/local call tables and SYSTEM4's dynamic call globals -> boundary resolver (prepared scripts, else the
// injected scenario-load boundary, else fail closed). Unparsable closure members (opcode census gaps) stay unprepared and fail closed if reached.
// The constructor random source of the script-load guard is an injected seam.
internal static class Sys4CanonicalScriptClosure
{
    internal const int InitConfigCallOffset = 0x684, Init2CallOffset = 0x92C, FieldCallOffset = 0x1C08, TitleConfigCallOffset = 0xF7C;
    internal const int RootTitleCallOffset820 = 2632; // same effective SYSTEM4 call used by BootstrapInputs

    internal sealed class Options
    {
        internal bool PrepareScriptSlots, PrepareBackground, FollowInit2, PrepareSharedCanvas, PrepareOpening, FollowOp, FollowTitle, PrepareTitleImages, FollowConfig;
        internal int OpResource, InitResource, TitleResource;
        // 665 (opt-in, FIELD development debug entry): the authored TITLE debug-branch script (DEBUGMAP17742/DEBUGMAP2 17745) seeds its literal closure.
        internal int DebugFieldScript;
        internal bool PrepareTownTransition;
        internal bool PrepareMapTransition;
        internal bool PrepareRoomOverview689;
    internal bool PrepareWorkshopTransition;
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;
        internal Sys4CanonicalScriptIdentityCatalog? ScriptIdentities;
        internal Action<int>? ScriptAdmission;
        internal Func<int,bool>? ColdScriptAllowed;
        // Optional immutable preparation owner; normal startup keeps ReadInput.
        internal Func<int,Sys4ResolvedScript>? ReadScript820;
    }

    // 668: a literal resource operand: a base SYS4INI ordinal or a namespaced append ID (resolver 0044EAB0: top byte = mounted namespace 1..127,
    // low 24 bits = local entry). Callers still resolve it; an unmounted namespace never resolves and stays unprepared/fail closed.
    internal static bool LiteralResource(uint v) => v is > 0 and < 0x10000 || (v >> 24) is >= 1 and < 128 && (v & 0xFFFFFFu) < 0x10000;

    // 668: a namespaced resource whose append is not mounted. The closure holds `ns<<24` ($n$AUTORUN, queued by INIT2's 0x143) exactly when
    // namespace ns is mounted, so planners prepare mounted append resources and keep reporting the rest as append-unprepared.
    internal static bool AppendUnmounted(int id, IReadOnlyDictionary<int, Sys4ResolvedScript> scripts)
    { var ns = (int)(unchecked((uint)id) >> 24); return ns != 0 && !scripts.ContainsKey(ns << 24); }

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical script closure: " + why); }

    // Optional diagnostic observer sees the exact buffer just parsed, not a later VFS re-read.
    // It is absent from normal hosts; observers must treat the buffer as read-only.
    internal static Sys4ResolvedScript ReadInput(int id, IReadOnlyVfs vfs, Action<int,VfsEntry,byte[],Sys4Script>? observed = null,Sys4CanonicalScriptIdentityCatalog? identities=null)
    {
        var entry = vfs.ResolveNumeric(id); var bytes = entry.ReadAllBytes();
        var script = Sys4ScriptSources953.Parse(id, entry.LogicalId, bytes);identities?.Record(script,id,entry,bytes); observed?.Invoke(id, entry, bytes, script);
        return new Sys4ResolvedScript(id, entry.LogicalId, script);
    }

    // The literal call-script resource authored at a SYSTEM4 byte offset.
    internal static int LiteralCall(Sys4Script system4, int byteOffset)
    {
        var call = system4.Instructions.Single(i => i.ByteOffset == byteOffset);
        Require(call.Opcode == 3 && call.ArgumentCount == 1 && call.Argument(0).Type == 0, "SYSTEM4 call-script @0x" + byteOffset.ToString("X") + " has a literal resource");
        return unchecked((int)call.Argument(0).RawValue);
    }

    internal static void Prepare(Sys4Vm vm, IReadOnlyVfs vfs, Sys4Script system4, Dictionary<int, Sys4ResolvedScript> scripts, SortedSet<int> unparsable, SortedSet<int> localTableTargets,
        Sys4NativeConstructorRandom? constructorRandom, Func<int, Sys4ResolvedScript?> scenarioBoundary, Options o)
    {
        var rest = First966(vm, vfs, system4, scripts, constructorRandom, o); if (rest == null) return;
        rest.Read(vm.ExternalScriptResolver!, scripts, unparsable, localTableTargets);
        if (o.ReadScript820 != null) Sys4LoadSources972.Remember(scripts.Keys); // 972: what the next load reads ahead
        Finish966(vm, scripts, scenarioBoundary, o);
    }
    // 966: everything up to LOGO, the scripts that run before and during the disclaimer. They are the first of the closure in its order.
    internal static Rest966? First966(Sys4Vm vm, IReadOnlyVfs vfs, Sys4Script system4, Dictionary<int, Sys4ResolvedScript> scripts, Sys4NativeConstructorRandom? constructorRandom, Options o)
    {
        vm.ExternalScriptResolver = id =>
        {
            o.ScriptAdmission?.Invoke(id);
            if (scripts.TryGetValue(id, out var cached)) return cached;
            var resolved = o.ReadScript820!=null?o.ReadScript820(id):ReadInput(id, vfs, o.ScriptParsed,o.ScriptIdentities);
            Require(resolved.NumericId==id,"prepared source retains requested resource identity");
            scripts.Add(id, resolved); return resolved;
        };
        vm.ExternalScriptResolver(LiteralCall(system4, InitConfigCallOffset)); // reached root call-script: cold immutable preparation
        // 668: INIT2's 0x143 queues `ns<<24` for every mounted append namespace (the VFS mount table); none mounted queues nothing.
        var appendMounts = (vfs as IReadOnlyVfsAppendMounts)?.MountedAppendNamespaces ?? Array.Empty<int>();
        vm.NativeMountedAppendNamespaces = () => appendMounts;
        if (o.PrepareScriptSlots)
        {
            Require(o.PrepareBackground, "preloaded scripts require preceding native background owner");
            Require(constructorRandom != null, "script preloads require an explicit constructor random source");
            vm.AttachNativeScriptPreloader(new Sys4NativeScriptLoadGuard(constructorRandom!.Value, Sys4NativeScriptLoadGuard.ReadOwnDebuggerPresence));
            foreach (var item in system4.Instructions.Where(i => i.Opcode == 6))
            {
                Require(item.ArgumentCount == 2 && item.Arguments.All(a => a.Type == 0), "effective literal preload resource/context operands");
                vm.PrepareNativeScriptPreload(unchecked((int)item.Argument(1).RawValue), vm.ExternalScriptResolver(unchecked((int)item.Argument(0).RawValue)));
            }
        }
        if (!o.FollowInit2) return null;
        Require(o.PrepareSharedCanvas, "INIT2 frontier requires authored shared canvas");
        foreach (var call in system4.Instructions.Where(i => i.ByteOffset <= Init2CallOffset && i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 0)) vm.ExternalScriptResolver(unchecked((int)call.Argument(0).RawValue));
        var pending = new Queue<int>(); var seen = new HashSet<int>(); pending.Enqueue(LiteralCall(system4, Init2CallOffset));
        foreach (var ns in appendMounts) pending.Enqueue(ns << 24); // $n$AUTORUN (local entry 0) and its literal children
        while (pending.Count != 0)
        {
            var scriptResource = pending.Dequeue(); if (!seen.Add(scriptResource)) continue;
            if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(scriptResource))continue;
            var resolved = vm.ExternalScriptResolver(scriptResource);
            foreach (var call in Sys4ScriptSources953.Calls(resolved.Script).LiteralCalls) pending.Enqueue(call);
        }
        if (o.PrepareOpening) vm.ExternalScriptResolver(Sys4CanonicalColdResources.LogoResource);
        return new Rest966(vfs, system4, o, pending, seen);
    }
    // While the rest is missing only the first scripts resolve; another one is refused, never read here.
    internal static void FirstOnly966(Sys4Vm vm, Dictionary<int, Sys4ResolvedScript> scripts, Options o) => vm.ExternalScriptResolver = id =>
    {
        o.ScriptAdmission?.Invoke(id);
        return scripts.TryGetValue(id, out var cached) ? cached : throw new NotSupportedException("Script " + id + " was called before the rest of the start was prepared");
    };
    // 966: the rest of the closure, read by a helper into lists of its own. The owner thread then adds the scripts in the same order and tells the
    // observers. The helper sees the immutable game files, the parsed scripts and the constant admission tables only.
    internal sealed class Ahead966
    {
        private readonly List<(int Id, Sys4CanonicalBootstrapInputs.Identity? Identity, VfsEntry Entry, byte[] Bytes, Sys4ResolvedScript Script)> read = new();
        private readonly SortedSet<int> refused = new(), tables = new(); private readonly Options o;
        internal System.Threading.Tasks.Task Work { get; }
        private volatile bool stopped;
        internal void Stop() => stopped = true; // closed during the start: no further script is read; the lists are never adopted
        internal Ahead966(Rest966 rest, IReadOnlyDictionary<int, Sys4ResolvedScript> first)
        {
            o = rest.O; var vfs = rest.Vfs; Require(o.ReadScript820 == null, "a helper reads the ordinary sources only");
            var known = new Dictionary<int, Sys4ResolvedScript>(); foreach (var p in first) known.Add(p.Key, p.Value);
            Work = System.Threading.Tasks.Task.Run(() => rest.Read(id =>
            {
                if (stopped) throw new OperationCanceledException("The start was closed");
                o.ScriptAdmission?.Invoke(id);
                if (known.TryGetValue(id, out var cached)) return cached;
                var entry = vfs.ResolveNumeric(id); var bytes = entry.ReadAllBytes(); var made = new Sys4ResolvedScript(id, entry.LogicalId, Sys4ScriptSources953.Parse(id, entry.LogicalId, bytes));
                read.Add((id, o.ScriptIdentities == null ? null : new Sys4CanonicalBootstrapInputs.Identity(entry, bytes), entry, bytes, made)); known.Add(id, made); return made;
            }, known, refused, tables));
        }
        // Owner thread, after Work has ended. The helper's failure is reported here.
        internal IEnumerable<int> Adopt(Dictionary<int, Sys4ResolvedScript> scripts, SortedSet<int> unparsable, SortedSet<int> localTableTargets)
        {
            if (!Work.IsCompleted) throw new TimeoutException("Script preparation deadline");
            Work.GetAwaiter().GetResult(); var n = 0;
            foreach (var r in read)
            {
                if (r.Identity != null) o.ScriptIdentities!.Record(r.Script.Script, r.Id, r.Identity);
                o.ScriptParsed?.Invoke(r.Id, r.Entry, r.Bytes, r.Script.Script);
                scripts.Add(r.Id, r.Script); if (++n % 64 == 0) yield return n;
            }
            unparsable.UnionWith(refused); localTableTargets.UnionWith(tables);
        }
    }
    // 972: the cells of [base,base+4096) of all bases, as sorted intervals. A base whose end exceeds the address range holds no cell, as in the plain comparison.
    internal readonly struct CallTables972
    {
        private readonly uint[] starts, ends;
        internal CallTables972(IEnumerable<uint> bases)
        {
            var from = new List<uint>(); var to = new List<uint>();
            foreach (var b in bases.OrderBy(b => b))
            {
                var end = unchecked(b + 4096); if (end < b) continue;
                if (to.Count != 0 && b <= to[to.Count - 1]) to[to.Count - 1] = end; else { from.Add(b); to.Add(end); }
            }
            starts = from.ToArray(); ends = to.ToArray();
        }
        internal bool Holds(uint cell)
        {
            int low = 0, high = starts.Length; while (low < high) { var middle = (low + high) >> 1; if (starts[middle] <= cell) low = middle + 1; else high = middle; }
            return low != 0 && cell < ends[low - 1];
        }
    }
    internal sealed class Rest966
    {
    internal readonly IReadOnlyVfs Vfs; internal readonly Options O; private readonly Sys4Script system4; private readonly Queue<int> pending; private readonly HashSet<int> seen;
    internal Rest966(IReadOnlyVfs vfs, Sys4Script system4, Options o, Queue<int> pending, HashSet<int> seen) { Vfs = vfs; this.system4 = system4; O = o; this.pending = pending; this.seen = seen; }
    // Once, by one thread: resolve reads a script and adds it to scripts.
    internal void Read(Func<int, Sys4ResolvedScript> resolve, IReadOnlyDictionary<int, Sys4ResolvedScript> scripts, SortedSet<int> unparsable, SortedSet<int> localTableTargets)
    {
        var o = O; var vfs = Vfs;
        if (o.FollowOp) resolve(o.OpResource);
        if (o.FollowTitle) { resolve(o.InitResource); resolve(o.TitleResource); }
        // TITLE item0 call-script GAMESTART: cold immutable preparation of its literal call closure; dynamic targets stay unprepared.
        // CALCCC 0x1A4 call-script local-ptr1 dispatches the authored global table 3D4260..3D427F (32 entries; INIT2 writes 3D4260=17699 CCINIT);
        // its literal table writes in prepared scripts join the cold closure. Entries outside the effective VFS stay unprepared (fail closed).
        if (o.PrepareTitleImages)
        {
            pending.Enqueue(Sys4CanonicalColdResources.GameStartResource);
            if(o.PrepareRoomOverview689)pending.Enqueue(Sys4CanonicalRoomPreparation689.Resource(resolve(o.TitleResource).Script,vfs));
            //Native skip cancellation dispatches the catalogue CALLBACK_SETTING
            //owner (17625), outside authored call-script edges; prepare it cold.
            Require(vfs.ResolveNumeric(17625).LogicalId=="CALLBACK_SETTING.BIN","native settings callback catalogue identity");
            pending.Enqueue(17625);
            // SYSTEM4 0x1C08 (global0 mode4 after SC0000) authors a literal call-script FIELD.BIN: only that reached site seeds the closure.
            var fieldResource = LiteralCall(system4, FieldCallOffset);
            Require(vfs.ResolveNumeric(fieldResource).LogicalId == "FIELD.BIN", "SYSTEM4 0x1C08 literal call-script FIELD.BIN");
            pending.Enqueue(fieldResource);
            // 544 (opt-in): TITLE item3 (named branch 3, label_3C5) authors a literal call-script CONFIG.BIN at 0xF7C; its literal closure (CONFIG1..5, CHECKCONFIG,
            // INITCONFIG/2, DRAW*, READICON, SELFONT) joins the cold closure. TITLE's other menu entries (SAVE, ROOM: protected collection) stay unprepared/fail closed.
            if (o.FollowConfig)
            {
                var configResource = LiteralCall(resolve(o.TitleResource).Script, TitleConfigCallOffset);
                Require(vfs.ResolveNumeric(configResource).LogicalId == "CONFIG.BIN", "TITLE 0xF7C literal call-script CONFIG.BIN");
                pending.Enqueue(configResource);
            }
            if (o.DebugFieldScript != 0)
            {
                Require(o.DebugFieldScript is 17741 or 17742 or 17745 && vfs.ResolveNumeric(o.DebugFieldScript).LogicalId is "DEBUGAM.BIN" or "DEBUGMAP.BIN" or "DEBUGMAP2.BIN", "debug script is DEBUGAM/DEBUGMAP/DEBUGMAP2");
                pending.Enqueue(o.DebugFieldScript);
            }
                //708: reachable menu preparation is independent of the entry
                //recipe. Every root is still derived from authored calls and
                //passes the unchanged cold/source admission below.
                if(o.PrepareTownTransition)
                {
                    //707: these menus are reachable from every prepared Town,
                    //including Workshop return; launcher labels are not owners.
                    pending.Enqueue(Sys4CanonicalTownTransition673.TownResource(system4,vfs));
                    pending.Enqueue(Sys4CanonicalMapPreparation681.Resource(system4,vfs));
                    pending.Enqueue(Sys4CanonicalShopPreparation682.Resource(vfs));
                    pending.Enqueue(Sys4CanonicalArenaPreparation683.Resource(system4,vfs));
                    pending.Enqueue(Sys4CanonicalWorkshopPreparation674.StudioResource(system4,vfs));
                }
                if(o.PrepareMapTransition)Require(o.PrepareTownTransition,"Map Mode preparation requires town preparation");
                if(o.PrepareWorkshopTransition)
                {
                    Require(o.PrepareTownTransition,"Workshop Mode preparation requires town preparation");
                    pending.Enqueue(Sys4CanonicalWorkshopPreparation674.StudioResource(system4,vfs));
                }
            var scriptNames = new Dictionary<int, bool>(); // one resolution per resource and closure; exceptions are not kept
            bool ScriptName(int id) { if (!scriptNames.TryGetValue(id, out var known)) scriptNames.Add(id, known = ResolveScriptName(id)); return known; }
            bool ResolveScriptName(int id) { if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(id))return false;try { return vfs.ResolveNumeric(id).LogicalId.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase); } catch (Exception e) when (e is System.IO.IOException or System.IO.InvalidDataException) { return false; } }
            while (pending.Count != 0)
            {
                while (pending.Count != 0)
                {
                    var scriptResource = pending.Dequeue(); if (!seen.Add(scriptResource)) continue;
                    if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(scriptResource))continue;
                    Sys4ResolvedScript resolvedClosure; try { resolvedClosure = resolve(scriptResource); } catch (Sys4FormatException) { unparsable.Add(scriptResource); continue; }
                    foreach (var call in Sys4ScriptSources953.Calls(resolvedClosure.Script).LiteralCalls) pending.Enqueue(call);
                }
                // SYSTEM4 call-script global-int[g] (0x13E0 global4F6) joins with SYSTEM4's own literal writes (0xC14 writes 109 on the New Game path).
                // TITLE's alternate 4F6 writes belong to other menu entries (incl. protected collection paths) and stay unprepared/fail closed.
                var dynamicGlobals = system4.Instructions.Where(i => i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 3).Select(i => i.Argument(0).RawValue).ToHashSet();
                // Authored call tables: a 0x61/0x12C (1-D/2-D) index-int-pointer whose register feeds an opcode-3 call within the next three instructions names a global table base;
                // literal 0x55 writes of .BIN resource ids into [base,base+4096) in prepared scripts join the closure (parse-only), to a fixpoint (CALCCC 3D4260, FIELD 3D4180, ...).
                var callTables = new HashSet<uint>(); foreach (var r in scripts.Values) callTables.UnionWith(Sys4ScriptSources953.Calls(r.Script).GlobalTables);
                var tables = new CallTables972(callTables); bool CallTable(uint cell) => cell is >= 0x3D4260 and < 0x3D4280 || tables.Holds(cell);
                // Local call tables (e.g. MVRTN 0x61 ptr0=local7[local2] -> call-script ptr0): literal .BIN writes into the same script's local range [base,base+256).
                foreach (var r in scripts.Values)
                {
                    var calls = Sys4ScriptSources953.Calls(r.Script); if (calls.LocalTables.Length == 0) continue;
                    foreach (var w in calls.LocalWrites)
                    {
                        var inside = false; foreach (var b in calls.LocalTables) if (w.Cell >= b && w.Cell < b + 256) { inside = true; break; }
                        if (inside && ScriptName((int)w.Value) && !seen.Contains(unchecked((int)w.Value))) { pending.Enqueue(unchecked((int)w.Value)); localTableTargets.Add(unchecked((int)w.Value)); }
                    }
                }
                foreach (var r in scripts.Values)
                    foreach (var w in Sys4ScriptSources953.Calls(r.Script).GlobalWrites)
                        if (CallTable(w.Cell) && ScriptName((int)w.Value) && !seen.Contains(unchecked((int)w.Value))) pending.Enqueue(unchecked((int)w.Value));
                foreach (var i in system4.Instructions)
                    if (i.Opcode == 0x55 && i.ArgumentCount == 2 && dynamicGlobals.Contains(i.Argument(0).RawValue) && i.Argument(0).Type == 3 && i.Argument(1).Type == 0
                        && !seen.Contains(unchecked((int)i.Argument(1).RawValue))) pending.Enqueue(unchecked((int)i.Argument(1).RawValue));
            }
        }
    }
    }
    internal static void Finish966(Sys4Vm vm, Dictionary<int, Sys4ResolvedScript> scripts, Func<int, Sys4ResolvedScript?> scenarioBoundary, Options o)
    {
        // SYSTEM4 0x13E0 call-script global4F6 loads the scheduled scenario synchronously (loader 0040E6B0 parses at call time): a SCINIT event-table
        // scenario or a registered scene is prepared at that boundary (scenarioBoundary); anything else stays unprepared and fails closed.
        vm.ExternalScriptResolver = id =>
        {
            o.ScriptAdmission?.Invoke(id); // before cached return or scenario load
            return scripts.TryGetValue(id, out var cached) ? cached : scenarioBoundary(id) ?? throw new NotSupportedException("INIT2 reached an unprepared external script resource " + id);
        };
    }
}

}
