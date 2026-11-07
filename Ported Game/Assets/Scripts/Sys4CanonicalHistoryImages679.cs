#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// Development-profile cold admission only. The script still owns loads/slots.
// Effective HISTORY89a68c55 has two literal images and one table-driven image.
// Table images come only from CNINIT's authored literal writers, never active loading.
internal static class Sys4CanonicalHistoryImages679
{
 internal const int History=0x34;
 internal const int CharacterNames=17673;
 //HISTORY46C0/4730 read portraits;2588 reads the next distinct table.
 private const uint PortraitTable=1037468,NextTable=1039468;
 internal static int[] PlanPortraits(Sys4Script history,Sys4Script initializer)
 {
  if(!history.TryGetInstruction(0x2588,out var lookup)||lookup.Opcode!=0x61||lookup.ArgumentCount!=3||lookup.Argument(0).Type!=12||lookup.Argument(0).RawValue!=1||lookup.Argument(1).Type!=3||lookup.Argument(1).RawValue!=NextTable||lookup.Argument(2).Type!=9||lookup.Argument(2).RawValue!=627)
   throw new InvalidOperationException("HISTORY next table boundary changed");
  var ids=new SortedSet<int>();
  foreach(var i in initializer.Instructions)
  {
   if(i.Opcode is not (0x55 or 0x192 or 2))throw new InvalidOperationException("CNINIT initializer shape changed");
   if(i.Opcode!=0x55)continue;
   if(i.ArgumentCount!=2||i.Argument(0).Type!=3||i.Argument(1).Type!=0)throw new InvalidOperationException("CNINIT literal writer shape changed");
   var cell=i.Argument(0).RawValue;
   if(cell<PortraitTable||cell>=NextTable)continue;
   if(!Sys4CanonicalScriptClosure.LiteralResource(i.Argument(1).RawValue))throw new InvalidOperationException("CNINIT portrait source is not a resource");
   ids.Add(unchecked((int)i.Argument(1).RawValue));
  }
  if(ids.Count==0)throw new InvalidOperationException("CNINIT portrait writers absent");
  return ids.ToArray();
 }
 internal static int[] Plan(Sys4Script script)
 {
  void Match(int at,uint op,params (int,uint)[] args)
  {
   if(!script.TryGetInstruction(at,out var i)||i.Opcode!=op||i.ArgumentCount!=args.Length||Enumerable.Range(0,args.Length).Any(n=>i.Argument(n).Type!=args[n].Item1||i.Argument(n).RawValue!=args[n].Item2))
    throw new InvalidOperationException("HISTORY image contract changed at"+at.ToString("X"));
  }
  if(!script.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(new[]{0x3148,0x4784,0x47E4}))throw new InvalidOperationException("HISTORY image-load sites changed");
  Match(0x312C,0x51,(9,651),(0,0),(0,1));
  Match(0x3148,0x1F9,(0,17654),(0,192),(9,651));
  Match(0x4730,0x61,(12,2),(3,1037468),(9,627));
  Match(0x474C,0x50,(9,652),(0,194),(9,619));
  Match(0x4768,0x51,(9,653),(0,0),(0,1));
  Match(0x4784,0x1F9,(12,2),(9,652),(9,653));
  Match(0x47AC,0x50,(9,651),(0,194),(9,619));
  Match(0x47C8,0x51,(9,652),(0,0),(0,1));
  Match(0x47E4,0x1F9,(0,13752),(9,651),(9,652));
  return new[]{17654,13752};
 }
 internal static void Prepare(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
 {
  foreach(var id in Plan(closure[History].Script).Concat(PlanPortraits(closure[History].Script,closure[CharacterNames].Script)).Distinct())
   if(!loader.HasVariant(id,0,false))prepareImage(id,false);
 }
}
}
