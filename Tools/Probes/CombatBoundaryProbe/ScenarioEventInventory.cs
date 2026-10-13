using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Vfs;
using Kamidori.Scripting;

// Read-only static inventory of the SCINIT event-to-scenario table (base 0x1372DD,read by SYSTEM4 0xBC8
// 0x4F6=0x1372DD[FEC10] before the 0x13E0 call-script global4F6). Opaque metadata only:ids,logical names,
// byte hashes,opcode counts and offsets. No string/text,image or voice content is decoded or retained.
static class ScenarioEventInventory
{
 const uint TableBase=0x1372DD;
 public static void Run(LegacyGameVfs vfs,string output)
 {
  // Optional opaque reference scan:KAMI_REFS="ids|*:loHex:hiHex" lists every instruction with a type-5/8/14 bank operand in [lo,hi) (or any type-5 operand there).
  if(Environment.GetEnvironmentVariable("KAMI_REFS") is string refs){var q=refs.Split(':');var lo=Convert.ToUInt32(q[1],16);var hi=Convert.ToUInt32(q[2],16);var ids=q[0]=="*"?Enumerable.Range(0,0x10000):q[0].Split(',').Select(int.Parse);var hits=new List<object>();
   foreach(var rid in ids){VfsEntry e;try{e=vfs.ResolveNumeric(rid);}catch(Exception x)when(x is IOException or InvalidDataException or KeyNotFoundException or ArgumentException or InvalidOperationException){continue;}
    if(!e.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;Sys4Script sc;try{sc=Sys4ScriptParser.Parse(e.ReadAllBytes());}catch(Sys4FormatException){continue;}
    var ins=sc.Instructions;for(var k=0;k<ins.Count;k++)if(ins[k].Arguments.Any(a=>a.Type==5&&a.RawValue>=lo&&a.RawValue<hi))hits.Add(new{rid,e.LogicalId,ins[k].ByteOffset,ins[k].Opcode,args=ins[k].Arguments.Select(a=>new long[]{a.Type,unchecked((int)a.RawValue)}).ToArray(),next=k+1<ins.Count?new{ins[k+1].ByteOffset,ins[k+1].Opcode,args=ins[k+1].Arguments.Select(a=>new long[]{a.Type,unchecked((int)a.RawValue)}).ToArray()}:null});}
   File.WriteAllText(Path.Combine(output,"refs.json"),JsonSerializer.Serialize(hits,new JsonSerializerOptions{WriteIndented=true}));return;}
  // Optional opaque window dump:KAMI_DUMP="resource:fromHex:toHex[;...]" writes script-window.json and returns (no full inventory).
  if(Environment.GetEnvironmentVariable("KAMI_DUMP") is string dump){var windows=new List<object>();
   foreach(var spec in dump.Split(';')){var q=spec.Split(':');var id=int.Parse(q[0]);var lo=Convert.ToInt32(q[1],16);var hi=Convert.ToInt32(q[2],16);var e=vfs.ResolveNumeric(id);var sc=Sys4ScriptParser.Parse(e.ReadAllBytes());
    windows.Add(new{id,e.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(e.ReadAllBytes())),ins=sc.Instructions.Where(i=>i.ByteOffset>=lo&&i.ByteOffset<=hi).Select(i=>new{i.ByteOffset,i.Opcode,args=i.Arguments.Select(a=>new long[]{a.Type,unchecked((int)a.RawValue)}).ToArray()}).ToArray()});}
   File.WriteAllText(Path.Combine(output,"script-window.json"),JsonSerializer.Serialize(windows,new JsonSerializerOptions{WriteIndented=true}));return;}
  var sys4=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  var scinitEntry=vfs.Resolve("SCINIT.BIN");var scinit=Sys4ScriptParser.Parse(scinitEntry.ReadAllBytes());
  object Args(Sys4Instruction i)=>i.Arguments.Select(a=>new long[]{a.Type,unchecked((int)a.RawValue)}).ToArray();
  var sysBC8=sys4.Instructions.Where(i=>i.ByteOffset>=0xB80&&i.ByteOffset<=0xC20).Select(i=>new{i.ByteOffset,i.Opcode,args=Args(i)}).ToArray();
  // Next indexed base above the table among every 0x61/0x12C index-int-pointer base in SYSTEM4 and SCINIT.
  var bases=sys4.Instructions.Concat(scinit.Instructions).Where(i=>(i.Opcode==0x61&&i.ArgumentCount==3||i.Opcode==0x12c&&i.ArgumentCount==5)&&i.Argument(1).Type==3).Select(i=>i.Argument(1).RawValue).Distinct().OrderBy(x=>x).ToArray();
  var nextBase=bases.Where(b=>b>TableBase).DefaultIfEmpty(TableBase+0x10000).First();
  bool IsBin(int id){try{return vfs.ResolveNumeric(id).LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase);}catch(Exception e)when(e is IOException or InvalidDataException or KeyNotFoundException or ArgumentException){return false;}}
  var tableWrites=scinit.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue>=TableBase&&i.Argument(0).RawValue<nextBase).ToArray();
  var literalWrites=tableWrites.Where(i=>i.Argument(1).Type==0).ToArray();
  var nonLiteral=tableWrites.Length-literalWrites.Length;
  var scenarios=literalWrites.GroupBy(i=>unchecked((int)i.Argument(1).RawValue)).OrderBy(g=>g.Key).ToArray();
  var rows=new List<object>();int unparsable=0;object? target=null;
  foreach(var g in scenarios){
   var id=g.Key;if(!IsBin(id)){rows.Add(new{id,entries=g.Count(),bin=false});continue;}
   var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var sha=Convert.ToHexString(SHA256.HashData(bytes));
   string? parseError=null;Sys4Script? s=null;try{s=Sys4ScriptParser.Parse(bytes);}catch(Sys4FormatException e){parseError=e.Message;unparsable++;}
   int Count(int op)=>s?.Instructions.Count(i=>i.Opcode==op)??-1;
   var calls=s?.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1).Select(i=>i.Argument(0).Type==0?(object)unchecked((int)i.Argument(0).RawValue):"t"+i.Argument(0).Type+":"+i.Argument(0).RawValue.ToString("X")).Distinct().ToArray();
   var picture=s?.Instructions.Where(i=>i.Opcode==0x1f9&&i.ArgumentCount>=2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD41B).Select(i=>i.ByteOffset).ToArray();
   var fd41b=s?.Instructions.Count(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD41B&&i.Argument(1).Type==0)??-1;
   rows.Add(new{id,name=entry.LogicalId,source=entry.SourceKind.ToString(),entries=g.Count(),firstSlot=g.Min(i=>i.Argument(0).RawValue)-TableBase,sha256=sha,bytes=bytes.Length,parseError,
    instructions=s?.Instructions.Count??-1,show6E=Count(0x6e),ruby196=Count(0x196),load1F9=Count(0x1f9),divided249=Count(0x249),create1F8=Count(0x1f8),op24F=Count(0x24f),fd41bLiteralWrites=fd41b,pictureSites=picture,calls});
   if(id==11543)target=rows[^1];
  }
  // Direct-text consumer shapes (AIM.BIN 17524):font/text/string-pointer instructions with opaque operands.
  var aim=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17524).ReadAllBytes());
  var aimText=aim.Instructions.Where(i=>i.Opcode is 0x204 or 0x205 or 0x75 or 0x78 or 0x2bd or 0x1a5 or 0x61 or 0x12c or 0x192 or 0x76 or 0x77 or 0x3).Select(i=>new{i.ByteOffset,i.Opcode,args=Args(i)}).ToArray();
  // Corpus references (any opcode,type-5 operand) to the AIM-drawn global strings 0x27B..0x280:base-namespace .BIN resources only;opaque.
  var refs27B=new List<object>();
  for(var rid=0;rid<0x10000;rid++){VfsEntry e;try{e=vfs.ResolveNumeric(rid);}catch(Exception x)when(x is IOException or InvalidDataException or KeyNotFoundException or ArgumentException or InvalidOperationException){continue;}
   if(!e.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;Sys4Script sc;try{sc=Sys4ScriptParser.Parse(e.ReadAllBytes());}catch(Sys4FormatException){continue;}
   foreach(var i in sc.Instructions)if(i.Arguments.Any(a=>a.Type==5&&a.RawValue>=0x27B&&a.RawValue<=0x280))refs27B.Add(new{rid,e.LogicalId,i.ByteOffset,i.Opcode,args=Args(i)});}
  var field=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17735).ReadAllBytes());
  var fieldWindow=field.Instructions.Where(i=>i.ByteOffset>=0x1780&&i.ByteOffset<=0x1A40).Select(i=>new{i.ByteOffset,i.Opcode,args=Args(i)}).ToArray();
  // Framing518:independent whole-corpus re-check of the coordination-supplied framing (parse success,site counts vs ledger effective calls,
  // operand tag patterns) and fail-closed execution of each opcode on a fresh VM (no worker semantics).
  var framingOps=new uint[]{0x24F,0x250,0x234,0x227,0x27,0x22E,0xFA,0x147,0x137,0x241};var framingSites=framingOps.ToDictionary(o=>o,o=>new List<object>());var tagPatterns=framingOps.ToDictionary(o=>o,o=>new SortedSet<string>());var corpusUnparsable=new List<object>();int corpusParsed=0;
  for(var rid=0;rid<0x10000;rid++){VfsEntry e;try{e=vfs.ResolveNumeric(rid);}catch(Exception x)when(x is IOException or InvalidDataException or KeyNotFoundException or ArgumentException or InvalidOperationException){continue;}
   if(!e.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;Sys4Script sc;try{sc=Sys4ScriptParser.Parse(e.ReadAllBytes());corpusParsed++;}catch(Sys4FormatException x){corpusUnparsable.Add(new{rid,e.LogicalId,x.Message});continue;}
   foreach(var i in sc.Instructions)if(framingSites.TryGetValue(i.Opcode,out var list)){list.Add(new{rid,e.LogicalId,i.ByteOffset});tagPatterns[i.Opcode].Add(string.Join("/",i.Arguments.Select(x=>x.Type)));}}
  var execution=framingOps.Select(o=>{var ins=new Sys4Instruction(Sys4Header.Size,o,"framing-"+o.ToString("X"),Enumerable.Range(0,Sys4StartupOpcodeCatalog.TryGet(o,out var d)?d.ArgumentCount:0).Select(_=>new Sys4Argument(0,0)).ToArray());
   var vm=new Sys4Vm();vm.StartRootScript(new Sys4Script(sys4.Header,new[]{ins},Sys4Header.Size+4+8*ins.Arguments.Count),"FRAMING518.BIN");var t=vm.StepFrame(1);return new{opcode=o,stop=t.StopReason.ToString(),t.StopOpcode};}).ToArray();
  var framing518=new{corpusParsed,corpusUnparsable,sites=framingOps.Select(o=>new{opcode=o,count=framingSites[o].Count,tags=tagPatterns[o].ToArray(),scripts=framingSites[o].Select(x=>JsonSerializer.SerializeToElement(x).GetProperty("LogicalId").GetString()).Distinct().Count()}).ToArray(),execution};
  File.WriteAllText(Path.Combine(output,"framing521.json"),JsonSerializer.Serialize(framing518,new JsonSerializerOptions{WriteIndented=true}));
  var result=new{scope="Static read-only SCINIT event table inventory (effective VFS bytes);opaque metadata only",scinit=new{scinitEntry.LogicalId,source=scinitEntry.SourceKind.ToString(),sha256=Convert.ToHexString(SHA256.HashData(scinitEntry.ReadAllBytes()))},
   sysBC8,tableBase=TableBase,nextBase,tableWrites=tableWrites.Length,literalWrites=literalWrites.Length,nonLiteral,distinct=scenarios.Length,unparsable,refs27B,fieldWindow,aim=new{sha256=Convert.ToHexString(SHA256.HashData(vfs.ResolveNumeric(17524).ReadAllBytes())),name=vfs.ResolveNumeric(17524).LogicalId,instructions=aim.Instructions.Count,aimText,aimHead=aim.Instructions.Where(i=>i.ByteOffset<0x800).Select(i=>new{i.ByteOffset,i.Opcode,args=Args(i)}).ToArray()},target11543=target,scenarios=rows};
  File.WriteAllText(Path.Combine(output,"scenario-event-inventory.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine($"SCENARIO_INVENTORY writes={tableWrites.Length} literal={literalWrites.Length} distinct={scenarios.Length} unparsable={unparsable} nextBase=0x{nextBase:X}");
 }
}
