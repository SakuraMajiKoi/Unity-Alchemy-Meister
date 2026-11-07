using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Map680Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
  foreach(var name in new[]{"ALLMAP.BIN","TOWN.BIN","SC0000.BIN","TITLE.BIN","DEBUGAM.BIN","SELSTAGE.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);var script=Sys4ScriptParser.Parse(bytes);
   var readable=name=="DEBUGAM.BIN"?Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",name):Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched",name=="TOWN.BIN"?name:"patch/"+name);
   if(!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))))throw new Exception("Map680 effective/Readable identity mismatch "+name);
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})},new JsonSerializerOptions{WriteIndented=true}));
  }
  var town=Sys4ScriptParser.Parse(vfs.ReadAllBytes("TOWN.BIN"));
  var block=town.Instructions.Where(i=>i.ByteOffset>=0x2BCC&&i.ByteOffset<0x2C7C).ToList();
  block.Add(new Sys4Instruction(0x2F38,2,"bounded source return",Array.Empty<Sys4Argument>()));
  var vm=new Sys4Vm();vm.StartRootScript(new Sys4Script(town.Header,block,0x2F3C),"bounded Town World return");
  vm.SetGlobalInteger(0,3);vm.SetGlobalInteger(0x3678,1);vm.SetGlobalInteger(0x428C,0);
  var trace=vm.StepFrame(100);
  if(trace.StopReason!=Sys4VmStopReason.Completed||!vm.TryGetGlobalInteger(0,out var mode)||mode!=2||!vm.TryGetGlobalInteger(2,out var prior)||prior!=3)throw new Exception("Town680 authored ordinary location1 return contract failed "+trace.StopLabel);
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  var id=Sys4CanonicalScriptClosure.LiteralCall(system,0x1B68);
  Sys4CanonicalDebugFieldEntry.ValidateSource(Sys4CanonicalScriptClosure.ReadInput(17733,vfs),Sys4CanonicalScriptClosure.ReadInput(17741,vfs),Sys4CanonicalDebugFieldEntry.Variant.FullMap);
  if(vfs.ResolveNumeric(id).LogicalId!="ALLMAP.BIN")throw new Exception("SYSTEM4 mode2 effective map identity changed");
  var history=Sys4ScriptParser.Parse(vfs.ReadAllBytes("HISTORY.BIN"));
  var allmap=Sys4ScriptParser.Parse(vfs.ReadAllBytes("ALLMAP.BIN"));
  var saveBlock=allmap.Instructions.Where(i=>i.ByteOffset>=0x12E4&&i.ByteOffset<0x1330).Concat(new[]{new Sys4Instruction(0x1B6C,2,"bounded native refusal branch",Array.Empty<Sys4Argument>())}).ToList();
  var saveScript=new Sys4Script(allmap.Header,saveBlock,0x1B70);
  foreach(var slot in new[]{0,1,-1,int.MinValue,int.MaxValue})
  {
   var refusal=new Sys4Vm();refusal.AttachDevelopmentMapSaveRefusal681(saveScript);refusal.StartRootScript(saveScript,"bounded ALLMAP native-save refusal");refusal.SetGlobalInteger(0xFD42D,slot);
   var stopped=refusal.StepFrame(100);
   if(stopped.StopReason!=Sys4VmStopReason.Completed||!refusal.TryGetGlobalInteger(0x4F8,out var result)||result!=1||refusal.DevelopmentMapSaveRefusals681!=1)throw new Exception("Map681 development refusal did not follow authored failed-save branch");
  }
  var denied=new Sys4Vm();denied.StartRootScript(saveScript,"non-development save unsupported");
  if(denied.StepFrame(100).StopReason!=Sys4VmStopReason.UnsupportedOpcode)throw new Exception("Map681 save opcode enabled without explicit refusal profile");
  File.WriteAllText(Path.Combine(output,"map681-save-refusal.json"),JsonSerializer.Serialize(new{status="PASS",checks=6,result=1,scope="Five evaluated slot values all take exact authored failed-save branch; no-policy opcode stays unsupported; no filesystem/native save implementation"}));
  foreach(var site in new[]{(0x62B0,1u),(0x62F4,9u)})
   if(!history.TryGetInstruction(site.Item1,out var i)||i.Opcode!=0x20A||i.ArgumentCount!=1||i.Argument(0).Type!=0||i.Argument(0).RawValue!=site.Item2)throw new Exception("HISTORY authored message redraw site changed");
  File.WriteAllText(Path.Combine(output,"contract.json"),JsonSerializer.Serialize(new{status="PASS",townWorldMode=mode,previousMode=prior,mapResource=id,scope="Exact bounded authored Town ordinary location1 return and SYSTEM4 target; HISTORY redraw sites only; no rendering, event-priority or gameplay acceptance"}));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var cache=new Dictionary<int,Sys4ResolvedScript>();
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17741,PrepareTownTransition=true,PrepareMapTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
  if(!cache.ContainsKey(id))throw new Exception("Map681 opt-in cold closure failed to prepare authored map resource");
  var images=Sys4CanonicalMapPreparation681.PlanImages(cache);
  var refs=cache.Values.SelectMany(s=>s.Script.Instructions.Where(i=>i.Arguments.Any(a=>a.Type!=2&&a.RawValue is 1490 or 0x13EBA2 or 0x367A)).Select(i=>new{s.NumericId,s.LogicalId,at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}));
  var jumpEntry=vfs.ResolveNumeric(17693);var jumpBytes=jumpEntry.ReadAllBytes();
  if(!SHA256.HashData(jumpBytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/SCJUMP.BIN")))))throw new Exception("SCJUMP effective/Readable identity mismatch");
  var jump=cache[17693].Script;
  File.WriteAllText(Path.Combine(output,"world1490-guard.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(jumpBytes)).ToLowerInvariant(),scope="Numeric World location1 event1490 guard/write only; no scene payload",instructions=jump.Instructions.Where(i=>i.WordOffset>=106380&&i.WordOffset<106536).Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})},new JsonSerializerOptions{WriteIndented=true}));
  File.WriteAllText(Path.Combine(output,"world1490-refs.json"),JsonSerializer.Serialize(refs,new JsonSerializerOptions{WriteIndented=true}));
  File.WriteAllText(Path.Combine(output,"map681-plan.json"),JsonSerializer.Serialize(new{status="PASS",scripts=cache.Count,images=images.Select(x=>new{x.Resource,x.Divided,logicalId=vfs.ResolveNumeric(x.Resource).LogicalId,sha256=Convert.ToHexString(SHA256.HashData(vfs.ResolveNumeric(x.Resource).ReadAllBytes())).ToLowerInvariant()}),scope="Cold source-derived map image metadata only; no image viewing or gameplay acceptance"},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("Map680 effective/Readable numeric audit PASS; all string operands redacted");
 }
}
