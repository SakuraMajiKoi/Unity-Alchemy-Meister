using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Enhance706Tests
{
 internal static void Run(string root,string output)
 {
  var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);var e=vfs.Resolve("ENHANCE.BIN");var bytes=e.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Enhance706 "+why);}
  Check(hash=="EA6A0291F07A58515B814D81934DC6068B6B95E63D664F046272558749A2C77D","effective source identity unchanged");
  var sc=Sys4ScriptParser.Parse(bytes);var sources=new Dictionary<int,Sys4ResolvedScript>{{1,new Sys4ResolvedScript(1,e.LogicalId,sc)}};
  var plan=Sys4CanonicalEnhanceMovies706.Inspect(sources);Check(plan.Count==1,"single audited movie family");Check(plan[0].ResourceId==17503&&plan[0].Width==80&&plan[0].Height==80,"authored numeric source and geometry");
  var movie=vfs.ResolveNumeric(plan[0].ResourceId);Check(movie.Length>0,"ordinary UI movie resource metadata exists");
  bool Refuses(IEnumerable<Sys4Instruction> instructions){try{var changed=new Sys4Script(sc.Header,instructions.ToArray(),60);Sys4CanonicalEnhanceMovies706.Inspect(new Dictionary<int,Sys4ResolvedScript>{{1,new Sys4ResolvedScript(1,e.LogicalId,changed)}});return false;}catch(InvalidOperationException){return true;}}
  foreach(int at in new[]{0x3440,0x3464,0x3560,0x3574,0x3580,0x359C})Check(Refuses(sc.Instructions.Where(i=>i.ByteOffset!=at)),"missing create/load/lifetime site refuses="+at.ToString("X"));
  Check(Refuses(sc.Instructions.Concat(sc.Instructions.Where(i=>i.ByteOffset==0x3464))),"extra unclassified movie load refuses");
  File.WriteAllText(Path.Combine(output,"enhance-movie-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,sourceSha256=hash,resource=plan[0].ResourceId,width=plan[0].Width,height=plan[0].Height,movieMetadata=new{movie.LogicalId,movie.Length},scope="Effective numeric movie geometry/lifetime and missing/extra-family refusal. Metadata only; no media decoding, gameplay state injection or native/rendered acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
