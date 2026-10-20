#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Explicit development route, reusing the same prepared VM/input/closure and
// creation policy. The host remains sole tick/presentation/clock/lifetime owner.
internal sealed class CanonicalFirstBattleRoute587:IDisposable
{
    internal enum Stage { NotStarted, Startup, Start, FieldArrival, Battle, FieldIdle, Complete, Failed }
    private readonly Sys4Vm vm;
    private readonly Sys4NativeDeviceInput input;
    private readonly IEnumerable<Sys4ResolvedScript> closure;
    private readonly Sys4ResolvedScript aim;
    private readonly Action enableCreation;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private readonly Func<int>? callbacks,transitionFrames;
    private readonly Func<uint>? flags;
    private RouteTrace? trace;
    private bool disposed;
    private readonly bool stopAtFirstField;
    private readonly int firstMessagePendingPasses,laterMessagePendingPasses;
    internal CanonicalStartupRoute583 Startup{get;}
    internal CanonicalGameStartRoute585? Start{get;private set;}
    internal CanonicalFieldArrival586? Arrival{get;private set;}
    internal CanonicalFieldBattleRoute? Battle{get;private set;}
    internal Stage Current{get;private set;}
    internal int BattlePasses{get;private set;}internal int FieldIdlePasses{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal bool HasSubscription=>trace!=null||Arrival?.SubscriptionActive==true;
    internal CanonicalFirstBattleRoute587(Sys4Vm vm,Sys4NativeDeviceInput input,IEnumerable<Sys4ResolvedScript> closure,Sys4ResolvedScript aim,
        Action enableCreation,Action<Sys4InputSnapshot> stageInput,Func<int>? callbacks=null,Func<uint>? flags=null,Func<int>? transitionFrames=null,bool stopAtFirstField=false,int startupIdlePasses=64,int firstMessagePendingPasses=40,int laterMessagePendingPasses=2)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));this.input=input??throw new ArgumentNullException(nameof(input));
        this.closure=closure??throw new ArgumentNullException(nameof(closure));this.aim=aim??throw new ArgumentNullException(nameof(aim));
        this.enableCreation=enableCreation??throw new ArgumentNullException(nameof(enableCreation));this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));
        this.callbacks=callbacks;this.flags=flags;this.transitionFrames=transitionFrames;
        this.stopAtFirstField=stopAtFirstField;
        this.firstMessagePendingPasses=firstMessagePendingPasses;this.laterMessagePendingPasses=laterMessagePendingPasses;
        Startup=new(vm,stageInput,4000,callbacks,flags,transitionFrames,startupIdlePasses);
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException("FirstBattle587: "+message);}
    internal void BeginFromVerifiedTitleHover(Sys4VmTrace trace,int x,int y)
    {
        Require(!disposed&&Current==Stage.NotStarted,"controller start is one-shot or disposed");Current=Stage.Failed;
        Startup.BeginFromVerifiedTitleHover(trace,x,y);Current=Stage.Startup;
    }
    internal bool Step(Sys4VmTrace pass)
    {
        if(Completed)return true;
        Require(!disposed&&Current is not (Stage.NotStarted or Stage.Failed),"controller unavailable or failed");
        try{return StepCore(pass);}catch{Current=Stage.Failed;Detach();throw;}
    }
    private bool StepCore(Sys4VmTrace pass)
    {
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal trace");
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass))return false;
        switch(Current)
        {
            case Stage.Startup:
                if(Startup.Step(pass))
                {
                    Start=new(vm,stageInput,enableCreation,4000,16,callbacks,flags);
                    Start.BeginFromVerifiedMenu(Startup,pass);Current=Stage.Start;
                }
                return false;
            case Stage.Start:
                if(Start!.Step(pass))
                {
                    Arrival=new(vm,aim,stageInput,down=>input.QueueMouseMessage(0,down),flags,transitionFrames,firstMessagePendingPasses,laterMessagePendingPasses);
                    Arrival.BeginFromStartRequest(Start,pass);Current=Stage.FieldArrival;
                }
                return false;
            case Stage.FieldArrival:
                if(Arrival!.Step(pass))
                {
                    if(stopAtFirstField){Current=Stage.Complete;Detach();return true;}
                    trace=new RouteTrace(vm);Battle=new(vm,trace,input,closure,stageInput,countPassiveWaits:false);BattlePasses=Arrival.ContinuationPasses;
                    Current=Stage.Battle;Battle.Step(pass,BattlePasses); // old phase17 starts route on this same FIELD pass
                }
                return false;
            case Stage.Battle:
                if(!CanonicalRoutePass570.IsPassiveNarrativePoll(pass))Require(++BattlePasses<=120000,"battle continuation administrative guard exceeded");
                Arrival!.Messages.Observe(pass);
                if(Battle!.Step(pass,BattlePasses)){trace!.Detach();trace=null;Current=Stage.FieldIdle;}
                return false;
            case Stage.FieldIdle:
                if(CanonicalRoutePass570.IsPassiveNarrativePoll(pass))return false;
                Require(pass.ActiveScriptName=="FIELD.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284),"postbattle authored FIELD idle required");
                if(++FieldIdlePasses==64){Current=Stage.Complete;Detach();return true;}
                return false;
            default:throw new InvalidOperationException("Unexpected first battle fixture stage.");
        }
    }
    private void Detach(){Arrival?.Dispose();trace?.Detach();trace=null;}
    public void Dispose(){if(disposed)return;disposed=true;Detach();}
}
}
