#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Authored catalog metadata; does not resolve image assets or inspect strings.
internal sealed class Sys4CanonicalGallerySources693
{
 internal const uint ThumbnailTable=0x103E7E;
 internal readonly HashSet<int> Full=new(),Thumbnails=new(),Categories=new(),Presentation695=new();
 internal Sys4CanonicalReplaySources696? Replay696;
 internal bool IsProtected(int id)=>Full.Contains(id)||Thumbnails.Contains(id)||Presentation695.Contains(id)||Replay696?.IsProtected(id)==true;
 internal IEnumerable<int> ProtectedSources695=>Full.Union(Thumbnails).Union(Presentation695).Union(Replay696==null?Enumerable.Empty<int>():Replay696.Protected);
 internal void IncludePresentationMetadata695(IReadOnlyVfs vfs)
 {
  var roles=new List<string>{"EUINIT.BIN"};
  if(vfs is IReadOnlyVfsAppendMounts mounts)foreach(var ns in mounts.MountedAppendNamespaces)roles.Add("$"+ns+"$EUINIT.BIN");
  var cells=Enumerable.Range(1,19).Select(c=>0xFEC12u+(uint)c*2+1).ToHashSet();
  foreach(var role in roles)
  {
   if(!vfs.TryResolve(role,out var entry))continue;
   var script=Sys4ScriptParser.Parse(entry.ReadAllBytes());
   foreach(var i in script.Instructions)
    if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&cells.Contains(i.Argument(0).RawValue))
    {var id=unchecked((int)i.Argument(1).RawValue);if(id>0)Presentation695.Add(id);}
  }
 }
 internal IEnumerable<int> CategoryImages(Sys4Script eu)
 {
  var cells=Categories.Select(c=>unchecked(0xFEC12u+(uint)c*2)).ToHashSet();
  return eu.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&cells.Contains(i.Argument(0).RawValue)).Select(i=>unchecked((int)i.Argument(1).RawValue)).Where(id=>id!=0).Distinct();
 }
 internal void IncludeLive(Sys4Vm vm)
 {
  int G(uint cell)=>vm.TryGetGlobalInteger(cell,out var value)?value:0;
  Categories.Clear();
  // CGMODE30EC..3188 admits category rows1..<20 from EU column0.
  // Column1 is an optional direct presentation source (6D74..6DE8).
  for(uint category=1;category<20;category++)
   if(G(0xFEC12+category*2)!=0){Categories.Add((int)category);var id=G(0xFEC12+category*2+1);if(id>0)Presentation695.Add(id);}
  for(uint row=GalleryCgCatalog.FirstRow;row<GalleryCgCatalog.RowLimit;row++)
  {
   var id=G(GalleryCgCatalog.ResourceTableBase+row*2);if(id>0)Full.Add(id);
   var subindex=G(GalleryCgCatalog.SubindexTableBase+row);
   if(subindex!=0)
   {
    var category=G(GalleryCgCatalog.CategoryTableBase+row);Categories.Add(category);
    // CGMODE's compact cell position includes page*100, not just the
    // subindex. Later-page add-on thumbnails can therefore lie beyond
    // column99. Follow the authored lookup for every eligible row.
    var position=checked((long)G(GalleryCgCatalog.PageTableBase+row)*GalleryCgCatalog.PositionStride+subindex);
    var cell=checked((long)ThumbnailTable+(long)category*GalleryCgCatalog.PositionStride+position);
    if(category<0||position<0||cell>uint.MaxValue)throw new InvalidOperationException("Live Gallery thumbnail requires unsupported wrapping/negative metadata addressing.");
    var thumb=G((uint)cell);if(thumb>0)Thumbnails.Add(thumb);
   }
  }
  foreach(var category in Categories)
  {
   // Host quarantine supports nonnegative/nonwrapping metadata addresses.
   // This fail-closed admission is not a recovered native category limit.
   var end=checked((long)ThumbnailTable+(long)category*100+99);
   if(category<0||end>uint.MaxValue)throw new InvalidOperationException("Live Gallery category requires unsupported wrapping/negative metadata addressing.");
   for(uint column=1;column<GalleryCgCatalog.PositionStride;column++){var id=G(ThumbnailTable+(uint)category*100+column);if(id>0)Thumbnails.Add(id);}
  }
  Replay696?.IncludeLive(vm);
 }
 internal IEnumerable<int> LiveSafeImages(Sys4Vm vm)
 {
  var ids=new HashSet<int>();void Add(uint cell){if(vm.TryGetGlobalInteger(cell,out var id)&&id>0)ids.Add(id);}
  foreach(var category in Categories)Add(unchecked(0xFEC12u+(uint)category*2));
  // Native fallback6E40/6E5C indexes master column3 through EU FEC3A.
  foreach(var category in Categories)
   if(vm.TryGetGlobalInteger(unchecked(0xFEC3Au+(uint)category),out var row)&&row>0)
   {var cell=checked(0x2B10BCL+(long)row*17+3);if(cell>uint.MaxValue)throw new InvalidOperationException("Gallery fallback portrait address wraps");Add((uint)cell);}
  // Existing Party/Info contract: 2DB4E8[2000] item icons; current
  // character rows2D3018..<2DB4E8 stride17 column3 (CGMODE6F30).
  for(uint cell=0x2DB4E8;cell<0x2DBCB8;cell++)Add(cell);
  for(uint cell=0x2D3018+3;cell<0x2DB4E8;cell+=17)Add(cell);
  if(Replay696!=null)ids.UnionWith(Replay696.SafeImages);
  return ids;
 }
 internal Sys4CanonicalGallerySources693(Sys4Script catalog,Sys4Script gallery)
 {
  Sys4DevelopmentGalleryClothing704.Validate(gallery);
  // CGINIT is precisely literal global assignments and return. Require its
  // shape before interpreting ranges; callers pin effective source hashes.
  if(catalog.Instructions.Count!=5072||catalog.Instructions.Count(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0)!=5071)throw new InvalidOperationException("CGINIT catalog assignment shape changed.");
  foreach(var i in catalog.Instructions.Where(i=>i.Opcode==0x55))
  {
   var cell=i.Argument(0).RawValue;var id=unchecked((int)i.Argument(1).RawValue);if(id==0)continue;
   if(cell>GalleryCgCatalog.ResourceTableBase&&cell<GalleryCgCatalog.CategoryTableBase&&(cell-GalleryCgCatalog.ResourceTableBase)%2==0)Full.Add(id);
   if(cell>=ThumbnailTable)Thumbnails.Add(id);
  }
  var globals=catalog.Instructions.Where(i=>i.Opcode==0x55).ToDictionary(i=>i.Argument(0).RawValue,i=>unchecked((int)i.Argument(1).RawValue));
  for(uint row=GalleryCgCatalog.FirstRow;row<GalleryCgCatalog.RowLimit;row++)
   if(globals.TryGetValue(GalleryCgCatalog.SubindexTableBase+row,out var subindex)&&subindex!=0&&globals.TryGetValue(GalleryCgCatalog.CategoryTableBase+row,out var categoryId))Categories.Add(categoryId);
  if(!gallery.TryGetInstruction(0x4590,out var full)||full.Opcode!=0x1F9||full.Argument(0).Type!=3||full.Argument(0).RawValue!=0xFD41B||full.Argument(1).Type!=0||full.Argument(1).RawValue!=42)throw new InvalidOperationException("Gallery full-display load changed.");
  if(!gallery.TryGetInstruction(0x75AC,out var table)||table.Opcode!=0x12C||table.Argument(1).Type!=3||table.Argument(1).RawValue!=ThumbnailTable||table.Argument(3).RawValue!=100)throw new InvalidOperationException("Gallery thumbnail table changed.");
  if(!gallery.TryGetInstruction(0x7610,out var load)||load.Opcode!=0x1F9||load.Argument(0).Type!=12)throw new InvalidOperationException("Gallery thumbnail load changed.");
  if(!gallery.TryGetInstruction(0x656C,out var category)||category.Opcode!=0x12C||category.Argument(1).Type!=3||category.Argument(1).RawValue!=0xFEC12||category.Argument(3).RawValue!=2||category.Argument(4).RawValue!=0)throw new InvalidOperationException("Gallery category image column changed.");
  if(!gallery.TryGetInstruction(0x30EC,out var limit)||limit.Opcode!=0x5C||limit.Argument(2).RawValue!=20||!gallery.TryGetInstruction(0x6DBC,out var presentation)||presentation.Opcode!=0x12C||presentation.Argument(1).RawValue!=0xFEC12||presentation.Argument(3).RawValue!=2||presentation.Argument(4).RawValue!=1)throw new InvalidOperationException("Gallery category/presentation contract changed.");
  if(Full.Count==0||Thumbnails.Count==0)throw new InvalidOperationException("Gallery protected catalog unavailable.");
 }
}
}
