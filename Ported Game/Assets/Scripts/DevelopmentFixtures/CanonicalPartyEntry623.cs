#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Explicit development input controller. Does not start scripts, seed game
// state or change native scheduling. Party is FIELD focus10 → FELLOW17527.
internal sealed class CanonicalPartyEntry623:IDisposable
{
    internal enum Stage { NotStarted, ClickingParty, AwaitParty, Complete, Failed }
    private readonly Sys4Vm vm;private readonly Sys4Script field,fellow;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private RouteTrace? trace;private RouteTableClick? click;private int passes;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal int X{get;private set;}internal int Y{get;private set;}
    internal bool HasSubscription=>trace!=null;
    internal readonly List<string> Events=new();
    internal CanonicalPartyEntry623(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript fellow,Action<Sys4InputSnapshot> stageInput)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));this.field=field?.Script??throw new ArgumentNullException(nameof(field));this.fellow=fellow?.Script??throw new ArgumentNullException(nameof(fellow));
        this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));
        Require(field.NumericId==17735&&fellow.NumericId==17527,"exact FIELD/FELLOW resource identity required");
        Require(this.field.TryGetInstruction(0x9FE8,out var focus)&&focus.Opcode==0x5A&&focus.ArgumentCount==3&&focus.Argument(1).Type==9&&focus.Argument(1).RawValue==0x2F57&&focus.Argument(2).Type==0&&focus.Argument(2).RawValue==10,"FIELD Party focus10 source contract");
        Require(this.field.TryGetInstruction(0xA0E4,out var call)&&call.Opcode==3&&call.Argument(0).Type==0&&call.Argument(0).RawValue==17527,"FIELD Party authored call contract");
        Require(this.fellow.TryGetInstruction(0xEC0,out var wait)&&wait.Opcode==0xC8&&wait.Argument(0).RawValue==1,"FELLOW first input-loop wait contract");
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("PartyEntry623: "+why);}
    internal static int[] ReadPartyPoint(Sys4Vm vm)=>ReadFieldPoint(vm,10);
    // Live FIELD focus table: count 0x2EE4, rectangles 0xFA4+4i, origins 4+i/0x7D4+i.
    internal static int[] ReadFieldPoint(Sys4Vm vm,int entry)
    {
        int L(uint index){if(!vm.TryGetLocalInteger(index,out var value))throw new InvalidOperationException("PartyEntry623: missing authored FIELD table cell");return value;}
        Require(entry>=0&&L(0x2EE4)>entry,"FIELD table must include entry"+entry);
        var i=(uint)entry;var rectangle=0xFA4+i*4;
        var left=L(rectangle);var right=L(rectangle+1);var top=L(rectangle+2);var bottom=L(rectangle+3);
        Require(right>left&&bottom>top,"FIELD rectangle must be nonempty: "+entry);
        return new[]{checked(L(4+i)+(int)(((long)left+right)/2)),checked(L(0x7D4+i)+(int)(((long)top+bottom)/2))};
    }
    internal void Begin(Sys4VmTrace pass)
    {
        Require(Current==Stage.NotStarted,"entry is one-shot");Current=Stage.Failed;
        try
        {
        Require(pass.ActiveScriptName=="FIELD.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284),"actual controllable FIELD boundary required");
        var point=ReadPartyPoint(vm);X=point[0];Y=point[1];trace=new RouteTrace(vm);click=new RouteTableClick("Party623",point,10,1,stageInput);
        Current=Stage.ClickingParty;Events.Add("live-FIELD-Party10:"+X+","+Y);click.Step(vm,trace,0,false);
        }
        catch{Current=Stage.Failed;Dispose();throw;}
    }
    internal bool Step(Sys4VmTrace pass)
    {
        if(Completed)return true;
        Require(Current is Stage.ClickingParty or Stage.AwaitParty,"controller is unavailable");
        try
        {
            Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal trace");
            if(CanonicalRoutePass570.IsEmptyShortSleepPoll(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass))return false;
            var active=!CanonicalRoutePass570.IsPassiveNarrativePoll(pass);
            if(active)Require(++passes<=4000,"Party entry administrative bound");
            click!.Step(vm,trace!,passes,active);
            if(click.Complete)Current=Stage.AwaitParty;
            if(pass.ActiveScriptName!="FELLOW.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xEC0))return false;
            Require(trace!.LastCall.TryGetValue(17527,out var call)&&field.TryGetInstruction(0xA0E4,out var expected)&&ReferenceEquals(call,expected),"FELLOW must be called by the actual FIELD Party branch");
            Require(trace.Ran(fellow,0),"actual prepared FELLOW executed");
            if(!click.Complete||vm.InputState.PhysicalLeftButtonDown)return false;
            Events.AddRange(click.Events);Events.Add("authored-FELLOW-first-input-loop");Current=Stage.Complete;Dispose();return true;
        }
        catch{Current=Stage.Failed;Dispose();throw;}
    }
    public void Dispose(){trace?.Detach();trace=null;if(Current is Stage.ClickingParty or Stage.AwaitParty)Current=Stage.Failed;}
}
}
