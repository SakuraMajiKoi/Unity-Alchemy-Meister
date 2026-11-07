#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Input-only private diagnostic, shared by the authentic-save probe and the
// actual Title integration. It changes no VM/gameplay values or input bindings.
internal static class Sys4CanonicalRestoreStoryAction896
{
    internal sealed class Result
    {
        internal int Before,After,TextBefore,TextAfter,Polls,CompleteFrameCount;
        internal int[] Point=Array.Empty<int>();
        internal bool Queued,Completed,Settled;
        internal string Outcome="";
        internal double Milliseconds,MaximumFrameMilliseconds;
        internal Sys4VmTrace Trace=null!;
        internal readonly List<Sys4CanonicalRestoreProbe828.FrameSample> Samples=new();
    }
    internal static int[] FindDialoguePoint897(Sys4Vm vm)
    {
        for(int y=0;y<Sys4CanonicalDeviceStack.Height;y++)
            for(int x=0;x<Sys4CanonicalDeviceStack.Width;x++)
                if(vm.MouseRegionState.Regions.All(region=>x<region.X||x>region.Right||y<region.Y||y>region.Bottom))return new[]{x,y};
        throw new InvalidOperationException("No authored-control-free dialogue click point.");
    }
    internal static Result Run(Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,Action<Result>? observed=null,GameSession? game897=null)
    {
        var vm=session.Core.Vm;var guard=session.RestoreStoryGuard892;var owner=first.Owner;
        if(guard?.Owns(session)!=true||!ReferenceEquals(owner.Vm,vm)||vm.FrameCount==0)
            throw new InvalidOperationException("Story continuation requires the same guarded private first-frame owner.");
        if(game897!=null&&(!game897.HasCanonicalSession||!ReferenceEquals(game897.ActiveVm,vm)||!game897.CanonicalInteractiveLifetime))
            throw new InvalidOperationException("Story continuation requires the same interactive GameSession.");
        var choice=session.Closure.Values.Single(s=>s.LogicalId=="BUNKI.BIN").Script;
        if(!choice.TryGetInstruction(0xCC8,out var choiceWait)||choiceWait.Opcode!=0xC8)
            throw new InvalidOperationException("Story choice helper differs from the canonical authored wait.");
        var r=new Result{Before=vm.NativeMessageWaitCompletions,TextBefore=vm.OpaqueNativeTextReads698,Trace=first.Trace};
        r.Point=FindDialoguePoint897(vm);
        var idle=new Sys4InputSnapshot(true,false,false,false,r.Point[0],r.Point[1]);owner.ApplyInput(idle);
        var run=Stopwatch.StartNew();
        try
        {
            while(run.Elapsed.TotalSeconds<10) // diagnostic deadline,not native pacing
            {
                int poll=r.Polls++;var elapsed=Stopwatch.StartNew();Sys4VmTrace trace;
                if(game897==null)trace=owner.StepFrame(100000);
                else
                {
                    bool pending=game897.CanonicalWorkPending;int ordinal=game897.NativeInputOrdinal;
                    // Same production capture/admission path as the restored
                    // Unity view. Neutral release clears entering-confirm
                    // suppression before a later independently queued click.
                    var snapshot=pending?default:session.RestoreInputBridge834?.Observe(idle)??idle;
                    var tick=game897.Tick(snapshot);trace=tick.Trace;
                    if(tick.Status!=GameTickStatus.Advanced||game897.NativeInputOrdinal!=ordinal+(pending?0:1))
                        throw new InvalidOperationException("Story GameSession input/budget boundary changed: status="+tick.Status+
                            " ordinal="+ordinal+"->"+game897.NativeInputOrdinal+" pending="+pending+" source="+trace.ActiveScriptName+
                            " reason="+trace.StopReason+" opcode="+trace.StopOpcode.ToString("X")+" byte="+trace.StopByteOffset+" resume="+trace.ResumeByteOffset);
                }
                r.Trace=trace;
                if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                    throw new InvalidOperationException("Story continuation stopped: "+trace.ActiveScriptName+"/"+trace.StopByteOffset+"/"+trace.StopOpcode+"/"+trace.StopLabel);
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace))continue;
                if(Sys4CanonicalFrameHost.IsBlockedHostPass(trace)){Thread.Sleep(1);continue;}
                var gate=game897==null?owner.PresentFrame():game897.PresentCanonicalFrame();
                if(gate.HasValue)
                {
                    double ms=elapsed.Elapsed.TotalMilliseconds;r.CompleteFrameCount++;r.MaximumFrameMilliseconds=Math.Max(r.MaximumFrameMilliseconds,ms);
                    if(r.CompleteFrameCount<=64||ms>16.67)r.Samples.Add(new Sys4CanonicalRestoreProbe828.FrameSample{
                        Poll=poll,Milliseconds=ms,Presents=session.RestoreNativePresents827,AutomaticDraw=gate.Value.Drew,Trace=trace});
                }
                if(!r.Queued&&trace.StopLabel=="native-message-wait-pending")
                {
                    if(vm.NativeMessageWaitCompletions!=r.Before||vm.MouseRegionState.ActiveRegionIndex!=-1)
                        throw new InvalidOperationException("Story dialogue wait/input region differs from the observed boundary.");
                    // Complete owned mouse event pair:the captured native
                    // down/up setting chooses its edge. No virtual action mask.
                    session.RestoreDeviceInput788!.QueueMouseMessage(0,true);session.RestoreDeviceInput788.QueueMouseMessage(0,false);
                    r.Queued=true;session.BeginNextNativeRestoreWitness829();
                }
                r.After=vm.NativeMessageWaitCompletions;r.TextAfter=vm.OpaqueNativeTextReads698;
                if(r.Queued&&r.After==r.Before+1)r.Completed=true;
                if(r.After>r.Before+1)throw new InvalidOperationException("One story click acknowledged multiple messages.");
                bool dialogue=r.TextAfter>r.TextBefore&&trace.StopLabel=="native-message-wait-pending";
                bool choices=trace.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,choiceWait.ByteOffset);
                if(r.Completed&&(dialogue||choices)&&session.RestoreFirstFrame828.Length>0)
                {r.Settled=true;r.Outcome=choices?"authored-choice-wait":"next-dialogue-wait";break;}
                Thread.Sleep(1); // bounded host driver polling,not a native timer
            }
            if(!r.Queued||!r.Completed||!r.Settled)
                throw new TimeoutException("Story continuation deadline: "+r.Trace.ActiveScriptName+"/"+r.Trace.StopByteOffset+"/"+r.Trace.StopOpcode+"/"+r.Trace.StopLabel);
            if(!guard.Owns(session)||vm.OpaqueNativePresentation698?.Invoke()!=true||!vm.NativeSaveCandidateIncomplete712)
                throw new InvalidOperationException("Story continuation changed quarantine/public adoption guards.");
            return r;
        }
        finally{r.Milliseconds=run.Elapsed.TotalMilliseconds;if(game897==null||!r.Settled)owner.ApplyInput(idle);observed?.Invoke(r);}
    }
}
}
