#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Owned diagnostic: only the public FIELD minimap minus control and its inverse.
// Effective FIELD0c93... focus19@A894,bit8 clear/set@A924/A944, DRAWMINIMAP@A958.
internal sealed class CanonicalRestoreField855:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private readonly uint flags;private readonly int mask,initial;
    private readonly Action<int>? observedPhase863;
    private RouteTableClick? click;private int passes,phase,drawPublication=-1,mark;private bool awaitField,disposed;
    internal bool Completed{get;private set;}
    internal int Phase=>phase;
    internal int ObservedDrawPublication=>drawPublication;
    internal bool ClickComplete=>click?.Complete??false;
    internal int MinimapFirstRecord{get;}
    internal int MinimapRecordCount{get;}
    internal CanonicalRestoreField855(Sys4Vm vm,Sys4Script field,Action<Sys4InputSnapshot> stage,Func<int> publications,Action<int>? observedPhase863=null)
    {
        this.vm=vm;this.stage=stage;this.publications=publications;this.observedPhase863=observedPhase863;
        if(!field.TryGetInstruction(0xA894,out var focus)||focus.Opcode!=0x5A||focus.Argument(1).Type!=9||focus.Argument(1).RawValue!=0x2F57||focus.Argument(2).RawValue!=19||
            !field.TryGetInstruction(0xA924,out var clear)||clear.Opcode!=0x136||clear.Argument(0).Type!=3||clear.Argument(1).RawValue!=8||
            !field.TryGetInstruction(0xA944,out var set)||set.Opcode!=0x135||set.Argument(0).RawValue!=clear.Argument(0).RawValue||set.Argument(1).RawValue!=8||
            !field.TryGetInstruction(0x31528,out var draw)||draw.Opcode!=0x20C)
            throw new InvalidOperationException("Restored Field minimap source contract differs.");
        if(!field.TryGetInstruction(0x2BCB0,out var erase)||erase.Opcode!=0x1F7||erase.ArgumentCount!=2||erase.Argument(0).Type!=0||erase.Argument(1).Type!=0)
            throw new InvalidOperationException("Restored Field minimap erase range differs.");
        MinimapFirstRecord=unchecked((int)erase.Argument(0).RawValue);MinimapRecordCount=checked((int)erase.Argument(1).RawValue);
        if(MinimapRecordCount<=0)throw new InvalidOperationException("Restored Field minimap span is not positive.");
        flags=clear.Argument(0).RawValue;mask=1<<checked((int)clear.Argument(1).RawValue);
        if(!vm.TryGetGlobalInteger(flags,out initial))throw new InvalidOperationException("Restored Field minimap flags missing.");
        // ReadPinnedSource788 returns a separate parsed document. Match the
        // authenticated live source/offset/opcode, not parser object identity.
        trace=new RouteTrace(vm);observe=(source,i)=>{if(vm.NativeRestoreActiveSource857=="FIELD.BIN"&&i.ByteOffset==draw.ByteOffset&&i.Opcode==draw.Opcode)drawPublication=publications();};vm.ManagedInstruction+=observe;
    }
    private void Begin()
    {
        var point=CanonicalPartyEntry623.ReadFieldPoint(vm,19);
        if(phase!=0)
        {
            point[0]=checked(point[0]+1); // Existing661repeat-movement contract;validate against the actual live rectangle.
            uint row=0xFA4+19*4;
            if(!vm.TryGetLocalInteger(4+19,out int origin)||!vm.TryGetLocalInteger(row,out int left)||!vm.TryGetLocalInteger(row+1,out int right)||point[0]-origin<left||point[0]-origin>=right)
                throw new InvalidOperationException("Repeated minimap point is outside its authored rectangle.");
        }
        mark=publications();click=new RouteTableClick("RestoredField855minimap",point,19,1,stage);click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace t)
    {
        if(disposed||Completed)throw new InvalidOperationException("Field action already retired.");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>60000)throw new InvalidOperationException("Restored Field action diagnostic limit.");
        bool ready=Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Field855,t);
        if(click==null){if(ready)Begin();return;}
        if(!awaitField){click.Step(vm,trace,passes);if(click.Complete)awaitField=true;return;}
        if(!ready||drawPublication<mark||publications()<=drawPublication)return;
        if(!vm.TryGetGlobalInteger(flags,out int actual)||((actual^initial)&mask)!=(phase==0?mask:0))throw new InvalidOperationException("Authored minimap toggle/restore outcome differs.");
        observedPhase863?.Invoke(phase);
        if(phase++==0){click=null;awaitField=false;}else{Completed=true;stage(Sys4InputSnapshot.AvailableIdle);}
    }
    public void Dispose(){if(disposed)return;disposed=true;vm.ManagedInstruction-=observe;trace.Detach();}
}
}
