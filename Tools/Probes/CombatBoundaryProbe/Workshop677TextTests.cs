using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
using System.Text.Json;
internal static class Workshop677TextTests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
  var generated=Sys4CanonicalDebugFieldEntry.GeneratedLayers(Path.Combine(root,"Tools/Artifacts/DebugField669/CodexWorkshop673"),out _);
  var raw=Sys4CanonicalWorkshopProfile676.BaseGame(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"),generated);
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);var cache=new Dictionary<int,Sys4ResolvedScript>();
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN")),cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17742,PrepareTownTransition=true,PrepareWorkshopTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
  var plan=Sys4CanonicalDirectText.Plan(cache,new(),new(),out var watch);
  var alchemy=cache.Values.Single(x=>x.LogicalId=="ALCHEMY.BIN").Script;
  C(alchemy.TryGetInstruction(0x3DEC,out var quantitySplit)&&quantitySplit.Opcode==0x5c&&quantitySplit.Argument(1).RawValue==1015&&quantitySplit.Argument(2).RawValue==34,"quantity minus/plus boundary from authored comparison");
  C(alchemy.TryGetInstruction(0x35A0,out var prefix)&&prefix.Opcode==0x193&&prefix.Argument(1).Type==2,"authored notification prefix site");
  C(alchemy.TryGetInstruction(0x35BC,out var suffix)&&suffix.Opcode==0x193&&suffix.Argument(1).Type==11&&suffix.Argument(1).RawValue==0&&suffix.Argument(2).Type==2,"authored same-local suffix site");
  C(alchemy.TryGetDataString(prefix.Argument(1).RawValue,out var left)&&alchemy.TryGetDataString(suffix.Argument(2).RawValue,out var right),"opaque authored literal extraction");
  // Authored ALCHEMY3584 binds item-name bank25146. Assert complete staged strings,
  // retaining only counts outside this process; never print message or item text.
  alchemy.TryGetDataString(prefix.Argument(1).RawValue,out left);alchemy.TryGetDataString(suffix.Argument(2).RawValue,out var rightText);
  var nextBase=cache.Values.SelectMany(s=>s.Script.Instructions).Where(i=>(i.Opcode==0x61||i.Opcode==0x12c)&&i.Argument(1).Type==5&&i.Argument(1).RawValue>25146).Min(i=>i.Argument(1).RawValue);
  var names=cache.Values.SelectMany(s=>s.Script.Instructions.Where(i=>i.Opcode==0x192&&i.Argument(0).Type==5&&i.Argument(0).RawValue>=25146&&i.Argument(0).RawValue<nextBase&&i.Argument(1).Type==2).Select(i=>s.Script.TryGetDataString(i.Argument(1).RawValue,out var t)?t:null)).Where(t=>t!=null).Distinct().ToArray();
  File.WriteAllText(Path.Combine(output,"diagnostics.json"),JsonSerializer.Serialize(new{nextBase,names=names.Length,strings=plan.Strings.Count,consumers=plan.Consumers.Select(c=>new{c.NumericId,c.Unresolved,c.AddedStrings})}));
  C(names.Length>0,"authored name bank included");
  foreach(var n in names)C(plan.Strings.Contains(left+n+rightText),"staged notification absent from prepared vocabulary");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,names=names.Length,strings=plan.Strings.Count,templates=plan.NumericTemplates.Count,milliseconds=watch.Elapsed.TotalMilliseconds,scope="Actual guarded base Workshop closure; opaque complete staged item notification coverage; no fonts/assets/player"}));
  Console.WriteLine("Workshop677 text PASS checks="+checks);
 }
}
