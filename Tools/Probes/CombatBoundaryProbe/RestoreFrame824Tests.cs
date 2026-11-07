using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreFrame824Tests
{
    internal static void Run(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,string output)
    {
        var vm=session.Core.Vm;
        var initialGate=new{vm.SceneControlState.NativeField9D73C,vm.SceneControlState.Opcode21BWriteCount,
            vm.SceneControlState.Opcode21BTrueWriteCount,vm.SceneControlState.Opcode21BFalseWriteCount,
            vm.NativeHostFlagsA5198,vm.NativeHostField635D8,session.Core.Manager.DirtyB574};
        var sourceControlSites=preparation.Sources.Select(source=>new{source.Id,source.LogicalId,source.Sha256,
            sites=preparation.ReadPinnedSource788(source.LogicalId).Instructions.Where(i=>i.Opcode==0x21b).Select(i=>new{i.ByteOffset,args=i.Arguments.Select(a=>new{a.Type,a.RawValue})}).ToArray()}).ToArray();
        session.BeginNativeRestoreWitness828();
        var owner=session.CreatePrivateRestoreOwner824(preparation);
        int initialPresents=session.RestoreNativePresents827;
        bool duplicate=false;try{session.CreatePrivateRestoreOwner824(preparation);}catch(InvalidOperationException){duplicate=true;}
        if(!duplicate)throw new InvalidDataException("Duplicate private restore frame permit accepted.");
        var firstPasses=new List<object>();var lastPasses=new Queue<object>();var complete=new List<object>();
        int passCount=0,completeCount=0;double completeMaximum=0;var reasons=new Dictionary<string,int>();
        string status="BOUNDED_NOT_READY";Sys4VmTrace? last=null;bool drew=false;
        var run=Stopwatch.StartNew();
        try
        {
            // Host diagnostic limits, not native pacing/frame constants.
            for(int pass=0;run.Elapsed.TotalSeconds<10;pass++)
            {
                var elapsed=Stopwatch.StartNew();last=owner.StepFrame(100000);
                bool budget=Sys4CanonicalFrameHost.IsInstructionBudgetPass(last),blocked=Sys4CanonicalFrameHost.IsBlockedHostPass(last);
                passCount++;var key=last.ActiveScriptName+":"+last.StopByteOffset+":"+last.StopLabel;
                reasons[key]=reasons.GetValueOrDefault(key)+1;
                object observation=new{pass,last.ActiveScriptName,last.StopReason,last.StopOpcode,last.StopByteOffset,last.StopLabel,last.FrameExecutedInstructionCount,budget,blocked};
                if(firstPasses.Count<16)firstPasses.Add(observation);
                lastPasses.Enqueue(observation);if(lastPasses.Count>64)lastPasses.Dequeue();
                if(last.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
                {status="FIRST_CONCRETE_RUNTIME_FAILURE";break;}
                // An empty poll of the owned authored-sleep worker is not a
                // fresh drawing pass. Cooperate with that worker; do not age a
                // clock, invent a sleep duration or exhaust a CPU-speed count.
                bool authoredPresent=session.RestoreNativePresents827>initialPresents;
                if(!authoredPresent&&last.FrameExecutedInstructionCount==0&&last.StopLabel=="native-short-sleep-pending")
                {System.Threading.Thread.Yield();continue;}
                if(budget||blocked)continue; // never publish partial instruction work
                var frame=owner.PresentFrame();
                if(frame.HasValue)
                {
                    double milliseconds=elapsed.Elapsed.TotalMilliseconds;completeCount++;completeMaximum=Math.Max(completeMaximum,milliseconds);
                    // Retain every >16.67ms sample and a bounded fast prefix.
                    if(completeCount<=32||milliseconds>16.67||frame.Value.Drew||authoredPresent)
                        complete.Add(new{pass,milliseconds,frame.Value.Prepared,frame.Value.Requested,frame.Value.Drew,frame.Value.Dirty,authoredPresent,
                            session.RestoreNativePresents827,
                            vm.SceneControlState.NativeField9D73C,vm.NativeHostFlagsA5198,vm.NativeHostField635D8});
                    if(frame.Value.Drew||authoredPresent){status="PASS_FIRST_PRIVATE_COMPLETE_DRAW";drew=true;break;}
                }
                if(last.StopReason==Sys4VmStopReason.Completed){status="UNEXPECTED_SCRIPT_COMPLETION";break;}
            }
        }
        finally
        {
            File.WriteAllText(Path.Combine(output,"restore-frame824.json"),JsonSerializer.Serialize(new{status,drew,vm.FrameCount,vm.NativeRestoreCallerDepth815,
                initialGate,sourceControlSites,initialPresents,session.RestoreNativePresents827,passCount,reasons,firstPasses,lastPasses,completeCount,completeMaximum,
                completeFrames=complete,finalGate=new{vm.SceneControlState.NativeField9D73C,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,session.Core.Manager.DirtyB574},milliseconds=run.Elapsed.TotalMilliseconds,
                scope="Genuine selected save; synthetic canonical caller witness; same canonical VM/frame owner/private graphics/Sound/recorded clock. No Title adoption, ordinary action, native visual/performance/persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        }
        if(!drew)throw new InvalidDataException("Private restore frame824 "+status+" at "+last?.ActiveScriptName+"/"+last?.StopByteOffset+"/"+last?.StopOpcode+": "+last?.StopLabel);
        var rgba=session.RestoreFirstFrame828.ToArray();
        if(rgba.Length!=checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4))throw new InvalidDataException("Missing native framebuffer witness.");
        File.WriteAllBytes(Path.Combine(output,"restore-first-frame828.rgba"),rgba);
        File.WriteAllText(Path.Combine(output,"restore-first-frame828.json"),JsonSerializer.Serialize(new{width=Sys4CanonicalDeviceStack.Width,height=Sys4CanonicalDeviceStack.Height,
            length=rgba.Length,sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rgba)).ToLowerInvariant(),
            scope="Same private owned backbuffer captured before successful native Present; no desktop/image synthesis/native visual oracle."}));
        Console.WriteLine("PASS824 first private complete draw; ordinary action/actual Unity/native acceptance still separate.");
    }
}
