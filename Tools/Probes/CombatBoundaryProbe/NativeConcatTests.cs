using System.Text.Json;
using Kamidori.Scripting;

// Synthetic checks of native 0x193 (handler 0042CA00): progress 7, operand 3 resolved before operand 2 through the shared operand-text
// route (00425750; integers become signed decimal CP932 full-width text), result operand2 + operand3 written through the 0x192 writer.
internal static class NativeConcatTests
{
    internal static void Run(Sys4Header header, string output)
    {
        var checks = 0; void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException("0x193: " + why); }
        Sys4Vm Run1(Sys4Argument[] args, Action<Sys4Vm>? setup, out Sys4VmTrace trace)
        {
            var vm = new Sys4Vm(); setup?.Invoke(vm);
            vm.StartRootScript(new Sys4Script(header, new[] { new Sys4Instruction(60, 0x193, "concat", args) }, 64 + 8 * args.Length), "CONCAT_FIXTURE.BIN");
            trace = vm.StepFrame(1); return vm;
        }
        string G(Sys4Vm vm, uint i) => vm.TryGetGlobalString(i, out var v) ? v : "<unset>";
        string L(Sys4Vm vm, uint i) => vm.TryGetLocalString(i, out var v) ? v : "<unset>";
        bool Ok(Sys4VmTrace t) => t.StopReason is not (Sys4VmStopReason.InvalidOperand or Sys4VmStopReason.UnsupportedOpcode) && t.FrameExecutedInstructionCount == 1;

        var vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(5, 1), new Sys4Argument(5, 2) }, v => { v.SetGlobalString(1, "ab"); v.SetGlobalString(2, "cd"); }, out var t);
        Check(Ok(t) && G(vm, 3) == "abcd" && vm.EntryControlState.Progress == 7 && vm.StringConcatenationCount == 1, "global strings: operand2 + operand3, progress 7");
        vm = Run1(new[] { new Sys4Argument(11, 0), new Sys4Argument(5, 1), new Sys4Argument(0, 29) }, v => v.SetGlobalString(1, "ab"), out t);
        Check(Ok(t) && L(vm, 0) == "ab" + Sys4NativeOperandText.IntegerText(29), "integer operand 3 becomes native operand text");
        vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(0, unchecked((uint)-7)), new Sys4Argument(5, 1) }, v => v.SetGlobalString(1, "x"), out t);
        Check(Ok(t) && G(vm, 3) == Sys4NativeOperandText.IntegerText(-7) + "x", "signed integer operand 2 (CP932 minus)");
        vm = Run1(new[] { new Sys4Argument(5, 1), new Sys4Argument(5, 1), new Sys4Argument(5, 1) }, v => v.SetGlobalString(1, "ab"), out t);
        Check(Ok(t) && G(vm, 1) == "abab", "destination may alias both sources (sources are read before the write)");
        vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(5, 9), new Sys4Argument(5, 8) }, null, out t);
        Check(Ok(t) && G(vm, 3) == "", "unset strings are empty");
        vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(14, 70), new Sys4Argument(14, 71) }, null, out t);
        Check(!Ok(t) && t.StopReason == Sys4VmStopReason.InvalidOperand && G(vm, 3) == "<unset>" && vm.EntryControlState.Progress == 7, "unbound pointers fail closed after progress 7, no write");
        Check(t.StopLabel.Contains("0x47") && !t.StopLabel.Contains("0x46"), "operand 3 (pointer 0x47) is resolved before operand 2 (pointer 0x46): " + t.StopLabel);
        vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(14, 70), new Sys4Argument(5, 1) }, v => v.SetGlobalString(1, "y"), out t);
        Check(!Ok(t) && G(vm, 3) == "<unset>", "unbound operand 2 fails closed");
        vm = Run1(new[] { new Sys4Argument(0, 1), new Sys4Argument(5, 1), new Sys4Argument(5, 2) }, v => { v.SetGlobalString(1, "a"); v.SetGlobalString(2, "b"); }, out t);
        Check(!Ok(t), "a non-string destination fails closed");
        vm = Run1(new[] { new Sys4Argument(5, 3), new Sys4Argument(5, 1) }, null, out t);
        Check(!Ok(t), "wrong arity fails closed");
        // 0x192 (0042C950): progress 5 is stored before operand resolution (C-019 codex-response-632baa08/0c3db451/32c37472), from a prior progress that is not 5.
        Sys4Vm Assign(Sys4Argument[] args, Action<Sys4Vm>? setup, out Sys4VmTrace trace)
        {
            var vm = new Sys4Vm(); setup?.Invoke(vm);
            vm.StartRootScript(new Sys4Script(header, new[] { new Sys4Instruction(60, 0x192, "assign", args) }, 64 + 8 * args.Length), "ASSIGN_FIXTURE.BIN");
            vm.EntryControlState.SetProgress(7); trace = vm.StepFrame(1); return vm;
        }
        vm = Assign(new[] { new Sys4Argument(5, 3), new Sys4Argument(5, 1) }, v => v.SetGlobalString(1, "ab"), out t);
        Check(Ok(t) && G(vm, 3) == "ab" && vm.EntryControlState.Progress == 5, "0x192 assignment sets progress 5 (prior progress 7)");
        vm = Assign(new[] { new Sys4Argument(5, 3), new Sys4Argument(14, 70) }, null, out t);
        Check(!Ok(t) && G(vm, 3) == "<unset>" && vm.EntryControlState.Progress == 5, "0x192 unbound source fails closed after progress 5, no write");
        File.WriteAllText(Path.Combine(output, "native-concat193-tests.json"), JsonSerializer.Serialize(new { status = "PASS", checks,
            scope = "Managed 0x192 progress-5 ordering and 0x193 contract from the Codex exhaustive export of 0042CA00 (progress 7, operand 3 then 2 via 00425750, 00425D90, writer 0042C600); 00425D90 inferred as concatenation; no native execution" }));
        Console.WriteLine($"PASS native 0x193 concat checks={checks}");
    }
}
