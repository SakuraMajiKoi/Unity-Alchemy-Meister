using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 658: Party item/skill description text planner on effective authored bytes.
// Numeric/identity checks only; no description text is printed or stored.
internal static class PartyText658Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("PartyText658: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var closure=new Dictionary<int,Sys4ResolvedScript>();var pins=new List<object>();
        // Effective bytes must equal the Readable copies used for the audit.
        var audited=new (int Id,string Readable)[]{
            (17527,"ENG_Patched/patch/FELLOW.BIN"),(0x450A,"ENG_Patched/patch/ITINIT.bin"),(0x450B,"ENG_Patched/patch/SKINIT.bin"),
            (15700,"ENG_Patched/patch/ITMES.bin"),(17046,"ENG_Patched/patch/SKMES.bin")};
        foreach(var (id,relative) in audited)
        {
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Check(string.Equals(Path.GetFileNameWithoutExtension(entry.LogicalId),Path.GetFileNameWithoutExtension(relative),StringComparison.OrdinalIgnoreCase),"numeric id names audited script "+id);
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            closure[id]=new Sys4ResolvedScript(id,entry.LogicalId,Sys4ScriptParser.Parse(bytes));pins.Add(new{id,logical=entry.LogicalId,sha256=hash});
        }
        var plan=Sys4CanonicalPartyText.Inspect(closure);
        Check(plan.Columns.Count==2,"two audited description columns");
        Check(plan.Columns[0].Base==0x2D2848&&plan.Columns[0].Stride==2000&&plan.Columns[0].Targets.SequenceEqual(new[]{15700}),"item column targets ITMES only");
        Check(plan.Columns[1].Base==0x3B1298&&plan.Columns[1].Stride==1000&&plan.Columns[1].Targets.SequenceEqual(new[]{17046}),"skill column targets SKMES only");
        Check(plan.Scripts.Count==2&&plan.Sizes.SequenceEqual(new[]{16})&&plan.Weights.SequenceEqual(new[]{0})&&plan.AuthorsFace,"caller font state size16/weight0/face");
        Check(plan.Scripts.Sum(s=>s.Instructions.Count(i=>i.Opcode==0x6E))==3485+1204,"complete literal show census");
        foreach(var id in new[]{17527,15700,17046})
        {
            var missing=new Dictionary<int,Sys4ResolvedScript>(closure);missing.Remove(id);var refused=false;
            try{Sys4CanonicalPartyText.Inspect(missing);}catch(InvalidOperationException){refused=true;}
            Check(refused,"missing "+id+" fails closed");
        }
        // Without the column writers there are no literal targets: refused, never an empty plan.
        {
            var noWriters=closure.Where(p=>p.Key is 17527 or 15700 or 17046).ToDictionary(p=>p.Key,p=>p.Value);var refused=false;
            try{Sys4CanonicalPartyText.Inspect(noWriters);}catch(InvalidOperationException){refused=true;}
            Check(refused,"absent column writers fail closed");
        }
        File.WriteAllText(Path.Combine(output,"party-text658.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Planner identity/census on effective authored bytes. Glyph preparation, Unity draw, native pixels and user acceptance are separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Party text planner checks");
    }
}
