using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreAction829Tests
{
    internal static void Run(Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,string output,GameSession? game831=null)
    {
        var r=Sys4CanonicalRestoreAction829.AdvanceOneDay(session,first,game831);
        if(!r.ClickComplete||!r.Settled||r.AfterDays!=r.BeforeDays+1||r.NewPresents<1)throw new InvalidDataException("Restored ordinary action did not produce its settled verified outcome.");
        var raw=session.RestoreFirstFrame828.ToArray();File.WriteAllBytes(Path.Combine(output,"restore-action829.rgba"),raw);
        File.WriteAllText(Path.Combine(output,"restore-action829.json"),JsonSerializer.Serialize(new{status="PASS_ORDINARY_RESTORED_TOWN_DAY_ACTION",r.BeforeDays,r.AfterDays,r.ClickComplete,r.Settled,r.NewPresents,
            r.Point,r.HitEntry,r.Polls,r.Milliseconds,r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.InputEvents,r.GameBacked831,r.InputOrdinals831,r.Continuations831,
            sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(raw)).ToLowerInvariant(),
            completeFrames=r.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset}),
            scope="Original Town save resumed in private canonical owner;ordinary authored one-day click,exact+1state and fresh ownedframe. Synthetic caller;actualUnity/adoption/native/performance/persistence separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS829 ordinary restored Town click advanced one day and produced a fresh native framebuffer; actual Title/adoption/native acceptance separate.");
    }
}
