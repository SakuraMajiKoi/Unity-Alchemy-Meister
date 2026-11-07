using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Enhance705Tests
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var sources=new Dictionary<int,Sys4ResolvedScript>();var pins=new List<object>();int key=0,checks=0;
  void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Enhance705: "+why);}
  void Add(string name)
  {
   if(!vfs.TryResolve(name,out var e))return;var bytes=e.ReadAllBytes();
   // Synthetic dictionary keys: planner does not execute or resolve scripts.
   sources[++key]=new Sys4ResolvedScript(key,e.LogicalId,Sys4ScriptParser.Parse(bytes));pins.Add(new{name,sha256=Convert.ToHexString(SHA256.HashData(bytes))});
  }
  Add("ENHANCE.BIN");Add("COINIT.BIN");
  var baseline=Sys4CanonicalEnhancePreparation705.PlanImages(sources);
  Check(baseline.Count==23,"all23 base clothing atlases planned together");
  Check(baseline.Contains(13773)&&!baseline.Contains(0),"reported first missing atlas included; reset scalar excluded");
  foreach(var ns in vfs.MountedAppendNamespaces)Add("$"+ns+"$COINIT.BIN");
  var mounted=Sys4CanonicalEnhancePreparation705.PlanImages(sources);
  Check(mounted.Count==26&&baseline.All(mounted.Contains),"all26 installed base/append clothing atlases planned together");
  foreach(var id in mounted){Check(vfs.ResolveNumeric(id).Length>0,"atlas numeric resource exists, metadata only");}
  bool Refuses(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
  var noProducer=sources.Where(p=>p.Value.LogicalId=="ENHANCE.BIN").ToDictionary(p=>p.Key,p=>p.Value);
  Check(Refuses(()=>Sys4CanonicalEnhancePreparation705.PlanImages(noProducer)),"missing clothing atlas producer refuses");
  var source=sources.Values.Single(x=>x.LogicalId=="ENHANCE.BIN");
  var missing=source.Script.Instructions.Where(i=>i.ByteOffset!=0x82C8).ToArray();
  var broken=new Dictionary<int,Sys4ResolvedScript>(sources);var pair=sources.Single(x=>x.Value.LogicalId=="ENHANCE.BIN");
  broken[pair.Key]=new Sys4ResolvedScript(pair.Value.NumericId,pair.Value.LogicalId,new Sys4Script(source.Script.Header,missing,60));
  Check(Refuses(()=>Sys4CanonicalEnhancePreparation705.PlanImages(broken)),"changed image-site family refuses");
  File.WriteAllText(Path.Combine(output,"enhance-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,baseAtlases=baseline,mountedAtlases=mounted,scope="Effective authored producer/consumer image contracts, all23 base/26 installed callback atlases, missing producer/changed family refusal and resource metadata only. No image decode, gameplay mutation, native/rendered acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
