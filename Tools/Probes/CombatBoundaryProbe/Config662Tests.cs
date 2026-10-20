using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 662: FIELD Config (CONFIG17530 → CONFIG1..5) image plan and driver source contracts on effective bytes.
// Numeric/identity checks only; no page text or imagery is printed or stored.
internal static class Config662Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Config662: "+why);}
        bool Refused(Action a){try{a();return false;}catch(InvalidOperationException){return true;}}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var pins=new List<object>();var scripts=new Dictionary<int,Sys4ResolvedScript>();
        Sys4ResolvedScript Load(int id){var e=vfs.ResolveNumeric(id);return new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(e.ReadAllBytes()));}
        foreach(var (id,relative) in new[]{(17735,"ENG_Patched/patch/FIELD.BIN"),(17530,"ALF_ORIGINAL/DATA1/CONFIG.BIN"),(17638,"ALF_ORIGINAL/DATA1/CONFIG1.BIN"),(17639,"ENG_Patched/patch/CONFIG2.BIN"),
            (17640,"ALF_ORIGINAL/DATA1/CONFIG3.BIN"),(17641,"ENG_Patched/patch/CONFIG4.bin"),(17642,"ALF_ORIGINAL/DATA1/CONFIG5.BIN"),(17645,"ALF_ORIGINAL/DATA1/INITCONFIG2.BIN"),(13362,"ENG_Patched/DRAWCHP.BIN"),(17556,"ENG_Patched/DRAWOBJ.BIN")})
        {
            var entry=vfs.ResolveNumeric(id);var hash=Convert.ToHexString(SHA256.HashData(entry.ReadAllBytes())).ToLowerInvariant();
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            pins.Add(new{id,logical=entry.LogicalId,sha256=hash});scripts[id]=Load(id);
        }
        Check(Sys4CanonicalConfigImages.Plan(scripts)==17643,"CONFIG literal sheet 17643 is the only Config image");
        Check(Path.GetExtension(vfs.ResolveNumeric(17643).LogicalId).Equals(".AGF",StringComparison.OrdinalIgnoreCase),"17643 is an AGF image");
        var field=scripts[17735];var config=scripts[17530];var pages=CanonicalConfig662.Pages.Select(i=>scripts[i]).ToArray();
        CanonicalConfig662.ValidateSource(field,config,pages);checks++;
        // INITCONFIG2 (Default on every page) issues only banks the native settings owner implements.
        var init2=scripts[17645].Script;
        Check(init2.Instructions.Where(i=>i.Opcode==0xC6).Select(i=>(int)i.Argument(0).RawValue).SequenceEqual(new[]{0,1,2,3})&&init2.Instructions.Where(i=>i.Opcode==0x1BA).Select(i=>((int)i.Argument(0).RawValue,(int)i.Argument(1).RawValue)).SequenceEqual(new[]{(1,1),(2,1),(3,1)}),"INITCONFIG2 volume banks0..3 and enables (1..3,1)");
        // Text plan: CONFIG2/CONFIG4 window-0 samples join the ADV text plan with size22/weight1 (closure = these scripts + FELLOW for the planner).
        {
            var all=new Dictionary<int,Sys4ResolvedScript>();
            for(var id=0;id<plain.UniqueArchiveEntryCount+4096;id++){string n;try{n=plain.GetNumericLogicalId(id);}catch{continue;}if(!n.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;try{all[id]=Load(id);}catch{}}
            var text=Sys4CanonicalPartyText.Inspect(all);checks++;
            Check(text.Scripts.Contains(all[17639].Script)&&text.Scripts.Contains(all[17641].Script)&&text.Sizes.Contains(22)&&text.Weights.Contains(1),"Config samples in the ADV text plan");
            var cut=new Dictionary<int,Sys4ResolvedScript>(all);cut[17639]=all[17640];Check(Refused(()=>Sys4CanonicalPartyText.Inspect(cut)),"wrong Text page fails closed");
        }
        // Fail closed.
        Check(Refused(()=>CanonicalConfig662.ValidateSource(field,config,pages.Reverse().ToArray())),"swapped pages fail closed");
        Check(Refused(()=>CanonicalConfig662.ValidateSource(config,config,pages)),"wrong FIELD fails closed");
        {var cut=new Dictionary<int,Sys4ResolvedScript>(scripts);cut.Remove(17640);Check(Refused(()=>Sys4CanonicalConfigImages.Plan(cut)),"missing page fails closed");}
        {var cut=new Dictionary<int,Sys4ResolvedScript>(scripts);cut[17638]=scripts[13362];Check(Refused(()=>Sys4CanonicalConfigImages.Plan(cut)),"page with image loads fails closed");}
        File.WriteAllText(Path.Combine(output,"config662.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Config image plan and driver source contracts on effective bytes. Unity presentation, audible output, return and user acceptance are separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Config checks");
    }
}
