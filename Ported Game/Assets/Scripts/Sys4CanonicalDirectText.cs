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
internal sealed class Sys4CanonicalDirectText
{
    internal const int PanelScript = 13362; // DRAWCHP.BIN

    internal readonly struct Consumer
    {
        internal readonly int NumericId; internal readonly string LogicalId; internal readonly int Draws, Numeric, AddedStrings, Unresolved, ConcatStrings; internal readonly uint[] Banks; internal readonly int[] Sizes, Effects;
        internal Consumer(int numericId, string logicalId, int draws, int numeric, int addedStrings, int unresolved, int concatStrings, uint[] banks, int[] sizes, int[] effects)
        { NumericId = numericId; LogicalId = logicalId; Draws = draws; Numeric = numeric; AddedStrings = addedStrings; Unresolved = unresolved; ConcatStrings = concatStrings; Banks = banks; Sizes = sizes; Effects = effects; }
    }

    internal readonly SortedSet<string> Strings = new(StringComparer.Ordinal);
    internal readonly SortedSet<uint> Characters = new();
    internal readonly List<Consumer> Consumers = new();
    internal readonly List<Sys4PreparedNativeDirectText> EllipseProfiles = new();
    internal int[] Effects = Array.Empty<int>();
    internal readonly HashSet<int> Sizes = new();
    internal int Signatures, Packets, Profiles, Metrics;
    internal double PlannerMilliseconds, PacketsMilliseconds, ProfilesMilliseconds, TotalMilliseconds;

    private readonly List<int> signatureNodes = new();
    private readonly List<Sys4PreparedNativeDirectText> profileList = new();
    private Sys4PreparedNativeFontSession session = null!;
    private Sys4PreparedNativeFontGraph graph = null!;
    // 664 extension state: the same owners/inputs every startup profile used, replayed for appended font nodes.
    private Sys4Vm vm = null!; private Sys4NativeSurfaceGeometryRegistry sources = null!; private Sys4PreparedNativeSurfaceWriter writer = null!;
    private Sys4PreparedNativeDirectText.EncodedString[] encodedPanel = Array.Empty<Sys4PreparedNativeDirectText.EncodedString>();
    private readonly List<Sys4PreparedNativeDirectText.EncodedString> appended = new();
    private readonly Dictionary<string, Sys4PreparedNativeFont> metricsBySig = new();
    private readonly HashSet<string> packetSigs = new();
    private readonly Dictionary<string, Sys4PreparedNativeDirectText.PreparedVocabulary> vocabularies = new();
    private static string Sig(Sys4PreparedNativeFontNode f) => Hex(f.Layout.CopyRecord(0)) + ":" + f.Size + ":" + f.Aspect + ":" + f.CatalogIndex + ":" + f.CatalogPitch + ":" + f.Layout.ReadIntReferenceBox();

