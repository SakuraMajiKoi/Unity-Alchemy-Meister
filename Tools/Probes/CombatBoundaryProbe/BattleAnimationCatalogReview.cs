using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Numeric source-selection experiment only. No production BTL continuation.
internal static class BattleAnimationCatalogReview
{
    internal static void Run(string root,IReadOnlyVfs vfs,string output)
    {
        var originPath=Path.Combine(root,"Tools/Artifacts/CombatC2j/Verified/CallerObserved/TraceFinal/exchange-calculation-input.json");
        using var origin=JsonDocument.Parse(File.ReadAllBytes(originPath));var data=origin.RootElement;
        var input=data.GetProperty("integers").EnumerateObject().ToDictionary(p=>Convert.ToUInt32(p.Name[2..],16),p=>p.Value.GetInt32());
        var seed=data.GetProperty("seed").GetUInt32();var phase=data.GetProperty("phase").GetInt32();var draws=data.GetProperty("draws").GetInt32();
        var sources=new List<object>();
        Sys4Script Source(string name){var bytes=vfs.ReadAllBytes(name);sources.Add(new{name,sha256=Convert.ToHexString(SHA256.HashData(bytes))});return Sys4ScriptParser.Parse(bytes);}
        var damage=Source("CALCDMG.BIN");var animation=Source("BTANINIT.BIN");var btlBytes=vfs.ReadAllBytes("BTL.BIN");
        var instructions=MovieDurationTimelineReview.Scan(root,btlBytes);
        var region=instructions.Where(i=>i.ByteOffset>=0x580C&&i.ByteOffset<0x5CA0).ToList();
        region.Add(new Sys4Instruction(0x5CA0,2,"synthetic-numeric-application-terminal",Array.Empty<Sys4Argument>()));
        var apply=new Sys4Script(Sys4Header.Parse(btlBytes),region,0x5CA4);
        using var closed=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC2j/Verified/ClosedExchange/repeat-0/exchange-fixture.json")));
        var vm=new Sys4Vm();foreach(var pair in input)vm.SetGlobalInteger(pair.Key,pair.Value);vm.SetRandomSeed(seed);
        foreach(var pair in new[]{("RandomPhase",phase),("RandomModuloCount",draws)})typeof(Sys4Vm).GetField("<"+pair.Item1+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(vm,pair.Item2);
        vm.ExternalScriptResolver=id=>{var resolved=vfs.ResolveNumeric(id);var bytes=resolved.ReadAllBytes();sources.Add(new{name=resolved.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(bytes))});return new Sys4ResolvedScript(id,resolved.LogicalId,Sys4ScriptParser.Parse(bytes));};
        int Read(uint cell)=>vm.TryGetGlobalInteger(cell,out var value)?value:0;
        object RunScript(Sys4Script script,string name){vm.StartRootScript(script,name);var trace=vm.StepFrame();for(var n=0;n<10&&trace.StopReason==Sys4VmStopReason.StepLimit;n++)trace=vm.StepFrame();
            if(trace.StopReason!=Sys4VmStopReason.Completed)throw new InvalidOperationException("Numeric animation review stopped: "+name+":"+trace.StopReason+":"+trace.StopLabel);
            return new{name,reason=trace.StopReason.ToString(),offset=$"0x{trace.StopByteOffset:X}",opcode=$"0x{trace.StopOpcode:X}",trace.StopLabel,vm.RandomState,vm.RandomPhase,vm.RandomModuloCount};}
        var rows=new List<object>();
        foreach(var leg in closed.RootElement.GetProperty("legs").EnumerateArray()){
            var side=leg.GetProperty("side").GetInt32();vm.SetGlobalInteger(0x3B2BAD,side);
            var calculation=RunScript(damage,"CALCDMG.BIN");var setup=RunScript(animation,"BTANINIT.BIN");
            if(Read(0x3B2BAF)!=leg.GetProperty("flag").GetInt32()||Read(0x3B2BB0)!=leg.GetProperty("delta").GetInt32())throw new InvalidOperationException("Animation composition changed C2 numeric result");
            if(vm.RandomState!=seed||vm.RandomPhase!=phase||vm.RandomModuloCount!=draws)throw new InvalidOperationException("Animation setup changed RNG");
            if(leg.GetProperty("index").GetInt32()==0&&Read(0x3B6E2C)!=13419)throw new InvalidOperationException("First animation source differs from authentic observed movie entry");
            var resources=Enumerable.Range(0,6).Select(row=>{
                var resource=Read(0x3B6E2Bu+(uint)row);if(resource<=0)return (object)new{row,resource};
                var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();
                return (object)new{row,resource,name=source.LogicalId,source.SourceKind,bytes=bytes.Length,sha256=Convert.ToHexString(SHA256.HashData(bytes))};
            }).ToArray();
            rows.Add(new{index=leg.GetProperty("index").GetInt32(),side,calculation,setup,resources});
            var application=RunScript(apply,"isolated-original-BTL-application");
            if(Read(0x545DD)!=leg.GetProperty("actorHp").GetInt32()||Read(0x545F8)!=leg.GetProperty("targetHp").GetInt32())throw new InvalidOperationException("Animation setup changed C2 resource projection");
            File.WriteAllText(Path.Combine(output,"animation-candidates.json"),JsonSerializer.Serialize(new{scope="disposable-numeric-composition:not-authentic-full-BTL:media-not-decoded",sources,rows,lastApplication=application},new JsonSerializerOptions{WriteIndented=true}));
        }
    }
}
