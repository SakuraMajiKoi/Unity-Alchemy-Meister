using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal sealed class ExchangeCalculationTrace
{
    private Sys4GlobalDataSnapshot? input;
    private Sys4GlobalDataSnapshot? result;
    private uint seed;
    private int phase,draws;
    private uint finalSeed;
    private int finalPhase,finalDraws;
    private readonly List<object> rows=new();
    private object[]? operands;
    private Dictionary<uint,int>? callerLocals;
    internal void Before(Sys4Vm vm,string owner,Sys4VmInstructionEvent item)
    {
        if(owner=="BTL.BIN"&&item.Instruction.ByteOffset==0x5680)
            callerLocals=new Dictionary<uint,int>((Dictionary<uint,int>)typeof(Sys4Vm).GetField("_localIntegers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(vm)!);
        if(owner!="CALCDMG.BIN")return;
        if(item.Instruction.ByteOffset==0x3C) {
            if(input!=null)throw new InvalidOperationException("Unexpected second damage entry");
            input=vm.CaptureGlobalDataSnapshot();seed=vm.RandomState;phase=vm.RandomPhase;draws=vm.RandomModuloCount;
        }
        operands=item.Instruction.Arguments.Select(a=>{var read=MovieEntryReview.Integer(vm,a);return (object)new{a.Type,raw=$"0x{a.RawValue:X}",value=read.Value,address=read.Address};}).ToArray();
    }
    internal void After(Sys4Vm vm,string owner,Sys4VmInstructionEvent item)
    {
        if(owner!="CALCDMG.BIN")return;
        if(rows.Count>=100000)throw new InvalidOperationException("Damage trace research bound exceeded");
        rows.Add(new{offset=$"0x{item.Instruction.ByteOffset:X}",opcode=$"0x{item.Instruction.Opcode:X}",before=operands,after=item.Instruction.Arguments.Select(a=>{var read=MovieEntryReview.Integer(vm,a);return new{value=read.Value,address=read.Address};}).ToArray(),vm.RandomState,vm.RandomPhase,vm.RandomModuloCount});
        if(item.Instruction.Opcode==2){result=vm.CaptureGlobalDataSnapshot();finalSeed=vm.RandomState;finalPhase=vm.RandomPhase;finalDraws=vm.RandomModuloCount;}
    }
    internal void Finish(Sys4Vm live,IReadOnlyVfs vfs,string output)
    {
        if(input==null||result==null)throw new InvalidOperationException("Complete actual CALCDMG call not observed");
        var vm=new Sys4Vm();foreach(var p in input.Integers)vm.SetGlobalInteger(p.Key,p.Value);
        foreach(var p in input.Floats)vm.SetGlobalFloat(p.Key,p.Value);foreach(var p in input.Strings)vm.SetGlobalString(p.Key,p.Value);
        vm.SetRandomSeed(seed);
        // Disposable research clone preserves native RNG phase/draw history;
        // no state setter or mutation is added to the live VM.
        foreach(var pair in new[]{("RandomPhase",phase),("RandomModuloCount",draws)})
            typeof(Sys4Vm).GetField("<"+pair.Item1+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(vm,pair.Item2);
        vm.ExternalScriptResolver=id=>{var source=vfs.ResolveNumeric(id);return new Sys4ResolvedScript(id,source.LogicalId,Sys4ScriptParser.Parse(source.ReadAllBytes()));};
        var trace=vm.Run(Sys4ScriptParser.Parse(vfs.ReadAllBytes("CALCDMG.BIN")));
        while(trace.StopReason==Sys4VmStopReason.StepLimit)trace=vm.StepFrame();
        if(trace.StopReason!=Sys4VmStopReason.Completed)throw new InvalidOperationException("Cloned damage stopped: "+trace.StopReason+":"+trace.StopLabel);
        var actual=result.Integers.OrderBy(p=>p.Key);var cloned=vm.CaptureGlobalDataSnapshot().Integers.OrderBy(p=>p.Key);
        if(!actual.SequenceEqual(cloned))throw new InvalidOperationException("Cloned damage calculation differs from authored BTL call");
        if(vm.RandomState!=finalSeed||vm.RandomPhase!=finalPhase||vm.RandomModuloCount!=finalDraws)throw new InvalidOperationException("Cloned damage RNG differs from authored BTL call");
        var diff=input.Integers.Keys.Union(result.Integers.Keys).OrderBy(k=>k).Select(k=>new{cell=$"0x{k:X}",before=input.Integers.GetValueOrDefault(k),after=result.Integers.GetValueOrDefault(k)}).Where(x=>x.before!=x.after);
        File.WriteAllText(Path.Combine(output,"exchange-calculation-trace.json"),JsonSerializer.Serialize(new{scope="actual-BTL-call-and-disposable-clone:no-media-skip:no-live-mutation",seed,phase,draws,vm.RandomState,vm.RandomPhase,vm.RandomModuloCount,changes=diff,rows},new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"exchange-calculation-input.json"),JsonSerializer.Serialize(new{seed,phase,draws,callerLocals=callerLocals?.OrderBy(p=>p.Key).ToDictionary(p=>$"0x{p.Key:X}",p=>p.Value),integers=input.Integers.OrderBy(p=>p.Key).ToDictionary(p=>$"0x{p.Key:X}",p=>p.Value)},new JsonSerializerOptions{WriteIndented=true}));
    }
}
