#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Runtime
{

public enum GameScreen
{
    Title,
    Configuration,
    EushullyRoom,
    PrologueReady,
    Canonical
}

public enum WorkspaceHostEventKind : byte
{
    ToggleAutoMessage = 1,
    ToggleSkipAllText = 2,
    YieldAfterAimReturn = 3,
    ActivateNativePresentation = 4
}

public readonly struct WorkspaceHostEvent
{
    public int InputIndex { get; }
    public WorkspaceHostEventKind Kind { get; }

    public WorkspaceHostEvent(int inputIndex, WorkspaceHostEventKind kind)
    {
        InputIndex = inputIndex;
        Kind = kind;
    }
}

public enum GameTickStatus
{
    Advanced,
    FrameLimitReached,
    Terminal
}

public readonly struct GameTickResult
{
    public GameTickStatus Status { get; }
    public Sys4VmTrace Trace { get; }
    public string Reason { get; }

    public GameTickResult(GameTickStatus status, Sys4VmTrace trace, string reason)
    {
        Status = status;
        Trace = trace;
        Reason = reason;
    }
}

public sealed class ConfigurationInfo
{
    public VfsEntry ScriptEntry { get; }
    public Sys4Script Document { get; }
    public Sys4Vm Vm { get; }
    public Sys4VmTrace VmTrace { get; private set; }

    public ConfigurationInfo(VfsEntry scriptEntry, Sys4Script document, Sys4Vm vm, Sys4VmTrace vmTrace)
    {
        ScriptEntry = scriptEntry;
        Document = document;
        Vm = vm;
        VmTrace = vmTrace;
    }

    public Sys4VmTrace Tick(Sys4InputSnapshot input, int virtualMilliseconds,
        int instructionLimitPerFrame = 100000)
    {
        Vm.InputState.ManagerInputDispatchEnabled = true;
        Vm.InputState.ApplyHostSnapshot(input);
        var slices = Math.Max(1, virtualMilliseconds);
        for (var slice = 0; slice < slices; slice++)
        {
            if (VmTrace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                break;
            VmTrace = Vm.StepFrame(instructionLimitPerFrame);
        }
        return VmTrace;
    }
}

public sealed class EushullyRoomInfo
{
    public VfsEntry ScriptEntry { get; }
    public Sys4Script Document { get; }
    public Sys4Vm Vm { get; }
    public IReadOnlyDictionary<int, string> SpeakerNames { get; }
    public GalleryCgCatalog GalleryCatalog { get; }
    public ReplaySceneCatalog ReplayCatalog { get; }
    public Sys4VmTrace VmTrace { get; private set; }

    public EushullyRoomInfo(VfsEntry scriptEntry, Sys4Script document, Sys4Vm vm, Sys4VmTrace vmTrace,
        IReadOnlyDictionary<int, string> speakerNames, GalleryCgCatalog galleryCatalog,
        ReplaySceneCatalog replayCatalog)
    {
        ScriptEntry = scriptEntry;
        Document = document;
        Vm = vm;
        VmTrace = vmTrace;
        SpeakerNames = speakerNames;
        GalleryCatalog = galleryCatalog;
        ReplayCatalog = replayCatalog;
    }

    public Sys4VmTrace Tick(Sys4InputSnapshot input, int virtualMilliseconds,
        int instructionLimitPerFrame = 100000)
    {
        Vm.InputState.ManagerInputDispatchEnabled = true;
        // The native UI binds Confirm to manager action 4, while opcode 0x72
        // acknowledges a message with action 6. This is the same recovered
        // bridge used by the gameplay scheduler; triggered input is flushed by
        // the VM after one acknowledgement, so one press cannot drain lines.
        var effectiveTriggeredMask = input.TriggeredActionMask;
        if (Vm.TextState.MessageAcknowledgementPending &&
            (effectiveTriggeredMask & (1u << 4)) != 0)
            effectiveTriggeredMask |= 1u << 6;
        Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(input.IsAvailable,
            input.PhysicalLeftButtonDown, input.PhysicalRightButtonDown,
            input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask, effectiveTriggeredMask, input.WheelDelta));
        var slices = Math.Max(1, virtualMilliseconds);
        for (var slice = 0; slice < slices; slice++)
        {
            if (VmTrace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                break;
            var timeBefore = Vm.TimerState.VirtualTimeMilliseconds;
            VmTrace = Vm.StepFrame(instructionLimitPerFrame);
            // A registered-scene entry yield is a host safety boundary, not the
            // ROOM scripts' ordinary Sleep(0). Present one protected frame before
            // any child opcode can execute.
            if (VmTrace.StopReason == Sys4VmStopReason.Waiting &&
                VmTrace.StopLabel.StartsWith("external-call-yield:", StringComparison.Ordinal))
                break;
            // ROOM/CGMODE/MMODE use Win32 Sleep(0): it yields execution without adding a
            // requested delay, while their 0xCC/0xCD callbacks still measure wall time.
            // One host slice represents one elapsed millisecond only when bytecode did not
            // advance the virtual clock itself.
            if (Vm.TimerState.VirtualTimeMilliseconds == timeBefore)
                Vm.TimerState.AdvanceHostTime(1);
        }
        return VmTrace;
    }
}

public sealed class PrologueReadyInfo
{
    private Sys4Script? _cachedFieldDocument;
    private long _cachedFieldFileLength;
    private long _cachedFieldWriteTime;
    // SC0000's native scene-resource slot initializer. The original host invokes module
    // initialization before scene entry; the script also calls this idempotent routine from
    // its cold-start branch at 0x1E28. Running the script-owned routine here prevents globals
    // inherited from GAMESTART/external modules from bypassing the slot table setup.
    private const uint FirstSceneResourceSlotInitializerWordOffset = 0x20EC7;
    private const uint FirstSceneEntityIdentityBase = 0xFD43B;
    private const int FirstSceneEntityIdentityCount = 10;
    public VfsEntry StartupScript { get; }
    public VfsEntry FirstScene { get; }
    public VfsEntry FirstField { get; }
    public VfsEntry TutorialScene { get; }
    public VfsEntry MovementTutorialScene { get; }
    public Sys4Script StartupDocument { get; }
    public Sys4Script FirstSceneDocument { get; }
    public Sys4Script TutorialSceneDocument { get; }
    public Sys4Script MovementTutorialSceneDocument { get; }
    public VfsEntry FirstBattleTutorialScene { get; }
    public Sys4Script FirstBattleTutorialSceneDocument { get; }
    public IReadOnlyDictionary<int, string> SpeakerNames { get; }
    public Sys4Header FirstSceneHeader => FirstSceneDocument.Header;
    public Sys4VmTrace VmTrace { get; private set; }
    public Sys4VmTrace? StartupCompletionTrace { get; private set; }
    public Sys4VmTrace? CompletedSceneTrace { get; private set; }
    public Sys4VmTrace? CompletedPostFieldSceneTrace { get; private set; }
    public Sys4VmTrace? CompletedFieldTrace { get; private set; }
    public Sys4VmTrace? SchedulerStartupTrace { get; private set; }
    public Sys4VmTrace? PostFieldSceneTrace { get; private set; }
    public int StartupCompletionLocalState { get; private set; }
    public int RootTransitionCount { get; private set; }
    public int SchedulerReturnCount { get; private set; }
    public Sys4Vm Vm { get; }
    public uint? InputDispatcherWordOffset { get; }
    public uint LastDeliveredActionMask { get; private set; }
    public int HostInputDispatchCount { get; private set; }
    public string NextUnsupported =>
        $"opcode 0x{VmTrace.StopOpcode:X} at 0x{VmTrace.StopByteOffset:X}";

    public PrologueReadyInfo(VfsEntry startupScript, VfsEntry firstScene, VfsEntry firstField,
        VfsEntry tutorialScene, VfsEntry movementTutorialScene, VfsEntry firstBattleTutorialScene, Sys4Script startupDocument,
        Sys4Script firstSceneDocument, Sys4Script tutorialSceneDocument,
        Sys4Script movementTutorialSceneDocument, Sys4Script firstBattleTutorialSceneDocument,
        IReadOnlyDictionary<int, string> speakerNames,
        Sys4Vm vm, Sys4VmTrace vmTrace)
    {
        StartupScript = startupScript;
        FirstScene = firstScene;
        FirstField = firstField;
        TutorialScene = tutorialScene;
        MovementTutorialScene = movementTutorialScene;
        StartupDocument = startupDocument;
        FirstSceneDocument = firstSceneDocument;
        TutorialSceneDocument = tutorialSceneDocument;
        MovementTutorialSceneDocument = movementTutorialSceneDocument;
        FirstBattleTutorialScene = firstBattleTutorialScene;
        FirstBattleTutorialSceneDocument = firstBattleTutorialSceneDocument;
        SpeakerNames = speakerNames;
        Vm = vm;
        VmTrace = vmTrace;
        InputDispatcherWordOffset = FindInputDispatcher(startupDocument);
    }

    public Sys4VmTrace StepFrame(int stepLimit = 100000)
    {
        VmTrace = Vm.StepFrame(stepLimit);
        return VmTrace;
    }

    public bool TryDispatchHostInput(uint actionMask, out string? error)
    {
        error = null;
        if (actionMask == 0)
            return true;
        if (InputDispatcherWordOffset == null)
        {
            error = "script has no external input dispatcher";
            return false;
        }
        if (!Vm.TryInvokeHostSubroutine(InputDispatcherWordOffset.Value, out error))
            return false;
        LastDeliveredActionMask = actionMask;
        HostInputDispatchCount++;
        return true;
    }

    public bool TryEnterFirstScene(int stepLimit, out string? error)
    {
        error = null;
        if (VmTrace.StopReason != Sys4VmStopReason.Completed || VmTrace.StopOpcode != 0x2 ||
            VmTrace.StopByteOffset != 0x6BB8 || VmTrace.ActiveScriptId != null ||
            VmTrace.ActiveScriptName != "root")
            return false;
        if (!Vm.TryGetGlobalInteger(0, out var state) || state != 1 ||
            !Vm.TryGetGlobalInteger(2, out var previousState) || previousState != 0)
        {
            error = "completed startup root has unexpected host state";
            return false;
        }

        StartupCompletionTrace = VmTrace;
        Vm.TryGetLocalInteger(0x3F4, out var completedLocalState);
        StartupCompletionLocalState = completedLocalState;
        if (Vm.InteractiveMessageWaits)
            Vm.InputState.FlushTriggeredInput();
        Vm.StartRootScript(FirstSceneDocument, FirstScene.LogicalId);
        // Native scene context supplies ten stable entity identities. SC0000 indexes this
        // table for backgrounds and portraits; zero-filled managed globals collapse every
        // entity onto layer zero and let a portrait erase the outdoor background.
        for (var entityId = 0; entityId < FirstSceneEntityIdentityCount; entityId++)
            Vm.SetGlobalInteger(FirstSceneEntityIdentityBase + (uint)entityId, entityId);
        if (!Vm.TryInvokeHostSubroutine(FirstSceneResourceSlotInitializerWordOffset, out error))
            return false;
        RootTransitionCount++;
        VmTrace = Vm.StepFrame(stepLimit);
        return true;
    }

    public bool TryAdvanceCompletedScript(int stepLimit, out string? error)
    {
        error = null;
        if (VmTrace.StopReason != Sys4VmStopReason.Completed || VmTrace.StopOpcode != 0x2)
            return false;
        if (VmTrace.ActiveScriptName == "root")
            return TryEnterFirstScene(stepLimit, out error);
        if (string.Equals(VmTrace.ActiveScriptName, FirstField.LogicalId, StringComparison.OrdinalIgnoreCase) &&
            VmTrace.StopByteOffset == 0x33784)
        {
            if (!Vm.TryGetGlobalInteger(0, out var fieldState) || fieldState != 1 ||
                !Vm.TryGetGlobalInteger(2, out var fieldPreviousState) || fieldPreviousState != 4)
            {
                error = "completed FIELD root has unexpected scheduler state";
                return false;
            }

            CompletedFieldTrace = VmTrace;
            if (!Vm.TryGetGlobalInteger(0xFEC10, out var scenarioEvent))
            {
                error = "FIELD did not publish a scenario event";
                return false;
            }

            var scenarioTarget = scenarioEvent switch
            {
                0x7D0 => (TutorialSceneDocument, TutorialScene.LogicalId),
                0x9C4 => (MovementTutorialSceneDocument, MovementTutorialScene.LogicalId),
                // Actual first BTL cleanup publishes 4500; SC4500@0x2650
                // explicitly admits that selector before its tutorial branch.
                0x1194 => (FirstBattleTutorialSceneDocument, FirstBattleTutorialScene.LogicalId),
                _ => ((Sys4Script?)null, "")
            };
            if (scenarioTarget.Item1 == null)
            {
                error = $"FIELD requested unsupported scenario event 0x{scenarioEvent:X}";
                return false;
            }

            // FIELD publishes the decimal scenario number in fec10: 2000 selects SC2000 for
            // dungeon entry, then the accepted first movement publishes 2500 for SC2500.
            Vm.RenderState.PrepareScenarioSceneHandoff();
            // The physical click that confirms a FIELD command belongs to FIELD. Native scheduler
            // ownership changes before SC2500 begins, so that edge cannot also acknowledge the
            // scenario's first message wait in the same host update.
            if (Vm.InteractiveMessageWaits)
                Vm.InputState.FlushTriggeredInput();
            Vm.StartRootScript(scenarioTarget.Item1, scenarioTarget.Item2);
            SchedulerReturnCount++;
            VmTrace = Vm.StepFrame(Math.Min(stepLimit, 5000));
            PostFieldSceneTrace = VmTrace;
            return true;
        }
        var completedScenario =
            string.Equals(VmTrace.ActiveScriptName, FirstScene.LogicalId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(VmTrace.ActiveScriptName, TutorialScene.LogicalId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(VmTrace.ActiveScriptName, MovementTutorialScene.LogicalId,
                StringComparison.OrdinalIgnoreCase) ||
            string.Equals(VmTrace.ActiveScriptName, FirstBattleTutorialScene.LogicalId,
                StringComparison.OrdinalIgnoreCase);
        if (!completedScenario ||
            VmTrace.StopByteOffset != 0x18FC)
            return false;
        if (!Vm.TryGetGlobalInteger(0, out var state) || state != 4 ||
            !Vm.TryGetGlobalInteger(2, out var previousState) || previousState != 1)
        {
            error = "completed first-scene root has unexpected scheduler state";
            return false;
        }

        if (CompletedFieldTrace == null)
            CompletedSceneTrace = VmTrace;
        else
            CompletedPostFieldSceneTrace = VmTrace;
        // Native top-level state 4 is the FIELD module. SC0000 also pins stage 1 and
        // tutorial selectors 0/0 immediately before returning, so preserve all VM
        // globals/subsystems and replace only the completed root context.
        Sys4Script firstFieldDocument;
        try
        {
            var fieldFile=new FileInfo(FirstField.SourcePath);
            var length=fieldFile.Length;var writeTime=fieldFile.LastWriteTimeUtc.Ticks;
            if(_cachedFieldDocument==null||length!=_cachedFieldFileLength||writeTime!=_cachedFieldWriteTime)
            {
                var parsed=Sys4ScriptParser.Parse(FirstField.ReadAllBytes());
                _cachedFieldDocument=parsed;_cachedFieldFileLength=length;_cachedFieldWriteTime=writeTime;
            }
            firstFieldDocument=_cachedFieldDocument;
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or Sys4FormatException)
        {
            error = $"FIELD scheduler target could not be loaded: {exception.Message}";
            return false;
        }
        if (CompletedFieldTrace != null && !Vm.RenderState.RestoreScenarioFieldContext())
        {
            error = "completed FIELD scenario has no suspended renderer context";
            return false;
        }
        if (CompletedFieldTrace != null)
            Vm.MouseRegionState.ResetForScriptHandoff();
        Vm.StartRootScript(firstFieldDocument, FirstField.LogicalId);
        SchedulerReturnCount++;
        // FIELD is much larger than an ADV scene. Bound the first scheduler slice so
        // headless analysis cannot hide its first honest frontier inside one long tick.
        VmTrace = Vm.StepFrame(Math.Min(stepLimit, 5000));
        SchedulerStartupTrace = VmTrace;
        return true;
    }

    private static uint? FindInputDispatcher(Sys4Script script)
    {
        for (var i = 0; i + 2 < script.Instructions.Count; i++)
        {
            var first = script.Instructions[i];
            var second = script.Instructions[i + 1];
            var third = script.Instructions[i + 2];
            if (first.Opcode == 0xFF && second.Opcode == 0x100 && third.Opcode == 0x5 &&
                second.ByteOffset == first.ByteOffset + 4 && third.ByteOffset == second.ByteOffset + 4)
                return first.WordOffset;
        }
        return null;
    }
}

public sealed class GameSession
{
    private readonly IReadOnlyVfs _vfs;
    private ICanonicalGameSessionOwner? _canonicalOwner;
    private Sys4VmTrace? _canonicalTrace;
    private int _canonicalSteps;
    private bool _canonicalInteractiveLifetime;
    internal bool CanonicalInteractiveLifetime=>_canonicalInteractiveLifetime;
    private bool _canonicalWorkPending;
    private bool _canonicalStepInProgress;
    private bool _canonicalStepFailed;
    internal bool CanonicalWorkPending=>_canonicalWorkPending;
    // 669W: the last canonical pass ended at the timed-branch manager's post-dispatch Sleep(0) (see Sys4Vm.LastPassEndedTimedBranchDispatch).
    internal bool CanonicalTimedBranchDispatchYield=>_canonicalOwner!=null&&!_canonicalWorkPending&&_canonicalOwner.Vm.LastPassEndedTimedBranchDispatch;
    internal int CanonicalContinuationCount {get;private set;}
    public bool HasCanonicalSession=>_canonicalOwner!=null;
    public Sys4Vm? ActiveVm=>_canonicalOwner?.Vm??Prologue?.Vm;
    // Vanilla GAMESTART iterates item IDs [0,2000); REWARD reads this same
    // quantity bank and ADDITEM is its authored mutation owner. See
    // Doc/GameplayReconstruction619.md. No cache, legacy fallback or host grant.
    public bool TryReadCanonicalItemQuantity(int itemId,out int quantity)
    {
        if(itemId<0||itemId>=2000)throw new ArgumentOutOfRangeException(nameof(itemId));
        return TryReadCanonicalGameplayInteger(0x7EA4Fu+(uint)itemId,out quantity);
    }
    // CHECKRECIPE scans [0,2000), publishes G8115F[id]=1, and preserves
    // already-known entries. Raw value/presence is retained; see gameplay620.
    public bool TryReadCanonicalRecipeFlag(int recipeId,out int flag)
    {
        if(recipeId<0||recipeId>=2000)throw new ArgumentOutOfRangeException(nameof(recipeId));
        return TryReadCanonicalGameplayInteger(0x8115Fu+(uint)recipeId,out flag);
    }
    // SETEQUIP rebuilds this 2000-entry assignment bank from roster slots
    // and acquired category-2 linked entries. It is distinct from free stock.
    public bool TryReadCanonicalItemAssignmentCount(int itemId,out int count)
    {
        if(itemId<0||itemId>=2000)throw new ArgumentOutOfRangeException(nameof(itemId));
        return TryReadCanonicalGameplayInteger(0x318D48u+(uint)itemId,out count);
    }
    private bool TryReadCanonicalGameplayInteger(uint address,out int value)
    {
        value=0;
        if(_canonicalOwner==null)return false;
        var vm=_canonicalOwner.Vm;
        if(_canonicalStepInProgress||_canonicalStepFailed||_canonicalWorkPending||vm.RenderState.AtomicUpdateDepth!=0||vm.NativeHostField635D8!=0)
            throw new InvalidOperationException("Canonical gameplay transaction is incomplete.");
        if(_canonicalTrace!=null&&_canonicalTrace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
            throw new InvalidOperationException("A failed canonical pass cannot publish gameplay state.");
        return vm.TryGetGlobalInteger(address,out value);
    }
    internal int NativeInputOrdinal=>_hostInputOrdinal;
    internal void AttachCanonicalOwner(ICanonicalGameSessionOwner owner)
    {
        if(owner==null)throw new ArgumentNullException(nameof(owner));
        if(_canonicalOwner!=null||Prologue!=null||Configuration!=null||EushullyRoom!=null||_nativePresentation!=null)
            throw new InvalidOperationException("Canonical adoption requires an inactive GameSession.");
        if(_hostInputOrdinal!=0||_recordedInputs.Count!=0||_recordedHostEvents.Count!=0)
            throw new InvalidOperationException("Canonical adoption requires a fresh input/journal epoch.");
        if(!ReferenceEquals(owner.Vfs,_vfs))throw new InvalidOperationException("Canonical owner must use this session's VFS.");
        owner.Vm.EnableCanonicalInstructionContinuations(); // legacy/native save-policy profiles remain unchanged.
        _canonicalOwner=owner;_canonicalTrace=null;_canonicalSteps=0;_canonicalInteractiveLifetime=false;_canonicalWorkPending=false;_canonicalStepInProgress=false;_canonicalStepFailed=false;CanonicalContinuationCount=0;Screen=GameScreen.Canonical;
    }
    // A normal user session has no diagnostic host-pass deadline. Selection is
    // explicit and before execution; it cannot hide a failed/exhausted test run.
    internal void UseInteractiveCanonicalLifetime()
    {
        if(_canonicalOwner==null||_canonicalSteps!=0||_canonicalStepInProgress||_canonicalStepFailed)
            throw new InvalidOperationException("Interactive lifetime requires an unstarted canonical owner.");
        _canonicalInteractiveLifetime=true;
    }
    internal Sys4CanonicalFrameHost.GatedResult? PresentCanonicalFrame()
    {
        if(_canonicalOwner==null)throw new InvalidOperationException("No canonical session.");
        if(_canonicalWorkPending)throw new InvalidOperationException("Canonical instruction work is incomplete; partial presentation is unavailable.");
        if(_canonicalTrace!=null&&_canonicalTrace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
            throw new InvalidOperationException("A failed/terminated canonical pass cannot publish another frame.");
        return _canonicalOwner.PresentFrame();
    }
    internal void EndCanonicalSession()
    {
        if(_canonicalOwner==null)return;
        _canonicalOwner.Dispose(); // retain the failed owner if retirement is not proven.
        _canonicalOwner=null;_canonicalInteractiveLifetime=false;_canonicalWorkPending=false;Screen=GameScreen.Title;
    }
    private void RequireLegacySessionEntry()
    {if(_canonicalOwner!=null)throw new InvalidOperationException("Canonical script scheduling owns this session; legacy entry is unavailable.");}
    private WorkspaceStartupConfiguration? _replayStartupConfiguration;
    internal WorkspaceStartupConfiguration? StartupConfiguration { get; private set; }
    private readonly Dictionary<(VfsSourceKind,string,long,int,long,long),LegacyImageDimensions> _textureDimensions = new();
    private readonly object _textureDimensionsGate=new();
    private readonly List<Sys4InputSnapshot> _recordedInputs = new();
    private readonly List<WorkspaceHostEvent> _recordedHostEvents = new();
    private bool _recordInputHistory = true;
    internal void StopRecordingCanonicalDevelopmentInputs()
    {
        if(_canonicalOwner==null||!_canonicalInteractiveLifetime||_canonicalWorkPending||_canonicalStepInProgress||_canonicalStepFailed)
            throw new InvalidOperationException("Development input recording can stop only at a complete interactive canonical boundary.");
        _recordInputHistory=false;
    }
    internal bool TrackNativeInputBanks {get;set;}
    internal Func<Sys4Vm,bool,WorkspaceNativePresentationBindings>? NativePresentationFactory {get;set;}
    private WorkspaceNativePresentationRuntime? _nativePresentation;
    private WorkspaceHostClockJournal? _replayHostClock;
    private int _hostInputOrdinal;
    internal WorkspaceHostClockJournal? NativeTimingJournal=>_nativePresentation?.Journal;
    // Owned numeric prefix inspection only; unset in production. Called once
    // after replay preferences are applied and before GAMESTART executes.
    internal Action<Sys4Vm>? PreparedPrologueVmObserver {get;set;}
    internal void ValidateNativeSavePolicy()
    {
        if(_canonicalOwner!=null)throw new InvalidOperationException("Canonical owner checkpoint/versioning is not yet integrated; saving is unavailable.");
        if(Prologue!.Vm.TimerState.UsesCompatibilityCallbackPhase)
            throw new InvalidOperationException("Development compatibility callback phase has no verified save policy; saving is unavailable.");
        Prologue!.Vm.AudioState.ValidateNativeSoundSave();
        if(Prologue!.Vm.TimerState.NativeClockEnabled&&_nativePresentation==null)
            throw new InvalidOperationException("Recorded native timing requires a versioned workspace save journal; activation is not integrated.");
        _nativePresentation?.ValidateSave();
    }
    internal void ResumeNativePresentation()
    {
        _nativePresentation?.Resume();
        if(_nativePresentation!=null&&MovieRuntimeFactory!=null)AttachMovieRuntime(MovieRuntimeFactory(Prologue!.Vm));
    }
    private int _frameLimit = int.MaxValue;
    private int _instructionLimitPerFrame = 100000;
    private bool _interactiveMessageWaits;
    private bool _pendingLeftClick;
    private bool _pendingRightClick;
    private int _clickLatchTimerDispatchCount;
    private Sys4GlobalDataSnapshot? _configurationGlobals;
    private readonly int[] _configurationVolumes = new int[5];
    private readonly int[] _configurationEnables = new int[5];
    private readonly int[] _configurationBindings = new int[32];
    private bool _hasConfigurationState;
    private int _configurationMessageSpeed;
    private int _configurationVoicedDelay;
    private int _configurationUnvoicedDelay;
    private int _configurationMessageAlpha;
    // INITCONFIG.BIN writes these six values to globals 0x3211..0x3216;
    // INITCONFIG2.BIN forwards indices 0..5 through opcode 0x107.
    private static readonly int[] AuthoredDefaultControllerBindings = { 0, 3, 2, 1, 6, 7 };
    public GameScreen Screen { get; private set; } = GameScreen.Title;
    public PrologueReadyInfo? Prologue { get; private set; }
    public ConfigurationInfo? Configuration { get; private set; }
    public EushullyRoomInfo? EushullyRoom { get; private set; }
    public RegisteredSceneSafetyPolicy RegisteredSceneSafety { get; } = new();
    public int ConfirmRetryCount { get; private set; }
    public int ConfirmRetryPhase => 0;
    public bool LastConfirmWasUnconsumed { get; private set; }
    public Sys4InputState TitleInputState { get; } = new();
    public IReadOnlyList<Sys4InputSnapshot> RecordedInputs => _recordedInputs;
    public IReadOnlyList<WorkspaceHostEvent> RecordedHostEvents => _recordedHostEvents;
    public WorkspaceMovieJournal MovieJournal { get; private set; } = new();
    private WorkspaceMovieJournal? _replayMovieJournal;
    public Func<Sys4Vm,ISys4MovieRuntime>? MovieRuntimeFactory { get; set; }
    public void AttachMovieRuntime(ISys4MovieRuntime backend)
    {
        RequireLegacySessionEntry();
        var vm=Prologue?.Vm??throw new InvalidOperationException("Movie runtime requires an active game.");
        vm.MovieRuntime=MovieJournal.Record(vm,_vfs,backend,
            vm.MovieRuntime==null?0:WorkspaceMovieJournal.UpdateOrdinal(vm.MovieRuntime));
    }
    public int FrameLimit
    {
        get => _frameLimit;
        set => _frameLimit = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public int InstructionLimitPerFrame
    {
        get => _instructionLimitPerFrame;
        set => _instructionLimitPerFrame = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public bool InteractiveMessageWaits
    {
        get => _interactiveMessageWaits;
        set
        {
            _interactiveMessageWaits = value;
            if (Prologue != null)
                Prologue.Vm.InteractiveMessageWaits = value;
        }
    }

    private uint _randomState;

    public GameSession(IReadOnlyVfs vfs, uint? startupTickMilliseconds = null)
    {
        _vfs = vfs;
        _randomState = CreateNativeStartupRandomState(
            startupTickMilliseconds ?? unchecked((uint)Environment.TickCount));
        for (var index = 0; index < AuthoredDefaultControllerBindings.Length; index++)
            TitleInputState.TrySetNativeBinding(index, AuthoredDefaultControllerBindings[index]);
    }

    private bool ResourceExists(int sourceId)
    {
        try
        {
            _vfs.ResolveNumeric(sourceId);
            return true;
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or InvalidDataException or
                                          NotSupportedException)
        {
            return false;
        }
    }

    private LegacyImageDimensions? ResolveTextureDimensions(int sourceId)
    {
        try
        {
            var entry=_vfs.ResolveNumeric(sourceId);
            var stamp=entry.SourceFileStamp;
            if(stamp==null)
            {
                var file=new FileInfo(entry.SourcePath);
                stamp=(file.Length,file.LastWriteTimeUtc.Ticks);
            }
            var key=(entry.SourceKind,entry.SourcePath,entry.Offset,entry.Length,stamp.Value.Length,stamp.Value.LastWriteTicks);
            lock(_textureDimensionsGate)if(_textureDimensions.TryGetValue(key,out var cached))return cached;
            if(!LegacyImageMetadata.TryRead(entry.ReadAllBytes(),out var dimensions))return null;
            lock(_textureDimensionsGate)_textureDimensions[key]=dimensions;
            return dimensions;
        }
        catch(Exception exception) when(exception is IOException or ArgumentException){return null;}
    }

    public IReadOnlyList<int> CurrentBattleImageSources()
    {
        var vm=Prologue?.Vm??throw new InvalidOperationException("Battle preparation requires active game.");
        var battle=Sys4ScriptParser.Parse(_vfs.ReadAllBytes("BTL.BIN"));
        return Sys4BattleMovieCatalog.CurrentBattleImageSources(vm,battle)
            .Concat(Sys4BattleMovieCatalog.DeclaredImageSources(Prologue!.FirstBattleTutorialSceneDocument))
            .Distinct().OrderBy(id=>id).ToArray();
    }
    public IReadOnlyList<int> CurrentBattleSoundSources()
    {
        var vm=Prologue?.Vm??throw new InvalidOperationException("Battle preparation requires active game.");
        var catalog=new Sys4BattleMovieCatalog(Sys4ScriptParser.Parse(_vfs.ReadAllBytes("BTANINIT.BIN")));
        var current=new List<int>();
        foreach(var name in new[]{"BTL.BIN","CALCDMG.BIN","COMMITBTL.BIN","ADDEXP.BIN","REWARD.BIN","ADDITEM.BIN"})
            current.AddRange(Sys4BattleMovieCatalog.DeclaredSoundSources(Sys4ScriptParser.Parse(_vfs.ReadAllBytes(name))));
        for(var channel=0;channel<13;channel++)
            if(vm.AudioState.TryGetChannel(channel,out var state)&&state.SoundId>=0)current.Add(state.SoundId);
        if(vm.AudioState.VoiceSoundId>0)current.Add(vm.AudioState.VoiceSoundId);
        return current.Concat(catalog.CurrentUnitSoundSources(vm))
            .Concat(Sys4BattleMovieCatalog.DeclaredSoundSources(Prologue!.FirstBattleTutorialSceneDocument))
            .Distinct().OrderBy(id=>id).ToArray();
    }
    public IReadOnlyList<int> CurrentBattleBgmTracks()
    {
        var vm=Prologue?.Vm??throw new InvalidOperationException("Battle preparation requires active game.");
        var battle=Sys4ScriptParser.Parse(_vfs.ReadAllBytes("BTL.BIN"));
        var field=Sys4ScriptParser.Parse(_vfs.ReadAllBytes("FIELD.BIN"));
        return new[]{vm.AudioState.BgmSoundId}.Concat(Sys4BattleMovieCatalog.DeclaredBgmTracks(vm,battle,field))
            .Concat(Sys4BattleMovieCatalog.CurrentUnitBattleBgmAlternatives(vm,field))
            .Concat(Sys4BattleMovieCatalog.DeclaredBgmTracks(vm,Prologue!.FirstBattleTutorialSceneDocument))
            .Where(id=>id>0).Distinct().OrderBy(id=>id).ToArray();
    }

    public Task PrepareBattleAssetsAsync()
    {
        var vm=Prologue?.Vm??throw new InvalidOperationException("Battle preparation requires active game.");
        var images=CurrentBattleImageSources();
        return Task.Run(()=>
        {
            BattleCodePreparation.Prepare();
            foreach(var resource in images)ResolveTextureDimensions(resource);
            // Parse immutable first-battle helper documents only; never execute
            // them or speculate outcomes. Numeric ordinals come from SYS4INI.
            var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {"BTL.BIN","BTANINIT.BIN","CALCDMG.BIN","COMMITBTL.BIN","ADDEXP.BIN","REWARD.BIN","ADDITEM.BIN"};
            var index=Sys4IndexReader.Read(_vfs.ReadAllBytes("SYS4INI.BIN"));
            for(var ordinal=0;ordinal<index.Entries.Count;ordinal++)
                if(names.Contains(index.Entries[ordinal].Name))vm.ExternalScriptResolver!(ordinal);
        });
    }

    // AGE seeds MSVCRT rand from timeGetTime()/100, consumes one nonzero paired
    // value, then reseeds from eight more paired values. This is the recovered
    // constructor at 0x0041415D..0x00414268, not a room-specific approximation.
    public static uint CreateNativeStartupRandomState(uint timeGetTimeMilliseconds)
    {
        return Sys4NativeConstructorRandom.Prepare(timeGetTimeMilliseconds).Reseed;
    }

    public EushullyRoomInfo StartEushullyRoom()
    {
        RequireLegacySessionEntry();
        var entry = _vfs.Resolve("ROOM.BIN");
        var document = Sys4ScriptParser.Parse(entry.ReadAllBytes());
        var speakerNames = Sys4SpeakerNameResolver.ExtractNameCatalog(
            Sys4ScriptParser.Parse(_vfs.Resolve("CNINIT.BIN").ReadAllBytes()));
        var externalScripts = new Dictionary<int, Sys4ResolvedScript>();
        Sys4ResolvedScript ResolveExternalScript(int scriptId)
        {
            if (externalScripts.TryGetValue(scriptId, out var cached))
                return cached;
            var scriptEntry = _vfs.ResolveNumeric(scriptId);
            var resolved = new Sys4ResolvedScript(scriptId, scriptEntry.LogicalId,
                Sys4ScriptParser.Parse(scriptEntry.ReadAllBytes()));
            externalScripts.Add(scriptId, resolved);
            return resolved;
        }

        var bootstrapVm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists,
            FontCatalog = Font.GetOSInstalledFontNames()
        };
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT.BIN"));
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT2.BIN"));

        var vm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists,
            FontCatalog = bootstrapVm.FontCatalog
        };
        vm.ApplyGlobalDataSnapshot(bootstrapVm.CaptureGlobalDataSnapshot());
        vm.ApplyPreferenceGlobalDataSnapshot(bootstrapVm.CapturePreferenceGlobalDataSnapshot());
        if (_configurationGlobals != null)
            vm.ApplyPreferenceGlobalDataSnapshot(_configurationGlobals);
        for (var bank = 0; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeVolumeBank(bank, out var volume))
                vm.AudioState.TrySetNativeVolumeBank(bank, volume);
        for (var bank = 1; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeEnableBank(bank, out var enabled))
                vm.AudioState.TrySetNativeEnableBank(bank, enabled);
        for (var index = 0; index < 32; index++)
            if (TitleInputState.TryGetNativeBinding(index, out var binding))
                vm.InputState.TrySetNativeBinding(index, binding);
        vm.SetRandomSeed(_randomState);
        vm.StartRootScript(document, entry.LogicalId);
        var trace = vm.StepFrame(10_000_000);
        _randomState = vm.RandomState;
        var galleryCatalog = GalleryCgCatalog.Read(vm, ResourceExists);
        var replayCatalog = RegisterReplaySceneSafety(vm);
        vm.InteractiveExternalCallPredicate = RegisteredSceneSafety.IsRegisteredScene;
        vm.YieldAfterExternalCallPredicate = RegisteredSceneSafety.Protects;
        vm.SuppressVoiceForExternalCallPredicate = id =>
            id == AppendixPresentationPolicy.ScriptId;
        EushullyRoom = new EushullyRoomInfo(entry, document, vm, trace, speakerNames,
            galleryCatalog, replayCatalog);
        Configuration = null;
        Prologue = null;
        Screen = GameScreen.EushullyRoom;
        return EushullyRoom;
    }

    public ConfigurationInfo StartConfiguration(int currentBgmSoundId = 0, int currentBgmLoopMode = 0,
        int nativeField898 = 0)
    {
        RequireLegacySessionEntry();
        var entry = _vfs.Resolve("CONFIG.BIN");
        var document = Sys4ScriptParser.Parse(entry.ReadAllBytes());
        var externalScripts = new Dictionary<int, Sys4ResolvedScript>();
        Sys4ResolvedScript ResolveExternalScript(int scriptId)
        {
            if (externalScripts.TryGetValue(scriptId, out var cached))
                return cached;
            var scriptEntry = _vfs.ResolveNumeric(scriptId);
            var resolved = new Sys4ResolvedScript(scriptId, scriptEntry.LogicalId,
                Sys4ScriptParser.Parse(scriptEntry.ReadAllBytes()));
            externalScripts.Add(scriptId, resolved);
            return resolved;
        }

        var fontCatalog = Font.GetOSInstalledFontNames();
        var bootstrapVm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists,
            FontCatalog = fontCatalog
        };
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT.BIN"));
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT2.BIN"));
        // PP3 persistent current-data loading is not present yet. Native first-run
        // behavior therefore comes from CONFIG's own authored initialization chain.
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INITCONFIG.BIN"));
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INITCONFIG2.BIN"));
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("CHECKCONFIG.BIN"));

        var vm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists,
            FontCatalog = fontCatalog
        };
        vm.ApplyGlobalDataSnapshot(bootstrapVm.CaptureGlobalDataSnapshot());
        vm.ApplyPreferenceGlobalDataSnapshot(bootstrapVm.CapturePreferenceGlobalDataSnapshot());
        if (_configurationGlobals != null)
            vm.ApplyPreferenceGlobalDataSnapshot(_configurationGlobals);
        // Bootstrap scripts initialize preference-backed engine subsystems as well
        // as globals. Transfer those native states into CONFIG's runtime VM.
        for (var bank = 0; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeVolumeBank(bank, out var volume))
                vm.AudioState.TrySetNativeVolumeBank(bank, volume);
        for (var bank = 1; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeEnableBank(bank, out var enabled))
                vm.AudioState.TrySetNativeEnableBank(bank, enabled);
        for (var index = 0; index < 32; index++)
            if (bootstrapVm.InputState.TryGetNativeBinding(index, out var binding))
                vm.InputState.TrySetNativeBinding(index, binding);
        vm.TextState.SetMessageSpeed(bootstrapVm.TextState.MessageSpeed);
        vm.TextState.TrySetAutoMessageTime(0, bootstrapVm.TextState.VoicedAutoMessageTime);
        vm.TextState.TrySetAutoMessageTime(1, bootstrapVm.TextState.UnvoicedAutoMessageTime);
        vm.MessageWindowAlpha = bootstrapVm.MessageWindowAlpha;
        if (_hasConfigurationState)
        {
            for (var bank = 0; bank <= 4; bank++)
                vm.AudioState.TrySetNativeVolumeBank(bank, _configurationVolumes[bank]);
            for (var bank = 1; bank <= 4; bank++)
                vm.AudioState.TrySetNativeEnableBank(bank, _configurationEnables[bank]);
            for (var index = 0; index < _configurationBindings.Length; index++)
                vm.InputState.TrySetNativeBinding(index, _configurationBindings[index]);
            vm.TextState.SetMessageSpeed(_configurationMessageSpeed);
            vm.TextState.TrySetAutoMessageTime(0, _configurationVoicedDelay);
            vm.TextState.TrySetAutoMessageTime(1, _configurationUnvoicedDelay);
            vm.MessageWindowAlpha = _configurationMessageAlpha;
        }
        vm.NativeField898 = nativeField898;
        vm.AudioState.SeedCurrentBgm(currentBgmSoundId, currentBgmLoopMode);
        // TITLE keeps its authored SO005 background available when CONFIG is called.
        // SYS4INI ordinal 0x4553 is SO005.AGF; slot 3 is CONFIG's inherited backdrop.
        vm.RenderState.LoadTexture(0x4553, 3, -1, 1024, 576);
        vm.StartRootScript(document, entry.LogicalId);
        var trace = vm.StepFrame(10_000_000);
        Configuration = new ConfigurationInfo(entry, document, vm, trace);
        Prologue = null;
        Screen = GameScreen.Configuration;
        return Configuration;
    }

    public PrologueReadyInfo StartNewGame()
    {
        RequireLegacySessionEntry();
        _nativePresentation?.Dispose();_nativePresentation=null;_hostInputOrdinal=0;
        if (_recordInputHistory)
        {
            _recordedInputs.Clear();
            _recordedHostEvents.Clear();
        }
        var startup = _vfs.Resolve("GAMESTART.BIN");
        var firstScene = _vfs.Resolve("SC0000.BIN");
        var firstField = _vfs.Resolve("FIELD.BIN");
        var tutorialScene = _vfs.Resolve("SC2000.BIN");
        var movementTutorialScene = _vfs.Resolve("SC2500.BIN");
        var firstBattleTutorialScene = _vfs.Resolve("SC4500.BIN");
        var characterNames = _vfs.Resolve("CNINIT.BIN");
        var startupDocument = Sys4ScriptParser.Parse(startup.ReadAllBytes());
        var firstSceneDocument = Sys4ScriptParser.Parse(firstScene.ReadAllBytes());
        var tutorialSceneDocument = Sys4ScriptParser.Parse(tutorialScene.ReadAllBytes());
        var movementTutorialSceneDocument = Sys4ScriptParser.Parse(movementTutorialScene.ReadAllBytes());
        var firstBattleTutorialSceneDocument = Sys4ScriptParser.Parse(firstBattleTutorialScene.ReadAllBytes());
        var speakerNames = Sys4SpeakerNameResolver.ExtractNameCatalog(
            Sys4ScriptParser.Parse(characterNames.ReadAllBytes()));
        var externalScripts = new Dictionary<int, Sys4ResolvedScript>();
        Sys4ResolvedScript ResolveExternalScript(int scriptId)
        {
            if (externalScripts.TryGetValue(scriptId, out var cached))
                return cached;
            var entry = _vfs.ResolveNumeric(scriptId);
            var resolved = new Sys4ResolvedScript(scriptId, entry.LogicalId,
                Sys4ScriptParser.Parse(entry.ReadAllBytes()));
            externalScripts.Add(scriptId, resolved);
            return resolved;
        }
        Sys4ResolvedScript ResolveNativeContext(int contextId)
        {
            // Original FIELD runtime preloads these engine-owned service slots.
            // Live native memory proof: 29=ATSEEK, 30=SETROUTE, 31=MVSEEK.
            var scriptId = contextId switch
            {
                29 => 0x453D,
                30 => 0x453E,
                31 => 0x453F,
                _ => throw new InvalidDataException($"Native script context {contextId} is not preloaded.")
            };
            return ResolveExternalScript(scriptId);
        }

        var bootstrapVm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists
        };
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT.BIN"));
        RunBootstrapScript(bootstrapVm, _vfs.Resolve("INIT2.BIN"));
        RegisterReplaySceneSafety(bootstrapVm);

        // Configuration initialization owns preferences, not gameplay tables.
        // Keep its scratch globals and engine timing separate from replay startup.
        var preferenceVm = new Sys4Vm
        {
            ExternalScriptResolver = ResolveExternalScript,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists,
            FontCatalog = Font.GetOSInstalledFontNames()
        };
        RunBootstrapScript(preferenceVm, _vfs.Resolve("INITCONFIG.BIN"));
        RunBootstrapScript(preferenceVm, _vfs.Resolve("INITCONFIG2.BIN"));
        RunBootstrapScript(preferenceVm, _vfs.Resolve("CHECKCONFIG.BIN"));

        var vm = new Sys4Vm
        {
            InteractiveMessageWaits = _interactiveMessageWaits,
            ExternalScriptResolver = ResolveExternalScript,
            NativeContextResolver = ResolveNativeContext,
            TextureDimensionsResolver = ResolveTextureDimensions,
            ResourceExistsResolver = ResourceExists
        };
        vm.YieldAfterExternalCallPredicate = RegisteredSceneSafety.Protects;
        vm.ApplyGlobalDataSnapshot(bootstrapVm.CaptureGlobalDataSnapshot());
        if(TrackNativeInputBanks||_replayHostClock!=null)vm.EnableNativeInputBankShadow();
        vm.ApplyPreferenceGlobalDataSnapshot(bootstrapVm.CapturePreferenceGlobalDataSnapshot());
        vm.FontCatalog = preferenceVm.FontCatalog;
        vm.ApplyPreferenceGlobalDataSnapshot(preferenceVm.CapturePreferenceGlobalDataSnapshot());
        if (_configurationGlobals != null)
            vm.ApplyPreferenceGlobalDataSnapshot(_configurationGlobals);
        for (var bank = 0; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeVolumeBank(bank, out var volume))
                vm.AudioState.TrySetNativeVolumeBank(bank, volume);
        for (var bank = 1; bank <= 4; bank++)
            if (bootstrapVm.AudioState.TryGetNativeEnableBank(bank, out var enabled))
                vm.AudioState.TrySetNativeEnableBank(bank, enabled);
        for (var index = 0; index < AuthoredDefaultControllerBindings.Length; index++)
            vm.InputState.TrySetNativeBinding(index, AuthoredDefaultControllerBindings[index]);
        if (_hasConfigurationState)
        {
            for (var bank = 0; bank <= 4; bank++)
                vm.AudioState.TrySetNativeVolumeBank(bank, _configurationVolumes[bank]);
            for (var bank = 1; bank <= 4; bank++)
                vm.AudioState.TrySetNativeEnableBank(bank, _configurationEnables[bank]);
            for (var index = 0; index < _configurationBindings.Length; index++)
                vm.InputState.TrySetNativeBinding(index, _configurationBindings[index]);
            vm.TextState.SetMessageSpeed(_configurationMessageSpeed);
            vm.TextState.TrySetAutoMessageTime(0, _configurationVoicedDelay);
            vm.TextState.TrySetAutoMessageTime(1, _configurationUnvoicedDelay);
            vm.MessageWindowAlpha = _configurationMessageAlpha;
        }
        _replayStartupConfiguration?.Apply(vm);
        PreparedPrologueVmObserver?.Invoke(vm);
        StartupConfiguration=WorkspaceStartupConfiguration.Capture(vm);
        var systemBytes=_vfs.ReadAllBytes("SYSTEM4.BIN");
        AuthoredStartupInput.Initialize(vm,systemBytes);
        AuthoredStartupSurface.Initialize(vm,systemBytes);
        MovieJournal=_replayMovieJournal??new WorkspaceMovieJournal();
        if(_replayMovieJournal!=null)vm.MovieRuntime=MovieJournal.Replay(vm,_vfs);
        else if(MovieRuntimeFactory!=null)vm.MovieRuntime=MovieJournal.Record(vm,_vfs,MovieRuntimeFactory(vm));
        vm.Start(startupDocument);
        var vmTrace = vm.StepFrame();
        if (vmTrace.StopReason == Sys4VmStopReason.Waiting)
            vmTrace = vm.StepFrame();
        Prologue = new PrologueReadyInfo(startup, firstScene, firstField, tutorialScene,
            movementTutorialScene, firstBattleTutorialScene, startupDocument, firstSceneDocument, tutorialSceneDocument,
            movementTutorialSceneDocument, firstBattleTutorialSceneDocument, speakerNames, vm, vmTrace);
        Screen = GameScreen.PrologueReady;
        return Prologue;
    }

    private ReplaySceneCatalog RegisterReplaySceneSafety(Sys4Vm vm)
    {
        var catalog = ReplaySceneCatalog.Read(vm, ResourceExists);
        RegisteredSceneSafety.ReplaceRegisteredScenes(
            catalog.SelectableEntries.Select(item => item.SceneId));
        return catalog;
    }

    private static void RunBootstrapScript(Sys4Vm vm, VfsEntry entry)
    {
        vm.StartRootScript(Sys4ScriptParser.Parse(entry.ReadAllBytes()), entry.LogicalId);
        var trace = vm.StepFrame(10_000_000);
        if (trace.StopReason != Sys4VmStopReason.Completed)
            throw new InvalidDataException(
                $"bootstrap {entry.LogicalId} stopped at 0x{trace.StopByteOffset:X}: {trace.StopReason} {trace.StopLabel}");
    }

    public void ReturnToTitle()
    {
        if(_canonicalOwner!=null){EndCanonicalSession();return;}
        _nativePresentation?.Dispose();_nativePresentation=null;
        if (Configuration != null)
            CaptureConfigurationState(Configuration.Vm);
        if (EushullyRoom != null)
            _randomState = EushullyRoom.Vm.RandomState;
        Screen = GameScreen.Title;
        Prologue = null;
        Configuration = null;
        EushullyRoom = null;
        _pendingLeftClick = false;
        _pendingRightClick = false;
    }

    private void CaptureConfigurationState(Sys4Vm vm)
    {
        _configurationGlobals = vm.CapturePreferenceGlobalDataSnapshot();
        for (var bank = 0; bank <= 4; bank++)
            vm.AudioState.TryGetNativeVolumeBank(bank, out _configurationVolumes[bank]);
        for (var bank = 1; bank <= 4; bank++)
            vm.AudioState.TryGetNativeEnableBank(bank, out _configurationEnables[bank]);
        for (var index = 0; index < _configurationBindings.Length; index++)
        {
            vm.InputState.TryGetNativeBinding(index, out _configurationBindings[index]);
            TitleInputState.TrySetNativeBinding(index, _configurationBindings[index]);
        }
        _configurationMessageSpeed = vm.TextState.MessageSpeed;
        _configurationVoicedDelay = vm.TextState.VoicedAutoMessageTime;
        _configurationUnvoicedDelay = vm.TextState.UnvoicedAutoMessageTime;
        _configurationMessageAlpha = vm.MessageWindowAlpha;
        _hasConfigurationState = true;
    }

    public Sys4VmTrace StepFrame(int stepLimit = 100000)
    {
        if(_canonicalOwner!=null)
        {
            if(_canonicalStepInProgress)throw new InvalidOperationException("Canonical step is already executing.");
            _canonicalStepInProgress=true;
            try
            {
                var trace=_canonicalOwner.StepFrame(stepLimit);_canonicalTrace=trace;
                _canonicalWorkPending=Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace);
                _canonicalSteps++;_canonicalStepFailed=false;return trace;
            }
            catch{_canonicalStepFailed=true;throw;}
            finally{_canonicalStepInProgress=false;}
        }
        if (Prologue == null)
            throw new InvalidOperationException("No active startup VM context.");
        return Prologue.StepFrame(stepLimit);
    }

    public GameTickResult Tick(Sys4InputSnapshot input)
    {
        if(_canonicalOwner!=null)
        {
            if(!_canonicalInteractiveLifetime&&_canonicalSteps>=FrameLimit)
                return new GameTickResult(GameTickStatus.FrameLimitReached,_canonicalTrace!,"canonical host pass budget reached");
            if(!_canonicalWorkPending)
            {
                if(_recordInputHistory)_recordedInputs.Add(input);
                _hostInputOrdinal++;_canonicalOwner.ApplyInput(input);
            }
            else CanonicalContinuationCount++;
            var canonicalTrace=StepFrame(InstructionLimitPerFrame);
            var advanced=canonicalTrace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit;
            return new GameTickResult(advanced?GameTickStatus.Advanced:GameTickStatus.Terminal,canonicalTrace,
                advanced?"canonical host pass completed":$"canonical VM stopped with {canonicalTrace.StopReason}");
        }
        if (Prologue == null)
            throw new InvalidOperationException("No active startup VM context.");
        if (_recordInputHistory)
            _recordedInputs.Add(input);
        _hostInputOrdinal++;
        _nativePresentation?.ApplyInput(input);
        var trace = Prologue.VmTrace;
        // Native Run suspends instruction execution while the system clock
        // continues. A host tick during its asynchronous counterpart still
        // represents one millisecond, without inventing an authored C8 sleep.
        if(trace.StopLabel=="movie-host-work"&&_nativePresentation==null)Prologue.Vm.TimerState.AdvanceHostTime(1);
        if (trace.StopReason == Sys4VmStopReason.Completed)
        {
            if (!TryAdvanceCompletedScripts(ref trace, out var transitionError))
                return new GameTickResult(GameTickStatus.Terminal, trace, transitionError);
            var handoffStatus = trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.Completed or Sys4VmStopReason.StepLimit
                ? GameTickStatus.Advanced
                : GameTickStatus.Terminal;
            return new GameTickResult(handoffStatus, trace,
                handoffStatus == GameTickStatus.Advanced
                    ? "completed script handed to scheduler"
                    : $"VM stopped with {trace.StopReason}");
        }
        if (trace.FrameCount >= FrameLimit)
            return new GameTickResult(GameTickStatus.FrameLimitReached, trace,
                $"frame limit {FrameLimit} reached");
        if (trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
            return new GameTickResult(GameTickStatus.Terminal, trace,
                $"VM stopped with {trace.StopReason}");

        if(_nativePresentation!=null)
        {
            // Native physical/recorded input owns callback dispatch and latches.
            // Do not also inject legacy root confirmation or FIELD timer edges.
            trace=Prologue.StepFrame(InstructionLimitPerFrame);
            LastConfirmWasUnconsumed=false;
            if(trace.StopReason==Sys4VmStopReason.Completed&&!TryAdvanceCompletedScripts(ref trace,out var nativeError))
                return new GameTickResult(GameTickStatus.Terminal,trace,nativeError);
            var nativeStatus=trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.Completed or Sys4VmStopReason.StepLimit
                ?GameTickStatus.Advanced:GameTickStatus.Terminal;
            return new GameTickResult(nativeStatus,trace,nativeStatus==GameTickStatus.Advanced?"recorded native frame completed":$"VM stopped with {trace.StopReason}");
        }

        const uint confirmAction = 1u << 4;
        var confirmTriggered = (input.TriggeredActionMask & confirmAction) != 0;
        var bunkiOwnsInput = string.Equals(trace.ActiveScriptName, "BUNKI.BIN",
            StringComparison.OrdinalIgnoreCase);
        if (bunkiOwnsInput)
        {
            // BUNKI reads real down/release edges through its registered mouse
            // callback. FIELD's timer latch must not leak into this event loop.
            _pendingLeftClick = false;
            _pendingRightClick = false;
        }
        if (confirmTriggered && !bunkiOwnsInput)
        {
            _pendingLeftClick |= input.PhysicalLeftButtonDown;
            _pendingRightClick |= input.PhysicalRightButtonDown;
            _clickLatchTimerDispatchCount = trace.TimerCallbackDispatchCount;
        }
        var effectiveTriggeredMask = input.TriggeredActionMask;
        if (trace.ActiveScriptName != "root" && Prologue.Vm.TextState.MessageAcknowledgementPending &&
            (effectiveTriggeredMask & confirmAction) != 0)
            effectiveTriggeredMask |= 1u << 6;
        var effectiveInput = new Sys4InputSnapshot(input.IsAvailable,
            input.PhysicalLeftButtonDown || _pendingLeftClick,
            input.PhysicalRightButtonDown || _pendingRightClick,
            input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask, effectiveTriggeredMask, input.WheelDelta);
        // FIELD.BIN also owns manager input: it registers actions 0..10 at
        // 0x5DB8..0x5E80 and waits on 0xCD at 0x5248. Keep enablement limited to
        // contexts with proven manager ownership; unrelated scenario timers also
        // use 0xCD and must not consume pointer events as input callbacks.
        var fieldOwnsInput = string.Equals(trace.ActiveScriptName, "FIELD.BIN",
            StringComparison.OrdinalIgnoreCase);
        // REWARD@0x7DC registers manager actions0..10 and dispatches at0x324.
        var rewardOwnsInput = string.Equals(trace.ActiveScriptName, "REWARD.BIN",
            StringComparison.OrdinalIgnoreCase);
        Prologue.Vm.InputState.ManagerInputDispatchEnabled = bunkiOwnsInput || fieldOwnsInput || rewardOwnsInput;
        Prologue.Vm.InputState.ApplyHostSnapshot(effectiveInput);
        var dispatchMask = (input.HeldActionMask & ~confirmAction) | input.TriggeredActionMask;
        if (trace.ActiveScriptName == "root" &&
            !Prologue.TryDispatchHostInput(dispatchMask, out var dispatchError))
            return new GameTickResult(GameTickStatus.Terminal, trace, dispatchError ?? "input dispatch failed");
        trace = Prologue.StepFrame(InstructionLimitPerFrame);
        LastConfirmWasUnconsumed = confirmTriggered && IsUnconsumedRootConfirm(trace);
        if ((_pendingLeftClick || _pendingRightClick) &&
            trace.TimerCallbackDispatchCount > _clickLatchTimerDispatchCount)
        {
            _pendingLeftClick = false;
            _pendingRightClick = false;
        }
        if (trace.StopReason == Sys4VmStopReason.Completed &&
            !TryAdvanceCompletedScripts(ref trace, out var completionError))
            return new GameTickResult(GameTickStatus.Terminal, trace, completionError);
        var status = trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.Completed or Sys4VmStopReason.StepLimit
            ? GameTickStatus.Advanced
            : GameTickStatus.Terminal;
        return new GameTickResult(status, trace,
            status == GameTickStatus.Advanced ? "cooperative frame completed" : $"VM stopped with {trace.StopReason}");
    }

    public void ApplyHostEvent(WorkspaceHostEventKind kind)
    {
        RequireLegacySessionEntry();
        if (Prologue == null)
            throw new InvalidOperationException("Host event requires an active game.");
        var vm = Prologue.Vm;
        switch (kind)
        {
            case WorkspaceHostEventKind.ToggleAutoMessage:
                vm.TextState.AutoMessageEnabled = !vm.TextState.AutoMessageEnabled;
                break;
            case WorkspaceHostEventKind.ToggleSkipAllText:
                vm.TextState.ReadTextSkipEnabled = !vm.TextState.ReadTextSkipEnabled;
                vm.TextState.ReadTextSkipMatchesCurrentBlock = vm.TextState.ReadTextSkipEnabled;
                if (vm.TextState.ReadTextSkipEnabled)
                    vm.TextState.TryAcknowledgeMessage(0x40u);
                break;
            case WorkspaceHostEventKind.YieldAfterAimReturn:
                vm.RequestYieldAfterExternalReturn("AIM.BIN");
                break;
            case WorkspaceHostEventKind.ActivateNativePresentation:
                if(_nativePresentation!=null)throw new InvalidOperationException("Native presentation already active.");
                if(NativePresentationFactory==null)throw new InvalidOperationException("Prepared native presentation factory is unavailable.");
                if(!vm.CanPromoteNativeInputBank)throw new InvalidOperationException("Native presentation requires a promotable root boundary.");
                var bindings=NativePresentationFactory(vm,_replayHostClock!=null);
                try{_nativePresentation=new WorkspaceNativePresentationRuntime(vm,bindings,()=>_hostInputOrdinal,_replayHostClock);}
                catch{bindings.Dispose();throw;}
                _pendingLeftClick=false;_pendingRightClick=false;
                break;
            default:
                throw new InvalidDataException($"Unsupported workspace host event {kind}.");
        }
        if (_recordInputHistory)
            _recordedHostEvents.Add(new WorkspaceHostEvent(_recordedInputs.Count, kind));
    }

    public bool TryRestoreRecordedInputs(IReadOnlyList<Sys4InputSnapshot> inputs,
        IReadOnlyList<WorkspaceHostEvent> hostEvents, out string error)
        => TryRestoreRecordedInputs(inputs,hostEvents,null,out error);

    internal bool TryRestoreRecordedInputs(IReadOnlyList<Sys4InputSnapshot> inputs,
        IReadOnlyList<WorkspaceHostEvent> hostEvents,WorkspaceStartupConfiguration? configuration,out string error)
        => TryRestoreRecordedInputs(inputs,hostEvents,configuration,null,out error);

    internal bool TryRestoreRecordedInputs(IReadOnlyList<Sys4InputSnapshot> inputs,
        IReadOnlyList<WorkspaceHostEvent> hostEvents,WorkspaceStartupConfiguration? configuration,
        WorkspaceMovieJournal? movies,out string error)
        =>TryRestoreRecordedInputs(inputs,hostEvents,configuration,movies,null,out error);

    internal bool TryRestoreRecordedInputs(IReadOnlyList<Sys4InputSnapshot> inputs,
        IReadOnlyList<WorkspaceHostEvent> hostEvents,WorkspaceStartupConfiguration? configuration,
        WorkspaceMovieJournal? movies,WorkspaceHostClockJournal? hostClock,out string error)
    {
        if(_canonicalOwner!=null){error="Canonical owner checkpoint restoration is not yet integrated.";return false;}
        if (inputs == null)
            throw new ArgumentNullException(nameof(inputs));
        if (hostEvents == null)
            throw new ArgumentNullException(nameof(hostEvents));
        error = "";
        var nativeActivations=hostEvents.Where(item=>item.Kind==WorkspaceHostEventKind.ActivateNativePresentation).ToArray();
        if(hostClock==null?nativeActivations.Length!=0:nativeActivations.Length!=1||
            nativeActivations[0].InputIndex!=hostClock.ActivationInput||NativePresentationFactory==null)
        {error="Native activation event/journal/factory is incomplete.";return false;}
        _recordInputHistory = false;
        _replayStartupConfiguration=configuration;
        _replayMovieJournal=movies;
        _replayHostClock=hostClock;
        try
        {
            StartNewGame();
            var eventIndex = 0;
            for (var index = 0; index < inputs.Count; index++)
            {
                while (eventIndex < hostEvents.Count && hostEvents[eventIndex].InputIndex == index)
                    ApplyHostEvent(hostEvents[eventIndex++].Kind);
                var result = Tick(inputs[index]);
                if (result.Status == GameTickStatus.Terminal)
                {
                    error = $"replay stopped at input {index}: {result.Reason}";
                    ReturnToTitle();
                    return false;
                }
            }
            while (eventIndex < hostEvents.Count && hostEvents[eventIndex].InputIndex == inputs.Count)
                ApplyHostEvent(hostEvents[eventIndex++].Kind);
            if (eventIndex != hostEvents.Count)
                throw new InvalidDataException("Workspace host events are unordered or outside input history.");
            if(hostClock!=null)(_nativePresentation??throw new InvalidDataException("Native replay policy was not activated.")).RequireConsumed();
            if(movies!=null)
            {
                WorkspaceMovieJournal.RequireConsumed(Prologue!.Vm.MovieRuntime!);
                if(Prologue.Vm.RenderState.MovieState.Movies.Count!=0)
                    throw new InvalidDataException("Active movie checkpoint restoration is not implemented.");
                if(MovieRuntimeFactory!=null&&hostClock==null)AttachMovieRuntime(MovieRuntimeFactory(Prologue.Vm));
            }
            _recordedInputs.Clear();
            _recordedInputs.AddRange(inputs);
            _recordedHostEvents.Clear();
            _recordedHostEvents.AddRange(hostEvents);
            return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            ReturnToTitle();
            return false;
        }
        finally
        {
            _recordInputHistory = true;
            _replayStartupConfiguration=null;
            _replayMovieJournal=null;
            _replayHostClock=null;
        }
    }

    private bool IsUnconsumedRootConfirm(Sys4VmTrace trace)
    {
        if (trace.StopReason != Sys4VmStopReason.Waiting || trace.ActiveScriptName != "root" ||
            !Prologue!.Vm.TryGetLocalInteger(0x3F7, out var selected) || selected != 0)
            return false;
        Prologue.Vm.TryGetGlobalInteger(0, out var state);
        Prologue.Vm.TryGetGlobalInteger(2, out var mirror);
        return state == 0 && mirror == 0;
    }

    private bool TryAdvanceCompletedScripts(ref Sys4VmTrace trace, out string error)
    {
        error = "";
        var completionHandoffBudget = 4;
        while (trace.StopReason == Sys4VmStopReason.Completed && completionHandoffBudget-- > 0)
        {
            if (!Prologue!.TryAdvanceCompletedScript(InstructionLimitPerFrame, out var transitionError))
            {
                error = transitionError ??
                        $"no scheduler route for completed {trace.ActiveScriptName} at 0x{trace.StopByteOffset:X}";
                return false;
            }
            trace = Prologue.VmTrace;
        }
        if (trace.StopReason != Sys4VmStopReason.Completed)
            return true;
        error = "completion handoff exceeded bounded scheduler cycle";
        return false;
    }
}
}

