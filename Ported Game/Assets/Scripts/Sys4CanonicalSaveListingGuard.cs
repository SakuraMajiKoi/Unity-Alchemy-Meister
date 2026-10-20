#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// 663 listing-only Save/Load admission for the FIELD development profile. Source contract of FIELD focus13/14 and
// SAVE17529 (effective ENG_Patched patch listing; Doc/Game Systems/SaveScreenListing-Claude-2026-10-20.md), and the
// pre-effect predicate for every operation that can save, load, change or reveal slot data. The read-only listing
// (0x1A0) and page/cancel navigation stay executable.
internal static class Sys4CanonicalSaveListingGuard
{
    internal const int Save=17529,Field=17735;
    // 0x19E commit writer, 0x1A1 load, 0x1AB slot clear, 0x1AC slot copy/move, 0x1AE post-commit, 0x1AF thumbnail
    // load (quarantined), 0x032 commit frame capture.
    internal static readonly int[] ForbiddenOpcodes={0x19E,0x1A1,0x1AB,0x1AC,0x1AE,0x1AF,0x032};
    private static readonly (int Opcode,int Offset)[] ForbiddenSites={(0x19E,0x33F0),(0x1A1,0x2D28),(0x1AB,0x41D0),(0x1AC,0x3DE4),(0x1AC,0x4B38),(0x1AE,0x34C0),(0x1AF,0x6C5C),(0x032,0x2F14)};
    // Every SAVE call-script is on a row/commit path: MES13375, SBUNKI17466, CALCARR17472, DRAWSTUDIOCMD17499, DRAWSTUDIOLV17467.
    private static readonly int[] CalledScripts={13375,17466,17472,17499,17467};
    // Save commit B41 / Load commit B0C internal calls.
    private static readonly int[] CommitCalls={0x27C8,0x27E0};
    private static readonly int[] ListingSites={0x2C6C,0x3D5C,0x517C};
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("SAVE listing guard source contract: "+why);}
    private static bool Is(Sys4Instruction i,int k,uint type,uint value)=>i.Argument(k).Type==type&&i.Argument(k).RawValue==value;

    internal static Sys4Script ValidateSource(Sys4Script field,Sys4ResolvedScript save)
    {
        Require(save.NumericId==Save,"SAVE identity");
        foreach(var at in new[]{0xA390,0xA434})Require(field.TryGetInstruction(at,out var call)&&call.Opcode==3&&Is(call,0,0,Save),"FIELD call SAVE @"+at.ToString("X"));
        Require(field.TryGetInstruction(0xA37C,out var saveMode)&&saveMode.Opcode==0x55&&Is(saveMode,0,3,0xFD40F)&&Is(saveMode,1,0,0),"FIELD Save sets G[FD40F]=0");
        Require(field.TryGetInstruction(0xA420,out var loadMode)&&loadMode.Opcode==0x55&&Is(loadMode,0,3,0xFD40F)&&Is(loadMode,1,0,1),"FIELD Load sets G[FD40F]=1");
        var s=save.Script;
        // Rectangles L6F+4i, X origins L0B+i, Y origins L3D+i (operand order of Sys4Vm.TryHitTestRectangles).
        Require(s.TryGetInstruction(0xCB8,out var hit)&&hit.Opcode==0x12E&&hit.ArgumentCount==8&&Is(hit,0,9,0x147)&&Is(hit,1,9,7)&&Is(hit,2,9,0x143)&&Is(hit,3,9,0x144)
            &&Is(hit,4,9,0x6F)&&Is(hit,5,9,0x0B)&&Is(hit,6,9,0x3D)&&Is(hit,7,9,0x137)&&s.Instructions.Count(i=>i.Opcode==0x12E)==1,"single SAVE hit table at 0xCB8");
        foreach(var op in ForbiddenOpcodes)
        {
            var sites=s.Instructions.Where(i=>i.Opcode==op).Select(i=>(int)i.ByteOffset).OrderBy(x=>x).ToArray();
            Require(sites.SequenceEqual(ForbiddenSites.Where(x=>x.Opcode==op).Select(x=>x.Offset).OrderBy(x=>x)),"forbidden opcode 0x"+op.ToString("X")+" sites");
        }
        var calls=s.Instructions.Where(i=>i.Opcode==3).ToArray();
        Require(calls.Length==9&&calls.All(i=>i.ArgumentCount==1&&i.Argument(0).Type==0&&CalledScripts.Contains((int)i.Argument(0).RawValue)),"SAVE call-script targets");
        foreach(var at in CommitCalls)Require(s.TryGetInstruction(at,out var c)&&c.Opcode==0x8F,"commit call @"+at.ToString("X"));
        Require(s.Instructions.Where(i=>i.Opcode==0x1A0).Select(i=>(int)i.ByteOffset).OrderBy(x=>x).SequenceEqual(ListingSites),"0x1A0 listing sites");
        return s;
    }

    internal static bool Forbidden(Sys4Instruction instruction)=>
        Array.IndexOf(ForbiddenOpcodes,(int)instruction.Opcode)>=0||instruction.Opcode==3||Array.IndexOf(CommitCalls,(int)instruction.ByteOffset)>=0;
}
}
