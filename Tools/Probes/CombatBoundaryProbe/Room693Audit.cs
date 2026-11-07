using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Room693Audit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var names=new List<(int Id,string Name)>();
  for(var id=0;;id++)
  {
   string n;try{n=vfs.GetNumericLogicalId(id);}catch(FileNotFoundException){break;}
   if(n.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)&&(n.Contains("INIT",StringComparison.OrdinalIgnoreCase)||n.StartsWith("CG",StringComparison.OrdinalIgnoreCase)))names.Add((id,n));
  }
  if(!names.Any(x=>x.Name.Equals("INIT2.BIN",StringComparison.OrdinalIgnoreCase)))throw new Exception("Catalog discovery did not reach required INIT2");
  var reports=new List<object>();
  foreach(var (id,name) in names)
  {
   // Only native initialization/catalog scripts. Never follow scenario calls or resolve media.
   var bytes=vfs.ReadAllBytes(name);var sc=Sys4ScriptParser.Parse(bytes);
   var writes=sc.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0).Select(i=>new{at=i.ByteOffset,cell=i.Argument(0).RawValue,value=i.Argument(1).RawValue}).ToArray();
   reports.Add(new{id,name,sha256=Convert.ToHexString(SHA256.HashData(bytes)),instructions=sc.Instructions.Count,literalGlobalWrites=writes,scope="Numeric init/catalog assignments only; strings redacted, no media resolution/decode/render/audio or scene progression."});
   Console.WriteLine(name+" id="+id+" instructions="+sc.Instructions.Count+" literalWrites="+writes.Length);
  }
  File.WriteAllText(Path.Combine(output,"init-catalog-assignments.json"),JsonSerializer.Serialize(new{status="PASS_NUMERIC_METADATA_ONLY",scripts=reports,scope="Base catalog INIT/CG script metadata; names are discovery only, not content classification. No protected image/text/voice lookup."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
