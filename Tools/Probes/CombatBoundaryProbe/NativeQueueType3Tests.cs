using System.Text.Json;
using Kamidori.Scripting;

// Synthetic checks for the managed type3 queue model against the research workstream's exact-binary instruction
// projections (Doc/Game Systems/Opcodes/type3-timing-codex-6421ea9d.../result.json, read-only) plus producer field maps.
static class NativeQueueType3Tests
{
    internal static void Run(string root, string output)
    {
        var checks = 0; var failures = new List<string>();
        void Check(bool ok, string label) { checks++; if (!ok) failures.Add(label); }
        var fixture = Path.Combine(root, "Doc/Game Systems/Opcodes/type3-timing-codex-6421ea9d96784c8d88981cbfdf45c615/result.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(fixture));
        Check(doc.RootElement.GetProperty("status").GetString() == "PASS_EXACT_BINARY_TYPE3_TIMING", "fixture status");
        int Signed(JsonElement e) => unchecked((int)e.GetInt64());
        var a = new[] { 128, -128, 256, 0 }; var b = new[] { 0, 128, 128, 128 };
        foreach (var sample in doc.RootElement.GetProperty("samples").EnumerateArray())
        {
            var q = new Sys4NativeQueueType3(); var c = q.Produce251(new[] { 90000, 14, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0 });
            c.Start4 = Signed(sample.GetProperty("start")); c.Delay8 = Signed(sample.GetProperty("delay")); c.DurationC = Signed(sample.GetProperty("duration"));
            for (var i = 0; i < 4; i++) { c.Start40[i] = a[i]; c.End50[i] = b[i]; }
            var r = q.Tick(c, unchecked((uint)sample.GetProperty("now").GetInt64()), sample.GetProperty("force").GetInt32() == 1);
            var res = sample.GetProperty("result"); var o = res.GetProperty("output").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var label = $"fixture start={c.Start4} delay={c.Delay8} now={sample.GetProperty("now").GetInt64()} force={sample.GetProperty("force").GetInt32()}";
            Check(new[] { r.Length, r.CenterX, r.CenterY, r.Angle }.SequenceEqual(o), label + " output");
            Check(r.Complete == res.GetProperty("completion").GetBoolean(), label + " completion");
            Check(c.DurationC == Signed(res.GetProperty("duration_after")), label + " duration after");
            Check((r.Complete ? 0 : 1) == res.GetProperty("pending").GetInt32(), label + " pending");
        }
        // Producer maps (486B90/4869E0): AIM 0x251 operands (90000,14,local14,23,100,512,204,0,512,204,100,500) with local14=20.
        {
            var q = new Sys4NativeQueueType3(); var c = q.Produce251(new[] { 90000, 14, 20, 23, 100, 512, 204, 0, 512, 204, 100, 500 });
            Check(c.Key == 90000 && c.Target10 == 14 && c.RangeStart14 == 20 && c.Count1C == 23 && c.Mode34 == 1 && c.Delay8 == 100 && c.DurationC == 500 && c.Start4 == 0
                && c.Start40.SequenceEqual(new[] { 100, 512, 204, 0 }) && c.End50.SequenceEqual(new[] { 0, 512, 204, 0 }), "0x251 field map (AIM operands)");
            c.Start4 = 77; var again = q.Produce251(new[] { 90000, 15, 21, 24, 1, 2, 3, 4, 5, 6, 7, 8 });
            Check(ReferenceEquals(again, c) && q.Commands.Count == 1 && c.Start4 == 0 && c.Target10 == 15, "duplicate key edits the existing node in place");
            var d = q.Produce250(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
            Check(d.Mode34 == 0 && d.Delay8 == 9 && d.DurationC == 10 && d.Start40.SequenceEqual(new[] { 5, 0, 0, 6 }) && d.End50.SequenceEqual(new[] { 7, 0, 0, 8 }) && q.Commands.Count == 2, "0x250 field map (mode0)");
            // AIM's first tick: lazy start from the manager clock; pre-delay ratio -100/500 is not dyadic -> fail closed (557C30 rounding unrecovered).
            var aim = new Sys4NativeQueueType3(); var cc = aim.Produce251(new[] { 90000, 14, 20, 23, 100, 512, 204, 0, 512, 204, 100, 500 });
            string? why = null; try { aim.Tick(cc, 40000u, false); } catch (NotSupportedException e) { why = e.Message; }
            Check(cc.Start4 == 40000 && why != null && why.Contains("exactly representable"), "AIM non-dyadic ratio fails closed after the lazy start");
            var done = aim.Tick(cc, 40600u, false);
            Check(done.Complete && done.Length == 0 && done.CenterX == 512 && done.CenterY == 204 && cc.DurationC == 0, "AIM endpoint at signed end selects end words and clears duration");
        }
        File.WriteAllText(Path.Combine(output, "native-queue-type3-tests.json"), JsonSerializer.Serialize(new { status = failures.Count == 0 ? "PASS" : "FAIL", checks, failures }));
        if (failures.Count != 0) throw new InvalidOperationException("Native queue type3: " + string.Join("; ", failures.Take(5)));
        Console.WriteLine($"PASS native queue type3 checks={checks}");
    }
}
