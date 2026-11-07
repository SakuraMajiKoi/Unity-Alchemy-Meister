#nullable enable
using System;
namespace Kamidori.Scripting
{
// Native 1F9/249 signed key conversion, already recovered in the source-load
// handler (CombatNativeGraphicsWait, native load/read ordering). Preparation
// and acquisition must name the same immutable variant.
internal static class Sys4NativeImagePreparation701
{
 internal static uint PackKey(int raw)=>raw<0?0u:0xff000000u|(unchecked((uint)raw)&0xffffffu);
 internal static uint Ensure(int id,int raw,Func<int,uint,bool> has,Action<int,uint> prepare)
 {
  var key=PackKey(raw);if(!has(id,key))prepare(id,key);return key;
 }
}
}
