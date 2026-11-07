using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreStoryFrame892Tests
{
    internal static void Run(string root,Sys4NativeLoadPreparation733 preparation,Sys4CanonicalSession session,string output,bool action893=false,bool canonical896=false)
    {
        var vm=preparation.Candidate;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Story892: "+why);}
        session.PrepareNativeRestoreStory892(preparation);
        var guard=session.RestoreStoryGuard892!;
        Check(guard.Prepared&&guard.Owns(session)&&vm.FrameCount==0,"opaque source preparation completes before any ordinary frame");
        Check(vm.OpaqueNativePresentation698?.Invoke()==true&&vm.SuppressVoiceForExternalCallPredicate?.Invoke(10225)==true&&session.Host.SuppressPhysicalRecords691?.Invoke()==true&&session.Cold.Images!.ExcludedPixelSource693?.Invoke(10225)==true,"all presentation/voice/pixel guards active");
        var black=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];guard.Capture(black);
        Check(black.Where((v,n)=>v!=(n%4==3?255:0)).Count()==0&&guard.Captures==1,"black evidence supplied independently of real framebuffer readback");
        bool refused=false;try{vm.StepFrame(1);}catch(InvalidOperationException){refused=true;}
        Check(refused,"public incomplete candidate still refuses normal execution");
        var files=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad814A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory));
        session.AttachNativeRestoreMovieFrame817(preparation,files);session.PrepareNativeRestoreFontRegion838();
        Sys4CanonicalRestoreProbe828.Result? result=null;
        try
        {
            result=Sys4CanonicalRestoreProbe828.FirstFrame(session,preparation,observed855:r=>result=r);
            Check(session.RestoreFirstFrame828.Span.SequenceEqual(black)&&guard.Captures>1,"first canonical Present commits only guarded black evidence");
            Check(vm.OpaqueNativePresentation698?.Invoke()==true&&session.RestoreMovieFrameLive817&&vm.NativeSaveCandidateIncomplete712,"first frame preserves quarantine and public adoption refusal");
            File.WriteAllText(Path.Combine(output,"story892-first.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_GUARDED_FIRST_FRAME_ONLY",checks,guard.HeaderPreparations,guard.Captures,vm.FrameCount,vm.OpaqueNativeTextReads698,source=result.Trace.ActiveScriptName,result.Trace.StopOpcode,result.Trace.StopByteOffset,result.Trace.StopLabel,scope="Black guarded first private Present only;no normal storypixels/voice or actualTitle/runtime adoption/input/gameplay acceptance."}));
            Console.WriteLine($"PASS892 guarded private story first frame:{checks}checks;no real scene capture/adoption");
            if(action893)RestoreStoryAction893Tests.Run(session,result,output);
            if(canonical896)RestoreStoryContinuation896Tests.Run(session,result,output);
        }
        finally
        {
            if(result!=null)File.WriteAllText(Path.Combine(output,"story892-costs.json"),JsonSerializer.Serialize(new{result.CompleteFrameCount,result.MaximumFrameMilliseconds,result.Milliseconds,frames=result.CompleteFrames.Select(s=>new{s.Poll,s.Presents,s.Milliseconds,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Private diagnostic complete-frame costs;not normal Unity/native/2s/C3 acceptance."}));
        }
    }
}
