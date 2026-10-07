using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ExchangeFixtureProof
{
    internal static void Run(string root,IReadOnlyVfs vfs,string output)
    {
        var originPath=Path.Combine(root,"Tools","Artifacts","CombatC2j","Verified","CallerObserved","TraceFinal","exchange-calculation-input.json");
        using var origin=JsonDocument.Parse(File.ReadAllBytes(originPath));
        var o=origin.RootElement;var input=o.GetProperty("integers").EnumerateObject().ToDictionary(p=>Convert.ToUInt32(p.Name[2..],16),p=>p.Value.GetInt32());
        var seed=o.GetProperty("seed").GetUInt32();var phase=o.GetProperty("phase").GetInt32();var draws=o.GetProperty("draws").GetInt32();
        var damageBytes=vfs.ReadAllBytes("CALCDMG.BIN");var damage=Sys4ScriptParser.Parse(damageBytes);
        var btlBytes=vfs.ReadAllBytes("BTL.BIN");var btl=MovieDurationTimelineReview.Scan(root,btlBytes);
        var applyRows=btl.Where(i=>i.ByteOffset>=0x580C&&i.ByteOffset<0x5CA0).ToList();
        applyRows.Add(new Sys4Instruction(0x5CA0,2,"synthetic-isolated-region-end",Array.Empty<Sys4Argument>()));
        var apply=new Sys4Script(Sys4Header.Parse(btlBytes),applyRows,0x5CA4);
        var checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException(name);}
        int Read(Sys4Vm vm,uint k)=>vm.TryGetGlobalInteger(k,out var v)?v:0;
        Sys4Vm Clone(Dictionary<uint,int> edits) {
            var vm=new Sys4Vm();foreach(var p in input)vm.SetGlobalInteger(p.Key,p.Value);foreach(var p in edits)vm.SetGlobalInteger(p.Key,p.Value);
            vm.SetRandomSeed(seed);foreach(var pair in new[]{("RandomPhase",phase),("RandomModuloCount",draws)})typeof(Sys4Vm).GetField("<"+pair.Item1+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(vm,pair.Item2);
            vm.ExternalScriptResolver=id=>{var source=vfs.ResolveNumeric(id);return new Sys4ResolvedScript(id,source.LogicalId,Sys4ScriptParser.Parse(source.ReadAllBytes()));};return vm;
        }
        void Execute(Sys4Vm vm,Sys4Script script,Action<Sys4Vm>? initialize=null){vm.StartRootScript(script,"isolated-authored-calculation");initialize?.Invoke(vm);var trace=vm.StepFrame();for(var n=0;trace.StopReason==Sys4VmStopReason.StepLimit&&n<10;n++)trace=vm.StepFrame();Check(trace.StopReason==Sys4VmStopReason.Completed,"Isolated calculation stopped: "+trace.StopReason+":"+trace.StopLabel);}
        var side=input[0x3B2BAD];var attacker=input[0xF29C8+(uint)side];var defender=input[0xF29C8+(uint)(1-side)];var randomOwner=input[0x538C3];
        var cursor=input.GetValueOrDefault(0x534D4u);var randomBase=0x4F9DCu+(uint)(randomOwner*20);
        var attackCell=0xF29CCu+(uint)side;var attackBefore=input[attackCell];
        var trials=new List<object>();
        void Trial(string name,int? hit,int? critical,int? attack,int expectedFlag,int expectedDamage,int expectedConsumed,int startCursor=0,int? third=null,Dictionary<uint,int>? extra=null) {
            var edits=new Dictionary<uint,int>{{0x534D4,startCursor}};
            if(hit is int h)edits[randomBase+(uint)startCursor]=h;if(critical is int c)edits[randomBase+(uint)((startCursor+1)%20)]=c;
            if(third is int t)edits[randomBase+(uint)((startCursor+2)%20)]=t;
            if(extra!=null)foreach(var p in extra)edits[p.Key]=p.Value;
            if(attack is int a)edits[attackCell]=a;
            var vm=Clone(edits);var trialSide=Read(vm,0x3B2BAD);var trialAttacker=Read(vm,0xF29C8u+(uint)trialSide);var trialDefender=Read(vm,0xF29C8u+(uint)(1-trialSide));
            var hpBefore=Read(vm,0x545DAu+(uint)(trialDefender*3));var actorHpBefore=Read(vm,0x545DAu+(uint)(trialAttacker*3));
            Execute(vm,damage);
            var flag=Read(vm,0x3B2BAF);var delta=Read(vm,0x3B2BB0);var endCursor=Read(vm,0x534D4);
            Check(flag==expectedFlag&&delta==expectedDamage,"Unexpected "+name+" result "+flag+"/"+delta);
            Check(endCursor==(startCursor+expectedConsumed)%20,"Unexpected "+name+" random cursor");
            Check(vm.RandomState==seed&&vm.RandomPhase==phase&&vm.RandomModuloCount==draws,"Calculation changed VM RNG unexpectedly");
            Check(Read(vm,0x545DAu+(uint)(trialDefender*3))==hpBefore&&Read(vm,0x545DAu+(uint)(trialAttacker*3))==actorHpBefore,"CALCDMG committed participant HP");
            if(flag!=0){Execute(vm,apply);var maximum=Read(vm,0x54062u+(uint)(trialDefender*14+10));var expected=Math.Clamp(hpBefore-delta,0,maximum);Check(Read(vm,0x545DAu+(uint)(trialDefender*3))==expected,"Authored HP region clamp differs: "+name);}
            trials.Add(new{name,trialSide,trialAttacker,trialDefender,edits=edits.OrderBy(p=>p.Key).Select(p=>new{cell=$"0x{p.Key:X}",value=p.Value}),flag,delta,startCursor,endCursor,expectedConsumed,hpBefore,hpAfter=Read(vm,0x545DAu+(uint)(trialDefender*3)),actorHpAfter=Read(vm,0x545DAu+(uint)(trialAttacker*3)),vm.RandomState,vm.RandomPhase,vm.RandomModuloCount});
        }
        Check(side==1&&attacker==1&&defender==10&&cursor==0,"Current exchange identity changed");
        Trial("actual-ordinary",null,null,null,1,6,2);
        Trial("hit-last-accepted",99,7,null,1,6,2);
        Trial("player-hit-equality-second-roll-miss",95,47,null,0,0,2,extra:new(){{0xF29D3,95}});
        Trial("player-second-roll-last-accepted",95,46,null,1,6,3,third:7,extra:new(){{0xF29D3,95}});
        Trial("critical-last-accepted",0,6,null,2,12,2);
        Trial("critical-equality-ordinary",0,7,null,1,6,2);
        Trial("minimum-positive",0,99,0,1,1,2);
        Trial("maximum-positive",0,99,10000,1,999,2);
        Trial("maximum-critical",0,0,10000,2,999,2);
        Trial("maximum-healing",0,99,-10000,1,-999,2);
        Trial("zero-sum-healing-minimum",0,99,-3,1,-1,2);
        Trial("random-cursor-wrap",0,99,null,1,6,2,19);
        var passiveIds=Enumerable.Range(0,1000).Where(id=>input.GetValueOrDefault(0x548C8u+(uint)(attacker*1000+id))!=0).ToArray();
        foreach(var id in passiveIds)Trial("current-known-effect-disabled-"+id,null,null,null,1,6,2,extra:new(){{0x548C8u+(uint)(attacker*1000+id),0}});
        Trial("enemy-last-hit",94,99,null,1,1,2,extra:new(){{0x3B2BAD,0}});
        Trial("enemy-equality-miss",95,null,null,0,0,1,extra:new(){{0x3B2BAD,0}});
        // Full numeric composition uses original order construction and resource
        // region. It is not BTL continuation across presentation services.
        var orderRows=btl.Where(i=>i.ByteOffset>=0x4168&&i.ByteOffset<0x44C0).ToList();
        orderRows.Add(new Sys4Instruction(0x44C0,2,"synthetic-order-region-end",Array.Empty<Sys4Argument>()));
        var orderScript=new Sys4Script(Sys4Header.Parse(btlBytes),orderRows,0x44C4);
        var sequence=Clone(new());
        Execute(sequence,orderScript,vm=>{vm.SetLocalInteger(0xFC5,0);vm.SetLocalInteger(0xD,2);vm.SetLocalInteger(0xFD2,0);});
        sequence.TryGetLocalInteger(0xFD2,out var orderCount);Check(orderCount>0&&orderCount<=6,"Authored order research capacity exceeded");
        var order=Enumerable.Range(0,orderCount).Select(n=>{sequence.TryGetLocalInteger(0xFCCu+(uint)n,out var value);return value;}).ToArray();
        if(o.TryGetProperty("callerLocals",out var caller)&&caller.ValueKind==JsonValueKind.Object) {
            Check((caller.TryGetProperty("0xFC5",out var preempt)?preempt.GetInt32():0)==0&&caller.GetProperty("0xFD2").GetInt32()==orderCount,"Captured preemption/order count differs");
            for(var n=0;n<orderCount;n++)Check(caller.GetProperty($"0x{0xFCC+n:X}").GetInt32()==order[n],"Isolated order differs from actual BTL local bank");
        }
        var legs=new List<object>();
        for(var n=0;n<order.Length;n++) {
            sequence.SetGlobalInteger(0x3B2BAD,order[n]);var cursorBefore=Read(sequence,0x534D4);
            Execute(sequence,damage);var flag=Read(sequence,0x3B2BAF);var delta=Read(sequence,0x3B2BB0);
            if(flag!=0)Execute(sequence,apply);
            var actorHp=Read(sequence,0x545DD);var targetHp=Read(sequence,0x545F8);
            legs.Add(new{index=n,side=order[n],flag,delta,cursorBefore,cursorAfter=Read(sequence,0x534D4),actorHp,targetHp});
            // C2 projection stops at a zero-HP boundary; native death/revive,
            // animation/result and rewards are C3 integration, not simulated here.
            if(actorHp==0||targetHp==0)break;
        }
        Check(legs.Count>0,"No numeric exchange leg calculated");
        Check(order.SequenceEqual(new[]{1,0,1,0,1})&&legs.Count==3,"Confirmed order/outcome changed");
        Check(Read(sequence,0x545DD)==17&&Read(sequence,0x545F8)==0&&Read(sequence,0x534D4)==6,"Confirmed exchange numeric outcome changed");
        Check(Read(sequence,0x545DE)==10&&Read(sequence,0x545DF)==16&&Read(sequence,0x545F9)==0&&Read(sequence,0x545FA)==15,"Ordinary exchange resource costs changed");
        Check(sequence.RandomState==seed&&sequence.RandomPhase==phase&&sequence.RandomModuloCount==draws,"Ordinary exchange changed VM RNG");
        using var engage=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(originPath)!,"engage-boundary.json")));
        var costWriters=engage.RootElement.GetProperty("writers").EnumerateArray().Where(w=>w.GetProperty("cell").GetString()=="0x545DF").Select(w=>w.Clone()).ToArray();
        Check(costWriters.Length==1&&costWriters[0].GetProperty("script").GetString()=="FIELD.BIN"&&costWriters[0].GetProperty("offset").GetString()=="0x1BC80"&&costWriters[0].GetProperty("before").GetInt32()==17&&costWriters[0].GetProperty("after").GetInt32()==16,"Movement cost ownership changed");
        Check(input.GetValueOrDefault(0x3B3386u+(uint)(side*1000+126))==0,"Current category4 effect eligibility changed");
        var catalogs=new[]{attacker,defender}.Select(unit=>new{unit,definitionCell=$"0x{0x53BB2+unit:X}",definition=input[0x53BB2u+(uint)unit],classEquipmentRow=Enumerable.Range(0,3).Select(c=>new{cell=$"0x{0x53C48+unit*3+c:X}",value=input.GetValueOrDefault(0x53C48u+(uint)(unit*3+c))}),effectiveStats=Enumerable.Range(0,14).Select(c=>new{column=c,cell=$"0x{0x54062+unit*14+c:X}",value=input.GetValueOrDefault(0x54062u+(uint)(unit*14+c))}),actionCell=$"0x{0x60C4A+unit:X}",action=input.GetValueOrDefault(0x60C4Au+(uint)unit),selectedEffects=Enumerable.Range(0,1000).Where(id=>input.GetValueOrDefault(0x548C8u+(uint)(unit*1000+id))!=0).Select(id=>new{id,value=input.GetValueOrDefault(0x548C8u+(uint)(unit*1000+id)),category=input.GetValueOrDefault(0x3A1C80u+(uint)id),activationThreshold=input.GetValueOrDefault(0x3B02F8u+(uint)id),eligibilityAmount=input.GetValueOrDefault(0x3B3386u+(uint)((unit==input[0xF29C8]?0:1)*1000+id))})});
        var sequenceResources=new[]{0x545DDu,0x545DEu,0x545DFu,0x545F8u,0x545F9u,0x545FAu}.Select(cell=>new{cell=$"0x{cell:X}",before=input.GetValueOrDefault(cell),after=Read(sequence,cell)});
        foreach(var unit in new[]{attacker,defender}) {
            var classId=input[0x53C48u+(uint)(unit*3)];var actionId=input.GetValueOrDefault(0x60C4Au+(uint)unit);
            for(var condition=1;condition<30;condition++)Check(input.GetValueOrDefault(0x2E7838u+(uint)(classId*30+condition))+input.GetValueOrDefault(0x3A5718u+(uint)(actionId*30+condition))==0,"Current action has unbounded condition effect");
        }
        var randomValues=Enumerable.Range(0,6).Select(n=>new{index=n,cell=$"0x{randomBase+n:X}",value=input.GetValueOrDefault(randomBase+(uint)n)}).ToArray();
        var resourceCases=new List<object>();
        foreach(var (name,delta) in new[]{("drain-beyond-zero",1000),("restore-beyond-max",-1000)}) {
            var vm=Clone(new());vm.SetGlobalInteger(0x3B2BAE,1-side);
            foreach(var cell in new[]{0x3B2BB0u,0x3B2BB1u,0x3B2BB2u})vm.SetGlobalInteger(cell,delta);
            Execute(vm,apply);
            for(var column=0;column<3;column++) {
                var max=Read(vm,0x54062u+(uint)(defender*14+10+column));var actualResource=Read(vm,0x545DAu+(uint)(defender*3+column));
                Check(actualResource==(delta>0?0:max),"HP/SP/FS clamp differs: "+name+"/"+column);
            }
            resourceCases.Add(new{name,delta,resources=Enumerable.Range(0,3).Select(c=>Read(vm,0x545DAu+(uint)(defender*3+c))).ToArray()});
        }
        File.WriteAllText(Path.Combine(output,"exchange-fixture.json"),JsonSerializer.Serialize(new{status="PASS",scope="full-authored-CALCDMG:isolated-original-BTL-resource-region:not-playable-battle",checks,side,attacker,defender,randomOwner,randomBase=$"0x{randomBase:X}",attackBefore,sourceInputSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(originPath))),damageSha256=Convert.ToHexString(SHA256.HashData(damageBytes)),btlSha256=Convert.ToHexString(SHA256.HashData(btlBytes)),applyRegion="0x580C..0x5C94:synthetic-terminal0x5CA0",orderRegion="0x4168..0x44B4:synthetic-terminal0x44C0",catalogs,costWriters,randomValues,order,legs,sequenceResources,resourceCases,trials},new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),$"PASS: {checks} numeric exchange assertions; live save/VM untouched; production media boundary remains unsupported.");
    }
}
