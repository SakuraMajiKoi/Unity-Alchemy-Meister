#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 6 (second part of Doc/ProductionActivationInventory.md step 5): the FIELD and first-battle image/creation planner over the prepared
// closure, in the canonical route's order: SETMAPTEX map/layer/object textures (+ READICON column 6) -> DRAWMINIMAP size recipes -> DRAWCHP portraits (columns 0..2,
// divided) -> DRAWCH unit sprites (column 7, key 0xFF00) -> FIELD slot142 column 8 -> literal 0x1F8 creations -> BTL literal key -1 sites -> BTL battlers
// (columns 11..14) -> BTL column 9 (divided) and master column 15. Image ids come only from literal 0x55 writes in prepared closure scripts; every load site they feed
// is checked structurally (fails closed). Append-namespace ids (nonzero high byte) are not mounted cold and are reported unprepared.
internal sealed class Sys4CanonicalMapImages
{
    internal const int SetMapTex = 17553, ReadIcon = 17496, DrawCh = 17493, DrawMiniMap = 17523, DrawChp = 13362, Field = 17735, Btl = 17551;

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

    internal static Sys4CanonicalMapImages Prepare(IReadOnlyDictionary<int, Sys4ResolvedScript> scripts, Sys4CanonicalDeviceStack device, Sys4PreparedTargetRaster raster, Sys4PreparedSpriteRasterHost sprite,
        Sys4PreparedNativeSurfaceCreation creator, Sys4PreparedCachedImageLoader? loader, Func<int, bool, Sys4NativeImageRgba> prepareImage, Func<int, uint, Sys4NativeImageRgba> prepareKeyedImage,
        Sys4HostKeyCursor keys, bool prepareBattle)
    {
        var r = new Sys4CanonicalMapImages();
        if (!scripts.TryGetValue(SetMapTex, out var setMapTex)) return r;
        r.MapPrepared = true;
        var sm = setMapTex.Script.Instructions; Sys4Instruction At(int o) => sm.Single(i => i.ByteOffset == o);
        bool Load(Sys4Instruction i, int op, int a0type, uint a0, int slotType, uint slot) => i.Opcode == op && i.ArgumentCount == 3 && i.Argument(0).Type == a0type && i.Argument(0).RawValue == a0 && i.Argument(1).Type == slotType && (slotType != 0 || i.Argument(1).RawValue == slot);
        bool Lookup(int o, uint b) => At(o).Opcode == 0x61 && At(o).Argument(1).Type == 3 && At(o).Argument(1).RawValue == b;
        Require(Load(At(0x58), 0x1f9, 3, 0x140414, 0, 62) && Load(At(0x90), 0x1f9, 3, 0x140415, 0, 63) && Load(At(0xC8), 0x1f9, 0, 13360, 0, 64) && Load(At(0x100), 0x1f9, 0, 17566, 0, 65) && At(0x320).Argument(2).RawValue == 20
            && Lookup(0x358, 0x140432) && Lookup(0x3AC, 0x140432) && Lookup(0x47C, 0x2A3629) && At(0x400).Opcode == 0x1f9 && At(0x4D0).Opcode == 0x1f9 && At(0x55C).Argument(2).RawValue == 50 && Lookup(0x594, 0x1404AA)
            && Lookup(0x650, 0x2A363E) && Lookup(0x688, 0x2A363E) && At(0x6C0).Opcode == 0x249 && At(0x7CC).Opcode == 0x1f9 && At(0x804).Opcode == 0x1f9,
            "SETMAPTEX authors map 0x140414/5->62/63, literals 13360/17566, layer loop 1..19 over 0x140432 (alternate 0x2A3629) into 82+i, 0x249 object textures from 0x2A363E[0x1404AA[k]], guarded append 282/283");
        // Table extents end at the next authored indexed base (0x2A363E, 0x2A36A2 per the effective 0x61 base inventory).
        bool In(uint g, uint lo, uint count) => g >= lo && g < lo + count;
        var writes = scripts.Values.ToArray().SelectMany(s => s.Script.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(1).Type == 0).Select(i => (s.Script, i))).ToArray();
        IEnumerable<int> MasterColumn(Func<uint, bool> column) => writes.Where(w => w.i.Argument(0).RawValue is var g && (g >= 0x2B10BC && g < 0x2B570C && column((g - 0x2B10BC) % 17) || g >= 0x2D3018 && g < 0x2DB4E8 && column((g - 0x2D3018) % 17)))
            .Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0);
        var plain = writes.Where(w => In(w.i.Argument(0).RawValue, 0x140414, 2) || In(w.i.Argument(0).RawValue, 0x140433, 19) || In(w.i.Argument(0).RawValue, 0x2A3629, 0x2A363E - 0x2A3629)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0).Concat(new[] { 13360, 17566 });
        // READICON (called by SETMAPTEX and DRAWCHP after literal FD42D=6) loads 0x2D3018[0x642C9[..]][FD42D] or 0x2B10BC[0x2A9B8B][FD42D] (stride17) into slot FD437, key -1;
        // reload skipped when 0x216 reports the same resource. Image ids: literal writes into column6 of either table (extent to the next indexed base 0x2DB4E8/0x2B570C).
        if (scripts.TryGetValue(ReadIcon, out var readIcon))
        {
            var ri = readIcon.Script.Instructions;
            Require(ri.Count == 15 && ri.Single(i => i.ByteOffset == 0x1B0) is var rl && rl.Opcode == 0x1f9 && rl.Argument(1).Type == 3 && rl.Argument(1).RawValue == 0xFD437
                && ri.Count(i => i.Opcode == 0x12c && i.Argument(4).Type == 3 && i.Argument(4).RawValue == 0xFD42D && i.Argument(3).RawValue == 17 && (i.Argument(1).RawValue == 0x2D3018 || i.Argument(1).RawValue == 0x2B10BC)) == 3
                && scripts.Values.SelectMany(s => s.Script.Instructions.Select((x, k) => (s, x, k))).Where(t => t.x.Opcode == 3 && t.x.ArgumentCount == 1 && t.x.Argument(0).Type == 0 && t.x.Argument(0).RawValue == ReadIcon)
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
        var objects = writes.Where(w => In(w.i.Argument(0).RawValue, 0x2A363E, 0x2A36A2 - 0x2A363E)).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0);
        var mapWatch = System.Diagnostics.Stopwatch.StartNew();
        foreach (var (ids, divided) in new[] { (plain, false), (objects, true) })
            foreach (var id in ids.Distinct().OrderBy(x => x))
            {
                if ((id >> 24) != 0) { r.AppendUnprepared.Add(id); continue; }
                var prepared = prepareImage(id, divided); r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Map, 0, id, divided, 0, prepared));
            }
        // DRAWMINIMAP (called by FIELD) creates kind0 slots 66/67/68 sized 32+10*global4287 by 32+10*global4288. Map sizes: every literal 0x55 global4287 write in prepared scripts
        // is immediately followed by its literal global4288 write (MPINIT pairs); one fresh occurrence per authored size and slot (retired ones are re-created).
        if (scripts.TryGetValue(DrawMiniMap, out var miniMap))
        {
            var mm = miniMap.Script.Instructions; Sys4Instruction M(int o) => mm.Single(i => i.ByteOffset == o);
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
            var dp = drawChp.Script.Instructions; Sys4Instruction D(int o) => dp.Single(i => i.ByteOffset == o);
            Require(D(0x418).Opcode == 0x249 && D(0x418).Argument(1).RawValue == 69 && D(0x3D0).Opcode == 0x12c && D(0x3D0).Argument(1).RawValue == 0x538C4 && D(0x3D0).Argument(3).RawValue == 15 && D(0x3D0).Argument(4).Type == 9 && D(0x3D0).Argument(4).RawValue == 1
                && new[] { (0x284, 2u), (0x2DC, 1u), (0x2FC, 0u) }.All(c => D(c.Item1).Opcode == 0x55 && D(c.Item1).Argument(0).Type == 9 && D(c.Item1).Argument(0).RawValue == 1 && D(c.Item1).Argument(1).Type == 0 && D(c.Item1).Argument(1).RawValue == c.Item2)
                && dp.Count(i => i.Opcode == 0x55 && i.Argument(0).Type == 9 && i.Argument(0).RawValue == 1) == 3,
                "DRAWCHP loads divided portrait 0x538C4[unit][0..2] into slot 69");
            portraitIds = MasterColumn(c => c <= 2).Distinct().OrderBy(v => v).ToList();
        }
        foreach (var id in portraitIds) { if ((id >> 24) != 0) { r.AppendUnprepared.Add(id); continue; } var prepared = prepareImage(id, true); r.Portraits++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Portrait, 0, id, true, 0, prepared)); }
        foreach (var id in spriteIds) { if ((id >> 24) != 0) { r.AppendUnprepared.Add(id); continue; } var prepared = prepareKeyedImage(id, spriteKey); r.Sprites++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Sprite, 0, id, false, spriteKey, prepared)); }
        // FIELD 0x1F9@0x1BF0C reloads unit slot 142 from 0x538C4[global538C2][8] (0x12C@0x1BEC4, stride15) with key local542E=-1 (0x51@0x1BEF0).
        // Column8 of 0x538C4 is filled only by the same SETCH/SETEN row copies (verified above for column7), so its sources are master column8 literal writes.
        if (scripts.TryGetValue(Field, out var fieldScript))
        {
            var fi = fieldScript.Script.Instructions; Sys4Instruction F(int o) => fi.Single(i => i.ByteOffset == o);
            Require(F(0x1BEC4).Opcode == 0x12c && F(0x1BEC4).Argument(0).Type == 12 && F(0x1BEC4).Argument(0).RawValue == 3 && F(0x1BEC4).Argument(1).RawValue == 0x538C4 && F(0x1BEC4).Argument(2).Type == 3 && F(0x1BEC4).Argument(2).RawValue == 0x538C2
                && F(0x1BEC4).Argument(3).RawValue == 15 && F(0x1BEC4).Argument(4).Type == 0 && F(0x1BEC4).Argument(4).RawValue == 8 && F(0x1BEF0).Opcode == 0x51 && F(0x1BEF0).Arguments.Select(x => x.RawValue).SequenceEqual(new uint[] { 0x542E, 0, 1 })
                && F(0x1BF0C).Opcode == 0x1f9 && F(0x1BF0C).Argument(0).Type == 12 && F(0x1BF0C).Argument(0).RawValue == 3 && F(0x1BF0C).Argument(1).RawValue == 142 && F(0x1BF0C).Argument(2).Type == 9 && F(0x1BF0C).Argument(2).RawValue == 0x542E,
                "FIELD 0x1F9@0x1BF0C loads 0x538C4[538C2][8] into slot142 with key local542E=-1");
            foreach (var id in MasterColumn(c => c == 8).Distinct().OrderBy(v => v))
            {
                if ((id >> 24) != 0) { r.AppendUnprepared.Add(id); continue; }
                if (loader != null && loader.HasVariant(id, 0u, false)) continue;
                var prepared = prepareImage(id, false); r.Column8++; r.MapPixels += (long)prepared.Width * prepared.Height; r.MapFacts.Add(new Fact(FactKind.Column8, 0, id, false, 0u, prepared));
            }
        }
        // Literal kind0 creations (0x1F8 slot/width/height/kind all int literals) in prepared FIELD-side closure scripts get one fresh occurrence per recipe not already pooled
        // (retired occurrences are physically re-created); kind1/2 targets and computed sizes stay explicit per consumer.
        foreach (var s in scripts.Values.ToArray())
            foreach (var c in s.Script.Instructions.Where(i => i.Opcode == 0x1f8 && i.ArgumentCount == 4 && i.Arguments.All(x => x.Type == 0) && i.Argument(3).RawValue <= 2))
            {
                var rc = (unchecked((int)c.Argument(0).RawValue), unchecked((int)c.Argument(1).RawValue), unchecked((int)c.Argument(2).RawValue), unchecked((int)c.Argument(3).RawValue));
                if (rc.Item1 < 0 || rc.Item1 >= 1000 || rc.Item2 <= 0 || rc.Item3 <= 0 || creator.HasOccurrenceRecipe(rc.Item1, rc.Item2, rc.Item3, rc.Item4) || !r.LiteralCreations.Add(rc)) continue;
                var ck = keys.Next(); creator.PrepareOccurrence32(rc.Item1, rc.Item2, rc.Item3, rc.Item4, ck, rc.Item4 != 0 && device.Profile.OpaqueCapability464);
                // Kind1/2 render targets follow the SC0000 helper recipe: selected native target plus the sprite's selected-destination setup.
                if (rc.Item4 != 0) { var ct = raster.PreparedTarget(ck); raster.SelectNativeTarget(ck, ct); sprite.PrepareSelectedDestinationForSetup(ck, ct); r.TargetCreations++; }
            }
        if (r.TargetCreations > 0) device.Targets.SelectCurrent(-1);
        r.MapSummaryPixels = r.MapPixels; r.MapMilliseconds = mapWatch.Elapsed.TotalMilliseconds;
        if (!prepareBattle || !scripts.TryGetValue(Btl, out var btl)) return r;
        var bi = btl.Script.Instructions; Sys4Instruction B(int o) => bi.Single(i => i.ByteOffset == o);
        // BTL loads four literal images whose key operand is set to -1 by the immediately preceding `sub local,0,1` (0x1F9@0x1354 13360->64, 0x1F9@0x3E0C 13363->43,
        // 0x249@0x67EC 13366->192, 0x249@0x6824 13367->193). Key -1 is the plain (0) variant, 0x249 the divided loader. Only that proven pattern is prepared.
        var literal = 0;
        for (var k = 1; k < bi.Count; k++)
        {
            var x = bi[k]; if (!(x.Opcode is 0x1f9 or 0x249) || x.ArgumentCount != 3 || x.Argument(0).Type != 0 || x.Argument(2).Type != 9) continue; var q = bi[k - 1];
            var minusOne = q.Opcode == 0x51 && q.ArgumentCount == 3 && q.Argument(0).Type == 9 && q.Argument(0).RawValue == x.Argument(2).RawValue && q.Argument(1).Type == 0 && q.Argument(1).RawValue == 0 && q.Argument(2).Type == 0 && q.Argument(2).RawValue == 1;
            if (!minusOne) continue; var id = unchecked((int)x.Argument(0).RawValue); var divided = x.Opcode == 0x249; literal++;
            if (loader != null && loader.HasVariant(id, 0u, divided)) { r.BattleFacts.Add(new Fact(FactKind.BattleLiteral, x.ByteOffset, id, divided, 0, null)); continue; }
            var prepared = prepareImage(id, divided); r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.BattleLiteral, x.ByteOffset, id, divided, 0, prepared));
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
        foreach (var id in MasterColumn(c => c is >= 11 and <= 14).Distinct().OrderBy(v => v))
        {
            if ((id >> 24) != 0) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, false)) continue;
            var prepared = prepareImage(id, false); r.Battlers++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Battler, 0, id, false, 0, prepared));
        }
        // BTL 0x249@0x110C8/0x11868 load 0x538C4[unit][9] divided with key -1 (0x12C@0x11080 literal column 9; preceding sub 0,1);
        // BTL 0x1F9@0x11E40/0x121B0 load master 0x2D3018[642C9[2D2845]][15] (0x12C@0x11DC8 stride 17 column 15) plain with key -1.
        Require(B(0x11080).Opcode == 0x12c && B(0x11080).Argument(1).RawValue == 0x538C4 && B(0x11080).Argument(3).RawValue == 15 && B(0x11080).Argument(4).Type == 0 && B(0x11080).Argument(4).RawValue == 9
            && B(0x110C8).Opcode == 0x249 && B(0x110C8).Argument(0).Type == 12 && B(0x110C8).Argument(0).RawValue == 0 && B(0x110AC).Opcode == 0x51 && B(0x110AC).Argument(1).RawValue == 0 && B(0x110AC).Argument(2).RawValue == 1
            && B(0x11DC8).Opcode == 0x12c && B(0x11DC8).Argument(1).RawValue == 0x2D3018 && B(0x11DC8).Argument(3).RawValue == 17 && B(0x11DC8).Argument(4).Type == 0 && B(0x11DC8).Argument(4).RawValue == 15
            && B(0x11E40).Opcode == 0x1f9 && B(0x11E24).Opcode == 0x51 && B(0x11E24).Argument(1).RawValue == 0 && B(0x11E24).Argument(2).RawValue == 1,
            "BTL 0x249@0x110C8 loads 0x538C4[unit][9] divided, 0x1F9@0x11E40 loads master 0x2D3018[row][15] plain, both with key -1");
        foreach (var id in MasterColumn(c => c == 9).Distinct().OrderBy(v => v))
        {
            if ((id >> 24) != 0) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, true)) continue;
            var prepared = prepareImage(id, true); r.Column9Count++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Column9, 0, id, true, 0, prepared));
        }
        foreach (var id in writes.Where(w => w.i.Argument(0).RawValue is var g && g >= 0x2D3018 && g < 0x2DB4E8 && (g - 0x2D3018) % 17 == 15).Select(w => unchecked((int)w.i.Argument(1).RawValue)).Where(v => v > 0).Distinct().OrderBy(v => v))
        {
            if ((id >> 24) != 0) { r.BattlerAppendUnprepared.Add(id); continue; }
            if (loader != null && loader.HasVariant(id, 0u, false)) continue;
            var prepared = prepareImage(id, false); r.Column15Count++; r.MapPixels += (long)prepared.Width * prepared.Height; r.BattleFacts.Add(new Fact(FactKind.Column15, 0, id, false, 0, prepared));
        }
        return r;
    }
}

}
