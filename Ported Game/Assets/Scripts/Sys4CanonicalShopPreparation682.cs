#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Opt-in Map development closure only. SHOP retains all state and UI ownership.
internal static class Sys4CanonicalShopPreparation682
{
 internal static int Resource(IReadOnlyVfs vfs)
 {
  //Cold immutable metadata only: SC1300's actual Shop call. The event still
  //executes normally at runtime; preloading its menu does not enter the event.
  var church=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SC1300.BIN"));
  var id=Sys4CanonicalScriptClosure.LiteralCall(church,0x4D10);
  if(vfs.ResolveNumeric(id).LogicalId!="SHOP.BIN")throw new InvalidOperationException("Church Shop target changed");return id;
 }
 internal static IReadOnlyList<int> PlanImages(Sys4Script shop)
 {
  var loads=shop.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).ToArray();
  if(!loads.Select(i=>i.ByteOffset).SequenceEqual(new[]{0x77B4,0x77EC,0x7824,0x785C,0xB2C8,0xC358,0xE9F0}))throw new InvalidOperationException("SHOP image load sites changed");
  var result=new List<int>();
  foreach(var i in loads.Where(i=>i.Argument(0).Type==0))
  {
   if(i.Opcode!=0x1F9||i.ArgumentCount!=3||i.Argument(1).Type!=0||i.Argument(2).Type!=9||i.Argument(2).RawValue!=0x1889||
      !shop.TryGetInstruction(i.ByteOffset-0x1C,out var key)||key.Opcode!=0x51||key.ArgumentCount!=3||key.Argument(0).Type!=9||key.Argument(0).RawValue!=0x1889||key.Argument(1).Type!=0||key.Argument(1).RawValue!=0||key.Argument(2).Type!=0||key.Argument(2).RawValue!=1)
    throw new InvalidOperationException("SHOP literal normal-key image recipe changed");
   result.Add(unchecked((int)i.Argument(0).RawValue));
  }
  if(result.Count!=4)throw new InvalidOperationException("SHOP literal image domain changed");
  //Dynamic portraits/items use the already-prepared canonical Party image owners;
  //do not predecode unrelated scene resources or substitute missing image IDs.
  return result.Distinct().OrderBy(x=>x).ToArray();
 }
 internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
 {
  var ids=PlanImages(scripts.Values.Single(s=>s.LogicalId=="SHOP.BIN").Script).ToArray();using var ahead953=loader.ReadAhead953(ids);
  foreach(var id in ids)if(!loader.HasVariant(id,0,false))prepare(id,false);}
}
}
