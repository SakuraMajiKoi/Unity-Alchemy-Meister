#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Development-only verification of the independently prepared candidate before
// Title replacement. Uses the same VM/owner/presentation as ordinary gameplay.
internal static class Sys4CanonicalRestoreProbe828
{
    internal sealed class FrameSample
    {
        internal int Poll,Presents;internal double Milliseconds;internal bool AutomaticDraw;
        internal Sys4VmTrace Trace=null!;
    }
    internal sealed class Result
    {
        internal Sys4CanonicalGameSessionOwner Owner=null!;
        internal Sys4VmTrace Trace=null!;internal int Polls,CompleteFrameCount;internal double Milliseconds,MaximumFrameMilliseconds;
        internal readonly List<FrameSample> CompleteFrames=new();
    }
    internal static Result FirstFrame(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,Action? retireOwnedResources832=null,Action<Result>? observed855=null,Action<Sys4Vm>? heldSave945=null)
    {
        session.BeginNativeRestoreWitness828();
        var result=new Result{Owner=session.CreatePrivateRestoreOwner824(preparation,retireOwnedResources832)};
        var run=Stopwatch.StartNew();int before=session.RestoreNativePresents827;
        try
        {
        while(run.Elapsed.TotalSeconds<10) // bounded diagnostic deadline, not native timing
        {
            int poll=result.Polls++;var elapsed=Stopwatch.StartNew();
            var trace=result.Trace=result.Owner.StepFrame(100000);
            if(trace.StopLabel==Sys4Vm.NativeSaveCaptureLabel945)
            {
                if(heldSave945==null)throw new InvalidOperationException("Capture945 has no explicit staging observer;candidate stays unadopted.");
                heldSave945(session.Core.Vm);
                continue; // Held command is never a presentation/readiness point.
            }
            if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
                throw new InvalidOperationException("Private restore frame failed at "+trace.ActiveScriptName+"/"+trace.StopByteOffset+"/"+trace.StopOpcode+": "+trace.StopLabel);
            if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||Sys4CanonicalFrameHost.IsBlockedHostPass(trace))continue;
            if(session.RestoreNativePresents827==before&&trace.FrameExecutedInstructionCount==0&&trace.StopLabel=="native-short-sleep-pending")
            {Thread.Yield();continue;}
            var gate=result.Owner.PresentFrame();
            if(gate.HasValue)
            {
                double ms=elapsed.Elapsed.TotalMilliseconds;result.CompleteFrameCount++;result.MaximumFrameMilliseconds=Math.Max(result.MaximumFrameMilliseconds,ms);
                if(result.CompleteFrameCount<=64||ms>16.67||session.RestoreNativePresents827>before)
                    result.CompleteFrames.Add(new FrameSample{Poll=poll,Presents=session.RestoreNativePresents827-before,
                        Milliseconds=ms,AutomaticDraw=gate.Value.Drew,Trace=trace});
            }
            if(session.RestoreNativePresents827>before)
            {
                if(session.RestoreFirstFrame828.Length!=checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4))
                    throw new InvalidOperationException("Successful private Present has no complete canonical framebuffer witness.");
                result.Milliseconds=run.Elapsed.TotalMilliseconds;return result;
            }
            if(trace.StopReason==Sys4VmStopReason.Completed)throw new InvalidOperationException("Restored mode completed before a first frame.");
        }
        throw new TimeoutException("Private restore first Present deadline; no session replaced.");
        }
        finally{if(observed855!=null){if(result.Milliseconds==0)result.Milliseconds=run.Elapsed.TotalMilliseconds;observed855(result);}}
    }
}
}
