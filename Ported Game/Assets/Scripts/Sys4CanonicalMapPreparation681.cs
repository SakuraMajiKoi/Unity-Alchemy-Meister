#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Opt-in development Map Mode admission. No globals, selected regions or saves
//are transplanted; SYSTEM4 and ALLMAP retain the gameplay state ownership.
internal static class Sys4CanonicalMapPreparation681
{
 internal static int Resource(Sys4Script system,IReadOnlyVfs vfs)
 {
  var id=Sys4CanonicalScriptClosure.LiteralCall(system,0x1B68);
  if(vfs.ResolveNumeric(id).LogicalId!="ALLMAP.BIN")throw new InvalidOperationException("SYSTEM4 Map Mode branch identity changed");return id;
 }
 internal static IReadOnlyList<(int Resource,bool Divided)> PlanImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
 {
  var map=scripts.Values.Single(s=>s.LogicalId=="ALLMAP.BIN").Script;
  var sites=map.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).ToArray();
  if(!sites.Select(i=>i.ByteOffset).SequenceEqual(new[]{0x10A4,0x15DC,0x444C,0x4484,0x4598}))throw new InvalidOperationException("ALLMAP image sites changed");
  if(!map.TryGetInstruction(0x34DC,out var limit)||limit.Opcode!=0x5C||limit.Argument(2).Type!=0||!map.TryGetInstruction(0x4544,out var column)||column.Opcode!=0x61||column.Argument(1).Type!=3)throw new InvalidOperationException("ALLMAP authored region image domain changed");
  var exclusive=limit.Argument(2).RawValue;var basis=column.Argument(1).RawValue;
  var images=new HashSet<(int,bool)>();
  // SELSTAGE Town-type preview: authored4D8C reads G13EACD into
  // L363D;4DBC authors key=-1;4DD8 loads that image into slot66.
  // Include all literal writes to that exact source,never a fixture image ID.
  var selector=scripts.Values.Single(s=>s.LogicalId=="SELSTAGE.BIN").Script;
  if(!selector.TryGetInstruction(0x4D8C,out var preview)||preview.Opcode!=0x55||preview.ArgumentCount!=2||preview.Argument(0).Type!=9||preview.Argument(0).RawValue!=0x363D||preview.Argument(1).Type!=3||
      !selector.TryGetInstruction(0x4DBC,out var key)||key.Opcode!=0x51||key.ArgumentCount!=3||key.Argument(0).Type!=9||key.Argument(0).RawValue!=0x363E||key.Argument(1).Type!=0||key.Argument(1).RawValue!=0||key.Argument(2).Type!=0||key.Argument(2).RawValue!=1||
      !selector.TryGetInstruction(0x4DD8,out var load)||load.Opcode!=0x1F9||load.ArgumentCount!=3||load.Argument(0).Type!=9||load.Argument(0).RawValue!=preview.Argument(0).RawValue||load.Argument(1).Type!=0||load.Argument(1).RawValue!=66||load.Argument(2).Type!=9||load.Argument(2).RawValue!=key.Argument(0).RawValue)
      throw new InvalidOperationException("SELSTAGE Town preview image/key/slot dataflow changed.");
  foreach(var i in sites)if(i.Argument(0).Type==0)images.Add((unchecked((int)i.Argument(0).RawValue),i.Opcode==0x249));
  foreach(var s in scripts.Values)foreach(var i in s.Script.Instructions)
   if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&
       (i.Argument(0).RawValue>basis&&i.Argument(0).RawValue<basis+exclusive||i.Argument(0).RawValue==preview.Argument(1).RawValue)&&i.Argument(1).RawValue!=0)
    images.Add((unchecked((int)i.Argument(1).RawValue),false));
  return images.OrderBy(x=>x.Item1).ThenBy(x=>x.Item2).ToArray();
 }
 internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
 {
  var images=PlanImages(scripts).Where(i=>!Sys4CanonicalScriptClosure.AppendUnmounted(i.Resource,scripts)).ToArray();
  using var ahead953=loader.ReadAhead953(images);
  foreach(var image in images)if(!loader.HasVariant(image.Resource,0,image.Divided))prepare(image.Resource,image.Divided);}
}
}
