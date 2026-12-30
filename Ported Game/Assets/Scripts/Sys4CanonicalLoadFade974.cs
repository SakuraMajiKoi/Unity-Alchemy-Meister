#nullable enable
using System;
using System.Linq;

namespace Kamidori.Scripting
{
// 974: between the answer Yes and the load command lies the menu's authored fade (SAVE@80EC..8144: 41 steps of 16 ms). What a load needs from
// helper threads and must be fresh can begin there instead of at the load command. Nothing here reads or changes state of the session, and no
// step of the fade waits for it. A question answered with No leaves the watch behind until another script runs, or the next question.
internal sealed class Sys4CanonicalLoadFade974
{
    internal const int FadeOpcode=0xD5,FadeOffset=0x8138; // the timed branch of the fade, pinned by Sys4CanonicalLoadCaller736.Validate
    private static Sys4CanonicalLoadFade974? watching;
    internal static int Begun; // diagnostic
    private readonly Sys4Vm vm;private readonly Sys4Script save;private readonly Sys4Script[] question;
    private Sys4CanonicalLoadFade974(Sys4Vm vm,Sys4Script save,Sys4Script[] question){this.vm=vm;this.save=save;this.question=question;}
    // Owner thread, at the question. Once per question.
    internal static void Watch(Sys4CanonicalSession running)
    {
        watching?.End();
        var save=running.Closure.Values.FirstOrDefault(s=>s.LogicalId=="SAVE.BIN")?.Script;if(save==null)return;
        var question=running.Closure.Values.Where(s=>s.LogicalId.StartsWith("SBUNKI",StringComparison.Ordinal)).Select(s=>s.Script).ToArray();
        watching=new Sys4CanonicalLoadFade974(running.Core.Vm,save,question);watching.vm.ManagedInstruction+=watching.Before;
    }
    private void Before(Sys4Script script,Sys4Instruction instruction)
    {
        if(ReferenceEquals(script,save))
        {
            if(instruction.ByteOffset!=FadeOffset||instruction.Opcode!=FadeOpcode)return;
            End();Begun++;Sys4GdiFontFacts953.CheckAhead972();return; // the load's first font scope takes it (FreshMilliseconds)
        }
        if(Array.IndexOf(question,script)<0)End();
    }
    private void End(){vm.ManagedInstruction-=Before;if(ReferenceEquals(watching,this))watching=null;}
}
}
