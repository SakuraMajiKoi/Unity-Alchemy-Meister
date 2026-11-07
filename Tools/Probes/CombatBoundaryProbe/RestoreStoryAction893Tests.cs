using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
internal static class RestoreStoryAction893Tests
{
    internal static void Run(Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,string output)
    {
        var vm=session.Core.Vm;var guard=session.RestoreStoryGuard892!;var owner=first.Owner;
        int before=vm.NativeMessageWaitCompletions,textBefore=vm.OpaqueNativeTextReads698;
        // Existing canonical choice drivers use this authored BUNKI wait.
        // Validate it against this effective prepared helper before reuse.
        var choice=session.Closure.Values.Single(s=>s.LogicalId=="BUNKI.BIN").Script;
        if(!choice.TryGetInstruction(0xCC8,out var choiceWait)||choiceWait.Opcode!=0xC8)
            throw new InvalidDataException("Story893: prepared choice helper differs from the established authored wait.");
        int[]? point=null;
        // Conservative outside-of-all-controls selection from actual authored
        // rectangles and viewport geometry. No screenshot-derived coordinate.
        for(int y=0;y<Sys4CanonicalDeviceStack.Height&&point==null;y++)
            for(int x=0;x<Sys4CanonicalDeviceStack.Width;x++)
                if(vm.MouseRegionState.Regions.All(r=>x<r.X||x>r.Right||y<r.Y||y>r.Bottom)){point=new[]{x,y};break;}
        if(point==null)throw new InvalidDataException("Story893: no authored-control-free dialogue click point.");
        var idle=new Sys4InputSnapshot(true,false,false,false,point[0],point[1]);owner.ApplyInput(idle);
        var run=Stopwatch.StartNew();int polls=0,complete=0;double maximum=0;bool queued=false,completed=false,settled=false;string outcome="";
        var samples=new List<object>();var events=new List<string>();Sys4VmTrace trace=first.Trace;
        try
        {
            while(run.Elapsed.TotalSeconds<10)
            {
                int poll=polls++;var elapsed=Stopwatch.StartNew();trace=owner.StepFrame(100000);
                if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                    throw new InvalidDataException("Story893 continuation stopped: "+trace.ActiveScriptName+"/"+trace.StopByteOffset+"/"+trace.StopOpcode+"/"+trace.StopLabel);
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace))continue;
                // Diagnostic host polling cadence, not a native timer/default.
                // Avoid millions of unchanged async-wait polls exhausting the
                // recording bound;do not widen the journal or delay budgets.
                if(Sys4CanonicalFrameHost.IsBlockedHostPass(trace)){Thread.Sleep(1);continue;}
                var gate=owner.PresentFrame();
                if(gate.HasValue)
                {
                    double ms=elapsed.Elapsed.TotalMilliseconds;complete++;maximum=Math.Max(maximum,ms);
                    if(complete<=64||ms>16.67)samples.Add(new{poll,ms,source=trace.ActiveScriptName,trace.StopOpcode,trace.StopByteOffset,trace.StopLabel});
                }
                if(!queued&&trace.StopLabel=="native-message-wait-pending")
                {
                    if(vm.NativeMessageWaitCompletions!=before||vm.MouseRegionState.ActiveRegionIndex!=-1)
                        throw new InvalidDataException("Story893: dialogue wait/input region is not the observed unacknowledged boundary.");
                    // A complete physical-button event pair at the owned input
                    // receiver. Its configured down/up policy selects the edge;
                    // no callback/action mask, VM state or binding is injected.
                    session.RestoreDeviceInput788!.QueueMouseMessage(0,true);session.RestoreDeviceInput788.QueueMouseMessage(0,false);
                    events.Add("owned-left-down");events.Add("owned-left-up");queued=true;
                    session.BeginNextNativeRestoreWitness829();
                }
                if(queued&&vm.NativeMessageWaitCompletions==before+1)completed=true;
                if(vm.NativeMessageWaitCompletions>before+1)throw new InvalidDataException("Story893: one click acknowledged multiple messages.");
                bool dialogue=vm.OpaqueNativeTextReads698>textBefore&&trace.StopLabel=="native-message-wait-pending";
                bool choices=trace.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,choiceWait.ByteOffset);
                if(completed&&(dialogue||choices)&&session.RestoreFirstFrame828.Length>0)
                {settled=true;outcome=choices?"authored-choice-wait":"next-dialogue-wait";break;}
                Thread.Sleep(1);
            }
            if(!queued||!completed||!settled)throw new TimeoutException("Story893: ordinary dialogue acknowledgement/next-wait deadline at "+trace.ActiveScriptName+"/"+trace.StopByteOffset+"/"+trace.StopOpcode+"/"+trace.StopLabel);
            if(!guard.Owns(session)||vm.OpaqueNativePresentation698?.Invoke()!=true||!vm.NativeSaveCandidateIncomplete712)
                throw new InvalidDataException("Story893: presentation/public adoption guard changed.");
            File.WriteAllText(Path.Combine(output,"story893-action.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_GUARDED_DIALOGUE_ACKNOWLEDGEMENT",queued,completed,settled,outcome,point,before,after=vm.NativeMessageWaitCompletions,textBefore,textAfter=vm.OpaqueNativeTextReads698,guard.Captures,events,source=trace.ActiveScriptName,trace.StopOpcode,trace.StopByteOffset,trace.StopLabel,scope="One native owned dialogue click advances to next authored dialogue/choice wait with opaque/voice-suppressed/black presentation. Synthetic caller/private owner;not actualTitle/normalUnityGameSession/adoption/native/user acceptance."}));
            Console.WriteLine("PASS893 guarded restored story ordinary dialogue click/"+outcome+";private synthetic caller only");
        }
        finally
        {
            owner.ApplyInput(idle);
            File.WriteAllText(Path.Combine(output,"story893-costs.json"),JsonSerializer.Serialize(new{complete,maximum,polls,milliseconds=run.Elapsed.TotalMilliseconds,samples,queued,completed,settled,outcome,last=new{trace.ActiveScriptName,trace.StopOpcode,trace.StopByteOffset,trace.StopLabel},scope="Complete private diagnostic passes,not normal Unity/native/2s/C3 acceptance;all measured slow samples retained."}));
        }
    }
}