    // Unity's BCL predates ReferenceEqualityComparer and Convert.ToHexString: identity comparison and uppercase unseparated hex, same results.
    private sealed class ByReference<T> : IEqualityComparer<T> where T : class
    {
        internal static readonly ByReference<T> Instance = new();
        public bool Equals(T? x, T? y) => ReferenceEquals(x, y);
        public int GetHashCode(T value) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value);
    }
    private static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");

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
    internal static Sys4CanonicalDirectText? Prepare(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFontSession session,
        Sys4PreparedNativeFontGraph graph, IReadOnlyDictionary<int, Sys4ResolvedScript> closure, SortedSet<uint> directGlobals, List<uint[]> directBanks)
    {
        if (!closure.TryGetValue(PanelScript, out var panelScript)) return null;
        var r = new Sys4CanonicalDirectText { session = session, graph = graph, vm = vm, sources = sources, writer = writer };
        var textWatch = System.Diagnostics.Stopwatch.StartNew(); bool InTable(uint g) => g >= 0x2E9F && g < 0x3287 || g >= 0x4228 && g < 0x49F8 || g >= 0x5998 && g < 0x5D80;
        var panelStrings = r.Strings;
        foreach (var s in closure.Values) foreach (var i in s.Script.Instructions.Where(i => i.Opcode == 0x192 && i.ArgumentCount == 2 && i.Argument(0).Type == 5 && InTable(i.Argument(0).RawValue) && i.Argument(1).Type == 2))
                if (s.Script.TryGetDataString(i.Argument(1).RawValue, out var t)) panelStrings.Add(t);
        foreach (var i in panelScript.Script.Instructions.Where(i => i.Opcode == 0x204 && i.ArgumentCount == 4 && i.Argument(3).Type == 2)) if (panelScript.Script.TryGetDataString(i.Argument(3).RawValue, out var t)) panelStrings.Add(t);
        foreach (var z in panelScript.Script.Instructions.Where(i => i.Opcode == 0x75 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue))) r.Sizes.Add(z);
        var panelEffects = panelScript.Script.Instructions.Where(i => i.Opcode == 0x78 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
        Require(panelEffects.SequenceEqual(new[] { 1 }), "DRAWCHP authors effect 0x78(1) for its panel text");
        var allIns = closure.Values.SelectMany(s => s.Script.Instructions.Select(i => (s.Script, i))).ToArray();
        var bankBases = allIns.Where(t => (t.i.Opcode == 0x61 && t.i.ArgumentCount == 3 || t.i.Opcode == 0x12c && t.i.ArgumentCount == 5) && t.i.Argument(1).Type == 5).Select(t => t.i.Argument(1).RawValue).Distinct().OrderBy(x => x).ToArray();
        // Planner indexes: the same instructions in the same visiting order as full scans.
        var bankAssignAll = allIns.Where(t => t.i.Opcode == 0x192 && t.i.ArgumentCount == 2 && t.i.Argument(0).Type == 5).ToArray();
        var localDefs = new Dictionary<IReadOnlyList<Sys4Instruction>, ILookup<uint, int>>(ByReference<IReadOnlyList<Sys4Instruction>>.Instance);
        ILookup<uint, int> LocalDefs(IReadOnlyList<Sys4Instruction> list)
        {
            if (!localDefs.TryGetValue(list, out var d))
            {
                d = Enumerable.Range(0, list.Count).Where(m => { var q = list[m]; return (q.Opcode == 0x192 && q.ArgumentCount == 2 || q.Opcode == 0x193 && q.ArgumentCount == 3) && q.Argument(0).Type == 11; }).ToLookup(m => list[m].Argument(0).RawValue);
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
                    { if (q.Argument(1).Type == 5) { var b = q.Argument(1).RawValue; pointerAssign.Add((b, bankBases.Where(x => x > b).DefaultIfEmpty(b + 0x10000).First(), s.Script, k)); } break; }
                }
            }
        }
        foreach (var consumer in closure.Values.Where(s => s.NumericId != PanelScript && s.Script.Instructions.Any(i => i.Opcode == 0x204)).OrderBy(s => s.NumericId))
        {
            var ci = consumer.Script.Instructions; int unresolved = 0; int concatStrings = 0; var banks = new SortedSet<uint>(); var stringsBefore = panelStrings.Count; var visiting = new HashSet<(uint, uint)>();
            List<string>? sink = null; var concatActive = new HashSet<Sys4Instruction>(ByReference<Sys4Instruction>.Instance); // 0x193 operand collection: strings go to the current operand list
            void Literal(Sys4Script owner, uint word) { if (owner.TryGetDataString(word, out var t)) { if (sink != null) sink.Add(t); else panelStrings.Add(t); } else unresolved++; }
            void Bank(uint b)
            {
                if (!banks.Add(b) && sink == null) return; var end = bankBases.Where(x => x > b).DefaultIfEmpty(b + 0x10000).First(); directBanks.Add(new[] { b, end });
                foreach (var t in bankAssignAll.Where(t => t.i.Argument(0).RawValue >= b && t.i.Argument(0).RawValue < end)) { if (t.i.Argument(1).Type == 2) Literal(t.Script, t.i.Argument(1).RawValue); else unresolved++; }
                // Assignments into the bank through a pointer bound to it (FIELD 0x7868/0x786F: ptr = bank[index]; set-string ptr, local-string[0]): follow their source.
                foreach (var pa in pointerAssign.Where(pa => pa.lo >= b && pa.lo < end)) { var src = pa.owner.Instructions[pa.at].Argument(1); Source(pa.owner, pa.owner.Instructions, pa.at, src.Type, src.RawValue); }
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
                if (!visiting.Add((type, value)) && type is 5 or 11) return;
                switch (type)
                {
                    case 2: Literal(owner, value); break;
                    case 5:
                        {
                            directGlobals.Add(value); var any = false;
                            foreach (var t in globalAssign[value]) { any = true; Source(t.Script, t.Script.Instructions, -1, t.i.Argument(1).Type, t.i.Argument(1).RawValue); }
                            foreach (var pa in pointerAssign.Where(pa => value >= pa.lo && value < pa.hi)) { any = true; var src = pa.owner.Instructions[pa.at].Argument(1); Source(pa.owner, pa.owner.Instructions, pa.at, src.Type, src.RawValue); }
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
                            foreach (var m in LocalDefs(list)[value])
                            {
                                var q = list[m];
                                if (q.Opcode == 0x192 && q.ArgumentCount == 2 && q.Argument(0).Type == 11 && q.Argument(0).RawValue == value) { defs++; Source(owner, list, m, q.Argument(1).Type, q.Argument(1).RawValue); }
                                // 0x193 definition (native 0042CA00: operand2 + operand3): every combination of the left and right operand strings is prepared.
                                if (q.Opcode == 0x193 && q.ArgumentCount == 3 && q.Argument(0).Type == 11 && q.Argument(0).RawValue == value)
                                {
                                    defs++;
                                    // A concatenation site already being expanded (self-referential L=L+x chains) or too deep is not expanded again: counted unresolved.
                                    if (!concatActive.Add(q) || concatActive.Count > 4) { if (concatActive.Count > 4) concatActive.Remove(q); unresolved++; continue; }
                                    var outer = sink; var outerVisiting = visiting;
                                    var left = new List<string>(); sink = left; visiting = new HashSet<(uint, uint)>(); Source(owner, list, m, q.Argument(1).Type, q.Argument(1).RawValue);
                                    var right = new List<string>(); sink = right; visiting = new HashSet<(uint, uint)>(); Source(owner, list, m, q.Argument(2).Type, q.Argument(2).RawValue); sink = outer; visiting = outerVisiting;
                                    if ((long)left.Distinct().Count() * right.Distinct().Count() > 4096) { unresolved++; concatActive.Remove(q); continue; } // bounded combination set
                                    foreach (var l in left.Distinct()) foreach (var r2 in right.Distinct()) { var joined = l + r2; if (sink != null) sink.Add(joined); else panelStrings.Add(joined); }
                                    concatStrings += left.Distinct().Count() * right.Distinct().Count(); concatActive.Remove(q);
                                }
                            }
                            if (defs == 0) unresolved++; break;
                        }
                    default: unresolved++; break;
                }
            }
            for (var k = 0; k < ci.Count; k++) { var i = ci[k]; if (i.Opcode != 0x204 || i.ArgumentCount != 4) continue; visiting.Clear(); Source(consumer.Script, ci, k, i.Argument(3).Type, i.Argument(3).RawValue); }
            var sizes = ci.Where(i => i.Opcode == 0x75 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).ToArray(); var effects = ci.Where(i => i.Opcode == 0x78 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
            foreach (var z in sizes) r.Sizes.Add(z); panelEffects = panelEffects.Union(effects).OrderBy(x => x).ToArray();
            r.Consumers.Add(new Consumer(consumer.NumericId, consumer.LogicalId, ci.Count(i => i.Opcode == 0x204), ci.Count(i => i.Opcode == 0x205), panelStrings.Count - stringsBefore, unresolved, concatStrings, banks.ToArray(), sizes.Distinct().OrderBy(x => x).ToArray(), effects));
        }
        r.Effects = panelEffects;
        r.PlannerMilliseconds = textWatch.Elapsed.TotalMilliseconds;
        foreach (var t in panelStrings) r.Chars(t, r.Characters);
        // 0x205 numeric output alphabet (Sys4NativeNumericText 407260/4181F0): half-width '0'..'9','-','+','#' or their full-width 0x824F..0x8258, 0x817C, 0x817B, 0x8194.
        foreach (var c in "0123456789-+#") r.Characters.Add(c); for (uint d = 0x824F; d <= 0x8258; d++) r.Characters.Add(d); r.Characters.Add(0x817C); r.Characters.Add(0x817B); r.Characters.Add(0x8194);
        var metricsBySig = r.metricsBySig; var packetSigs = r.packetSigs;
        var textNodes = Enumerable.Range(0, graph.Count).Where(n => r.Sizes.Contains(graph.Node(n).Size)).ToArray();
        foreach (var n in textNodes)
        {
            var f = graph.Node(n); if (!packetSigs.Add(Sig(f))) continue; r.signatureNodes.Add(n);
            r.Packets += r.PrepareSignaturePackets(f, r.Characters);
        }
        r.Signatures = packetSigs.Count;
        r.PacketsMilliseconds = textWatch.Elapsed.TotalMilliseconds - r.PlannerMilliseconds;
        var encodedPanel = r.encodedPanel = panelStrings.Select(Sys4PreparedNativeDirectText.EncodedString.Encode).ToArray(); // one immutable encoding shared by every profile (same order)
        var vocabularies=r.vocabularies;
        foreach (var n in textNodes)
        {
            var f = graph.Node(n); var raw = f.Layout.CopyRecord(0); var rawKey = Hex(raw);
            if (!metricsBySig.TryGetValue(rawKey, out var metrics)) { metrics = Sys4PreparedNativeFont.Prepare(raw, new uint[] { 0x20, 0x8140 }, new[] { 0 }); metricsBySig.Add(rawKey, metrics); }
            var family = f.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(f.Face));
            foreach (var effect in panelEffects)
            {
                var profile = new Sys4PreparedNativeDirectText(vm, sources, writer, session.Shared, metrics, f.Size, f.Aspect, family, 1, f.Layout.ReferenceAdvance, f.Layout.ReferenceAscent, session, n, effect);
                var vocabularyKey=Sig(f)+":"+effect;
                if(!vocabularies.TryGetValue(vocabularyKey,out var vocabulary))
                {vocabulary=profile.PrepareVocabulary(encodedPanel);vocabularies.Add(vocabularyKey,vocabulary);}
                profile.UsePreparedVocabulary(vocabulary);
                session.PrepareTextProfile(n, effect, profile); r.profileList.Add(profile); if (effect == 3) r.EllipseProfiles.Add(profile); r.Profiles++;
            }
        }
        r.Metrics = metricsBySig.Count;
        session.SealTextProfiles(); vm.PrepareNativeTextCommands(session);
        r.TotalMilliseconds = textWatch.Elapsed.TotalMilliseconds; r.ProfilesMilliseconds = r.TotalMilliseconds - r.PlannerMilliseconds - r.PacketsMilliseconds;
        return r;
    }

    private int PrepareSignaturePackets(Sys4PreparedNativeFontNode f, IEnumerable<uint> characters)
    {
        var raw = f.Layout.CopyRecord(0); var pgm = Enumerable.Range(0, 20).Select(b => f.Layout.ReadByte(336 + b)).ToArray(); var added = 0;
        foreach (var c in characters)
        { session.Shared.AddPreparedPacket(Sys4PreparedNativeDirectGlyph.Prepare(raw, f.Size, f.Aspect, f.Weight, f.CatalogIndex, f.CatalogPitch, unchecked((uint)f.Layout.ReadIntReferenceBox()), 0, c, session.Shared.Format, pgm)); added++; }
        return added;
    }

    // Script-load boundary extension of the sealed vocabulary (append-only: packets for new characters per signature, then each registered profile prepares the new strings;
    // existing packet ids/strings unchanged). Returns {new strings, new characters, new packets}.
    internal int[] PrepareStrings(IReadOnlyCollection<string> texts)
    {
        var fresh = texts.Where(t => !Strings.Contains(t)).Distinct(StringComparer.Ordinal).ToArray(); var wanted = new SortedSet<uint>();
        foreach (var t in fresh) Chars(t, wanted); wanted.ExceptWith(Characters); var added = 0;
        foreach (var n in signatureNodes) added += PrepareSignaturePackets(graph.Node(n), wanted);
        Characters.UnionWith(wanted); if (added > 0) foreach (var profile in profileList) profile.SelectAppendedPackets();
        foreach (var t in fresh) { Strings.Add(t); var e = Sys4PreparedNativeDirectText.EncodedString.Encode(t); appended.Add(e); foreach (var profile in profileList) profile.PrepareString(e); }
        return new[] { fresh.Length, wanted.Count, added };
    }

    // 664 development font selection: profiles for font nodes appended to the sealed graph by an extension. Same packets (per new signature,
    // all prepared characters), metrics, vocabulary (startup panel encoding, then appended strings in their append order) and effects as the
    // startup profiles. Returns the new effect-3 profiles (the caller applies the prepared ellipses). The session reseals the profiles.
    internal List<Sys4PreparedNativeDirectText> ExtendNodes(IEnumerable<int> appendedNodes)
    {
        var nodes = appendedNodes.Where(n => Sizes.Contains(graph.Node(n).Size)).ToArray(); var ellipse = new List<Sys4PreparedNativeDirectText>();
        session.BeginProfileExtension();
        foreach (var n in nodes) { var f = graph.Node(n); if (!packetSigs.Add(Sig(f))) continue; signatureNodes.Add(n); Packets += PrepareSignaturePackets(f, Characters); }
        Signatures = packetSigs.Count; foreach (var profile in profileList) profile.SelectAppendedPackets(); // as PrepareStrings: existing profiles scan appended packets
        foreach (var n in nodes)
        {
            var f = graph.Node(n); var raw = f.Layout.CopyRecord(0); var rawKey = Hex(raw);
            if (!metricsBySig.TryGetValue(rawKey, out var metrics)) { metrics = Sys4PreparedNativeFont.Prepare(raw, new uint[] { 0x20, 0x8140 }, new[] { 0 }); metricsBySig.Add(rawKey, metrics); }
            var family = f.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(f.Face));
            foreach (var effect in Effects)
            {
                var profile = new Sys4PreparedNativeDirectText(vm, sources, writer, session.Shared, metrics, f.Size, f.Aspect, family, 1, f.Layout.ReferenceAdvance, f.Layout.ReferenceAscent, session, n, effect);
                var vocabularyKey = Sig(f) + ":" + effect;
                // Signatures omit family history: reuse a cached vocabulary only while it still matches this profile exactly.
                if (!vocabularies.TryGetValue(vocabularyKey, out var vocabulary) || !vocabulary.Matches(profile)) { vocabulary = profile.PrepareVocabulary(encodedPanel); vocabularies[vocabularyKey] = vocabulary; }
                profile.UsePreparedVocabulary(vocabulary);
                foreach (var e in appended) profile.PrepareString(e);
                session.PrepareTextProfile(n, effect, profile); profileList.Add(profile); if (effect == 3) { EllipseProfiles.Add(profile); ellipse.Add(profile); } Profiles++;
            }
        }
        Metrics = metricsBySig.Count; ExtendedNodes += nodes.Length;
        session.SealTextProfiles();
        return ellipse;
    }
    internal int ExtendedNodes { get; private set; }
}

}
