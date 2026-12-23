#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Map development-only cold admission; authored ARENA owns every gameplay gate.
internal static class Sys4CanonicalArenaPreparation683
{
 internal static int Resource(Sys4Script system,IReadOnlyVfs vfs)
 {var id=Sys4CanonicalScriptClosure.LiteralCall(system,0x1CA8);if(vfs.ResolveNumeric(id).LogicalId!="ARENA.BIN")throw new InvalidOperationException("SYSTEM4 Arena target changed");return id;}
 internal static IReadOnlyList<int> PlanImages(Sys4Script arena)
 {
  var loads=arena.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).ToArray();
  if(!loads.Select(i=>i.ByteOffset).SequenceEqual(new[]{0x3870,0x38A8,0x38E0,0x3918}))throw new InvalidOperationException("ARENA image sites changed");
  foreach(var i in loads)
   if(i.Opcode!=0x1F9||i.ArgumentCount!=3||i.Argument(0).Type!=0||i.Argument(1).Type!=0||i.Argument(2).Type!=9||i.Argument(2).RawValue!=0x5AB||
    !arena.TryGetInstruction(i.ByteOffset-0x1C,out var key)||key.Opcode!=0x51||key.ArgumentCount!=3||key.Argument(0).Type!=9||key.Argument(0).RawValue!=0x5AB||key.Argument(1).Type!=0||key.Argument(1).RawValue!=0||key.Argument(2).Type!=0||key.Argument(2).RawValue!=1)
    throw new InvalidOperationException("ARENA normal image recipe changed");
  return loads.Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().OrderBy(x=>x).ToArray();
 }
 internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
 {
  var ids=PlanImages(scripts.Values.Single(s=>s.LogicalId=="ARENA.BIN").Script).ToArray();using var ahead953=loader.ReadAhead953(ids);
  foreach(var id in ids)if(!loader.HasVariant(id,0,false))prepare(id,false);}
}
}
