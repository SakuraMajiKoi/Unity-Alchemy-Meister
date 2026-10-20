using Kamidori.Scripting;

// In-player FIELD keyboard focus approach through the native keyboard owner (Sys4NativeDeviceInput virtual-key levels/edges only). FIELD's selection setup (0x1752) registers
// joy callbacks 0..10 (0xFB; 10 = the neutral slot, action count 10). Its 50 ms mouse callback runs 0xFF (held-level snapshot)
// and 0x100 (dispatch held bits ascending, or the neutral slot for an empty mask) every second tick (0x171B..0x1750).
// Each handler acts only while local 0x2F5A is 0 (jcc 2F5A,-1,work); actions 4/5/7 then lock it to 1 and the neutral callback
// (0x1B20) clears it, so they act once per press, while the directions 0..3 do not lock and repeat while held.
// Actions 0..3 move the focus local 0x2F57; inside the map entries [local 0x5338, local 0x2EE4) through the geometric step
// 0x1B91, which scrolls the view globals G4291/G4292 itself when the new entry leaves it (0x1EEB..0x1FA3, clamped); action 4
// (0x1AD4) confirms a map entry. The direction of each action is not assumed: it is learned from the focus cell change after one
// press each, then the focus is stepped greedily (Manhattan distance on map cells) to the target entry and confirmed.
// A press holds one bit until FIELD's own 0x100 has executed after the snapshot change, then releases it and waits for one
// further 0x100 (the neutral dispatch) before the next press. Bounded: throws instead of waiting indefinitely or on no progress.
sealed class FieldKeyDriver
{
    readonly string label; readonly IReadOnlyList<int> targets; readonly IReadOnlyDictionary<int, int[]> cells; readonly Sys4NativeDeviceInput keys; readonly Func<Sys4Vm, int[]> actorCell; int targetAt;
    int target => targets[targetAt];
    readonly Dictionary<int, int[]> learned = new();
    int stage, mark, passes, pending = -1, presses, confirms, stalls; bool released; int lastKey = -1;
    int[]? before, settleFrom; int beforeFocus, dispatchMark, settle;
    internal readonly List<object> Events = new();
    internal bool Complete => stage == 3; // stage 4 = waiting for the move to settle
    internal int Confirms => confirms;
    internal int ConfirmTraceIndex { get; private set; } = -1;
    // targets: candidate entries in preference order, with their FIELD cells fixed at planning time. FIELD itself decides: a confirm it refuses (0x483B leaves local 0x2F60 = 0) or a
    // target the learned directions cannot approach moves on to the next candidate; running out of candidates throws.
    internal FieldKeyDriver(string label, IReadOnlyList<int> targets, IReadOnlyDictionary<int, int[]> cells, Sys4NativeDeviceInput keys, Func<Sys4Vm, int[]> actorCell)
    { if (targets.Count == 0) throw new ArgumentException("no candidate"); this.label = label; this.targets = targets; this.cells = cells; this.keys = keys; this.actorCell = actorCell; }
    internal int AcceptedTarget { get; private set; } = -1;
    internal bool AttackEntered { get; private set; }
    internal Func<int, bool>? attackEntered; // set by the route: did SELACT run since this trace index?
    internal readonly List<int> RefusedTargets = new();
    void NextTarget(string why)
    {
        RefusedTargets.Add(target); Events.Add(new { phase = "skip", target, why });
        if (++targetAt >= targets.Count) throw new InvalidOperationException(label + " no candidate accepted (" + why + "; refused " + string.Join(",", RefusedTargets) + ")");
        stage = 1; stalls = 0; presses = 0;
    }

    static int Focus(Sys4Vm vm) => vm.TryGetLocalInteger(0x2F57, out var f) ? f : int.MinValue;
    // FIELD's keyboard cursor is a free map-cell cursor (local 0x2F77, 0x2F78); the focus entry follows it when it lands on an entry.
    static int[] Cursor(Sys4Vm vm) => new[] { vm.TryGetLocalInteger(0x2F77, out var x) ? x : int.MinValue, vm.TryGetLocalInteger(0x2F78, out var y) ? y : int.MinValue };
    static int G(Sys4Vm vm, uint g) => vm.TryGetGlobalInteger(g, out var v) ? v : int.MinValue;

