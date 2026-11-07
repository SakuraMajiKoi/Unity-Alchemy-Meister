using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreStoryContinuation896Tests
{
    internal static void Run(Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,string output)
    {
        var r=Sys4CanonicalRestoreStoryAction896.Run(session,first,r=>File.WriteAllText(Path.Combine(output,"story896-costs.json"),JsonSerializer.Serialize(new{
            r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,r.Polls,r.Queued,r.Completed,r.Settled,frames=r.Samples.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Private guarded diagnostic native owner costs,not normalUnity/native/2s/C3 acceptance."})));
        if(r.After!=r.Before+1||!r.Settled||session.RestoreStoryGuard892!.Captures<3)
            throw new InvalidDataException("Story896: shared runtime did not verify one acknowledgement and fresh guarded outcome.");
        File.WriteAllText(Path.Combine(output,"story896-action.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_SHARED_RUNTIME_STORY_ACKNOWLEDGEMENT",r.Before,r.After,r.Outcome,r.Point,r.Queued,r.Completed,r.Settled,r.TextBefore,r.TextAfter,source=r.Trace.ActiveScriptName,r.Trace.StopOpcode,r.Trace.StopByteOffset,r.Trace.StopLabel,scope="Same canonical diagnostic helper intended for actualTitle;synthetic caller only. No Title/adoption/normaluser/native acceptance."}));
        Console.WriteLine("PASS896 shared canonical guarded dialogue acknowledgement/settled "+r.Outcome+";actualTitle pending");
    }
}
