using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 660: FIELD Info (INFO17528 → INFO1..8) image plan and driver source contracts on effective bytes.
// Numeric/identity checks only; no page text or imagery is printed or stored.
internal static class Info660Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Info660: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var pins=new List<object>();var scripts=new Dictionary<int,Sys4ResolvedScript>();
        Sys4ResolvedScript Load(int id){var e=vfs.ResolveNumeric(id);return new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(e.ReadAllBytes()));}
        foreach(var (id,relative) in new[]{(17735,"ENG_Patched/patch/FIELD.BIN"),(17528,"ALF_ORIGINAL/DATA1/INFO.BIN"),(17656,"ALF_ORIGINAL/DATA1/INFO1.BIN"),(17657,"ENG_Patched/patch/INFO2.bin"),(17658,"ENG_Patched/patch/INFO3.BIN"),(17659,"ENG_Patched/patch/INFO4.BIN"),(17660,"ENG_Patched/patch/INFO5.BIN"),(17661,"ENG_Patched/patch/INFO6.BIN"),(17662,"ENG_Patched/patch/INFO7.BIN"),(17663,"ENG_Patched/patch/INFO8.BIN")})
        {
            var entry=vfs.ResolveNumeric(id);var hash=Convert.ToHexString(SHA256.HashData(entry.ReadAllBytes())).ToLowerInvariant();
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            pins.Add(new{id,logical=entry.LogicalId,sha256=hash});
        }
        // Whole effective numeric script corpus: stricter than any runtime closure for the writer guard.
        var parsed=0;
        for(var id=0;id<plain.UniqueArchiveEntryCount+4096;id++)
        {
            string name;try{name=plain.GetNumericLogicalId(id);}catch{continue;}
            if(!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;
            try{scripts[id]=Load(id);parsed++;}catch{}
        }
        Check(Sys4CanonicalInfoImages.Pages.All(scripts.ContainsKey)&&scripts.ContainsKey(17528),"corpus contains INFO and pages");
        var plan=Sys4CanonicalInfoImages.Plan(scripts);checks++;
        var ext=new SortedDictionary<string,int>();
        foreach(var c in plan.Candidates){string e;try{e=Path.GetExtension(vfs.ResolveNumeric(c.Resource).LogicalId).ToUpperInvariant();}catch(Exception x){e="<"+x.GetType().Name+">";}if(e!=".AGF")e+="["+c.Resource+" cell"+c.Cell.ToString("X")+" by"+c.Writer+"@"+c.WriterOffset.ToString("X")+"]";ext[e]=ext.GetValueOrDefault(e)+1;}
        Check(ext.Keys.SequenceEqual(new[]{".AGF"}),"every admitted Info candidate is an AGF image: "+string.Join(",",ext.Select(p=>p.Key+":"+p.Value)));
        Check(plan.Candidates[0].Resource==17664,"INFO literal UI sheet first");
        foreach(var t in new[]{"contract3B6E92","item2DB4E8","portrait2B10BCc7","am13E874","skill3A10C8","ci3D1F4E"})Check(plan.PerTable[t]>0,"authored literal ids in "+t);
        // Description text: Info page calls join the audited Party caller font state (size16/weight0/face).
        var text=Sys4CanonicalPartyText.Inspect(scripts);checks++;
        // 662: the whole corpus also contains CONFIG, whose Text/Character samples add size22/weight1.
        Check(text.Columns.Count==8&&text.Sizes.SequenceEqual(new[]{16,22})&&text.Weights.SequenceEqual(new[]{0,1})&&text.AuthorsFace,"FELLOW2 + Info6 description columns at size16/weight0/face (+Config samples size22/weight1)");
        foreach(var (caller,b,target) in new[]{(17656,0x3D1205u,15634),(17662,0x3D2016u,13702),(17663,0x3D3C37u,17450)})
            Check(text.Columns.Single(c=>c.Caller==caller).Base==b&&text.Columns.Single(c=>c.Caller==caller).Targets.SequenceEqual(new[]{target}),"Info column "+caller+" targets "+target);
        foreach(var (caller,b) in new[]{(17658,0x2D2848u),(17659,0x2D2848u),(17661,0x3B1298u)})
            Check(text.Columns.Single(c=>c.Caller==caller).Base==b&&text.Columns.Single(c=>c.Caller==caller).Targets.SetEquals(text.Columns.First(c=>c.Caller==17527&&c.Base==b).Targets),"Info column "+caller+" equals Party column");
        var shows=text.Scripts.Sum(x=>x.Instructions.Count(i=>i.Opcode==0x6E));var ruby=text.Scripts.Sum(x=>x.Instructions.Count(i=>i.Opcode==0x196));
        foreach(var missing in new[]{17663,17656})
        {var cut=new Dictionary<int,Sys4ResolvedScript>(scripts);cut.Remove(missing);var refused=false;try{Sys4CanonicalPartyText.Inspect(cut);}catch(InvalidOperationException){refused=true;}Check(refused,"text plan without "+missing+" fails closed");}
        // Driver contracts.
        var pages=Sys4CanonicalInfoImages.Pages.Select(i=>scripts[i]).ToArray();
        CanonicalInfo660.ValidateSource(scripts[17735],scripts[17528],pages);checks++;
        // Fail closed.
        foreach(var missing in new[]{17528,17658,17662})
        {var cut=new Dictionary<int,Sys4ResolvedScript>(scripts);cut.Remove(missing);var refused=false;try{Sys4CanonicalInfoImages.Plan(cut);}catch(InvalidOperationException){refused=true;}Check(refused,"missing "+missing+" fails closed");}
        {var refused=false;try{CanonicalInfo660.ValidateSource(scripts[17735],scripts[17528],pages.Reverse().ToArray());}catch(InvalidOperationException){refused=true;}Check(refused,"swapped pages fail closed");}
        var summary=new{status="PASS",checks,pins,corpusScripts=parsed,candidates=plan.Candidates.Count,textScripts=text.Scripts.Count,textShows=shows,textRuby=ruby,appendUnprepared=plan.AppendUnprepared.Count,perTable=plan.PerTable,
            scope="Info image plan and driver source contracts on effective bytes. Image decode/cache cost, Unity presentation, return and user acceptance are separate."};
        File.WriteAllText(Path.Combine(output,"info660.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Info checks; corpus="+parsed+" candidates="+plan.Candidates.Count+" append="+plan.AppendUnprepared.Count+" textScripts="+text.Scripts.Count+" shows="+shows+" ruby="+ruby+" tables="+string.Join(",",plan.PerTable.Select(p=>p.Key+":"+p.Value)));
    }
}