    internal void Step(Sys4Vm vm, List<Sys4Instruction> trace, int n)
    {
        if (Complete) return;
        if (++passes > 20000) throw new InvalidOperationException(label + " stage " + stage + " not advanced within 20000 passes");
        int CdSince() => trace.Skip(mark).Count(x => x.Opcode == 0xCD);
        int DispatchSince() => trace.Skip(mark).Count(x => x.Opcode == 0x100);
        if (pending >= 0)
        {
            if (!released)
            {
                if (DispatchSince() < 1) return;
                Release(vm); released = true; dispatchMark = trace.Count; return;
            }
            // A confirm may leave the selection loop (no further 0x100): accept 400 instructions after the release instead.
            if (trace.Skip(dispatchMark).All(x => x.Opcode != 0x100) && !(pending == 4 && trace.Count - dispatchMark > 400)) return;
            var focus = Focus(vm); var cell = Cursor(vm);
            int L(uint k) => vm.TryGetLocalInteger(k, out var lv) ? lv : int.MinValue;
            // Handler entry points as byte offsets (word label * 4 + 0x3C header): 0x179C..0x1B49 -> 0x5EAC..0x6D60; confirm 0x1ADC -> 0x6BAC, 0x24DF -> 0x93B8.
            var handlers = trace.Skip(mark).Where(x => x.ByteOffset is (>= 0x5EAC and < 0x6D60) or 0x93B8 or 0x12128).Select(x => x.ByteOffset).Distinct().Take(16).ToArray();
            Events.Add(new { n, phase = pending == 4 ? "confirm" : "step", target, action = pending, virtualKey = lastKey, focusBefore = beforeFocus, focus, cell, view = new[] { G(vm, 0x4291), G(vm, 0x4292) },
                enabled2F5A = L(0x2F5A), moveOk2F60 = L(0x2F60), cell2F77 = L(0x2F77), cell2F78 = L(0x2F78),
                terrain40CD = L(0x2F77) >= 0 && L(0x2F78) >= 0 ? L((uint)(0x40CD + L(0x2F78) * 27 + L(0x2F77))) : int.MinValue, entry4B62 = L(0x4B62),
                path = pending == 4 ? trace.Skip(mark).Where(x => x.ByteOffset >= 0x12128 && x.ByteOffset < 0x12C00).Select(x => x.ByteOffset).Take(80).ToArray() : null,
                scratch = pending == 4 ? Enumerable.Range(0x542B, 9).Select(k => L((uint)k)).ToArray() : null, g428A = G(vm, 0x428A), traceCount = trace.Count, mapFirst5338 = L(0x5338), count2EE4 = L(0x2EE4), cdSince = CdSince(), dispatches = DispatchSince(), handlers, opcodes = trace.Skip(mark).Select(x => x.Opcode).Distinct().Take(40).ToArray() });
            if (pending != 4 && before != null && cell != null && !learned.ContainsKey(pending))
                learned[pending] = new[] { cell[0] - before[0], cell[1] - before[1] };
            pending = -1;
            if (stage == 2)
            {
                // Accepted when the actor's own cell (participant arrays) became the target cell; FIELD resets local 0x2F60 after an accepted move,
                // so 0x2F60 alone does not tell a refusal. A refused confirm leaves the actor where it was.
                // The move animation can still be running: settle (stage 4) until the actor's cell is the target or a bounded number of passes passed.
                var moved = actorCell(vm); var want = cells[target];
                if (moved[0] == want[0] && moved[1] == want[1]) { AcceptedTarget = target; stage = 3; }
                else { stage = 4; settle = 0; settleFrom = moved; }
            }
            return;
        }
        if (stage == 4)
        {
            var moved = actorCell(vm); var want = cells[target];
            if (moved[0] == want[0] && moved[1] == want[1]) { AcceptedTarget = target; stage = 3; Events.Add(new { n, phase = "settled", target, after = settle, from = settleFrom }); return; }
            // Enter on an attackable enemy cell opens the attack forecast instead of a move (FIELD 0x3205 -> SELACT.BIN).
            if (attackEntered != null && attackEntered(ConfirmTraceIndex)) { AcceptedTarget = target; AttackEntered = true; stage = 3; Events.Add(new { n, phase = "attack", target, after = settle }); return; }
            // 3000 passes without reaching the target: a refusal (the actor did not move) or a stop elsewhere.
            if (++settle > 3000) NextTarget("actor did not reach the target within 3000 passes (at " + moved[0] + "," + moved[1] + ", started at " + settleFrom![0] + "," + settleFrom[1] + ")");
            return;
        }
        // Handlers act only while local 0x2F5A is 0 (a selecting Enter/Space leaves it locked until the neutral callback clears it).
        if (vm.TryGetLocalInteger(0x2F5A, out var lockValue) && lockValue != 0) return;
        var now = Focus(vm); var at = Cursor(vm); var goal = cells[target];
        if (stage == 0)
        {
            var untried = Enumerable.Range(0, 4).FirstOrDefault(a => !learned.ContainsKey(a), -1);
            if (untried >= 0) { Press(vm, trace, untried, now, at); return; }
            stage = 1;
        }
        if (stage == 1)
        {
            if (now == target) { stage = 2; Press(vm, trace, 4, now, at); confirms++; ConfirmTraceIndex = trace.Count; return; }
            if (at == null) throw new InvalidOperationException(label + " focus " + now + " is not a map entry");
            int Dist(int[] c) => Math.Abs(c[0] - goal[0]) + Math.Abs(c[1] - goal[1]);
            var best = learned.Where(p => p.Value[0] != 0 || p.Value[1] != 0)
                .Select(p => (Action: p.Key, Next: Dist(new[] { at[0] + p.Value[0], at[1] + p.Value[1] })))
                .OrderBy(p => p.Next).ThenBy(p => p.Action).DefaultIfEmpty((Action: -1, Next: int.MaxValue)).First();
            if (best.Action < 0 || best.Next >= Dist(at)) { if (++stalls > 4) { NextTarget("no learned action approaches it from focus " + now); return; } }
            if (++presses > 64) { NextTarget("not reached within 64 presses"); return; }
            Press(vm, trace, best.Action < 0 ? 0 : best.Action, now, at);
        }
    }

