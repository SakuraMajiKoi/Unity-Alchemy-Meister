using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class VisualNovel679Audit
{
 internal static void ImageTable(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));var cache=new Dictionary<int,Sys4ResolvedScript>();
  var pins=new List<object>();
  Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17742,PrepareTownTransition=true,PrepareWorkshopTransition=true,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric,ScriptParsed=(id,e,bytes,s)=>pins.Add(new{id,e.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()})});
  var refs=cache.Values.SelectMany(s=>s.Script.Instructions.Where(i=>i.Arguments.Any(a=>a.Type!=2&&(a.RawValue==1037468||a.RawValue==13707))).Select(i=>new{s.NumericId,s.LogicalId,at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}));
  File.WriteAllText(Path.Combine(output,"table-refs.json"),JsonSerializer.Serialize(new{pins,refs},new JsonSerializerOptions{WriteIndented=true}));
  var cninit=cache[17673];
  File.WriteAllText(Path.Combine(output,"cninit-numeric.json"),JsonSerializer.Serialize(cninit.Script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),new JsonSerializerOptions{WriteIndented=true}));
  var portraits=Sys4CanonicalHistoryImages679.PlanPortraits(cache[0x34].Script,cninit.Script);
  var names=Sys4CanonicalPartyText.HistoryNames(cache);
  File.WriteAllText(Path.Combine(output,"history-name-plan.json"),JsonSerializer.Serialize(new{uniqueUiNames=names.Count,source="CNINIT",bank=802,stride=5,historyLookup=0x4E64,historyDraw=0x4E90,scope="Opaque UI-name packet plan only; no text export"}));
  File.WriteAllText(Path.Combine(output,"portrait-image-metadata.json"),JsonSerializer.Serialize(portraits.Select(id=>{var e=vfs.ResolveNumeric(id);return new{id,e.LogicalId,e.Length,sha256=Convert.ToHexString(SHA256.HashData(e.ReadAllBytes())).ToLowerInvariant()};}),new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("HISTORY table-reference metadata PASS; no text or imagery output");
 }
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
  var bytes=vfs.ReadAllBytes("SC0000.BIN");var sc=Sys4ScriptParser.Parse(bytes);
  var readable=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SC0000.BIN"));
  if(!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(readable)))throw new Exception("Effective/Readable SC0000 identity differs");
  object Numeric(Sys4Instruction i)=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})};
  var facts=sc.Instructions.Where(i=>i.Opcode==0x90&&i.ArgumentCount==7&&i.Arguments.All(a=>a.Type==0||a.Type==1)).Select(i=>new{registration=Numeric(i),callbacks=i.Arguments.Skip(4).Select(a=>new{word=a.RawValue,body=sc.Instructions.Where(j=>j.ByteOffset>=Sys4Header.Size+unchecked((int)a.RawValue)*4).TakeWhile(j=>j.Opcode!=5).Select(Numeric).ToArray()})}).ToArray();
  File.WriteAllText(Path.Combine(output,"region-registrations.json"),JsonSerializer.Serialize(sc.Instructions.Where(i=>i.Opcode==0x90).Select(Numeric),new JsonSerializerOptions{WriteIndented=true}));
  var backlogMatches=sc.Instructions.Where(i=>i.Opcode==0x90&&i.ArgumentCount==7&&i.Arguments.All(a=>a.Type==0)).Count(r=>sc.Instructions.Where(i=>i.ByteOffset>=Sys4Header.Size+unchecked((int)r.Argument(6).RawValue)*4).TakeWhile(i=>i.Opcode!=5).Any(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==0x34));
  if(backlogMatches!=1)throw new Exception("Expected one authored HISTORY call button, got "+backlogMatches);
  File.WriteAllText(Path.Combine(output,"buttons.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),facts},new JsonSerializerOptions{WriteIndented=true}));
  var historyBytes=vfs.ResolveNumeric(0x34).ReadAllBytes();var history=Sys4ScriptParser.Parse(historyBytes);
  if(!SHA256.HashData(historyBytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/HISTORY.BIN")))))throw new Exception("Effective/Readable HISTORY identity differs");
  var historyImages=Sys4CanonicalHistoryImages679.Plan(history);
  File.WriteAllText(Path.Combine(output,"history-image-metadata.json"),JsonSerializer.Serialize(historyImages.Select(id=>{var e=vfs.ResolveNumeric(id);return new{id,e.LogicalId,e.Length,e.Provenance,sha256=Convert.ToHexString(SHA256.HashData(e.ReadAllBytes())).ToLowerInvariant()};}),new JsonSerializerOptions{WriteIndented=true}));
  File.WriteAllText(Path.Combine(output,"history-numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(historyBytes)).ToLowerInvariant(),instructions=history.Instructions.Select(Numeric)},new JsonSerializerOptions{WriteIndented=true}));
  var hideBytes=vfs.ResolveNumeric(0x37).ReadAllBytes();var hide=Sys4ScriptParser.Parse(hideBytes);
  if(!SHA256.HashData(hideBytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/HIDEWIN.BIN")))))throw new Exception("Effective/Readable HIDEWIN identity differs");
  bool At(Sys4Script s,int at,uint op,params (int,uint)[] args)=>s.TryGetInstruction(at,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&Enumerable.Range(0,args.Length).All(n=>i.Argument(n).Type==args[n].Item1&&i.Argument(n).RawValue==args[n].Item2);
  if(!At(hide,0x5c,0x55,(9,13),(0,1))||!At(hide,0x468,0xfb,(0,10),(0,1289))||!At(hide,0x1460,0x55,(9,13),(0,0))||!At(hide,0x1414,0xa0,(9,13),(0,uint.MaxValue),(0,1278))||!At(hide,0x1448,0x55,(9,5),(0,1)))throw new Exception("Authored Hide release-first gate changed");
  if(!At(hide,0x1310,0x56,(9,52),(9,2),(0,1))||!At(hide,0x1348,0x135,(9,4),(0,0))||!At(hide,0x136c,0x56,(9,52),(9,4),(0,1))||!At(hide,0x13a4,0x136,(9,4),(0,0))||!At(hide,0x13b8,0x55,(9,5),(0,1)))throw new Exception("Authored Hide physical-left press/release latch changed");
  if(!At(history,0xbcc,0x135,(9,610),(0,1))||!At(history,0xc24,0x136,(9,610),(0,1))||!At(history,0xc38,0x55,(9,615),(9,613))||!history.TryGetInstruction(0xa18,out var hit)||hit.Opcode!=0x12e||hit.Argument(0).Type!=9||hit.Argument(0).RawValue!=613)throw new Exception("Authored Backlog right-button latch/hover contract changed");
  if(!At(history,0xa18,0x12E,(9,613),(9,0),(9,605),(9,606),(9,204),(9,4),(9,104),(9,604)))throw new Exception("Authored Backlog rectangle geometry changed");
  File.WriteAllText(Path.Combine(output,"hide-numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(hideBytes)).ToLowerInvariant(),instructions=hide.Instructions.Select(Numeric)},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("VN679 numeric button inventory count="+facts.Length);
 }
}
