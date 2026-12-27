#nullable enable
namespace Kamidori.Scripting
{
// 971: the same for the play after a load. The first story and the first party page of a process spent up to 27 ms
// of one frame on compiling (recorded with the player's own Mono runtime: 27.4 of 43.5 ms at SC1100@1B2D8). The Title's helper compiles these
// methods last, as Sys4LoadCodeWarm966 describes; it calls none of them. A name that no longer exists is skipped and counted.
// The names come from three recorded routes (party page, event 1109, event 512; methods of 0.05 ms and more; Tools/Artifacts/Save971Frames/tools/mkplay.py).
internal static class Sys4PlayCodeWarm971
{
    private static int ran;
    internal static int Methods,Missing;internal static double Milliseconds; // diagnostics
    internal static void Run()
    {
        if(System.Threading.Interlocked.Exchange(ref ran,1)!=0)return;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        (Methods,Missing)=Sys4LoadCodeWarm966.Compile971(Runtime,Scripting);
        Milliseconds=watch.Elapsed.TotalMilliseconds;
    }
    private const string Runtime=
        "GameSession:PresentCanonicalFrame,StepFrame,Tick,get_CanonicalTimedBranchDispatchYield;GameTickResult:.ctor;Sys4CanonicalBootstrapClient:Dispose;"+
        "Sys4CanonicalDevelopmentInput:ConsumeEdges,DeniedFocus,DeniedPointer,DeniedSave,Filter,InSave,Observe,ReadConsumingActionMask,ReadHeldActionMask;Sys4CanonicalGameSessionOwner:ApplyInput;"+
        "Sys4CanonicalHostInput:ApplySnapshot;Sys4CanonicalRestoredMusic964:Ahead,LeaveTown972;Sys4CanonicalStoryAhead971:AfterPass,Before,Drop,Join,Leave,Want;"+
        "Sys4CanonicalVoiceAhead968:Before,Facts,Global,Next970,Next971,PrepareStory,Unwritten,Written970;Sys4NativeMovieBridgeProbe:Snapshot,get_SupportsNativeSegmentControls;"+
        "Sys4PreparedBattleMovieRuntime:AdvanceNativeEffectBank,AdvancePlayback,ApplyGain,Configure,HasPool,Kamidori.Scripting.ISys4NativeMovieWaitRuntime.QueryNativeGraphicsWaitPending,Load,LoadedPayloadSha256,OwnsCanonicalDestination,PublishLatest,Reprepare,Return,Schedule,SourceReady,Start,Update,get_HasPendingHostWork;"+
        "WorkspaceHostClockJournal+Clock:Input,PrepareAudio;WorkspaceHostClockJournal+Clock+BoundInput:ConsumeEdges,ReadConsumingActionMask,ReadHeldActionMask;WorkspaceHostClockJournal+Clock+BoundSoundPlaying:Query;"+
        "WorkspaceMovieJournal+Runtime:Add,CaptureNativeAudio,CapturePlaying,Configure,Kamidori.Scripting.ISys4NativeMovieEffectsRuntime.get_NativeGraphicsWaitEnabled,Kamidori.Scripting.ISys4NativeMovieWaitRuntime.QueryNativeGraphicsWaitPending,Load,RecordNativeAudio,RecordPlaying,Schedule,Update,get_DeferInstructionContinuation;";
    private const string Scripting=
        "Sys4AudioState:PlayVoice,QueryChannelPlaying,Restart,TryBeginVoicePlaybackFade,TryGetNativeVolumeBank;"+
        "Sys4CanonicalAdvText:IsStory964,PrepareRestoredStory964,PrepareScenarioCore700,PrepareShown964,RegisteredScenes964;Sys4CanonicalAdvText+ScenarioLoad:.ctor;Sys4CanonicalLiteralCallWrites:Append,Row;"+
        "Sys4CanonicalMovieStack:AttachBattleEntryPreparation;Sys4CanonicalRestoredStory964:Admit,DemandPreparation,get_Admitted;Sys4CanonicalSession:BeginNextNativeRestoreWitness829;"+
        "Sys4CanonicalStoryPictures964:Picture,Target;Sys4ControlTransferState:TryProbeContextResume;Sys4EngineQueryState:QueryNativeControlFlag08000000;Sys4EntryControlState:MarkProgressOne,Register;"+
        "Sys4GdiFontFacts953:BeginDraw964,EndDraw964;Sys4InputState:ApplyHostSnapshot,ConfigurePointerSurface,ConsumeWheelDelta,DiscardPendingManagerActions;Sys4IntegerCells:AppendNativeKey;"+
        "Sys4MouseRegion:.ctor,WithMatchValue;Sys4MouseRegionState:BeginTracking,HitTest,PollNativeHoverTarget,Reset,SelectNativeKeyTarget,TryRegister,UpdateFirstExactRectangle,UpdateNativeLogicalHover;"+
        "Sys4MovieState:EnsureOwner;Sys4NativeAdvLayouts:AddHistoryMetadata,AddTextHistory,SetCurrentPen,get_WaitIndicatorFollowLastGlyph;Sys4NativeAdvLayouts+Layout:AddRetained,GlyphWord,PushGlyph,Snapshot;"+
        "Sys4NativeAdvLayouts+RetainedLine:.ctor;Sys4NativeAdvLayouts+TextHistoryRecord:.ctor;"+
        "Sys4NativeAdvText:Draw,DrawWaitIndicator,EndLine,FontAfter,Ftol,Glyph,LineFont,PrepareRest,RebuildBehindUnit,Redraw680,Reveal,ShowImmediate,ShowTimed,Unit,Wraps,get_Device9D738,get_Native59394;"+
        "Sys4NativeAdvText+GlyphAnswers964:Dispose,Require;Sys4NativeAdvText+LineFont971:.ctor;Sys4NativeConfiguredViewState:SetPivot,SetRange;Sys4NativeDeadlineTimer:Complete,PollCompletion,PollPeriodic;"+
        "Sys4NativeDecoratedGlyphCache:Find,RequireIdle,TryFind;Sys4NativeDecoratedGlyphKey:.ctor,Create;Sys4NativeDeviceInput:ReadEdgeActionMask,ReadHeldActionMask,ReadMouseEdgeActionMask;"+
        "Sys4NativeDirectSoundChannel:RewindDecoder,SetPositionZero;Sys4NativeDirectSoundPcmSound:SetGainBypass;Sys4NativeDirectTextAdvance:Resolve;Sys4NativeGlyphPacket:.ctor;"+
        "Sys4NativeGraphicsWaitState:FinishQueuedWork,QueryPending;Sys4NativeInputCallbacks:Begin,Select;Sys4NativeMatrixBlend:Coefficient24,SignedWeights24,Single;Sys4NativeMessageConfig:WriteMessageSpeed;"+
        "Sys4NativeOggCodecWorker:ClearComments,ClearSynthesis,Dispose,EmitCleanupDiagnostic,EmitInfoDiagnostics;Sys4NativeOggInitialization:Cleanup,Destroy;"+
        "Sys4NativeOggPreparedStreams:CreateVoice968,Keep968,Pending964,Release972,Retire968,WantVoices968;Sys4NativeOggPreparedStreams+Kept968:.ctor;"+
        "Sys4NativeOggPreparedStreams+ReplayCodec:ClearBlock,ClearComments,ClearInfo,ClearStream,ClearSyncStorage,ClearSynthesis,Dispose,EmitCleanupDiagnostic,InitializeBlock,InitializeComments,PageSerial,Rebuild,ResetSync,get_Rate;"+
        "Sys4NativeOggSoundFactory+Decoder:Destroy;Sys4NativePcmBgmBackend:IsPlaying;Sys4NativeQueueInitialization:Prepare;Sys4NativeQueueProgress:FallbackArgb24,Pending,Progress24,Single;"+
        "Sys4NativeQueueTargetPreparation:Prepare;Sys4NativeRangeRenderPass:ClearExplicitTarget,SelectExplicitTarget;Sys4NativeReadTextDb:Enqueue,FindBlock,Mark;"+
        "Sys4NativeRecordMatrices:AmbientMatrixWord,Identity,PrepareAtlas,PrepareChannel,PrepareColor,PrepareRotation,SetAmbientChannel,SetAmbientScale,SetAnchor,SetColor,SetMatrix,SetPosition,SetQueueSuppression,SetTimed,SetTimedColor,SetTimedScale,SetTimedTranslation,SetTranslation,ValidateAmbient;"+
        "Sys4NativeRecordRegistry:CopyForCommand,QueryActiveSource,QueryColor,ReadVector,TryReadSourceIdentity945;Sys4NativeSeManager:Start;Sys4NativeSoundBankProtocol:Query;Sys4NativeSoundOwnedChannel:Stop;"+
        "Sys4NativeSoundSettings:TryReadStoredVolume923;Sys4NativeSpriteTransformMath:Read,Single,Sum;Sys4NativeSurfaceGeometryRegistry:ReleaseForCommand,TryReadResourceIdentity;"+
        "Sys4NativeSurfaceTransitionQueue:Enqueue,SamplePendingAfterTargetBegin,Visit,get_PreparedKeys;Sys4NativeSurfaceTransitionQueue+Command:Completed,WithStart;"+
        "Sys4NativeType0QueueWorker:ExecuteCommand,FinishQueue,TraverseRawSide;Sys4NativeVoiceManager:OpenAndLoad,Start;Sys4NativeWavePcm:DecodeNext,ReadData,ReadLength,Rewind;Sys4NativeWindowPivot:Require,Top;"+
        "Sys4PreparedGraphicsWaitHost:Movies,QueryGraphicsPending,QueryMoviesPending;Sys4PreparedMovieAudio:Configure;"+
        "Sys4PreparedMovieLifecycle:.ctor,AdvanceStart,CompleteBackendStart,ObserveNonloopPosition,QueryNativeGraphicsWaitPending,Schedule,SubmitBackendStart;Sys4PreparedNativeDirectGlyph:get_Ascent,get_Glyph;"+
        "Sys4PreparedNativeDirectText:DrawAnsi,FormatNumeric,Preflight;Sys4PreparedNativeDirectText+PreparedVocabulary:TryGet;Sys4PreparedNativeDirectTextState:ApplyCalibration;"+
        "Sys4PreparedNativeFont+Glyph:Draw939,get_OriginX;Sys4PreparedNativeFontAspect:.ctor,CopyRecord,Put;Sys4PreparedNativeFontLayout:get_ReferenceCellIncY;"+
        "Sys4PreparedNativeFontSession:DrawAnsi,DrawText,FormatNumeric,IsCurrentNode,IsCurrentTextProfile,RebuildSameNode,RebuildSecondary,SelectFaceAndRebuild,SetSizeAndRebuild,get_CurrentText;"+
        "Sys4PreparedNativeMoviePicture:.ctor,PublishRgb24;Sys4PreparedNativeRenderTargets:Select,TryReadCurrentPhysicalKey;Sys4PreparedNativeSurfaceCreation:Construct;"+
        "Sys4PreparedNativeSurfaceWriter:CopyMovieRgb24,DrawGlyph,RequireTextBinding;Sys4PreparedPacketIds953:get_Item;Sys4PreparedQueueFallback:Composite;Sys4PreparedRangeRenderHost:SelectTarget;"+
        "Sys4PreparedRecordRasterHost:DrawForQueue,RetireSourceBinding;Sys4PreparedTargetRaster:CopyMovieRgb24,DrawSourceGlyph,MarkTargetWritten,RecreateRetiredOccurrence,RenderTarget;"+
        "Sys4PreparedTargetRaster+SourceToken:MarkTargetWritten;Sys4PreparedType0QueueHost:ClearSelectedTarget,ClearSelectedTargetAndDepth,CompositeFallback,Created,get_HasAlphaShaderB55C,get_ViewCount42C,get_ViewFirst428;"+
        "Sys4RenderState:get_Layers;Sys4SceneEntityState:TryReadWorldVector;Sys4SceneSlotState:Reset,TrySet;Sys4TimerState:ObserveNativeDeadlineOrigin,PollNativeDeadline,PollNativePeriodic,SleepNativeHostShort;"+
        "Sys4TransitionState:SetNative238,SignalNative21C;"+
        "Sys4Vm:BindPreparedCanonicalMovie,HideNativeMessageCaret,IsStoredTargetValid,MarkNativeReadText,NativeRubyPresentation704,PeekText964,PollNativeAutoMessage,RequireNativeReadMarkOwner,ReturnPlace970,SortRangesAreDisjoint,TakeNativeMessageWheel966,TryChannelFieldInstruction,TryClearNativeFlag1000Instruction,TryCompareStrings,TryConfigurePointerSurfaceInstruction,TryEngineQueryInstruction,TryEntityComposition223Instruction,TryFindActiveScriptId,TryGetMessageWindowAlpha,TryMessageControlLifecycle,TryMouseRegionInstruction,TryMovieRuntimeInstruction,TryNativeAdvTextBody,TryNativeAdvTextInstruction,TryNativeField59390Instruction,TryNativeHistory679,TryNativeLineSpacing794,TryNativeMessageWait,TryNativeRedraw680,TryNativeSecondaryFontInstruction,TryReadMouseRegionControlInstruction,TryReadTextSkipConfigurationInstruction,TryResetNamedBranchMap,TryResolveStoredTarget,TrySceneObjectRegistryInstruction,TrySceneSlotInstruction,TrySceneWorldVectorInstruction,TryStoreCurrentDataInteger,TryStoreNamedBranch,TryTakeNamedBranch,TryTextRuntimeInstruction,TryToggleMessageControl,TryTransitionControlInstruction,TryVoicePlaybackInstruction,TryWriteNumeric,TryWriteRawRecordNumber;"+
        "Sys4VoiceTextPlaybackState:ApplyVoiceGain965,BeginVoice,LowerMusic968,PlayVoice968;";
}
}
