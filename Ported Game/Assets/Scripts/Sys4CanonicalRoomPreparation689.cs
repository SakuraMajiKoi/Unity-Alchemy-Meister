#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Opt-in canonical ROOM overview/Music preparation. Collection/Appendix
// children remain cold-refused until their native presentation guard is joined.
internal static class Sys4CanonicalRoomPreparation689
{
 internal static bool AllowsCold(int id,bool appendix=false,bool gallery=false,bool replay=false)=>(id!=17717||replay)&&(id!=17716||gallery)&&(id!=17719||appendix);
 internal static void AddGalleryText693(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalPartyText.Plan plan)
 {
  var sc=scripts.Values.Single(s=>s.LogicalId=="CGMODE.BIN").Script;plan.Scripts.Add(sc);
  foreach(var i in sc.Instructions)foreach(var a in i.Arguments.Where(a=>a.Type==2))if(sc.TryGetDataString(a.RawValue,out var text))plan.UiStrings.Add(text!);
  plan.Sizes=plan.Sizes.Union(sc.Instructions.Where(i=>i.Opcode==0x75&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue))).ToArray();
 }
 internal static void AddReplayText696(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalPartyText.Plan plan)
 {
  var sc=scripts.Values.Single(s=>s.LogicalId=="HMODE.BIN").Script;plan.Scripts.Add(sc);
  foreach(var i in sc.Instructions)foreach(var a in i.Arguments.Where(a=>a.Type==2))if(sc.TryGetDataString(a.RawValue,out var text))plan.UiStrings.Add(text!);
  plan.Sizes=plan.Sizes.Union(sc.Instructions.Where(i=>i.Opcode==0x75&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue))).ToArray();
 }
 internal static void AddAppendixText691(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalPartyText.Plan plan)
 {
  var sc=scripts.Values.Single(s=>s.LogicalId=="HOSOKU.BIN").Script;
  if(sc.Instructions.Any(i=>i.Opcode==0x1F9))throw new InvalidOperationException("Appendix image admission requires further proof.");
  plan.Scripts.Add(sc);
  foreach(var i in sc.Instructions)foreach(var a in i.Arguments.Where(a=>a.Type==2))if(sc.TryGetDataString(a.RawValue,out var text))plan.UiStrings.Add(text!);
  plan.Sizes=plan.Sizes.Union(sc.Instructions.Where(i=>i.Opcode==0x75&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue))).ToArray();
 }
 internal static int Resource(Sys4Script title,IReadOnlyVfs vfs)
 {
  var ids=title.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Where(id=>((IReadOnlyVfsResourceCatalog)vfs).GetNumericLogicalId(id)=="ROOM.BIN").Distinct().ToArray();
  if(ids.Length!=1)throw new InvalidOperationException("TITLE ROOM call identity changed");return ids[0];
 }
 internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> ordinary,Func<int,uint,Sys4NativeImageRgba> keyed)
 {
  var room=scripts.Values.Single(s=>s.LogicalId=="ROOM.BIN").Script;
  var sites=room.Instructions.Where(i=>i.Opcode==0x1F9).ToArray();
  if(!sites.Select(i=>i.ByteOffset).SequenceEqual(new[]{0x121C,0x1254,0x12B8}))throw new InvalidOperationException("ROOM image load sites changed");
  foreach(var i in sites.Take(2)){if(i.Argument(0).Type!=0)throw new InvalidOperationException("ROOM literal sheet recipe changed");var id=unchecked((int)i.Argument(0).RawValue);if(!loader.HasVariant(id,0,false))ordinary(id,false);}
  if(!room.TryGetInstruction(0x1270,out var lookup)||lookup.Opcode!=0x12C||lookup.Argument(1).RawValue!=0x2B10BC||lookup.Argument(3).RawValue!=17||lookup.Argument(4).RawValue!=3)throw new InvalidOperationException("ROOM character portrait column changed");
  // ROOM random(4) selects precisely these authored character rows at3C..16C.
  var rows=new[]{0x3Cu,0x3Du,0x3Eu,0x40u};
  var cells=rows.Select(n=>0x2B10BCu+n*17+3).ToHashSet();
  var portraits=scripts.Values.SelectMany(s=>s.Script.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&cells.Contains(i.Argument(0).RawValue)&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).Distinct().ToArray();
  if(portraits.Length!=4)throw new InvalidOperationException("ROOM four portrait rows unavailable");
  foreach(var id in portraits)if(!loader.HasVariant(id,0,false))ordinary(id,false);
  var music=scripts.Values.Single(s=>s.LogicalId=="MMODE.BIN").Script;
  var image=music.Instructions.Single(i=>i.Opcode==0x1F9);
  if(image.ByteOffset!=0x1BF8||image.Arguments.Any(a=>a.Type!=0))throw new InvalidOperationException("MMODE keyed sheet recipe changed");
  var res=unchecked((int)image.Argument(0).RawValue);var key=0xFF000000u|(image.Argument(2).RawValue&0xFFFFFFu);
  if(!loader.HasVariant(res,key,false))keyed(res,key);
 }
 internal static IEnumerable<int> MusicIds(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
 {
  var music=scripts.Values.Single(s=>s.LogicalId=="MMODE.BIN").Script;
  return music.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue>=0x136F1E&&i.Argument(0).RawValue<0x136F46&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).Distinct();
 }
 internal static void AddOverviewText(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalPartyText.Plan plan)
 {
  var room=scripts.Values.Single(s=>s.LogicalId=="ROOM.BIN").Script;
  var message=scripts.Values.Single(s=>s.LogicalId=="EUSHMES.BIN").Script;
  plan.Scripts.Add(message);
  // Prepare opaque authored reaction strings internally; never export words.
  foreach(var i in room.Instructions)foreach(var a in i.Arguments.Where(a=>a.Type==2))
   if(room.TryGetDataString(a.RawValue,out var text))plan.UiStrings.Add(text!);
  plan.Sizes=plan.Sizes.Union(room.Instructions.Where(i=>i.Opcode==0x75&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue))).ToArray();
 }
}
}
