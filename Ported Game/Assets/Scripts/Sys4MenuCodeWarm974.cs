#nullable enable
namespace Kamidori.Scripting
{
// 974: the same as Sys4PlayCodeWarm971 for the menus: the Save/Load list, its question, the party page before it. The first list of a
// process spent 11 to 19 ms of one frame on compiling, the first question 14 to 16, the first party page 17 (player's own Mono runtime).
// The names come from three recorded routes (Title, Town, story; methods of 0.05 ms and more; Tools/Artifacts/Save974Frames/tools).
internal static class Sys4MenuCodeWarm974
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
        "Sys4CanonicalDevelopmentInput:AllowedSave,SaveHit,SaveUnwrittenZero;Sys4CanonicalDevelopmentTiming:Timed;Sys4CanonicalLoadAdmission946:.ctor,CheckFrames,Hash,Inspect,Keep974,Same974;"+
        "Sys4CanonicalLoadCaller736:ConfirmationCallAllowed,LoadContext;Sys4CanonicalRestoreModes837:Source855;"+
        "Sys4CanonicalSaveCaller956:EffectAllowed,ListedLoad970,LoadEntryAllowed,LoadMode970,LoadSlot,Menu,MenuEntryAllowed,SaveContext,SaveEntryAllowed,Selected,ShowPictures959;"+
        "Sys4CanonicalSaveListingGuard:Forbidden;Sys4CanonicalStoryRestoreProfile907:IsEvent965;Sys4DevelopmentSaves956:Admission,CopyIni,ReadSlot,ShownPicture959;"+
        "Sys4NativeLoadPreparation733:DemandSavedFrames;Sys4NativeTimingHost:RetireAsync,SleepTimedBranch;Sys4SaveListAhead974:Drop,Next,Picture,Sources,Take,Want,Watch,Worker;"+
        "WorkspaceHostClockJournal+Clock+BoundInput:ReadRawMouseHeldMask;";
    private const string Scripting=
        "Sys4AudioChannel:.ctor;Sys4AudioState:Stop;Sys4CanonicalDeviceStack:PrepareNext971;Sys4CanonicalLoadAhead965:Begin;Sys4CanonicalLoadAhead965+Round:Hurry,More,Same;Sys4CanonicalSession:BuildCore;"+
        "Sys4DirectSoundCom:ReleaseOwned;Sys4GlyphPacketSelection937+Snapshot:get_Item;Sys4InputState:SetPosition;Sys4NativeAdvLayouts:SetPosition;Sys4NativeDecoratedGlyphKey:Hash;"+
        "Sys4NativeDeviceInput:QueueMouseMessage,ReadRawMouseHeldMask,get_SkipActive;Sys4NativeDigitConfigurations:Available,Word,Write;Sys4NativeDirectSoundBank:ChannelRetired;"+
        "Sys4NativeDirectSoundChannel:Lock,PlayLoopingBuffer,Refill,Retire,Unlock,get_ControlPresent;Sys4NativeGameAdmission711:RequireHeader;Sys4NativeRangeRenderPass:Execute;"+
        "Sys4NativeRecordMatrices:SetScale;Sys4NativeRecordRegistry:EraseForCommand,EraseRangeForCommand;Sys4NativeResourceCursor:Close;Sys4NativeSaveContainer710:Keep974;"+
        "Sys4NativeSaveMetadataListing734:ReadSlotMetadata;Sys4NativeSaveResources764:.ctor,I,U;Sys4NativeSaveSlot710:.ctor,I,Integer,N,Read;"+
        "Sys4NativeSaveThumbnail735:Adopt974,Load,Open,Picture959,Sha,Source974,get_Answered956;Sys4NativeSaveThumbnail955:Decode;Sys4NativeSaveThumbnail955+Axis:.ctor;Sys4NativeSeManager:Stop;"+
        "Sys4NativeSlotMetadata734:.ctor,Field;Sys4NativeSoundBankProtocol:Start,StartCore;Sys4NativeSoundBufferPlayback:Stop,StopCore;Sys4NativeSoundOwnedChannel:Destroy,Start;"+
        "Sys4NativeSurfaceGeometryRegistry:LoadFileForCommand735,TryReadMetrics;Sys4NativeTimedRowSort746:Insertion,Less,Range,Sort;Sys4PreparedNativeDirectText:Character,Extent;"+
        "Sys4PreparedNativeFont+Glyph:get_AdvanceX;Sys4PreparedNativeRenderTargets:ClearSelected;Sys4PreparedRangeRenderHost:ClearSelectedTargetAndDepth,get_DeviceMode48C;Sys4PreparedRecordRasterHost:Append;"+
        "Sys4PreparedTargetRaster:ClearNative,get_Pictures971;Sys4RasterDevices971:Prepare;Sys4RasterDevices971+Reserve:.ctor,Touch;Sys4StringAddress:Offset;"+
        "Sys4TextState:AddTimedBranch,ResetTimedBranches,SortNativeTimedBranches746;Sys4TimedBranchRecord:.ctor;"+
        "Sys4TimerState:ObserveNativeTimedBranchOrigin742,RegisterCallback,SampleClock,SleepNativeTimedBranch,TryDispatchNativeCallback;"+
        "Sys4Vm:DispatchNativeMessageRegion,FlushNativeInput,TryBuildBranchChoices,TryResetBranchSelection,TrySampleClock,TrySaveSlotListingInstruction,TrySaveThumbnail735,TryWaitTimedBranch,remove_ManagedInstruction;";
}
}
