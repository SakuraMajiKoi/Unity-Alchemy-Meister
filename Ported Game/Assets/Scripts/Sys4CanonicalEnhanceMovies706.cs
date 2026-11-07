#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Workshop-only authored purchase feedback; ordinary UI animation, not scene media.
internal static class Sys4CanonicalEnhanceMovies706
{
 internal static IReadOnlyList<Sys4BattleMovieCatalog.Source> Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
 {
  var script=scripts.Values.Single(x=>x.LogicalId=="ENHANCE.BIN").Script;
  var loads=script.Instructions.Where(i=>i.Opcode is 0x236 or 0x20F).ToArray();
  if(loads.Length!=1||loads[0].ByteOffset!=0x3464||loads[0].Opcode!=0x236)throw new InvalidOperationException("Enhance movie load family changed.");
  var load=loads[0];
  bool Literal(Sys4Instruction i,params uint[] values)=>i.ArgumentCount==values.Length&&Enumerable.Range(0,values.Length).All(n=>i.Argument(n).Type==0&&i.Argument(n).RawValue==values[n]);
  if(!Literal(load,0x445F,42,0,0)||!script.TryGetInstruction(0x3440,out var create)||create.Opcode!=0x1F8||!Literal(create,42,80,80,0)||
     !script.TryGetInstruction(0x3560,out var length)||length.Opcode!=0x23F||length.ArgumentCount!=2||length.Argument(1).Type!=0||length.Argument(1).RawValue!=42||
     !script.TryGetInstruction(0x3574,out var play)||play.Opcode!=0x238||!script.TryGetInstruction(0x3580,out var wait)||wait.Opcode!=0x101||
     !script.TryGetInstruction(0x359C,out var release)||release.Opcode!=0x1FA||!Literal(release,42))throw new InvalidOperationException("Enhance authored movie geometry/lifetime changed.");
  return new[]{new Sys4BattleMovieCatalog.Source(checked((int)load.Argument(0).RawValue),checked((int)create.Argument(1).RawValue),checked((int)create.Argument(2).RawValue))};
 }
}
}
