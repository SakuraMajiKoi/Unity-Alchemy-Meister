#nullable enable
namespace Kamidori.Scripting
{
// 974: the same for the first load of a story from the Title: methods of 0.05 ms and more that its main thread still compiled after the table
// of 966. The names come from a recorded first load of the user's slot 3 (Tools/Artifacts/Save974Story/tools/jit.py and gen.py).
internal static partial class Sys4LoadCodeWarm966
{
    private const string Runtime974=
        "Sys4NativeLoadPreparation733:ReadSourcesAhead972,CompleteCallback788;"+
        "Sys4CanonicalRestoreClient832:set_ExpectedDays,StartTransitionMusic972,set_Entry,get_TransitionMusicIds851,set_First,get_Game;WorkspaceHostClockJournal+Clock:OwnsBinding;"+
        "Sys4NativeSaveSound738:BootMovieCount,BootFlags,BindRestoreRuntime817;Sys4NativeLoadPreparation733+PinnedCatalog787:GetNumericLogicalId;"+
        "WorkspaceHostClockJournal+Clock+BoundClock:ObserveData778,Observe;Sys4PreparedBattleMovieRuntime:get_CurrentPlaybackCount,QueryNativeFrameSignals;"+
        "Sys4CanonicalVoiceAhead968:WrittenOnce971,Follow971,Waits970;Sys4CanonicalRestoredPictures964:.ctor;Sys4CanonicalStoryAhead971:Create,.ctor;Sys4CanonicalRestoreProbe828+Result:.ctor;"+
        "Sys4CanonicalGameSessionOwner:RequireLive;Sys4CanonicalRestoredMusic964:Global,Want;Sys4CanonicalFramePublication:BeforePresent,RequireLive,Presented;";
    private const string Scripting974=
        "Sys4CanonicalLoadCosts934:.ctor;Sys4LoadSources972:Begin,.ctor,Take;Sys4CanonicalLoadCosts934+Stage:.ctor;"+
        "Sys4AudioState:get_NativeSavedSeManager729,MirrorNativeBgm,CaptureNativeLoadCaller737,AdvanceBgmFade,PlayBgmOwned,Stop,PollNativeBgm;Sys4InputState:AdoptObservedPointer886;"+
        "Sys4TimerState:AdoptObservedRestoreOrigin788,SampleNativeGraphicsClock,Observe,ObserveNativeManager;Sys4CanonicalSessionCore:CreateNativeRestore788;"+
        "Sys4NativeSavedRecordGraph723:get_CanMutate;Sys4NativeConfiguredViewState:FromSaved783;Sys4RasterDevices971+Reserve:Same;Sys4NativeSaveGraphics722:.ctor,get_Live,get_CanClear,ClearBackbuffer;"+
        "Sys4PreparedTargetRaster:CaptureNativeParametersForSetup,ClearNative,ResetCreatedContent,RequireMutable,ZeroSourceRows,EndSourceWrite,FillSourceRgb,RequireWriteRectangle,BeginScene,RequireSelectedTarget,RequireOuterScene,FlushSpritesCore,SpriteSubmitted,SameProjection,EndScene,Read,PresentDeviceBackbuffer;"+
        "Sys4NativeStartupSoundConfig:.ctor;Sys4NativeSoundSettings:RequireNoMovieAudio;"+
        "Sys4NativeSoundBankProtocol:ReadCounter,SetMasterVolume,SetBaseAndPhysicalVolume,SignedIndex,Load,Start,StartCore,Stop;Sys4NativeMusicBackends:SetPairedVolume,IsPlaying;"+
        "Sys4Vm:BindObservedLoadCaller750,TryReadNativeSharedString762,MarkNativeResourceOpen952,ResetNativeSavedMouse886,RunNativeSaveInitialization724,ApplyNativeSkipValue719,ApplyNativeMessageControlReset721,set_NativeInterfaceMode,TryResetNativeIndexedOwner881,KnownNativeRestoreText811,TrySceneAuxiliaryInstruction,TryKnownNativeAddress792,ExecuteNativeCallbackReturn788,RequireNativeDataClock773,WriteStringAddress,CompleteNativeRestoreHostReturn802,NativeSavedSource716,RequireRunning964,BeginRecordedTimingPass,IsNativeRawRecordCommand;"+
        "Sys4NativeBgmFade:CreateIsolatedCandidate727,ForcePlay;Sys4NativeDeadlineTimer:CreateIsolatedCandidate730;Sys4NativeBgmFadeManager:.ctor,TryBeginVoiceRestoration,Advance;"+
        "Sys4TransitionState:ClearNativeControlFlag,ApplyNative243;Sys4PreparedNativeSurfaceCreation:EnableOnDemandKind0;Sys4NativeHistory950:get_Records;Sys4CanonicalDirectText:PlanAhead963,Prepare;"+
        "Sys4CanonicalMapImages:Prepare;Sys4ImageReadAhead953:get_Workers;Sys4PreparedNativeImagePreparation:Ahead953,Excluded957;Sys4CanonicalMenuImages957+PlanCacheEntry957:Matches;"+
        "Sys4CanonicalMenuImages957+PlanMemory957:Create;Sys4CanonicalMenuImages957:Admits,set_ReadWaitMilliseconds,AfterPass962;Sys4CanonicalScriptClosure:Finish966,First966;"+
        "Sys4PreparedNativeFontGraph:get_Count,BeginExtension;"+
        "Sys4CanonicalSession:Drawable957,PreparePictureForCommand964,PrepareNativeRestoreUserStory899,get_RestoreStoryPrepared899,get_RestoreMovieFrameLive817,get_OwnsMovieRuntime963,AttachRestoredStory964,BeforeRestorePresent828,AfterRestorePresent828;"+
        "Sys4CanonicalAdvText:Prepare,PreparePartyText,StoryStrings972;Sys4CanonicalFontSelection:Require;Sys4PreparedNativeDirectText:SelectAppendedPackets;Sys4PreparedCachedImageLoader+Lease:.ctor;"+
        "Sys4PreparedCachedImageLoader:RequireLease,Bind;"+
        "Sys4NativeSurfaceGeometryRegistry:ReleaseResolvedImage,TryReadMetrics,IsTextureLockOperation,IsTextureWriteActive,ZeroTextureRowsForCommand,RetireMovieForCommand,ResetDescriptorFlagsForCommand,WriteDescriptorFlags,SetDescriptorFlagsForCommand;"+
        "Sys4NativeSeManager:ReadIdentity,Stop;Sys4NativeDirectSoundBank:CreateChannelDevice,SetPrimaryFormat,ChannelRetired;"+
        "Sys4NativeDirectSoundChannel:.ctor,get_BufferPresent,get_NotificationPresent,BindRefill,Prepare,PhysicalVolume,SetVolume,RetireUnprepared,Lock,Unlock,PlayLoopingBuffer,get_ControlPresent,StopBuffer,ReleaseBuffer,Retire;"+
        "Sys4NativeSoundOwnedChannel:.ctor,AdoptDecoder,RequireLive,Destroy,get_Playing2460;Sys4NativeWavePcm:Reset,Destroy;Sys4NativeRawWaveFormat:.ctor,get_AverageBytesPerSecond;"+
        "Sys4PreparedNativeRenderTargets:ClearSelected;Sys4NativeDirectSoundPcmSound:ReadChannelBaseVolume,StartChannel,StopChannel,UnloadChannel;"+
        "Sys4NativeOggPreparedStreams:TryClaim,IsPendingOrUnclaimed;Sys4DirectSoundCom:From,ReleaseOwned;Sys4NativeSoundBankGate:LeaveBuffer;Sys4VoiceTextPlaybackState:Reset;"+
        "Sys4NativeSoundBufferPlayback:Stop,StopCore;Sys4NativeResourceCursor:Close;Sys4NativePcmResource:Close;Sys4NativeIndexedIntegerOwner881:.ctor;Sys4StringAddress:Offset;"+
        "Sys4IntegerAddress:Offset;Sys4IntegerPointers:SetNewOrSparse;Sys4NativeLoadSequence713:PreviewCallbackReturn717,ReturnFromCallback,Activate;Sys4SceneControlState:WriteNativeField9D73C;"+
        "Sys4NativeAdvLayouts:Resolve,Require,RequireDirectSlot;Sys4PreparedNativeSurfaceWriter:BindInitializedOwner,Lock,RequireBinding,ZeroRows,Unlock;"+
        "Sys4NativeAdvLayouts+Layout:BeginEmptyResetRecord,Word,Glyph;Sys4PreparedTargetRaster+SourceToken:EndWrite;Sys4NativeReadTextDb:ResolveSkipState;Sys4NativeImagePreparation701:PackKey;"+
        "Sys4PreparedNativeFontSession:Rebuild,ExpectedChange;Sys4NativeLocalBanks714+Extent972:Create;Sys4Vm+RestoreAuxiliary791:.ctor;Sys4NativeSaveBoundary709:ReturnedTo,Publish;"+
        "Sys4PreparedNativeFontCatalogCommands:Find;Sys4TextState:SetColor;Sys4NativeDeviceInput:TryNativeScanCode,TryBindScanCode,BindVirtualKey;Sys4NativeDisplayBackground:SetColor;"+
        "Sys4NativeScriptLoadGuard:Check;Sys4NativeLoadSequence713+MarkerResult:.ctor;Sys4NativeGraphicsWaitState:CaptureManagerClock,BeginManager;Sys4EntryControlState:TryActivate;"+
        "Sys4CanonicalStoryFacts972:Of,.ctor;Sys4CanonicalDirectText+Alike971:.ctor;Sys4CanonicalRestoredStory964:AdmitSaved965,get_Running;Sys4NativeInstructionRouting:Select;"+
        "Sys4NativeIntegerKernel+Pins:Repin;Sys4IntegerReturnStack:ApplyNativeCount;Sys4NativeDecoratedGlyphKey:Hash;Sys4PreparedNativeFont+Glyph:get_OriginY;Sys4CanonicalDeferredImages963:AfterPass;"+
        "Sys4CanonicalFrameHost:IsInstructionBudgetPass,IsBlockedHostPass;Sys4CanonicalMovieStack:IsBlockedHostPass;Sys4NativeMovieWaitManagerPass:QueryCachedFrameSignals;"+
        "Sys4NativeRangeRenderPass:ExecuteFrame;Sys4NativeDeviceSceneState:Begin,End;"+
        "Sys4PreparedRangeRenderHost:PhysicalBeginScene,get_OuterCompositeB61C,SaveAndResetOuterMatrix,UpdateConfiguredView,UpdateQueuedWork,UpdateRecordAndDraw,get_SelectedTargetB548,PhysicalEndScene,PresentBackbuffer,RestoreOuterMatrix,ClearQueuedWork;"+
        "Sys4PreparedType0QueueHost:PhysicalBeginScene,SaveAndResetOuterMatrix,get_SelectedTarget,PhysicalEndScene;Sys4NativeOuterMatrixState:SaveAndReset,Identity,Restore;"+
        "Sys4NativeSurfaceTransitionQueue:get_Count,Clear;Sys4NativeRecordRegistry:IdAt,RequireExisting;Sys4PreparedRecordRasterHost:DrawForManager,RequireMatrix,Identity,Append;"+
        "Sys4NativeRecordMatrices:CopyWordsTo,RetainedWordsEqual;Sys4NativeSpriteDrawFacts:.ctor;Sys4RecordDrawTiming:Mark,Add;Sys4NativeAdjustedPivot:.ctor;"+
        "Sys4PreparedRecordMatrixHost:Compose,Identity,Translation,MatrixWord,SameKey;Sys4NativeMatrixMath:Read,Single;Sys4PreparedRecordMatrixHost+CacheEntry:.ctor;Sys4NativeClippedSprite:.ctor;"+
        "Sys4ExactWordMemo:Hash,Find;Sys4ExactWordMemo+Entry:.ctor;Sys4NativeSpritePositionWords:.ctor;"+
        "Sys4PreparedSpriteRasterHost:SetTransform,Begin16,ResolveSelectedDestination,ValidateActiveDestination,Submit;"+
        "Sys4NativeSpriteBatchState:Begin16,DrawPreparedQuad,End,Flush,TransformPending,TransformPendingCore;Sys4PreparedDividedSource:AddInteger;Sys4NativeSpriteTransformMath:Multiply;"+
        "Sys4CanonicalFrameHost+GatedResult:.ctor;";
}
}
