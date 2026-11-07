using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreWorkshopImages920Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Images920: "+why);}
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
        var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));var cache=new Dictionary<int,Sys4ResolvedScript>();
        Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,FollowConfig=true,TitleResource=Sys4CanonicalScriptClosure.LiteralCall(system,Sys4CanonicalScriptClosure.RootTitleCallOffset820),ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
        Sys4ResolvedScript Source(string name)=>cache.Values.Single(s=>s.LogicalId==name);
        Check(Convert.ToHexString(SHA256.HashData(vfs.ReadAllBytes("SALE.BIN"))).ToLowerInvariant()=="e12e05c3ad3df4b5325a011ad40a4f02018ebe8a9edcd19fd3f5c9b2b03a6393","reused effective SALE source pin");
        Check(Convert.ToHexString(SHA256.HashData(vfs.ReadAllBytes("ALCHEMY.BIN"))).ToLowerInvariant()=="8faca12f9d2fb3d8698bd95e55ab57db33cd52c08cd695a9e77a76efed634809","reused effective ALCHEMY source pin");
        void Match(Sys4Script script,int offset,uint op,params (uint Type,uint Raw)[] args)
        {Check(script.TryGetInstruction(offset,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&args.Select((a,n)=>i.Argument(n).Type==a.Type&&i.Argument(n).RawValue==a.Raw).All(x=>x),"shared image consumer "+offset.ToString("X"));}
        var sale=Source("SALE.BIN").Script;var alchemy=Source("ALCHEMY.BIN").Script;
        Match(sale,0x5030,0x61,(12,3),(3,0x2DB4E8),(9,1035));
        Match(sale,0x5068,0x1F9,(12,3),(9,1031),(9,3097));
        Match(sale,0x6044,0x12C,(12,3),(3,0x2D3018),(12,2),(0,17),(0,4));
        Match(sale,0x6090,0x12C,(12,3),(3,0x2B10BC),(3,0x2A9B8B),(0,17),(0,4));
        Match(sale,0x6124,0x1F9,(9,3095),(9,1031),(9,3096));
        Match(sale,0x70C8,0x61,(12,3),(3,0x2DB4E8),(9,1035));
        Match(sale,0x8698,0x61,(12,3),(3,0x2DB4E8),(3,0x2D2846));
        Match(alchemy,0x7FE0,0x61,(12,2),(3,0x2DB4E8),(9,23052));
        Match(alchemy,0x9BB0,0x61,(12,2),(3,0x2DB4E8),(3,0x2D2846));
        var plan=Sys4CanonicalPartyImages.PlanInteractive(cache,Array.Empty<Sys4CanonicalMapImages.Fact>());
        // Resource14358 is the observed919 failed source, not a production ID exception.
        Check(plan.Candidates.Any(c=>c.Resource==14358&&c.Site==0xC5A8),"actual missing source belongs to established master-column4 roster portrait family");
        Check(plan.Candidates.Select(c=>c.Resource).Distinct().Count()==plan.Candidates.Count,"one shared candidate per resource");
        // Native restored contexts own a separately parsed source instance.
        // Exercise the same active-name/pinned-PC rule already used by855,
        // rather than treating the cold closure's object identity as the VM owner.
        byte[] studioBytes=vfs.ReadAllBytes("STUDIO.BIN");var pinned=Source("STUDIO.BIN").Script;var clone=Sys4ScriptParser.Parse(studioBytes);
        Check(!ReferenceEquals(pinned,clone),"independent same-byte source instance");
        var publication=clone.Instructions.First(i=>i.Opcode==0x20C);var owner=new Sys4Vm();owner.StartRootScript(clone,"STUDIO.BIN");
        Check(Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsStudioPublication920(owner,clone,publication,pinned),"same active restored source publication accepted");
        Check(!Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsStudioPublication920(owner,pinned,publication,pinned),"inactive cached source refused");
        Check(!Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsStudioPublication920(owner,clone,new Sys4Instruction(publication.ByteOffset,0xFFFF,"numeric foreign opcode",Array.Empty<Sys4Argument>()),pinned),"different opcode refused");
        var foreign=new Sys4Vm();foreign.StartRootScript(clone,"OTHER.BIN");
        Check(!Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsStudioPublication920(foreign,clone,publication,pinned),"different active logical source refused");
        File.WriteAllText(Path.Combine(output,"restore-workshop-images920.json"),JsonSerializer.Serialize(new{status="PASS_REUSED_MENU_IMAGE_FAMILY",checks,candidates=plan.Candidates.Count,appendUnprepared=plan.AppendUnprepared,
            scope="Effective SALE/ALCHEMY item-icon and master-column4 consumers match existing FELLOW source-proved preparation. Observed919missing14358 is in that existing family. No image/media readback or protected text/CG/voice, no native/Unity/gameplay/write/restart/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS920 reused Workshop menu image contracts:{checks}checks;{plan.Candidates.Count}shared candidates");
    }
}
