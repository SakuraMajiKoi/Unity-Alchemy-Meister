using System.Text.Json;
using Kamidori.Scripting;
internal static class Room701KeyTests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Room701: "+why);}
  var cases=new (int Raw,uint Packed)[]{(-1,0),(-2,0),(int.MinValue,0),(0,0xff000000),(0xffffff,0xffffffff),(0xff00,0xff00ff00),(0x123456,0xff123456),(int.MaxValue,0xffffffff)};
  foreach(var c in cases)
  {
   var cache=new HashSet<(int,uint)>();var calls=0;
   void Prepare(int id,uint key){calls++;Check(id==14216&&key==c.Packed,"missing variant uses native loader key");cache.Add((id,key));}
   var key=Sys4NativeImagePreparation701.Ensure(14216,c.Raw,(id,k)=>cache.Contains((id,k)),Prepare);
   Check(key==c.Packed&&cache.Contains((14216,c.Packed))&&calls==1,"cold cache acquisition succeeds");
   Sys4NativeImagePreparation701.Ensure(14216,c.Raw,(id,k)=>cache.Contains((id,k)),Prepare);
   Check(calls==1,"repeat key reuses immutable variant");
  }
  // The previous user hook populated raw FFFFFFFF. Native -1 acquisition
  // requires zero, so neither an absent source nor a wrong-key-only cache works.
  var wrong=new HashSet<uint>{0xffffffff};Check(!wrong.Contains(0),"old raw-key variant reproduces missing native variant");
  Sys4NativeImagePreparation701.Ensure(14216,-1,(_,key)=>wrong.Contains(key),(_,key)=>wrong.Add(key));
  Check(wrong.Contains(0)&&wrong.Contains(0xffffffff),"correction adds required variant without replacing cache");
  File.WriteAllText(Path.Combine(output,"image-key-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Native signed key contract with synthetic empty/wrong-key caches, positive RGB alpha packing, repeat reuse. No protected pixel decode or unguarded player; actual user presentation remains manual."},new JsonSerializerOptions{WriteIndented=true}));
  Room700PolicyTests.Run(root,output);
 }
}
