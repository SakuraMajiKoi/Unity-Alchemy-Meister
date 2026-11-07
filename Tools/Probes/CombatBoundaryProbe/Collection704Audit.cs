using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Collection704Audit
{
 internal static void Gallery(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vm=new Sys4Vm();var inputs=new List<object>();var roles=new List<string>{"CGINIT.BIN","EUINIT.BIN","ITINIT.BIN"};
  if(vfs is IReadOnlyVfsAppendMounts mounts)foreach(var ns in mounts.MountedAppendNamespaces){roles.Add("$"+ns+"$CGINIT.BIN");roles.Add("$"+ns+"$EUINIT.BIN");roles.Add("$"+ns+"$ITINIT.BIN");}
  foreach(var role in roles)
  {
   if(!vfs.TryResolve(role,out var e))continue;var bytes=e.ReadAllBytes();var sc=Sys4ScriptParser.Parse(bytes);
   foreach(var i in sc.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))vm.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));
   inputs.Add(new{role,sha256=Convert.ToHexString(SHA256.HashData(bytes))});
  }
  var exists=new Sys4CanonicalResourceAvailability689(vfs);var catalog=GalleryCgCatalog.Read(vm,exists.Exists);
  var wardrobe=Sys4DevelopmentGalleryClothing704.Eligible(vm,Enumerable.Range(1,19));
  var rows=catalog.Entries.Select(e=>new{e.Row,e.Category,e.Position,e.ResourceId,e.ResourceAvailable}).ToArray();
  File.WriteAllText(Path.Combine(output,"gallery-catalog.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",inputs,eligibleRows=catalog.EligibleRowCount,cells=rows.Length,selectable=catalog.SelectableEntries.Count,wardrobe,rows,scope="Literal initializer replay/catalog availability metadata only; no media bytes, string lookup or runtime/unlock acceptance. Clothing selector owner remains distinct."},new JsonSerializerOptions{WriteIndented=true}));
 }
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);var guarded=admission.Guard(vfs);
  var prefixes=new List<string>{""};if(vfs is IReadOnlyVfsAppendMounts mounts)prefixes.AddRange(mounts.MountedAppendNamespaces.Select(n=>"$"+n+"$"));
  var entries=new List<ReplaySceneEntry>();var inputs=new List<object>();
  foreach(var prefix in prefixes)
  {
   if(!vfs.TryResolve(prefix+"SPINIT.BIN",out var source))continue;
   var bytes=source.ReadAllBytes();var script=Sys4ScriptParser.Parse(bytes);var vm=new Sys4Vm();
   foreach(var i in script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))vm.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));
   entries.AddRange(ReplaySceneCatalog.Read(vm,_=>true).PopulatedEntries);
   inputs.Add(new{role=prefix+"SPINIT.BIN",sha256=Convert.ToHexString(SHA256.HashData(bytes))});
  }
  entries=entries.DistinctBy(e=>(e.Category,e.Slot,e.SceneId)).OrderBy(e=>e.Category).ThenBy(e=>e.Slot).ToList();
  var rows=new List<object>();
  foreach(var item in entries)
  {
   var id=item.SceneId;
   // Explicit workspace exclusion before source resolution, never a scene-content heuristic.
   if(vfs.GetNumericLogicalId(id).Equals("SC5300.BIN",StringComparison.OrdinalIgnoreCase)){rows.Add(new{category=item.Category,slot=item.Slot,id,excluded=true,reason="explicit workspace exclusion before source resolution"});continue;}
   bool registered=false;try{admission.DemandNumeric(id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){registered=true;}
   if(!registered)throw new Exception("Candidate is not maintained registry metadata");
   var bytes=vfs.ResolveNumeric(id).ReadAllBytes();var sc=Sys4ScriptParser.Parse(bytes);
   var calls=sc.Instructions.Where(i=>i.Opcode==3).Select(i=>new{offset=i.ByteOffset,type=i.Argument(0).Type,id=unchecked((int)i.Argument(0).RawValue)}).ToArray();
   var dependencies=new List<object>();var blocked=false;
   foreach(var call in calls.Where(x=>x.type==0).DistinctBy(x=>x.id))
   {
    // No protected dependency resolution. Ordinary literal helpers only.
    if(vfs.GetNumericLogicalId(call.id).Equals("SC5300.BIN",StringComparison.OrdinalIgnoreCase)){blocked=true;dependencies.Add(new{id=call.id,excluded=true});continue;}
    try{admission.DemandNumeric(call.id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){blocked=true;dependencies.Add(new{id=call.id,registeredDependency=true});continue;}
    var entry=guarded.ResolveNumeric(call.id);
    dependencies.Add(new{id=call.id,isScript=entry.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase),sha256=entry.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)?Convert.ToHexString(SHA256.HashData(entry.ReadAllBytes())):null});
   }
   rows.Add(new{category=item.Category,slot=item.Slot,id,blocked,sha256=Convert.ToHexString(SHA256.HashData(bytes)),opcodes=sc.Instructions.GroupBy(i=>i.Opcode).ToDictionary(g=>g.Key.ToString("X"),g=>g.Count()),calls,dependencies,images=sc.Instructions.Where(i=>i.Opcode==0x1F9).Select(i=>new{offset=i.ByteOffset,args=i.Arguments.Select(a=>new{type=a.Type,value=a.RawValue}).ToArray()}).ToArray()});
  }
  File.WriteAllText(Path.Combine(output,"catalog-control.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",initializers=inputs,roots=rows,scope="Complete maintained base/mounted Replay registry metadata, numeric control and ordinary literal helper identities only. No scene string lookup, CG/RGB/voice decode, execution or acceptance. SC5300 explicitly refused before source resolution."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
