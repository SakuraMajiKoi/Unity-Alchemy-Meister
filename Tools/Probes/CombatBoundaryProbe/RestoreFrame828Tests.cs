using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreFrame828Tests
{
    internal static Sys4CanonicalRestoreProbe828.Result Run(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,string output)
    {
        var result=Sys4CanonicalRestoreProbe828.FirstFrame(session,preparation);var vm=session.Core.Vm;
        Record(session,preparation,result,output);return result;
    }
    internal static void Record(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,Sys4CanonicalRestoreProbe828.Result result,string output)
    {
        var vm=session.Core.Vm;
        bool duplicate=false;try{session.CreatePrivateRestoreOwner824(preparation);}catch(InvalidOperationException){duplicate=true;}
        if(!duplicate)throw new InvalidDataException("Duplicate private restore frame permit accepted.");
        var rgba=session.RestoreFirstFrame828.ToArray();
        if(rgba.Length!=checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4))throw new InvalidDataException("Missing native framebuffer witness.");
        File.WriteAllBytes(Path.Combine(output,"restore-first-frame828.rgba"),rgba);
        string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rgba)).ToLowerInvariant();
        File.WriteAllText(Path.Combine(output,"restore-first-frame828.json"),JsonSerializer.Serialize(new{width=Sys4CanonicalDeviceStack.Width,height=Sys4CanonicalDeviceStack.Height,
            length=rgba.Length,sha256=hash,scope="Same private owned backbuffer captured before successful native Present; no desktop/image synthesis/native visual oracle."}));
        File.WriteAllText(Path.Combine(output,"restore-frame824.json"),JsonSerializer.Serialize(new{status="PASS_FIRST_PRIVATE_COMPLETE_DRAW",result.Polls,result.Milliseconds,
            result.CompleteFrameCount,result.MaximumFrameMilliseconds,session.RestoreNativePresents827,vm.FrameCount,vm.NativeRestoreCallerDepth815,
            source=result.Trace.ActiveScriptName,result.Trace.StopOpcode,result.Trace.StopByteOffset,result.Trace.StopLabel,
            completeFrames=result.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset}),
            scope="Genuine selected save; synthetic canonical caller witness; same shared probe/VM/frame owner used by actual Unity. First owned framebuffer only; ordinary action/Title adoption/native visual/performance/persistence acceptance separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS828 shared private probe first native Present with complete owned framebuffer witness; ordinary interaction/actual Unity/native acceptance separate.");
    }
}
