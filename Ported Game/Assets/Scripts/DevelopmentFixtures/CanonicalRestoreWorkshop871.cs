#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Only authored Studio return-to-Town entry5. Existing674rectangle/branch2E04;
// source authenticated by870original32metadata, no global/script intervention.
internal sealed class CanonicalRestoreWorkshop871:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;
    private readonly RouteTrace trace;private RouteTableClick? click;private int passes,mark;
    internal bool Completed{get;private set;}
    internal CanonicalRestoreWorkshop871(Sys4Vm vm,Sys4Script studio,Action<Sys4InputSnapshot> stage,Func<int> publications)
    {
        this.vm=vm;this.stage=stage;this.publications=publications;
        if(!studio.TryGetInstruction(0x10C0,out var idle)||idle.Opcode!=0xC8||idle.ArgumentCount!=1||idle.Argument(0).Type!=0||idle.Argument(0).RawValue!=1)
            throw new InvalidOperationException("Restored Workshop input source contract differs.");
        trace=new RouteTrace(vm);
    }
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)throw new InvalidOperationException("Workshop action already completed.");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>60000)throw new InvalidOperationException("Restored Workshop action diagnostic limit.");
        if(click==null)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,t))return;
            int L(uint key)=>vm.TryGetLocalInteger(key,out int value)?value:key<4?vm.ReadReplayOperand698(new Sys4Argument(9,key)):throw new InvalidOperationException("Workshop live geometry missing "+key.ToString("X"));
            if(L(0x25C)<=5)throw new InvalidOperationException("Workshop return rectangle is not available.");
            var point=CanonicalWorkshop674.Point(L,5,0,0xCC,4,0x68,0x25C);
            mark=publications();click=new RouteTableClick("RestoredWorkshop871return",point,5,1,stage);click.Step(vm,trace,passes,false);return;
        }
        click.Step(vm,trace,passes);
        if(!click.Complete||!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t)||publications()<=mark)return;
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Town)
            throw new InvalidOperationException("Workshop return did not reach authored Town mode.");
        Completed=true;stage(Sys4InputSnapshot.AvailableIdle);
    }
    public void Dispose()=>trace.Detach();
}
}
