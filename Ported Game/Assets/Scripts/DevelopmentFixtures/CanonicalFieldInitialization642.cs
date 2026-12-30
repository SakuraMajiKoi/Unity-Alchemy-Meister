#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Drives the already verified authored route; does not tick, assign gameplay
// state, replace clocks, skip instructions or construct a second VM.
internal sealed class CanonicalFieldInitialization642:IDisposable
{
    private readonly Sys4CanonicalBootstrapClient client;
    private readonly Sys4NativeDeviceInput input;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private readonly bool accelerated;
    private readonly HashSet<int> cancelled=new HashSet<int>();
    private CanonicalFirstBattleRoute587? route;
    private int titleIdle,hoverCallback,x,y;
    private readonly bool creationReady974; // The Title profile of the player has enabled the creation of surfaces itself.
    private bool hoverStaged;
    private long opPublishedBefore;
    private bool opSeen;
    private readonly CanonicalDevelopmentReveal651? reveal;
    internal int RevealClicks=>reveal?.Clicks??0;
    internal bool Completed=>(debug!=null?debugStage==DebugStage.Complete:route?.Completed==true)&&reveal?.AwaitingCompletion!=true;
    internal string Stage=>debug!=null&&debugStage!=DebugStage.None?"Debug"+debugStage:route?.Current.ToString()??(hoverStaged?"TitleHover":"Opening");
    // 665 Debug Field Map (Doc/DebugFieldMap665.md): the same opening and verified New Game hover, then an ordinary press/release
    // whose TITLE selection dispatch is redirected once to the authored debug branch; completes at FIELD's first authored idle.
    private readonly Sys4CanonicalDebugFieldEntry.Variant? debug;
    private enum DebugStage { None, Press, Release, Running, Complete }
    private DebugStage debugStage;
    private int debugCallback,debugFieldIdle,debugAimPolls;
    // Authored events the found stage plays before FIELD idles (story scenario messages, AIM objective) use the ordinary route's
    // injected input choices: CanonicalMessageInput586 and the AIM press/latch(0x135@0x488/0x538)/release cycle, repeatable per event.
    private CanonicalMessageInput586? debugMessages;
    private Sys4Script? debugAim;
    private bool debugAimPressed,debugAimLatched,debugSubscribed,debugAimHeldReleased,debugAimAwaitExit;
    internal int DebugMessageClicks=>debugMessages?.Clicks??0;
    internal int DebugAimReleases{get;private set;}
    private void ObserveDebugInstruction(Sys4Script script,Sys4Instruction instruction)
    {
        if(debugAim!=null&&ReferenceEquals(script,debugAim)&&debugAimPressed&&!debugAimLatched&&instruction.Opcode==0x135&&instruction.ByteOffset is 0x488 or 0x538)
        {debugAimLatched=true;DebugEvents.Add("aim-instruction-latched");}
    }
    private void DetachDebug(){if(!debugSubscribed)return;client.Prepared.Core.Vm.ManagedInstruction-=ObserveDebugInstruction;debugSubscribed=false;}
    internal readonly List<string> DebugEvents=new();
    internal CanonicalFirstBattleRoute587? Route=>route;
    internal CanonicalFieldInitialization642(Sys4CanonicalBootstrapClient client,Sys4NativeDeviceInput input,Action<Sys4InputSnapshot> stageInput,bool accelerated,Sys4CanonicalDebugFieldEntry.Variant? debug=null,bool creation974=false)
    {creationReady974=creation974;this.debug=debug;this.client=client??throw new ArgumentNullException(nameof(client));this.input=input??throw new ArgumentNullException(nameof(input));this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));this.accelerated=accelerated;if(accelerated)reveal=new CanonicalDevelopmentReveal651(down=>input.QueueMouseMessage(0,down));}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical FIELD initialization: "+why);}
    internal void Observe(Sys4VmTrace trace)
    {
        if(Completed)return;
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
        var vm=client.Prepared.Core.Vm;var movies=client.Prepared.Movies!.Runtime;
        if(reveal!=null&&vm.NativeAdvText is Sys4NativeAdvText adv)
            reveal.Observe(trace.StopLabel,trace.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,input.MouseBinding(0));
        if(route!=null){route.Step(trace);return;}
        if(debugStage!=DebugStage.None){StepDebug(trace,vm);return;}
        if(!opSeen&&trace.ActiveScriptId!=client.Inputs.OpScriptResource)opPublishedBefore=movies.PublishedFrameCount;
        if(trace.ActiveScriptId==client.Inputs.OpScriptResource)opSeen=true;
        var opening=trace.ActiveScriptName=="LOGO.BIN"||trace.ActiveScriptId==client.Inputs.OpScriptResource;
        var canCancel=accelerated||trace.ActiveScriptId==client.Inputs.OpScriptResource&&movies.PublishedFrameCount>opPublishedBefore;
        if(opening&&canCancel&&trace.ActiveScriptId is int openingId&&trace.StopOpcode==0x20F&&!cancelled.Contains(openingId)&&
            (vm.NativeHostFlagsA5198&0x2000)!=0&&vm.NativeHostField635D8==0&&!movies.HasPendingHostWork&&client.Prepared.Wait.QueryMoviesPending())
        {
            Require(input.MouseBinding(0)==0,"authored modal left-button binding");
            input.QueueMouseMessage(0,true);cancelled.Add(openingId);
        }
        if(trace.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))return;
        int L(uint index)=>vm.TryGetLocalInteger(index,out var value)?value:throw new InvalidOperationException("Required TITLE local unavailable: "+index.ToString("X"));
        if(!hoverStaged)
        {
            if(++titleIdle<(accelerated?1:24))return;
            for(uint n=0x24;n<0x28;n++)Require(!vm.TryGetLocalInteger(n,out _),"TITLE inset remains authored unwritten zero");
            var h=new int[0x28];for(uint n=0;n<0x24;n++)h[n]=L(n);
            x=h[0]+((h[0x0c]-h[0x25])+(h[0x0d]-h[0x24]))/2;y=h[6]+((h[0x0e]-h[0x27])+(h[0x0f]-h[0x26]))/2;
            bool Inside(int n)=>x-h[n]>=h[0x0c+4*n]-h[0x25]&&x-h[n]<=h[0x0d+4*n]-h[0x24]&&y-h[6+n]>=h[0x0e+4*n]-h[0x27]&&y-h[6+n]<=h[0x0f+4*n]-h[0x26];
            Require(Inside(0),"authored New Game hover");for(var n=1;n<6;n++)Require(!Inside(n),"New Game hover excludes all other entries");
            stageInput(new Sys4InputSnapshot(true,false,false,false,x,y));hoverCallback=vm.TimerState.CallbackDispatchCount;hoverStaged=true;return;
        }
        if(vm.TimerState.CallbackDispatchCount<=hoverCallback)return;
        Require(L(0x39)==x&&L(0x3a)==y&&L(0x31)==0&&L(0x32)==0&&L(0x33)==0&&L(0x35)==0,"verified exclusive TITLE hover");
        if(debug!=null)
        {
            Require(!vm.InputState.PhysicalLeftButtonDown&&!vm.InputState.PhysicalRightButtonDown&&vm.InputState.HeldActionMask==0,"debug press begins with all buttons/actions up");
            stageInput(new Sys4InputSnapshot(true,true,false,false,x,y));debugCallback=vm.TimerState.CallbackDispatchCount;debugStage=DebugStage.Press;DebugEvents.Add("title-press-staged");return;
        }
        Require(client.Prepared.Closure.TryGetValue(17524,out var aim),"prepared AIM closure");
        route=new CanonicalFirstBattleRoute587(vm,input,client.Prepared.Closure.Values,aim!,()=>{if(!creationReady974)client.Prepared.Creator.EnableOnDemandKind0(()=>client.Prepared.Keys.Next());},stageInput,
            stopAtFirstField:true,startupIdlePasses:accelerated?1:64,firstMessagePendingPasses:accelerated?1:40,laterMessagePendingPasses:accelerated?1:2);
        route.BeginFromVerifiedTitleHover(trace,x,y);
    }
    private void StepDebug(Sys4VmTrace trace,Sys4Vm vm)
    {
        int Lz(uint index)=>vm.TryGetLocalInteger(index,out var value)?value:0;
        switch(debugStage)
        {
            case DebugStage.Press:
                if(trace.ActiveScriptName!="TITLE.BIN"||vm.TimerState.CallbackDispatchCount<=debugCallback)return;
                Require((Lz(0x35)&1)==1&&Lz(0x31)==0,"authored TITLE press latch required");
                // Arm the one-shot redirect only now: the release reaches the selection dispatch with L[33]=0 (New Game).
                var entry=Sys4CanonicalDebugFieldEntry.Of(debug!.Value);
                Require(client.Prepared.Closure.TryGetValue(Sys4CanonicalDebugFieldEntry.Title,out var title)&&client.Prepared.Closure.ContainsKey(entry.Script),"prepared TITLE and debug script");
                vm.ArmDevelopmentBranchRedirect(title!.Script,Sys4CanonicalDebugFieldEntry.Dispatch,entry.Branch);
                // The authored debug script creates surfaces (as GAMESTART does on the ordinary route).
                client.Prepared.Creator.EnableOnDemandKind0(()=>client.Prepared.Keys.Next());
                stageInput(new Sys4InputSnapshot(true,false,false,false,x,y));debugStage=DebugStage.Release;DebugEvents.Add("title-release-staged-redirect-armed");return;
            case DebugStage.Release:
                if(vm.DevelopmentRedirectArmed)
                {Require(trace.ActiveScriptName=="TITLE.BIN","release must stay in TITLE until the selection dispatch");return;}
                Require(vm.DevelopmentRedirectsTaken==1&&Lz(0x33)==0,"redirect taken from the New Game selection");
                debugMessages=new CanonicalMessageInput586(down=>{input.QueueMouseMessage(0,down);DebugEvents.Add(down?"message-edge-down":"message-edge-up");},accelerated?1:40,accelerated?1:2);
                Require(client.Prepared.Closure.TryGetValue(17524,out var aim),"prepared AIM closure");debugAim=aim!.Script;
                vm.ManagedInstruction+=ObserveDebugInstruction;debugSubscribed=true;
                debugStage=DebugStage.Running;DebugEvents.Add("debug-branch-entered");return;
            case DebugStage.Running:
                Require(vm.DevelopmentRedirectsTaken==1&&!vm.DevelopmentRedirectArmed,"single redirect");
                debugMessages!.Observe(trace);
                if(debug==Sys4CanonicalDebugFieldEntry.Variant.FullMap)
                {
                    if(trace.ActiveScriptName!="ALLMAP.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x1CB0))return;
                    Require(vm.TryGetGlobalInteger(0,out var mode)&&mode==2,"DEBUGAM authored Map Mode2");
                    Require(vm.DevelopmentMapSaveRefusals681>0,"explicit development native-save refusal reached before Map Mode input");
                    debugStage=DebugStage.Complete;DetachDebug();DebugEvents.Add("debug-full-map-idle mode=2 nativeSaveRefusals="+vm.DevelopmentMapSaveRefusals681);return;
                }
                if(trace.ActiveScriptName!="AIM.BIN")debugAimAwaitExit=false;
                if(trace.ActiveScriptName=="AIM.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x3fc))
                {
                    Require(++debugAimPolls<=20000,"AIM latch guard exceeded: L4="+Lz(4)+" L5="+Lz(5)+" left="+vm.InputState.PhysicalLeftButtonDown+" callbacks="+vm.TimerState.CallbackDispatchCount+" pressed="+debugAimPressed+" events="+string.Join(",",DebugEvents.Skip(Math.Max(0,DebugEvents.Count-8))));
                    // After a staged release AIM must observe the button up in its own 50 ms callback and exit; never re-press meanwhile.
                    if(debugAimAwaitExit)return;
                    vm.InputState.ReadPosition(out var ax,out var ay);
                    // A message edge left down (completed by another input) would hide the AIM press: release it first.
                    if(!debugAimPressed&&vm.InputState.PhysicalLeftButtonDown){if(!debugAimHeldReleased){input.QueueMouseMessage(0,false);debugAimHeldReleased=true;DebugEvents.Add("aim-held-left-released");}return;}
                    if(!debugAimPressed){debugAimHeldReleased=false;stageInput(new Sys4InputSnapshot(true,true,false,false,ax,ay));debugAimPressed=true;DebugEvents.Add("aim-press-staged");}
                    else if(debugAimLatched){stageInput(new Sys4InputSnapshot(true,false,false,false,ax,ay));debugAimPressed=debugAimLatched=false;debugAimAwaitExit=true;DebugAimReleases++;DebugEvents.Add("aim-release-staged");}
                    return;
                }
                if(trace.ActiveScriptName!="FIELD.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x5284))return;
                Require(!debugAimPressed,"FIELD idle with AIM press outstanding");
                if(debugFieldIdle==0)
                {
                    int G(uint key)=>vm.TryGetGlobalInteger(key,out var v)?v:0;
                    DebugEvents.Add("field-idle stage="+G(0x378B)+" labyrinth="+G(0x428E)+" floor="+G(0x428F)+" mode="+G(0x2A2DDF)+" money="+G(0x7EA39));
                }
                if(++debugFieldIdle>=(accelerated?1:64)){debugStage=DebugStage.Complete;DetachDebug();DebugEvents.Add("debug-field-idle messageClicks="+DebugMessageClicks+" aimReleases="+DebugAimReleases);}
                return;
        }
    }
    public void Dispose(){route?.Dispose();DetachDebug();}
}
}
