using Kamidori.Scripting;

// In-player click driver over an authored 0x12E rectangle table (Sys4InputSnapshot only; no desktop input).
// Each click: move the cursor to the chosen point, wait until the script's own 0x12E sampled exactly that hit point and reported the
// expected entry, press, release only after a 0x108 button read executed after the press, and (for the next click) press again only
// after a 0x108 read sampled the release. Bounded: throws instead of waiting indefinitely.
sealed class TableClickDriver
{
    readonly int expected, clicks, originX, originY; readonly int[] point; readonly string label;
    int stage, mark, passes, done;
    internal readonly List<object> Events = new();
    internal bool Complete => stage == 4;
    internal TableClickDriver(string label, int[] point, int expectedEntry, int clickCount, int hitOriginX = 0, int hitOriginY = 0)
    { this.label = label; this.point = point; expected = expectedEntry; clicks = clickCount; originX = hitOriginX; originY = hitOriginY; }
    internal void Step(Sys4Vm vm, List<Sys4Instruction> trace, int n)
    {
        if (Complete) return;
        if (++passes > 4000) throw new InvalidOperationException(label + " click stage " + stage + " not advanced within 4000 passes");
        bool Since(uint op) => trace.Skip(mark).Any(x => x.Opcode == op);
        void Snap(bool down) => vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true, down, false, false, point[0], point[1]));
        switch (stage)
        {
            case 0: Snap(false); mark = trace.Count; stage = 1; Events.Add(new { n, phase = "move", point, expected }); break;
            case 1:
                if (Since(0x12e) && vm.LastRectangleHitX == point[0] - originX && vm.LastRectangleHitY == point[1] - originY)
                {
                    if (vm.LastRectangleHitResult != expected) throw new InvalidOperationException(label + " 0x12E reports entry " + vm.LastRectangleHitResult + " instead of " + expected);
                    Snap(true); mark = trace.Count; stage = 2; Events.Add(new { n, phase = "press", click = done + 1 });
                }
                break;
            case 2: if (Since(0x108)) { Snap(false); mark = trace.Count; stage = 3; done++; Events.Add(new { n, phase = "release", click = done }); } break;
            case 3:
                if (Since(0x108))
                {
                    if (done < clicks) { Snap(true); mark = trace.Count; stage = 2; Events.Add(new { n, phase = "press", click = done + 1 }); }
                    else { stage = 4; Events.Add(new { n, phase = "done" }); }
                }
                break;
        }
    }
}
