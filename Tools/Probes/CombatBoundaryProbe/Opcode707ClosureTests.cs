using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Opcode707ClosureTests
{
 internal static void Run(string root,string output)
 {
  var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Opcode707 closure "+why);}
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));var reports=new List<object>();
  foreach(bool map in new[]{false,true})
  {
   var closure=new Dictionary<int,Sys4ResolvedScript>();
   Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,closure,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=map?17741:17742,PrepareTownTransition=true,PrepareMapTransition=map,PrepareWorkshopTransition=!map,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
   foreach(var name in new[]{"TOWN.BIN","ALLMAP.BIN","SHOP.BIN","ARENA.BIN","STUDIO.BIN","ENHANCE.BIN","SELGEM.BIN","SELSEWUP.BIN"})Check(closure.Values.Any(x=>x.LogicalId==name),"reachable root prepared map="+map+" name="+name);
   Check(!closure.ContainsKey(17282)&&!admission.CanPrepareCold(17282),"protected optional child stays cold-refused");
   var shop=closure.Values.Single(x=>x.LogicalId=="SHOP.BIN").Script;var images=Sys4CanonicalShopPreparation682.PlanImages(shop);Check(images.Contains(17480),"reported missing Shop image covered");
   Check(Sys4CanonicalEnhancePreparation705.PlanImages(closure).Contains(13773),"initial clothing board family covered");Check(Sys4CanonicalEnhanceMovies706.Inspect(closure).Count==1,"purchase movie prepared for either Town profile");
   reports.Add(new{map,scope="Guarded metadata-only closure, no scripts executed or protected source accessed",roots=closure.Values.Select(x=>x.LogicalId).Where(n=>new[]{"TOWN.BIN","ALLMAP.BIN","SHOP.BIN","ARENA.BIN","STUDIO.BIN","ENHANCE.BIN"}.Contains(n)),shopImages=images,sourcePins=closure.Values.Where(x=>x.LogicalId is "SYSTEM4.BIN" or "SHOP.BIN" or "ENHANCE.BIN").Select(x=>new{x.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(vfs.ResolveNumeric(x.NumericId).ReadAllBytes()))})});
  }
  File.WriteAllText(Path.Combine(output,"town-closure-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,profiles=reports},new JsonSerializerOptions{WriteIndented=true}));
 }
}
