using Kamidori.Scripting;

internal static class InstructionIndexTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var operands=new List<Sys4Argument>{new(9,42),new(0,2)};
        var frozen=new Sys4Instruction(0x3C,0x55,"synthetic-frozen",operands);
        operands[1]=new Sys4Argument(0,3);operands.Clear();
        if(frozen.Arguments.Count!=2||frozen.ArgumentCount!=2||frozen.Argument(1).RawValue!=2||frozen.Arguments[1].RawValue!=2)
            throw new InvalidOperationException("Frozen operand membership differs");
        var source=new List<Sys4Instruction>{
            new(0x3C,0x55,"synthetic-first",new[]{new Sys4Argument(9,42),new Sys4Argument(0,1)}),
            new(0x3C,0x55,"synthetic-last",new[]{new Sys4Argument(9,42),new Sys4Argument(0,2)}),
            new(0x50,2,"synthetic-terminal",Array.Empty<Sys4Argument>())};
        var script=new Sys4Script(header,source,0x54);
        var last=source[1];source.Clear();
        if(script.Instructions.Count!=3||!ReferenceEquals(script.InstructionIndex[0x3C],last))
            throw new InvalidOperationException("Instruction membership/index contract differs");
        for(var repeat=0;repeat<2;repeat++)
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"instruction-index-probe");
            if(vm.StepFrame().StopReason!=Sys4VmStopReason.Completed||
                !vm.TryGetLocalInteger(42,out var value)||value!=2)
                throw new InvalidOperationException("Shared instruction index execution differs");
        }
        foreach(var offset in new[]{-4,1,0x3D,0x1000000,int.MaxValue})
        {
            if(script.TryGetInstruction(offset,out _))throw new InvalidOperationException("Noninstruction accepted.");
            var synthetic=new Sys4Instruction(offset,2,"arbitrary",Array.Empty<Sys4Argument>());
            var fallback=new Sys4Script(header,new[]{synthetic},offset);
            if(!fallback.TryGetInstruction(offset,out var found)||!ReferenceEquals(found,synthetic))
                throw new InvalidOperationException("Arbitrary instruction offset fallback differs.");
        }
        File.WriteAllText(Path.Combine(output,"instruction-index.txt"),
            "PASS: frozen instruction/operand membership; immutable shared index; duplicate-offset last wins; two fresh VM executions.\n");
    }
}
