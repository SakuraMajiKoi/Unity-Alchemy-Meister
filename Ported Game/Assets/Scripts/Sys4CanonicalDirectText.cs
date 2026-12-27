#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 7b (Doc/ProductionActivationInventory.md step 7, direct text): the FIELD unit-panel and cold-consumer direct-text (0x204/0x205) vocabulary,
// glyph packets per raw/catalog/reference signature and character, and one prepared profile per (text node at a consumer 0x75 size, consumer 0x78 effect), sealed into the
// font session; plus the script-load boundary extension (append-only). String sources: literal 0x192 set-strings into DRAWCHP's panel tables and its literal 0x204 operands,
// then every other 0x204 consumer's reaching authored assignments (literals, global literal assignments, pointer-bound type-5 banks, same-script local strings, and native
// 0x193 combinations, bounded). Unresolved sources are counted and fail closed at draw time. Opaque text: counts/hashes only leave this owner.
internal sealed partial class Sys4CanonicalDirectText
{
    internal const int PanelScript = 13362; // DRAWCHP.BIN

    internal readonly struct Consumer
    {
        internal readonly int NumericId; internal readonly string LogicalId; internal readonly int Draws, Numeric, AddedStrings, Unresolved, ConcatStrings; internal readonly uint[] Banks; internal readonly int[] Sizes, Effects;
        internal Consumer(int numericId, string logicalId, int draws, int numeric, int addedStrings, int unresolved, int concatStrings, uint[] banks, int[] sizes, int[] effects)
        { NumericId = numericId; LogicalId = logicalId; Draws = draws; Numeric = numeric; AddedStrings = addedStrings; Unresolved = unresolved; ConcatStrings = concatStrings; Banks = banks; Sizes = sizes; Effects = effects; }
    }

    internal readonly SortedSet<string> Strings;
    internal readonly SortedSet<uint> Characters;
    private Sys4CanonicalDirectText() { Strings = new(StringComparer.Ordinal); Characters = new(); NumericTemplates = new(StringComparer.Ordinal); }
    private Sys4CanonicalDirectText(SortedSet<string> strings, SortedSet<uint> characters, SortedSet<string> templates) // 953: own copies of a remembered plan
    { Strings = new(strings, StringComparer.Ordinal); Characters = new(characters); NumericTemplates = new(templates, StringComparer.Ordinal); }
    // 671: 0x193 sites whose operand is an integer (418FF0 tags 3/6/9/12, value unknown before execution) yield numeric templates: the fixed
    // string parts around each integer slot (IntegerSlot marks it during planning). Their fixed characters are prepared like panel strings; the
    // integer text itself (4181F0 two-byte digits and minus) is always in the prepared alphabet. Profiles admit a runtime string only when it is
    // exactly fixed parts joined by canonical Sys4NativeOperandText integer text (FIELD 0x8957 "Materials x" + c5 + " collected!").
    internal const char IntegerSlot = '\uE000';
    // 965: the text of an integer that 0x1C8 wrote into a string ("%d", half-width), for example SHOWCC 0x114..0x26C drawn by MES.BIN.
    internal const char PlainSlot965 = '\uE001'; internal static readonly char[] Slots965 = { IntegerSlot, PlainSlot965 };
    internal readonly SortedSet<string> NumericTemplates;
    internal readonly List<Consumer> Consumers = new();
    internal readonly List<Sys4PreparedNativeDirectText> EllipseProfiles = new();
    internal int[] Effects = Array.Empty<int>();
    internal readonly HashSet<int> Sizes = new();
    internal int Signatures, Packets, Profiles, Metrics;
    internal double PlannerMilliseconds, PacketsMilliseconds, ProfilesMilliseconds, TotalMilliseconds, PlannerIndexMilliseconds;
    internal long PlannerLiteralVisits, PlannerBankVisits, PlannerSourceVisits;
    internal int SharedStringInputs768,SharedStringAdded768;
    internal readonly List<(int Id, double Milliseconds)> PlannerConsumerMilliseconds = new();

    private readonly List<int> signatureNodes = new();
    private readonly List<Sys4PreparedNativeDirectText> profileList = new(); private readonly List<string> profileKeys953 = new(); // vocabulary key per profile
    private Sys4PreparedNativeFontSession session = null!;
    private Sys4PreparedNativeFontGraph graph = null!;
    // 664 extension state: the same owners/inputs every startup profile used, replayed for appended font nodes.
    private Sys4Vm vm = null!; private Sys4NativeSurfaceGeometryRegistry sources = null!; private Sys4PreparedNativeSurfaceWriter writer = null!;
    private Sys4PreparedNativeDirectText.PreparedPanel953 encodedPanel = null!; // one immutable encoding shared by every profile (same order)
    private readonly List<Sys4PreparedNativeDirectText.EncodedString> appended = new();
    private Sys4PreparedNativeDirectText.PreparedNumericTemplates preparedNumericTemplates=null!;
    private readonly Dictionary<string, Sys4PreparedNativeFont> metricsBySig = new();
    private readonly HashSet<string> packetSigs = new();
    private readonly Dictionary<string, Sys4PreparedNativeDirectText.PreparedVocabulary> vocabularies = new();
    private static string Sig(Sys4PreparedNativeFontNode f, string raw) => raw + ":" + f.Size + ":" + f.Aspect + ":" + f.CatalogIndex + ":" + f.CatalogPitch + ":" + f.Layout.ReadIntReferenceBox();
    // 953: nodes share few layouts, and a layout never changes, so its two text keys are formed once per layout and scalar set.
    private readonly Dictionary<(Sys4PreparedNativeFontLayout, int, int, int, int), (string Raw, string Sig)> nodeKeys953 = new();
    private (string Raw, string Sig) Keys953(Sys4PreparedNativeFontNode f)
    {
        var key = (f.Layout, f.Size, f.Aspect, f.CatalogIndex, f.CatalogPitch);
        if (!nodeKeys953.TryGetValue(key, out var known)) { var raw = Hex(f.Layout.CopyRecord(0)); nodeKeys953.Add(key, known = (raw, Sig(f, raw))); }
        return known;
    }