    // The key is a virtual key whose native binding (00465F70 defaults, SYSTEM4 0x10C rebinding) is the action; its held level is
    // captured exactly as the platform sampler would (CaptureVirtualKeyLevels), so 0xFF reads it through the native held poll.
    void Press(Sys4Vm vm, List<Sys4Instruction> trace, int action, int focus, int[]? cell)
    {
        var vk = Enumerable.Range(0, 256).FirstOrDefault(k => keys.VirtualKeyBinding(k) == action, -1);
        if (vk < 0) throw new InvalidOperationException(label + " no virtual key is bound to action " + action);
        keys.CaptureVirtualKeyLevels(k => k == vk); keys.QueueKeyDown(vk, false);
        mark = trace.Count; pending = action; before = cell; beforeFocus = focus; released = false; lastKey = vk;
    }

    void Release(Sys4Vm vm) => keys.CaptureVirtualKeyLevels(_ => false);
}

// A fixed sequence of FIELD key actions through the native keyboard owner, each held until FIELD's own 0x100 dispatch ran, released, and
// followed by one further 0x100 (neutral) before the next. Used to select the actor at a turn start: Space (action 5, 0x1A8C: focus entry 0)
// then Enter (action 4, 0x24DF: an entry below 9 selects unit entry+1). Bounded.
sealed class FieldKeySequence
{
    readonly string label; readonly int[] actions; readonly Sys4NativeDeviceInput keys; readonly uint lockLocal;
    int at, mark, passes, pressMark; bool held; int stage;
    internal readonly List<object> Events = new();
    internal bool Complete => at >= actions.Length;
    // lockLocal: the owning script's handler lock (FIELD local 0x2F5A; MES.BIN local 0x7), cleared by its neutral callback.
    internal FieldKeySequence(string label, int[] actions, Sys4NativeDeviceInput keys, uint lockLocal = 0x2F5A) { this.label = label; this.actions = actions; this.keys = keys; this.lockLocal = lockLocal; }
    internal void Step(Sys4Vm vm, List<Sys4Instruction> trace, int n)
    {
        if (Complete) return;
        if (++passes > 20000) throw new InvalidOperationException(label + " action " + at + " not dispatched within 20000 passes");
        bool Dispatched() { for (var k = mark; k < trace.Count; k++) if (trace[k].Opcode == 0x100) return true; return false; }
        int L(uint k) => vm.TryGetLocalInteger(k, out var v) ? v : int.MinValue;
        if (stage == 0)
        {
            // FIELD's handlers act only while local 0x2F5A is 0; a lock left by an earlier Enter/Space is cleared by the neutral callback (0x1B20).
            if (L(lockLocal) != 0) return;
            var vk = Enumerable.Range(0, 256).FirstOrDefault(k => keys.VirtualKeyBinding(k) == actions[at], -1);
            if (vk < 0) throw new InvalidOperationException(label + " no virtual key is bound to action " + actions[at]);
            keys.CaptureVirtualKeyLevels(k => k == vk); keys.QueueKeyDown(vk, false); held = true; mark = trace.Count; pressMark = trace.Count; stage = 1;
            Events.Add(new { n, phase = "press", action = actions[at], virtualKey = vk, focus = L(0x2F57), lockValue = L(lockLocal) }); return;
        }
        if (stage == 1) { if (!Dispatched()) return; keys.CaptureVirtualKeyLevels(_ => false); held = false; mark = trace.Count; stage = 2; return; }
        // A selecting Enter may leave the selection loop: accept 400 instructions after the release instead of a further 0x100.
        if (!Dispatched() && trace.Count - mark <= 400) return;
        // Byte offsets of FIELD's joy handlers executed since the press window (0x1752..0x1B49 words -> 0x5D84..0x6D60) and of 0x24DF (0x93B8).
        var ran = new SortedSet<int>(); for (var k = Math.Max(0, pressMark); k < trace.Count; k++) { var o = trace[k].ByteOffset; if (o is (>= 0x5D84 and < 0x6D60) or 0x93B8) ran.Add(o); }
        Events.Add(new { n, phase = "done", action = actions[at], focus = L(0x2F57), cursor = new[] { L(0x2F77), L(0x2F78) }, lockValue = L(lockLocal), handlerOffsets = ran.Take(40).ToArray() });
        at++; stage = 0;
    }
}

