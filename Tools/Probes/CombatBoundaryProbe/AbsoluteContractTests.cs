using Kamidori.Scripting;

internal static class AbsoluteContractTests
{
    public static int Run(Sys4Header header)
    {
        var count = 0;
        // Explicit native-width golden vectors, including the x86 wrap boundary.
        foreach (var (input, expected) in new[] { (0,0), (1,1), (-1,1), (9,9), (-9,9),
                     (int.MaxValue,int.MaxValue), (-int.MaxValue,int.MaxValue), (int.MinValue,int.MinValue) })
            foreach (var type in new uint[] { 0, 3, 9, 6, 12 })
            {
                var vm = new Sys4Vm();
                vm.SetGlobalInteger(7, input);
                vm.SetLocalInteger(7, input);
                vm.SetGlobalIntegerPointer(2, 7);
                vm.SetLocalIntegerPointer(2, 7);
                var source = new Sys4Argument(type, type == 0 ? unchecked((uint)input) : type is 6 or 12 ? 2u : 7u);
                Check(vm, new Sys4Argument(9, 8), source, header, expected, false);
                count++;
            }
        // Same cell through direct and pointer aliases, covering both writable banks.
        foreach (var type in new uint[] { 3, 9, 6, 12 })
        {
            var vm = new Sys4Vm();
            vm.SetGlobalInteger(7, -37);
            vm.SetLocalInteger(7, -37);
            vm.SetGlobalIntegerPointer(2, 7);
            vm.SetLocalIntegerPointer(2, 7);
            var operand = new Sys4Argument(type, type is 6 or 12 ? 2u : 7u);
            Check(vm, operand, operand, header, 37, type is 3 or 6 or 12);
            count++;
        }
        var localAlias = new Sys4Vm();
        localAlias.SetLocalInteger(7, -19);
        var localTrace = localAlias.Run(new Sys4Script(header, new[] {
            new Sys4Instruction(0x3C, 0x61, "index-int-pointer", new[] {
                new Sys4Argument(12,2), new Sys4Argument(9,7), new Sys4Argument(0,0) }),
            new Sys4Instruction(0x58, 0x191, "integer-absolute", new[] {
                new Sys4Argument(12,2), new Sys4Argument(12,2) }),
            new Sys4Instruction(0x6C, 2, "exit", Array.Empty<Sys4Argument>())
        }, 0x70));
        if (localTrace.StopReason != Sys4VmStopReason.Completed || !localAlias.TryGetLocalInteger(7, out var localValue) ||
            localValue != 19 || localAlias.EntryControlState.Progress != 5)
            throw new InvalidOperationException("Absolute local-bank pointer alias failed.");
        count++;
        // Invalid operand failure must not mutate a valid destination or consume RNG.
        var invalid = new Sys4Vm();
        invalid.SetLocalInteger(8, 41);
        var trace = invalid.Run(new Sys4Script(header, new[] {
            new Sys4Instruction(0x3C, 0x191, "integer-absolute", new[] { new Sys4Argument(9,8), new Sys4Argument(12,99) })
        }, 0x50));
        if (trace.StopReason != Sys4VmStopReason.InvalidOperand || invalid.EntryControlState.Progress != 5 ||
            !invalid.TryGetLocalInteger(8, out var untouched) || untouched != 41 || invalid.RandomModuloCount != 0)
            throw new InvalidOperationException("Absolute invalid-pointer handling differs.");
        return count + 1;
    }

    private static void Check(Sys4Vm vm, Sys4Argument destination, Sys4Argument source,
        Sys4Header header, int expected, bool global)
    {
        var rng = vm.RandomState;
        var trace = vm.Run(new Sys4Script(header, new[] {
            new Sys4Instruction(0x3C, 0x191, "integer-absolute", new[] { destination, source }),
            new Sys4Instruction(0x50, 2, "exit", Array.Empty<Sys4Argument>())
        }, 0x54));
        var index = destination.Type is 6 or 12 ? 7u : destination.RawValue;
        var found = global ? vm.TryGetGlobalInteger(index, out var value) : vm.TryGetLocalInteger(index, out value);
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 2 ||
            !found || value != expected || vm.EntryControlState.Progress != 5 || vm.RandomState != rng || vm.RandomModuloCount != 0)
            throw new InvalidOperationException($"Absolute operand t{source.Type}/t{destination.Type} failed: expected {expected}, got {value}.");
    }
}
