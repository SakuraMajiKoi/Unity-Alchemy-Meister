#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// 665 Debug Field Map (FIELD development profile only; user request 2026-10-20, Doc/DebugFieldMap665.md).
// The effective TITLE (ENG_Patched patch, and ALF_ORIGINAL alike) still contains the developers' "Debug Menu": a BUNKI choice whose
// "Dungeon" entry calls DEBUGMAP17742 and whose "Dungeon (Shina)" entry calls DEBUGMAP2 17745, then leaves TITLE exactly like New Game
// (L[36]=1). Shipping makes it unreachable: TITLE entry 4 (Exit) runs 0x001 (non-returning engine termination) immediately before the
// menu, and no operand references the menu. The debug profile therefore redirects TITLE's selection dispatch (0x0A3 over L[33], reached
// by the ordinary New Game click) once to the chosen authored branch. Everything after it is authored: DEBUGMAP recruits every unit and
// stocks every named item, sets money, then selects FIELD (G[0]=4) on a labyrinth/floor; SYSTEM4 dispatches FIELD. Skipped by design:
// the BUNKI debug menu itself (its ADV entries can reach protected scenes), GAMESTART and the opening scenario.
internal static class Sys4CanonicalDebugFieldEntry
{
    internal const int Title=17733,DebugMap=17742,DebugMap2=17745;
    internal const int Dispatch=0xD68,NewGameTarget=0xD7C,ExitQuit=0xFD4,DebugMenu=0xFD8;
    internal enum Variant { Dungeon, DungeonShina }
    internal readonly struct Entry
    {
        internal readonly Variant Variant;internal readonly int Script,Branch,Labyrinth,Floor,Money;
        internal Entry(Variant variant,int script,int branch,int labyrinth,int floor,int money){Variant=variant;Script=script;Branch=branch;Labyrinth=labyrinth;Floor=floor;Money=money;}
    }
    // Authored literals of each branch (TITLE byte offset of its call-script; DEBUGMAP final writes).
    internal static readonly Entry Dungeon=new(Variant.Dungeon,DebugMap,0x1D54,24,1,100000);
    internal static readonly Entry DungeonShina=new(Variant.DungeonShina,DebugMap2,0x1E64,16,11,10000);
    internal static Entry Of(Variant v)=>v==Variant.Dungeon?Dungeon:DungeonShina;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Debug FIELD entry source contract: "+why);}
    private static bool Is(Sys4Instruction i,int k,uint type,uint value)=>i.Argument(k).Type==type&&i.Argument(k).RawValue==value;
    private static bool Mov(Sys4Script s,int at,uint global,int value)=>s.TryGetInstruction(at,out var i)&&i.Opcode==0x55&&Is(i,0,3,global)&&Is(i,1,0,unchecked((uint)value));

    internal static void ValidateSource(Sys4ResolvedScript title,Sys4ResolvedScript debug,Variant variant)
    {
        var e=Of(variant);var t=title.Script;var d=debug.Script;
        Require(title.NumericId==Title&&debug.NumericId==e.Script,"script identities");
        Require(t.TryGetInstruction(Dispatch,out var dispatch)&&dispatch.Opcode==0xA3&&dispatch.ArgumentCount==2&&Is(dispatch,0,9,0x33),"TITLE selection dispatch 0x0A3 over L[33]");
        Require(t.TryGetInstruction(NewGameTarget,out var newGame)&&newGame.Opcode==0xB4,"New Game target follows the dispatch");
        // Shipping reachability: Exit terminates before the menu; nothing names the menu or the branch.
        Require(t.TryGetInstruction(ExitQuit,out var quit)&&quit.Opcode==0x001&&t.TryGetInstruction(DebugMenu,out var menu)&&menu.Opcode==0x192,"Exit 0x001 precedes the Debug Menu");
        uint Word(int b)=>(uint)((b-Sys4Header.Size)/4);
        bool Names(Sys4Instruction i,int b)=>Enumerable.Range(0,i.ArgumentCount).Any(k=>i.Argument(k).Type==0&&i.Argument(k).RawValue==Word(b));
        Require(!t.Instructions.Any(i=>Names(i,DebugMenu)),"no authored reference reaches the Debug Menu");
        var refs=t.Instructions.Where(i=>Names(i,e.Branch)).ToArray();
        Require(refs.Length==1&&refs[0].Opcode==0xA2&&refs[0].ByteOffset>DebugMenu&&refs[0].ByteOffset<e.Branch,"the branch is named only by the Debug Menu's own jump table");
        Require(t.TryGetInstruction(e.Branch,out var call)&&call.Opcode==3&&Is(call,0,0,(uint)e.Script),"TITLE branch calls the debug script");
        Require(t.TryGetInstruction(e.Branch+0xC,out var leave)&&leave.Opcode==0x55&&Is(leave,0,9,0x36)&&Is(leave,1,0,1),"branch leaves TITLE like New Game (L[36]=1)");
        // DEBUGMAP tail: FIELD mode on the authored labyrinth/floor, no story stage.
        var exit=d.Instructions[d.Instructions.Count-1];Require(exit.Opcode==2,"debug script ends in exit");
        var tail=(int)exit.ByteOffset;
        Require(Mov(d,tail-0x64,0x0,4)&&Mov(d,tail-0x50,0x428E,e.Labyrinth)&&Mov(d,tail-0x3C,0x428F,e.Floor)&&Mov(d,tail-0x28,0x378B,0)&&Mov(d,tail-0x14,0x2A2DDF,1),"debug script selects FIELD on the authored labyrinth/floor");
        Require(d.Instructions.Any(i=>i.Opcode==0x55&&Is(i,0,3,0x7EA39)&&Is(i,1,0,(uint)e.Money)),"authored money");
        Require(d.Instructions.Where(i=>i.Opcode==3).All(i=>Is(i,0,0,290)||Is(i,0,0,93)),"debug script calls only UNITECH and ADDITEM");
    }
}
}
