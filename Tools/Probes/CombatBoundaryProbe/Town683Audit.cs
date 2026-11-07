using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Town683Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  File.WriteAllText(Path.Combine(output,"frontiers.json"),JsonSerializer.Serialize(new{resources=new[]{10642,17737,17282}.Select(id=>new{id,logicalId=((IReadOnlyVfsResourceCatalog)raw).GetNumericLogicalId(id),coldAllowed=admission.CanPrepareCold(id)}),scope="Catalog/admission metadata only; protected source never resolved/read"}));
  foreach(var name in new[]{"SYSTEM4.BIN","ARENA.BIN","SIINIT.BIN","SCINIT.BIN","TOWN.BIN","SC1350.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);var patch=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch",name);
   var readable=File.Exists(patch)?patch:Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",name);
   if(name is "TOWN.BIN" or "SCINIT.BIN")readable=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched",name);
   if(!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))))throw new Exception("Town683 effective/Readable mismatch "+name);
   var script=Sys4ScriptParser.Parse(bytes);
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})}));
  }
  var closure=new Dictionary<int,Sys4ResolvedScript>();var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,closure,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17741,PrepareTownTransition=true,PrepareMapTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
  var arena=closure[Sys4CanonicalArenaPreparation683.Resource(system,vfs)].Script;
  var plan=Sys4CanonicalArenaPreparation683.PlanImages(arena);
  if(!plan.SequenceEqual(arena.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().OrderBy(x=>x)))throw new Exception("Town683 Arena images incomplete");
  if(closure.ContainsKey(17282)||admission.CanPrepareCold(17282))throw new Exception("Town683 protected child admission changed");
  File.WriteAllText(Path.Combine(output,"arena683-plan.json"),JsonSerializer.Serialize(new{status="PASS",arenaResource=17737,coldClosureContainsArena=true,protectedChildDeferred=true,images=plan.Select(id=>new{id,logicalId=vfs.ResolveNumeric(id).LogicalId,sha256=Convert.ToHexString(SHA256.HashData(vfs.ResolveNumeric(id).ReadAllBytes())).ToLowerInvariant()}),scope="Guarded cold closure, exact root and all normal image loads; protected child never resolved/read, no scenario execution or gameplay acceptance"}));
  Console.WriteLine("Town683 effective/Readable audit PASS; strings redacted and protected payload unopened");
 }
}
