using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 662: FIELD Config (goal5) inventory. Effective CONFIG family identities and numeric structure only:
// literal calls, direct image-load sites, opcode census. No text, imagery or audio is printed or stored.
internal static class Config662Inventory
{
    internal static void Run(string root,string output)
    {
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var names=new Dictionary<int,string>();
        for(var id=0;id<plain.UniqueArchiveEntryCount+4096;id++){string n;try{n=plain.GetNumericLogicalId(id);}catch{continue;}if(n.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))names[id]=n;}
        var readable=Directory.EnumerateFiles(Path.Combine(root,"Doc/Readable_BIN_Files"),"*.*",SearchOption.AllDirectories).Where(p=>p.EndsWith(".bin",StringComparison.OrdinalIgnoreCase)&&!p.Contains("Docs"))
            .GroupBy(p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant()).ToDictionary(g=>g.Key,g=>g.Select(p=>Path.GetRelativePath(Path.Combine(root,"Doc/Readable_BIN_Files"),p).Replace('\\','/')).ToArray());
        var pending=new Queue<int>(names.Where(p=>p.Value.ToUpperInvariant().Contains("CONFIG")).Select(p=>p.Key));
        var seen=new HashSet<int>();var rows=new List<object>();
        while(pending.Count>0)
        {
            var id=pending.Dequeue();if(!seen.Add(id)||!names.ContainsKey(id))continue;
            var e=vfs.ResolveNumeric(id);var bytes=e.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Sys4Script s;try{s=Sys4ScriptParser.Parse(bytes);}catch(Exception x){rows.Add(new{id,logical=e.LogicalId,sha256=hash,parse=x.GetType().Name});continue;}
            var calls=s.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>new{at=i.ByteOffset.ToString("X"),target=unchecked((int)i.Argument(0).RawValue),name=names.GetValueOrDefault(unchecked((int)i.Argument(0).RawValue))}).ToArray();
            var dynamicCalls=s.Instructions.Where(i=>i.Opcode==3&&!(i.ArgumentCount==1&&i.Argument(0).Type==0)).Select(i=>i.ByteOffset.ToString("X")).ToArray();
            foreach(var c in calls)pending.Enqueue(c.target);
            var images=s.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>new{at=i.ByteOffset.ToString("X"),op=i.Opcode.ToString("X"),args=Enumerable.Range(0,i.ArgumentCount).Select(k=>i.Argument(k).Type+":"+i.Argument(k).RawValue.ToString("X")).ToArray()}).ToArray();
            var census=s.Instructions.GroupBy(i=>i.Opcode).OrderBy(g=>g.Key).ToDictionary(g=>g.Key.ToString("X"),g=>g.Count());
            rows.Add(new{id,logical=e.LogicalId,sha256=hash,readable=readable.GetValueOrDefault(hash),instructions=s.Instructions.Count,calls,dynamicCalls,images,census});
        }
        File.WriteAllText(Path.Combine(output,"config662-inventory.json"),JsonSerializer.Serialize(new{scope="CONFIG family numeric inventory on effective bytes",rows},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("INVENTORY "+rows.Count+" scripts");
    }
}
