#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static bool titleRestore790Requested;
    private static Sys4NativeInitializationResult718 ContinuePrivateRestore790(Sys4NativeLoadBoundary737 boundary,Sys4CanonicalSoundHost sound,Sys4CanonicalRuntimeFiles files817)
    {
        boundary.RequireCallerUnchanged();
        bool join831=Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-title-restore831-test")>=0;
        var game831=join831?Sys4CanonicalRestoreGame831.Create(boundary.Preparation,100000):null;
        var timing=new Sys4NativeTimingHost();
        try
        {
            if(!timing.Ready.Wait(5000))throw new TimeoutException("Private restore Timing readiness timed out.");
            var packet=timing.RecordRawData770(0,boundary.Runtime788.Time);
            var preparation=boundary.Preparation;var vm=preparation.Candidate;
            using(var session=Sys4CanonicalSession.CreateNativeRestore788(preparation,boundary.Runtime788,packet.Clock,sound,boundary.CallerAudio,()=>game831?.NativeInputOrdinal??0,
                catalog793:client.Catalog?.CreateInputs()??throw new InvalidOperationException("Actual Title catalog inputs unavailable."),
                observedCatalog794:client.Prepared.Fonts?.Catalog.Capture794(64*1024*1024)??throw new InvalidOperationException("Actual Title catalog unavailable."),prepareContinuation820:true))
            {
                var prefix=preparation.RunAdmittedPrefix(sound,session.RestoreGraphics788!,64,4096);
                if(prefix.Stop!=Sys4NativeInitializationStop718.UnadmittedAudio||prefix.Opcode!=0xb7)
                    throw new InvalidOperationException("Default restoration prefix lost its B7 guard.");
                var callback=vm.RunNativeRestoreShared790(session,1024,4096);
                if(callback.Stop!=Sys4NativeInitializationStop718.ReturnBoundary||callback.Opcode!=2)
                    throw new InvalidOperationException("Private callback did not reach authored return: "+callback.ByteOffset+"/"+callback.Opcode);
                preparation.CompleteCallback788(vm.TimerState.RecordedClock!);
                var entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);
                int sourceSteps792=entry.Executed;
                while(entry.Stop==Sys4NativeInitializationStop718.Budget&&sourceSteps792<1000000)
                {entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);sourceSteps792+=entry.Executed;}
                if(entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806)
                {vm.StageNativeRestoreCallers815(session);session.AttachNativeRestoreMovieFrame817(preparation,files817);}
                int initialResets829=session.Cold.AdvLayouts.BlockResetCount;
                UnityEngine.Debug.Log("CANONICAL_RESTORE829_INIT blockResets="+initialResets829+" beforeOrdinary=True guarded=True adoption=False");
                var frame828=Sys4CanonicalRestoreProbe828.FirstFrame(session,preparation);
                boundary.RequireCallerUnchanged();
                var pixels828=session.RestoreFirstFrame828.ToArray();string frameSha828;
                using(var sha=System.Security.Cryptography.SHA256.Create())frameSha828=BitConverter.ToString(sha.ComputeHash(pixels828)).Replace("-","").ToLowerInvariant();
                if(reportDirectory.Length!=0)
                {
                    using var file828=new System.IO.FileStream(System.IO.Path.Combine(reportDirectory,"restore828.rgba"),System.IO.FileMode.CreateNew);
                    file828.Write(pixels828,0,pixels828.Length);
                }
                UnityEngine.Debug.Log("CANONICAL_RESTORE828_FRAME presents="+session.RestoreNativePresents827+" polls="+frame828.Polls+
                    " complete="+frame828.CompleteFrameCount+" source="+frame828.Trace.ActiveScriptName+" opcode="+frame828.Trace.StopOpcode.ToString("X")+
                    " byte="+frame828.Trace.StopByteOffset+" sha256="+frameSha828+" width="+Sys4CanonicalDeviceStack.Width+" height="+Sys4CanonicalDeviceStack.Height+
                    " milliseconds="+frame828.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" guarded=True adoption=False shippingLoad=False");
                foreach(var sample828 in frame828.CompleteFrames)
                    UnityEngine.Debug.Log("CANONICAL_RESTORE828_COST poll="+sample828.Poll+" milliseconds="+sample828.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                        " presents="+sample828.Presents+" autoDraw="+sample828.AutomaticDraw+" source="+sample828.Trace.ActiveScriptName+
                        " opcode="+sample828.Trace.StopOpcode.ToString("X")+" byte="+sample828.Trace.StopByteOffset+" complete=True guarded=True adoption=False");
                if(Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-title-restore829-test")>=0)
                {
                    if(game831!=null)Sys4CanonicalRestoreGame831.Attach(game831,session,frame828);
                    var action829=Sys4CanonicalRestoreAction829.AdvanceOneDay(session,frame828,game831);
                    boundary.RequireCallerUnchanged();var pixels829=session.RestoreFirstFrame828.ToArray();string sha829;
                    using(var hash829=System.Security.Cryptography.SHA256.Create())sha829=BitConverter.ToString(hash829.ComputeHash(pixels829)).Replace("-","").ToLowerInvariant();
                    if(reportDirectory.Length!=0)
                    {
                        using var file829=new System.IO.FileStream(System.IO.Path.Combine(reportDirectory,"restore829.rgba"),System.IO.FileMode.CreateNew);
                        file829.Write(pixels829,0,pixels829.Length);
                    }
                    UnityEngine.Debug.Log("CANONICAL_RESTORE829_ACTION before="+action829.BeforeDays+" after="+action829.AfterDays+" click="+action829.ClickComplete+" settled="+action829.Settled+
                        " presents="+action829.NewPresents+" hit="+action829.HitEntry+" x="+action829.Point[0]+" y="+action829.Point[1]+" sha256="+sha829+
                        " source="+action829.Trace.ActiveScriptName+" opcode="+action829.Trace.StopOpcode.ToString("X")+" byte="+action829.Trace.StopByteOffset+
                        " milliseconds="+action829.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" completePasses="+action829.CompleteFrameCount+" callerUnchanged=True guarded=True adoption=False shippingLoad=False");
                    foreach(var sample829 in action829.CompleteFrames)
                        UnityEngine.Debug.Log("CANONICAL_RESTORE829_COST poll="+sample829.Poll+" milliseconds="+sample829.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                            " presents="+sample829.Presents+" autoDraw="+sample829.AutomaticDraw+" source="+sample829.Trace.ActiveScriptName+
                            " opcode="+sample829.Trace.StopOpcode.ToString("X")+" byte="+sample829.Trace.StopByteOffset+" complete=True guarded=True adoption=False");
                    if(game831!=null)
                        UnityEngine.Debug.Log("CANONICAL_RESTORE831_GAME inputOrdinals="+action829.InputOrdinals831+" continuations="+action829.Continuations831+
                            " sameVm="+ReferenceEquals(game831.ActiveVm,vm)+" gameBacked="+action829.GameBacked831+" interactive="+game831.CanonicalInteractiveLifetime+
                            " callerUnchanged=True guarded=True adoption=False shippingLoad=False");
                }
                UnityEngine.Debug.Log("CANONICAL_RESTORE790_ENTRY opcode="+entry.Opcode.ToString("X")+" byte="+entry.ByteOffset+
                    " executed="+sourceSteps792+" blockResets="+session.Cold.AdvLayouts.BlockResetCount+
                    " sameVmRegistry=True actualTitleCaller=True recordedSound=True callbackReturned=True callerUnchanged=True guarded=True adoption=False shippingLoad=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE791_AUX sources="+preparation.AuxiliarySources791.Count+" depth="+vm.NativeRestoreAuxiliaryDepth791+
                    " active="+vm.ActiveNativeContextId+" opcode="+entry.Opcode.ToString("X")+" byte="+entry.ByteOffset+" guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE797_PRELOAD count="+vm.NativePreloadCount+" guardObserved="+(boundary.Runtime788.ScriptGuard797!=null)+
                    " catalogFreshCalls="+session.Fonts!.Catalog.NativeCallCount+" catalogObservedCalls="+session.Fonts.Catalog.ObservedSourceCalls794+" guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE806_MARKERS count="+vm.NativeRestoreMarkers806+" appendQueued="+vm.NativeAppendAutorunsQueued+
                    " appendActivated="+vm.NativeHostCallbackActivationCount+" appendPending="+vm.NativeHostCallbackQueueCount+
                    " phase="+vm.PendingNativeLoad713!.CurrentPhase+" guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE815_CALLERS depth="+vm.NativeRestoreCallerDepth815+" ordinaryFrames="+vm.FrameCount+" guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE817_MOVIE live="+session.RestoreMovieFrameLive817+" current="+session.Movies!.Runtime.CurrentPlaybackCount+
                    " pending="+session.Movies.Runtime.HasPendingHostWork+" modalAttached="+(vm.MovieRuntime!=null)+" frameOnly=True guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE819_MESSAGE captured="+(boundary.Runtime788.MessageConfig819!=null)+" guarded=True adoption=False");
                UnityEngine.Debug.Log("CANONICAL_RESTORE820_TEXT prepared="+session.RestoreTextPrepared820+" closure="+session.Closure.Count+
                    " nodes="+session.Fonts.RestoreTextNodes820.Length+" advStarts="+session.Fonts.SizedNodes.Count+" images="+session.RestoreModeImagesPrepared823+
                    " direct="+(session.Direct!=null)+" adv="+(session.Adv!=null)+" guarded=True adoption=False");
                if(game831!=null)
                {
                    game831.EndCanonicalSession();
                    UnityEngine.Debug.Log("CANONICAL_RESTORE831_RETIRED gameEnded="+(!game831.HasCanonicalSession)+" guarded=True adoption=False shippingLoad=False");
                }
                return entry;
            }
        }
        finally
        {
            try{if(game831?.HasCanonicalSession==true)game831.EndCanonicalSession();}
            finally{if(!timing.RetireAsync().Wait(5000))throw new TimeoutException("Private restore Timing retirement timed out.");}
        }
    }
}
}
#endif
