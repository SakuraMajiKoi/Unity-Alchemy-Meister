#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Input-only ordinary action on the independently reconstructed Town route.
// Authored day entry/geometry/state provenance: WorkshopMode674 and the existing
// canonical Workshop driver; no saved/gameplay value is written by this probe.
internal static class Sys4CanonicalRestoreAction829
{
    internal const uint ElapsedDays=0x3697;
    internal sealed class Result
    {
        internal int BeforeDays,AfterDays,Polls,CompleteFrameCount,NewPresents,HitEntry;
        internal double Milliseconds,MaximumFrameMilliseconds;internal bool ClickComplete,Settled,GameBacked831;
        internal int InputOrdinals831,Continuations831;
        internal int[] Point=Array.Empty<int>();internal Sys4VmTrace Trace=null!;
        internal readonly List<Sys4CanonicalRestoreProbe828.FrameSample> CompleteFrames=new();
        internal readonly List<string> InputEvents=new();
    }
    internal static Result AdvanceOneDay(Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,GameSession? game831=null)
    {
        var vm=session.Core.Vm;var owner=first.Owner;
        int G(uint i)=>vm.TryGetGlobalInteger(i,out var value)?value:throw new InvalidOperationException("Required restored town global unavailable: "+i.ToString("X"));
        int L(uint i)=>vm.TryGetLocalInteger(i,out var value)?value:throw new InvalidOperationException("Required authored town geometry unavailable: "+i.ToString("X"));
        if(!ReferenceEquals(owner.Vm,vm)||first.Trace.ActiveScriptName!="TOWN.BIN"||G(0)!=3||G(ElapsedDays)<0||G(ElapsedDays)>=30)
            throw new InvalidOperationException("One-day input requires its live restored Town and enabled authored day control.");
        if(game831!=null&&(!game831.HasCanonicalSession||!ReferenceEquals(game831.ActiveVm,vm)||!game831.CanonicalInteractiveLifetime))
            throw new InvalidOperationException("GameSession action requires this same private restored canonical owner.");
        var r=new Result{BeforeDays=G(ElapsedDays),GameBacked831=game831!=null};
        r.Point=CanonicalWorkshop674.Point(L,0,0xB,0xF,0x19F,0x203,0x267);
        var pending831=new Sys4InputSnapshot(true,false,false,false,r.Point[0],r.Point[1]);
        Action<Sys4InputSnapshot> apply831=game831==null?owner.ApplyInput:snapshot=>pending831=snapshot;
        var trace=new RouteTrace(vm);var click=new RouteTableClick("Restored Town one-day action",r.Point,0,1,apply831);
        var run=Stopwatch.StartNew();bool armed=false;int presentMark=0;
        try
        {
            click.Step(vm,trace,0,false);
            while(run.Elapsed.TotalSeconds<10) // diagnostic timeout, not native pacing
            {
                int poll=r.Polls++;var elapsed=Stopwatch.StartNew();Sys4VmTrace t;
                if(game831==null)t=owner.StepFrame(100000);
                else
                {
                    bool pending=game831.CanonicalWorkPending;int ordinal=game831.NativeInputOrdinal;
                    var tick=game831.Tick(pending?default:pending831);t=tick.Trace;
                    if(tick.Status!=GameTickStatus.Advanced||game831.NativeInputOrdinal!=ordinal+(pending?0:1))
                        throw new InvalidOperationException("Restored GameSession lost its ordinary host input/budget boundary.");
                }
                r.Trace=t;
                if(t.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                    throw new InvalidOperationException("Restored day action stopped at "+t.ActiveScriptName+"/"+t.StopByteOffset+"/"+t.StopOpcode+": "+t.StopLabel);
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t))continue;
                if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending"){Thread.Yield();continue;}
                var gate=game831==null?owner.PresentFrame():game831.PresentCanonicalFrame();
                if(gate.HasValue)
                {
                    double ms=elapsed.Elapsed.TotalMilliseconds;r.CompleteFrameCount++;r.MaximumFrameMilliseconds=Math.Max(r.MaximumFrameMilliseconds,ms);
                    if(r.CompleteFrameCount<=64||ms>16.67||armed&&session.RestoreNativePresents827>presentMark)
                        r.CompleteFrames.Add(new Sys4CanonicalRestoreProbe828.FrameSample{Poll=poll,Milliseconds=ms,Presents=session.RestoreNativePresents827,
                            AutomaticDraw=gate.Value.Drew,Trace=t});
                }
                click.Step(vm,trace,poll);r.AfterDays=G(ElapsedDays);
                if(r.AfterDays!=r.BeforeDays&&r.AfterDays!=r.BeforeDays+1)
                    throw new InvalidOperationException("One ordinary day action changed elapsed by an unexpected amount.");
                // A successful state mutation may first present an authored
                // white transition at21C. Outcome readiness is the existing
                // TownC8input boundary, after that blocking graphics wait.
                bool townReady=t.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xBAC)&&G(0)==3;
                if(!armed&&click.Complete&&r.AfterDays==r.BeforeDays+1&&townReady)
                {session.BeginNextNativeRestoreWitness829();presentMark=session.RestoreNativePresents827;armed=true;}
                else if(armed&&session.RestoreNativePresents827>presentMark&&session.RestoreFirstFrame828.Length>0&&townReady)
                {
                    r.ClickComplete=click.Complete;r.Settled=true;r.NewPresents=session.RestoreNativePresents827-presentMark;
                    r.HitEntry=vm.LastRectangleHitResult;r.Milliseconds=run.Elapsed.TotalMilliseconds;r.InputEvents.AddRange(click.Events);
                    r.InputOrdinals831=game831?.NativeInputOrdinal??0;r.Continuations831=game831?.CanonicalContinuationCount??0;return r;
                }
            }
            throw new TimeoutException("Restored one-day input/outcome deadline; no session replaced.");
        }
        finally
        {
            trace.Detach();
            // Successful GameSession input already consumed the release through
            // Tick. A failed diagnostic only releases held input for retirement.
            if(game831==null||!r.Settled)owner.ApplyInput(new Sys4InputSnapshot(true,false,false,false,r.Point[0],r.Point[1]));
        }
    }
}
}
