using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PartyActions654Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("PartyActions654: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);var sources=new Dictionary<int,Sys4ResolvedScript>();var pins=new List<object>();
        foreach(var id in new[]{17527,17508,17509,17510,17481,17492,17565,17465,13373,13362})
        {
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var parsed=Sys4ScriptParser.Parse(bytes);var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            sources.Add(id,new Sys4ResolvedScript(id,entry.LogicalId,parsed));pins.Add(new{id,sha256=hash});
            if(id is 17527 or 17508 or 17509 or 17510)
            {
                var expected=id switch{17527=>"e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000",17508=>"8d66738b3a86fa7c22864d833f65d3ff6a037119bb1df8a89ea6d94b4e06f51f",17509=>"f7b2880740cbb96e9bffa64e4cd46d906035c62f6206264b43804a2de20119a4",_=>"c4e99cee61ec2292b8aeff77337c2754cedaee96c4fd912f4bed1105a4b7fc33"};
                Check(hash==expected,"effective authored helper identity");
                var relative=id==17527?"ENG_Patched/patch/FELLOW.BIN":"ALF_ORIGINAL/DATA1/"+(id==17508?"SETEQUIP":id==17509?"CHECKOBJ":"USEITEM")+".BIN";
                Check(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative))).SequenceEqual(SHA256.HashData(bytes)),"Readable/effective identity");
            }
        }
        CanonicalPartyActions654.ValidateClosure(sources);Check(true,"required action helper cohort admitted");
        foreach(var id in sources.Keys)
        {var incomplete=new Dictionary<int,Sys4ResolvedScript>(sources);incomplete.Remove(id);var refused=false;try{CanonicalPartyActions654.ValidateClosure(incomplete);}catch(InvalidOperationException){refused=true;}Check(refused,"missing helper fails before action");}
        var fellow=sources[17527].Script;
        foreach(var pair in new[]{(0x37A0,0xB4u),(0x4EB0,0x55u),(0x50EC,0x55u),(0x4CBC,0x55u),(0x343C,3u),(0x35B0,0x51u)})
            Check(fellow.TryGetInstruction(pair.Item1,out var instruction)&&instruction.Opcode==pair.Item2,"authored refusal/removal/commit/use-consumption site");
        Check(fellow.TryGetInstruction(0x374C,out var mode)&&mode.Opcode==0x5B&&mode.Argument(1).Type==3&&mode.Argument(1).RawValue==0&&mode.Argument(2).RawValue==6,"clothing mode6 restriction is authored");
        foreach(var id in new[]{17565,17465,13373})Check(sources[17510].Script.Instructions.Any(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==id),"USEITEM literal helper admitted");
        var cohort=new Dictionary<int,Sys4ResolvedScript>(sources);
        using(var oracle=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/CodexParty626Audit/image-cohort-oracle.json"))))
            foreach(var pin in oracle.RootElement.GetProperty("sourcePins").EnumerateArray())
            {
                var id=pin.GetProperty("resource").GetInt32();var name=pin.GetProperty("name").GetString()!;var bytes=vfs.ReadAllBytes(name);
                Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==pin.GetProperty("sha256").GetString(),"pinned ordinary source cohort identity");
                if(!cohort.ContainsKey(id))cohort.Add(id,new Sys4ResolvedScript(id,name,Sys4ScriptParser.Parse(bytes)));
            }
        var movies=Sys4CanonicalPartyMovies.Inspect(cohort);
        Check(movies.Sources.Count==1&&movies.Sources[0].ResourceId==17515&&movies.Sources[0].Width==200&&movies.Sources[0].Height==64,"entire literal Party movie cohort from create/load pair");
        Check(movies.Scripts.Contains(17507)&&movies.Scripts.Contains(17510)&&movies.Scripts.Contains(13373),"transitive Status/item/revision movie audit");
        var missingStatus=new Dictionary<int,Sys4ResolvedScript>(cohort);missingStatus.Remove(17507);var movieRefused=false;
        try{Sys4CanonicalPartyMovies.Inspect(missingStatus);}catch(InvalidOperationException){movieRefused=true;}Check(movieRefused,"missing literal child cannot silently omit movie dependency");
        File.WriteAllText(Path.Combine(output,"party-actions654.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Effective/Readable action sources, refusal/removal/commit/use ownership sites and fail-closed helper admission. Actual initialized UI mutation/derived state/performance/native/user acceptance remain separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Party action source/closure checks");
    }
}
