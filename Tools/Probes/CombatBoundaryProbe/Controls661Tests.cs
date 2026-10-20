using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 661: FIELD map controls (focus 9, 16..21) driver source contracts on effective bytes. Numeric checks only.
internal static class Controls661Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Controls661: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);var pins=new List<object>();var s=new Dictionary<int,Sys4ResolvedScript>();
        foreach(var (id,relative) in new[]{(17735,"ENG_Patched/patch/FIELD.BIN"),(17466,"ALF_ORIGINAL/DATA1/SBUNKI.BIN")})
        {
            var e=vfs.ResolveNumeric(id);var bytes=e.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            s[id]=new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(bytes));pins.Add(new{id,logical=e.LogicalId,sha256=hash});
        }
        CanonicalFieldControls661.ValidateSource(s[17735],s[17466]);checks++;
        var refused=false;try{CanonicalFieldControls661.ValidateSource(s[17466],s[17735]);}catch(InvalidOperationException){refused=true;}Check(refused,"swapped identities fail closed");
        File.WriteAllText(Path.Combine(output,"controls661.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="FIELD control driver source contracts on effective bytes; Unity behaviour and user acceptance separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" FIELD control source checks");
    }
}
