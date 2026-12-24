#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Ordinary feedback movies of the menus and of a level-up, beside the FIELD map
// effects (666), the battle families (528) and the modal opening/ending.
// Every 0x236 of the prepared closure outside FIELD and BTL is one of these five
// sites; each creates its own kind-zero surface directly before the load:
//  FELLOW@F2C0 (accepted Party action), ENHANCE@3464 (purchase), ARRANGE@2BB8
//  (furniture placed or taken), ADDEXP@F84 (level-up), SHOWGROW@878 (each grown value).
// Identities and sizes are read from the scripts; a changed site is refused.
internal static class Sys4CanonicalAuthoredMovies963
{
    internal const int Arrange=17577,AddExp=13376,ShowGrow=17464,Enhance=17580,Fellow=17527;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Authored feedback movie: "+why);}
    // The two that follow a battle: experience and grown values.
    internal static IReadOnlyList<int> AfterBattle(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
        =>new[]{AddExp,ShowGrow}.Where(scripts.ContainsKey).Select(id=>unchecked((int)scripts[id].Script.Instructions.Single(i=>i.Opcode==0x236).Argument(0).RawValue)).ToArray();
    internal static IReadOnlyList<Sys4BattleMovieCatalog.Source> Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        var sources=new List<Sys4BattleMovieCatalog.Source>();
        if(scripts.ContainsKey(Fellow))sources.AddRange(Sys4CanonicalPartyMovies.Inspect(scripts).Sources);
        if(scripts.ContainsKey(Enhance))sources.AddRange(Sys4CanonicalEnhanceMovies706.Inspect(scripts));
        Add(Arrange,0x2BB8,0,42);
        Add(AddExp,0xF84,0,42);
        Add(ShowGrow,0x878,9,0x4C); // surface 600+n in a local cell, one per grown value
        return sources;
        void Add(int id,int at,uint surfaceType,uint surface)
        {
            if(!scripts.TryGetValue(id,out var resolved))return;
            var script=resolved.Script;var loads=script.Instructions.Where(i=>i.Opcode is 0x236 or 0x20F).ToArray();
            Require(resolved.NumericId==id&&loads.Length==1&&loads[0].Opcode==0x236&&loads[0].ByteOffset==at,"one audited site in script "+id);
            var load=loads[0];
            bool Is(Sys4Instruction i,int n,uint type,uint value)=>i.Argument(n).Type==type&&i.Argument(n).RawValue==value;
            Require(load.ArgumentCount==4&&load.Argument(0).Type==0&&Is(load,1,surfaceType,surface)&&Is(load,2,0,0)&&Is(load,3,0,0),"literal resource, flags and delay in script "+id);
            // The creation (four operands, 0x24 bytes) directly before the load, or before the ADD that repeats the surface number.
            Require((script.TryGetInstruction(at-0x24,out var create)&&create.Opcode==0x1F8||script.TryGetInstruction(at-0x40,out create)&&create.Opcode==0x1F8)&&
                create.ArgumentCount==4&&Is(create,0,surfaceType,surface)&&create.Argument(1).Type==0&&create.Argument(2).Type==0&&Is(create,3,0,0),"kind-zero destination in script "+id);
            sources.Add(new Sys4BattleMovieCatalog.Source(checked((int)load.Argument(0).RawValue),checked((int)create.Argument(1).RawValue),checked((int)create.Argument(2).RawValue)));
        }
    }
}
}
