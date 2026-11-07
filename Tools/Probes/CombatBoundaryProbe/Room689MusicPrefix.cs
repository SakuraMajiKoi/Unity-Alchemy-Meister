using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class Room689MusicPrefix
{
 private sealed class Done:Exception{}
 internal static void Run(string root,string output,bool native,bool missing=false)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var sc=Sys4ScriptParser.Parse(vfs.ReadAllBytes("MMODE.BIN"));var vm=new Sys4Vm();var writes=new List<object>();var reached=false;
  if(!native)vm.ObserveScriptOnManagedPath(sc);
  var boundary=sc.Instructions.First(i=>i.ByteOffset>=0x9CC&&!Sys4Vm.IsNativeIntegerKernelOpcode(i.Opcode)).ByteOffset;
  if(!missing)vm.ResourceExistsResolver=new Sys4CanonicalResourceAvailability689(vfs).Exists;
  int G(uint n)=>vm.TryGetGlobalInteger(n,out var x)?x:0;
  int L(uint n)=>vm.TryGetLocalInteger(n,out var x)?x:0;
  vm.ManagedInstruction+=(s,i)=>{
   if(i.ByteOffset==0x950)writes.Add(new{row=L(0),count=G(0x136F52),source=G(0x136F1E+(uint)L(0)),target=G(0x136F53+(uint)G(0x136F52))});
   if(i.ByteOffset==boundary){reached=true;throw new Done();}
  };
  vm.StartRootScript(sc,"MMODE.BIN");
  try{for(var n=0;n<16;n++){var t=vm.StepFrame(250000);if(t.StopReason is not (Sys4VmStopReason.StepLimit or Sys4VmStopReason.Waiting))throw new Exception("MMODE prefix terminal: "+t.StopReason+" "+t.StopByteOffset.ToString("X"));}}
  catch(Done){}
  if(!reached)throw new Exception("MMODE prefix boundary not reached");
  var count=G(0x136F52);var tracks=Enumerable.Range(0,count).Select(n=>G(0x136F53+(uint)n)).ToArray();
  File.WriteAllText(Path.Combine(output,"music-prefix.json"),JsonSerializer.Serialize(new{status="PASS_PREFIX_OBSERVED",native,missing,boundary,nativeInstructions=vm.NativeIntegerInstructionCount,count,tracks,writes,scope="Actual numeric MMODE prefix only, new isolated VM and real VFS existence metadata. No media bytes, renderer/audio preparation, state injection, input, choices or canonical integration claim."},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("MMODE prefix reached count="+count+" tracks="+string.Join(",",tracks));
 }
}
