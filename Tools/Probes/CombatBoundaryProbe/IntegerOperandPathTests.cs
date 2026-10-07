using System.Reflection;
using Kamidori.Scripting;

internal static class IntegerOperandPathTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var cases=0;
        foreach(var value in new[]{0,-1,int.MinValue,int.MaxValue})
        foreach(var sourceType in new uint[]{0,3,9,6,12})
        foreach(var destinationType in new uint[]{3,9,6,12})
        {
            var vm=new Sys4Vm();vm.SetGlobalInteger(7,value);vm.SetLocalInteger(7,value);
            vm.SetGlobalIntegerPointer(2,7);vm.SetLocalIntegerPointer(2,7);
            vm.SetGlobalIntegerPointer(3,8);vm.SetLocalIntegerPointer(3,8);
            vm.GlobalIntegerWriteProbeIndex=8;
            var events=new List<string>();
            vm.BeforeInstruction+=item=>events.Add($"before:{item.Instruction.Opcode}:{item.ExecutedInstructionCount}");
            vm.AfterInstruction+=item=>events.Add($"after:{item.Instruction.Opcode}:{item.ExecutedInstructionCount}");
            var source=new Sys4Argument(sourceType,sourceType==0?unchecked((uint)value):sourceType is 6 or 12?2u:7u);
            var destination=new Sys4Argument(destinationType,destinationType is 6 or 12?3u:8u);
            var random=vm.RandomState;
            var trace=vm.Run(new Sys4Script(header,new[]{
                new Sys4Instruction(60,0x55,"move",new[]{destination,source}),
                new Sys4Instruction(80,2,"exit",Array.Empty<Sys4Argument>())},84));
            var present=destinationType==9?vm.TryGetLocalInteger(8,out var actual):vm.TryGetGlobalInteger(8,out actual);
            if(trace.StopReason!=Sys4VmStopReason.Completed||trace.ExecutedInstructionCount!=2||!present||actual!=value||
                !events.SequenceEqual(new[]{"before:85:0","after:85:1","before:2:1","after:2:2"})||
                vm.RandomState!=random||vm.RandomModuloCount!=0||
                !vm.GlobalIntegerWriteProbeValues.SequenceEqual(destinationType==9?Array.Empty<int>():new[]{value}))
                throw new InvalidOperationException("Integer operand path changed move values, observers, probes or RNG.");
            cases++;
        }
        foreach(var fixture in new[]{
            (Source:new Sys4Argument(12,99),Destination:new Sys4Argument(9,8),Error:"unbound integer pointer type 0xC index 0x63"),
            (Source:new Sys4Argument(1,0),Destination:new Sys4Argument(9,8),Error:"unsupported read type 0x1"),
            (Source:new Sys4Argument(0,7),Destination:new Sys4Argument(12,99),Error:"unbound integer pointer type 0xC index 0x63"),
            (Source:new Sys4Argument(0,7),Destination:new Sys4Argument(0,8),Error:"unsupported write type 0x0"),
            (Source:new Sys4Argument(1,0),Destination:new Sys4Argument(0,8),Error:"unsupported read type 0x1")})
        {
            var vm=new Sys4Vm();vm.SetLocalInteger(8,42);var random=vm.RandomState;
            var before=0;var after=0;vm.BeforeInstruction+=_=>before++;vm.AfterInstruction+=_=>after++;
            var trace=vm.Run(new Sys4Script(header,new[]{new Sys4Instruction(60,0x55,"move",
                new[]{fixture.Destination,fixture.Source})},80));
            if(trace.StopReason!=Sys4VmStopReason.InvalidOperand||trace.StopLabel!=fixture.Error||
                trace.ExecutedInstructionCount!=0||before!=1||after!=0||
                !vm.TryGetLocalInteger(8,out var untouched)||untouched!=42||vm.RandomState!=random||vm.RandomModuloCount!=0)
                throw new InvalidOperationException("Integer operand path changed failure precedence or publication.");
            cases++;
        }
        var write=typeof(Sys4Vm).GetMethod("TryWrite",BindingFlags.NonPublic|BindingFlags.Instance)!;
        var arguments=new object?[]{new Sys4Argument(3,8),99,"prior-error"};var guarded=new Sys4Vm();
        if((bool)write.Invoke(guarded,arguments)!||!Equals(arguments[2],"prior-error")||guarded.TryGetGlobalInteger(8,out _))
            throw new InvalidOperationException("Prior operand error failed to suppress write.");
        var boundaryScript=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x55,"move",new[]{new Sys4Argument(3,8),new Sys4Argument(0,7)}),
            new Sys4Instruction(80,2,"exit",Array.Empty<Sys4Argument>())},84);
        var yielding=new Sys4Vm();
        yielding.AfterInstruction+=item=>{if(item.Instruction.Opcode==0x55)yielding.TimerState.RequestSleep(16);};
        var yielded=yielding.Run(boundaryScript);
        if(yielded.StopReason!=Sys4VmStopReason.Waiting||yielded.ExecutedInstructionCount!=1||yielded.StopByteOffset!=60||
            yielding.TimerState.SleepRequestCount!=1||yielding.TimerState.VirtualTimeMilliseconds!=16||
            yielding.StepFrame().StopReason!=Sys4VmStopReason.Completed)
            throw new InvalidOperationException("Integer dispatch missed observer-created authored wait.");
        var limited=new Sys4Vm();var partial=limited.Run(boundaryScript,1);
        if(partial.StopReason!=Sys4VmStopReason.StepLimit||partial.ExecutedInstructionCount!=1||
            limited.StepFrame().ExecutedInstructionCount!=2)
            throw new InvalidOperationException("Integer dispatch changed step-limit continuation.");
        File.WriteAllText(Path.Combine(output,"integer-operand-paths.txt"),$"PASS:{cases+3}:values:aliases:observers:write-probes:error-precedence:no-write-on-error:authored-wait:step-limit:RNG.\n");
    }
}
