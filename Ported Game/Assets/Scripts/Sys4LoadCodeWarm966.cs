#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

namespace Kamidori.Scripting
{
// 966: the runtime compiles a method when it is called first; the first load of a process spent its time on that too. A helper
// compiles the methods named here beforehand, by asking for their address (measured with the player's own Mono runtime:
// RuntimeHelpers.PrepareMethod does nothing there). It calls none of them. It may run static constructors early, as any first use does; all
// of this assembly's were listed with what they reach (scripts/cctors.cs beside gen.py): they only build tables, and none reads a
// clock, a file or a random number, writes a field of another type or a thread-static one. A name that no longer exists is skipped.
// The names come from recorded first loads (saves 5, 1 and 32, methods of 0.2 ms and more; Tools/Artifacts/Review966/warm/scripts/gen.py)
// and from reading the player's own part. Methods that the compiler made from a named one (lambdas, local functions) are included.
internal static partial class Sys4LoadCodeWarm966
{
    private static int ran;
    internal static int Methods,Missing;internal static double Milliseconds; // diagnostics
    // Once per process, on a helper thread. pause: asked between two methods.
    internal static void Run(Action? pause=null)
    {
        if(Interlocked.Exchange(ref ran,1)!=0)return;
        var watch=Stopwatch.StartNew();
        (Methods,Missing)=Compile971(Runtime,Scripting,pause);var story=Compile971(Runtime974,Scripting974,pause);Methods+=story.Methods;Missing+=story.Missing;
        Milliseconds=watch.Elapsed.TotalMilliseconds;
    }
    // The two tables of one list: how many methods were compiled, how many of its types do not exist.
    internal static (int Methods,int Missing) Compile971(string runtime,string scripting,Action? pause=null)
    {
        var a=Prepare("Kamidori.Runtime.",runtime,pause);var b=Prepare("Kamidori.Scripting.",scripting,pause);return(a.Methods+b.Methods,a.Missing+b.Missing);
    }
    private const BindingFlags Declared=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
    private static (int Methods,int Missing) Prepare(string space,string table,Action? pause)
    {
        int methods=0,missing=0;
        var assembly=typeof(Sys4LoadCodeWarm966).Assembly;
        foreach(var row in table.Split(new[]{';'},StringSplitOptions.RemoveEmptyEntries))
        {
            int at=row.IndexOf(':');var type=assembly.GetType(space+row.Substring(0,at),false);
            if(type==null||type.ContainsGenericParameters){missing++;continue;}
            var names=new HashSet<string>(row.Substring(at+1).Split(','),StringComparer.Ordinal);
            methods+=One(type,names,false,pause);
            foreach(var inner in type.GetNestedTypes(BindingFlags.NonPublic))
                if(inner.Name.StartsWith("<",StringComparison.Ordinal)&&!inner.ContainsGenericParameters)methods+=One(inner,names,Of(inner.Name,names),pause);
        }
        return(methods,missing);
    }
    // "<Name>b__1_0", "<Name>g__Local|1_0" and "<Name>d__1" were made from Name.
    private static bool Of(string made,HashSet<string> names){int end=made.IndexOf('>');return end>1&&made[0]=='<'&&names.Contains(made.Substring(1,end-1));}
    private static int One(Type type,HashSet<string> names,bool all,Action? pause)
    {
        int count=0;
        void Compile(MethodBase method)
        {
            if(!all&&!names.Contains(method.Name)&&!Of(method.Name,names)||method.IsAbstract||method.ContainsGenericParameters||
                (method.Attributes&MethodAttributes.PinvokeImpl)!=0||(method.GetMethodImplementationFlags()&(MethodImplAttributes.InternalCall|MethodImplAttributes.Runtime))!=0)return;
            pause?.Invoke();method.MethodHandle.GetFunctionPointer();count++;
        }
        foreach(var method in type.GetMethods(Declared))Compile(method);
        if(names.Contains(".ctor"))foreach(var made in type.GetConstructors(Declared&~BindingFlags.Static))Compile(made);
        return count;
    }
    private const string Runtime=
        "Sys4CanonicalFieldDevelopment:PrepareHandoff834,CommitHandoff834,ReadLoadInputs956,AttachSaves956,RequireRestoredPreference922,RequireRestoredMessage930,RequireStory964;Sys4CanonicalFramePublication:.ctor;"+
        "Sys4CanonicalGameSessionOwner+BattlePreparationPump:AfterFramePass;Sys4CanonicalGameSessionOwner:StepFrame,PresentFrame;Sys4CanonicalRegisteredSources+Guarded:KeepFileStamps953;"+
        "Sys4CanonicalRestoreClient832+Retirement:.ctor;Sys4CanonicalRestoreClient832:Prepare,.ctor,PrepareTransitionAudio851,StartTransitionAudio963;Sys4CanonicalRestoreGame831:Attach,Create;Sys4CanonicalRestoreModes837:Ready;"+
        "Sys4CanonicalRestoreOutcome834:.ctor;Sys4CanonicalRestoreProbe828:FirstFrame;Sys4CanonicalRestoreUnity834:.ctor,Prepare;Sys4CanonicalRestoredMusic964:.ctor,BeforeInstruction,AfterPass,Ensure;"+
        "Sys4CanonicalRestoredPictures964:Create,AfterPass,Global;Sys4CanonicalSaveCaller956:Attach;Sys4CanonicalSavedImageReload877:.ctor,Apply;Sys4CanonicalUnityActivation:ReplaceVerifiedNativeLoad834;"+
        "Sys4NativeLoadBoundary737:.ctor,Prepare,RequireCallerUnchanged,RequireCaller834,Equal;"+
        "Sys4NativeLoadPreparation733:PrepareStoredSound738,PrepareSupportSource793,ReadSupportSource793,PrepareContinuationSource820,RunAdmittedPrefix,PrepareAuxiliary791,CompleteMarker806,PrepareRuntimeSupport797;"+
        "Sys4NativeSaveSound738:Validate,.ctor;Sys4NativeTimingHost:StartShortSleep;WorkspaceHostClockJournal+Clock:ObserveRawCore778,Next,Observe,Sleep,CheckShortSleepCompletion,ConsumeRebases;"+
        "WorkspaceMovieJournal:RecordRestored963;";
    private const string Scripting=
        "Sys4AudioState:BindObservedLoadCaller750,Play,get_NativeSavedMusicIdentity785;Sys4CanonicalAdvText:ExtendNodes,IndexScriptsAhead964;Sys4CanonicalDeferredImages963:Demand,Attach,LargeAhead964;"+
        "Sys4CanonicalDeviceStack:Create;Sys4CanonicalDirectText:PrepareStrings,AppendShared953,ExtendNodes;Sys4CanonicalFontSelection:.ctor,OnMissing;Sys4CanonicalFonts:PrepareRestoreQueries793;"+
        "Sys4CanonicalFrameHost:NativeFrame,GatedFrame;Sys4CanonicalLoadCosts934:Record;Sys4CanonicalMenuImages957:.ctor,FinishReading,Adopt,Demand,Idle,Schedule,Attach;"+
        "Sys4CanonicalMovieStack:CreateRestoreFrameOnly817,ObserveBattleCandidates,AttachRestoredPlayback963;Sys4CanonicalRestoredStory964:.ctor;"+
        "Sys4CanonicalSession:CreateNativeRestore788,PrepareNativeRestoreContinuation820,PlanPlayImages963,DeferPlayImages963,PrepareRestoredText957,AttachNativeRestoreMovieFrame817,PrepareNativeRestoreFontRegion838,AfterPass963,CaptureNativeRestorePresentation897,AttachRestoredPlayback963,get_RestoreStorySource907,BeginNativeRestoreWitness828,CreateRestorePublication828,CreatePrivateRestoreOwner824,get_RestoreFirstFrame828;"+
        "Sys4CanonicalTownTransition673:PlanTransitionMusic851;Sys4CanonicalWorkshopSavedImages872:Prepare,Plan;Sys4DirectSoundCom:Bytes;Sys4ExactWordMemo:Store;Sys4ImageReadAhead953:.ctor,Fill,Take,Dispose;"+
        "Sys4InputState:ReadButtonMask,TrySetNativeActionCount;Sys4MouseRegionState:ApplyNativeLoadReset886;Sys4NativeAdvLayouts+Layout:ResetEmptyGlyphState;"+
        "Sys4NativeAdvLayouts:RestoreHistory950,Define,ResetPristineBlock,ConfigureWaitIndicator;Sys4NativeAdvText:ReopenAtLoadBoundary;Sys4NativeAuxiliarySource791:CreateLocals;Sys4NativeBgmFade:Advance;"+
        "Sys4NativeBgmFadeManager:CreateObservedBinding750;Sys4NativeConfiguredViewState:.ctor,PrepareFiniteMatrices,SetMatrix,Identity;Sys4NativeDecoratedGlyphCache:BeginMiss,CompleteMiss;"+
        "Sys4NativeDeviceInput+Snapshot788:Create788;Sys4NativeDeviceInput:ReadWorkspaceState,set_SkipActive,BindMouse;Sys4NativeDirectSoundBank:ApplyVolume;Sys4NativeDirectSoundChannel:PrepareCore,LockCore,UnlockCore;"+
        "Sys4NativeDirectSoundPcmSound:LoadChannel;Sys4NativeFrameRenderGate:ExecuteCapturedFrame,Prepare;Sys4NativeHistory950:AfterNativeLoad;Sys4NativeInputCallbacks+Snapshot788:Create788;Sys4NativeIntegerKernel:Run;"+
        "Sys4NativeLoadSequence713:PreviewMarker717,ResumeAtMarker,IsCurrentActivation;Sys4NativeMatrixMath:MultiplySse;Sys4NativeMessageConfig+Snapshot819:Create819,Matches819;Sys4NativeMusicBackends:Slot;"+
        "Sys4NativeNumericText:Format;Sys4NativeOggPreparedStreams:PrepareAhead964,CreateCodec,HasSpare964,Claimed;Sys4NativeOggSoundFactory:CreateChannel,CreateDecoder;Sys4NativePcmBgmBackend:ReadForPreparation964,StartOwned;"+
        "Sys4NativeRangeRenderPass:ExecuteCore,TraverseRaw;Sys4NativeReadTextDb:Drain;Sys4NativeRecordMatrices:PrepareFiniteMatrices,SetDraw,PrepareAmbientOutputs,PrepareAmbientMatrix,AmbientElapsed,OffsetRectangle;"+
        "Sys4NativeRecordRegistry:EraseRangeForOwner,DrawCopied;Sys4NativeRestoreCaller788:RequireView788;Sys4NativeRotationMath:Matrix24;Sys4NativeSaveGraphics722:FromCanonical788,SelectBackbuffer;"+
        "Sys4NativeSavedRecordGraph723:Erase;Sys4NativeScriptLoadGuard+Snapshot797:Create797;Sys4NativeSeManager:Load;Sys4NativeSoundBankProtocol:LoadCore,Unload;Sys4NativeSoundGain:TryAttenuation;Sys4NativeSoundInput724:TryRead;"+
        "Sys4NativeSoundOwnedChannel:PrepareBuffer;Sys4NativeSoundPreferences:FromCompleteStoredInput726;Sys4NativeSoundSettings:ApplyStoredStartup725,ApplyVolumeOwners725;Sys4NativeSpriteBatchState:TransformRange;"+
        "Sys4NativeSpriteClip:Clip;Sys4NativeSpriteGeometry:FillQuadNoCenter;Sys4NativeSpritePosition:AdjustNoCenter;Sys4NativeSpriteTransformMath:TransformCoordinatesRange,ReciprocalEstimate;"+
        "Sys4NativeStartupSoundConfig:FromCompleteStoredInput725;Sys4NativeSurfaceCopy:Clip;"+
        "Sys4NativeSurfaceGeometryRegistry:EndTextureWriteForCommand,LoadForCommand,BeginTextureWriteForCommand,ResolveImageForCommand,CopyForCommand,FillForCommand;Sys4NativeType0QueueWorker:ExecutePreparedCommands;"+
        "Sys4NativeWavePcm:Initialize,Procedure,.ctor;Sys4NativeWindowPivot:Adjust,DivideInteger24;Sys4PreparedAmbientWindowPivotHost:AdjustRecord;Sys4PreparedCachedImageLoader:Resolve,Initialize,Construct;"+
        "Sys4PreparedConfiguredViewHost:Update;Sys4PreparedDividedSource:Draw;Sys4PreparedNativeDirectGlyph:Answer964;Sys4PreparedNativeDirectText:UseAppendedVocabulary953,DrawText,Draw,Current,AnswerGlyphs964;"+
        "Sys4PreparedNativeDisplayBackground:RecreateSolid;Sys4PreparedNativeFontAspect:Prepare;Sys4PreparedNativeFontSession:Change,get_EpochCurrent,BeginProfileExtension;Sys4PreparedNativeImagePreparation:Adopt957;"+
        "Sys4PreparedNativeRenderTargets:get_SelectedSourceId;Sys4PreparedNativeSurfaceCreation:HasPreparedCreation799;Sys4PreparedNativeSurfaceWriter:BindMatchingOwner,Fill;Sys4PreparedRecordMatrixHost:Update;"+
        "Sys4PreparedRecordRasterHost:Draw,BuildDrawMatrix,AdjustAnchor;Sys4PreparedSpriteRasterHost:Draw;Sys4PreparedTargetRaster:BeginSourceWrite,CopySourceRectangle,RenderSpriteVertices;"+
        "Sys4PreparedWindowPivotHost:AdjustConfiguredView;Sys4TimerState:ObserveNativeDataTransaction778,RequestSleep;Sys4Vm+Sys4ExternalFrame:.ctor;"+
        "Sys4Vm:BindNativeRestoreCaller788,ClaimNativeRestoreCore783,AttachNativeRestorePresentation788,BindCanonicalRestoreGraphics788,BindNativeRestoreMusic784,CaptureGlobalStrings957,ReloadNativeSavedSeResources729,RunNativeSaveInitialization723,RunNativeSaveInitialization722,RunNativeSaveInitialization721,RunNativeSaveInitialization720,RunNativeSaveInitialization719,RunNativeRestoreShared790,RunNativeRestoreResources789,RunNativeRestoreLayouts788,RunNativeRestoreState786,RunNativeRestoreControl785,RunNativeRestoreMusic784,TryExecuteInstruction,TryVoiceTextPlaybackInstruction,TryAudioInstruction,TryNativeAdvHistoryFlag,TrySetInterfaceModeInstruction,RequireNativeCallbackReturnOwner788,StageNativeSaveCallbackReturn717,PrepareNativeSavedContext717,PublishNativeSavedContext717,CompleteNativeDataClock773,RunNativeRestoreSequence806,RunNativeRestoreCalls791,NativeRestoreAuxiliaryActive791,TrySceneControlInstruction,TryNativeAdvLayout,TryNativeAdvReset,RefreshNativeReadTextSkip,TryNativeSurfaceGeometryInstruction,TryNativeAdvWaitIndicator,TryNativeAdvIndicatorAnchor,TryNativeFontInstruction,TryNativeAdvRecordRange,TryRestoreCurrentDataInteger,TryCallScript,TryCurrentDataStringInstruction,TryResolveStringAddress,RunNativeRestoreMemory792,TryNativeRestoreLocalBank807,TryKnownNativeLocalPointer792,RestoreExternalCaller,TryNativeFontCatalogInstruction,ReadString,TryCall,TryNativeRawRecordInstruction,TryReturn,TryCopyInlineIntegerArray,TryInputCallbackInstruction,TryNativeDeviceBinding,TryConfigurationRuntimeInstruction,TryTiledSurfaceEdgeInstruction,RunNativeRestorePreload797,TryConsumeNativePreload798,TryAssignString,ReadOperandText,TryWritePointerOrInvalid,RunNativeRestoreAppend802,TryNativeAppendLaunchQueue,TryDispatchNativeHostCallback,InstallNativeRestoreHost802,TryBitOperation,ReadPointerOrInvalid,TryZeroIntegerBlock,FillIntegerAddress,ExecuteNativeRestoreMarker806,StageNativeSaveMarker717,TryFillIntegerBlock,TryCopyIntegerPointer,TryEntryControlInstruction,StageNativeRestoreCallers815,SavedCallerContinuation887,SavedCallerContinuation848,RequireNativeRestoreMovieFrame817,CreateNativeRestoreFrameStep824,PollNativeTargetTransition,TryExecuteServiceInstruction,TryNativeDigitInstruction,TryRecordedInputCallbackInstruction,TryTimerInstruction,RecordedTimingYield,TryInputInstruction,TryHitTestRectangles,TryRenderTargetInstruction,KnownScalarDestination718,KnownScalarRead718,TryNativeAtomicInstruction,TryCopyIntegerBlock,TryRawRecordColor,ReadRawRecordNumber,ReadNumeric,PollNativeGraphicsWait,TryIndexedStringStorage,TryAssignStringPointer,ReadStringPointer,ReadReplayOperand698,TryNativeFontSelectionInstruction,TryStringByteLengthInstruction,TryNativeTextInstruction,ReadNativePresentation698,TryFieldPresentRangeInstruction,TryFieldViewSetupInstruction,TryFieldVectorInstruction,TryActivateNativeContext,TryIntegerQueueInstruction,StageNativeSaveValueAliases714,RecordLiveCall964,TryKnownNativeStringAddress811,TryNativeDisplayBackground,PollRecordedTimingWait,PrepareNativeInstructionRoute,TrySortIndicesByPairKey,TryPolygonHitInstruction,CaptureNativeLoadCaller737,CaptureNativeRestoreCaller788,CaptureNativeLoadShared762,CaptureNativeLoadReadText764,RequireNativeLoadSharedUnchanged762,RequireNativeLoadReadTextUnchanged764,RequireNativeRestoreCallerUnchanged788,BindNativeSavedShared762,BindNativeSavedReadText764,BindNativeSavedProfile952,RequestNativeLoadHandoff834;"+
        "Sys4VoiceTextPlaybackState:ApplyActivityGate;";
}
}
