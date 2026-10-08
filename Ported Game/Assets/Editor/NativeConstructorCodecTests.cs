using System;
using System.IO;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class NativeConstructorCodecTests
{
 internal static void Run(string root,string output)
 {
  var packet=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeConstructorCodec349OracleFinal/constructor-codec349.bin"));
  var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native constructor codec: "+why);}
  using(var reader=new BinaryReader(new MemoryStream(packet))){
   var count=reader.ReadInt32();Check(count==521&&packet.Length==4+count*20,"complete independent System32 CRT oracle");
   for(var n=0;n<count;n++){
    var tick=reader.ReadUInt32();var key=reader.ReadUInt32();var zero=reader.ReadUInt32();var reseed=reader.ReadUInt32();var draws=reader.ReadUInt32();
    var actual=Sys4NativeConstructorRandom.Prepare(tick);
    Check(actual.Key593AC==key&&actual.EncodedZero593B0==zero&&actual.Reseed==reseed&&actual.Draws==draws,"native constructor key/encoded-zero/reseed/draw count versus owned CRT");
    Check(GameSession.CreateNativeStartupRandomState(tick)==reseed,"existing startup game RNG reseed remains exact");
    var calls=0;var guard=new Sys4NativeScriptLoadGuard(actual,()=>{calls++;return 0;});
    Check(guard.Check()&&calls==1,"valid constructor guard queries debugger once");
    Check(new Sys4NativeScriptLoadGuard(actual,null).Check(),"missing native debugger export still checks codec invariant");
    Check(!new Sys4NativeScriptLoadGuard(0,zero,null).Check()&&!new Sys4NativeScriptLoadGuard(key,zero^1u,null).Check(),"zero key/corrupt encoded-zero reject");
    foreach(var value in new[]{1,-1,int.MinValue})Check(!new Sys4NativeScriptLoadGuard(actual,()=>value).Check(),"any nonzero debugger result rejects");
   }
  }
  File.WriteAllText(Path.Combine(output,"native-constructor-codec349-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":521,\"scope\":\"Owned System32 CRT oracle/native constructor math and guard; synthetic input times, no native timestamp inference\"}");
 }
}
