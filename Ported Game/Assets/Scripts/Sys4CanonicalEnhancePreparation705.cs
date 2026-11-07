#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// Workshop-only image closure. ENHANCE's atlas comes from the authored
// COINIT callbacks; all selectable clothes share the same proven consumer.
internal static class Sys4CanonicalEnhancePreparation705
{
 internal const uint GridAsset=0x3A0929;
 internal static IReadOnlyList<int> PlanImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
 {
  var enhance=scripts.Values.Single(r=>r.LogicalId=="ENHANCE.BIN").Script;
  void Match(int at,uint op,params (int Type,uint Value)[] args)
  {
   if(!enhance.TryGetInstruction(at,out var i)||i.Opcode!=op||i.ArgumentCount!=args.Length||!args.Select((a,k)=>i.Argument(k).Type==a.Type&&i.Argument(k).RawValue==a.Value).All(x=>x))
    throw new InvalidOperationException("Enhance705 image contract changed at"+at.ToString("X"));
  }
  if(!enhance.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(new[]{0x6498,0x64FC,0x78E0,0x7FD8,0x82C8}))throw new InvalidOperationException("Enhance705 unclassified image load");
  Match(0x647C,0x51,(9,9774),(0,0),(0,1));Match(0x6498,0x1F9,(3,GridAsset),(0,194),(9,9774));
  Match(0x64B4,0x12C,(12,1),(3,0x2D3018),(3,0x2D2846),(0,17),(0,3));
  Match(0x64E0,0x51,(9,9775),(0,0),(0,1));Match(0x64FC,0x1F9,(12,1),(0,195),(9,9775));
  // Remaining three loads use the already-prepared ordinary item-icon bank.
  Match(0x788C,0x61,(12,1),(3,0x2DB4E8),(9,8833));Match(0x7FA0,0x61,(12,1),(3,0x2DB4E8),(3,0x2D2846));Match(0x8274,0x61,(12,1),(3,0x2DB4E8),(9,8833));
  var ids=new SortedSet<int>();
  foreach(var source in scripts.Values)foreach(var i in source.Script.Instructions)
   if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==GridAsset&&i.Argument(1).Type==0&&unchecked((int)i.Argument(1).RawValue)>0)
    ids.Add(unchecked((int)i.Argument(1).RawValue));
  if(ids.Count==0)throw new InvalidOperationException("Enhance705 lacks authored clothing grid producers");
  return ids.ToArray();
 }
}
}
