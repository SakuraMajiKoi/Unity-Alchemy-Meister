using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class PartyEntry623Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("PartyEntry623: "+name);}
        void Reject(Action action,string name){var failed=false;try{action();}catch(InvalidOperationException){failed=true;}Check(failed,name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var fb=vfs.ReadAllBytes("FIELD.BIN");var pb=vfs.ReadAllBytes("FELLOW.BIN");
        Check(Hash(fb)=="0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4","effective FIELD source");
        Check(Hash(pb)=="e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000","effective Party source");
        Check(Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/FIELD.BIN")))==Hash(fb)&&Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/FELLOW.BIN")))==Hash(pb),"effective and Readable metadata agree");
        var field=new Sys4ResolvedScript(17735,"FIELD.BIN",Sys4ScriptParser.Parse(fb));var fellow=new Sys4ResolvedScript(17527,"FELLOW.BIN",Sys4ScriptParser.Parse(pb));
        var vm=new Sys4Vm();var staged=new List<Sys4InputSnapshot>();using var route=new CanonicalPartyEntry623(vm,field,fellow,staged.Add);
        Check(route.Current==CanonicalPartyEntry623.Stage.NotStarted&&!route.HasSubscription,"source validation has no live subscription or input mutation");
        Reject(()=>CanonicalPartyEntry623.ReadPartyPoint(vm),"uninitialized table rejected");
        vm.SetLocalInteger(0x2EE4,10);Reject(()=>CanonicalPartyEntry623.ReadPartyPoint(vm),"missing entry10 rejected");vm.SetLocalInteger(0x2EE4,22);
        const uint rectangle=0xFA4+10*4;
        foreach(var pair in new[]{(rectangle,0),(rectangle+1,40),(rectangle+2,0),(rectangle+3,20),(14u,100),(0x7DEu,200)})vm.SetLocalInteger(pair.Item1,pair.Item2);
        var point=CanonicalPartyEntry623.ReadPartyPoint(vm);Check(point.SequenceEqual(new[]{120,210}),"live authored rect edges plus per-entry offsets");
        vm.SetLocalInteger(14,137);vm.SetLocalInteger(0x7DE,239);point=CanonicalPartyEntry623.ReadPartyPoint(vm);Check(point.SequenceEqual(new[]{157,249}),"changed live table changes input; no screenshot coordinates");
        vm.SetLocalInteger(rectangle+3,0);Reject(()=>CanonicalPartyEntry623.ReadPartyPoint(vm),"disabled or empty rectangle rejected");vm.SetLocalInteger(rectangle+3,20);
        Reject(()=>new CanonicalPartyEntry623(vm,new Sys4ResolvedScript(0,"FIELD.BIN",field.Script),fellow,staged.Add),"resource alias cannot impersonate FIELD");
        var traces=new CanonicalStartup583Tests.Harness();
        route.Begin(traces.Trace("FIELD.BIN",0x5284));Check(route.HasSubscription&&staged.Count==1&&staged[0].CursorX==157&&staged[0].CursorY==249&&!staged[0].PhysicalLeftButtonDown,"entry stages only available-idle pointer through owner sink");
        Reject(()=>route.Begin(traces.Trace("FIELD.BIN",0x5284)),"entry is one-shot");route.Dispose();Check(!route.HasSubscription,"explicit disposal detaches observation");
        Check(route.Current==CanonicalPartyEntry623.Stage.Failed,"premature disposal leaves an unavailable controller");
        using var failedBegin=new CanonicalPartyEntry623(vm,field,fellow,_=>throw new InvalidOperationException("owned input sink failure"));
        Reject(()=>failedBegin.Begin(traces.Trace("FIELD.BIN",0x5284)),"input sink failure is propagated");
        Check(failedBegin.Current==CanonicalPartyEntry623.Stage.Failed&&!failedBegin.HasSubscription,"Begin failure marks Failed and detaches");
        var polls=new List<Sys4InputSnapshot>();using var pollRoute=new CanonicalPartyEntry623(vm,field,fellow,polls.Add);
        pollRoute.Begin(traces.Trace("FIELD.BIN",0x5284));
        for(int i=0;i<10001;i++)pollRoute.Step(traces.Trace("FIELD.BIN",0x5284,reason:Sys4VmStopReason.Waiting,label:"native-short-sleep-pending",executed:0));
        Check(pollRoute.Current==CanonicalPartyEntry623.Stage.ClickingParty&&polls.Count==1,"empty sleep polls neither spend active bound nor stage another input");
        for(int i=0;i<4000;i++)pollRoute.Step(traces.Trace("FIELD.BIN",0x5284));
        Reject(()=>pollRoute.Step(traces.Trace("FIELD.BIN",0x5284)),"active administrative bound remains4000");
        Check(pollRoute.Current==CanonicalPartyEntry623.Stage.Failed&&!pollRoute.HasSubscription,"active-bound failure detaches without limit relaxation");
        File.WriteAllText(Path.Combine(output,"party-entry623.json"),JsonSerializer.Serialize(new{status="PASS",checks,fieldSha256=Hash(fb),fellowSha256=Hash(pb),scope="Exact effective/Readable FIELD focus10→FELLOW call/input-wait contracts; synthetic live-rectangle geometry/refusals/owned pointer sink and subscription lifetime. No actual Party entry, player/menu/physical input or gameplay acceptance."}));
        Console.WriteLine($"PASS {checks} Party entry source/driver checks");
    }
}
