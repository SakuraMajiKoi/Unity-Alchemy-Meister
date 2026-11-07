using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Workshop678SkipTests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);var checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception("Skip678: "+why);}
  var db=new Sys4NativeReadTextDb();
  foreach(var script in new[]{0,1,-1,int.MinValue,int.MaxValue})
  {
   C(db.Query(script,-1)==0&&db.Query(script,0)==0,"absent script and negative index");
   db.Enqueue(script,0,3);db.Enqueue(script,2,3);
   C(db.Query(script,0)==0,"queued marks invisible before drain");db.Drain();
   C(db.Query(script,0)==1&&db.Query(script,1)==0&&db.Query(script,2)==1,"per-script sparse marks");
   C(db.Query(script,3)==0&&db.Query(script,int.MaxValue)==0&&db.Query(script,int.MinValue)==0,"lookup bounds");
   db.Enqueue(script,5,6);db.Drain();C(db.Query(script,0)==1&&db.Query(script,5)==1&&db.Query(script,4)==0,"native growth preserves marks");
  }
  // Independent branch-table oracle: native disabled->clear; enabled/read->1
  // and OR flag; enabled/unread->preserve old match only when59388 nonzero.
  foreach(var enabled in new[]{false,true})foreach(var read in new[]{0,1,-1,int.MinValue})
  foreach(var latch in new[]{0,1,-7})foreach(var old in new[]{0,1,7})foreach(var flags in new[]{0u,0x08000000u,0xFFFFFFFFu})
  {
   var got=Sys4NativeReadTextDb.ResolveSkipState(enabled,read,latch,flags,old);
   var match=!enabled?0:read!=0?1:latch!=0?old:0;
   var wanted=enabled&&read!=0?flags|0x08000000u:flags;
   C(got.Match==match&&got.Flags==wanted,"native read-skip branch table");
  }
  var vfs=Sys4CanonicalRegisteredSources.Read(new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster")));
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var guarded=vfs.Guard(raw);
  var sc=Sys4ScriptParser.Parse(guarded.ReadAllBytes("SC0000.BIN"));
  var config=Sys4NativeMessageConfig.ResolveFirstRun(guarded.ReadAllBytes("SYS4INI.BIN"));
  C(config.CancelMesSkipOnClick==2,"effective configured cancel setting and proved native importer mapping");
  var scalar=new Sys4Vm();
  foreach(var value in new[]{1,0})
  {
   var setting=new Sys4Script(sc.Header,new[]{new Sys4Instruction(60,0x1ca,"numeric-setting",new[]{new Sys4Argument(0,(uint)value)}),new Sys4Instruction(72,0x1cb,"numeric-query",new[]{new Sys4Argument(3,77)})},84);
   scalar.StartRootScript(setting,"SETTING678.BIN");scalar.StepFrame(2);
   C(scalar.TextState.ReadTextSkipEnabled==(value==1)&&scalar.TryGetGlobalInteger(77,out var got)&&got==value,"actual VM setter/query share mutable native setting");
  }
  NativeSkipVmTests.Run(sc.Header,output);NativeMouseVmTests.Run(sc.Header,output);
  var metadata=sc.Instructions.Where(i=>i.ByteOffset>=0xC50&&i.ByteOffset<=0xD20).Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})});
  File.WriteAllText(Path.Combine(output,"callback-numeric.json"),JsonSerializer.Serialize(metadata));
  C(sc.TryGetInstruction(0xC68,out var query)&&query.Opcode==0x1cb,"effective authored Skip setting query");
  C(sc.TryGetInstruction(0xC90,out var write)&&write.Opcode==0x1ca,"effective authored Skip setting write");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Native read-history lookup and branch-table dependency; authored numeric Skip callback. No player/input/Skip acceptance."}));
  Console.WriteLine("Workshop678 Skip dependency PASS checks="+checks);
 }
}
