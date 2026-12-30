#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Kamidori.Scripting
{
// 974: the end of a replaced session's device, behind the first frames of the new session.
// Nearly all of its duration is the release of several hundred pictures, and in one piece it holds up a frame of another device. So each step
// gives up at most StepBytes of them: a one-pixel picture under the same key takes the place of the old one, which the library then releases.
// The device itself goes last, with only small pictures left. Between two steps the device thread does what else is asked of it.
// Nothing of a retired session is read any more, so no pixel of a living one can change.
internal static partial class Sys4RasterDevices971
{
    internal static bool DiagnosticWhole974;internal static int Steps974,Joined974;internal static double WorstStepMilliseconds974,LastStepMilliseconds974; // diagnostics
    private static readonly List<ManualResetEventSlim> ending974=new();private static volatile bool hurry974;
    private static readonly byte[] pixel974=new byte[4];
    private static readonly List<System.Threading.Tasks.Task> others974=new();
    // Also during a handover: what only waits for the end of a retired session's helper processes. The old device ends after it, as before.
    // False: no handover is running; the caller waits itself.
    internal static bool After974(System.Threading.Tasks.Task ending)
    {if(handover<=0||DiagnosticWhole974)return false;lock(gate)others974.Add(ending);return true;}
    internal static bool After974(Action ending)
    {if(handover<=0||DiagnosticWhole974)return false;return After974(System.Threading.Tasks.Task.Run(ending));}
    private static void EndInSteps974(Device device,Device? owner,IReadOnlyCollection<(ulong Native,long Bytes)>? pictures,Action last)
    {
        var rest=new Queue<(ulong Native,long Bytes)>();
        if(!DiagnosticWhole974){if(owner!=null)foreach(var p in owner.Left974())rest.Enqueue(p);if(pictures!=null)foreach(var p in pictures)rest.Enqueue(p);}
        int steps=0;System.Threading.Tasks.Task[] before;lock(gate)before=others974.ToArray();
        void Step()
        {
            foreach(var other in before)if(!other.IsCompleted&&!hurry974){Thread.Sleep(1);Post(Step);return;}
            var watch=Stopwatch.StartNew();bool good=true;
            if(!hurry974)for(long bytes=0;good&&rest.Count!=0&&bytes<StepBytes;)
            {var p=rest.Dequeue();bytes+=p.Bytes;good=Sys4PreparedTargetRaster.PrepareNative971(device.Context,p.Native,1,1,0,pixel974);}
            else rest.Clear(); // somebody waits: all at once is the shortest
            if(!good)rest.Clear(); // the end of the device releases whatever is left
            if(rest.Count==0){last();LastStepMilliseconds974=watch.Elapsed.TotalMilliseconds;return;}
            Steps974++;WorstStepMilliseconds974=Math.Max(WorstStepMilliseconds974,watch.Elapsed.TotalMilliseconds);
            if((++steps&3)==0)Thread.Sleep(1);Post(Step); // a sleep is up to 16 ms long, so not after every step
        }
        Post(Step);
    }
    // The next retirement, and so the end of the process, first waits for every device that is still ending.
    private static void JoinEnding974()
    {
        ManualResetEventSlim[] waiting;System.Threading.Tasks.Task[] others;lock(gate){waiting=ending974.ToArray();ending974.Clear();others=others974.ToArray();others974.Clear();}
        // First the helpers, then the devices; a failure is told after everything was waited for.
        Exception? failure=null;
        foreach(var other in others)
            try{if(!other.ContinueWith(_=>{}).Wait(DeadlineMilliseconds))throw new TimeoutException("Owned movie retirement deadline");other.GetAwaiter().GetResult();}
            catch(Exception e){failure??=e;}
        hurry974=true;try{foreach(var done in waiting){Join(done);Joined974++;}}finally{hurry974=false;}
        if(failure!=null)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
}
