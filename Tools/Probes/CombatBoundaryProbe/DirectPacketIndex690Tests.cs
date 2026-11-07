using System.Text.Json;
using Kamidori.Scripting;

internal static class DirectPacketIndex690Tests
{
 internal static void Run(string root,string output)
 {
  //Independent native direct-text fixture already retained by the project;
  //use one raw font query only, never any game/scene text or media.
  var fixture=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/UnityQueueHostWorkers533D/native-gdi-session/direct-text/input.bin");
  var bytes=File.ReadAllBytes(fixture);if(bytes.Length!=14852)throw new Exception("Pinned native direct font fixture shape changed");
  var raw=bytes.AsSpan(4,60).ToArray();int I(int at)=>BitConverter.ToInt32(bytes,4+at);
  var reference=bytes.AsSpan(100,20).ToArray();
  var first=Sys4PreparedNativeDirectGlyph.Prepare(raw,I(60),I(64),I(68),I(72),I(76),unchecked((uint)I(80)),0,0x41,I(92),reference);
  var second=Sys4PreparedNativeDirectGlyph.Prepare(raw,I(60),I(64),I(68),I(72),I(76),unchecked((uint)I(80)),0,0x42,I(92),reference);
  var vm=new Sys4Vm();var sources=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState(vm.TransitionState)).Surfaces;
  var shared=new Sys4PreparedNativeDirectTextState(vm,sources,new[]{first,second},reference,0,0);
  var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new Exception("Direct packet index690: "+why);}
  Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketIndex=true;
  IReadOnlyDictionary<uint,int> Select(bool query=true,int delta=0,byte[]? font=null)=>shared.SelectPackets(font??raw,I(60),I(64),query,I(72)+delta,I(76),unchecked((uint)I(80)));
  var selected=Select();Check(selected.Count==2&&selected[0x41]==1&&selected[0x42]==2,"matching exact query selects both packet IDs");
  var visits=shared.PacketIndexVisits;
  for(var n=0;n<12;n++)Check(Select()[0x41]==1,"repeated effect/node query stable");
  Check(shared.PacketIndexVisits==visits,"warm query scans no old packets");
  Check(Select(delta:1).Count==0,"catalog identity cannot alias");
  Check(Select(query:false,delta:1).Count==2,"base query intentionally ignores catalog identity");
  var changed=(byte[])raw.Clone();changed[0]^=1;Check(Select(font:changed).Count==0,"all raw font bytes participate in query identity");
  Check(shared.AddPreparedPacket(first)==3,"append retains stable IDs");
  Check(Select()[0x41]==3&&Select()[0x42]==2,"last matching appended duplicate wins; old distinct entry retained");
  Check(Select(delta:1).Count==0&&Select(query:false)[0x41]==3,"cached nonmatching and base queries each see append");
  var other=new Sys4PreparedNativeDirectTextState(vm,sources,new[]{second},reference,0,0);
  var isolated=other.SelectPackets(raw,I(60),I(64),true,I(72),I(76),unchecked((uint)I(80)));
  Check(isolated.Count==1&&isolated[0x42]==1,"separate pool has its own IDs and selection cache");
  Check(shared.PacketIndexOracleVisits>shared.PacketIndexVisits,"full ordered oracle executed for every request");
  File.WriteAllText(Path.Combine(output,"direct-packet-index.json"),JsonSerializer.Serialize(new{status="PASS",checks,shared.PacketIndexQueries,shared.PacketIndexVisits,shared.PacketIndexOracleVisits,fixture=Path.GetRelativePath(root,fixture).Replace('\\','/'),fixtureSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)),scope="Exact ordered selection, repeated queries, raw/catalog identity, base semantics, append/last duplicate and pool isolation; real GDI descriptors from one native font fixture; no scene/media, native pixel or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("Direct packet index690 PASS checks="+checks);
 }
}