    // Unity's BCL predates ReferenceEqualityComparer and Convert.ToHexString: identity comparison and uppercase unseparated hex, same results.
    private sealed class ByReference<T> : IEqualityComparer<T> where T : class
    {
        internal static readonly ByReference<T> Instance = new();
        public bool Equals(T? x, T? y) => ReferenceEquals(x, y);
        public int GetHashCode(T value) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value);
    }
    // 963: two characters per byte as BitConverter.ToString without its separators.
    private static string Hex(byte[] bytes) => string.Create(bytes.Length * 2, bytes, (to, from) => { for (var n = 0; n < from.Length; n++) { to[2 * n] = "0123456789ABCDEF"[from[n] >> 4]; to[2 * n + 1] = "0123456789ABCDEF"[from[n] & 15]; } });

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical direct text: " + why); }

    internal int DoubleByteChecks { get; private set; } // completeness checks of double-byte characters (planner and boundary extensions)
    private void Chars(string t, ISet<uint> into)
    {
        var bytes = Sys4TextEncoding.ShiftJis.GetBytes(t);
        for (var at = 0; at < bytes.Length && bytes[at] != 0;)
        {
            uint c = bytes[at++];
            if (c >= 0x80 && !(c >= 0xa0 && c <= 0xdf)) { DoubleByteChecks++; Require(at < bytes.Length, "complete double-byte panel string"); c = (c << 8) | bytes[at++]; }
            if (!(c <= 0x20 || c == 0x7f || c == 0x8140)) into.Add(c);
        }
    }

    // directGlobals/directBanks: the drawn string globals and banks [lo,hi) the scenario-load boundary extends (owned by the caller, filled here).
    // 667: 0x193 operand collection. Only its distinct strings in first-occurrence order are ever consumed (former List + Distinct()), so it keeps
    // exactly that view; a bank already poured into this collection adds nothing new and is skipped.
    private sealed class OperandStrings
    {
        internal readonly List<string> Items = new(); private readonly HashSet<string> seen = new(StringComparer.Ordinal); internal readonly HashSet<(uint, uint)> Banks = new();
        internal void Add(string text) { if (seen.Add(text)) Items.Add(text); }
    }
    // 667: memoized outcome of one 0x193 expansion for a (site, active-concatenation set) key: the joined strings plus every planner side effect
    // it caused, replayed exactly on reuse so all planner outputs (including the ordered direct-bank list) stay identical.
    private sealed class ConcatOutcome
    {
        internal readonly List<string> Joined = new(); internal readonly List<uint[]> DirectBanks = new(); internal readonly List<uint> BankSet = new(), Globals = new();
        internal int Unresolved, Concat; internal bool Contributed;
    }
    // 667 planner index: the same matches as a linear Where over the source list, returned in the list's original order.
    private sealed class OrderedRange
    {
        private readonly uint[] keys; private readonly int[] positions;
        internal OrderedRange(IReadOnlyList<uint> keyOf)
        {
            positions = Enumerable.Range(0, keyOf.Count).OrderBy(i => keyOf[i]).ThenBy(i => i).ToArray();
            keys = positions.Select(i => keyOf[i]).ToArray();
        }
        private int Lower(uint key) { int lo = 0, hi = keys.Length; while (lo < hi) { var m = (lo + hi) >> 1; if (keys[m] < key) lo = m + 1; else hi = m; } return lo; }
        // Positions whose key is in [lo, hi), ascending by original position.
        internal int[] Range(uint lo, uint hi)
        {
            if (hi <= lo) return Array.Empty<int>();
            var a = Lower(lo); var b = Lower(hi); if (a >= b) return Array.Empty<int>();
            var r = new int[b - a]; Array.Copy(positions, a, r, 0, r.Length); Array.Sort(r); return r;
        }
    }

    internal static Sys4CanonicalDirectText Plan(IReadOnlyDictionary<int, Sys4ResolvedScript> closure,
        SortedSet<uint> directGlobals, List<uint[]> directBanks, out System.Diagnostics.Stopwatch textWatch,IReadOnlyCollection<string>? currentDataText768=null)
    {
        if (!closure.TryGetValue(PanelScript, out var panelScript)) throw new InvalidOperationException("Direct-text planning requires DRAWCHP closure.");
        var r = new Sys4CanonicalDirectText();
        textWatch = System.Diagnostics.Stopwatch.StartNew(); bool InTable(uint g) => g >= 0x2E9F && g < 0x3287 || g >= 0x4228 && g < 0x49F8 || g >= 0x5998 && g < 0x5D80;
        var panelStrings = r.Strings;
        foreach (var s in closure.Values) foreach (var i in s.Script.Instructions.Where(i => i.Opcode == 0x192 && i.ArgumentCount == 2 && i.Argument(0).Type == 5 && InTable(i.Argument(0).RawValue) && i.Argument(1).Type == 2))
                if (s.Script.TryGetDataString(i.Argument(1).RawValue, out var t)) panelStrings.Add(t);
        foreach (var i in panelScript.Script.Instructions.Where(i => i.Opcode == 0x204 && i.ArgumentCount == 4 && i.Argument(3).Type == 2)) if (panelScript.Script.TryGetDataString(i.Argument(3).RawValue, out var t)) panelStrings.Add(t);
        foreach (var z in panelScript.Script.Instructions.Where(i => i.Opcode == 0x75 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue))) r.Sizes.Add(z);
        var panelEffects = panelScript.Script.Instructions.Where(i => i.Opcode == 0x78 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
        Require(panelEffects.SequenceEqual(new[] { 1 }), "DRAWCHP authors effect 0x78(1) for its panel text");
        var allIns = closure.Values.SelectMany(s => s.Script.Instructions.Select(i => (s.Script, i))).ToArray();
        var bankBases = allIns.Where(t => (t.i.Opcode == 0x61 && t.i.ArgumentCount == 3 || t.i.Opcode == 0x12c && t.i.ArgumentCount == 5) && t.i.Argument(1).Type == 5).Select(t => t.i.Argument(1).RawValue).Distinct().OrderBy(x => x).ToArray();
        var basesSorted = bankBases.ToArray();
        uint NextBase(uint b) { int lo = 0, hi = basesSorted.Length; while (lo < hi) { var m = (lo + hi) >> 1; if (basesSorted[m] <= b) lo = m + 1; else hi = m; } return lo < basesSorted.Length ? basesSorted[lo] : b + 0x10000; }
        bool LastBaseAtMost(uint v, out uint found) { int lo = 0, hi = basesSorted.Length; while (lo < hi) { var m = (lo + hi) >> 1; if (basesSorted[m] <= v) lo = m + 1; else hi = m; } found = lo > 0 ? basesSorted[lo - 1] : 0; return lo > 0; }
        // Planner indexes: the same instructions in the same visiting order as full scans.
        var bankAssignAll = allIns.Where(t => t.i.Opcode == 0x192 && t.i.ArgumentCount == 2 && t.i.Argument(0).Type == 5).ToArray();
        var bankAssignIndex = new OrderedRange(bankAssignAll.Select(t => t.i.Argument(0).RawValue).ToArray());
        var localDefs = new Dictionary<IReadOnlyList<Sys4Instruction>, ILookup<uint, int>>(ByReference<IReadOnlyList<Sys4Instruction>>.Instance);
        ILookup<uint, int> LocalDefs(IReadOnlyList<Sys4Instruction> list)
        {
            if (!localDefs.TryGetValue(list, out var d))
            {
                d = Enumerable.Range(0, list.Count).Where(m => { var q = list[m]; return (q.Opcode == 0x192 && q.ArgumentCount == 2 || q.Opcode == 0x193 && q.ArgumentCount == 3 || q.Opcode == 0x1C8 && q.ArgumentCount == 2) && q.Argument(0).Type == 11; }).ToLookup(m => list[m].Argument(0).RawValue);
                localDefs.Add(list, d);
            }
            return d;
        }
        var globalAssign = allIns.Where(t => t.i.Opcode == 0x192 && t.i.ArgumentCount == 2 && t.i.Argument(0).Type == 5).ToLookup(t => t.i.Argument(0).RawValue);
        // Assignments through a string pointer bound (0x61/0x12C, within four instructions) to a type-5 bank write anywhere in [base, next indexed base).
        var pointerAssign = new List<(uint lo, uint hi, Sys4Script owner, int at)>();
        foreach (var s in closure.Values)
        {
            var li = s.Script.Instructions;
            for (var k = 0; k < li.Count; k++)
            {
                var i = li[k]; if (i.Opcode != 0x192 || i.ArgumentCount != 2 || i.Argument(0).Type is not (8 or 14)) continue;
                for (var m = k - 1; m >= Math.Max(0, k - 4); m--)
                {
                    var q = li[m];
                    if ((q.Opcode == 0x61 && q.ArgumentCount == 3 || q.Opcode == 0x12c && q.ArgumentCount == 5) && q.Argument(0).Type == i.Argument(0).Type && q.Argument(0).RawValue == i.Argument(0).RawValue)
                    { if (q.Argument(1).Type == 5) { var b = q.Argument(1).RawValue; pointerAssign.Add((b, NextBase(b), s.Script, k)); } break; }
                }
            }
        }
        var pointerIndex = new OrderedRange(pointerAssign.Select(pa => pa.lo).ToArray());
        r.PlannerIndexMilliseconds = textWatch.Elapsed.TotalMilliseconds;
        // 667: a bank's literal assignments are static: decode them once (in visiting order) and count their non-literal/undecodable cells. Re-adding
        // the same strings to the panel set is a no-op, so a bank that already contributed them to the set skips the re-insertion.
        var bankLiterals = new Dictionary<(uint, uint), (string[] Strings, int Unresolved)>();
        var contributedBanks = new HashSet<(uint, uint)>();
        var concatMemo = new Dictionary<string, ConcatOutcome>(StringComparer.Ordinal); var concatIds = new Dictionary<Sys4Instruction, int>(ByReference<Sys4Instruction>.Instance);
        var recorders = new List<ConcatOutcome>();
        string ConcatKey(Sys4Instruction q, IEnumerable<Sys4Instruction> active)
        {
            int Id(Sys4Instruction i) { if (!concatIds.TryGetValue(i, out var id)) concatIds.Add(i, id = concatIds.Count); return id; }
            return Id(q) + "|" + string.Join(",", active.Select(Id).OrderBy(x => x));
        }
        foreach (var consumer in closure.Values.Where(s => s.NumericId != PanelScript && s.Script.Instructions.Any(i => i.Opcode == 0x204)).OrderBy(s => s.NumericId))
        {
            var consumerStart = textWatch.Elapsed.TotalMilliseconds;
            var ci = consumer.Script.Instructions; int unresolved = 0; int concatStrings = 0; var banks = new SortedSet<uint>(); var stringsBefore = panelStrings.Count; var visiting = new HashSet<(Sys4Script, int, uint, uint)>();
            OperandStrings? sink = null; var concatActive = new HashSet<Sys4Instruction>(ByReference<Sys4Instruction>.Instance); // 0x193 operand collection: strings go to the current operand list
            void Literal(Sys4Script owner, uint word) { r.PlannerLiteralVisits++; if (owner.TryGetDataString(word, out var t)) { if (sink != null) sink.Add(t); else panelStrings.Add(t); } else unresolved++; }
            void Bank(uint b)
            {
                r.PlannerBankVisits++; foreach (var rec in recorders) rec.BankSet.Add(b);
                if (!banks.Add(b) && sink == null) return; var end = NextBase(b); directBanks.Add(new[] { b, end }); foreach (var rec in recorders) rec.DirectBanks.Add(new[] { b, end });
                if (!bankLiterals.TryGetValue((b, end), out var cached))
                {
                    var found = new List<string>(); var missing = 0;
                    foreach (var at in bankAssignIndex.Range(b, end)) { var t = bankAssignAll[at]; if (t.i.Argument(1).Type == 2 && t.Script.TryGetDataString(t.i.Argument(1).RawValue, out var text)) found.Add(text); else missing++; }
                    bankLiterals.Add((b, end), cached = (found.ToArray(), missing));
                }
                r.PlannerLiteralVisits += cached.Strings.Length; unresolved += cached.Unresolved;
                if (sink != null) { if (sink.Banks.Add((b, end))) foreach (var text in cached.Strings) sink.Add(text); }
                else if (contributedBanks.Add((b, end))) foreach (var text in cached.Strings) panelStrings.Add(text);
                // Assignments into the bank through a pointer bound to it (FIELD 0x7868/0x786F: ptr = bank[index]; set-string ptr, local-string[0]): follow their source.
                foreach (var pa in pointerIndex.Range(b, end).Select(at => pointerAssign[at])) { var src = pa.owner.Instructions[pa.at].Argument(1); Source(pa.owner, pa.owner.Instructions, pa.at, src.Type, src.RawValue); }
            }
            void LocalBank(Sys4Script owner, IReadOnlyList<Sys4Instruction> list, uint b)
            {
                var end = list.Where(q => (q.Opcode == 0x61 && q.ArgumentCount == 3 || q.Opcode == 0x12c && q.ArgumentCount == 5) && q.Argument(1).Type == 11 && q.Argument(1).RawValue > b)
                    .Select(q => q.Argument(1).RawValue).DefaultIfEmpty(b + 256).Min();
                var any = false;
                foreach (var g in LocalDefs(list).Where(g => g.Key >= b && g.Key < end).OrderBy(g => g.Key)) { any = true; Source(owner, list, -1, 11, g.Key); }
                if (!any) unresolved++;
            }
            void Source(Sys4Script owner, IReadOnlyList<Sys4Instruction> list, int at, uint type, uint value)
            {
                r.PlannerSourceVisits++; if (!visiting.Add((owner, at, type, value)) && type is 5 or 11) return;
                switch (type)
                {
                    case 2: Literal(owner, value); break;
                    case 5:
                        {
                            directGlobals.Add(value); foreach (var rec in recorders) rec.Globals.Add(value); var any = false;
                            foreach (var t in globalAssign[value]) { any = true; Source(t.Script, t.Script.Instructions, -1, t.i.Argument(1).Type, t.i.Argument(1).RawValue); }
                            // Intervals [lo, NextBase(lo)) containing value start at or after the last base <= value (earlier ones end at or before it).
                            var fromLo = LastBaseAtMost(value, out var lastBase) ? lastBase : 0u;
                            foreach (var pa in pointerIndex.Range(fromLo, value + 1).Select(at => pointerAssign[at]).Where(pa => value >= pa.lo && value < pa.hi)) { any = true; var src = pa.owner.Instructions[pa.at].Argument(1); Source(pa.owner, pa.owner.Instructions, pa.at, src.Type, src.RawValue); }
                            if (!any) unresolved++; break;
                        }
                    case 8: case 14:
                        {
                            var bound = false;
                            if (at > 0) for (var m = at - 1; m >= Math.Max(0, at - 4); m--)
                                {
                                    var q = list[m];
                                    if ((q.Opcode == 0x61 && q.ArgumentCount == 3 || q.Opcode == 0x12c && q.ArgumentCount == 5) && q.Argument(0).Type == type && q.Argument(0).RawValue == value)
                                    {
                                        if (q.Argument(1).Type == 5) { Bank(q.Argument(1).RawValue); bound = true; }
                                        // 660: pointer bound to a same-script local-string bank (INFO6 0x365C: ptr = local-string[1][G[3A1C80+skill]]): follow the
                                        // script's own definitions in [base, next local-string lookup base), else the closure's 256-cell local-table bound.
                                        else if (q.Argument(1).Type == 11) { LocalBank(owner, list, q.Argument(1).RawValue); bound = true; }
                                        break;
                                    }
                                }
                            if (!bound) unresolved++; break;
                        }
                    case 11:
                        {
                            var defs = 0;
                            // A staged L=L+suffix reads the earlier value, not its own or a later definition.
                            // Keep all earlier candidates (branches can skip definitions); the initial unknown
                            // caller position still collects the complete authored bank vocabulary.
                            foreach (var m in LocalDefs(list)[value].Where(m => at < 0 || m < at))
                            {
                                var q = list[m];
                                if (q.Opcode == 0x192 && q.ArgumentCount == 2 && q.Argument(0).Type == 11 && q.Argument(0).RawValue == value) { defs++; Source(owner, list, m, q.Argument(1).Type, q.Argument(1).RawValue); }
                                if (q.Opcode == 0x1C8 && q.ArgumentCount == 2) { defs++; if (sink != null) sink.Add(PlainSlot965.ToString()); else panelStrings.Add(PlainSlot965.ToString()); }
                                // 0x193 definition (native 0042CA00: operand2 + operand3): every combination of the left and right operand strings is prepared.
                                if (q.Opcode == 0x193 && q.ArgumentCount == 3 && q.Argument(0).Type == 11 && q.Argument(0).RawValue == value)
                                {
                                    defs++;
                                    var key = ConcatKey(q, concatActive);
                                    if (!concatMemo.TryGetValue(key, out var outcome))
                                    {
                                        outcome = new ConcatOutcome(); recorders.Add(outcome); var unresolvedBefore = unresolved; var concatBefore = concatStrings;
                                        // A concatenation site already being expanded (self-referential L=L+x chains) or too deep is not expanded again: counted unresolved.
                                        if (!concatActive.Add(q) || concatActive.Count > 4) { if (concatActive.Count > 4) concatActive.Remove(q); unresolved++; }
                                        else
                                        {
                                            var outer = sink; var outerVisiting = visiting;
                                            var left = new OperandStrings(); sink = left; visiting = new HashSet<(Sys4Script, int, uint, uint)>(); Source(owner, list, m, q.Argument(1).Type, q.Argument(1).RawValue);
                                            var right = new OperandStrings(); sink = right; visiting = new HashSet<(Sys4Script, int, uint, uint)>(); Source(owner, list, m, q.Argument(2).Type, q.Argument(2).RawValue); sink = outer; visiting = outerVisiting;
                                            if ((long)left.Items.Count * right.Items.Count > 4096) unresolved++; // bounded combination set
                                            else { foreach (var l in left.Items) foreach (var r2 in right.Items) outcome.Joined.Add(l + r2); concatStrings += left.Items.Count * right.Items.Count; }
                                            concatActive.Remove(q);
                                        }
                                        outcome.Unresolved = unresolved - unresolvedBefore; outcome.Concat = concatStrings - concatBefore;
                                        recorders.Remove(outcome); concatMemo.Add(key, outcome);
                                    }
                                    else
                                    {
                                        foreach (var b in outcome.BankSet) banks.Add(b);
                                        foreach (var e in outcome.DirectBanks) directBanks.Add(new[] { e[0], e[1] });
                                        foreach (var g in outcome.Globals) directGlobals.Add(g);
                                        unresolved += outcome.Unresolved; concatStrings += outcome.Concat;
                                        foreach (var rec in recorders) { rec.BankSet.AddRange(outcome.BankSet); rec.DirectBanks.AddRange(outcome.DirectBanks); rec.Globals.AddRange(outcome.Globals); }
                                    }
                                    if (sink != null) foreach (var joined in outcome.Joined) sink.Add(joined);
                                    else if (!outcome.Contributed) { outcome.Contributed = true; foreach (var joined in outcome.Joined) panelStrings.Add(joined); }
                                }
                            }
                            if (defs == 0) unresolved++; break;
                        }
                    // Integer operands of a 0x193 concatenation (only reached through an operand sink): a literal is its exact operand text,
                    // any other integer tag is an integer slot of a numeric template.
                    case 0 when sink != null: sink.Add(Sys4NativeOperandText.IntegerText(unchecked((int)value))); break;
                    case 3 or 6 or 9 or 12 when sink != null: sink.Add(IntegerSlot.ToString()); break;
                    default: unresolved++; break;
                }
            }
            for (var k = 0; k < ci.Count; k++) { var i = ci[k]; if (i.Opcode != 0x204 || i.ArgumentCount != 4) continue; visiting.Clear(); Source(consumer.Script, ci, k, i.Argument(3).Type, i.Argument(3).RawValue); }
            var sizes = ci.Where(i => i.Opcode == 0x75 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).ToArray(); var effects = ci.Where(i => i.Opcode == 0x78 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
            foreach (var z in sizes) r.Sizes.Add(z); panelEffects = panelEffects.Union(effects).OrderBy(x => x).ToArray();
            r.PlannerConsumerMilliseconds.Add((consumer.NumericId, textWatch.Elapsed.TotalMilliseconds - consumerStart));
            r.Consumers.Add(new Consumer(consumer.NumericId, consumer.LogicalId, ci.Count(i => i.Opcode == 0x204), ci.Count(i => i.Opcode == 0x205), panelStrings.Count - stringsBefore, unresolved, concatStrings, banks.ToArray(), sizes.Distinct().OrderBy(x => x).ToArray(), effects));
        }
        r.Effects = panelEffects;
        r.PlannerMilliseconds = textWatch.Elapsed.TotalMilliseconds;
        foreach (var t in panelStrings.Where(t => t.IndexOfAny(Slots965) >= 0).ToArray()) { panelStrings.Remove(t); r.NumericTemplates.Add(t); }
        // Native1AA can restore nonliteral strings later copied through pointer
        // banks (SAVE5318..53EC ->650C). Prepare the observed canonical values
        // before any profile/glyph sealing. Real private-use CP932 characters
        // are literal data, so add these AFTER classifying planner templates.
        if(currentDataText768!=null)
        {
            r.SharedStringInputs768=currentDataText768.Count;
            foreach(var text in currentDataText768)
            {
                if(text==null)throw new ArgumentException("Invalid canonical shared text planning input.");
                if(panelStrings.Add(text))r.SharedStringAdded768++;
            }
        }
        foreach (var t in panelStrings) r.Chars(t, r.Characters);
        foreach (var t in r.NumericTemplates) foreach (var part in t.Split(Slots965)) r.Chars(part, r.Characters);
        // 0x205 numeric output alphabet (Sys4NativeNumericText 407260/4181F0): half-width '0'..'9','-','+','#' or their full-width 0x824F..0x8258, 0x817C, 0x817B, 0x8194.
        foreach (var c in "0123456789-+#") r.Characters.Add(c); for (uint d = 0x824F; d <= 0x8258; d++) r.Characters.Add(d); r.Characters.Add(0x817C); r.Characters.Add(0x817B); r.Characters.Add(0x8194);
        return r;
    }

    private const int SharedTextPlanningBudget768=64*1024*1024; // Host logical-byte ceiling, not a native constant.
    internal static Sys4CanonicalDirectText? Prepare(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFontSession session,
        Sys4PreparedNativeFontGraph graph, IReadOnlyDictionary<int, Sys4ResolvedScript> closure, SortedSet<uint> directGlobals, List<uint[]> directBanks)
    {
        if (!closure.ContainsKey(PanelScript)) return null;
        using var facts953=Sys4GdiFontFacts953.Begin(); Sys4CanonicalDirectText? made = null;
        foreach (var _ in Slices966(vm, sources, writer, session, graph, closure, directGlobals, directBanks, vm.CaptureNativeSharedText768(SharedTextPlanningBudget768), r => made = r)) { }
        return made;
    }
    // 966: the same preparation in slices; between two of them the caller may do other work of the same thread, but nothing with these owners.
    // sharedText768: the shared strings as they were before the first instruction. Windows is asked only for the metrics, inside one slice.
    internal static IEnumerable<int> Slices966(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFontSession session,
        Sys4PreparedNativeFontGraph graph, IReadOnlyDictionary<int, Sys4ResolvedScript> closure, SortedSet<uint> directGlobals, List<uint[]> directBanks, string[] sharedText768, Action<Sys4CanonicalDirectText> completed)
    {
        var r = PlanRemembered953(closure, directGlobals, directBanks, out var textWatch,sharedText768,out var planned953);
        r.session = session; r.graph = graph; r.vm = vm; r.sources = sources; r.writer = writer;
        var panelEffects = r.Effects;
        var metricsBySig = r.metricsBySig; var packetSigs = r.packetSigs;
        var textNodes = Enumerable.Range(0, graph.Count).Where(n => r.Sizes.Contains(graph.Node(n).Size)).ToArray();
        foreach (var n in textNodes)
        {
            var f = graph.Node(n); if (!packetSigs.Add(r.Keys953(f).Sig)) continue; r.signatureNodes.Add(n);
            r.Packets += r.PrepareSignaturePackets(f, r.Characters); yield return n;
        }
        r.Signatures = packetSigs.Count;
        r.PacketsMilliseconds = textWatch.Elapsed.TotalMilliseconds - r.PlannerMilliseconds;
        var encodedPanel = r.encodedPanel = planned953?.Panel ?? EncodePanel953(r);
        r.preparedNumericTemplates=planned953?.Numeric??new Sys4PreparedNativeDirectText.PreparedNumericTemplates(r.NumericTemplates,IntegerSlot,PlainSlot965);
        var vocabularies=r.vocabularies;
        using (Sys4GdiFontFacts953.Begin())
            foreach (var n in textNodes)
            {
                var f = graph.Node(n); var rawKey = r.Keys953(f).Raw;
                if (!metricsBySig.ContainsKey(rawKey)) metricsBySig.Add(rawKey, Sys4PreparedNativeFont.Prepare(f.Layout.CopyRecord(0), new uint[] { 0x20, 0x8140 }, new[] { 0 }));
            }
        yield return 0;
        foreach (var n in textNodes)
        {
            var f = graph.Node(n); var (rawKey, sig) = r.Keys953(f); var metrics = metricsBySig[rawKey];
            var family = f.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(f.Face));
            foreach (var effect in panelEffects)
            {
                var profile = new Sys4PreparedNativeDirectText(vm, sources, writer, session.Shared, metrics, f.Size, f.Aspect, family, 1, f.Layout.ReferenceAdvance, f.Layout.ReferenceAscent, session, n, effect);
                var vocabularyKey=sig+":"+effect;
                if(!vocabularies.TryGetValue(vocabularyKey,out var vocabulary))
                {vocabulary=profile.PrepareVocabulary(encodedPanel);vocabularies.Add(vocabularyKey,vocabulary);}
                profile.UsePreparedVocabulary(vocabulary); profile.UseNumericTemplates(r.preparedNumericTemplates);
                session.PrepareTextProfile(n, effect, profile); r.profileList.Add(profile); r.profileKeys953.Add(vocabularyKey); if (effect == 3) r.EllipseProfiles.Add(profile); r.Profiles++;
            }
            yield return n;
        }
        r.Metrics = metricsBySig.Count;
        session.SealTextProfiles(); vm.PrepareNativeTextCommands(session);
        session.MissingText965 = r.PrepareMissing965;
        r.TotalMilliseconds = textWatch.Elapsed.TotalMilliseconds; r.ProfilesMilliseconds = r.TotalMilliseconds - r.PlannerMilliseconds - r.PacketsMilliseconds;
        completed(r);
    }

    private int PrepareSignaturePackets(Sys4PreparedNativeFontNode f, IEnumerable<uint> characters)
    {
        var raw = f.Layout.CopyRecord(0); var pgm = Enumerable.Range(0, 20).Select(b => f.Layout.ReadByte(336 + b)).ToArray(); var added = 0;
        Sys4PreparedNativeDirectGlyph? first = null; // 964: one set of inputs per signature, the glyph itself is asked when it is drawn
        foreach (var c in characters)
        { session.Shared.AddPreparedPacket(first = first?.With964(c) ?? Sys4PreparedNativeDirectGlyph.OnDemand964(raw, f.Size, f.Size, f.Aspect, f.Weight, f.CatalogIndex, f.CatalogPitch, unchecked((uint)f.Layout.ReadIntReferenceBox()), 0, c, session.Shared.Format, pgm)); added++; }
        return added;
    }

    internal int Missing965; internal double MissingWorstMilliseconds965;
    // Only for the profile that draws it: another font or effect asks for itself.
    private bool PrepareMissing965(Sys4PreparedNativeDirectText profile, string text)
    {
        if (!Sys4CanonicalSession.Drawable957(text)) return false; Finish972();
        var began = System.Diagnostics.Stopwatch.GetTimestamp(); var wanted = new SortedSet<uint>(); Chars(text, wanted); wanted.ExceptWith(Characters);
        if (wanted.Count > 0)
        {
            using var facts = Sys4GdiFontFacts953.Begin(); foreach (var n in signatureNodes) PrepareSignaturePackets(graph.Node(n), wanted);
            Characters.UnionWith(wanted); foreach (var known in profileList) known.SelectAppendedPackets();
        }
        profile.PrepareString(Sys4PreparedNativeDirectText.EncodedString.Encode(text)); Missing965++;
        MissingWorstMilliseconds965 = Math.Max(MissingWorstMilliseconds965, (System.Diagnostics.Stopwatch.GetTimestamp() - began) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); return true;
    }

    // Script-load boundary extension of the sealed vocabulary (append-only: packets for new characters per signature, then each registered profile prepares the new strings;
    // existing packet ids/strings unchanged). Returns {new strings, new characters, new packets}.
    internal int[] PrepareStrings(IReadOnlyCollection<string> texts)
    {
        Finish972(); using var facts953=Sys4GdiFontFacts953.Begin();
        var fresh = texts.Where(t => !Strings.Contains(t)).Distinct(StringComparer.Ordinal).ToArray(); var wanted = new SortedSet<uint>();
        foreach (var t in fresh) Chars(t, wanted); wanted.ExceptWith(Characters); var added = 0;
        foreach (var n in signatureNodes) added += PrepareSignaturePackets(graph.Node(n), wanted);
        Characters.UnionWith(wanted); if (added > 0) foreach (var profile in profileList) profile.SelectAppendedPackets();
        if (fresh.Length == 0) return new[] { 0, wanted.Count, added };
        var encoded = fresh.Select(Sys4PreparedNativeDirectText.EncodedString.Encode).ToArray();
        if (AppendShared953(encoded)) foreach (var e in encoded) { Strings.Add(e.Text); appended.Add(e); }
        else foreach (var e in encoded) { Strings.Add(e.Text); appended.Add(e); foreach (var profile in profileList) profile.PrepareString(e); } // raises the original first refusal
        return new[] { fresh.Length, wanted.Count, added };
    }

    // One admitted table per vocabulary key for all existing profiles; false leaves every profile unchanged.
    private bool AppendShared953(Sys4PreparedNativeDirectText.EncodedString[] encoded)
    {
        var panel = new Sys4PreparedNativeDirectText.PreparedPanel953(encoded); var shared = new Dictionary<string, Sys4PreparedNativeDirectText.PreparedVocabulary>(StringComparer.Ordinal);
        var chosen = new Sys4PreparedNativeDirectText.PreparedVocabulary[profileList.Count];
        for (var n = 0; n < chosen.Length; n++)
        {
            if (!shared.TryGetValue(profileKeys953[n], out var known) || !known.Matches(profileList[n]))
            { var made = profileList[n].TryPrepareAppended953(panel); if (made == null) return false; shared[profileKeys953[n]] = known = made; }
            chosen[n] = known;
        }
        for (var n = 0; n < chosen.Length; n++) profileList[n].UseAppendedVocabulary953(chosen[n]);
        return true;
    }

    // 664 development font selection: profiles for font nodes appended to the sealed graph by an extension. Same packets (per new signature,
    // all prepared characters), metrics, vocabulary (startup panel encoding, then appended strings in their append order) and effects as the
    // startup profiles. Returns the new effect-3 profiles (the caller applies the prepared ellipses). The session reseals the profiles.
    internal List<Sys4PreparedNativeDirectText> ExtendNodes(IEnumerable<int> appendedNodes)
    {
        Finish972();
        var nodes = appendedNodes.Where(n => Sizes.Contains(graph.Node(n).Size)).ToArray(); var ellipse = new List<Sys4PreparedNativeDirectText>();
        using var facts953 = Sys4GdiFontFacts953.Begin(); session.BeginProfileExtension();
        foreach (var n in nodes) { var f = graph.Node(n); if (!packetSigs.Add(Keys953(f).Sig)) continue; signatureNodes.Add(n); Packets += PrepareSignaturePackets(f, Characters); }
        Signatures = packetSigs.Count; foreach (var profile in profileList) profile.SelectAppendedPackets(); // as PrepareStrings: existing profiles scan appended packets
        // The appended strings are the same for every new profile: one lookup table, admitted once per vocabulary key.
        var appendedPanel953 = appended.Count == 0 ? null : new Sys4PreparedNativeDirectText.PreparedPanel953(appended.ToArray()); var appendedVocabularies953 = new Dictionary<string, Sys4PreparedNativeDirectText.PreparedVocabulary>(StringComparer.Ordinal);
        var alike971 = new Dictionary<string, Alike971>(ByReference<string>.Instance); Sys4PreparedNativeFontFamilyHistory? lastHistory = null; string? lastFace = null; var family = 0;
        foreach (var n in nodes)
        {
            var f = graph.Node(n); var (rawKey, sig) = Keys953(f); if (!alike971.TryGetValue(sig, out var alike)) alike971.Add(sig, alike = new Alike971(sig));
            if (!metricsBySig.TryGetValue(rawKey, out var metrics)) { metrics = Sys4PreparedNativeFont.Prepare(f.Layout.CopyRecord(0), new uint[] { 0x20, 0x8140 }, new[] { 0 }); metricsBySig.Add(rawKey, metrics); }
            if (!ReferenceEquals(f.History, lastHistory) || f.Face != lastFace) { family = f.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(f.Face)); lastHistory = f.History; lastFace = f.Face; }
            foreach (var effect in Effects)
            {
                var profile = new Sys4PreparedNativeDirectText(vm, sources, writer, session.Shared, metrics, f.Size, f.Aspect, family, 1, f.Layout.ReferenceAdvance, f.Layout.ReferenceAscent, session, n, effect);
                var vocabularyKey = alike.Keys[effect]; var vocabulary = alike.Panel[effect];
                // Signatures omit family history: reuse a cached vocabulary only while it still matches this profile exactly.
                if ((vocabulary == null && !vocabularies.TryGetValue(vocabularyKey, out vocabulary)) || !vocabulary!.Matches(profile)) { vocabulary = profile.PrepareVocabulary(encodedPanel); vocabularies[vocabularyKey] = vocabulary; }
                alike.Panel[effect] = vocabulary;
                profile.UsePreparedVocabulary(vocabulary);
                if (appendedPanel953 != null)
                {
                    var extra = alike.Appended[effect];
                    if ((extra == null && !appendedVocabularies953.TryGetValue(vocabularyKey, out extra)) || !extra!.Matches(profile)) { extra = profile.PrepareVocabulary(appendedPanel953); appendedVocabularies953[vocabularyKey] = extra; }
                    alike.Appended[effect] = extra; profile.UseAppendedVocabulary953(extra);
                }
                profile.UseNumericTemplates(preparedNumericTemplates);
                session.PrepareTextProfile(n, effect, profile); profileList.Add(profile); profileKeys953.Add(vocabularyKey); if (effect == 3) { EllipseProfiles.Add(profile); ellipse.Add(profile); } Profiles++;
            }
        }
        Metrics = metricsBySig.Count; ExtendedNodes += nodes.Length;
        session.SealTextProfiles();
        return ellipse;
    }
    // 971: the entries of the two vocabulary tables for one signature object, by effect (0..3); an entry is still compared with every profile.
    private sealed class Alike971
    {
        internal readonly string[] Keys = new string[4]; internal readonly Sys4PreparedNativeDirectText.PreparedVocabulary?[] Panel = new Sys4PreparedNativeDirectText.PreparedVocabulary?[4], Appended = new Sys4PreparedNativeDirectText.PreparedVocabulary?[4];
        internal Alike971(string sig) { for (var effect = 0; effect < 4; effect++) Keys[effect] = sig + ":" + effect; }
    }
    internal int ExtendedNodes { get; private set; }
}

}
