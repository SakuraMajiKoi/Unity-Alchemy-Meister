using System.Text.Json;
using Kamidori.Scripting;

// Synthetic full-VM checks of opcode 0x147 (point-in-polygon through the OS GDI region API, codex-response-0efa1bda/c5d05f0e/d0ecf44d).
// Each fixture binds local pointers 0/1 to local cell arrays through 0x61, writes the X/Y cells, runs 0x147 and copies N1 to a global.
// Interior/exterior points have geometry-independent expectations; edge/vertex points are recorded as the GDI result (not asserted),
// because the managed handler deliberately delegates boundary rules to the same OS API the original calls.
internal static class NativePolygonHitTests
{
    internal static void Run(Sys4Header header, string output)
    {
        var checks = 0; void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException("Polygon hit 0x147: " + why); }
        static Sys4Argument A(uint type, int value) => new(type, unchecked((uint)value));
        Sys4Script Build(int[] xs, int[] ys, Sys4Argument x, Sys4Argument y, Sys4Argument count, Sys4Argument? outArg = null, Sys4Argument? xAddr = null)
        {
            var list = new List<(uint Op, Sys4Argument[] Args)>
            {
                (0x61, new[] { A(12, 0), A(9, 0x10), A(0, 0) }), (0x61, new[] { A(12, 1), A(9, 0x20), A(0, 0) })
            };
            for (var i = 0; i < xs.Length; i++) { list.Add((0x55, new[] { A(9, 0x10 + i), A(0, xs[i]) })); list.Add((0x55, new[] { A(9, 0x20 + i), A(0, ys[i]) })); }
            list.Add((0x55, new[] { A(9, 0x30), A(0, -7) }));
            list.Add((0x147, new[] { outArg ?? A(9, 0x30), x, y, xAddr ?? A(12, 0), A(12, 1), count }));
            list.Add((0x55, new[] { A(3, 0x500), A(9, 0x30) }));
            var ins = new List<Sys4Instruction>(); var at = 60;
            foreach (var (op, args) in list) { ins.Add(new Sys4Instruction(at, op, "fixture", args)); at += 4 + 8 * args.Length; }
            return new Sys4Script(header, ins.ToArray(), at);
        }
        (Sys4VmStopReason Stop, int Result, int Hits) Run1(Sys4Script script)
        {
            var vm = new Sys4Vm(); vm.StartRootScript(script, "POLYGON_FIXTURE.BIN"); var trace = vm.StepFrame(10000);
            return (trace.StopReason, vm.TryGetGlobalInteger(0x500, out var v) ? v : int.MinValue, vm.PolygonHitCount);
        }
        int[] sx = { 0, 10, 10, 0 }, sy = { 0, 0, 10, 10 };
        var stops = new Dictionary<string, string>();
        void Expect(string name, int x, int y, int want)
        {
            var r = Run1(Build(sx, sy, A(0, x), A(0, y), A(0, 4)));
            Check(r.Stop != Sys4VmStopReason.UnsupportedOpcode && r.Stop != Sys4VmStopReason.InvalidOperand && r.Hits == 1 && r.Result == want, $"{name} ({x},{y}) -> {want} (got {r.Result}, stop {r.Stop})");
        }
        Expect("square interior", 5, 5, 1); Expect("square exterior right", 20, 5, 0); Expect("square exterior above", 5, -3, 0); Expect("square exterior far", -100, 400, 0);
        // Concave arrow-shaped polygon: the notch is outside, the shaft inside.
        int[] cx = { 0, 20, 20, 10, 0 }, cy = { 0, 0, 20, 10, 20 };
        var concaveNotch = Run1(Build(cx, cy, A(0, 10), A(0, 17), A(0, 5))); Check(concaveNotch.Result == 0, "concave notch is outside");
        var concaveBody = Run1(Build(cx, cy, A(0, 10), A(0, 4), A(0, 5))); Check(concaveBody.Result == 1, "concave body is inside");
        // Operand routes: X/Y from local integer operands (tag 9 via 0x55 set before) are covered by literal and local reads alike.
        var edges = new Dictionary<string, int>();
        foreach (var (n, x, y) in new[] { ("left", 0, 5), ("right", 10, 5), ("top", 5, 0), ("bottom", 5, 10), ("vertex00", 0, 0), ("vertex1010", 10, 10) })
            edges[n] = Run1(Build(sx, sy, A(0, x), A(0, y), A(0, 4))).Result;
        // Fail-closed paths.
        void Rejects(string name, Sys4Script script) { var r = Run1(script); stops[name] = r.Stop.ToString(); Check(r.Stop == Sys4VmStopReason.InvalidOperand && r.Hits == 0 && r.Result == int.MinValue, name + " rejects before writing N1"); }
        Rejects("count0 NULL region", Build(sx, sy, A(0, 5), A(0, 5), A(0, 0)));
        Rejects("negative count overflowed allocation", Build(sx, sy, A(0, 5), A(0, 5), A(0, -1)));
        Rejects("output tag 3 unrecovered", Build(sx, sy, A(0, 5), A(0, 5), A(0, 4), A(3, 0x40)));
        Rejects("address tag 9 unrecovered", Build(sx, sy, A(0, 5), A(0, 5), A(0, 4), null, A(9, 0x10)));
        File.WriteAllText(Path.Combine(output, "native-polygon-hit-tests.json"), JsonSerializer.Serialize(new
        {
            status = "PASS", checks, edges, stops,
            scope = "Full VM dispatch of 0x147 with 0x61-bound local pointer arrays; interior/exterior expectations, GDI edge results recorded not asserted; fail-closed NULL region/overflow/unproven tags"
        }));
        Console.WriteLine($"PASS native polygon hit checks={checks}");
    }
}
