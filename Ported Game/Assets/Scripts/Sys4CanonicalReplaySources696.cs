#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Opaque initializer/source ownership only. Never opens scene scripts/media.
internal sealed class Sys4CanonicalReplaySources696
{
 internal const uint ThumbnailTable=1271577; // HMODE52D0, stride50.
 internal readonly HashSet<int> Thumbnails=new(),Presentation=new(),SafeImages=new(){17655,17044};
 internal IEnumerable<int> Protected=>Thumbnails.Union(Presentation);
 internal bool IsProtected(int id)=>Thumbnails.Contains(id)||Presentation.Contains(id);
 internal Sys4CanonicalReplaySources696(IReadOnlyVfs vfs)
 {
  var mode=Sys4ScriptParser.Parse(vfs.ReadAllBytes("HMODE.BIN"));
  bool Lookup(int at,uint root,uint column)=>mode.TryGetInstruction(at,out var i)&&i.Opcode==0x12C&&i.Argument(1).Type==3&&i.Argument(1).RawValue==root&&i.Argument(3).RawValue==(root==ThumbnailTable?50u:2u)&&i.Argument(4).RawValue==column;
  if(!Lookup(0x52D0,ThumbnailTable,336)||!Lookup(0x4D04,ReplaySceneCatalog.CategoryMetadataBase,1)||!Lookup(0x4B68,ReplaySceneCatalog.CategoryMetadataBase,0))throw new InvalidOperationException("Replay source lookup contract changed");
  foreach(var pair in new[]{(0x4084,17655),(0x40BC,17044)})
   if(!mode.TryGetInstruction(pair.Item1,out var load)||load.Opcode!=0x1F9||load.Argument(0).Type!=0||load.Argument(0).RawValue!=pair.Item2)throw new InvalidOperationException("Replay literal UI source changed");
  if(!mode.Instructions.Any(i=>i.Opcode==0x1FB&&i.Argument(0).Type==0&&i.Argument(0).RawValue==2000&&i.Argument(1).Type==0&&i.Argument(1).RawValue==64))throw new InvalidOperationException("Replay optional presentation record changed");
  var prefixes=new List<string>{""};if(vfs is IReadOnlyVfsAppendMounts mounts)prefixes.AddRange(mounts.MountedAppendNamespaces.Select(n=>"$"+n+"$"));
  foreach(var prefix in prefixes)foreach(var role in new[]{"SPINIT.BIN","EUINIT.BIN"})
  {
   if(!vfs.TryResolve(prefix+role,out var entry))continue;
   var script=Sys4ScriptParser.Parse(entry.ReadAllBytes());
   foreach(var i in script.Instructions)
   {
    if(i.Opcode!=0x55||i.ArgumentCount!=2||i.Argument(0).Type!=3||i.Argument(1).Type!=0)continue;
    var cell=i.Argument(0).RawValue;var id=unchecked((int)i.Argument(1).RawValue);if(id<=0)continue;
    if(role=="SPINIT.BIN"&&cell>ThumbnailTable+50&&cell<ThumbnailTable+20*50&&(cell-ThumbnailTable)%50!=0)Thumbnails.Add(id);
    if(role=="EUINIT.BIN"&&cell>=ReplaySceneCatalog.CategoryMetadataBase+2&&cell<ReplaySceneCatalog.CategoryMetadataBase+40)
     {if((cell-ReplaySceneCatalog.CategoryMetadataBase)%2==1)Presentation.Add(id);else SafeImages.Add(id);}
   }
  }
 }
 internal void IncludeLive(Sys4Vm vm)
 {
  int G(uint n)=>vm.TryGetGlobalInteger(n,out var v)?v:0;
  for(uint category=ReplaySceneCatalog.FirstCategory;category<ReplaySceneCatalog.CategoryLimit;category++)
  {
   var face=G(ReplaySceneCatalog.CategoryMetadataBase+category*2);if(face==0)continue;if(face>0)SafeImages.Add(face);
   var portrait=G(ReplaySceneCatalog.CategoryMetadataBase+category*2+1);if(portrait>0)Presentation.Add(portrait);
   for(uint slot=ReplaySceneCatalog.FirstSlot;slot<ReplaySceneCatalog.SlotLimit;slot++){var id=G(ThumbnailTable+category*50+slot);if(id>0)Thumbnails.Add(id);}
  }
 }
}
}
