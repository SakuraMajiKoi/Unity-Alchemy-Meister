#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 6 (second part of Doc/ProductionActivationInventory.md step 5): the FIELD and first-battle image/creation planner over the prepared
// closure, in the canonical route's order: SETMAPTEX map/layer/object textures (+ READICON column 6) -> DRAWMINIMAP size recipes -> DRAWCHP portraits (columns 0..2,
// divided) -> DRAWCH unit sprites (column 7, key 0xFF00) -> FIELD slot142 column 8 -> literal 0x1F8 creations -> BTL literal key -1 sites -> BTL battlers
// (columns 11..14) -> BTL column 9 (divided) and master columns 15 and 16. Image ids come only from literal 0x55 writes in prepared closure scripts; every load site they feed
// is checked structurally (fails closed). Append-namespace ids (nonzero high byte) are prepared only when mounted (668); others are reported unprepared.
internal sealed class Sys4CanonicalMapImages
{
    internal const int SetMapTex = 17553, ReadIcon = 17496, DrawCh = 17493, DrawMiniMap = 17523, DrawChp = 13362, Field = 17735, Btl = 17551, SetHallTex = 17554;
    internal const uint AppendMapSheet282 = 0x0300047C, AppendMapSheet283 = 0x0300047D; // SETMAPTEX 0x7CC/0x804 literals ($3$ append namespace).

    internal enum FactKind { Map, Portrait, Sprite, Column8, BattleLiteral, Battler, Column9, Column15 }
    internal readonly struct Fact
    {
        internal readonly FactKind Kind; internal readonly int Site; internal readonly int Resource; internal readonly bool Divided; internal readonly uint Key; internal readonly Sys4NativeImageRgba? Image;
        internal Fact(FactKind kind, int site, int resource, bool divided, uint key, Sys4NativeImageRgba? image) { Kind = kind; Site = site; Resource = resource; Divided = divided; Key = key; Image = image; }
    }

    internal readonly List<Fact> MapFacts = new(), BattleFacts = new();
    internal readonly SortedSet<int> AppendUnprepared = new(), BattlerAppendUnprepared = new();
    internal readonly SortedSet<(int, int)> MinimapRecipes = new();
    internal readonly SortedSet<(int, int, int, int)> LiteralCreations = new();
    internal int Portraits, Sprites, Column8, TargetCreations, Battlers, Column9Count, Column15Count;
    internal long MapPixels, MapSummaryPixels; // MapSummaryPixels: FIELD-side total before the battle sources
    internal double MapMilliseconds;
    internal bool MapPrepared;

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical map images: " + why); }
    // 972: the instruction at an authored byte offset; a missing one fails as before.
    private static Sys4Instruction At972(Sys4Script script, int offset) => script.TryGetInstruction(offset, out var found) ? found : script.Instructions.Single(i => i.ByteOffset == offset);

