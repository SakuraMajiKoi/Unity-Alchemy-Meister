#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// First category slots1..3 from authored SPINIT/HMODE metadata,
// pinned by Room703/AuditA. Later roots stay refused, including SC5300.
internal static class Sys4ReplayAdmission703
{
 internal const uint CategoryLocal=0x14F,SlotLocal=0x150; // HMODE3AA0 pointer lookup.
 private static readonly Dictionary<int,string> hashes=new()
 {
   [17198]="AF9E7BB1C00A443360E7AA1DECEEB44F033E1050D6BF383AE5B7220202D79BB0",
   [17200]="0BAB8E86EAFA1EEC7A37DEB0E2B5E9A633EE1E373027D4E24E0B74AC13AB6627",
   [17202]="7964EA3B20BCA24BF7D5BAF24BB0127A46EB5D716B48FD5DF801188CFD33E0C5",
 };
 internal static bool Contains(int id)=>hashes.ContainsKey(id);
 internal static bool MatchesHash(int id,string hash)=>hashes.TryGetValue(id,out var expected)&&string.Equals(expected,hash,StringComparison.Ordinal);
 internal static int SceneFor(int slot)=>slot switch
 {
  1=>17198,
  2=>17200,
  3=>17202,
  _=>throw new InvalidOperationException("Replay slot is outside reviewed capability"),
 };
 internal static bool MatchesEntry(int category,int slot,int id)=>category==ReplaySceneCatalog.FirstCategory&&slot>=1&&slot<=3&&SceneFor(slot)==id;
}
}
