#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// 666 FIELD map-effect movies (enemy/ally action, capture and skill effects), distinct from opening modal, Party feedback and battle families.
// FIELD has exactly two movie loads (0x236 @0x2F280 and @0x2F51C): each first creates surface 42 as 120x120 kind 0 (0x1F8) and then loads L[542A]
// into it. L[542A] is written from three authored sources, all planned here from literal writes (no guessed ids):
//  - FIELD literals into L[542A] (object-capture effects);
//  - FIELD's local table L[53F8+k] (indexed by L[2F80]); its literal cells are written at FIELD's head;
//  - the global table G[2A7970][G[2A64BB]] (bounded by the next table at 2A79D8), written by CDINIT2 17684 (INIT2 literal closure).
// Each table/literal cell is read only through these sites, so the union is the complete authored source set for both loads.
internal static class Sys4CanonicalFieldMovies
{
    internal const int Field=17735,CdInit2=17684,Surface=42,Width=120,Height=120;
    internal static readonly int[] LoadSites={0x2F280,0x2F51C};
    internal sealed class Plan
    {
        internal readonly SortedSet<int> FieldLiterals=new(),LocalTable=new(),GlobalTable=new();
        internal readonly List<Sys4BattleMovieCatalog.Source> Sources=new();
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("FIELD movie preparation: "+why);}
    private static bool Is(Sys4Instruction i,int k,uint type,uint value)=>i.Argument(k).Type==type&&i.Argument(k).RawValue==value;
    internal static Plan Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        Require(scripts.TryGetValue(Field,out var field)&&field!.NumericId==Field,"FIELD in the prepared closure");
        Require(scripts.TryGetValue(CdInit2,out var cd)&&cd!.NumericId==CdInit2,"CDINIT2 in the prepared closure");
        var f=field.Script;var plan=new Plan();
        var loads=f.Instructions.Where(i=>i.Opcode==0x236).ToArray();
        Require(loads.Select(i=>(int)i.ByteOffset).SequenceEqual(LoadSites),"exactly the two audited FIELD movie loads");
        foreach(var load in loads)
        {
            Require(load.ArgumentCount==4&&Is(load,0,9,0x542A)&&Is(load,1,0,Surface)&&Is(load,2,0,0)&&Is(load,3,0,0),"load L[542A] into surface 42, flags/delay 0");
            Require(f.TryGetInstruction((int)load.ByteOffset-0x24,out var create)&&create.Opcode==0x1F8&&create.ArgumentCount==4&&Is(create,0,0,Surface)&&Is(create,1,0,Width)&&Is(create,2,0,Height)&&Is(create,3,0,0),"authored 120x120 kind-zero destination before the load");
        }
        foreach(var i in f.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==9&&i.Argument(1).Type==0))
        {
            var cell=i.Argument(0).RawValue;var value=unchecked((int)i.Argument(1).RawValue);
            if(cell==0x542A)plan.FieldLiterals.Add(value);
            else if(cell>=0x53F8&&cell<=0x5411)plan.LocalTable.Add(value);
        }
        // The two table reads that feed L[542A].
        Require(f.Instructions.Count(i=>i.Opcode==0x61&&i.ArgumentCount==3&&Is(i,1,9,0x53F8))>=4&&f.Instructions.Any(i=>i.Opcode==0x61&&i.ArgumentCount==3&&Is(i,1,3,0x2A7970)),"authored movie table reads");
        foreach(var i in cd!.Script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&i.Argument(0).RawValue>=0x2A7970&&i.Argument(0).RawValue<0x2A79D8))
            plan.GlobalTable.Add(unchecked((int)i.Argument(1).RawValue));
        Require(plan.FieldLiterals.Count>0&&plan.LocalTable.Count>0&&plan.GlobalTable.Count>0,"each authored source group present");
        foreach(var id in plan.FieldLiterals.Union(plan.LocalTable).Union(plan.GlobalTable).OrderBy(x=>x))
        {Require(id>0,"positive movie identity");plan.Sources.Add(new Sys4BattleMovieCatalog.Source(id,Width,Height));}
        return plan;
    }
}
}
