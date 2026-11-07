using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Replay703Audit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var initBytes=vfs.ReadAllBytes("SPINIT.BIN");var init=Sys4ScriptParser.Parse(initBytes);var vm=new Sys4Vm();
  foreach(var i in init.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))vm.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);var guarded=admission.Guard(vfs);
  var entries=ReplaySceneCatalog.Read(vm,_=>true).PopulatedEntries.Where(e=>e.Category==ReplaySceneCatalog.FirstCategory&&e.Slot>=1&&e.Slot<=CollectionShellPresentationPolicy.ReplayEntryLayerCount).ToArray();
  if(entries.Length!=CollectionShellPresentationPolicy.ReplayEntryLayerCount)throw new Exception("First-page registry extent changed");
  var rows=new List<object>();
  foreach(var item in entries)
  {
   var id=item.SceneId;
   // Explicit workspace exclusion before source resolution, never a scene-content heuristic.
   if(vfs.GetNumericLogicalId(id).Equals("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new Exception("Excluded source; no access performed");
   bool registered=false;try{admission.DemandNumeric(id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){registered=true;}
   if(!registered)throw new Exception("Candidate is not maintained registry metadata");
   var bytes=vfs.ResolveNumeric(id).ReadAllBytes();var sc=Sys4ScriptParser.Parse(bytes);
   var calls=sc.Instructions.Where(i=>i.Opcode==3).Select(i=>new{offset=i.ByteOffset,type=i.Argument(0).Type,id=unchecked((int)i.Argument(0).RawValue)}).ToArray();
   var dependencies=new List<object>();
   foreach(var call in calls.Where(x=>x.type==0).DistinctBy(x=>x.id))
   {
    // No protected dependency resolution. Ordinary literal helpers only.
    admission.DemandNumeric(call.id);var entry=guarded.ResolveNumeric(call.id);
    dependencies.Add(new{id=call.id,isScript=entry.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase),sha256=entry.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)?Convert.ToHexString(SHA256.HashData(entry.ReadAllBytes())):null});
   }
   rows.Add(new{category=item.Category,slot=item.Slot,id,sha256=Convert.ToHexString(SHA256.HashData(bytes)),opcodes=sc.Instructions.GroupBy(i=>i.Opcode).ToDictionary(g=>g.Key.ToString("X"),g=>g.Count()),calls,dependencies,images=sc.Instructions.Where(i=>i.Opcode==0x1F9).Select(i=>new{offset=i.ByteOffset,args=i.Arguments.Select(a=>new{type=a.Type,value=a.RawValue}).ToArray()}).ToArray()});
  }
  File.WriteAllText(Path.Combine(output,"first-page-control.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",initializerSha256=Convert.ToHexString(SHA256.HashData(initBytes)),roots=rows,scope="Bounded first authored category/page eight roots, numeric control and ordinary literal helper identities only. No scene string lookup, CG/RGB/voice decode, execution or acceptance. SC5300 explicitly refused before source resolution."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
