using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using System.Security.Cryptography;
using System.Text.Json;
internal static class Workshop676Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));var cache=new Dictionary<int,Sys4ResolvedScript>();
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17742,PrepareTownTransition=true,PrepareWorkshopTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
  var studio3=cache.Values.Single(x=>x.LogicalId=="STUDIO3.BIN").Script;
  var submenu=vfs.ResolveNumeric(Sys4CanonicalScriptClosure.LiteralCall(studio3,0xB0)).LogicalId;
  foreach(var name in new[]{"STUDIO.BIN","STUDIO3.BIN","ALCHEMY.BIN",submenu,"SC1020.BIN"})
  {
   var source=vfs.Resolve(name);var bytes=source.ReadAllBytes();var script=Sys4ScriptParser.Parse(bytes);
   var data=new{logicalId=name,source=source.SourcePath,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),instructions=script.Instructions.Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue})})};
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(data));
  }
  Console.WriteLine("Workshop676 numeric audit PASS; no string payloads/assets viewed");
 }
}
