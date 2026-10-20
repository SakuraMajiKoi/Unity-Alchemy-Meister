using Kamidori.Scripting;

// In-player FIELD view drag (Sys4InputSnapshot only). FIELD's 50 ms callback (0x149F): a left press records its point (0x1638),
// a held move of more than 2 px (squared distance > 4) over a map entry (hit >= local 0x5338) or no entry starts the drag (0x332A),
// each later observed move adds (previous - current) * 100 / G4299 to the view globals G4291/G4292 (0x14F3..0x1578, clamped), and a
// release while dragging ends it without a click action (0x16E0 -> 0x3349). Every step waits for the callback's own 0x109 cursor read
// (and 0x108 button read for press/release) after the snapshot change. Bounded: throws instead of waiting indefinitely.
sealed class FieldDragDriver
{
    readonly int[] start; readonly int startDy, dragDy; readonly string label;
    int stage, mark, passes;
    internal readonly List<object> Events = new();
    internal bool Complete => stage == 6;
    internal FieldDragDriver(string label, int[] start, int startDy, int dragDy) { this.label = label; this.start = start; this.startDy = startDy; this.dragDy = dragDy; }
    internal void Step(Sys4Vm vm, List<Sys4Instruction> trace, int n)
    {
        if (Complete) return;
        if (++passes > 4000) throw new InvalidOperationException(label + " drag stage " + stage + " not advanced within 4000 passes");
        bool Since(uint op) => trace.Skip(mark).Any(x => x.Opcode == op);
        int G(uint g) => vm.TryGetGlobalInteger(g, out var v) ? v : int.MinValue;
        void Snap(bool down, int y) { vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true, down, false, false, start[0], y)); mark = trace.Count; }
        switch (stage)
        {
            case 0: Snap(false, start[1]); stage = 1; Events.Add(new { n, phase = "move", point = start }); break;
            case 1: if (Since(0x109) && Since(0x108)) { Snap(true, start[1]); stage = 2; Events.Add(new { n, phase = "press" }); } break;
            case 2: if (Since(0x108) && Since(0x109)) { Snap(true, start[1] - startDy); stage = 3; Events.Add(new { n, phase = "begin", y = start[1] - startDy, drag = vm.TryGetLocalInteger(0x2F4F, out var d) ? d : -1 }); } break;
            case 3: if (Since(0x109) && Since(0x108)) { var d = vm.TryGetLocalInteger(0x2F4F, out var dv) ? dv : -1; if (d != 1) throw new InvalidOperationException(label + " FIELD did not start its drag (local 0x2F4F=" + d + ")"); Snap(true, start[1] - startDy - dragDy); stage = 4; Events.Add(new { n, phase = "drag", y = start[1] - startDy - dragDy, view = new[] { G(0x4291), G(0x4292) } }); } break;
            case 4: if (Since(0x109) && Since(0x108)) { Snap(false, start[1] - startDy - dragDy); stage = 5; Events.Add(new { n, phase = "release", view = new[] { G(0x4291), G(0x4292) } }); } break;
            case 5: if (Since(0x108) && Since(0x109)) { var d = vm.TryGetLocalInteger(0x2F4F, out var dv) ? dv : -1; if (d != 0) throw new InvalidOperationException(label + " FIELD drag not ended (local 0x2F4F=" + d + ")"); stage = 6; Events.Add(new { n, phase = "done", view = new[] { G(0x4291), G(0x4292) } }); } break;
        }
    }
}
