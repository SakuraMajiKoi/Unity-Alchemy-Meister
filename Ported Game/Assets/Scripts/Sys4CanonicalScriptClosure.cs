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
        var script = Sys4ScriptParser.Parse(bytes);identities?.Record(script,id,entry,bytes); observed?.Invoke(id, entry, bytes, script);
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
        if (!o.FollowInit2) return;
        Require(o.PrepareSharedCanvas, "INIT2 frontier requires authored shared canvas");
        foreach (var call in system4.Instructions.Where(i => i.ByteOffset <= Init2CallOffset && i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 0)) vm.ExternalScriptResolver(unchecked((int)call.Argument(0).RawValue));
        var pending = new Queue<int>(); var seen = new HashSet<int>(); pending.Enqueue(LiteralCall(system4, Init2CallOffset));
        foreach (var ns in appendMounts) pending.Enqueue(ns << 24); // $n$AUTORUN (local entry 0) and its literal children
        while (pending.Count != 0)
        {
            var scriptResource = pending.Dequeue(); if (!seen.Add(scriptResource)) continue;
            if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(scriptResource))continue;
            var resolved = vm.ExternalScriptResolver(scriptResource);
            foreach (var call in resolved.Script.Instructions.Where(i => i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 0)) pending.Enqueue(unchecked((int)call.Argument(0).RawValue));
        }
        if (o.PrepareOpening) vm.ExternalScriptResolver(Sys4CanonicalColdResources.LogoResource);
        if (o.FollowOp) vm.ExternalScriptResolver(o.OpResource);
        if (o.FollowTitle) { vm.ExternalScriptResolver(o.InitResource); vm.ExternalScriptResolver(o.TitleResource); }
        // TITLE item0 call-script GAMESTART: cold immutable preparation of its literal call closure; dynamic targets stay unprepared.
        // CALCCC 0x1A4 call-script local-ptr1 dispatches the authored global table 3D4260..3D427F (32 entries; INIT2 writes 3D4260=17699 CCINIT);
        // its literal table writes in prepared scripts join the cold closure. Entries outside the effective VFS stay unprepared (fail closed).
        if (o.PrepareTitleImages)
        {
            pending.Enqueue(Sys4CanonicalColdResources.GameStartResource);
            if(o.PrepareRoomOverview689)pending.Enqueue(Sys4CanonicalRoomPreparation689.Resource(vm.ExternalScriptResolver(o.TitleResource).Script,vfs));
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
                var configResource = LiteralCall(vm.ExternalScriptResolver(o.TitleResource).Script, TitleConfigCallOffset);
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
            bool ScriptName(int id) { if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(id))return false;try { return vfs.ResolveNumeric(id).LogicalId.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase); } catch (Exception e) when (e is System.IO.IOException or System.IO.InvalidDataException) { return false; } }
            while (pending.Count != 0)
            {
                while (pending.Count != 0)
                {
                    var scriptResource = pending.Dequeue(); if (!seen.Add(scriptResource)) continue;
                    if(o.ColdScriptAllowed!=null&&!o.ColdScriptAllowed(scriptResource))continue;
                    Sys4ResolvedScript resolvedClosure; try { resolvedClosure = vm.ExternalScriptResolver(scriptResource); } catch (Sys4FormatException) { unparsable.Add(scriptResource); continue; }
                    foreach (var call in resolvedClosure.Script.Instructions.Where(i => i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 0)) pending.Enqueue(unchecked((int)call.Argument(0).RawValue));
                }
                // SYSTEM4 call-script global-int[g] (0x13E0 global4F6) joins with SYSTEM4's own literal writes (0xC14 writes 109 on the New Game path).
                // TITLE's alternate 4F6 writes belong to other menu entries (incl. protected collection paths) and stay unprepared/fail closed.
                var dynamicGlobals = system4.Instructions.Where(i => i.Opcode == 3 && i.ArgumentCount == 1 && i.Argument(0).Type == 3).Select(i => i.Argument(0).RawValue).ToHashSet();
                // Authored call tables: a 0x61/0x12C (1-D/2-D) index-int-pointer whose register feeds an opcode-3 call within the next three instructions names a global table base;
                // literal 0x55 writes of .BIN resource ids into [base,base+4096) in prepared scripts join the closure (parse-only), to a fixpoint (CALCCC 3D4260, FIELD 3D4180, ...).
                var callTables = scripts.Values.ToArray().SelectMany(r =>
                {
                    var ins = r.Script.Instructions; var bases = new List<uint>();
                    for (var k = 0; k < ins.Count; k++)
                    {
                        var i = ins[k]; if (!(i.Opcode == 0x61 && i.ArgumentCount == 3 || i.Opcode == 0x12c && i.ArgumentCount == 5) || i.Argument(0).Type != 12 || i.Argument(1).Type != 3) continue;
                        for (var m = k + 1; m < Math.Min(ins.Count, k + 4); m++) { var c = ins[m]; if (c.Opcode == 3 && c.ArgumentCount == 1 && c.Argument(0).Type == 12 && c.Argument(0).RawValue == i.Argument(0).RawValue) { bases.Add(i.Argument(1).RawValue); break; } }
                    }
                    return bases;
                }).ToHashSet();
                var tableWrites = scripts.Values.ToArray().SelectMany(r => r.Script.Instructions).Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type==3 && (i.Argument(0).RawValue is >= 0x3D4260 and < 0x3D4280 || callTables.Any(b => i.Argument(0).RawValue >= b && i.Argument(0).RawValue < b + 4096))
                        && i.Argument(1).Type == 0 && LiteralResource(i.Argument(1).RawValue) && ScriptName((int)i.Argument(1).RawValue))
                    .Concat(system4.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && dynamicGlobals.Contains(i.Argument(0).RawValue)));
                // Local call tables (e.g. MVRTN 0x61 ptr0=local7[local2] -> call-script ptr0): literal .BIN writes into the same script's local range [base,base+256).
                foreach (var r in scripts.Values.ToArray())
                {
                    var ins = r.Script.Instructions; var localBases = new List<uint>();
                    for (var k = 0; k < ins.Count; k++)
                    {
                        var i = ins[k]; if (!(i.Opcode == 0x61 && i.ArgumentCount == 3 || i.Opcode == 0x12c && i.ArgumentCount == 5) || i.Argument(0).Type != 12 || i.Argument(1).Type != 9) continue;
                        for (var m = k + 1; m < Math.Min(ins.Count, k + 4); m++) { var c = ins[m]; if (c.Opcode == 3 && c.ArgumentCount == 1 && c.Argument(0).Type == 12 && c.Argument(0).RawValue == i.Argument(0).RawValue) { localBases.Add(i.Argument(1).RawValue); break; } }
                    }
                    foreach (var w in ins.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 9 && localBases.Any(b => i.Argument(0).RawValue >= b && i.Argument(0).RawValue < b + 256) && i.Argument(1).Type == 0
                        && LiteralResource(i.Argument(1).RawValue) && ScriptName((int)i.Argument(1).RawValue)))
                        if (!seen.Contains(unchecked((int)w.Argument(1).RawValue))) { pending.Enqueue(unchecked((int)w.Argument(1).RawValue)); localTableTargets.Add(unchecked((int)w.Argument(1).RawValue)); }
                }
                foreach (var table in tableWrites.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(1).Type == 0))
                    if (!seen.Contains(unchecked((int)table.Argument(1).RawValue))) pending.Enqueue(unchecked((int)table.Argument(1).RawValue));
            }
        }
        // SYSTEM4 0x13E0 call-script global4F6 loads the scheduled scenario synchronously (loader 0040E6B0 parses at call time): a non-registered SCINIT event-table
        // scenario is prepared at that boundary (scenarioBoundary); anything else stays unprepared and fails closed.
        vm.ExternalScriptResolver = id =>
        {
            o.ScriptAdmission?.Invoke(id); // before cached return or scenario load
            return scripts.TryGetValue(id, out var cached) ? cached : scenarioBoundary(id) ?? throw new NotSupportedException("INIT2 reached an unprepared external script resource " + id);
        };
    }
}

}
