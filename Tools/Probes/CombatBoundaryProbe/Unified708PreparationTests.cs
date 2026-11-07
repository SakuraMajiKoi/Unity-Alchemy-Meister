using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Unified708PreparationTests
{
 internal static void Run(string root,string output)
 {
  var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));int checks=0;
  void Check(bool value,string name){checks++;if(!value)throw new Exception("Unified708 preparation: "+name);}
  var profiles=new List<object>();
  foreach(var debug in new[]{0,17741,17742,17745})
  {
   var closure=new Dictionary<int,Sys4ResolvedScript>();
   Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,closure,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=debug,PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
   foreach(var name in new[]{"TOWN.BIN","ALLMAP.BIN","SHOP.BIN","ARENA.BIN","STUDIO.BIN","ENHANCE.BIN","SELGEM.BIN","SELSEWUP.BIN"})Check(closure.Values.Any(x=>x.LogicalId==name),"root "+name+" debug="+debug);
   Check(!closure.ContainsKey(17282)&&!admission.CanPrepareCold(17282),"protected optional child excluded");
   Check(Sys4CanonicalShopPreparation682.PlanImages(closure.Values.Single(x=>x.LogicalId=="SHOP.BIN").Script).Contains(17480),"Shop image17480");
   Check(Sys4CanonicalEnhancePreparation705.PlanImages(closure).Contains(13773),"Enhance board family");
   Check(Sys4CanonicalEnhanceMovies706.Inspect(closure).Count==1,"Enhance purchase movie");
   profiles.Add(new{debug,scripts=closure.Count,scope="Guarded cold metadata only, no script execution or protected source access"});
  }
  File.WriteAllText(Path.Combine(output,"unified-preparation.json"),JsonSerializer.Serialize(new{status="PASS",checks,profiles,scope="Shared options/cold reachable roots and existing resource planners; actual Unity initialization and device effects require separate exact-binary routes."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
