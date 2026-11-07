#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// Explicit canonical Room development profile only. Session-local showcase
// obtained markers; no inventory, enhancement, shipping profile or disk writes.
internal static class Sys4DevelopmentGalleryClothing704
{
 internal const uint ItemType=0x2DD428,Compatibility=0x2E39B8,CategoryCharacter=0xFEC3A,Obtained=0x7F21F;
 internal static IReadOnlyList<int> Eligible(Sys4Vm vm,IEnumerable<int> categories)
 {
  int G(uint cell)=>vm.TryGetGlobalInteger(cell,out var v)?v:0;
  var characters=categories.Select(c=>G(CategoryCharacter+(uint)c)).Where(c=>c!=0).ToHashSet();
  var result=new List<int>();
  // CGMODE3294..3548: exact type2, five character IDs (equality, not masks).
  for(uint item=0;item<2000;item++)if(G(ItemType+item)==2)
   for(uint slot=0;slot<5;slot++)if(characters.Contains(G(Compatibility+item*5+slot))){result.Add((int)item);break;}
  return result.AsReadOnly();
 }
 internal static IReadOnlyList<int> Apply(Sys4Vm vm,IEnumerable<int> categories)
 {
  var rows=Eligible(vm,categories);
  foreach(var id in rows)vm.SetCurrentDataInteger(Obtained+(uint)id,1); // ADDITEM authored obtained value1; CGMODE restores with1A3.
  return rows;
 }
 internal static void Validate(Sys4Script cg)
 {
  void Require(int at,int op,params uint[] args){if(!cg.TryGetInstruction(at,out var i)||i.Opcode!=op||i.ArgumentCount!=args.Length||!i.Arguments.Select(a=>a.RawValue).SequenceEqual(args))throw new InvalidOperationException("Gallery clothing704 authored contract changed at"+at.ToString("X"));}
  Require(0x3308,0x61,3,ItemType,0);Require(0x3324,0x5A,200805,3,2);
  Require(0x33D0,0x12C,2,Compatibility,0,5,1);Require(0x33FC,0x61,0,CategoryCharacter,636);
  Require(0x3418,0x5A,200806,2,0);Require(0x3480,0x61,2,Obtained,0);Require(0x349C,0x1A3,2);
 }
}
}
