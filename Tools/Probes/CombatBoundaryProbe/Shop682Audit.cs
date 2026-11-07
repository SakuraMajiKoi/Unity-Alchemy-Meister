using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Shop682Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
  var image=vfs.ResolveNumeric(17480);
  File.WriteAllText(Path.Combine(output,"missing-resource.json"),JsonSerializer.Serialize(new{resource=17480,image.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(image.ReadAllBytes())).ToLowerInvariant(),scope="Metadata only; resource not decoded or viewed"}));
  foreach(var name in new[]{"SHOP.BIN","TOWN.BIN","SC1300.BIN","SC1340.BIN","SELSTAGE.BIN","ALLMAP.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);
   var readable=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched",name=="TOWN.BIN"?name:"patch/"+name);
   if(!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))))throw new Exception("Shop682 effective/Readable mismatch "+name);
   var script=Sys4ScriptParser.Parse(bytes);
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})}));
  }
  var shop=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SHOP.BIN"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var closure=new Dictionary<int,Sys4ResolvedScript>();
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN")),closure,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17741,PrepareTownTransition=true,PrepareMapTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
  var shopId=Sys4CanonicalShopPreparation682.Resource(vfs);
  if(!closure.TryGetValue(shopId,out var coldShop)||coldShop.LogicalId!="SHOP.BIN")throw new Exception("Shop682 missing from explicit cold closure");
  var expected=shop.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Where(i=>i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().OrderBy(x=>x).ToArray();
  var plan=Sys4CanonicalShopPreparation682.PlanImages(coldShop.Script);
  if(!plan.SequenceEqual(expected)||!plan.Contains(17480))throw new Exception("Shop682 omitted an authored literal image");
  File.WriteAllText(Path.Combine(output,"shop682-plan.json"),JsonSerializer.Serialize(new{status="PASS",images=plan.Select(id=>new{id,logicalId=vfs.ResolveNumeric(id).LogicalId,sha256=Convert.ToHexString(SHA256.HashData(vfs.ResolveNumeric(id).ReadAllBytes())).ToLowerInvariant()}),scope="All effective SHOP literal image loads covered, normal-key source contract validated; metadata only, no image viewing"}));
  Console.WriteLine("Shop682 effective/Readable numeric audit PASS; strings redacted; no images viewed");
 }
}
