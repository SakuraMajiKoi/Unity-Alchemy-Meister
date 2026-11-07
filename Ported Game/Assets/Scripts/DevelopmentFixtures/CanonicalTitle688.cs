#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Input-only TITLE item5 diagnostic. No branch redirects/global writes, scene framebuffer/text/voice export.
internal sealed class CanonicalTitle688 : IDisposable
{
    private readonly Sys4CanonicalBootstrapClient client;
    private readonly Action<Sys4InputSnapshot> input;
    private int stage,x,y,callback;
    private bool scenarioSeen;
    internal bool Completed {get;private set;}
    internal string DiagnosticStage=>stage.ToString();
    internal CanonicalTitle688(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input)
    {this.client=client;this.input=input;client.Prepared.Core.Vm.ManagedInstruction+=Instruction;}
    private void Instruction(Sys4Script script,Sys4Instruction instruction)
    {
        // Mounted APPEND03 overrides the SCINIT event2800 entry. PlayerA's
        // successful parse/execution records $3$SC2800.BIN, resource50331649.
        var source=client.Inputs.Scripts.Find(script);
        if(source?.Identity.LogicalId=="$3$SC2800.BIN"&&source.Resource==50331649)scenarioSeen=true;
    }
    private static void Require(bool value,string why){if(!value)throw new InvalidOperationException("Title688: "+why);}
    internal void Observe(Sys4VmTrace trace)
    {
        if(Completed)return;
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
        var vm=client.Prepared.Core.Vm;
        if(stage==3)
        {
            if(!scenarioSeen||trace.StopOpcode!=0x72)return;
            Require(vm.TryGetGlobalInteger(0xFEC10,out var scenario)&&scenario==2800,"authored Extra Stories scenario2800");
            Completed=true;Dispose();return;
        }
        if(trace.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))return;
        int L(uint n)=>vm.TryGetLocalInteger(n,out var value)?value:throw new InvalidOperationException("Title688 native local unavailable");
        if(stage==0)
        {
            // TITLE728 native rectangle table: six entries; selection5, arrays0/6/C and unwritten inset24..27.
            for(uint n=0x24;n<0x28;n++)Require(!vm.TryGetLocalInteger(n,out _),"authored inset remains unwritten");
            x=L(5)+(L(0x20)+L(0x21))/2;y=L(11)+(L(0x22)+L(0x23))/2;
            callback=vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,false,false,false,x,y));stage=1;return;
        }
        if(vm.TimerState.CallbackDispatchCount<=callback)return;
        Require(L(0x31)==5,"authored pointer selection5");
        if(stage==1)
        {
            Require(L(0x32)==5&&L(0x35)==0,"exclusive hover, buttons up");
            callback=vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,true,false,false,x,y));stage=2;return;
        }
        Require((L(0x35)&1)==1,"native press latch");
        input(new Sys4InputSnapshot(true,false,false,false,x,y));stage=3;
    }
    public void Dispose()=>client.Prepared.Core.Vm.ManagedInstruction-=Instruction;
}
}
