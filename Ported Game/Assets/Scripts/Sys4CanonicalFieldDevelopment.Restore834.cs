#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static Sys4CanonicalRestoreUnity834? pendingRestore834;
    private static ISys4CanonicalRestoreDriver932? restoreDriver834;
    private static Sys4CanonicalRestoreLive835? restoreLive835;
    private static bool restoreManual835,restoreInputTest835,restoreFailure835;
    private const string RestoreAudioRelease969Flag="--canonical-audio-release969-test";
    private static bool restoreAudioRelease969;
    private sealed class InjectedHandoffFailure835:Exception{}
    // 970: the restored session that runs now; null while the Title runs.
    private static Sys4CanonicalRestoreUnity834? running970;private static int handoffs970;private static LoadHost970? loadHost970;
    private sealed class LoadHost970
    {
        private readonly IReadOnlyVfs vfs;private readonly byte[] settings;private readonly string worker,workerSha,codec;private readonly Sys4NativePcmPrecision precision;
        internal readonly int DrawMode;internal readonly Sys4CanonicalRuntimeFiles Files;internal readonly string SaveRoot;
        internal LoadHost970(IReadOnlyVfs vfs,byte[] settings,int drawMode,Sys4CanonicalRuntimeFiles files,string saveRoot,Sys4CanonicalBootstrapClient.Host host)
        {this.vfs=vfs;this.settings=settings;DrawMode=drawMode;Files=files;SaveRoot=saveRoot;worker=host.CodecWorker;workerSha=host.CodecWorkerSha256;codec=host.CodecDll;precision=host.MainThreadPrecision!.Value;}
        internal byte[] CopySettings()=>(byte[])settings.Clone();
        internal Sys4CanonicalSoundHost Sound(Sys4NativeLoadPreparation733 next)=>new Sys4CanonicalSoundHost(vfs,CopySettings(),worker,workerSha,codec,UseOwnedSoundWindow969?ownedWindow:IntPtr.Zero,!UseOwnedSoundWindow969,true,
            precision,next.SoundInput,next.Candidate.AudioState.NativeSavedSeManager729);
    }
    private static bool InteractiveAudioRelease969=>restoreManual835&&!restoreStartupTest836&&!restoreInputTest835&&!restoreFailure835&&
        !UnityEngine.Application.isBatchMode&&!Sys4CanonicalDiagnosticQuiet.Active&&
        Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-diagnostic-quiet")<0&&
        (request956?.Test==Sys4DevelopmentSaves956.Test.None||repeatedLoadUser933);
    private static bool ReleaseAudioAfterHandoff969=>InteractiveAudioRelease969||restoreAudioRelease969;
    private static bool UseOwnedSoundWindow969=>ReleaseAudioAfterHandoff969;
    private static int AudioProofOccurrence969=>handoffs970<(request956?.Test==Sys4DevelopmentSaves956.Test.Menu?3:2)?handoffs970+1:0;
    private static void ReadRestoreAudioRelease969(string[] args)
    {
        restoreAudioRelease969=Array.IndexOf(args,RestoreAudioRelease969Flag)>=0;
        if(!restoreAudioRelease969)return;
        if(!restoreManual835||!restoreStartupTest836||restoreFailure835||
            Array.IndexOf(args,"--canonical-diagnostic-quiet")<0||Array.IndexOf(args,"-batchmode")>=0||
            Array.IndexOf(args,"--canonical-title-restore835-failure-test")>=0||
            request956==null||request956.Test is not (Sys4DevelopmentSaves956.Test.Title or Sys4DevelopmentSaves956.Test.Menu)||request956.Slot!=7||request956.IsolatedRoot==null||
            repeatedLoadUser933||!Sys4CanonicalDiagnosticQuiet.ConfirmOwnSessionMuted969())
            throw new ArgumentException("Audio release969 requires the guarded quiet manual Save956 title:7 or menu:7 route and a confirmed muted process session.");
    }
    private static void PrepareHandoff834(Sys4NativeLoadBoundary737 boundary,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,string saveRoot,Sys4Vm caller,ISys4CanonicalRestoreDriver932? selected932=null,Sys4CanonicalLiveLoad970? menu970=null)
    {
        if(pendingRestore834!=null||restoreDriver834!=null||restoreLive835!=null)throw new InvalidOperationException("A restore handover is already pending.");
        if(restoreAudioRelease969&&AudioProofOccurrence969==0)throw new InvalidOperationException("Audio release969 permits only the two title:7 or three menu:7 handoffs.");
        ISys4CanonicalRestoreDriver932? driver=selected932??Driver956()??(Drive964==Sys4CanonicalDrive964.Route.Lost?new Sys4CanonicalDrive964(Drive964,reportDirectory):(ISys4CanonicalRestoreDriver932?)null)??(restoreManual835&&!restoreStartupTest836?null:new Sys4CanonicalRestoreViewDriver834(reportDirectory));
        var live=restoreManual835||restoreInputTest835?new Sys4CanonicalRestoreLive835(ownedWindow,driver,
            useDriverInput:!(selected932 is Sys4CanonicalSecondLoad932 manual933&&manual933.ManualUser933),
            releaseAudioAfterRetirement969:ReleaseAudioAfterHandoff969,verifyAudioReadback969:restoreAudioRelease969,
            audioProofOccurrence969:restoreAudioRelease969?AudioProofOccurrence969:0):null;
        Sys4CanonicalRestoreUnity834? next=null;
        try
        {
        next=Sys4CanonicalRestoreUnity834.Prepare(boundary,sound,files,
            menu970?.CatalogInputs??client.Catalog?.CreateInputs()??throw new InvalidOperationException("Actual Title catalogue inputs unavailable."),
            menu970?.Catalog??client.Prepared.Fonts?.Catalog.Capture794(64*1024*1024)??throw new InvalidOperationException("Actual Title catalogue unavailable."),
            saveRoot,live!=null?live.Capture:driver!.Capture,live!=null?live.Stopped:driver!.Stopped,live!=null?live.Updated:driver!.Updated,
            afterPreviousRetired:restoreFailure835?()=>throw new InjectedHandoffFailure835():live==null?null:live.AfterPreviousRetired,
            sampleInput:live==null?null:live.Sample,releaseBorrowed:live==null?null:live.Dispose,story897:restoreStory897,userPresentation899:restoreStory897&&!sceneSafety964,
            guardedLoadUi932:selected932 is Sys4CanonicalSecondLoad932 second932?second932.AttachFirstUi:AttachSaves956(),sceneSafety964:sceneSafety964);
        RequireRestoredPreference922(next.Outcome.Client);
        RequireRestoredMessage930(next.Outcome.Client);
        RequireStory964(next.Outcome.Client);
        if(live!=null)live.Bind(next);else driver!.Bind(next);
        menu970?.RequireContinued(next.Outcome.Client);
        boundary.RequireCallerUnchanged();caller.RequestNativeLoadHandoff834(boundary,next.Outcome);
        pendingRestore834=next;restoreDriver834=driver;restoreLive835=live;
        var first=next.Outcome.Client.First;
        if(restoreStory916)
        {
            var family=boundary.Preparation.StoryProfile907;
            if(family.RequiredSuccessor915!=Sys4CanonicalStoryRestoreProfile907.SuccessorId915||
                !next.Outcome.Client.Session.Closure.TryGetValue(Sys4CanonicalStoryRestoreProfile907.SuccessorId915,out var successor)||successor.LogicalId!=Sys4CanonicalStoryRestoreProfile907.SuccessorName915)
                throw new InvalidOperationException("Story916lost its hash-verified prepared successor.");
            UnityEngine.Debug.Log("CANONICAL_RESTORE916_SUCCESSOR slot="+RestoreSlot837+" source="+family.Source.Name+" next="+successor.LogicalId+
                " nextSha256="+Sys4CanonicalStoryRestoreProfile907.SuccessorSha915+" expectedAfterDay="+Sys4CanonicalStoryRequest916.ExpectedAfterDay+" guarded=True beforeReplacement=True shippingLoad=False");
        }
        if(restoreStory911)
        {
            var family=boundary.Preparation.StoryProfile907;
            if(family.Source.Id!=50331650||next.Outcome.Client.Session.Core.Vm.TextState.HalfLengthCount==0)
                throw new InvalidOperationException("Story911didnotexecute its pinned SC2810callback1A6 path.");
            UnityEngine.Debug.Log("CANONICAL_RESTORE911_CALLBACK slot="+RestoreSlot837+" source="+family.Source.Name+" sourceSha256="+family.Source.Hash+
                " halfLengthCount="+next.Outcome.Client.Session.Core.Vm.TextState.HalfLengthCount+" guarded=True beforeReplacement=True shippingLoad=False");
        }
        UnityEngine.Debug.Log("CANONICAL_RESTORE835_FIRST complete="+first.CompleteFrameCount+" milliseconds="+first.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
        foreach(var sample in first.CompleteFrames)
            UnityEngine.Debug.Log("CANONICAL_RESTORE835_COST milliseconds="+sample.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                " source="+sample.Trace.ActiveScriptName+" opcode="+sample.Trace.StopOpcode.ToString("X")+" byte="+sample.Trace.StopByteOffset+" complete=True guarded=True");
        UnityEngine.Debug.Log("CANONICAL_RESTORE834_VERIFIED savedMode="+boundary.Preparation.SavedMode834+" savedDay="+boundary.Preparation.SavedDays834+
            " receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False");
        }
        catch(Exception setup)
        {
            try{next?.DisposeBeforeTransfer();live?.Dispose();driver?.Dispose();}
            catch(Exception cleanup){throw new AggregateException("Handover preparation and retirement failed.",setup,cleanup);}
            throw;
        }
    }
    private static ISys4CanonicalRestoreDriver932? restoreMenu970; // The test driver of the running session.
    // 970: from the view of a restored session. True: another one has taken over.
    internal static bool CommitMenuLoad970(Sys4CanonicalUnityView view,Sys4CanonicalRestoreUnity834? current)=>current!=null&&ReferenceEquals(running970,current)&&CommitHandoff834(view);
    private static bool CommitHandoff834(Sys4CanonicalUnityView oldView)
    {
        if(pendingRestore834==null)return false;
        if(oldView.LastTick?.Trace.StopLabel!=Sys4Vm.NativeLoadHandoffLabel834)throw new InvalidOperationException("Candidate pending without its old caller pause.");
        var owner=oldView.GetComponent<Sys4CanonicalUnityActivation>()??throw new InvalidOperationException("Canonical activation missing.");
        var next=pendingRestore834;bool menu970=running970!=null; // The old owner: a restored session, or the Title.
        var oldGame=running970?.Outcome.Client.Game??client.Game;var oldSound=running970?.Outcome.Client.Sound??client.Sound;
        if(secondLoad932Requested&&!menu970)
            Sys4CanonicalSecondLoad932.ExportCosts(reportDirectory,"title932-vm-cost.tsv",client.Prepared.Core.Vm);
        if(!menu970&&(restoreInputTest835||restoreFailure835))
        {
            var old=client.Game.ActiveVm!;long frames=old.FrameCount;uint random=old.RandomState;int pointer=old.NativeSavedInstructionByte716,ordinal=client.Game.NativeInputOrdinal;
            var replacement=next.Outcome.Client.Session.Core.Vm;
            if(!replacement.TryGetGlobalInteger(0,out int mode))throw new InvalidOperationException("Rollback fixture mode missing.");
            bool rejected=false;
            try{replacement.SetGlobalInteger(0,mode+1);owner.ReplaceVerifiedNativeLoad834(next);}
            catch(InvalidOperationException){rejected=true;}
            finally{replacement.SetGlobalInteger(0,mode);} // Isolated diagnostic intervention only,never production rollback.
            if(!rejected||!client.Game.HasCanonicalSession||client.Sound!.Retired729||old.FrameCount!=frames||old.RandomState!=random||old.NativeSavedInstructionByte716!=pointer||client.Game.NativeInputOrdinal!=ordinal||next.Outcome.Client.Lifetime.Started)
                throw new InvalidOperationException("Invalid candidate touched the old canonical session.");
            UnityEngine.Debug.Log("CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False");
        }
        if(menu970){(restoreMenu970 as Sys4CanonicalMenuDriver970)?.Leaving(oldView);(restoreMenu970 as Sys4CanonicalDrive972)?.Leaving(oldView);}
        LeaveNewGame974(oldView);bool saves974=menu970||saves956?.LoadWaits974==true;if(saves974)Saves956.RetireForLoad970(); // 974: a started session has its save owner too.
        try{owner.ReplaceVerifiedNativeLoad834(next);}
        catch(InjectedHandoffFailure835)when(restoreFailure835)
        {
            bool disabled=true;foreach(var consumer in oldView.GetComponents<Sys4CanonicalUnityView>())disabled&=!consumer.enabled;
            if(owner.Failure==null||!owner.HoldsFrontendAuthority||client.Game.HasCanonicalSession||client.Sound?.Retired729!=true||
                next.Outcome.Client.Lifetime.Started||!next.Outcome.Client.Game.HasCanonicalSession||next.Outcome.Client.Game.NativeInputOrdinal!=0||!disabled)
                throw new InvalidOperationException("Failed handover did not retain exclusive authority and inactive candidate.");
            UnityEngine.Debug.Log("CANONICAL_RESTORE835_EXPECTED_FAILURE oldOwnerRetired=True candidateRetained=True consumerDisabled=True authorityHeld=True guarded=True shippingLoad=False");
            return true;
        }
        if(oldGame.HasCanonicalSession||oldSound?.Retired729!=true)throw new InvalidOperationException("The old canonical owner did not retire.");
        if(saves974)Saves956.CommitLoad970();
        if(restoreInputTest835&&!menu970)
        {
            bool rejected=false;try{owner.ReplaceVerifiedNativeLoad834(next);}catch(InvalidOperationException){rejected=true;}
            if(!rejected||!ReferenceEquals(owner.Game,next.Prepared.Game)||next.Outcome.Client.Lifetime.Started)
                throw new InvalidOperationException("Duplicate replacement touched the active canonical owner.");
            UnityEngine.Debug.Log("CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False");
        }
        if(restoreLive835!=null)restoreLive835.Committed(owner);else restoreDriver834!.Committed(owner);
        if(menu970)UnityEngine.Debug.Log("CANONICAL_LOAD970_COMMITTED mode="+next.Outcome.Client.Preparation834.SavedMode834+" day="+next.Outcome.Client.ExpectedDays+" oldSessionRetired=True oldSoundRetired=True sameWindow=True shippingLoad=False");
        restoreMenu970=restoreDriver834;running970=next;handoffs970++;pendingRestore834=null;restoreDriver834=null;restoreLive835=null;return true;
    }
}
}
#endif