// Keyboard focus-and-confirm for a script menu whose focus is a local (SELBOMB: focus local 0x3F9, lock local 0x3FB, Enter = action 4).
// Directions are not assumed: actions 2,1,0,3 are tried in that order; a press that changes the focus is kept as the current direction while it
// keeps changing it. Enter is pressed only when the focus equals the target entry. Each press waits for the lock to be clear, holds the key until
// the script's own 0x100 ran, releases, then waits for a further 0x100 or 400 instructions. Bounded: throws after 24 presses.
sealed class MenuFocusDriver
{
    readonly string label; readonly int target; readonly uint focusLocal, lockLocal; readonly Sys4NativeDeviceInput keys;
    FieldKeySequence? current; bool confirming; int tried, presses, before;
    readonly int[] order = { 2, 1, 0, 3 };
    internal readonly List<object> Events = new();
    internal bool Complete { get; private set; }
    internal MenuFocusDriver(string label, int target, uint focusLocal, uint lockLocal, Sys4NativeDeviceInput keys)
    { this.label = label; this.target = target; this.focusLocal = focusLocal; this.lockLocal = lockLocal; this.keys = keys; }
    internal void Step(Sys4Vm vm, List<Sys4Instruction> trace, int n)
    {
        if (Complete) return;
        int L(uint k) => vm.TryGetLocalInteger(k, out var v) ? v : int.MinValue;
        if (current != null && !current.Complete) { current.Step(vm, trace, n); if (!current.Complete) return; }
        if (current != null)
        {
            var focus = L(focusLocal);
            Events.Add(new { n, kind = confirming ? "confirm" : "move", action = confirming ? 4 : order[tried % 4], focusBefore = before, focus });
            current = null;
            if (confirming) { Complete = true; return; }
            if (focus == before) tried++; // this direction does not move the focus: try the next one
        }
        if (++presses > 24) throw new InvalidOperationException(label + " focus " + L(focusLocal) + " did not reach " + target + " within 24 presses");
        before = L(focusLocal); confirming = before == target;
        current = new FieldKeySequence(label, new[] { confirming ? 4 : order[tried % 4] }, keys, lockLocal);
        current.Step(vm, trace, n);
    }
}