    internal static Sys4CanonicalMapImages Prepare(IReadOnlyDictionary<int, Sys4ResolvedScript> scripts, Sys4CanonicalDeviceStack device, Sys4PreparedTargetRaster raster, Sys4PreparedSpriteRasterHost sprite,
        Sys4PreparedNativeSurfaceCreation creator, Sys4PreparedCachedImageLoader? loader, Func<int, bool, Sys4NativeImageRgba> prepareImage, Func<int, uint, Sys4NativeImageRgba> prepareKeyedImage,
        Sys4HostKeyCursor keys, bool prepareBattle)
    {
        Sys4CanonicalMapImages made = null!;
        foreach (var _ in Slices966(scripts, device, raster, sprite, creator, loader, prepareImage, prepareKeyedImage, keys, prepareBattle, r => made = r)) { }
        return made;
    }
    // 966: the same preparation in slices, one picture each. The owner is handed over when it is complete.
    internal static IEnumerable<int> Slices966(IReadOnlyDictionary<int, Sys4ResolvedScript> scripts, Sys4CanonicalDeviceStack device, Sys4PreparedTargetRaster raster, Sys4PreparedSpriteRasterHost sprite,
        Sys4PreparedNativeSurfaceCreation creator, Sys4PreparedCachedImageLoader? loader, Func<int, bool, Sys4NativeImageRgba> prepareImage, Func<int, uint, Sys4NativeImageRgba> prepareKeyedImage,
        Sys4HostKeyCursor keys, bool prepareBattle, Action<Sys4CanonicalMapImages> completed)
    {
        var r = new Sys4CanonicalMapImages();
        if (!scripts.TryGetValue(SetMapTex, out var setMapTex)) { completed(r); yield break; }
        r.MapPrepared = true;
        var sm = setMapTex.Script.Instructions; Sys4Instruction At(int o) => At972(setMapTex.Script, o);
        bool Load(Sys4Instruction i, int op, int a0type, uint a0, int slotType, uint slot) => i.Opcode == op && i.ArgumentCount == 3 && i.Argument(0).Type == a0type && i.Argument(0).RawValue == a0 && i.Argument(1).Type == slotType && (slotType != 0 || i.Argument(1).RawValue == slot);
        bool Lookup(int o, uint b) => At(o).Opcode == 0x61 && At(o).Argument(1).Type == 3 && At(o).Argument(1).RawValue == b;
        Require(Load(At(0x58), 0x1f9, 3, 0x140414, 0, 62) && Load(At(0x90), 0x1f9, 3, 0x140415, 0, 63) && Load(At(0xC8), 0x1f9, 0, 13360, 0, 64) && Load(At(0x100), 0x1f9, 0, 17566, 0, 65) && At(0x320).Argument(2).RawValue == 20
            && Lookup(0x358, 0x140432) && Lookup(0x3AC, 0x140432) && Lookup(0x47C, 0x2A3629) && At(0x400).Opcode == 0x1f9 && At(0x4D0).Opcode == 0x1f9 && At(0x55C).Argument(2).RawValue == 50 && Lookup(0x594, 0x1404AA)
            && Lookup(0x650, 0x2A363E) && Lookup(0x688, 0x2A363E) && At(0x6C0).Opcode == 0x249
            // The option bit is a persisted flag, so both sheets are prepared whether or not it is set now.
            && At(0x778).Opcode == 0x56 && At(0x778).ArgumentCount == 3 && At(0x778).Argument(1).Type == 3 && At(0x778).Argument(1).RawValue == 0x321E && At(0x778).Argument(2).Type == 0 && At(0x778).Argument(2).RawValue == 0x20
            && Load(At(0x7CC), 0x1f9, 0, AppendMapSheet282, 0, 282) && Load(At(0x804), 0x1f9, 0, AppendMapSheet283, 0, 283),
            "SETMAPTEX authors map 0x140414/5->62/63, literals 13360/17566, layer loop 1..19 over 0x140432 (alternate 0x2A3629) into 82+i, 0x249 object textures from 0x2A363E[0x1404AA[k]], append literals 0x0300047C/0x0300047D->282/283 only when 0x321E&0x20");
        // Table extents end at the next authored indexed base (0x2A363E, 0x2A36A2 per the effective 0x61 base inventory).
        bool In(uint g, uint lo, uint count) => g >= lo && g < lo + count;
        // 972: one pass over all literal writes. master: those into the two master tables, by column; writes: those into the other tables asked for below. Both keep the order.
        var writes = new List<(Sys4Script Script, Sys4Instruction i)>(); var master = new List<(uint Column, int Value, bool Second)>();
        foreach (var s in scripts.Values)
            foreach (var i in Sys4ScriptSources953.Plan968(s.Script).LiteralWrites)
            {
                var g = i.Argument(0).RawValue;
                if (g >= 0x2B10BC && g < 0x2B570C) master.Add(((g - 0x2B10BC) % 17, unchecked((int)i.Argument(1).RawValue), false));
                else if (g >= 0x2D3018 && g < 0x2DB4E8) master.Add(((g - 0x2D3018) % 17, unchecked((int)i.Argument(1).RawValue), true));
                else if (g is >= 0x140414 and < 0x140446 or >= 0x2A3629 and < 0x2A36A2 or >= 0x2A4193 and < 0x2A4193 + 1000 or >= 0x3B1680 and < 0x3B1680 + 1000 or >= 0x538C4 and < 0x53BB2) writes.Add((s.Script, i));
            }
        IEnumerable<int> MasterColumn(Func<uint, bool> column) => master.Where(w => column(w.Column)).Select(w => w.Value).Where(v => v > 0);
        var plain = writes.Where(w => In(w.i.Argument(0).RawValue, 0x140414, 2) || In(w.i.Argument(0).RawValue, 0x140433, 19) || In(w.i.Argument(0).RawValue, 0x2A3629, 0x2A363E - 0x2A3629)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0).Concat(new[] { 13360, 17566, unchecked((int)AppendMapSheet282), unchecked((int)AppendMapSheet283) });
        // READICON (called by SETMAPTEX and DRAWCHP after literal FD42D=6) loads 0x2D3018[0x642C9[..]][FD42D] or 0x2B10BC[0x2A9B8B][FD42D] (stride17) into slot FD437, key -1;
        // reload skipped when 0x216 reports the same resource. Image ids: literal writes into column6 of either table (extent to the next indexed base 0x2DB4E8/0x2B570C).
        if (scripts.TryGetValue(ReadIcon, out var readIcon))
        {
            var ri = readIcon.Script.Instructions;
            Require(ri.Count == 15 && ri.Single(i => i.ByteOffset == 0x1B0) is var rl && rl.Opcode == 0x1f9 && rl.Argument(1).Type == 3 && rl.Argument(1).RawValue == 0xFD437
                && ri.Count(i => i.Opcode == 0x12c && i.Argument(4).Type == 3 && i.Argument(4).RawValue == 0xFD42D && i.Argument(3).RawValue == 17 && (i.Argument(1).RawValue == 0x2D3018 || i.Argument(1).RawValue == 0x2B10BC)) == 3
                && scripts.Values.Where(s => Array.IndexOf(Sys4ScriptSources953.Calls(s.Script).LiteralCalls, ReadIcon) >= 0).SelectMany(s => s.Script.Instructions.Select((x, k) => (s, x, k))).Where(t => t.x.Opcode == 3 && t.x.ArgumentCount == 1 && t.x.Argument(0).Type == 0 && t.x.Argument(0).RawValue == ReadIcon)
                    .All(t => t.s.Script.Instructions.Take(t.k).Last(i => i.Opcode == 0x55 && i.Argument(0).Type == 3 && i.Argument(0).RawValue == 0xFD42D).Argument(1) is var col && col.Type == 0 && col.RawValue == 6),
                "READICON loads column FD42D of 0x2D3018/0x2B10BC into slot FD437; every prepared caller authors FD42D=6");
            plain = plain.Concat(MasterColumn(c => c == 6));
        }
        // DRAWCH loads 0x538C4[0x2A9B89][7] (stride15) into slot 142+unit with literal key 0xFF00. 0x538C4 rows are filled only by SETCH (element copy of 0x2D3018[0x642C9[..]]
        // or 0x2B10BC[0x2A9B8B], stride17, same column) and SETEN (15-cell 0x1B0 block between 0x2B10BC and 0x538C4 rows); either 0x1B0 operand order leaves column7 drawn
        // only from master column7. Sprite ids: literal writes into column7 of 0x2D3018/0x2B10BC (ITINIT/EBINIT), prepared with the authored key.
        var spriteIds = new List<int>(); uint spriteKey = 0;
        if (scripts.TryGetValue(DrawCh, out var drawCh))
        {
            var dc = drawCh.Script.Instructions;
            int Res(string n) { var hit = scripts.Values.Where(s => s.LogicalId == n).ToArray(); Require(hit.Length == 1, "prepared closure holds " + n); return hit[0].NumericId; }
            var setCh = scripts[Res("SETCH.BIN")].Script.Instructions; var setEn = scripts[Res("SETEN.BIN")].Script.Instructions;
            Sys4Instruction AtIn(IReadOnlyList<Sys4Instruction> l, int o) => l.Single(i => i.ByteOffset == o);
            bool L2(IReadOnlyList<Sys4Instruction> l, int o, uint b, uint stride) => AtIn(l, o) is var x && x.Opcode == 0x12c && x.Argument(1).Type == 3 && x.Argument(1).RawValue == b && x.Argument(3).Type == 0 && x.Argument(3).RawValue == stride;
            var load = AtIn(dc, 0x188);
            Require(L2(dc, 0xC4, 0x538C4, 15) && AtIn(dc, 0xC4).Argument(4).Type == 0 && AtIn(dc, 0xC4).Argument(4).RawValue == 7 && load.Opcode == 0x1f9 && load.Argument(2).Type == 0 && load.Argument(2).RawValue == 0xFF00
                && L2(setCh, 0x4B4, 0x2D3018, 17) && L2(setCh, 0x544, 0x538C4, 15) && L2(setCh, 0x590, 0x2B10BC, 17) && L2(setCh, 0x5BC, 0x538C4, 15)
                && L2(setEn, 0x448, 0x2B10BC, 17) && L2(setEn, 0x488, 0x538C4, 15) && AtIn(setEn, 0x4C8).Opcode == 0x1b0 && AtIn(setEn, 0x4C8).Argument(2).RawValue == 15
                && !writes.Any(w => w.i.Argument(0).RawValue is >= 0x538C4 and < 0x53BB2),
                "DRAWCH/SETCH/SETEN: unit sprite column7 of 0x538C4 is copied only from master column7, key 0xFF00");
            spriteKey = 0xff000000u | (0xFF00u & 0xffffffu);
            spriteIds = MasterColumn(c => c == 7).Distinct().OrderBy(v => v).ToList();
        }
        // 669C room decorations: SETHALLTEX (called by RENDERMAP after SETROOM) loads 0x2A4193[record] of every bound room with 0x1F9@0x2B0 into slot 72+k (0x50@0x240),
        // key local E = -1 (0x51@0x294), undivided. Image ids: literal writes into 0x2A4193..+1000 (HAINIT and mounted $n$HAINIT records).
        if (scripts.TryGetValue(SetHallTex, out var setHallTex))
        {
            var sh = setHallTex.Script.Instructions; Sys4Instruction H(int o) => At972(setHallTex.Script, o);
            Require(H(0x25C).Opcode == 0x61 && H(0x25C).Argument(0).Type == 12 && H(0x25C).Argument(0).RawValue == 1 && H(0x25C).Argument(1).Type == 3 && H(0x25C).Argument(1).RawValue == 0x2A4193
                && H(0x240).Opcode == 0x50 && H(0x240).Argument(1).Type == 0 && H(0x240).Argument(1).RawValue == 72
                && H(0x294).Opcode == 0x51 && H(0x294).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0xE, 0, 1 })
                && H(0x2B0).Opcode == 0x1f9 && H(0x2B0).Argument(0).Type == 12 && H(0x2B0).Argument(0).RawValue == 1 && H(0x2B0).Argument(2).Type == 9 && H(0x2B0).Argument(2).RawValue == 0xE
                && sh.Count(i => i.Opcode == 0x1f9) == 1,
                "SETHALLTEX loads room picture 0x2A4193[record] with 0x1F9@0x2B0 into slot 72+k, key local E=-1");
            plain = plain.Concat(writes.Where(w => In(w.i.Argument(0).RawValue, 0x2A4193, 1000)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0));
        }
        var objects = writes.Where(w => In(w.i.Argument(0).RawValue, 0x2A363E, 0x2A36A2 - 0x2A363E)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0);
        var mapWatch = System.Diagnostics.Stopwatch.StartNew();
        foreach (var (ids, divided) in new[] { (plain, false), (objects, true) })
            foreach (var id in ids.Distinct().OrderBy(x => x))
            {
                if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.AppendUnprepared.Add(id); continue; }
                var prepared = prepareImage(id, divided); r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Map, 0, id, divided, 0, prepared)); yield return 0;
            }
        // DRAWMINIMAP (called by FIELD) creates kind0 slots 66/67/68 sized 32+10*global4287 by 32+10*global4288. Map sizes: every literal 0x55 global4287 write in prepared scripts
        // is immediately followed by its literal global4288 write (MPINIT pairs); one fresh occurrence per authored size and slot (retired ones are re-created).
        if (scripts.TryGetValue(DrawMiniMap, out var miniMap))
        {
            var mm = miniMap.Script.Instructions; Sys4Instruction M(int o) => At972(miniMap.Script, o);
            bool Lit(Sys4Argument x, uint v) => x.Type == 0 && x.RawValue == v; bool Glob(Sys4Argument x, uint v) => x.Type == 3 && x.RawValue == v;
            Require(M(0x9C).Opcode == 0x52 && Glob(M(0x9C).Argument(1), 0x4287) && Lit(M(0x9C).Argument(2), 10) && M(0xB8).Opcode == 0x50 && Glob(M(0xB8).Argument(0), 0x2A2DE2) && Lit(M(0xB8).Argument(1), 32)
                && M(0xD4).Opcode == 0x52 && Glob(M(0xD4).Argument(1), 0x4288) && Lit(M(0xD4).Argument(2), 10) && M(0xF0).Opcode == 0x50 && Glob(M(0xF0).Argument(0), 0x2A2DE3) && Lit(M(0xF0).Argument(1), 32)
                && new[] { (0x10C, 66u), (0x130, 67u), (0x154, 68u) }.All(c => M(c.Item1).Opcode == 0x1f8 && Lit(M(c.Item1).Argument(0), c.Item2) && Glob(M(c.Item1).Argument(1), 0x2A2DE2) && Glob(M(c.Item1).Argument(2), 0x2A2DE3) && Lit(M(c.Item1).Argument(3), 0))
                && mm.Count(i => i.Opcode == 0x1f8) == 3 && !mm.Any(i => i.Opcode == 0x55 && i.Argument(0).Type == 3 && i.Argument(0).RawValue is 0x2A2DE2 or 0x2A2DE3),
                "DRAWMINIMAP creates kind0 66/67/68 at (32+10*W)x(32+10*H)");
            foreach (var s in scripts.Values.ToArray())
            {
                var ins = s.Script.Instructions;
                for (var k = 0; k < ins.Count; k++)
                {
                    var w = ins[k]; if (!(w.Opcode == 0x55 && w.ArgumentCount == 2 && Glob(w.Argument(0), 0x4287))) continue;
                    var h = k + 1 < ins.Count ? ins[k + 1] : null;
                    Require(w.Argument(1).Type == 0 && h != null && h.Opcode == 0x55 && Glob(h.Argument(0), 0x4288) && h.Argument(1).Type == 0, "authored map width write pairs with an immediately following literal height");
                    r.MinimapRecipes.Add((32 + 10 * unchecked((int)w.Argument(1).RawValue), 32 + 10 * unchecked((int)h!.Argument(1).RawValue)));
                }
            }
            foreach (var (w, h) in r.MinimapRecipes) foreach (var slot in new[] { 66, 67, 68 }) creator.PrepareOccurrence32(slot, w, h, 0, keys.Next(), false);
        }
        // DRAWCHP 0x249@0x418 loads divided 0x538C4[0x428B][local1] into slot 69, key -1, with local1 in {0,1,2} (literal movs @0x284/0x2DC/0x2FC by HP ratio);
        // the same SETCH/SETEN identity row copies make master columns 0..2 of 0x2D3018/0x2B10BC the only sources.
        var portraitIds = new List<int>();
        if (scripts.TryGetValue(DrawChp, out var drawChp))
        {
            var dp = drawChp.Script.Instructions; Sys4Instruction D(int o) => At972(drawChp.Script, o);
            Require(D(0x418).Opcode == 0x249 && D(0x418).Argument(1).RawValue == 69 && D(0x3D0).Opcode == 0x12c && D(0x3D0).Argument(1).RawValue == 0x538C4 && D(0x3D0).Argument(3).RawValue == 15 && D(0x3D0).Argument(4).Type == 9 && D(0x3D0).Argument(4).RawValue == 1
                && new[] { (0x284, 2u), (0x2DC, 1u), (0x2FC, 0u) }.All(c => D(c.Item1).Opcode == 0x55 && D(c.Item1).Argument(0).Type == 9 && D(c.Item1).Argument(0).RawValue == 1 && D(c.Item1).Argument(1).Type == 0 && D(c.Item1).Argument(1).RawValue == c.Item2)
                && dp.Count(i => i.Opcode == 0x55 && i.Argument(0).Type == 9 && i.Argument(0).RawValue == 1) == 3,
                "DRAWCHP loads divided portrait 0x538C4[unit][0..2] into slot 69");
            portraitIds = MasterColumn(c => c <= 2).Distinct().OrderBy(v => v).ToList();
        }
        foreach (var id in portraitIds) { if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.AppendUnprepared.Add(id); continue; } var prepared = prepareImage(id, true); r.Portraits++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Portrait, 0, id, true, 0, prepared)); yield return 0; }
        foreach (var id in spriteIds) { if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.AppendUnprepared.Add(id); continue; } var prepared = prepareKeyedImage(id, spriteKey); r.Sprites++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Sprite, 0, id, false, spriteKey, prepared)); yield return 0; }
        // FIELD 0x1F9@0x1BF0C reloads unit slot 142 from 0x538C4[global538C2][8] (0x12C@0x1BEC4, stride15) with key local542E=-1 (0x51@0x1BEF0).
        // Column8 of 0x538C4 is filled only by the same SETCH/SETEN row copies (verified above for column7), so its sources are master column8 literal writes.
        if (scripts.TryGetValue(Field, out var fieldScript))
        {
            var fi = fieldScript.Script.Instructions; Sys4Instruction F(int o) => At972(fieldScript.Script, o);
            Require(F(0x1BEC4).Opcode == 0x12c && F(0x1BEC4).Argument(0).Type == 12 && F(0x1BEC4).Argument(0).RawValue == 3 && F(0x1BEC4).Argument(1).RawValue == 0x538C4 && F(0x1BEC4).Argument(2).Type == 3 && F(0x1BEC4).Argument(2).RawValue == 0x538C2
                && F(0x1BEC4).Argument(3).RawValue == 15 && F(0x1BEC4).Argument(4).Type == 0 && F(0x1BEC4).Argument(4).RawValue == 8 && F(0x1BEF0).Opcode == 0x51 && F(0x1BEF0).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0x542E, 0, 1 })
                && F(0x1BF0C).Opcode == 0x1f9 && F(0x1BF0C).Argument(0).Type == 12 && F(0x1BF0C).Argument(0).RawValue == 3 && F(0x1BF0C).Argument(1).RawValue == 142 && F(0x1BF0C).Argument(2).Type == 9 && F(0x1BF0C).Argument(2).RawValue == 0x542E,
                "FIELD 0x1F9@0x1BF0C loads 0x538C4[538C2][8] into slot142 with key local542E=-1");
            // 669F skill area patterns: FIELD 0x1F9@0x18ED8 loads G3B1680[skill] (0x61@0x18EA0) into slot 42 with key local542C = -1 (0x51@0x18EBC), plain.
            // Image ids: literal writes into 0x3B1680..+1000 (SKINIT and mounted $n$SKINIT).
            Require(F(0x18EA0).Opcode == 0x61 && F(0x18EA0).Argument(0).Type == 12 && F(0x18EA0).Argument(0).RawValue == 3 && F(0x18EA0).Argument(1).RawValue == 0x3B1680
                && F(0x18EBC).Opcode == 0x51 && F(0x18EBC).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0x542C, 0, 1 })
                && F(0x18ED8).Opcode == 0x1f9 && F(0x18ED8).Argument(0).Type == 12 && F(0x18ED8).Argument(0).RawValue == 3 && F(0x18ED8).Argument(1).Type == 0 && F(0x18ED8).Argument(1).RawValue == 42
                && F(0x18ED8).Argument(2).Type == 9 && F(0x18ED8).Argument(2).RawValue == 0x542C,
                "FIELD 0x1F9@0x18ED8 loads skill area pattern 0x3B1680[skill] into slot 42 with key -1");
            foreach (var id in writes.Where(w => In(w.i.Argument(0).RawValue, 0x3B1680, 1000)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0).Distinct().OrderBy(v => v))
            {
                if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.AppendUnprepared.Add(id); continue; }
                if (loader != null && loader.HasVariant(id, 0u, false)) continue;
                var prepared = prepareImage(id, false); r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Map, 0x18ED8, id, false, 0, prepared)); yield return 0;
            }
            foreach (var id in MasterColumn(c => c == 8).Distinct().OrderBy(v => v))
            {
                if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.AppendUnprepared.Add(id); continue; }
                if (loader != null && loader.HasVariant(id, 0u, false)) continue;
                var prepared = prepareImage(id, false); r.Column8++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Column8, 0, id, false, 0u, prepared)); yield return 0;
            }
        }
        // Literal kind0 creations (0x1F8 slot/width/height/kind all int literals) in prepared FIELD-side closure scripts get one fresh occurrence per recipe not already pooled
        // (retired occurrences are physically re-created); kind1/2 targets and computed sizes stay explicit per consumer.
        r.TargetCreations+=PrepareLiteralCreations842(scripts,device,raster,sprite,creator,keys,r.LiteralCreations);
        if (r.TargetCreations > 0) device.Targets.SelectCurrent(-1);
        r.MapSummaryPixels = r.MapPixels; r.MapMilliseconds = mapWatch.Elapsed.TotalMilliseconds;
        if (!prepareBattle || !scripts.TryGetValue(Btl, out var btl)) { completed(r); yield break; }
        var bi = btl.Script.Instructions; Sys4Instruction B(int o) => At972(btl.Script, o);
        // BTL loads four literal images whose key operand is set to -1 by the immediately preceding `sub local,0,1` (0x1F9@0x1354 13360->64, 0x1F9@0x3E0C 13363->43,
        // 0x249@0x67EC 13366->192, 0x249@0x6824 13367->193). Key -1 is the plain (0) variant, 0x249 the divided loader. Only that proven pattern is prepared.
        var literal = 0;
        for (var k = 1; k < bi.Count; k++)
        {
            var x = bi[k]; if (!(x.Opcode is 0x1f9 or 0x249) || x.ArgumentCount != 3 || x.Argument(0).Type != 0 || x.Argument(2).Type != 9) continue; var q = bi[k - 1];
            var minusOne = q.Opcode == 0x51 && q.ArgumentCount == 3 && q.Argument(0).Type == 9 && q.Argument(0).RawValue == x.Argument(2).RawValue && q.Argument(1).Type == 0 && q.Argument(1).RawValue == 0 && q.Argument(2).Type == 0 && q.Argument(2).RawValue == 1;
            if (!minusOne) continue; var id = unchecked((int)x.Argument(0).RawValue); var divided = x.Opcode == 0x249; literal++;
            if (loader != null && loader.HasVariant(id, 0u, divided)) { r.BattleFacts.Add(new Fact(FactKind.BattleLiteral, x.ByteOffset, id, divided, 0, null)); continue; }
            var prepared = prepareImage(id, divided); r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.BattleLiteral, x.ByteOffset, id, divided, 0, prepared)); yield return 0;
        }
        Require(literal == 4, "BTL literal image loads with key -1 are exactly the four proven sites (" + literal + ")");
        // Battlers: BTL 0x1F9@0x6AF8/0x6BA0 load 0x538C4[F29C8[side]][c] (c = 11/12/13 by HP ratio, or 14) into slot 194+side with key -1 (preceding sub 0,1).
        // The SETCH/SETEN identity row copies make master columns c of 0x2D3018/0x2B10BC (stride 17) the only sources; their literal writes are prepared plain.
        Require(B(0x6A94).Opcode == 0x12c && B(0x6A94).Argument(1).RawValue == 0x538C4 && B(0x6A94).Argument(3).RawValue == 15 && B(0x6A94).Argument(4).Type == 9 && B(0x6A94).Argument(4).RawValue == 3
            && new[] { (0x69EC, 13u), (0x6A44, 12u), (0x6A64, 11u) }.All(c => B(c.Item1).Opcode == 0x55 && B(c.Item1).Argument(0).Type == 9 && B(c.Item1).Argument(0).RawValue == 3 && B(c.Item1).Argument(1).Type == 0 && B(c.Item1).Argument(1).RawValue == c.Item2)
            && B(0x6B3C).Opcode == 0x12c && B(0x6B3C).Argument(1).RawValue == 0x538C4 && B(0x6B3C).Argument(4).Type == 0 && B(0x6B3C).Argument(4).RawValue == 14
            && new[] { 0x6AF8, 0x6BA0 }.All(o => B(o).Opcode == 0x1f9 && B(o).Argument(0).Type == 12 && B(o).Argument(0).RawValue == 0 && B(o).Argument(2).Type == 9 && B(o).Argument(2).RawValue == 0xFF1)
            && new[] { 0x6ADC, 0x6B84 }.All(o => B(o).Opcode == 0x51 && B(o).Argument(0).RawValue == 0xFF1 && B(o).Argument(1).RawValue == 0 && B(o).Argument(2).RawValue == 1),
            "BTL 0x1F9@0x6AF8/0x6BA0 load 0x538C4[unit][11..14] with key -1 (local 3 in {13,12,11} by literal movs, or literal 14)");
        // 669I battler-image change (routine 0xC318, side loop local D = 0..1: 0x55@0xC32C, 0x5C@0xC368 D < 2): 0x223@0xCC8C composites into slot 0x2D + D
        // (0x50@0xCC54), whose 004862B0 target step re-creates an empty slot from reference slot36 (1024x576) with its kind (2); 0x1FA@0xCEF8/0xCF04 release
        // slots 45/46 at the routine's end, so one fresh kind2 occurrence per slot (recycled on release) with its queued composite destination.
        Require(B(0xC32C).Opcode == 0x55 && B(0xC32C).Arguments.Select(a => (a.Type, a.RawValue)).SequenceEqual(new[] { (9u, 0xDu), (0u, 0u) })
            && B(0xC368).Opcode == 0x5c && B(0xC368).Arguments.Select(a => (a.Type, a.RawValue)).SequenceEqual(new[] { (9u, 0xFEBu), (9u, 0xDu), (0u, 2u) })
            && B(0xCC54).Opcode == 0x50 && B(0xCC54).Arguments.Select(a => (a.Type, a.RawValue)).SequenceEqual(new[] { (9u, 0xFEDu), (0u, 0x2Du), (9u, 0xDu) })
            && B(0xCC8C).Opcode == 0x223 && B(0xCC8C).Argument(1).Type == 9 && B(0xCC8C).Argument(1).RawValue == 0xFED
            && B(0xCEF8).Opcode == 0x1fa && B(0xCEF8).Argument(0).RawValue == 0x2D && B(0xCF04).Opcode == 0x1fa && B(0xCF04).Argument(0).RawValue == 0x2E,
            "BTL 0x223@0xCC8C composites into slot 0x2D + side (side loop D < 2), released at 0xCEF8/0xCF04");
        foreach (var slot in new[] { 0x2D, 0x2E })
        {
            var queueKind=device.QueueHost.ShaderLevelB614<2?2:1;
            if (creator.HasOccurrenceRecipe(slot, 1024, 576, queueKind)) continue;
            var ck = keys.Next(); creator.PrepareOccurrence32(slot, 1024, 576, queueKind, ck, device.Profile.OpaqueCapability464);
            var ct = raster.PreparedTarget(ck); raster.SelectNativeTarget(ck, ct); sprite.PrepareSelectedDestinationForSetup(ck, ct);
            device.QueueHost.PrepareCreatedDestination(slot, ck); r.TargetCreations++;
        }
        device.Targets.SelectCurrent(-1);
        foreach (var id in MasterColumn(c => c is >= 11 and <= 14).Distinct().OrderBy(v => v))
        {
            if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, false)) continue;
            var prepared = prepareImage(id, false); r.Battlers++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Battler, 0, id, false, 0, prepared)); yield return 0;
        }
        // BTL 0x249@0x110C8 loads 0x538C4[unit][9] divided with key -1 (0x12C@0x11080 literal column 9; preceding sub 0,1); 669J: 0x249@0x11868 loads column 10
        // (0x12C@0x11820), not 9 - see below;
        // 972: an attack that two units make together (0x8F@0xD2C0 when 0x3B0AC8[skill] names a pair) loads the attacker's column 15 with 0x1F9@0x11E40 and its partner's
        // column 16 with 0x1F9@0x121B0, both plain with key -1. Each comes from 0x2D3018[642C9[2D2845]], and from 0x2B10BC[2A9B8B] where that cell is 0.
        Require(B(0x11080).Opcode == 0x12c && B(0x11080).Argument(1).RawValue == 0x538C4 && B(0x11080).Argument(3).RawValue == 15 && B(0x11080).Argument(4).Type == 0 && B(0x11080).Argument(4).RawValue == 9
            && B(0x110C8).Opcode == 0x249 && B(0x110C8).Argument(0).Type == 12 && B(0x110C8).Argument(0).RawValue == 0 && B(0x110AC).Opcode == 0x51 && B(0x110AC).Argument(1).RawValue == 0 && B(0x110AC).Argument(2).RawValue == 1,
            "BTL 0x249@0x110C8 loads 0x538C4[unit][9] divided with key -1");
        bool Cell(int at, uint table, uint column) => B(at) is var x && x.Opcode == 0x12c && x.Argument(1).Type == 3 && x.Argument(1).RawValue == table && x.Argument(3).Type == 0 && x.Argument(3).RawValue == 17 && x.Argument(4).Type == 0 && x.Argument(4).RawValue == column;
        bool Keep(int at) => B(at) is var x && x.Opcode == 0x55 && x.Argument(0).Type == 9 && x.Argument(0).RawValue == 0xFDA && x.Argument(1).Type == 12 && x.Argument(1).RawValue == 0;
        bool Shown(int minus, int at, uint slot) => B(minus).Opcode == 0x51 && B(minus).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0xFEB, 0, 1 }) && B(at) is var x && x.Opcode == 0x1f9
            && x.Argument(0).Type == 9 && x.Argument(0).RawValue == 0xFDA && x.Argument(1).Type == 0 && x.Argument(1).RawValue == slot && x.Argument(2).Type == 9 && x.Argument(2).RawValue == 0xFEB;
        Require(Cell(0x11CD0, 0x2B10BC, 15) && Keep(0x11CFC) && Cell(0x11D64, 0x2D3018, 15) && Cell(0x11DC8, 0x2D3018, 15) && Keep(0x11DF4) && Shown(0x11E24, 0x11E40, 0x2B)
            && Cell(0x12040, 0x2B10BC, 16) && Keep(0x1206C) && Cell(0x120D4, 0x2D3018, 16) && Cell(0x12138, 0x2D3018, 16) && Keep(0x12164) && Shown(0x12194, 0x121B0, 0x2C),
            "BTL 0x1F9@0x11E40/0x121B0 load master column 15/16 of 0x2D3018, or of 0x2B10BC where that is 0, plain with key -1 into slots 43/44");
        // 669F battle frame-sheet animations (BTANINIT kind != 0; offsets of the effective ENG_Patched BTL.BIN 8687a3d9…): 0x249@0x10BA4 loads G3B6E2B[family] divided with key local FED = -1 (0x51@0x10B88) after
        // the kind test 0x61@0x10AD4/0x5A@0x10AF0 (kind 1 takes 0x249@0x10B44 with literal key 0xFF00 instead; no authored kind-1 family exists, so it fails closed).
        Require(B(0x10AB8).Opcode == 0xa0 && B(0x10AD4).Opcode == 0x61 && B(0x10AD4).Argument(1).RawValue == 0x3B6E31 && B(0x10AF0).Opcode == 0x5a && B(0x10AF0).Argument(2).Type == 0 && B(0x10AF0).Argument(2).RawValue == 1
            && B(0x10B44).Opcode == 0x249 && B(0x10B44).Argument(2).Type == 0 && B(0x10B44).Argument(2).RawValue == 0xFF00
            && B(0x10B6C).Opcode == 0x61 && B(0x10B6C).Argument(1).RawValue == 0x3B6E2B && B(0x10B88).Opcode == 0x51 && B(0x10B88).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0xFED, 0, 1 })
            && B(0x10BA4).Opcode == 0x249 && B(0x10BA4).Argument(0).Type == 12 && B(0x10BA4).Argument(0).RawValue == 0 && B(0x10BA4).Argument(2).Type == 9 && B(0x10BA4).Argument(2).RawValue == 0xFED,
            "BTL loads frame-sheet families: kind 1 0x249@0x10B44 key 0xFF00, other kinds 0x249@0x10BA4 divided key -1");
        foreach (var anim in scripts.Values.Where(s => s.LogicalId.EndsWith("BTANINIT.BIN", StringComparison.OrdinalIgnoreCase)).SelectMany(s => new Kamidori.Runtime.Sys4BattleMovieCatalog(s.Script).ImageSources).Distinct().OrderBy(v => v.Resource))
        {
            Require(anim.Kind != 1, "kind-1 battle frame sheet " + anim.Resource + " (key 0xFF00 divided variant not prepared)");
            if (Sys4CanonicalScriptClosure.AppendUnmounted(anim.Resource, scripts)) { r.BattlerAppendUnprepared.Add(anim.Resource); continue; }
            if (loader != null && loader.HasVariant(anim.Resource, 0u, true)) continue;
            var prepared = prepareImage(anim.Resource, true); r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Column9, 0x10BA4, anim.Resource, true, 0, prepared)); yield return 0;
        }
        // 669J: BTL 0x249@0x11868 loads 0x538C4[F29C8[3B2BAD]][10] divided into slot 43 with key FEC = -1 (0x12C@0x11820 literal column 10, 0x51@0x1184C), reached
        // only when column 10 is non-zero (0x12C@0x116C4 + 0x5A@0x116F0); column 10 comes from the same SETCH/SETEN master row copies, so its sources are master column 10.
        Require(B(0x11820).Opcode == 0x12c && B(0x11820).Argument(1).RawValue == 0x538C4 && B(0x11820).Argument(3).RawValue == 15 && B(0x11820).Argument(4).Type == 0 && B(0x11820).Argument(4).RawValue == 10
            && B(0x1184C).Opcode == 0x51 && B(0x1184C).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0xFEC, 0, 1 })
            && B(0x11868).Opcode == 0x249 && B(0x11868).Argument(0).Type == 12 && B(0x11868).Argument(0).RawValue == 0 && B(0x11868).Argument(2).Type == 9 && B(0x11868).Argument(2).RawValue == 0xFEC,
            "BTL 0x249@0x11868 loads 0x538C4[unit][10] divided with key -1");
        foreach (var id in MasterColumn(c => c is 9 or 10).Distinct().OrderBy(v => v))
        {
            if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, true)) continue;
            var prepared = prepareImage(id, true); r.Column9Count++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Column9, 0, id, true, 0, prepared)); yield return 0;
        }
        foreach (var (site, column) in new[] { (0x11E40, 15u), (0x121B0, 16u) })
        foreach (var id in MasterColumn(c => c == column).Distinct().OrderBy(v => v))
        {
            if (Sys4CanonicalScriptClosure.AppendUnmounted(id, scripts)) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, false)) continue;
            var prepared = prepareImage(id, false); r.Column15Count++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Column15, site, id, false, 0, prepared)); yield return 0;
        }
        completed(r);
    }
    // Same source-derived ordinary literal creation/queue recipe, shared with
    // restored cold preparation. Caller restores selected target afterwards.
    internal static int PrepareLiteralCreations842(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalDeviceStack device,
        Sys4PreparedTargetRaster raster,Sys4PreparedSpriteRasterHost sprite,Sys4PreparedNativeSurfaceCreation creator,Sys4HostKeyCursor keys,
        SortedSet<(int,int,int,int)> recipes)
    {
        int targets=0;
        foreach (var s in scripts.Values.ToArray())
            foreach (var c in Sys4ScriptSources953.Plan968(s.Script).LiteralCreations)
            {
                var rc = (unchecked((int)c.Argument(0).RawValue), unchecked((int)c.Argument(1).RawValue), unchecked((int)c.Argument(2).RawValue), unchecked((int)c.Argument(3).RawValue));
                if (rc.Item1 < 0 || rc.Item1 >= 1000 || rc.Item2 <= 0 || rc.Item3 <= 0 || creator.HasOccurrenceRecipe(rc.Item1, rc.Item2, rc.Item3, rc.Item4) || !recipes.Add(rc)) continue;
                var ck = keys.Next(); creator.PrepareOccurrence32(rc.Item1, rc.Item2, rc.Item3, rc.Item4, ck, rc.Item4 != 0 && device.Profile.OpaqueCapability464);
                // Kind1/2 render targets follow the SC0000 helper recipe: selected native target plus the sprite's selected-destination setup.
                if (rc.Item4 != 0) {
                    var ct = raster.PreparedTarget(ck); raster.SelectNativeTarget(ck, ct); sprite.PrepareSelectedDestinationForSetup(ck, ct);device.QueueHost.PrepareCreatedDestination(rc.Item1,ck);targets++;
                    var queueKind=device.QueueHost.ShaderLevelB614<2?2:1;
                    if(rc.Item4!=queueKind&&!creator.HasOccurrenceRecipe(rc.Item1,rc.Item2,rc.Item3,queueKind))
                    {
                        var qk=keys.Next();creator.PrepareOccurrence32(rc.Item1,rc.Item2,rc.Item3,queueKind,qk,device.Profile.OpaqueCapability464);
                        var qt=raster.PreparedTarget(qk);raster.SelectNativeTarget(qk,qt);sprite.PrepareSelectedDestinationForSetup(qk,qt);device.QueueHost.PrepareCreatedDestination(rc.Item1,qk);targets++;
                    }
                }
            }
        return targets;
    }

}

}
