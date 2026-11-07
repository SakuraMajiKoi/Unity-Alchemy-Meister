using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
using Kamidori.Runtime.Fixtures;
internal static class Save709Audit
{
 internal static void Run(string root,string output)
 {
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);var pins=new List<object>();
  var studio=Sys4ScriptParser.Parse(vfs.ReadAllBytes("STUDIO.BIN"));
  var systemMenu=vfs.ResolveNumeric(Sys4CanonicalScriptClosure.LiteralCall(studio,0x2B98)).LogicalId;
  foreach(var name in new[]{"STUDIO.BIN","TOWN.BIN","SAVE.BIN","SYSTEM4.BIN",systemMenu})
  {
   var bytes=vfs.ReadAllBytes(name);var s=Sys4ScriptParser.Parse(bytes);var sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
   var matches=Directory.EnumerateFiles(Path.Combine(root,"Doc/Readable_BIN_Files"),name,SearchOption.AllDirectories).Where(p=>SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(p)))).ToArray();
   if(matches.Length==0)throw new Exception("Save709 effective/Readable mismatch "+name);
   pins.Add(new{name,sha256=sha,readableMatches=matches.Select(p=>Path.GetRelativePath(root,p))});
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=sha,literalCalls=s.Instructions.Where(i=>i.Opcode==3&&i.Argument(0).Type==0).Select(i=>new{at=i.ByteOffset,id=i.Argument(0).RawValue,name=raw.ResolveNumeric((int)i.Argument(0).RawValue).LogicalId}),instructions=s.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})}));
  }
  int checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception("Save709 "+why);}
  CanonicalWorkshopSave709.ValidateSources(studio,Sys4ScriptParser.Parse(vfs.ReadAllBytes(systemMenu)));checks++;
  bool Refused(Action x){try{x();return false;}catch(InvalidOperationException){return true;}}
  var state=new Sys4NativeSaveBoundary709();Check(!state.Known&&Refused(()=>state.RequireCutoff(0)),"unknown refused");
  state.Publish(0);Check(state.RequireCutoff(3)==0,"published ancestor cutoff retained");
  state.ReturnedTo(0);Check(state.Cutoff==0,"equal parent retained");
  state.Publish(3);state.ReturnedTo(1);Check(state.Cutoff==-1&&state.RequireCutoff(1)==1,"deeper marker cleared, current fallback");
  Check(Refused(()=>state.Publish(-1)),"invalid context refused");state.Publish(2);Check(Refused(()=>state.RequireCutoff(1)),"stale/deeper cutoff refused");
  var header=Sys4ScriptParser.Parse(vfs.ReadAllBytes("STUDIO.BIN")).Header;
  Sys4Script Make(params uint[] ops){var at=60;return new(header,ops.Select(op=>{var i=new Sys4Instruction(at,op,"numeric-fixture",Array.Empty<Sys4Argument>());at+=4;return i;}).ToArray(),at);}
  var vm=new Sys4Vm();var pass=vm.Run(Make(0x1AD,2));Check(pass.StopReason==Sys4VmStopReason.Completed&&vm.EntryControlState.Progress==1&&vm.NativeSaveBoundary709.Known&&vm.NativeSaveBoundary709.Cutoff==0,"actual VM1AD publishes progress and cutoff");
  vm.StartRootScript(Make(2),"new-root");Check(!vm.NativeSaveBoundary709.Known,"replacement root cannot reuse stale marker");
  File.WriteAllText(Path.Combine(output,"save709-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Effective/Readable numeric source identities and isolated native cutoff publication/parent cleanup/fail-closed knownness tests; no persistent writer, loading or native format acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
