#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;
using UnityEngine.Video;

namespace Kamidori.Title
{

public sealed class TitleScreen : MonoBehaviour
{
    private const float ReferenceWidth = 1280f;
    private const float ReferenceHeight = 720f;
    private const int LegacyRenderWidth = 1024;
    private const int LegacyRenderHeight = 576;
    private const int FieldUiSourceOrdinal = 0x3430;
    private const int MessageUiSourceOrdinal = 0x4541;
    private const int ChoiceUiSourceOrdinal = 0x4540;
    // Patched TITLE.BIN opcode 0xB9 operand: hexadecimal 0x24 = decimal track 36.
    private const int TitleBgmTrackNumber = 0x24;
    private const int TitleSelectionSoundOrdinal = 0x3443;
    private const int TitleActivationSoundOrdinal = 0x44F0;
    // ROOM.BIN creates this empty standard-message surface during bootstrap.
    private const int EushullyRoomMessageLayerId = 54000;
    private const string DisclaimerLogicalId = "SO006.AGF";
    private const string LogoMovieLogicalId = "LOGO.MPG";
    private Sys4PreparedBattleMovieRuntime? _battleMovies;
    private readonly List<Task> _movieRetirements=new();
    private bool _workspaceLoadInProgress;
    private const string OpeningMovieLogicalId = "OP.MPG";

    // AIM.BIN draws these exact SO009.AGF regions at legacy 1024x576 coordinates.
    private static readonly SpriteRegion ObjectiveVictoryFrame = new(0, 0, 0x1F5, 0x4C);
    private static readonly SpriteRegion ObjectiveDefeatFrame = new(0, 0x4D, 0x1F5, 0x4C);
    private static readonly SpriteRegion ObjectiveStageTitleFrame = new(0x476, 0x3DD, 0x154, 0x2E);
    private static readonly SpriteRegion MessageWindowFrame = new(0, 0xDB, 0x348, 0x72);
    private static readonly SpriteRegion MessageNameFrame = new(0, 0x178, 0x154, 0x2C);
    private static readonly SpriteRegion ChoiceTopLeft = new(0, 0, 0x50, 0x50);
    private static readonly SpriteRegion ChoiceBottomLeft = new(0, 0x6E, 0x50, 0x50);
    private static readonly SpriteRegion ChoiceTopRight = new(0xDC, 0, 0x50, 0x50);
    private static readonly SpriteRegion ChoiceBottomRight = new(0xDC, 0x6E, 0x50, 0x50);
    private static readonly SpriteRegion ChoiceHighlight = new(0, 0xBE, 0x109, 0x28);
    private static readonly SpriteRegion[] MessageControlFrames =
    {
        new(0x14E, 0x150, 0x1B, 0x18),
        new(0x16B, 0x150, 0x1B, 0x18),
        new(0x188, 0x150, 0x1B, 0x18),
        new(0x1A5, 0x150, 0x1B, 0x18),
        new(0x1C2, 0x150, 0x1B, 0x18)
    };

    private static readonly SpriteRegion Logo = new(0, 0x1B0, 0x1B5, 0x10A);
    private static readonly ButtonDefinition[] Buttons =
    {
        new(5, "Extra Stories", new SpriteRegion(0, 0, 207, 71), new SpriteRegion(341, 0, 207, 71), new Rect(673, 221, 207, 71), new Rect(606, 231, 340, 55)),
        new(0, "New Game", new SpriteRegion(0, 72, 207, 71), new SpriteRegion(341, 72, 207, 71), new Rect(673, 276, 207, 71), new Rect(606, 286, 340, 55)),
        new(1, "Load Data", new SpriteRegion(0, 144, 207, 71), new SpriteRegion(341, 144, 207, 71), new Rect(673, 331, 207, 71), new Rect(606, 341, 340, 55)),
        new(2, "Eushully's Room", new SpriteRegion(0, 216, 340, 71), new SpriteRegion(341, 216, 340, 71), new Rect(606, 386, 340, 71), new Rect(606, 396, 340, 55)),
        new(3, "Configuration", new SpriteRegion(0, 288, 207, 71), new SpriteRegion(341, 288, 207, 71), new Rect(673, 441, 207, 71), new Rect(606, 451, 340, 55)),
        new(4, "Quit", new SpriteRegion(0, 360, 207, 71), new SpriteRegion(341, 360, 207, 71), new Rect(673, 496, 207, 71), new Rect(606, 506, 340, 55))
    };

    private Texture2D? _background;
    private Texture2D? _sprites;
    private Texture2D? _fieldUi;
    private Texture2D? _messageUi;
    private Texture2D? _choiceUi;
    private Texture2D? _disclaimer;
    private LegacyGameVfs? _vfs;
    private GameSession? _session;
    private Sys4AudioPresenter? _audioPresenter;
    private string? _loadError;
    private int _activationCount;
    private string _lastActivated = "";
    private bool _vmTerminalLogged;
    private bool _automatedFrameDriverEnabled;
    private bool _showVmRenderPreview;
    private bool _suppressVmInputUntilMouseRelease;
    private int _suppressVmInputFrames;
    private int _synthesizedConfirmCount;
    private int _deliveredConfirmCount;
    private int _lastWarmHoverFrames;
    private int _loggedConfirmRetryCount;
    private int _loggedRootTransitionCount;
    private int _loggedSchedulerReturnCount;
    private int _loggedMessagePendingCount;
    private int _loggedMessageAcknowledgementCount;
    private bool _leftMouseReleaseArmed;
    private bool _rightMouseReleaseArmed;
    private bool _aimPhysicalClickArmed;
    private bool _aimReturnDrainPending;
    private bool _showVmDiagnostics = true;
    private Sys4RenderPreviewResult? _vmRenderPreview;
    private Sys4RenderPreviewResult? _appendixBackgroundPreview;
    private int _vmRenderRevision = -1;
    private int _vmSceneEntityRevision = -1;
    private Texture2D? _transitionSourcePreview;
    private int _loggedTransitionPresentationStep = -1;
    private int _loggedExternalReturnYieldCount;
    private int _loggedFieldTimerDispatchCount = -1;
    private string _saveStatus = "F5 Save / F9 Load";
    private bool _srpgObjectiveOverlayDismissed;
    private bool _srpgObjectiveOverlayLogged;
    private bool _vmChoiceLogged;
    private readonly PreTitleFlow _preTitle = new();
    private VideoPlayer? _preTitlePlayer;
    private RenderTexture? _preTitleTexture;
    private Task<string>? _logoMovieTask;
    private Task<string>? _openingMovieTask;
    private bool _preTitleMovieRequested;
    private bool _preTitleMovieVisible;
    private bool _preTitleMovieCompleted;
    private bool _titleMusicStarted;
    private int _titleSelectedIndex = -1;
    private bool _titleMouseArmed;
    private int _titleCursorX = int.MinValue;
    private int _titleCursorY = int.MinValue;
    private float _configurationVirtualTimeRemainder;
    private float _roomVirtualTimeRemainder;
    private float _fieldVirtualTimeRemainder;
    private int _loggedRoomSelection = int.MinValue;
    private string _replayStructuralChoiceOwners = "unscanned";
    private int _loggedConfigurationSelection = int.MinValue;
    private int _loggedConfigurationActivationPlayCount;
    private string _loggedConfigurationScript = "";
    private LegacyGamepadDevice? _legacyGamepad;
    private Sys4CanonicalUnityActivation? _canonicalActivation;
    internal bool HasLegacyFrontendOwners=>_session!=null||_audioPresenter!=null||_legacyGamepad!=null||_vfs!=null||AssetsLoaded||_preTitlePlayer!=null;
    internal Sys4CanonicalUnityActivation? CanonicalActivation=>_canonicalActivation;
    internal bool HasActiveCanonicalGame=>_canonicalActivation?.Game?.HasCanonicalSession==true;

    public IReadOnlyList<string> ButtonLabels => Buttons.Select(button => button.Label).ToArray();
    public int ActivationCount => _activationCount;
    public string LastActivated => _lastActivated;
    public bool AssetsLoaded => _background != null && _sprites != null && _disclaimer != null;
    // Canonical also identifies a selected failed/retired frontend. Active
    // session ownership is reported separately; this sentinel never starts legacy.
    public GameScreen CurrentScreen => _canonicalActivation?.Game?.Screen ??
        (Sys4CanonicalFrontendSelection.CanonicalSelected?GameScreen.Canonical:_session?.Screen??GameScreen.Title);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if(Sys4NativeStringUnity759.Requested)return;
        if (FindFirstObjectByType<TitleScreen>() != null)
            return;
        DontDestroyOnLoad(new GameObject("Title Screen", typeof(TitleScreen)));
    }

    private void Awake()
    {
        Application.runInBackground = true;
        try
        {
            if(Sys4CanonicalFrontendSelection.TrySelect(out var prepare,HasArgument("--canonical-frontend576-probe")))
            {
                _canonicalActivation=gameObject.AddComponent<Sys4CanonicalUnityActivation>();
                // The process-lifetime selection is the authoritative gate,
                // already latched before preparation. No callback side effect
                // can restore legacy startup, input, audio or GUI on failure.
                _canonicalActivation.Initialize(()=>{},prepare!,()=>{});
                return;
            }
        }
        catch(Exception exception)
        {
            _loadError=exception.Message;Debug.LogException(exception);
            if(Sys4CanonicalFrontendSelection.CanonicalSelected)return;
            throw;
        }
        if(HasArgument("--combat-animated-probe")||HasArgument("--combat-compact-probe"))
            AudioListener.volume=0; // Owned C3 tests mute title and gameplay from startup.
        try
        {
            _vfs = Legacy.TitleAssetResolver.CreateVfs();
            _audioPresenter = gameObject.AddComponent<Sys4AudioPresenter>();
            _audioPresenter.Initialize(_vfs);
            _session = CreateSession(_vfs);
            _session.RegisteredSceneSafety.Enabled = HasArgument("--registered-scene-safety");
            _legacyGamepad = LegacyGamepadDevice.CreateNative();
            Debug.Log($"LEGACY_GAMEPAD_STARTUP slots={_legacyGamepad.ReportedDeviceSlots} " +
                      $"recognized={_legacyGamepad.IsRecognized} buttons={_legacyGamepad.NativeButtonCount}");
            var backgroundEntry = _vfs.Resolve(Legacy.TitleAssetResolver.BackgroundLogicalId);
            var spriteEntry = _vfs.Resolve(Legacy.TitleAssetResolver.SpriteSheetLogicalId);
            _background = Legacy.TitleAssetResolver.LoadBmp(_vfs, Legacy.TitleAssetResolver.BackgroundLogicalId);
            _sprites = Legacy.TitleAssetResolver.LoadBmp(_vfs, Legacy.TitleAssetResolver.SpriteSheetLogicalId);
            _disclaimer = Legacy.TitleAssetResolver.LoadBmp(_vfs, DisclaimerLogicalId);
            var fieldUiEntry = _vfs.ResolveNumeric(FieldUiSourceOrdinal);
            _fieldUi = AgfDecoder.Decode(fieldUiEntry.ReadAllBytes(), fieldUiEntry.LogicalId);
            var messageUiEntry = _vfs.ResolveNumeric(MessageUiSourceOrdinal);
            _messageUi = AgfDecoder.Decode(messageUiEntry.ReadAllBytes(), messageUiEntry.LogicalId);
            var choiceUiEntry = _vfs.ResolveNumeric(ChoiceUiSourceOrdinal);
            _choiceUi = AgfDecoder.Decode(choiceUiEntry.ReadAllBytes(), choiceUiEntry.LogicalId);
            Debug.Log($"VFS_READY root={_vfs.GameDataRoot} archives={_vfs.ArchiveCount} entries={_vfs.ArchiveEntryCount} unique_ids={_vfs.UniqueArchiveEntryCount} {_vfs.LayerSummary}");
            Debug.Log($"TITLE_ASSETS_LOADED background={_background.width}x{_background.height} source={backgroundEntry.Provenance} sprites={_sprites.width}x{_sprites.height} source={spriteEntry.Provenance}");
            Debug.Log($"PRETITLE_DISCLAIMER_LOADED logical={DisclaimerLogicalId} size={_disclaimer.width}x{_disclaimer.height} source={_vfs.Resolve(DisclaimerLogicalId).Provenance}");
            Debug.Log($"FIELD_UI_ASSET_LOADED ordinal=0x{FieldUiSourceOrdinal:X} logical={fieldUiEntry.LogicalId} size={_fieldUi.width}x{_fieldUi.height} source={fieldUiEntry.Provenance}");
            Debug.Log($"MESSAGE_UI_ASSET_LOADED ordinal=0x{MessageUiSourceOrdinal:X} logical={messageUiEntry.LogicalId} size={_messageUi.width}x{_messageUi.height} source={messageUiEntry.Provenance}");
            Debug.Log($"CHOICE_UI_ASSET_LOADED ordinal=0x{ChoiceUiSourceOrdinal:X} logical={choiceUiEntry.LogicalId} size={_choiceUi.width}x{_choiceUi.height} source={choiceUiEntry.Provenance}");
        }
        catch (Exception exception)
        {
            _loadError = exception.Message;
            Debug.LogException(exception);
        }

        if(HasArgument("--combat-movie-audio-policy-probe"))
        {
            _preTitle.SkipForAutomatedRoute();StartCoroutine(RunCombatMovieAudioPolicyProbe());return;
        }
        if(HasArgument("--combat-native-movie-bridge-probe"))
        {
            _preTitle.SkipForAutomatedRoute();StartCoroutine(RunCombatNativeMovieBridgeProbe());return;
        }
        if (HasArgument("--combat-movie-decoder-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(HasArgument("--movie-probe-retained-frames") ? RunCombatRetainedPreparationProbe() : RunCombatMovieDecoderProbe());
            return;
        }
        if (HasArgument("--combat-movie-prepare-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunCombatMoviePreparationProbe());
            return;
        }
        if (HasArgument("--combat-audio-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunCombatAudioProbe());
        }
        else if (HasArgument("--workspace-path-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunWorkspacePathProbe());
        }
        else if (HasArgument("--workspace-live-frame-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunWorkspaceLiveFrameProbe());
        }
        else if (HasArgument("--workspace-performance-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunWorkspacePerformanceProbe());
        }
        else if (HasArgument("--workspace-load-probe"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunWorkspaceLoadProbe());
        }
        else if (HasArgument("--title-test"))
        {
            _preTitle.SkipForAutomatedRoute();
            StartCoroutine(RunAutomatedTest());
        }
        else if (_vfs != null)
        {
            InitializePreTitlePlayback(_vfs);
        }
    }

    private void Update()
    {
        if(Sys4CanonicalFrontendSelection.CanonicalSelected)return;
        if(_workspaceLoadInProgress)return;
        if (_preTitle.Stage != PreTitleStage.Title)
        {
            UpdatePreTitle();
            return;
        }
        EnsureTitleMusic();
        if (_session?.Screen == GameScreen.Title)
        {
            UpdateTitleInteraction();
            return;
        }
        if (_session?.Screen == GameScreen.Configuration)
        {
            UpdateConfigurationInteraction();
            return;
        }
        if (_session?.Screen == GameScreen.EushullyRoom)
        {
            UpdateEushullyRoomInteraction();
            return;
        }
        if (!HasArgument("--title-test") && Input.GetKeyDown(KeyCode.F5))
        {
            SaveWorkspaceCheckpoint();
            return;
        }
        if (!HasArgument("--title-test") && Input.GetKeyDown(KeyCode.F9))
        {
            LoadWorkspaceCheckpoint();
            return;
        }
        var stopReason = _session?.Prologue?.VmTrace.StopReason;
        if ((HasArgument("--title-test") && !_automatedFrameDriverEnabled) ||
            _session?.Screen != GameScreen.PrologueReady ||
            (stopReason != Sys4VmStopReason.Waiting && stopReason != Sys4VmStopReason.Completed &&
             stopReason != Sys4VmStopReason.StepLimit))
            return;

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
            _leftMouseReleaseArmed = true;
        if (Input.GetMouseButtonDown(1) || Input.GetMouseButton(1))
            _rightMouseReleaseArmed = true;
        var unityLeftMouseRelease = Input.GetMouseButtonUp(0) && _leftMouseReleaseArmed;
        var unityRightMouseRelease = Input.GetMouseButtonUp(1) && _rightMouseReleaseArmed;
        if (Input.GetMouseButtonUp(0))
            _leftMouseReleaseArmed = false;
        if (Input.GetMouseButtonUp(1))
            _rightMouseReleaseArmed = false;
        var capturedInput = UnitySys4InputAdapter.Capture(LegacyRenderWidth, LegacyRenderHeight,
            mapMouseButtonsToConfirm: false,
            gamepad: _legacyGamepad, gamepadBindings: _session?.Prologue?.Vm.InputState);
        var aimIsCurrentOwner = IsSrpgObjectiveOverlayVisible() ||
            string.Equals(_session?.Prologue?.VmTrace.ActiveScriptName,
                "AIM.BIN", StringComparison.OrdinalIgnoreCase);
        var fieldIsCurrentOwner = (string.Equals(_session?.Prologue?.VmTrace.ActiveScriptName,
                                       "FIELD.BIN", StringComparison.OrdinalIgnoreCase) &&
                                   _session?.Prologue?.VmTrace.ExternalScriptDepth == 0) ||
                                  _session?.Prologue?.Vm.ActiveNativeContextId != null;
        var fieldMilliseconds = 1;
        var forecastIsCurrentOwner = ForecastHostClock.OwnsClock(
            _session.Prologue.VmTrace.ActiveScriptName);
        var combatIsCurrentOwner = CombatHostClock.OwnsClock(_session.Prologue.VmTrace.ActiveScriptName);
        if (fieldIsCurrentOwner || forecastIsCurrentOwner || combatIsCurrentOwner)
        {
            _fieldVirtualTimeRemainder += Mathf.Max(0f, Time.unscaledDeltaTime) * 1000f;
            fieldMilliseconds = Mathf.Clamp(Mathf.FloorToInt(_fieldVirtualTimeRemainder), 1, 100);
            _fieldVirtualTimeRemainder = Mathf.Max(0f, _fieldVirtualTimeRemainder - fieldMilliseconds);
        }
        else
            _fieldVirtualTimeRemainder = 0f;
        var bunkiIsCurrentOwner = string.Equals(_session?.Prologue?.VmTrace.ActiveScriptName,
            "BUNKI.BIN", StringComparison.OrdinalIgnoreCase);
        if (aimIsCurrentOwner && (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0)))
            _aimPhysicalClickArmed = true;
        var nativeAimMouseLifecycle = aimIsCurrentOwner || _aimPhysicalClickArmed;
        var nativePhysicalMouseLifecycle = nativeAimMouseLifecycle || fieldIsCurrentOwner ||
                                           forecastIsCurrentOwner || bunkiIsCurrentOwner ||
                                           combatIsCurrentOwner && _session.Prologue.VmTrace.ActiveScriptName != "SC4500.BIN";
        if (Input.GetMouseButtonUp(0) && _aimPhysicalClickArmed)
        {
            _aimReturnDrainPending = true;
            _aimPhysicalClickArmed = false;
        }
        // Mouse-to-confirm mapping is disabled at capture. Action four here can
        // only be keyboard/controller Confirm and must remain available to FIELD,
        // AIM, BUNKI, and every later script-owned gameplay system.
        var input = RouteGameplayInput(capturedInput, nativePhysicalMouseLifecycle);
        if (nativeAimMouseLifecycle && Input.GetMouseButtonDown(0))
        {
            _session.ApplyHostEvent(WorkspaceHostEventKind.YieldAfterAimReturn);
            input = WithConfirmAction(input);
        }
        else if (fieldIsCurrentOwner && Input.GetMouseButtonDown(0))
        {
            // FIELD polls physical edges from its script-owned 50 ms callback. Preserve
            // a real down until that callback observes it; GameSession retires the latch
            // at the timer boundary, so the next callback receives the real release.
            input = WithConfirmAction(input);
        }
        else if (bunkiIsCurrentOwner && unityLeftMouseRelease)
        {
            // BUNKI registers both its mouse callback (10) and native confirm
            // callback (4). Preserve real down/release for hover/arming, then map
            // the witnessed release to callback 4 so a single click confirms the
            // script-owned hovered row even when both OS edges share one frame.
            input = WithConfirmAction(input);
        }
        if (!nativePhysicalMouseLifecycle && (unityLeftMouseRelease || unityRightMouseRelease))
        {
            input = WithMouseConfirmAction(input, unityRightMouseRelease && !unityLeftMouseRelease);
            _synthesizedConfirmCount++;
        }
        // The objective presentation is visual only: its click must also reach AIM's native
        // down/latch/release callback so one physical click dismisses both ownership layers.
        var hostOverlayOwnsInput = !_showVmRenderPreview ||
                                   (_showVmDiagnostics
                                       ? IsVmHostOverlayPosition(input.CursorX, input.CursorY)
                                       : IsVmDiagnosticsTogglePosition(input.CursorX, input.CursorY)) ||
                                   IsVmMessageControlPosition(input.CursorX, input.CursorY,
                                       _session.Prologue.Vm.TextState.MessageAcknowledgementPending);
        if (_suppressVmInputUntilMouseRelease)
        {
            hostOverlayOwnsInput = true;
            if (_suppressVmInputFrames > 0)
                _suppressVmInputFrames--;
            else if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1) &&
                     !Input.GetMouseButtonUp(0) && !Input.GetMouseButtonUp(1))
                _suppressVmInputUntilMouseRelease = false;
        }
        if (hostOverlayOwnsInput)
            // Overlay ownership suppresses pointer input only. Cursor position over
            // diagnostics must never disable keyboard/controller gameplay actions.
            input = WithoutHostPointerInput(capturedInput);
        if (_legacyGamepad?.LastSample.TriggeredActionMask != 0)
            Debug.Log($"VM_GAMEPAD_INPUT recognized={_legacyGamepad.IsRecognized} " +
                      $"raw=0x{_legacyGamepad.LastRawButtonMask:X} " +
                      $"sample=0x{_legacyGamepad.LastSample.HeldActionMask:X}/" +
                      $"0x{_legacyGamepad.LastSample.TriggeredActionMask:X} " +
                      $"routed=0x{input.HeldActionMask:X}/0x{input.TriggeredActionMask:X} " +
                      $"overlay={hostOverlayOwnsInput} active={_session.Prologue.VmTrace.ActiveScriptName}");
        if ((input.TriggeredActionMask & (1u << 4)) != 0)
            _deliveredConfirmCount++;
        _lastWarmHoverFrames = WarmVmHoverBeforeConfirm(_session, input);
        if ((input.TriggeredActionMask & (1u << 4)) != 0)
            Debug.Log($"VM_CONFIRM_INPUT cursor={input.CursorX},{input.CursorY} physical={input.PhysicalLeftButtonDown}/{input.PhysicalRightButtonDown} warm={_lastWarmHoverFrames} delivered={_deliveredConfirmCount} synthesized={_synthesizedConfirmCount}");
        var transitionCountBeforeTick = _session.Prologue.Vm.TransitionState.TransitionCount;
        var combatClockBeforeTick=_session.Prologue.Vm.TimerState.VirtualTimeMilliseconds;
        var result = _session.Tick(input);
        var burstTicks = DrainFieldScriptBurst(_session, input, fieldIsCurrentOwner, ref result);
        burstTicks += ImmediatePresentationWork.Drain(_session, input, forecastIsCurrentOwner || combatIsCurrentOwner, ref result);
        if (fieldIsCurrentOwner && fieldMilliseconds > 1)
            burstTicks += AdvanceFieldHostMilliseconds(_session, input,
                fieldMilliseconds - 1, ref result);
        if (forecastIsCurrentOwner)
        {
            burstTicks += ForecastHostClock.AdvanceMilliseconds(_session, input,
                fieldMilliseconds - 1, ref result);
            // A completed forecast cancel resumes FIELD's unpresented redraw
            // slices. Publish its next wait rather than one intermediate slice.
            if (result.Trace.ActiveScriptName == "FIELD.BIN")
                burstTicks += DrainFieldScriptBurst(_session, input, true, ref result);
        }
        if(combatIsCurrentOwner)
        {
            burstTicks += CombatHostClock.AdvanceMilliseconds(_session,input,
                CombatHostClock.RemainingMilliseconds(fieldMilliseconds,combatClockBeforeTick,
                    _session.Prologue.Vm.TimerState.VirtualTimeMilliseconds),ref result,out var combatUnspent);
            if(CombatHostClock.OwnsClock(result.Trace.ActiveScriptName))
                _fieldVirtualTimeRemainder+=combatUnspent;
            if(result.Trace.ActiveScriptName == "FIELD.BIN")
                burstTicks += DrainFieldScriptBurst(_session,input,true,ref result);
        }
        if (burstTicks > 0)
            Debug.Log($"VM_FIELD_BURST_DRAIN ticks={burstTicks} stop={result.Trace.StopReason} active={result.Trace.ActiveScriptName}");
        if (fieldIsCurrentOwner && result.Trace.TimerCallbackDispatchCount != _loggedFieldTimerDispatchCount)
        {
            _loggedFieldTimerDispatchCount = result.Trace.TimerCallbackDispatchCount;
            var fieldVm = _session.Prologue.Vm;
            fieldVm.TryGetLocalInteger(0x2F4D, out var sampledButtons);
            fieldVm.TryGetLocalInteger(0x2F4E, out var sampledEdges);
            fieldVm.TryGetLocalInteger(0x2F55, out var sampledHit);
            var fieldRender = fieldVm.FieldRenderState;
            Debug.Log($"VM_FIELD_TIMER count={_loggedFieldTimerDispatchCount} buttons=0x{sampledButtons:X} " +
                      $"edges=0x{sampledEdges:X} hit={sampledHit} physical={fieldVm.InputState.PhysicalLeftButtonDown}/" +
                      $"{fieldVm.InputState.PhysicalRightButtonDown} active={result.Trace.ActiveScriptName} " +
                      $"native={fieldVm.NativeContextActivationCount}/{fieldVm.NativeContextReturnCount} " +
                      $"view={BitConverter.Int32BitsToSingle(fieldRender.ViewXRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.ViewYRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.ViewZRaw):0.###} " +
                      $"normalized={BitConverter.Int32BitsToSingle(fieldRender.NormalizedXRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.NormalizedYRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.NormalizedZRaw):0.###} " +
                      $"direct={BitConverter.Int32BitsToSingle(fieldRender.DirectXRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.DirectYRaw):0.###}," +
                      $"{BitConverter.Int32BitsToSingle(fieldRender.DirectZRaw):0.###}");
        }
        if (fieldIsCurrentOwner && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0)))
        {
            var fieldVm = _session.Prologue.Vm;
            fieldVm.TryGetLocalInteger(0x2F4D, out var fieldButtons);
            fieldVm.TryGetLocalInteger(0x2F4E, out var fieldButtonEdges);
            fieldVm.TryGetLocalInteger(0x2F55, out var fieldHitAtEdge);
            Debug.Log($"VM_FIELD_MOUSE phase={(Input.GetMouseButtonDown(0) ? "down" : "up")} " +
                      $"physical={input.PhysicalLeftButtonDown}/{input.PhysicalRightButtonDown} " +
                      $"buttons=0x{fieldButtons:X} edges=0x{fieldButtonEdges:X} hit={fieldHitAtEdge} " +
                      $"timer={result.Trace.TimerCallbackDispatchCount} active={result.Trace.ActiveScriptName}");
        }
        var aimDrainFrames = 0;
        var aimDrainStarted = Time.realtimeSinceStartup;
        if (_aimReturnDrainPending)
        {
            var idle = new Sys4InputSnapshot(true, false, false, capturedInput.SwapMouseButtons,
                capturedInput.CursorX, capturedInput.CursorY);
            while (aimDrainFrames < 512 &&
                   _session.Prologue.Vm.ExternalReturnYieldCount == _loggedExternalReturnYieldCount &&
                   result.Status != GameTickStatus.Terminal)
            {
                result = _session.Tick(idle);
                aimDrainFrames++;
            }
            if (_session.Prologue.Vm.ExternalReturnYieldCount != _loggedExternalReturnYieldCount)
            {
                _aimReturnDrainPending = false;
                Debug.Log($"VM_AIM_RETURN_DRAIN frames={aimDrainFrames} " +
                          $"seconds={Time.realtimeSinceStartup - aimDrainStarted:0.000}");
            }
        }
        if (_session.Prologue.Vm.ExternalReturnYieldCount != _loggedExternalReturnYieldCount)
        {
            _loggedExternalReturnYieldCount = _session.Prologue.Vm.ExternalReturnYieldCount;
            Debug.Log($"VM_EXTERNAL_RETURN_YIELD script={_session.Prologue.Vm.LastExternalReturnYieldScriptName} " +
                      $"count={_loggedExternalReturnYieldCount} active={result.Trace.ActiveScriptName} " +
                      $"physical={_session.Prologue.Vm.InputState.PhysicalLeftButtonDown}/" +
                      $"{_session.Prologue.Vm.InputState.PhysicalRightButtonDown}");
        }
        CaptureTransitionPresentationSource(transitionCountBeforeTick);
        _audioPresenter?.Synchronize(_session.Prologue?.Vm, _session.RegisteredSceneSafety);
        if (_session.Prologue != null &&
            _session.Prologue.RootTransitionCount != _loggedRootTransitionCount)
        {
            _loggedRootTransitionCount = _session.Prologue.RootTransitionCount;
            Debug.Log($"VM_ROOT_TRANSITION count={_loggedRootTransitionCount} active={result.Trace.ActiveScriptName} offset=0x{result.Trace.StopByteOffset:X}");
        }
        if (_session.Prologue != null &&
            _session.Prologue.SchedulerReturnCount != _loggedSchedulerReturnCount)
        {
            _loggedSchedulerReturnCount = _session.Prologue.SchedulerReturnCount;
            Debug.Log($"VM_SCHEDULER_RETURN count={_loggedSchedulerReturnCount} active={result.Trace.ActiveScriptName} offset=0x{result.Trace.StopByteOffset:X}");
        }
        if (_session.Prologue != null &&
            _session.Prologue.Vm.TextState.MessageAcknowledgementPendingCount != _loggedMessagePendingCount)
        {
            _loggedMessagePendingCount = _session.Prologue.Vm.TextState.MessageAcknowledgementPendingCount;
            var textState = _session.Prologue.Vm.TextState;
            var runs = string.Join("|", textState.CurrentBlockTextRuns.Select(run =>
                $"{run.Mode}:{run.Text.Replace("\r", "\\r").Replace("\n", "\\n")}"));
            var sources = string.Join(",", _session.Prologue.Vm.RenderState.Textures
                .Where(texture => texture.SourceId != null)
                .Select(texture => $"0x{texture.SourceId!.Value:X}"));
            var layers = string.Join("|", _session.Prologue.Vm.RenderState.Layers
                .Where(layer => (layer.NativeFlags & 1) != 0 &&
                    (layer.LayerId == 0 || layer.LayerId >= 90000))
                .Select(layer => $"{layer.LayerId}:t{layer.TextureId}:src({layer.X},{layer.Y},{layer.Width},{layer.Height}):dst({layer.OffsetX},{layer.OffsetY}):argb{layer.NativeField60Argb:X8}"));
            var targets = string.Join("|", _session.Prologue.Vm.RenderState.RenderTargetSnapshots
                .Select(snapshot => $"t{snapshot.TextureId}:{snapshot.Width}x{snapshot.Height}:{snapshot.Textures.Count}tex:{snapshot.Layers.Count}layers"));
            var targetEvents = string.Join("|", _session.Prologue.Vm.RenderState.RecentTargetEvents.TakeLast(12));
            var transition = _session.Prologue.Vm.TransitionState.Current;
            var transitionText = transition == null ? "none" :
                $"0x{transition.Opcode:X}:mode{transition.NativeMode}:source{transition.SourceId}:destination{transition.DestinationId}:ticks{transition.DurationTicks}:immediate{transition.Immediate}";
            _session.Prologue.Vm.TryGetGlobalInteger(0x306D, out var speakerId);
            var speakerName = Sys4SpeakerNameResolver.ResolveCurrentBlock(
                textState, speakerId, _session.Prologue.SpeakerNames);
            Debug.Log($"VM_MESSAGE_WAIT count={_loggedMessagePendingCount} active={result.Trace.ActiveScriptName} offset=0x{result.Trace.StopByteOffset:X} runs=[{runs}] speaker=[{speakerId}:{speakerName}] sources=[{sources}] transition=[{transitionText}] targets=[{targets}] target_events=[{targetEvents}] layers=[{layers}]");
        }
        if (_session.Prologue != null &&
            _session.Prologue.Vm.TextState.MessageAcknowledgementCount != _loggedMessageAcknowledgementCount)
        {
            _loggedMessageAcknowledgementCount = _session.Prologue.Vm.TextState.MessageAcknowledgementCount;
            Debug.Log($"VM_MESSAGE_ADVANCE count={_loggedMessageAcknowledgementCount} active={result.Trace.ActiveScriptName} offset=0x{result.Trace.StopByteOffset:X}");
        }
        if (_session.ConfirmRetryCount != _loggedConfirmRetryCount)
        {
            _loggedConfirmRetryCount = _session.ConfirmRetryCount;
            Debug.Log($"VM_CONFIRM_RETRY count={_loggedConfirmRetryCount} stop={result.Trace.StopReason} offset=0x{result.Trace.StopByteOffset:X} dispatches={_session.Prologue?.HostInputDispatchCount}");
        }
        if ((input.TriggeredActionMask & (1u << 4)) != 0 && _session.Prologue != null)
        {
            var vm = _session.Prologue.Vm;
            vm.TryGetLocalInteger(0x3F7, out var selectedAfterConfirm);
            _session.Prologue.Vm.TryGetGlobalInteger(0, out var stateAfterConfirm);
            _session.Prologue.Vm.TryGetGlobalInteger(2, out var mirrorAfterConfirm);
            vm.TryGetLocalInteger(0x2F55, out var fieldHit);
            vm.TryGetLocalInteger(0x2F57, out var fieldPreviousHit);
            vm.TryGetLocalInteger(0x2F4B, out var fieldCursorX);
            vm.TryGetLocalInteger(0x2F4C, out var fieldCursorY);
            Debug.Log($"VM_CONFIRM_RESULT status={result.Status} reason={result.Reason} stop={result.Trace.StopReason} opcode=0x{result.Trace.StopOpcode:X} offset=0x{result.Trace.StopByteOffset:X} active={result.Trace.ActiveScriptName} selected={selectedAfterConfirm} state={stateAfterConfirm}/{mirrorAfterConfirm} dispatches={_session.Prologue.HostInputDispatchCount} timer={result.Trace.TimerCallbackDispatchCount} unconsumed={_session.LastConfirmWasUnconsumed} retry_phase={_session.ConfirmRetryPhase} field_hit={fieldHit}/{fieldPreviousHit} field_cursor={fieldCursorX},{fieldCursorY} rect={vm.LastRectangleHitResult}@{vm.LastRectangleHitX},{vm.LastRectangleHitY}/{vm.LastRectangleHitEntryCount} rect_count={vm.RectangleHitTestCount} native={vm.NativeContextActivationCount}/{vm.NativeContextReturnCount} input=reg{vm.InputState.CallbackRegistrationCount}:begin{vm.InputState.DispatchBeginCount}:call{vm.InputState.CallbackDispatchCount}:flush{vm.InputState.InputFlushCount}:held0x{vm.InputState.HeldActionMask:X}:trigger0x{vm.InputState.TriggeredActionMask:X}");
        }
        RefreshVmRenderPreviewIfChanged();
        if (result.Status == GameTickStatus.Terminal && !_vmTerminalLogged)
        {
            _vmTerminalLogged = true;
            Debug.LogError($"VM_FRAME_DRIVER_STOPPED reason={result.Reason} frame={result.Trace.FrameCount} " +
                           $"opcode=0x{result.Trace.StopOpcode:X} offset=0x{result.Trace.StopByteOffset:X} " +
                           $"label={result.Trace.StopLabel} active={result.Trace.ActiveScriptName} " +
                           $"native={_session?.Prologue?.Vm.ActiveNativeContextId}");
        }
    }

    private void OnGUI()
    {
        if(Sys4CanonicalFrontendSelection.CanonicalSelected)return;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.blackTexture, ScaleMode.StretchToFill);
        if (!AssetsLoaded)
        {
            GUI.Label(new Rect(20, 20, Screen.width - 40, 80), _loadError ?? "Loading title assets...");
            return;
        }

        var scale = Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
        var origin = new Vector2((Screen.width - ReferenceWidth * scale) * 0.5f, (Screen.height - ReferenceHeight * scale) * 0.5f);
        var stage = new Rect(origin.x, origin.y, ReferenceWidth * scale, ReferenceHeight * scale);
        if (_preTitle.Stage != PreTitleStage.Title)
        {
            DrawPreTitle(stage);
            return;
        }
        GUI.DrawTexture(stage, _background, ScaleMode.StretchToFill, false);

        if (_session?.Screen == GameScreen.Configuration)
        {
            if (_vmRenderPreview != null)
                GUI.DrawTexture(stage, _vmRenderPreview.Texture, ScaleMode.StretchToFill, false);
            return;
        }

        if (_session?.Screen == GameScreen.EushullyRoom)
        {
            if (_session.EushullyRoom != null &&
                AppendixPresentationPolicy.IsActive(_session.EushullyRoom.Vm))
            {
                GUI.DrawTexture(stage, _appendixBackgroundPreview?.Texture ??
                    Texture2D.blackTexture, ScaleMode.StretchToFill, false);
                return;
            }
            if (_vmRenderPreview != null)
                GUI.DrawTexture(stage, _vmRenderPreview.Texture, ScaleMode.StretchToFill, false);
            DrawEushullyRoomReaction(scale, origin);
            return;
        }

        if (_session?.Screen == GameScreen.PrologueReady)
        {
            if (_showVmRenderPreview && _vmRenderPreview != null)
            {
                GUI.DrawTexture(stage, _vmRenderPreview.Texture, ScaleMode.StretchToFill, false);
                DrawVmMessagePresentation(scale, origin);
                DrawVmChoicePresentation(scale, origin);
                DrawSrpgObjectiveOverlay(scale, origin);
                if (_showVmDiagnostics)
                    DrawVmRenderPreviewControls(scale, origin);
                else if (GUI.Button(ScaleRect(new Rect(20, 20, 150, 28), scale, origin), "Show diagnostics"))
                {
                    SuppressVmInputAfterHostControl();
                    _showVmDiagnostics = true;
                }
                // Native screen transitions cover the completed presentation,
                // including Unity-hosted message/HUD controls.
                DrawVmTransitionPresentation(stage);
                return;
            }
            DrawPrologueDiagnostic(scale, origin);
            return;
        }

        DrawSprite(TitleRect(0x22C, 0x10, 0x1B5, 0x10A), Logo, scale, origin);
        foreach (var button in Buttons)
            DrawSprite(TitleRect(button.Destination),
                button.NativeIndex == _titleSelectedIndex ? button.Selected : button.Normal, scale, origin);
        if (!string.IsNullOrWhiteSpace(_saveStatus))
            GUI.Label(ScaleRect(new Rect(18, 686, 620, 24), scale, origin), _saveStatus);
    }

    public void Activate(string label)
    {
        if (!Buttons.Any(button => button.Label == label))
            throw new ArgumentOutOfRangeException(nameof(label), label, "Unknown title button.");
        _activationCount++;
        _lastActivated = label;
        Debug.Log($"TITLE_BUTTON_ACTIVATED label={label} count={_activationCount}");
        if (label == "New Game")
        {
            if (_session == null)
                throw new InvalidOperationException("Game session is unavailable.");
            var prologue = _session.StartNewGame();
            _titleMusicStarted = false;
            ResetSrpgObjectiveOverlay();
            _audioPresenter?.Synchronize(prologue.Vm, _session.RegisteredSceneSafety);
            _vmTerminalLogged = false;
            Debug.Log($"PROLOGUE_READY startup={prologue.StartupScript.Provenance} first_scene={prologue.FirstScene.Provenance} decoded={prologue.VmTrace.DecodedInstructionCount} executed={prologue.VmTrace.ExecutedInstructionCount} stop={prologue.VmTrace.StopReason} opcode=0x{prologue.VmTrace.StopOpcode:X} offset=0x{prologue.VmTrace.StopByteOffset:X}");
        }
        else if (label == "Load Data" && !HasArgument("--title-test"))
        {
            LoadWorkspaceCheckpoint();
        }
        else if (label == "Configuration" && !HasArgument("--title-test"))
        {
            if (_session == null || _vfs == null)
                throw new InvalidOperationException("Game session is unavailable.");
            var configuration = _session.StartConfiguration(
                _titleMusicStarted ? TitleBgmTrackNumber : 0, _titleMusicStarted ? 1 : 0,
                EffectiveGamepadButtonCount());
            _configurationVirtualTimeRemainder = 0f;
            _vmTerminalLogged = false;
            _loggedConfigurationSelection = int.MinValue;
            _loggedConfigurationActivationPlayCount = 0;
            _loggedConfigurationScript = "";
            ClearVmRenderPreview();
            _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, configuration.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, configuration.Vm.SceneEntityState,
                configuration.Vm.FieldRenderState,
                CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight), configuration.Vm.TextState,
                ConfigurationMode7Anchor(configuration.VmTrace.ActiveScriptName));
            _vmRenderRevision = configuration.Vm.RenderState.Revision;
            _showVmRenderPreview = true;
            _showVmDiagnostics = false;
            Debug.Log($"CONFIGURATION_ENTERED source={configuration.ScriptEntry.Provenance} " +
                      $"decoded={configuration.Document.Instructions.Count} " +
                      $"executed={configuration.VmTrace.ExecutedInstructionCount} " +
                      $"stop={configuration.VmTrace.StopReason} opcode=0x{configuration.VmTrace.StopOpcode:X} " +
                      $"offset=0x{configuration.VmTrace.StopByteOffset:X} active={configuration.VmTrace.ActiveScriptName} " +
                      $"sources={string.Join("|", _vmRenderPreview.Sources)} " +
                      $"layers={_vmRenderPreview.RenderedLayerCount}/{_vmRenderPreview.MissingLayerCount}");
        }
        else if (label == "Eushully's Room" && !HasArgument("--title-test"))
        {
            if (_session == null || _vfs == null)
                throw new InvalidOperationException("Game session is unavailable.");
            var room = _session.StartEushullyRoom();
            _roomVirtualTimeRemainder = 0f;
            _loggedRoomSelection = int.MinValue;
            _vmTerminalLogged = false;
            ClearVmRenderPreview();
            if (!AppendixPresentationPolicy.TryCreateRoomBackground(room.Vm.RenderState,
                    out var appendixBackgroundState))
                throw new InvalidOperationException("ROOM authored Appendix background is unavailable.");
            _appendixBackgroundPreview = Sys4RenderPreview.Compose(_vfs,
                appendixBackgroundState, LegacyRenderWidth, LegacyRenderHeight);
            _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, room.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, room.Vm.SceneEntityState,
                room.Vm.FieldRenderState, null, room.Vm.TextState, -1,
                _session.RegisteredSceneSafety.ShouldBlackenCg(room.Vm),
                layer => CollectionShellPresentationPolicy.MustBlacken(room.VmTrace.ActiveScriptName, layer));
            _vmRenderRevision = room.Vm.RenderState.Revision;
            _showVmRenderPreview = true;
            _showVmDiagnostics = false;
            _titleMusicStarted = false;
            _audioPresenter?.Synchronize(room.Vm, _session.RegisteredSceneSafety);
            Debug.Log($"EUSHULLY_ROOM_ENTERED source={room.ScriptEntry.Provenance} " +
                      $"random={room.Vm.LastRandomValue}/4 calls={room.Vm.RandomModuloCount} " +
                      $"stop={room.VmTrace.StopReason} opcode=0x{room.VmTrace.StopOpcode:X} " +
                      $"offset=0x{room.VmTrace.StopByteOffset:X} active={room.VmTrace.ActiveScriptName} " +
                      $"layers={_vmRenderPreview.RenderedLayerCount}/{_vmRenderPreview.MissingLayerCount}");
        }
        else if (label == "Quit" && !HasArgument("--title-test"))
        {
            Application.Quit(0);
        }
    }

    private void UpdateTitleInteraction()
    {
        var input = UnitySys4InputAdapter.Capture(LegacyRenderWidth, LegacyRenderHeight,
            mapMouseButtonsToConfirm: false, gamepad: _legacyGamepad,
            gamepadBindings: _session?.TitleInputState);
        var cursorMoved = input.CursorX != _titleCursorX || input.CursorY != _titleCursorY;
        if (cursorMoved)
        {
            _titleCursorX = input.CursorX;
            _titleCursorY = input.CursorY;
            var hovered = HitTitleButton(input.CursorX, input.CursorY);
            if (hovered != _titleSelectedIndex)
            {
                _titleSelectedIndex = hovered;
                if (hovered >= 0)
                    PlayTitleSelectionSound();
                Debug.Log($"TITLE_SELECTION_CHANGED index={hovered} cursor={input.CursorX},{input.CursorY}");
            }
        }

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
            _titleMouseArmed = true;
        if (Input.GetMouseButtonUp(0))
        {
            var releasedOver = HitTitleButton(input.CursorX, input.CursorY);
            if (_titleMouseArmed && releasedOver >= 0)
                ActivateTitleIndex(releasedOver, "mouse-release");
            _titleMouseArmed = false;
        }

        if ((input.TriggeredActionMask & (1u << 0)) != 0)
            MoveTitleSelection(-1);
        else if ((input.TriggeredActionMask & (1u << 2)) != 0)
            MoveTitleSelection(1);
        else if ((input.TriggeredActionMask & ((1u << 1) | (1u << 3))) != 0)
            EnsureTitleSelection();
        else if ((input.TriggeredActionMask & (1u << 4)) != 0)
        {
            if (_titleSelectedIndex >= 0)
                ActivateTitleIndex(_titleSelectedIndex, "confirm-action-4");
        }
    }

    private static int HitTitleButton(int x, int y)
    {
        foreach (var button in Buttons)
            if (button.HitRegion.Contains(new Vector2(x, y)))
                return button.NativeIndex;
        return -1;
    }

    private void MoveTitleSelection(int delta)
    {
        _titleSelectedIndex = _titleSelectedIndex < 0
            ? 0
            : (_titleSelectedIndex + delta + Buttons.Length) % Buttons.Length;
        PlayTitleSelectionSound();
        Debug.Log($"TITLE_SELECTION_CHANGED index={_titleSelectedIndex} source=direction");
    }

    private void EnsureTitleSelection()
    {
        if (_titleSelectedIndex >= 0)
            return;
        _titleSelectedIndex = 0;
        PlayTitleSelectionSound();
        Debug.Log("TITLE_SELECTION_CHANGED index=0 source=orthogonal-direction");
    }

    private void ActivateTitleIndex(int nativeIndex, string source)
    {
        var button = Buttons.Single(candidate => candidate.NativeIndex == nativeIndex);
        _audioPresenter?.PlayStandaloneSfx(TitleActivationSoundOrdinal, 1);
        Debug.Log($"TITLE_INPUT_ACTIVATED index={nativeIndex} label={button.Label} source={source}");
        Activate(button.Label);
    }

    private void PlayTitleSelectionSound()
    {
        _audioPresenter?.PlayStandaloneSfx(TitleSelectionSoundOrdinal, 2);
    }

    private static Rect TitleRect(Rect legacy) =>
        TitleRect(legacy.x, legacy.y, legacy.width, legacy.height);

    private static Rect TitleRect(float x, float y, float width, float height) => new(
        x * ReferenceWidth / LegacyRenderWidth,
        y * ReferenceHeight / LegacyRenderHeight,
        width * ReferenceWidth / LegacyRenderWidth,
        height * ReferenceHeight / LegacyRenderHeight);

    public void ReturnToTitle()
    {
        _audioPresenter?.StopAll();
        _titleMusicStarted = false;
        ClearVmRenderPreview();
        _session?.ReturnToTitle();
        ResetSrpgObjectiveOverlay();
        Debug.Log("RETURNED_TO_TITLE");
    }

    private void UpdateConfigurationInteraction()
    {
        if (_session?.Configuration == null || _vfs == null)
            return;
        var configuration = _session.Configuration;
        var input = UnitySys4InputAdapter.Capture(LegacyRenderWidth, LegacyRenderHeight,
            mapMouseButtonsToConfirm: false, gamepad: _legacyGamepad,
            gamepadBindings: configuration.Vm.InputState);
        _configurationVirtualTimeRemainder += Mathf.Max(0f, Time.unscaledDeltaTime) * 1000f;
        var elapsedMilliseconds = Mathf.Clamp(Mathf.FloorToInt(_configurationVirtualTimeRemainder), 1, 100);
        _configurationVirtualTimeRemainder = Mathf.Max(0f,
            _configurationVirtualTimeRemainder - elapsedMilliseconds);
        var trace = configuration.Tick(input, elapsedMilliseconds);
        if ((input.HeldActionMask | input.TriggeredActionMask) != 0)
        {
            configuration.Vm.TryGetLocalInteger(0x3FC, out var inputGuard);
            configuration.Vm.TryGetLocalInteger(0x3F5, out var inputExit);
            configuration.Vm.InputState.TryGetCallback(7, out var cancelTarget);
            Debug.Log($"CONFIGURATION_INPUT held=0x{input.HeldActionMask:X} triggered=0x{input.TriggeredActionMask:X} " +
                      $"active={trace.ActiveScriptName} guard={inputGuard} exit={inputExit} cancel=0x{cancelTarget:X} " +
                      $"manager={configuration.Vm.InputState.ManagerCallbackDispatchCount} " +
                      $"timer={configuration.Vm.TimerState.CallbackDispatchCount} stop={trace.StopReason}@0x{trace.StopByteOffset:X}");
        }
        if (trace.ActiveScriptName != _loggedConfigurationScript)
        {
            var previousScript = _loggedConfigurationScript;
            _loggedConfigurationScript = trace.ActiveScriptName;
            configuration.Vm.TryGetGlobalString(0x27A, out var systemFont);
            configuration.Vm.TryGetGlobalString(0x279, out var gameFont);
            Debug.Log($"CONFIGURATION_SCRIPT from={previousScript} active={trace.ActiveScriptName} " +
                      $"depth={trace.ExternalScriptDepth} system_font={systemFont} game_font={gameFont}");
            if (trace.ActiveScriptName == "CONFIG4.BIN" &&
                configuration.Vm.RenderState.TryGetLayer(ConfigurationMode7Anchor(trace.ActiveScriptName),
                    out var characterPreviewLayer))
            {
                Debug.Log($"CONFIGURATION_MODE7_ANCHOR layer=0x{characterPreviewLayer.LayerId:X} " +
                          $"source={characterPreviewLayer.X},{characterPreviewLayer.Y}," +
                          $"{characterPreviewLayer.Width},{characterPreviewLayer.Height} " +
                          $"destination={characterPreviewLayer.OffsetX},{characterPreviewLayer.OffsetY} " +
                          $"mode={configuration.Vm.TextState.CurrentMode} " +
                          $"runs={configuration.Vm.TextState.CurrentBlockTextRuns.Count}");
                configuration.Vm.TryGetGlobalInteger(0x3227, out var yuelaColor);
                configuration.Vm.TryGetGlobalInteger(0x2C86, out var yuelaVoiceSuppression);
                configuration.Vm.TryGetLocalInteger(0xBDA, out var rosterScroll);
                Debug.Log($"CONFIGURATION_CHARACTER_STATE color_2=0x{yuelaColor:X6} " +
                          $"voice_2={yuelaVoiceSuppression} scroll={rosterScroll}");
            }
            if (trace.ActiveScriptName == "CONFIG5.BIN")
            {
                var bindings = new int[6];
                for (var index = 0; index < bindings.Length; index++)
                    configuration.Vm.TryGetGlobalInteger(unchecked((uint)(0x3211 + index)), out bindings[index]);
                configuration.Vm.TryGetGlobalInteger(0xFD49B, out var nativeButtonCount);
                Debug.Log($"CONFIGURATION_GAMEPAD_STATE button_count={nativeButtonCount} " +
                          $"bindings={string.Join(',', bindings)} layers=" +
                          string.Join('|', configuration.Vm.RenderState.Layers.Select(layer =>
                              $"{layer.LayerId:X}:{layer.TextureId:X}:{layer.X},{layer.Y}," +
                              $"{layer.Width},{layer.Height}@{layer.OffsetX},{layer.OffsetY}:" +
                              $"{layer.NativeFlags:X}:{layer.PresentationArgb:X8}")));
            }
        }
        _audioPresenter?.SynchronizeConfiguration(configuration.Vm);
        RefreshConfigurationPreviewIfChanged(configuration);
        var selectionLocal = trace.ActiveScriptName == "CONFIG5.BIN" ? 0x7DDu : 0x3F7u;
        configuration.Vm.TryGetLocalInteger(selectionLocal, out var selected);
        if (selected != _loggedConfigurationSelection)
        {
            _loggedConfigurationSelection = selected;
            Debug.Log($"CONFIGURATION_SELECTION index={selected} cursor={input.CursorX},{input.CursorY}");
        }
        if (configuration.Vm.AudioState.TryGetChannel(1, out var activationChannel) &&
            configuration.Vm.AudioState.PlayCount != _loggedConfigurationActivationPlayCount)
        {
            _loggedConfigurationActivationPlayCount = configuration.Vm.AudioState.PlayCount;
            configuration.Vm.TryGetGlobalInteger(0x4F3, out var confirmationAlertSetting);
            configuration.Vm.TryGetGlobalString(0x27A, out var systemFont);
            configuration.Vm.TryGetGlobalString(0x279, out var gameFont);
            var activatedIndex = selected;
            if (trace.ActiveScriptName == "CONFIG5.BIN")
                configuration.Vm.TryGetLocalInteger(0x7DF, out activatedIndex);
            Debug.Log($"CONFIGURATION_ACTIVATED index={activatedIndex} active={trace.ActiveScriptName} " +
                      $"message_speed={configuration.Vm.TextState.MessageSpeed} alpha={configuration.Vm.MessageWindowAlpha} " +
                      $"confirmation_alert={confirmationAlertSetting} sound=0x{activationChannel.SoundId:X} " +
                      $"restart={activationChannel.RestartCount} system_font={systemFont} game_font={gameFont}");
            if (trace.ActiveScriptName == "CONFIG5.BIN")
            {
                var bindings = new int[6];
                for (var index = 0; index < bindings.Length; index++)
                    configuration.Vm.TryGetGlobalInteger(unchecked((uint)(0x3211 + index)), out bindings[index]);
                configuration.Vm.TryGetGlobalInteger(0xFD49B, out var nativeButtonCount);
                Debug.Log($"CONFIGURATION_GAMEPAD_BINDINGS button_count={nativeButtonCount} " +
                          $"bindings={string.Join(',', bindings)}");
            }
        }
        if (trace.StopReason == Sys4VmStopReason.Completed)
        {
            Debug.Log($"CONFIGURATION_EXITED executed={trace.ExecutedInstructionCount} " +
                      $"offset=0x{trace.StopByteOffset:X} active={trace.ActiveScriptName}");
            ReturnToTitle();
        }
        else if (trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit) &&
                 !_vmTerminalLogged)
        {
            _vmTerminalLogged = true;
            Debug.LogError($"CONFIGURATION_STOPPED reason={trace.StopReason} opcode=0x{trace.StopOpcode:X} " +
                           $"offset=0x{trace.StopByteOffset:X} active={trace.ActiveScriptName}");
        }
    }

    private void UpdateEushullyRoomInteraction()
    {
        if (_session?.EushullyRoom == null || _vfs == null)
            return;
        var room = _session.EushullyRoom;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
            _leftMouseReleaseArmed = true;
        var unityLeftMouseRelease = Input.GetMouseButtonUp(0) && _leftMouseReleaseArmed;
        if (Input.GetMouseButtonUp(0))
            _leftMouseReleaseArmed = false;
        var input = UnitySys4InputAdapter.Capture(LegacyRenderWidth, LegacyRenderHeight,
            mapMouseButtonsToConfirm: false, gamepad: _legacyGamepad,
            gamepadBindings: room.Vm.InputState);
        input = RouteEushullyRoomInput(input,
            _session.RegisteredSceneSafety.Protects(room.Vm) &&
            room.Vm.TextState.MessageAcknowledgementPending,
            unityLeftMouseRelease);
        _roomVirtualTimeRemainder += Mathf.Max(0f, Time.unscaledDeltaTime) * 1000f;
        var elapsedMilliseconds = Mathf.Clamp(Mathf.FloorToInt(_roomVirtualTimeRemainder), 1, 100);
        _roomVirtualTimeRemainder = Mathf.Max(0f, _roomVirtualTimeRemainder - elapsedMilliseconds);
        var trace = room.Tick(input, elapsedMilliseconds);
        var appendixActive = AppendixPresentationPolicy.IsActive(room.Vm);
        _audioPresenter?.Synchronize(room.Vm, _session.RegisteredSceneSafety,
            muteVoiceForOpaqueShell: appendixActive);

        room.Vm.TryGetLocalInteger(0x107, out var selected);
        if (selected != _loggedRoomSelection)
        {
            _loggedRoomSelection = selected;
            Debug.Log($"EUSHULLY_ROOM_SELECTION index={selected} cursor={input.CursorX},{input.CursorY}");
        }

        if (appendixActive)
            _vmRenderRevision = -1;
        else if (room.Vm.RenderState.Revision != _vmRenderRevision)
        {
            var old = _vmRenderPreview;
            _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, room.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, room.Vm.SceneEntityState,
                room.Vm.FieldRenderState, null, room.Vm.TextState, -1,
                _session.RegisteredSceneSafety.ShouldBlackenCg(room.Vm),
                layer => CollectionShellPresentationPolicy.MustBlacken(room.VmTrace.ActiveScriptName, layer));
            _vmRenderRevision = room.Vm.RenderState.Revision;
            if (old != null)
                Destroy(old.Texture);
        }

        if (trace.StopReason == Sys4VmStopReason.Completed)
        {
            Debug.Log("EUSHULLY_ROOM_EXITED");
            ReturnToTitle();
        }
        else if (trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit) &&
                 !_vmTerminalLogged)
        {
            _vmTerminalLogged = true;
            Debug.LogError($"EUSHULLY_ROOM_STOPPED reason={trace.StopReason} opcode=0x{trace.StopOpcode:X} " +
                           $"offset=0x{trace.StopByteOffset:X} active={trace.ActiveScriptName}");
        }
    }

    private void RefreshConfigurationPreviewIfChanged(ConfigurationInfo configuration)
    {
        if (_vfs == null || configuration.Vm.RenderState.Revision == _vmRenderRevision)
            return;
        var old = _vmRenderPreview;
        _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, configuration.Vm.RenderState,
            LegacyRenderWidth, LegacyRenderHeight, configuration.Vm.SceneEntityState,
            configuration.Vm.FieldRenderState,
            CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight), configuration.Vm.TextState,
            ConfigurationMode7Anchor(configuration.VmTrace.ActiveScriptName));
        _vmRenderRevision = configuration.Vm.RenderState.Revision;
        if (old != null)
            Destroy(old.Texture);
    }

    // CONFIG2 creates its preview skin at base+0x578. CONFIG4 creates the same
    // mode-7 presentation family at base+0x4B0. Both IDs and rectangles come
    // directly from their effective scripts; they are not screenshot geometry.
    private static int ConfigurationMode7Anchor(string activeScriptName) =>
        activeScriptName == "CONFIG4.BIN" ? 0x11170 + 0x4B0 : 0x11170 + 0x578;

    private void OnDestroy()
    {
        try
        {
            if(_battleMovies!=null)TrackMovieRetirement(_battleMovies);
            var retirement=Task.WhenAll(_movieRetirements);
            if(!retirement.Wait(10000))Debug.LogError("Battle movie worker retirement exceeded shutdown deadline.");
        }
        catch(Exception error){Debug.LogError($"Battle movie retirement failed: {error}");}
        ClearVmRenderPreview();
        if (_preTitlePlayer != null)
        {
            _preTitlePlayer.Stop();
            _preTitlePlayer.prepareCompleted -= OnPreTitlePrepared;
            _preTitlePlayer.frameReady -= OnPreTitleFrameReady;
            _preTitlePlayer.loopPointReached -= OnPreTitleCompleted;
            _preTitlePlayer.errorReceived -= OnPreTitleError;
        }
        if (_preTitleTexture != null)
        {
            _preTitleTexture.Release();
            Destroy(_preTitleTexture);
        }
    }

    private void InitializePreTitlePlayback(LegacyGameVfs vfs)
    {
        _preTitleTexture = new RenderTexture(LegacyRenderWidth, LegacyRenderHeight, 0,
            RenderTextureFormat.ARGB32)
        {
            name = "Pre-title movie",
            filterMode = FilterMode.Bilinear
        };
        _preTitleTexture.Create();
        _preTitlePlayer = gameObject.AddComponent<VideoPlayer>();
        _preTitlePlayer.name = "SYS4 Pre-title Movie";
        _preTitlePlayer.playOnAwake = false;
        _preTitlePlayer.isLooping = false;
        _preTitlePlayer.waitForFirstFrame = true;
        _preTitlePlayer.skipOnDrop = false;
        _preTitlePlayer.renderMode = VideoRenderMode.RenderTexture;
        _preTitlePlayer.targetTexture = _preTitleTexture;
        _preTitlePlayer.audioOutputMode = VideoAudioOutputMode.Direct;
        _preTitlePlayer.sendFrameReadyEvents = true;
        _preTitlePlayer.prepareCompleted += OnPreTitlePrepared;
        _preTitlePlayer.frameReady += OnPreTitleFrameReady;
        _preTitlePlayer.loopPointReached += OnPreTitleCompleted;
        _preTitlePlayer.errorReceived += OnPreTitleError;

        var cacheDirectory = Path.Combine(TitleAssetResolver.ResolveContentRoot(), "Cache", "Media");
        var logo = vfs.Resolve(LogoMovieLogicalId);
        var opening = vfs.Resolve(OpeningMovieLogicalId);
        _logoMovieTask = Task.Run(() => VfsMediaCache.Materialize(logo, cacheDirectory));
        _openingMovieTask = Task.Run(() => VfsMediaCache.Materialize(opening, cacheDirectory));
        Debug.Log($"PRETITLE_MEDIA_RESOLVED logo={logo.Provenance} opening={opening.Provenance}");
    }

    private void UpdatePreTitle()
    {
        var before = _preTitle.Stage;
        var primaryClick = Input.GetMouseButtonDown(0);
        _preTitle.Advance(Time.unscaledDeltaTime, primaryClick, _preTitleMovieCompleted,
            _preTitleMovieVisible);
        if (_preTitle.Stage != before)
        {
            Debug.Log($"PRETITLE_STAGE from={before} to={_preTitle.Stage}");
            if (_preTitle.Stage is PreTitleStage.LogoMovie or PreTitleStage.OpeningMovie)
            {
                StopPreTitleMovie();
                _preTitleMovieRequested = false;
            }
            else if (_preTitle.Stage == PreTitleStage.Title)
            {
                StopPreTitleMovie();
                EnsureTitleMusic();
            }
        }

        if (_preTitle.Stage is PreTitleStage.LogoMovie or PreTitleStage.OpeningMovie)
        {
            TryStartPreTitleMovie();
            ObservePreTitleFrame();
        }
    }

    private void TryStartPreTitleMovie()
    {
        if (_preTitleMovieRequested || _preTitlePlayer == null)
            return;
        var task = _preTitle.Stage == PreTitleStage.LogoMovie ? _logoMovieTask : _openingMovieTask;
        if (task == null || !task.IsCompleted)
            return;
        if (task.IsFaulted)
        {
            _loadError = task.Exception?.GetBaseException().Message ?? "Pre-title media extraction failed.";
            Debug.LogError($"PRETITLE_MEDIA_FAILED stage={_preTitle.Stage} reason={_loadError}");
            _preTitleMovieRequested = true;
            return;
        }
        _preTitleMovieRequested = true;
        _preTitlePlayer.url = new Uri(task.Result).AbsoluteUri;
        _preTitlePlayer.Prepare();
        Debug.Log($"PRETITLE_MEDIA_PREPARE stage={_preTitle.Stage} path={task.Result}");
    }

    private void OnPreTitlePrepared(VideoPlayer player)
    {
        player.Play();
        Debug.Log($"PRETITLE_MEDIA_PLAY stage={_preTitle.Stage} frames={player.frameCount} rate={player.frameRate:F3} length={player.length:F3} audio_tracks={player.audioTrackCount}");
    }

    private void OnPreTitleFrameReady(VideoPlayer player, long frame)
    {
        MarkPreTitleMovieVisible(frame);
    }

    private void ObservePreTitleFrame()
    {
        if (!_preTitleMovieVisible && _preTitlePlayer != null && _preTitlePlayer.isPrepared &&
            _preTitlePlayer.frame >= 0)
            MarkPreTitleMovieVisible(_preTitlePlayer.frame);
    }

    private void MarkPreTitleMovieVisible(long frame)
    {
        if (_preTitleMovieVisible)
            return;
        _preTitleMovieVisible = true;
        Debug.Log($"PRETITLE_FIRST_FRAME stage={_preTitle.Stage} frame={frame}");
    }

    private void OnPreTitleCompleted(VideoPlayer player)
    {
        _preTitleMovieCompleted = true;
        Debug.Log($"PRETITLE_MEDIA_COMPLETE stage={_preTitle.Stage} frame={player.frame}");
    }

    private void OnPreTitleError(VideoPlayer player, string message)
    {
        _loadError = $"{_preTitle.Stage}: {message}";
        Debug.LogError($"PRETITLE_MEDIA_DECODE_FAILED stage={_preTitle.Stage} reason={message}");
    }

    private void StopPreTitleMovie()
    {
        if (_preTitlePlayer != null)
            _preTitlePlayer.Stop();
        _preTitleMovieVisible = false;
        _preTitleMovieCompleted = false;
    }

    private void EnsureTitleMusic()
    {
        // Do not let the managed title owner replace a script-owned track after a
        // screen handoff. ROOM.BIN immediately requests its own 0x1D BGM.
        if (_session?.Screen != GameScreen.Title || _titleMusicStarted ||
            HasArgument("--title-test") || _audioPresenter == null)
            return;
        _titleMusicStarted = true;
        _audioPresenter.PlayStandaloneBgm(TitleBgmTrackNumber, true);
        Debug.Log($"TITLE_BGM_REQUEST id=0x{TitleBgmTrackNumber:X} logical=BGM{TitleBgmTrackNumber:D3}.OGG");
    }

    private void DrawPreTitle(Rect stage)
    {
        if (_preTitle.Stage is PreTitleStage.Disclaimer or PreTitleStage.DisclaimerFade)
        {
            GUI.DrawTexture(stage, _disclaimer!, ScaleMode.StretchToFill, false);
            _preTitle.MarkDisclaimerPresented();
            if (_preTitle.Stage == PreTitleStage.DisclaimerFade)
            {
                GUI.color = new Color(1f, 1f, 1f, _preTitle.DisclaimerFadeProgress);
                GUI.DrawTexture(stage, Texture2D.whiteTexture, ScaleMode.StretchToFill, false);
                GUI.color = Color.white;
            }
            return;
        }

        GUI.DrawTexture(stage, Texture2D.whiteTexture, ScaleMode.StretchToFill, false);
        if (_preTitleMovieVisible && _preTitleTexture != null)
            GUI.DrawTexture(stage, _preTitleTexture, ScaleMode.StretchToFill, false);
        if (!string.IsNullOrWhiteSpace(_loadError))
            GUI.Label(new Rect(stage.x + 20, stage.y + 20, stage.width - 40, 80), _loadError);
    }

    private void DrawPrologueDiagnostic(float scale, Vector2 origin)
    {
        var info = _session?.Prologue;
        if (info == null)
            return;

        GUI.color = new Color(0.025f, 0.055f, 0.09f, 0.96f);
        GUI.Box(ScaleRect(new Rect(180, 92, 920, 536), scale, origin), GUIContent.none);
        GUI.color = Color.white;
        var titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(20, Mathf.RoundToInt(38 * scale)),
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.45f, 0.95f, 0.9f) }
        };
        var bodyStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = Mathf.Max(14, Mathf.RoundToInt(21 * scale)),
            wordWrap = true,
            normal = { textColor = Color.white }
        };
        GUI.Label(ScaleRect(new Rect(220, 125, 840, 65), scale, origin), "STARTUP SCRIPT INSPECTED", titleStyle);
        var message =
            $"GAMESTART.BIN: {info.StartupDocument.Header.Signature.Trim()} / engine {info.StartupDocument.Header.EngineVersion}\n" +
            $"Decoded: {info.VmTrace.DecodedInstructionCount} | Frames: {info.VmTrace.FrameCount}\n" +
            $"Active script: {FormatActiveScript(info.VmTrace)} (depth {info.VmTrace.ExternalScriptDepth})\n" +
            $"Last input action: {FormatActionMask(info.LastDeliveredActionMask)}\n" +
            $"Executed safely: {info.VmTrace.ExecutedInstructionCount}\n" +
            $"SetTB state: 0x{info.VmTrace.TbState:X8}\n" +
            $"Restores: {info.VmTrace.CurrentDataRestoreCount} | Jumps: {info.VmTrace.JumpCount} | Branches: {info.VmTrace.ConditionalBranchCount}\n" +
            $"Stop: {info.VmTrace.StopReason}\n" +
            $"Next: {info.NextUnsupported}\n\n" +
            $"SC0000.BIN header: {info.FirstSceneHeader.Signature.Trim()}";
        GUI.Label(ScaleRect(new Rect(245, 215, 790, 290), scale, origin), message, bodyStyle);
        if (GUI.Button(ScaleRect(new Rect(325, 535, 300, 62), scale, origin), "VM render preview"))
            ShowVmRenderPreview();
        if (GUI.Button(ScaleRect(new Rect(655, 535, 300, 62), scale, origin), "Back to title"))
            ReturnToTitle();
    }

    private void ShowVmRenderPreview()
    {
        _fieldVirtualTimeRemainder = 0f;
        if (_vfs == null || _session?.Prologue == null)
            return;
        ClearVmRenderPreview();
        _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, _session.Prologue.Vm.RenderState,
            LegacyRenderWidth, LegacyRenderHeight, _session.Prologue.Vm.SceneEntityState,
            _session.Prologue.Vm.FieldRenderState, null, null, -1,
            _session.RegisteredSceneSafety.ShouldBlackenCg(_session.Prologue.Vm));
        _vmRenderRevision = _session.Prologue.Vm.RenderState.Revision;
        _showVmRenderPreview = true;
        _showVmDiagnostics = true;
        SuppressVmInputAfterHostControl();
        Debug.Log($"VM_RENDER_PREVIEW sources={string.Join("|", _vmRenderPreview.Sources)} rendered_layers={_vmRenderPreview.RenderedLayerCount} missing_layers={_vmRenderPreview.MissingLayerCount}");
    }

    private void DrawVmRenderPreviewControls(float scale, Vector2 origin)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        var furigana = _session?.Prologue?.Vm.TextState.LastFurigana;
        var showFurigana = furigana != null &&
                           (!string.IsNullOrWhiteSpace(furigana.BaseText) || !string.IsNullOrWhiteSpace(furigana.Reading));
        GUI.Box(ScaleRect(new Rect(20, 20, 600, showFurigana ? 270 : 212), scale, origin), GUIContent.none);
        GUI.color = Color.white;
        var source = _vmRenderPreview == null ? "none" : string.Join(", ", _vmRenderPreview.Sources);
        GUI.Label(ScaleRect(new Rect(35, 28, 440, 28), scale, origin), $"VM layers — {source}");
        var selected = -1;
        _session?.Prologue?.Vm.TryGetLocalInteger(0x3F7, out selected);
        GUI.Label(ScaleRect(new Rect(35, 52, 440, 28), scale, origin),
            $"Authentic selection: {FormatGameSettingSelection(selected)}");
        var tooltip = _session?.Prologue?.Vm.TextState.LastText ?? "";
        GUI.Label(ScaleRect(new Rect(35, 76, 570, 44), scale, origin),
            string.IsNullOrEmpty(tooltip) ? "Authentic tooltip: waiting" : $"Authentic tooltip: {tooltip}");
        var trace = _session?.Prologue?.VmTrace;
        GUI.Label(ScaleRect(new Rect(35, 114, 570, 28), scale, origin),
            trace == null ? "Authentic phase: unavailable" :
            $"Authentic phase: {FormatActiveScript(trace)} | confirm {_deliveredConfirmCount} / warm {_lastWarmHoverFrames}");
        if (showFurigana)
        {
            var readingStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(9, Mathf.RoundToInt(12 * scale)) };
            var baseStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(13, Mathf.RoundToInt(20 * scale)) };
            GUI.Label(ScaleRect(new Rect(35, 142, 570, 22), scale, origin), furigana!.Reading, readingStyle);
            GUI.Label(ScaleRect(new Rect(35, 162, 570, 32), scale, origin), furigana.BaseText, baseStyle);
        }
        var controlsY = showFurigana ? 232 : 174;
        GUI.Label(ScaleRect(new Rect(35, controlsY - 26, 550, 24), scale, origin), _saveStatus);
        if (GUI.Button(ScaleRect(new Rect(35, controlsY, 180, 28), scale, origin), "Back to diagnostic"))
        {
            SuppressVmInputAfterHostControl();
            _showVmRenderPreview = false;
        }
        if (GUI.Button(ScaleRect(new Rect(230, controlsY, 150, 28), scale, origin), "Hide diagnostics"))
        {
            SuppressVmInputAfterHostControl();
            _showVmDiagnostics = false;
        }
        if (GUI.Button(ScaleRect(new Rect(395, controlsY, 90, 28), scale, origin), "Save F5"))
        {
            SuppressVmInputAfterHostControl();
            SaveWorkspaceCheckpoint();
        }
        if (GUI.Button(ScaleRect(new Rect(495, controlsY, 90, 28), scale, origin), "Load F9"))
        {
            SuppressVmInputAfterHostControl();
            LoadWorkspaceCheckpoint();
        }
    }

    private void DrawVmMessagePresentation(float scale, Vector2 origin)
    {
        var vm = _session?.Prologue?.Vm;
        if (vm == null)
            return;
        vm.TryGetGlobalInteger(0x306D, out var speakerId);
        var sceneId = 0;
        var safety = _session?.RegisteredSceneSafety;
        var hasScene = safety != null && safety.TryResolveSceneId(vm, out sceneId);
        var protectedScene = hasScene && safety!.Protects(sceneId);
        var speakerName = protectedScene ? "" : Sys4SpeakerNameResolver.ResolveCurrentBlock(
            vm.TextState, speakerId, _session?.Prologue?.SpeakerNames ?? new Dictionary<int, string>());
        var model = Sys4MessagePresentationModel.From(vm.TextState, vm.MessageWindowAlpha, speakerName,
            safetyPolicy: _session?.RegisteredSceneSafety, sceneId: sceneId);
        if (!model.Visible)
            return;

        Rect LegacyRect(float x, float y, float width, float height) => ScaleRect(new Rect(
            x * ReferenceWidth / LegacyRenderWidth,
            y * ReferenceHeight / LegacyRenderHeight,
            width * ReferenceWidth / LegacyRenderWidth,
            height * ReferenceHeight / LegacyRenderHeight), scale, origin);

        var window = LegacyRect(model.X, model.Y, model.Width, model.Height);
        if (_messageUi != null)
        {
            DrawMessageBacking(window, Mathf.Max(0.72f, model.WindowAlpha / 255f));
            DrawTextureRegion(_messageUi, window, MessageWindowFrame);
        }
        else
            DrawDialoguePanel(window, new Color(0.22f, 0.01f, 0.08f, Mathf.Max(0.72f, model.WindowAlpha / 255f)));
        if (!string.IsNullOrWhiteSpace(model.SpeakerName))
        {
            var nameWindow = LegacyRect(model.NameX, model.NameY, model.NameWidth, model.NameHeight);
            if (_messageUi != null)
            {
                DrawMessageBacking(nameWindow, 0.9f);
                DrawTextureRegion(_messageUi, nameWindow, MessageNameFrame);
            }
            else
                DrawDialoguePanel(nameWindow, new Color(0.22f, 0.01f, 0.08f, 0.9f));
            var nameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Max(15, Mathf.RoundToInt(20 * ReferenceHeight / LegacyRenderHeight * scale)),
                normal = { textColor = Color.white }
            };
            DrawOutlinedLabel(nameWindow, model.SpeakerName, nameStyle, scale);
        }
        var textStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            wordWrap = true,
            fontSize = Mathf.Max(14, Mathf.RoundToInt(model.FontSize * ReferenceHeight / LegacyRenderHeight * scale)),
            normal = { textColor = Color.white }
        };
        var textRect = LegacyRect(model.X + model.PaddingX, model.Y + model.PaddingY,
            model.Width - model.PaddingX * 2, model.Height - model.PaddingY * 2);
        DrawOutlinedLabel(textRect, model.Text, textStyle, scale);

        var controlTooltips = new[] { "Backlog", "Advance", "Auto", "Skip all text", "Hide window" };
        for (var index = 0; index < controlTooltips.Length; index++)
        {
            var controlRect = LegacyRect(model.ControlsX + index * (model.ControlWidth + 2), model.ControlsY,
                model.ControlWidth, model.ControlHeight);
            var oldColor = GUI.color;
            var active = (index == 2 && vm.TextState.AutoMessageEnabled) ||
                         (index == 3 && vm.TextState.ReadTextSkipEnabled);
            var hover = controlRect.Contains(Event.current.mousePosition);
            if (active)
                GUI.color = new Color(1f, 0.72f, 0.78f, 1f);
            else if (hover)
                GUI.color = new Color(1f, 0.9f, 0.92f, 1f);
            if (_messageUi != null)
                DrawTextureRegion(_messageUi, controlRect, MessageControlFrames[index]);
            if (GUI.Button(controlRect, new GUIContent(_messageUi == null ? index switch
                {
                    0 => "◁", 1 => "▷", 2 => "≫", 3 => "≫", _ => "×"
                } : "", controlTooltips[index]), _messageUi == null ? GUI.skin.button : GUIStyle.none))
            {
                SuppressVmInputAfterHostControl();
                if (index == 2)
                {
                    _session!.ApplyHostEvent(WorkspaceHostEventKind.ToggleAutoMessage);
                    Debug.Log($"VM_MESSAGE_CONTROL auto={vm.TextState.AutoMessageEnabled}");
                }
                else if (index == 3)
                {
                    // Remaster control: skip all dialogue, including unseen text. Native
                    // read-only filtering can be restored with persistent read history.
                    _session!.ApplyHostEvent(WorkspaceHostEventKind.ToggleSkipAllText);
                    Debug.Log($"VM_MESSAGE_CONTROL skip={vm.TextState.ReadTextSkipEnabled} scope=all");
                }
            }
            GUI.color = oldColor;
        }
        GUI.color = Color.white;
    }

    private void DrawEushullyRoomReaction(float scale, Vector2 origin)
    {
        var room = _session?.EushullyRoom;
        if (room == null || AppendixPresentationPolicy.IsActive(room.Vm))
            return;
        if (!TryGetEushullyRoomMessageWindow(room, out var authoredWindow))
            return;

        Rect LegacyRect(float x, float y, float width, float height) => ScaleRect(new Rect(
            x * ReferenceWidth / LegacyRenderWidth,
            y * ReferenceHeight / LegacyRenderHeight,
            width * ReferenceWidth / LegacyRenderWidth,
            height * ReferenceHeight / LegacyRenderHeight), scale, origin);

        // The native room owns an empty message surface before any hover. Draw its
        // authored rectangle independently from reaction text visibility.
        var window = LegacyRect(authoredWindow.x, authoredWindow.y,
            authoredWindow.width, authoredWindow.height);
        var alpha = Mathf.Max(0.72f, room.Vm.MessageWindowAlpha / 255f);
        if (_messageUi != null)
        {
            DrawMessageBacking(window, alpha);
            DrawTextureRegion(_messageUi, window, MessageWindowFrame);
        }
        else
            DrawDialoguePanel(window, new Color(0.22f, 0.01f, 0.08f, alpha));

        var roomSceneId = 0;
        var roomSafety = _session?.RegisteredSceneSafety;
        var hasRoomScene = roomSafety != null && roomSafety.TryResolveSceneId(room.Vm, out roomSceneId);
        var protectedScene = hasRoomScene && roomSafety!.Protects(roomSceneId);
        // ROOM hover reactions disappear outside its five regions. A protected
        // Replay child instead remains visible as an opaque ID-only message.
        if (!protectedScene && !HasVisibleEushullyRoomReaction(room))
            return;
        room.Vm.TryGetGlobalInteger(0x306D, out var speakerId);
        var speakerName = protectedScene ? "" : Sys4SpeakerNameResolver.ResolveCurrentBlock(
            room.Vm.TextState, speakerId, room.SpeakerNames);
        var model = Sys4MessagePresentationModel.From(room.Vm.TextState,
            room.Vm.MessageWindowAlpha, speakerName, forceVisible: true,
            safetyPolicy: _session?.RegisteredSceneSafety,
            sceneId: hasRoomScene ? roomSceneId : 0);
        if (!model.Visible)
            return;

        if (!string.IsNullOrWhiteSpace(model.SpeakerName))
        {
            var nameWindow = LegacyRect(model.NameX, model.NameY, model.NameWidth, model.NameHeight);
            if (_messageUi != null)
            {
                DrawMessageBacking(nameWindow, 0.9f);
                DrawTextureRegion(_messageUi, nameWindow, MessageNameFrame);
            }
            else
                DrawDialoguePanel(nameWindow, new Color(0.22f, 0.01f, 0.08f, 0.9f));
            var nameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Max(15, Mathf.RoundToInt(20 * ReferenceHeight / LegacyRenderHeight * scale)),
                normal = { textColor = Color.white }
            };
            DrawOutlinedLabel(nameWindow, model.SpeakerName, nameStyle, scale);
        }

        var textStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            wordWrap = true,
            fontSize = Mathf.Max(14, Mathf.RoundToInt(model.FontSize * ReferenceHeight / LegacyRenderHeight * scale)),
            normal = { textColor = Color.white }
        };
        var textRect = LegacyRect(authoredWindow.x + model.PaddingX,
            authoredWindow.y + model.PaddingY,
            authoredWindow.width - model.PaddingX * 2,
            authoredWindow.height - model.PaddingY * 2);
        DrawOutlinedLabel(textRect, model.Text, textStyle, scale);
    }

    private static bool TryGetEushullyRoomMessageWindow(EushullyRoomInfo room, out Rect window)
    {
        if (room.Vm.RenderState.TryGetLayer(EushullyRoomMessageLayerId, out var layer) &&
            layer.Width > 0 && layer.Height > 0)
        {
            window = new Rect(layer.OffsetX, layer.OffsetY, layer.Width, layer.Height);
            return true;
        }
        window = default;
        return false;
    }

    private static bool HasVisibleEushullyRoomReaction(EushullyRoomInfo room) =>
        room.Vm.TryGetLocalInteger(0x107, out var selected) &&
        selected is >= 0 and < 5 && room.Vm.TextState.CurrentBlockTextRuns.Count > 0;

    private void DrawVmChoicePresentation(float scale, Vector2 origin)
    {
        var vm = _session?.Prologue?.Vm;
        var trace = _session?.Prologue?.VmTrace;
        if (vm == null || !string.Equals(trace?.ActiveScriptName, "BUNKI.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            !vm.TryGetGlobalInteger(0x136F85, out var optionCount) || optionCount <= 0 ||
            !vm.TryGetLocalInteger(0x8B, out var width) ||
            !vm.TryGetLocalInteger(0x8C, out var height) ||
            !vm.TryGetLocalInteger(0, out var x) || !vm.TryGetLocalInteger(1, out var y))
        {
            _vmChoiceLogged = false;
            return;
        }

        Rect LegacyRect(float legacyX, float legacyY, float legacyWidth, float legacyHeight) =>
            ScaleRect(new Rect(legacyX * ReferenceWidth / LegacyRenderWidth,
                legacyY * ReferenceHeight / LegacyRenderHeight,
                legacyWidth * ReferenceWidth / LegacyRenderWidth,
                legacyHeight * ReferenceHeight / LegacyRenderHeight), scale, origin);

        var options = new List<string>(optionCount);
        for (var index = 0; index < optionCount; index++)
            options.Add(vm.TryGetGlobalString(unchecked(0x2263u + (uint)index), out var option)
                ? option : "");
        vm.TryGetLocalInteger(9, out var hovered);
        vm.TryGetLocalInteger(0x95, out var textInsetX);
        vm.TryGetLocalInteger(0x96, out var textInsetY);

        var panel = LegacyRect(x, y, width, height);
        GUI.color = new Color(0.28f, 0.015f, 0.14f, 0.96f);
        GUI.DrawTexture(LegacyRect(x + 24, y + 24, width - 48, height - 48),
            Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.color = Color.white;
        if (_choiceUi != null)
        {
            DrawTextureRegion(_choiceUi, LegacyRect(x, y, 80, 80), ChoiceTopLeft);
            DrawTextureRegion(_choiceUi, LegacyRect(x, y + height - 80, 80, 80), ChoiceBottomLeft);
            DrawTextureRegion(_choiceUi, LegacyRect(x + width - 80, y, 80, 80), ChoiceTopRight);
            DrawTextureRegion(_choiceUi, LegacyRect(x + width - 80, y + height - 80, 80, 80), ChoiceBottomRight);
            if (width > 160)
            {
                DrawTextureRegion(_choiceUi, LegacyRect(x + 80, y, width - 160, 80),
                    new SpriteRegion(0x50, 0, 1, 0x50));
                DrawTextureRegion(_choiceUi, LegacyRect(x + 80, y + height - 80, width - 160, 80),
                    new SpriteRegion(0x50, 0x6E, 1, 0x50));
            }
            if (height > 160)
            {
                DrawTextureRegion(_choiceUi, LegacyRect(x, y + 80, 80, height - 160),
                    new SpriteRegion(0, 0x50, 0x50, 1));
                DrawTextureRegion(_choiceUi, LegacyRect(x + width - 80, y + 80, 80, height - 160),
                    new SpriteRegion(0xDC, 0x50, 0x50, 1));
            }
            if (hovered >= 0 && hovered < optionCount)
                DrawTextureRegion(_choiceUi,
                    LegacyRect(x + 20, y + textInsetY + hovered * 30 - 5, width - 40, 40),
                    ChoiceHighlight);
        }

        var optionStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = Mathf.Max(14, Mathf.RoundToInt(20f * ReferenceHeight / LegacyRenderHeight * scale)),
            normal = { textColor = Color.white },
            padding = new RectOffset(0, 0, 0, 0)
        };
        for (var index = 0; index < options.Count; index++)
            DrawOutlinedLabel(LegacyRect(x + textInsetX + 21, y + textInsetY + index * 30,
                width - textInsetX - 42, 30), options[index], optionStyle, scale);
        GUI.color = Color.white;

        if (!_vmChoiceLogged)
        {
            _vmChoiceLogged = true;
            Debug.Log($"VM_CHOICE_VISIBLE script=BUNKI.BIN options=[{string.Join("|", options)}] " +
                      $"rect={x},{y},{width},{height} hover={hovered}");
        }
    }

    private static void DrawDialoguePanel(Rect rect, Color fill)
    {
        GUI.color = new Color(0.08f, 0.02f, 0.04f, 0.95f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill);
        var whiteBorder = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4);
        GUI.color = new Color(0.92f, 0.92f, 0.92f, 0.98f);
        GUI.DrawTexture(whiteBorder, Texture2D.whiteTexture, ScaleMode.StretchToFill);
        var inner = new Rect(rect.x + 4, rect.y + 4, rect.width - 8, rect.height - 8);
        GUI.color = fill;
        GUI.DrawTexture(inner, Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.color = Color.white;
    }

    private static void DrawMessageBacking(Rect rect, float alpha)
    {
        GUI.color = new Color(0.22f, 0.01f, 0.08f, alpha);
        GUI.DrawTexture(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f),
            Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.color = Color.white;
    }

    private bool IsSrpgObjectiveOverlayVisible()
    {
        var prologue = _session?.Prologue;
        return !_srpgObjectiveOverlayDismissed &&
               string.Equals(prologue?.CompletedPostFieldSceneTrace?.ActiveScriptName,
                   "SC2000.BIN", StringComparison.OrdinalIgnoreCase) &&
               prologue != null && SrpgObjectivePresentationModel.TryCreate(prologue.Vm, out _);
    }

    private void DrawSrpgObjectiveOverlay(float scale, Vector2 origin)
    {
        var vm = _session?.Prologue?.Vm;
        if (vm == null || !IsSrpgObjectiveOverlayVisible() ||
            !SrpgObjectivePresentationModel.TryCreate(vm, out var model))
            return;

        if (!_srpgObjectiveOverlayLogged)
        {
            _srpgObjectiveOverlayLogged = true;
            Debug.Log($"SRPG_OBJECTIVES_VISIBLE title=[{model.StageTitle}] victory=[{string.Join("|", model.VictoryConditions)}] defeat=[{string.Join("|", model.DefeatConditions)}]");
        }

        GUI.color = new Color(0f, 0f, 0f, 0xC0 / 255f);
        GUI.DrawTexture(ScaleRect(new Rect(0, 0, ReferenceWidth, ReferenceHeight), scale, origin),
            Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.color = Color.white;

        var titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(18, Mathf.RoundToInt(32 * scale)),
            normal = { textColor = Color.white }
        };
        var conditionStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = Mathf.Max(14, Mathf.RoundToInt(18 * scale)),
            padding = new RectOffset(0, 0, 0, 0),
            normal = { textColor = Color.white }
        };

        DrawFieldUiRegion(new Rect(427.5f, 85f, 425f, 57.5f), ObjectiveStageTitleFrame, scale, origin);
        DrawFieldUiRegion(new Rect(327.5f, 157.5f, 626.25f, 95f), ObjectiveVictoryFrame, scale, origin);
        DrawFieldUiRegion(new Rect(327.5f, 257.5f, 626.25f, 95f), ObjectiveDefeatFrame, scale, origin);

        GUI.Label(ScaleRect(new Rect(427.5f, 85f, 425f, 57.5f), scale, origin), model.StageTitle, titleStyle);
        for (var index = 0; index < model.VictoryConditions.Count; index++)
            GUI.Label(ScaleRect(new Rect(440f, 170f + index * 25f, 500f, 25f), scale, origin),
                model.VictoryConditions[index], conditionStyle);
        for (var index = 0; index < model.DefeatConditions.Count; index++)
            GUI.Label(ScaleRect(new Rect(440f, 270f + index * 25f, 500f, 25f), scale, origin),
                model.DefeatConditions[index], conditionStyle);

        if (GUI.Button(ScaleRect(new Rect(327.5f, 85f, 626.25f, 267.5f), scale, origin), GUIContent.none, GUIStyle.none))
        {
            _srpgObjectiveOverlayDismissed = true;
            var trace = _session?.Prologue?.VmTrace;
            var mouse = vm.MouseRegionState;
            Debug.Log($"SRPG_OBJECTIVES_DISMISSED active={trace?.ActiveScriptName ?? "none"} " +
                      $"stop={trace?.StopReason.ToString() ?? "none"} opcode=0x{trace?.StopOpcode ?? 0:X} " +
                      $"offset=0x{trace?.StopByteOffset ?? 0:X} resume=0x{trace?.ResumeByteOffset ?? 0:X} " +
                      $"mouse_regions={mouse.Count} mouse_owner={mouse.OwnerScriptName} " +
                      $"tracking={mouse.TrackingPending} active_region={mouse.ActiveRegionIndex}");
        }
        GUI.color = Color.white;
    }

    private void DrawFieldUiRegion(Rect destination, SpriteRegion source, float scale, Vector2 origin)
    {
        if (_fieldUi == null)
        {
            GUI.color = source.Y == 0 ? new Color(0.10f, 0.08f, 0.48f, 0.96f) :
                source.Y == 0x4D ? new Color(0.65f, 0.08f, 0.035f, 0.96f) :
                new Color(0.55f, 0.36f, 0.12f, 0.98f);
            GUI.DrawTexture(ScaleRect(destination, scale, origin), Texture2D.whiteTexture,
                ScaleMode.StretchToFill);
            GUI.color = Color.white;
            return;
        }
        var uv = new Rect(
            source.X / (float)_fieldUi.width,
            (_fieldUi.height - source.Y - source.Height) / (float)_fieldUi.height,
            source.Width / (float)_fieldUi.width,
            source.Height / (float)_fieldUi.height);
        GUI.DrawTextureWithTexCoords(ScaleRect(destination, scale, origin), _fieldUi, uv, true);
    }

    private static void DrawTextureRegion(Texture2D texture, Rect destination, SpriteRegion source)
    {
        var uv = new Rect(
            source.X / (float)texture.width,
            (texture.height - source.Y - source.Height) / (float)texture.height,
            source.Width / (float)texture.width,
            source.Height / (float)texture.height);
        GUI.DrawTextureWithTexCoords(destination, texture, uv, true);
    }

    private void ResetSrpgObjectiveOverlay()
    {
        _srpgObjectiveOverlayDismissed = false;
        _srpgObjectiveOverlayLogged = false;
    }

    private static void DrawOutlinedLabel(Rect rect, string text, GUIStyle style, float scale)
    {
        var foreground = style.normal.textColor;
        style.normal.textColor = new Color(0.42f, 0.02f, 0.08f, 1f);
        var offset = Mathf.Max(1f, Mathf.Round(1.25f * scale));
        GUI.Label(new Rect(rect.x - offset, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x + offset, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y - offset, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y + offset, rect.width, rect.height), text, style);
        style.normal.textColor = foreground;
        GUI.Label(rect, text, style);
    }

    private static string FormatGameSettingSelection(int selected) => selected switch
    {
        0 => "Begin Game",
        1 => "Back",
        2 => "Default",
        < 0 => "none",
        _ => $"control {selected}"
    };

    private GameSession CreateSession(IReadOnlyVfs vfs)
    {
        var session = new GameSession(vfs);
        if (HasArgument("--title-test"))
            session.FrameLimit = 60;
        else
        {
            session.InstructionLimitPerFrame = 500;
            session.InteractiveMessageWaits = true;
        }
        return session;
    }

    private void SaveWorkspaceCheckpoint()
    {
        if (_session?.Prologue == null || _vfs == null)
        {
            _saveStatus = "Save unavailable: start game first";
            return;
        }
        try
        {
            var saved = WorkspaceSaveService.SaveQuick(_session, _vfs);
            _saveStatus = $"Saved message {saved.MessageCount} — {WorkspaceSaveService.QuickSaveFileName}";
            Debug.Log($"WORKSPACE_SAVE_OK path={saved.Path} inputs={saved.InputCount} message={saved.MessageCount} text=[{saved.MessageText}]");
        }
        catch (Exception exception)
        {
            _saveStatus = $"Save failed: {exception.Message}";
            Debug.LogError($"WORKSPACE_SAVE_FAILED {exception}");
        }
    }

    private void LoadWorkspaceCheckpoint()
        => StartCoroutine(LoadWorkspaceCheckpointWithMovies());

    private void TrackMovieRetirement(Sys4PreparedBattleMovieRuntime movies)
        => _movieRetirements.Add(movies.RetireAsync());

    private IEnumerator LoadWorkspaceCheckpointWithMovies()
    {
        if (_vfs == null)
        {
            _saveStatus = "Load unavailable: game data missing";
            yield break;
        }
        if (!WorkspaceSaveService.QuickSaveExists)
        {
            _saveStatus = $"No workspace save: Saves/{WorkspaceSaveService.QuickSaveFileName}";
            Debug.Log("WORKSPACE_LOAD_MISSING");
            yield break;
        }
        _workspaceLoadInProgress=true;
        GameSession? candidate=null;WorkspaceSaveInfo? loaded=null;
        Sys4PreparedBattleMovieRuntime? movies=null;Task? preparation=null;Exception? failure=null;
        try
        {
            candidate = CreateSession(_vfs);
            loaded = WorkspaceSaveService.LoadQuick(candidate, _vfs);
            movies=new Sys4PreparedBattleMovieRuntime(candidate.Prologue!.Vm,_vfs,
                Path.Combine(Application.streamingAssetsPath,"MovieRuntime","movie_graph_probe.exe"));
            candidate.AttachMovieRuntime(movies);
            preparation=Task.WhenAll(movies.PrepareCurrentUnitsAsync(),candidate.PrepareBattleAssetsAsync());
            _saveStatus="Loading game";
        }
        catch(Exception exception){failure=exception;}
        while(failure==null&&preparation!=null&&!preparation.IsCompleted)yield return null;
        if(failure==null&&_audioPresenter!=null)
        {
            yield return _audioPresenter.PrepareCurrentBattle(candidate!);
            if(_audioPresenter.LastPreparationError!=null)
                failure=new InvalidOperationException(_audioPresenter.LastPreparationError);
        }
        try
        {
            if(failure!=null)throw failure;
            preparation!.GetAwaiter().GetResult(); // Completed task only; no display wait.
            Sys4RenderPreview.PrepareImages(_vfs,candidate!.CurrentBattleImageSources());
            Sys4RenderPreview.PrepareBattleGlyphs(_vfs,candidate.Prologue!.Vm);
            Sys4RenderPreview.PrepareFieldReplayStorage(_vfs,candidate.Prologue.Vm,LegacyRenderWidth,LegacyRenderHeight);
            if(_battleMovies!=null)TrackMovieRetirement(_battleMovies);
            _battleMovies=movies;
            _audioPresenter?.StopAll();
            ClearVmRenderPreview();
            _session = candidate!;
            ResetSrpgObjectiveOverlay();
            _audioPresenter?.Synchronize(candidate!.Prologue?.Vm, candidate.RegisteredSceneSafety);
            _vmTerminalLogged = false;
            _loggedMessagePendingCount = candidate.Prologue?.Vm.TextState.MessageAcknowledgementPendingCount ?? 0;
            _loggedMessageAcknowledgementCount = candidate.Prologue?.Vm.TextState.MessageAcknowledgementCount ?? 0;
            ShowVmRenderPreview();
            _saveStatus = $"Loaded message {loaded!.MessageCount} — click continues";
            Debug.Log($"WORKSPACE_LOAD_OK path={loaded.Path} inputs={loaded.InputCount} message={loaded.MessageCount} text=[{loaded.MessageText}]");
        }
        catch (Exception exception)
        {
            _saveStatus = $"Load failed: {exception.Message}";
            Debug.LogError($"WORKSPACE_LOAD_FAILED {exception}");
            if(movies!=null)TrackMovieRetirement(movies);
        }
        _workspaceLoadInProgress=false;
    }

    private IEnumerator RunWorkspaceLoadProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath))
        {
            Debug.LogError("WORKSPACE_LOAD_PROBE requires --test-result.");
            Application.Quit(1);
            yield break;
        }
        try
        {
            if (_vfs == null)
                throw new InvalidOperationException(_loadError ?? "Game data unavailable.");
            var candidate = CreateSession(_vfs);
            var loaded = WorkspaceSaveService.LoadQuick(candidate, _vfs);
            var roundTripPath = Path.Combine(WorkspaceSaveService.SaveDirectory,
                $"LOADPROBE-{Guid.NewGuid():N}.KPS");
            try
            {
                WorkspaceSaveService.Save(candidate, _vfs, roundTripPath);
                var reloaded = CreateSession(_vfs);
                WorkspaceSaveService.Load(reloaded, _vfs, roundTripPath);
            }
            finally
            {
                if (File.Exists(roundTripPath))
                    File.Delete(roundTripPath);
            }
            var backup = CreateSession(_vfs);
            var backupInfo = WorkspaceSaveService.Load(backup, _vfs,
                WorkspaceSaveService.QuickSavePath + ".bak");
            File.WriteAllLines(resultPath, new[]
            {
                "PASS", $"inputs={loaded.InputCount}", $"acknowledged={loaded.MessageCount}",
                $"script={candidate.Prologue?.VmTrace.ActiveScriptName}",
                $"opcode=0x{candidate.Prologue?.VmTrace.StopOpcode:X}",
                $"offset=0x{candidate.Prologue?.VmTrace.StopByteOffset:X}",
                "v3_roundtrip=PASS", $"backup_inputs={backupInfo.InputCount}"
            });
            Debug.Log("WORKSPACE_LOAD_PROBE_PASS");
            Application.Quit(0);
        }
        catch (Exception exception)
        {
            File.WriteAllLines(resultPath, new[] { "FAIL", exception.ToString() });
            Debug.LogError($"WORKSPACE_LOAD_PROBE_FAIL {exception}");
            Application.Quit(1);
        }
    }

    private IEnumerator RunWorkspacePerformanceProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath))
        {
            Application.Quit(1);
            yield break;
        }
        try
        {
            if (_vfs == null)
                throw new InvalidOperationException(_loadError ?? "Game data unavailable.");
            var candidate = CreateSession(_vfs);
            var loadWatch = System.Diagnostics.Stopwatch.StartNew();
            WorkspaceSaveService.LoadQuick(candidate, _vfs);
            loadWatch.Stop();
            var vm = candidate.Prologue!.Vm;
            var preview = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
            var baselineImageHash = Sha256(preview.Texture.EncodeToPNG());
            Destroy(preview.Texture);
            var repeatedComposeWatch = new System.Diagnostics.Stopwatch();
            var repeatedImageHashMatches = true;
            var fieldComposeMs = 0.0;
            var layerComposeMs = 0.0;
            var otherComposeMs = 0.0;
            var committedComposeMs = 0.0;
            var uploadComposeMs = 0.0;
            var beforeFieldMs = 0.0;
            var afterLayersMs = 0.0;
            var generalDecodeMs = 0.0;
            var textTextureMs = 0.0;
            var identityBlits = 0;
            var affineBlits = 0;
            Sys4RenderPreview.CollectTimings = true;
            for (var repeat = 0; repeat < 10; repeat++)
            {
                repeatedComposeWatch.Start();
                preview = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
                repeatedComposeWatch.Stop();
                fieldComposeMs += Sys4RenderPreview.LastFieldMilliseconds;
                layerComposeMs += Sys4RenderPreview.LastLayerMilliseconds;
                otherComposeMs += Sys4RenderPreview.LastTotalMilliseconds -
                                  Sys4RenderPreview.LastFieldMilliseconds -
                                  Sys4RenderPreview.LastLayerMilliseconds;
                committedComposeMs += Sys4RenderPreview.LastCommittedMilliseconds;
                uploadComposeMs += Sys4RenderPreview.LastUploadMilliseconds;
                beforeFieldMs += Sys4RenderPreview.LastBeforeFieldMilliseconds;
                afterLayersMs += Sys4RenderPreview.LastAfterLayersMilliseconds;
                generalDecodeMs += Sys4RenderPreview.LastGeneralDecodeMilliseconds;
                textTextureMs += Sys4RenderPreview.LastTextTextureMilliseconds;
                identityBlits = Sys4RenderPreview.LastIdentityBlits;
                affineBlits = Sys4RenderPreview.LastAffineBlits;
                repeatedImageHashMatches &= Sha256(preview.Texture.EncodeToPNG()) == baselineImageHash;
                Destroy(preview.Texture);
            }
            Sys4RenderPreview.CollectTimings = false;
            var tickTicks = 0L;
            var composeTicks = 0L;
            var changedFrames = 0;
            var revision = vm.RenderState.Revision;
            var entities = vm.SceneEntityState.DirtyMarkCount;
            const int sampleFrames = 120;
            var stopwatch = new System.Diagnostics.Stopwatch();
            for (var frame = 0; frame < sampleFrames; frame++)
            {
                var input = new Sys4InputSnapshot(true, false, false, false,
                    350 + frame * 3 % 400, 150 + frame * 2 % 200);
                stopwatch.Restart();
                var tick = candidate.Tick(input);
                stopwatch.Stop();
                tickTicks += stopwatch.ElapsedTicks;
                if (tick.Status == GameTickStatus.Terminal)
                    throw new InvalidOperationException($"Performance probe stopped at frame {frame}: {tick.Reason}");
                if (vm.RenderState.Revision != revision || vm.SceneEntityState.DirtyMarkCount != entities)
                {
                    stopwatch.Restart();
                    preview = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                        LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
                    stopwatch.Stop();
                    composeTicks += stopwatch.ElapsedTicks;
                    Destroy(preview.Texture);
                    changedFrames++;
                    revision = vm.RenderState.Revision;
                    entities = vm.SceneEntityState.DirtyMarkCount;
                }
            }
            var frequency = System.Diagnostics.Stopwatch.Frequency;
            File.WriteAllLines(resultPath, new[]
            {
                "PASS", $"load_ms={loadWatch.Elapsed.TotalMilliseconds:0.###}",
                $"frames={sampleFrames}", $"render_changed_frames={changedFrames}",
                $"tick_total_ms={tickTicks * 1000.0 / frequency:0.###}",
                $"compose_total_ms={composeTicks * 1000.0 / frequency:0.###}",
                $"gc_bytes={GC.GetTotalMemory(false)}",
                $"field_draw_ops={vm.FieldRenderState.DrawOperations.Count}",
                $"layers={vm.RenderState.Layers.Count}",
                $"render_targets={vm.RenderState.RenderTargetSnapshots.Count}",
                $"initial_image_sha256={baselineImageHash}",
                $"repeat_compose_10_ms={repeatedComposeWatch.Elapsed.TotalMilliseconds:0.###}",
                $"repeat_field_10_ms={fieldComposeMs:0.###}",
                $"repeat_layers_10_ms={layerComposeMs:0.###}",
                $"repeat_other_10_ms={otherComposeMs:0.###}",
                $"repeat_committed_10_ms={committedComposeMs:0.###}",
                $"repeat_upload_10_ms={uploadComposeMs:0.###}",
                $"repeat_before_field_10_ms={beforeFieldMs:0.###}",
                $"repeat_after_layers_10_ms={afterLayersMs:0.###}",
                $"repeat_general_decode_10_ms={generalDecodeMs:0.###}",
                $"repeat_text_texture_10_ms={textTextureMs:0.###}",
                $"general_textures={vm.RenderState.TextureCount}",
                $"field_textures={vm.FieldRenderState.Textures.Count}",
                $"identity_blits={identityBlits}", $"affine_blits={affineBlits}",
                $"repeat_image_match={repeatedImageHashMatches}",
                $"script={candidate.Prologue.VmTrace.ActiveScriptName}",
                $"offset=0x{candidate.Prologue.VmTrace.StopByteOffset:X}"
            });
            Application.Quit(0);
        }
        catch (Exception exception)
        {
            File.WriteAllLines(resultPath, new[] { "FAIL", exception.ToString() });
            Application.Quit(1);
        }
    }

    private static int DrainFieldScriptBurst(GameSession session, Sys4InputSnapshot input,
        bool fieldOwnedAtTickStart,
        ref GameTickResult result)
    {
        var neutral = new Sys4InputSnapshot(input.IsAvailable, false, false, input.SwapMouseButtons,
            input.CursorX, input.CursorY);
        return ImmediatePresentationWork.Drain(session, neutral, fieldOwnedAtTickStart, ref result);
    }

    private static int AdvanceFieldHostMilliseconds(GameSession session, Sys4InputSnapshot input,
        int remainingMilliseconds, ref GameTickResult result)
    {
        var neutral = new Sys4InputSnapshot(input.IsAvailable, false, false, input.SwapMouseButtons,
            input.CursorX, input.CursorY);
        var extraTicks = 0;
        while (remainingMilliseconds-- > 0 && result.Status != GameTickStatus.Terminal &&
               !IsFieldPresentationBoundary(result.Trace.ActiveScriptName))
        {
            result = session.Tick(neutral);
            extraTicks++;
            extraTicks += DrainFieldScriptBurst(session, neutral, true, ref result);
        }
        return extraTicks;
    }

    private static bool IsFieldPresentationBoundary(string scriptName) =>
        scriptName is "SELACT.BIN" or "AIM.BIN" or "BUNKI.BIN" ||
        (scriptName.Length>2 && char.IsDigit(scriptName[2]) &&
         scriptName.StartsWith("SC", StringComparison.OrdinalIgnoreCase) &&
         scriptName.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase));

    [System.Runtime.InteropServices.DllImport("kernel32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr LoadLibraryExW(string path,IntPtr file,uint flags);

    private Sys4PreparedMovieFrames? _movieProbePrepared;
    private int _movieProbePreparationFrames;
    private IEnumerator RunCombatRetainedPreparationProbe()
    {
        var resultPath=ArgumentValue("--test-result");
        Task<Sys4PreparedMovieFrames>? preparation=null;
        Exception? failure=null;
        using var cancellation=new System.Threading.CancellationTokenSource();
        try
        {
            if(string.IsNullOrWhiteSpace(resultPath) || _vfs==null ||
                !int.TryParse(ArgumentValue("--movie-probe-resource"),out var resource) ||
                !int.TryParse(ArgumentValue("--movie-probe-surface"),out var surface) ||
                !int.TryParse(ArgumentValue("--movie-probe-canonical-width"),out var width) ||
                !int.TryParse(ArgumentValue("--movie-probe-canonical-height"),out var height))
                throw new InvalidOperationException("Retained probe requires authentic source/surface dimensions.");
            var native=ArgumentValue("--movie-probe-native");
            if(string.IsNullOrWhiteSpace(native) || LoadLibraryExW(Path.Combine(Path.GetFullPath(native),"age_movie_ffmpeg.dll"),IntPtr.Zero,0x1100)==IntPtr.Zero)
                throw new InvalidOperationException("Retained decoder library unavailable.");
            var entry=_vfs.ResolveNumeric(resource);
            var sourceIdentity=$"{entry.SourceKind}|{entry.LogicalId}|{entry.Offset}|{entry.Length}";
            // Generation 1 belongs to this newly allocated research target, not
            // an inferred native save field or production texture generation.
            var key=new Sys4PreparedMovieFrames.Identity(sourceIdentity,ArgumentValue("--movie-probe-sha256"),resource,surface,1,width,height);
            // Explicit bounded research budgets, not authored movie limits.
            preparation=Sys4PreparedMovieFrames.PrepareAsync(key,entry.ReadAllBytes(),cancellation.Token,32,16L*1024*1024);
        }
        catch(Exception exception){failure=exception;}
        var deadline=Time.realtimeSinceStartup+10f;
        while(failure==null && !preparation!.IsCompleted && Time.realtimeSinceStartup<deadline)
        {++_movieProbePreparationFrames;yield return null;}
        if(failure==null)
        {
            try
            {
                if(!preparation!.IsCompleted){cancellation.Cancel();throw new InvalidOperationException("Retained preparation timeout.");}
                _movieProbePrepared=preparation.GetAwaiter().GetResult();
            }
            catch(Exception exception){failure=exception;}
        }
        if(failure!=null)
        {
            if(!string.IsNullOrWhiteSpace(resultPath))File.WriteAllLines(resultPath,new[]{"FAIL",failure.ToString()});
            Application.Quit(1);yield break;
        }
        yield return RunCombatMovieDecoderProbe();
    }

    private IEnumerator RunCombatNativeMovieBridgeProbe()
    {
        if(HasArgument("--movie-probe-audio-controls")){yield return RunCombatMovieAudioWorkerProbe();yield break;}
        if(HasArgument("--movie-probe-controls")){yield return RunCombatNativeMovieControlsProbe();yield break;}
        var result=ArgumentValue("--test-result");
        if(string.IsNullOrWhiteSpace(result)){Application.Quit(1);yield break;}
        Exception? error=null;Sys4NativeMovieBridgeProbe? bridge=null;
        var canonicalSurface=HasArgument("--movie-probe-canonical-surface");
        Sys4RenderState? canonicalState=null;Sys4MovieSurfaceBinding? binding=null;
        Sys4MovieRecord? movieOwner=null;long movieSourceEpoch=0;
        Sys4PreparedMovieLifecycle? movieLifecycle=null;
        Sys4PreparedMovieQueries? movieQueries=null;bool eofQuerySubmitted=false;
        Sys4PreparedMovieEntry? movieEntry=null;int? preparedEntryDuration=null;
        Sys4PreparedMovieFrames.Identity? key=null;
        Task<Sys4NativeMovieBridgeProbe>? preparation=null;
        Texture2D? upload=null,captured=null;RenderTexture? target=null;
        var previous=RenderTexture.active;
        var lines=new List<string>{"PASS","scope=live-x86-research-bridge:owned-target:muted:not-canonical-bank:not-VM-entry"};
        using var cancellation=new System.Threading.CancellationTokenSource();
        var pixels=Array.Empty<byte>();var flipped=Array.Empty<byte>();int width=0,height=0;
        try
        {
            if(_vfs==null||!int.TryParse(ArgumentValue("--movie-probe-resource"),out var resource)||
                !int.TryParse(ArgumentValue("--movie-probe-surface"),out var surface)||
                !int.TryParse(ArgumentValue("--movie-probe-canonical-width"),out width)||
                !int.TryParse(ArgumentValue("--movie-probe-canonical-height"),out height))throw new InvalidOperationException("Bridge fixture arguments missing.");
            var entry=_vfs.ResolveNumeric(resource);var bytes=entry.ReadAllBytes();
            using var hash=SHA256.Create();
            var digest=BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-",string.Empty);
            if(digest!=ArgumentValue("--movie-probe-sha256"))throw new InvalidOperationException("Bridge source fixture differs.");
            var executable=ArgumentValue("--movie-probe-bridge-executable");
            if(BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(executable))).Replace("-",string.Empty)!=ArgumentValue("--movie-probe-bridge-sha256"))throw new InvalidOperationException("Bridge executable identity differs.");
            // Generation one belongs only to this isolated research target.
            key=new Sys4PreparedMovieFrames.Identity($"{entry.SourceKind}|{entry.LogicalId}|{entry.Offset}|{entry.Length}",digest,resource,surface,1,width,height);
            if(canonicalSurface)
            {
                canonicalState=new Sys4RenderState();canonicalState.CreateTexture(surface,width,height,0);
                binding=canonicalState.BindMoviePixelSource(surface,key.SourceIdentity,digest,resource);key=binding.Key;
                movieOwner=canonicalState.MovieState.BindPreparedMovie(surface,resource,true);movieSourceEpoch=movieOwner.SourceEpoch;
                // Isolated identity-layout test, layer ID derived from surface;
                // not a claim about BTL's authored layer transform.
                canonicalState.Draw(surface,surface,0,0,width,height,0,0);
                lines.Add("canonical_surface=actual-render-state:isolated-identity-layer:dynamic-invalidation");
            }
            preparation=Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,cancellation.Token,canonicalState!=null);
            pixels=new byte[checked(width*height*4)];flipped=new byte[pixels.Length];
            upload=new Texture2D(width,height,TextureFormat.RGBA32,false);captured=new Texture2D(width,height,TextureFormat.RGBA32,false);
            target=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32);
            upload.LoadRawTextureData(flipped);upload.Apply(false,false);Graphics.Blit(upload,target);
            RenderTexture.active=target;captured.ReadPixels(new Rect(0,0,width,height),0,0,false);captured.Apply(false,false);
        }catch(Exception exception){error=exception;}
        var preparationFrames=0;
        if(preparation!=null)
        {
            while(!preparation.IsCompleted){preparationFrames++;yield return null;}
            try{bridge=preparation.GetAwaiter().GetResult();}catch(Exception exception){error=exception;}
        }
        if(error==null&&bridge!=null&&canonicalState!=null&&movieOwner!=null&&binding!=null&&key!=null)
        {
            try
            {
                var readyBridge=bridge;var readyKey=key;
                movieLifecycle=new Sys4PreparedMovieLifecycle(canonicalState,movieOwner,binding,
                    ()=>readyBridge.StartCompletedAsync(readyKey,2),()=>readyBridge.RetireAsync());
                // Synthetic flag2 lifetime proof uses the already recovered
                // retained-picture branch; authored first battle flags are 0.
                async Task<Sys4PreparedMovieQueries.Position> QueryPosition()
                {
                    var reply=await readyBridge.ControlAsync(readyKey,0).ConfigureAwait(false);
                    return new Sys4PreparedMovieQueries.Position(reply.Current,reply.Stop);
                }
                movieQueries=new Sys4PreparedMovieQueries(canonicalState.MovieState,movieOwner,movieLifecycle,
                    ()=>readyBridge.PlaybackPass,QueryPosition);
                movieEntry=new Sys4PreparedMovieEntry(movieLifecycle,movieQueries);
            }catch(Exception exception){error=exception;}
        }
        string Digest(byte[] data){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(data)).Replace("-",string.Empty);}
        double Publish()
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();var stride=width*4;
            for(var row=0;row<height;row++)Buffer.BlockCopy(pixels,row*stride,flipped,(height-row-1)*stride,stride);
            if(canonicalState!=null&&binding!=null&&key!=null)
            {
                if(movieOwner==null||!canonicalState.MovieState.IsCurrentSource(movieOwner,movieSourceEpoch))throw new InvalidOperationException("Canonical native movie source is stale.");
                if(movieLifecycle==null||!movieLifecycle.Publish(key,pixels))throw new InvalidOperationException("Canonical native publisher is stale.");
                var composed=Sys4RenderPreview.Compose(_vfs!,canonicalState,width,height);
                try{Graphics.Blit(composed.Texture,target);}finally{Destroy(composed.Texture);}
            }
            else {upload!.LoadRawTextureData(flipped);upload.Apply(false,false);Graphics.Blit(upload,target);}
            RenderTexture.active=target;captured!.ReadPixels(new Rect(0,0,width,height),0,0,false);captured.Apply(false,false);
            var elapsed=watch.Elapsed.TotalMilliseconds;
            var bottom=captured.GetRawTextureData<byte>().ToArray();var top=new byte[bottom.Length];
            for(var row=0;row<height;row++)Buffer.BlockCopy(bottom,row*stride,top,(height-row-1)*stride,stride);
            if(Digest(top)!=Digest(pixels))throw new InvalidOperationException("Live native GPU pixels differ.");
            return elapsed;
        }
        long last=-1;var changed=new HashSet<string>();
        if(error==null&&canonicalState!=null&&binding!=null&&key!=null&&bridge!=null)
        {
            try
            {
                // Native pixels and compositor initialization belong to
                // preparation, before the measured activation/display frame.
                var warm=System.Diagnostics.Stopwatch.StartNew();
                if(!bridge.CopyPreroll(key,pixels,out _))throw new InvalidOperationException("Canonical preroll preparation missing.");
                Publish();lines.Add($"canonical_compositor_preparation_ms={warm.Elapsed.TotalMilliseconds:0.###}:outside_activation");
                if(movieEntry==null||!movieEntry.PublishReadyFrame(key,pixels)||!movieEntry.Begin(2,0))
                    throw new InvalidOperationException("Canonical prepared entry rejected.");
            }catch(Exception exception){error=exception;}
        }
        var entryPreparationFrames=0;
        var entryPreparationWatch=System.Diagnostics.Stopwatch.StartNew();
        while(error==null&&movieEntry!=null&&movieEntry.State==Sys4PreparedMovieEntry.Phase.QueryPending)
        {
            try
            {
                if(!movieEntry.TryCommitDuration(value=>preparedEntryDuration=value)&&
                    movieEntry.State!=Sys4PreparedMovieEntry.Phase.QueryPending)
                    throw new InvalidOperationException("Canonical entry duration invalidated.");
            }catch(Exception exception){error=exception;}
            if(error==null&&movieEntry.State==Sys4PreparedMovieEntry.Phase.QueryPending)
            {entryPreparationFrames++;yield return null;}
        }
        if(movieEntry!=null&&error==null)
            lines.Add($"entry_duration_ms={preparedEntryDuration}:writes{movieEntry.DurationWriteCount}:preparation_poll_yields{entryPreparationFrames}:preparation_ms{entryPreparationWatch.Elapsed.TotalMilliseconds:0.###}:outside_activation:not-VM-destination");
        if(error==null&&bridge!=null&&key!=null)
        {
            try
            {
                var begin=System.Diagnostics.Stopwatch.StartNew();
                if(!bridge.CopyPreroll(key,pixels,out var ticks))throw new InvalidOperationException("Live preroll missing.");
                var copyMs=begin.Elapsed.TotalMilliseconds;var publishMs=Publish();
                var firstHash=Digest(pixels);
                changed.Add(firstHash);lines.Add($"first=preroll:100ns{ticks}:rgba_sha256{firstHash}:copy_ms{copyMs:0.###}:upload_readback_ms{publishMs:0.###}:gpu_exact");
                if(firstHash!=ArgumentValue("--movie-probe-first-frame-sha256")||copyMs+publishMs>=16)throw new InvalidOperationException($"Live first picture identity/readiness differs: copy {copyMs:0.###} ms, composition/readback {publishMs:0.###} ms.");
                var png=captured!.EncodeToPNG();File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(result)!,"native-first.png"),png);lines.Add("png_sha256="+Digest(png));
                var stale=new Sys4PreparedMovieFrames.Identity(key.SourceIdentity,key.PayloadSha256,key.ResourceId,key.SurfaceId,key.SurfaceGeneration+1,width,height);
                var rejected=false;try{bridge.CopyPreroll(stale,pixels,out _);}catch(InvalidOperationException){rejected=true;}
                if(!rejected)throw new InvalidOperationException("Stale native publication accepted.");
                begin.Restart();
                if(movieEntry!=null){if(!movieEntry.AdvanceStart(0,true))throw new InvalidOperationException("Canonical pending start rejected.");}
                else bridge.Start(key);
                if(movieLifecycle!=null&&movieLifecycle.Starting&&
                    (movieOwner!.IsPlaying||canonicalState!.QuerySurfaceMovieStatus(key.SurfaceId)!=0||movieLifecycle.RetainedFlags.HasValue))
                    throw new InvalidOperationException("Run submission published native playing/status/flags.");
                lines.Add($"start_submit_ms={begin.Elapsed.TotalMilliseconds:0.###}:stale_generation=rejected:preparation_display_frames={preparationFrames}");
                if(movieLifecycle!=null)lines.Add($"run_submission=acknowledgment_pending{movieLifecycle.Starting}:playing{movieOwner!.IsPlaying}:retained{movieLifecycle.RetainedFlags}");
            }catch(Exception exception){error=exception;}
        }
        var playback=System.Diagnostics.Stopwatch.StartNew();bool complete=false;
        while(error==null&&bridge!=null&&key!=null&&playback.ElapsedMilliseconds<5000)
        {
            try
            {
                if(movieEntry!=null&&movieEntry.CompleteStart())
                {
                    if(!movieOwner!.IsPlaying||canonicalState!.QuerySurfaceMovieStatus(key.SurfaceId)!=1||movieLifecycle.RetainedFlags!=2)
                        throw new InvalidOperationException("Completed Run did not publish native state.");
                    lines.Add($"run_acknowledgment=completed:hresult{movieLifecycle.CompletedRunHresult}:elapsed_ms{playback.Elapsed.TotalMilliseconds:0.###}:host_committed");
                }
                if(bridge.CopyLatest(key,pixels,out var sequence,out var ticks)&&sequence!=last)
                {
                    var elapsed=Publish();var digest=Digest(pixels);changed.Add(digest);last=sequence;
                    lines.Add($"callback={sequence}:start100ns={ticks}:rgba_sha256={digest}:readback_ms={elapsed:0.###}:gpu_exact");
                }
                var state=bridge.Snapshot();
                if(state.Phase==4)
                {
                    if(state.ClockQueries<=0||state.Current<state.Stop||state.Stop!=0.9970056||changed.Count<2)throw new InvalidOperationException("Live native EOF/pictures incomplete.");
                    if(movieQueries!=null&&movieLifecycle!=null)
                    {
                        if(!movieLifecycle.Starting&&!eofQuerySubmitted){if(!movieQueries.Submit())throw new InvalidOperationException("Fresh EOF query rejected.");eofQuerySubmitted=true;}
                        if(movieQueries.TryConsume(out var position,out var currentMs,out var stopMs))
                        {
                            if(!movieLifecycle.ObserveNonloopPosition(position.CurrentSeconds,position.StopSeconds))throw new InvalidOperationException("Fresh canonical EOF coordination rejected.");
                            lines.Add($"native_eof=fresh-completed-query:current{position.CurrentSeconds:R}:stop{position.StopSeconds:R}:current_ms{currentMs}:stop_ms{stopMs}:host_consumed");complete=true;
                        }
                    }
                    else{lines.Add($"native_eof=current{state.Current:R}:stop{state.Stop:R}:queries{state.ClockQueries}:callbacks{state.Callbacks}");complete=true;}
                }
            }catch(Exception exception){error=exception;}
            if(complete||error!=null)break;yield return null;
        }
        if(error==null&&!complete)error=new TimeoutException("Live native playback timed out.");
        if(error==null&&canonicalState!=null&&binding!=null&&key!=null)
        {
            try
            {
                var finalPixels=(byte[])pixels.Clone();
                var movies=canonicalState.MovieState;
                if(movieOwner==null||!movieOwner.IsRetired||movies.TryGet(key.SurfaceId,out _)||movieLifecycle==null||movieLifecycle.IsCurrent||movieLifecycle.Publish(key,pixels))throw new InvalidOperationException("Canonical EOF owner/publication survived.");
                var oldEpoch=movieSourceEpoch;var creates=canonicalState.TextureCreateCount;
                var reused=movies.BindPreparedMovie(key.SurfaceId,key.ResourceId,true);
                if(ReferenceEquals(movieOwner,reused)||reused.SourceEpoch<=oldEpoch||movies.BeginBackendPlayback(movieOwner,oldEpoch)||movies.StopBackendPlayback(movieOwner,oldEpoch)||reused.IsPlaying||canonicalState.TextureCreateCount!=creates)throw new InvalidOperationException("Canonical post-EOF owner/source differs.");
                lines.Add("movie_owner=eof_deleted:new_prepared_owner:old_callbacks_rejected:surface_allocation_unchanged");
                // Separate scratch target freezes the currently rendered movie
                // inputs, like existing native present/backbuffer snapshots.
                var snapshotId=checked(key.SurfaceId+1);
                canonicalState.CreateTexture(snapshotId,width,height,0);canonicalState.BindRenderTarget(snapshotId);canonicalState.Present();
                if(canonicalState.IsMoviePixelBindingCurrent(binding)||canonicalState.PublishMoviePixels(binding,key,pixels))throw new InvalidOperationException("Canonical retained retirement failed.");
                var retained=Sys4RenderPreview.Compose(_vfs!,canonicalState,width,height);
                try
                {
                    var bottom=retained.Texture.GetRawTextureData<byte>().ToArray();var top=new byte[bottom.Length];
                    for(var y=0;y<height;y++)Buffer.BlockCopy(bottom,y*width*4,top,(height-1-y)*width*4,width*4);
                    if(Digest(top)!=Digest(finalPixels))throw new InvalidOperationException("Canonical retained composition changed pixels.");
                }finally{Destroy(retained.Texture);}
                var clear=canonicalState.BindMoviePixelSource(binding.Key.SurfaceId,key.SourceIdentity,key.PayloadSha256,key.ResourceId);
                canonicalState.RetireMoviePixels(clear,0);
                if(!canonicalState.TryGetTexture(key.SurfaceId,out var record)||record.SolidArgb!=0)throw new InvalidOperationException("Canonical clear/delete contract differs.");
                var white=new Color32[width*height];Array.Fill(white,new Color32(255,255,255,255));
                var cleared=Sys4RenderPreview.Compose(_vfs!,canonicalState,width,height,inheritedBackbuffer:white);
                try{if(cleared.Texture.GetPixels32().Any(color=>color.r!=255||color.g!=255||color.b!=255||color.a!=255))throw new InvalidOperationException("Transparent clear did not reveal isolated test underlay.");}finally{Destroy(cleared.Texture);}
                canonicalState.InvalidateLayers(key.SurfaceId,1);canonicalState.Draw(snapshotId,snapshotId,0,0,width,height,0,0);
                var frozen=Sys4RenderPreview.Compose(_vfs!,canonicalState,width,height);
                try
                {
                    var bottom=frozen.Texture.GetRawTextureData<byte>().ToArray();var top=new byte[bottom.Length];
                    for(var y=0;y<height;y++)Buffer.BlockCopy(bottom,y*width*4,top,(height-1-y)*width*4,width*4);
                    if(Digest(top)!=Digest(finalPixels))throw new InvalidOperationException("Canonical snapshot lost frozen movie pixels after clear.");
                }finally{Destroy(frozen.Texture);}
                lines.Add("canonical_retirement=retain_exact:transparent_clear:allocation_retained:stale_publish_rejected:snapshot_immutable");
            }catch(Exception exception){error=exception;}
        }
        if(bridge!=null)
        {
            Task? retirement=null;
            try{retirement=movieLifecycle!=null?movieLifecycle.Retire(2):bridge.RetireAsync();if(key!=null&&bridge.CopyPreroll(key,pixels,out _))throw new InvalidOperationException("Retiring owner published.");}catch(Exception exception){error=exception;}
            if(retirement!=null)
            {
                while(!retirement.IsCompleted)yield return null;
                try{retirement.GetAwaiter().GetResult();lines.Add("retirement=joined:publication=disabled:run_calls="+bridge.Snapshot().RunCalls);}catch(Exception exception){error=exception;}
            }
        }
        RenderTexture.active=previous;if(target!=null)RenderTexture.ReleaseTemporary(target);if(upload!=null)Destroy(upload);if(captured!=null)Destroy(captured);
        lines.Add("capture_provenance=owned-RenderTexture:Graphics.Blit:ReadPixels:live-x86-pipe");
        if(error!=null){lines[0]="FAIL";lines.Add(error.ToString());}
        File.WriteAllLines(result,lines);Application.Quit(error==null?0:1);
    }

    private IEnumerator RunCombatNativeMovieControlsProbe()
    {
        var result=ArgumentValue("--test-result");if(string.IsNullOrWhiteSpace(result)){Application.Quit(1);yield break;}
        var lines=new List<string>{"PASS","scope=KMB2:isolated-canonical:prepared-reposition:cached-zero-restart:muted:not-VM"};
        Exception? error=null;Sys4NativeMovieBridgeProbe? bridge=null;Task<Sys4NativeMovieBridgeProbe>? preparation=null;
        Sys4RenderState? renderer=null;Sys4MovieSurfaceBinding? binding=null;Sys4MovieRecord? owner=null;
        Sys4PreparedMovieFrames.Identity? key=null;byte[] pixels=Array.Empty<byte>(),initial=Array.Empty<byte>();
        Texture2D? captured=null;RenderTexture? target=null;var previous=RenderTexture.active;long epoch=0;int width=0,height=0;
        string Digest(byte[] data){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(data)).Replace("-",string.Empty);}
        try
        {
            if(_vfs==null)throw new InvalidOperationException("Control probe VFS absent.");
            var resource=int.Parse(ArgumentValue("--movie-probe-resource"));var surface=int.Parse(ArgumentValue("--movie-probe-surface"));
            width=int.Parse(ArgumentValue("--movie-probe-canonical-width"));height=int.Parse(ArgumentValue("--movie-probe-canonical-height"));
            var source=_vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Digest(bytes);
            var exe=ArgumentValue("--movie-probe-bridge-executable");
            if(hash!=ArgumentValue("--movie-probe-sha256")||Digest(File.ReadAllBytes(exe))!=ArgumentValue("--movie-probe-bridge-sha256"))throw new InvalidOperationException("Control source/executable differs.");
            renderer=new Sys4RenderState();renderer.CreateTexture(surface,width,height,0);
            binding=renderer.BindMoviePixelSource(surface,$"{source.SourceKind}|{source.LogicalId}|{source.Offset}|{source.Length}",hash,resource);key=binding.Key;
            owner=renderer.MovieState.BindPreparedMovie(surface,resource,true);epoch=owner.SourceEpoch;renderer.Draw(surface,surface,0,0,width,height,0,0);
            pixels=new byte[width*height*4];captured=new Texture2D(width,height,TextureFormat.RGBA32,false);target=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32);
            preparation=Sys4NativeMovieBridgeProbe.PrepareAsync(exe,key,bytes,System.Threading.CancellationToken.None,true);
        }catch(Exception exception){error=exception;}
        if(preparation!=null){while(!preparation.IsCompleted)yield return null;try{bridge=preparation.GetAwaiter().GetResult();}catch(Exception exception){error=exception;}}
        double Publish(long pass)
        {
            if(bridge==null||renderer==null||owner==null||binding==null||key==null||bridge.PlaybackPass!=pass||!renderer.MovieState.IsCurrentSource(owner,epoch))throw new InvalidOperationException("Control publisher stale.");
            var watch=System.Diagnostics.Stopwatch.StartNew();
            if(!renderer.PublishMoviePixels(binding,binding.Key,pixels))throw new InvalidOperationException("Control canonical binding stale.");
            var composed=Sys4RenderPreview.Compose(_vfs!,renderer,width,height);try{Graphics.Blit(composed.Texture,target);}finally{Destroy(composed.Texture);}
            RenderTexture.active=target;captured!.ReadPixels(new Rect(0,0,width,height),0,0,false);captured.Apply(false,false);
            var bottom=captured.GetRawTextureData<byte>().ToArray();var top=new byte[bottom.Length];
            for(var y=0;y<height;y++)Buffer.BlockCopy(bottom,y*width*4,top,(height-1-y)*width*4,width*4);
            if(Digest(top)!=Digest(pixels))throw new InvalidOperationException("Control canonical GPU differs.");return watch.Elapsed.TotalMilliseconds;
        }
        for(long pass=1;pass<=3&&error==null;pass++)
        {
            Task<Sys4NativeMovieBridgeProbe.ControlReply>? control=null;double restartFirstMs=0;
            try
            {
                if(pass>1)
                {
                    var watch=System.Diagnostics.Stopwatch.StartNew();control=bridge!.ControlAsync(key!,pass==2?7:5,pass==2?250:0);
                    if(bridge.CopyPlaybackPass(key!,pass-1,pixels,true,out _,out _))throw new InvalidOperationException("Old playback pass published.");
                    var old=binding!;binding=renderer!.BindMoviePixelSource(key!.SurfaceId,key.SourceIdentity,key.PayloadSha256,key.ResourceId);
                    if(renderer.PublishMoviePixels(old,old.Key,pixels))throw new InvalidOperationException("Old canonical publisher survived pass change.");
                    if(pass==3){Buffer.BlockCopy(initial,0,pixels,0,pixels.Length);Publish(pass);restartFirstMs=watch.Elapsed.TotalMilliseconds;
                        if(restartFirstMs>=16)throw new InvalidOperationException("Cached restart first picture missed activation budget.");}
                }
            }catch(Exception exception){error=exception;}
            if(control!=null){while(!control.IsCompleted)yield return null;try{var reply=control.GetAwaiter().GetResult();
                if(reply.Hresult<0||reply.PlaybackPass!=pass)throw new InvalidOperationException("Control transition failed.");
                lines.Add($"control_pass={pass}:current={reply.Current:R}:stop={reply.Stop:R}:worker_ms={reply.WorkerMilliseconds:0.###}:display_not_blocked");
            }catch(Exception exception){error=exception;}}
            if(error!=null)break;
            var readiness=System.Diagnostics.Stopwatch.StartNew();
            while(!bridge!.CopyPlaybackPass(key!,pass,pixels,true,out _,out _)&&readiness.ElapsedMilliseconds<5000)yield return null;
            try
            {
                if(!bridge!.CopyPlaybackPass(key!,pass,pixels,true,out _,out var ticks))throw new InvalidOperationException("Control pass preroll absent.");
                var firstHash=Digest(pixels);var expected=pass==2?ArgumentValue("--movie-probe-seek-first-sha256"):ArgumentValue("--movie-probe-first-frame-sha256");
                if(firstHash!=expected)throw new InvalidOperationException("Control pass native oracle differs.");
                if(pass==1){initial=(byte[])pixels.Clone();var warm=Publish(pass);lines.Add($"compositor_preparation_ms={warm:0.###}:outside_activation");}
                var activation=System.Diagnostics.Stopwatch.StartNew();Publish(pass);var elapsed=activation.Elapsed.TotalMilliseconds;
                if(elapsed>=16)throw new InvalidOperationException("Prepared pass picture missed activation budget.");
                lines.Add($"pass={pass}:preroll_ticks={ticks}:first_sha256={firstHash}:publish_ms={elapsed:0.###}:cached_restart_ms={restartFirstMs:0.###}:gpu_exact");
                if(pass==1){var png=captured!.EncodeToPNG();File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(result)!,"native-first.png"),png);lines.Add("png_sha256="+Digest(png));}
                if(pass<3)control=bridge.ControlAsync(key!,3);
                else control=null;
            }catch(Exception exception){error=exception;}
            if(control!=null){while(!control.IsCompleted)yield return null;try{if(control.GetAwaiter().GetResult().Hresult<0)throw new InvalidOperationException("Control pass start failed.");}catch(Exception exception){error=exception;}}
            var hashes=new HashSet<string>();long last=-1;var playback=System.Diagnostics.Stopwatch.StartNew();
            while(error==null&&playback.ElapsedMilliseconds<5000)
            {
                try{if(bridge!.CopyPlaybackPass(key!,pass,pixels,false,out var seq,out _)&&seq!=last){Publish(pass);hashes.Add(Digest(pixels));last=seq;}
                    if(bridge.Snapshot().Phase==4)break;
                }catch(Exception exception){error=exception;}
                yield return null;
            }
            if(error==null)
            {
                try{control=bridge!.ControlAsync(key!,0);}catch(Exception exception){error=exception;}
                if(control!=null){while(!control.IsCompleted)yield return null;try{var reply=control.GetAwaiter().GetResult();
                    if(reply.PlaybackPass!=pass||reply.Current<reply.Stop||hashes.Count<2)throw new InvalidOperationException("Control changing pictures/EOF incomplete.");
                    var expected=pass==2?ArgumentValue("--movie-probe-seek-first-sha256"):ArgumentValue("--movie-probe-first-frame-sha256");
                    if(!bridge.CopyFirstRenderedPass(key!,pass,pixels)||Digest(pixels)!=expected)throw new InvalidOperationException("Control first render differs from prepared picture.");
                    lines.Add($"pass_eof={pass}:changing={hashes.Count}:current={reply.Current:R}:stop={reply.Stop:R}:fresh_reply");
                }catch(Exception exception){error=exception;}}
            }
        }
        if(bridge!=null){Task? retirement=null;try{retirement=bridge.RetireAsync();}catch(Exception exception){error=exception;}
            if(retirement!=null){while(!retirement.IsCompleted)yield return null;try{retirement.GetAwaiter().GetResult();lines.Add("retirement=joined:all_pass_publication_disabled");}catch(Exception exception){error=exception;}}}
        RenderTexture.active=previous;if(target!=null)RenderTexture.ReleaseTemporary(target);if(captured!=null)Destroy(captured);
        lines.Add("capture_provenance=Sys4RenderPreview.Compose:owned-GPU-readback:KMB2");
        if(error!=null){lines[0]="FAIL";lines.Add(error.ToString());}File.WriteAllLines(result,lines);Application.Quit(error==null?0:1);
    }

    private sealed class NativeCapturedFrame
    {
        public string file=string.Empty,sha256=string.Empty;
        public long start100ns;
    }
    private sealed class NativeCapturedManifest
    {
        public string sourceSha256=string.Empty,architecture=string.Empty,scope=string.Empty;
        public int width,height,surface;
        public NativeCapturedFrame[] frames=Array.Empty<NativeCapturedFrame>();
        public static NativeCapturedManifest Read(string path)
        {
            // Fixed probe interchange, separate from any save/data format.
            var lines=File.ReadAllLines(path);
            if(lines.Length!=6||lines[0]!="native-callback-replay-v1")throw new InvalidOperationException("Native capture manifest format differs.");
            var identity=lines[1].Split('\t');
            if(identity.Length!=5)throw new InvalidOperationException("Native capture identity fields differ.");
            var value=new NativeCapturedManifest {sourceSha256=identity[0],architecture=identity[1],width=int.Parse(identity[2]),height=int.Parse(identity[3]),surface=int.Parse(identity[4]),scope=lines[2]};
            value.frames=new NativeCapturedFrame[3];
            for(var i=0;i<3;i++)
            {
                var fields=lines[i+3].Split('\t');
                if(fields.Length!=3)throw new InvalidOperationException("Native callback fields differ.");
                value.frames[i]=new NativeCapturedFrame {file=fields[0],sha256=fields[1],start100ns=long.Parse(fields[2])};
            }
            return value;
        }
    }
    private IEnumerator RunCombatMovieDecoderProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath)) { Application.Quit(1); yield break; }
        try
        {
            if (_vfs == null || !int.TryParse(ArgumentValue("--movie-probe-resource"),out var resource))
                throw new InvalidOperationException("Decoder probe requires VFS resource.");
            var native = ArgumentValue("--movie-probe-native");
            if (string.IsNullOrWhiteSpace(native)) throw new InvalidOperationException("Decoder probe requires owned native directory.");
            // Probe-only explicit library load; DLL directory + system search.
            // No machine PATH changes or production dependency installation.
            var library = LoadLibraryExW(Path.Combine(Path.GetFullPath(native),"age_movie_ffmpeg.dll"),IntPtr.Zero,0x1100);
            if (library == IntPtr.Zero) throw new InvalidOperationException("Decoder library load failed: " + System.Runtime.InteropServices.Marshal.GetLastWin32Error());
            var entry = _vfs.ResolveNumeric(resource);
            var bytes = entry.ReadAllBytes();
            using var hash = SHA256.Create();
            string Digest(byte[] data) => BitConverter.ToString(hash.ComputeHash(data)).Replace("-",string.Empty);
            if (!string.Equals(Digest(bytes),ArgumentValue("--movie-probe-sha256"),StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Decoder resource differs from entry fixture.");
            var watch = System.Diagnostics.Stopwatch.StartNew();
            using var decoder = _movieProbePrepared == null ? new Sys4MpegDecoder(bytes) : null;
            var metadata=decoder?.Info ?? _movieProbePrepared!.DecoderMetadata;
            var rgba = decoder == null ? Array.Empty<byte>() : new byte[decoder.RgbaByteCount];
            var canonical = !string.IsNullOrWhiteSpace(ArgumentValue("--movie-probe-canonical-width"));
            var width = metadata.Width;
            var height = metadata.Height;
            if (canonical && (!int.TryParse(ArgumentValue("--movie-probe-canonical-width"),out width) ||
                !int.TryParse(ArgumentValue("--movie-probe-canonical-height"),out height) || width <= 0 || height <= 0 ||
                width > metadata.Width || height > metadata.Height))
                throw new InvalidOperationException("Canonical probe dimensions must match retained entry fixture.");
            // Research preparation completes before simulated activation. No VM
            // instruction, host wait, movie/audio clock or production owner added.
            var prepared = new System.Collections.Generic.List<(byte[] Pixels,long Pts)>();
            var nativeManifestPath=ArgumentValue("--movie-probe-captured-manifest");
            var nativeCapture=!string.IsNullOrWhiteSpace(nativeManifestPath);
            if (canonical)
            {
                if(nativeCapture)
                {
                    // Research replay only: verified native callback files,
                    // never a hard-coded shipping movie or replacement clock.
                    var manifest=NativeCapturedManifest.Read(nativeManifestPath);
                    if(manifest==null||manifest.sourceSha256!=Digest(bytes)||manifest.width!=width||manifest.height!=height||
                        !int.TryParse(ArgumentValue("--movie-probe-surface"),out var capturedSurface)||manifest.surface!=capturedSurface||
                        manifest.architecture!="x86"||manifest.scope!="retained-native-callback-replay:not-live-clock")
                        throw new InvalidOperationException("Native capture manifest identity differs.");
                    var capturedFrames=manifest.frames;
                    if(capturedFrames==null||capturedFrames.Length!=3)throw new InvalidOperationException("Native capture requires three callbacks.");
                    long prior=long.MinValue;
                    foreach(var item in capturedFrames)
                    {
                        var name=item.file;
                        if(string.IsNullOrWhiteSpace(name)||Path.GetFileName(name)!=name)throw new InvalidOperationException("Native capture path escapes manifest.");
                        var pixels=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(nativeManifestPath))!,name));
                        var ticks=item.start100ns;
                        if(pixels.Length!=checked(width*height*4)||Digest(pixels)!=item.sha256||ticks<prior)
                            throw new InvalidOperationException("Native capture bytes/callback order differ.");
                        prepared.Add((pixels,ticks));prior=ticks;
                    }
                }
                else
                {
                for (var frame = 0; frame < 3; frame++)
                {
                    var pixels = new byte[checked(width*height*4)];
                    long pts;
                    if(_movieProbePrepared!=null)
                    {
                        if(!int.TryParse(ArgumentValue("--movie-probe-surface"),out var surface))throw new InvalidOperationException("Retained surface absent.");
                        var current=new Sys4PreparedMovieFrames.Identity($"{entry.SourceKind}|{entry.LogicalId}|{entry.Offset}|{entry.Length}",Digest(bytes),resource,surface,1,width,height);
                        if(!_movieProbePrepared.Matches(current))throw new InvalidOperationException("Retained source/surface identity is stale.");
                        _movieProbePrepared.CopyPixels(current,frame,pixels);pts=_movieProbePrepared.DecoderTimestampMilliseconds(frame);
                    }
                    else
                    {
                        if (!decoder!.TryDecodeVideo(rgba,out pts)) throw new InvalidOperationException("Canonical preparation ends early.");
                        Sys4MovieSurfaceCopy.CopyRgb24(rgba,metadata.Width,metadata.Height,pixels,width,height,0,0,width,height);
                    }
                    prepared.Add((pixels,pts));
                }
                }
                if (!string.Equals(Digest(prepared[0].Pixels),ArgumentValue("--movie-probe-first-frame-sha256"),StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Prepared canonical first frame differs from independent copy oracle.");
            }
            var flipped = new byte[checked(width*height*4)];
            var upload = new Texture2D(width,height,TextureFormat.RGBA32,false);
            var target = RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32);
            var captured = new Texture2D(width,height,TextureFormat.RGBA32,false);
            var rows = height;
            var stride = width * 4;
            var lines = new System.Collections.Generic.List<string> { "PASS","scope=decoder-prototype:game-owned-target:no-audio:no-VM-movie-entry" };
            if(nativeCapture)lines.Add("native_capture=x86:retained-callback-order:not-live-publication:timestamps=100ns");
            if(_movieProbePrepared!=null)lines.Add($"retained_preparation=worker:frames{_movieProbePrepared.FrameCount}:display_frames_while_preparing{_movieProbePreparationFrames}:identity=accepted");
            var previousTarget = RenderTexture.active;
            try
            {
                if (canonical)
                {
                    // Shader/texture initialization is preparation too; never
                    // hide a cold GPU upload inside the activation measurement.
                    upload.LoadRawTextureData(flipped);upload.Apply(false,false);Graphics.Blit(upload,target);
                    RenderTexture.active=target;captured.ReadPixels(new Rect(0,0,width,height),0,0,false);captured.Apply(false,false);
                    lines.Add($"canonical_preparation_ms={watch.Elapsed.TotalMilliseconds:0.###}:dimensions={width}x{height}:cached_frames={prepared.Count}");
                    lines.Add("readiness_scope=cached-owned-target-only:not-VM-entry:not-audio-clock-integration");
                }
                var samples = new System.Collections.Generic.List<string>();
                for (var frame = 0; frame < 3; frame++)
                {
                    long pts;
                    byte[] pixels;
                    if (canonical) { pixels=prepared[frame].Pixels;pts=prepared[frame].Pts; }
                    else
                    {
                        if (!decoder!.TryDecodeVideo(rgba,out pts)) throw new InvalidOperationException("Decoder ends before changing-frame proof.");
                        pixels=rgba;
                    }
                    var activation = System.Diagnostics.Stopwatch.StartNew();
                    for (var row = 0; row < rows; row++) Buffer.BlockCopy(pixels,row*stride,flipped,(rows-row-1)*stride,stride);
                    upload.LoadRawTextureData(flipped); upload.Apply(false,false);
                    Graphics.Blit(upload,target);
                    var uploadMs=activation.Elapsed.TotalMilliseconds;
                    var readyMs = watch.Elapsed.TotalMilliseconds;
                    RenderTexture.active = target;
                    captured.ReadPixels(new Rect(0,0,width,height),0,0,false);
                    captured.Apply(false,false);
                    var targetReadyMs=activation.Elapsed.TotalMilliseconds;
                    if(canonical)
                    {
                        var bottomUp=captured.GetRawTextureData<byte>().ToArray();
                        var topDown=new byte[bottomUp.Length];
                        for(var row=0;row<rows;row++)Buffer.BlockCopy(bottomUp,row*stride,topDown,(rows-row-1)*stride,stride);
                        if(Digest(topDown)!=Digest(pixels))throw new InvalidOperationException("Canonical GPU readback differs from prepared frame.");
                        if(targetReadyMs>=16)throw new InvalidOperationException("Cached canonical target exceeded injected display-frame budget.");
                        lines.Add($"canonical_frame={frame}:rgba_sha256={Digest(pixels)}:activation_to_blit_ms={uploadMs:0.###}:activation_to_readback_ms={targetReadyMs:0.###}:same_frame=PASS:gpu_pixels=exact");
                    }
                    var png = captured.EncodeToPNG();
                    var path = Path.Combine(Path.GetDirectoryName(resultPath)!,"decoded-frame-" + frame + ".png");
                    File.WriteAllBytes(path,png);
                    lines.Add($"frame={frame}:{(nativeCapture?"native_start_100ns":"pts_ms")}={pts}:elapsed_to_blit_ms={readyMs:0.###}:rgba_sha256={Digest(pixels)}:png_sha256={Digest(png)}");
                    samples.Add(Digest(png));
                }
                if (samples.Distinct().Count() != samples.Count) throw new InvalidOperationException("Uploaded frames did not change.");
                lines.Add($"dimensions={metadata.Width}x{metadata.Height}:decoder_stop_ms={metadata.DecoderReportedStopTimeMilliseconds}");
                lines.Add("capture_provenance=owned-RenderTexture:Graphics.Blit:ReadPixels");
            }
            finally
            {
                RenderTexture.active = previousTarget;
                RenderTexture.ReleaseTemporary(target);
                Destroy(upload); Destroy(captured);
            }
            File.WriteAllLines(resultPath,lines);
            Application.Quit(0);
        }
        catch(Exception exception)
        {
            File.WriteAllLines(resultPath,new[] {"FAIL",exception.ToString()});
            Application.Quit(1);
        }
    }

    // Capability research only: VFS identity comes from the numeric Engage
    // fixture. Never plays, presents or auditions this retained combat movie.
    private IEnumerator RunCombatMoviePreparationProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath)) { Application.Quit(1); yield break; }
        VideoPlayer? player = null;
        GameObject? owner = null;
        Exception? failure = null;
        string? backendError = null;
        string? logical = null;
        try
        {
            if (_vfs == null || !int.TryParse(ArgumentValue("--movie-probe-resource"), out var resource))
                throw new InvalidOperationException("Movie probe requires VFS and numeric resource.");
            var entry = _vfs.ResolveNumeric(resource);
            logical = entry.LogicalId;
            var bytes = entry.ReadAllBytes();
            using var hash = SHA256.Create();
            var digest = BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", string.Empty);
            if (!string.Equals(digest, ArgumentValue("--movie-probe-sha256"), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Movie probe resource differs from numeric fixture.");
            var path = VfsMediaCache.Materialize(entry, Path.Combine(TitleAssetResolver.ResolveContentRoot(), "Cache", "Media"));
            owner = new GameObject("Combat movie preparation capability probe");
            player = owner.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.isLooping = false;
            player.renderMode = VideoRenderMode.APIOnly;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.waitForFirstFrame = true;
            player.skipOnDrop = false;
            player.errorReceived += (_, message) => backendError = message;
            player.url = new Uri(path).AbsoluteUri;
            player.Prepare();
        }
        catch (Exception exception) { failure = exception; }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        // Bounded research timeout, never a game wait or authored duration.
        while (failure == null && backendError == null && !player!.isPrepared && watch.Elapsed.TotalSeconds < 30)
            yield return null;
        var lines = new System.Collections.Generic.List<string>();
        if (failure != null) { lines.Add("FAIL"); lines.Add(failure.ToString()); }
        else
        {
            // Both outcomes finish the capability check. Unsupported is recorded
            // honestly, and does not count as a prepared movie implementation.
            var prepared = player!.isPrepared;
            if (player.isPlaying) { lines.Add("FAIL"); lines.Add("Preparation unexpectedly started playback."); }
            else lines.Add("PASS");
            lines.Add($"capability={(prepared ? "prepared" : "unavailable")}");
            lines.Add($"logical={logical}");
            lines.Add($"prepare_ms={watch.Elapsed.TotalMilliseconds:0.###}");
            lines.Add($"width={player.width}:height={player.height}:frames={player.frameCount}:rate={player.frameRate:R}:length={player.length:R}");
            lines.Add($"backend_error={backendError ?? (prepared ? "none" : "prepare-timeout")}");
            lines.Add("scope=prepare-only:no-play:no-presentation:no-audio");
            player.Stop();
        }
        if (owner != null) Destroy(owner);
        File.WriteAllLines(resultPath, lines);
        Application.Quit(lines[0] == "PASS" ? 0 : 1);
    }

    private IEnumerator RunCombatMovieAudioWorkerProbe()
    {
        var result=ArgumentValue("--test-result");if(string.IsNullOrWhiteSpace(result)){Application.Quit(1);yield break;}
        var lines=new List<string>{"PASS","scope=prepared-audio:owned-worker:stopped-experiment:muted:not-VM"};
        Exception? error=null;Sys4NativeMovieBridgeProbe? bridge=null;Task<Sys4NativeMovieBridgeProbe>? preparation=null;
        Sys4RenderState? renderer=null;Sys4MovieRecord? owner=null;Sys4MovieSurfaceBinding? binding=null;
        Sys4PreparedMovieFrames.Identity? key=null;Sys4PreparedMovieAudioWorkerProbe? adapter=null;
        try
        {
            if(_vfs==null)throw new InvalidOperationException("Audio worker VFS absent.");
            var resource=int.Parse(ArgumentValue("--movie-probe-resource"));var surface=int.Parse(ArgumentValue("--movie-probe-surface"));
            var width=int.Parse(ArgumentValue("--movie-probe-canonical-width"));var height=int.Parse(ArgumentValue("--movie-probe-canonical-height"));
            var source=_vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Sha256(bytes);
            var executable=ArgumentValue("--movie-probe-bridge-executable");
            if(hash!=ArgumentValue("--movie-probe-sha256")||Sha256(File.ReadAllBytes(executable))!=ArgumentValue("--movie-probe-bridge-sha256"))
                throw new InvalidOperationException("Audio worker source/executable differs.");
            renderer=new Sys4RenderState();renderer.CreateTexture(surface,width,height,0);
            binding=renderer.BindMoviePixelSource(surface,source.Provenance,hash,resource);key=binding.Key;
            owner=renderer.MovieState.BindPreparedMovie(surface,resource,true);
            preparation=Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,System.Threading.CancellationToken.None,true);
        }catch(Exception exception){error=exception;}
        if(preparation!=null){while(!preparation.IsCompleted)yield return null;try{bridge=preparation.GetAwaiter().GetResult();}catch(Exception exception){error=exception;}}
        Task<Sys4NativeMovieBridgeProbe.ControlReply>? stopRequest=null;
        if(error==null)try{stopRequest=bridge!.ControlAsync(key!,4);}catch(Exception exception){error=exception;}
        if(stopRequest!=null){while(!stopRequest.IsCompleted)yield return null;try{if(stopRequest.GetAwaiter().GetResult().Hresult<0)throw new InvalidOperationException("Audio worker Stop failed.");}catch(Exception exception){error=exception;}}
        Task<Sys4NativeMovieBridgeProbe.ControlReply[]>? pending=null;
        if(error==null)try
        {
            var pixels=new byte[key!.Width*key.Height*4];
            if(!bridge!.CopyPreroll(key,pixels,out _)||Sha256(pixels)!=ArgumentValue("--movie-probe-first-frame-sha256")||!renderer!.PublishMoviePixels(binding!,key,pixels))
                throw new InvalidOperationException("Audio worker changed prepared first picture.");
            adapter=new Sys4PreparedMovieAudioWorkerProbe(renderer.MovieState,owner!,bridge,key);
            var flags=new Sys4MovieAudioPropagation.Flags(true,0x40000,0x20000);
            var updates=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(adapter.Audio,()=>flags)});
            var watch=System.Diagnostics.Stopwatch.StartNew();
            if(!adapter.Audio.Configure(0x20000,()=>4,_=>0,()=>10000,_=>5000))throw new InvalidOperationException("Audio worker configure rejected.");
            var configureMs=watch.Elapsed.TotalMilliseconds;watch.Restart();
            if(updates.UpdateEnabled(2,0,()=>4)!=1||updates.UpdateCategoryVolume(2,1,()=>10000,()=>4)!=1||adapter.RequestCount!=3||
                updates.UpdateEnabled(2,1,()=>4)!=1||owner!.RequestedSoundVolume!=1||
                updates.UpdateCategoryVolume(2,7000,()=>5000,()=>4)!=1||updates.UpdateMasterVolume(10000,()=>4,_=>10000)!=1)
                throw new InvalidOperationException("Audio worker pending/category/master update differs.");
            var updateMs=watch.Elapsed.TotalMilliseconds;
            if(configureMs>=16||updateMs>=16||adapter.RequestCount!=6)throw new InvalidOperationException("Audio worker submission exceeded frame/count.");
            lines.Add("configure_submit_ms="+configureMs.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
            lines.Add("updates_submit_ms="+updateMs.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
            pending=adapter.DrainAsync();
        }catch(Exception exception){error=exception;}
        if(pending!=null){while(!pending.IsCompleted)yield return null;try
        {
            var replies=pending.GetAwaiter().GetResult();var raw=new[]{10000,5000,0,1,3500,10000};
            if(replies.Length!=6)throw new InvalidOperationException("Audio reply count differs.");
            for(var i=0;i<replies.Length;i++)
            {
                Sys4MovieAudioPolicy.TryAttenuation(raw[i],out var attenuation);var valid=attenuation>=-10000&&attenuation<=0;var reply=replies[i];
                if(!reply.AudioAttempted||reply.AudioQueryHresult!=0||reply.AudioRestoreHresult!=0||reply.AttenuationBefore!=-10000||
                    reply.Hresult!=(valid?0:unchecked((int)0x80070057))||reply.AttenuationAfter!=(valid?attenuation:-10000)||reply.AttenuationRestored!=-10000)
                    throw new InvalidOperationException("Audio readback/mute/rejected request differs.");
                lines.Add("audio_reply_"+i+"=requested:"+attenuation+":accepted:"+reply.AttenuationAfter+":restored:"+reply.AttenuationRestored+":hr:"+reply.Hresult);
            }
            if(!ReferenceEquals(adapter!.LastCompletedReply,replies[5])||owner!.RequestedSoundVolume!=10000)
                throw new InvalidOperationException("Audio observation replaced requested owner state.");
            adapter.Audio.SetVolume(4000);renderer!.MovieState.BindPreparedMovie(owner.SurfaceId,owner.ResourceId,true);pending=adapter.DrainAsync();
        }catch(Exception exception){error=exception;pending=null;}}
        if(pending!=null){while(!pending.IsCompleted)yield return null;try
        {
            pending.GetAwaiter().GetResult();
            if(adapter!.LastCompletedReply!=null||adapter.Audio.SetEnabled(false)||owner!.RequestedSoundVolume!=4000||bridge!.Snapshot().RunCalls!=0)
                throw new InvalidOperationException("Audio stale owner/zero-Run guard differs.");
            lines.Add("stale_source=PASS");lines.Add("run_calls=0");
        }catch(Exception exception){error=exception;}}
        if(bridge!=null){var retirement=bridge.RetireAsync();while(!retirement.IsCompleted)yield return null;try{retirement.GetAwaiter().GetResult();lines.Add("retirement=joined");}catch(Exception exception){error=exception;}}
        if(error!=null){lines[0]="FAIL";lines.Add(error.ToString());}File.WriteAllLines(result,lines);Application.Quit(error==null?0:1);
    }

    private IEnumerator RunCombatMovieAudioPolicyProbe()
    {
        yield return null;
        var result=ArgumentValue("--test-result");if(string.IsNullOrWhiteSpace(result)){Application.Quit(1);yield break;}
        try
        {
            var bytes=File.ReadAllBytes(ArgumentValue("--movie-audio-oracle"));
            if(bytes.Length>1024*1024||Sha256(bytes)!=ArgumentValue("--movie-audio-oracle-sha256"))
                throw new InvalidOperationException("Numeric movie audio oracle differs.");
            var lines=File.ReadAllLines(ArgumentValue("--movie-audio-oracle"));
            if(lines.Length!=10005||lines[0]!="movie-audio-oracle-v1")throw new InvalidOperationException("Movie audio oracle incomplete.");
            var pairs=new List<(int Raw,int Attenuation)>();
            foreach(var line in lines.Skip(1))
            {
                var fields=line.Split('\t');
                if(fields.Length!=2)throw new InvalidOperationException("Movie audio oracle fields differ.");
                pairs.Add((int.Parse(fields[0],System.Globalization.CultureInfo.InvariantCulture),int.Parse(fields[1],System.Globalization.CultureInfo.InvariantCulture)));
            }
            var began=Time.realtimeSinceStartupAsDouble;
            foreach(var row in pairs)
                if(!Sys4MovieAudioPolicy.TryAttenuation(row.Raw,out var actual)||actual!=row.Attenuation)
                    throw new InvalidOperationException("Unity/native attenuation differs at "+row.Raw);
            var arithmeticMs=(Time.realtimeSinceStartupAsDouble-began)*1000;
            var renderer=new Sys4RenderState();renderer.CreateTexture(43,1,1,0);
            var owner=renderer.MovieState.BindPreparedMovie(43,13419,true);var submissions=new List<int>();
            var audio=new Sys4PreparedMovieAudio(renderer.MovieState,owner,submissions.Add);
            began=Time.realtimeSinceStartupAsDouble;
            if(!audio.Configure(0x20000,()=>throw new Exception("Explicit category read dependency"),
                key=>key=="sound.Music"?0:throw new Exception("Wrong category"),()=>10000,_=>5000))
                throw new InvalidOperationException("Unity audio configuration rejected.");
            var configureMs=(Time.realtimeSinceStartupAsDouble-began)*1000;
            Sys4MovieAudioPolicy.TryAttenuation(5000,out var expected);
            if(!owner.SoundEnabled||owner.RequestedSoundVolume!=5000||submissions.Count!=2||submissions[0]!=0||submissions[1]!=expected||configureMs>=16)
                throw new InvalidOperationException("Unity movie audio application/order/budget differs.");
            renderer.MovieState.Retire(43);
            if(audio.SetEnabled(false)||audio.SetVolume(0)||submissions.Count!=2)
                throw new InvalidOperationException("Retired Unity audio published.");
            File.WriteAllLines(result,new[]{"PASS","scope=numeric-policy-only:no-audio-device:no-VM-wiring",
                "attenuation_cases="+pairs.Count,"arithmetic_ms="+arithmeticMs.ToString("F3",System.Globalization.CultureInfo.InvariantCulture),
                "configure_ms="+configureMs.ToString("F3",System.Globalization.CultureInfo.InvariantCulture),"order=retained-before-new:PASS","retirement=PASS"});
            Application.Quit(0);
        }
        catch(Exception exception){File.WriteAllLines(result,new[]{"FAIL",exception.ToString()});Application.Quit(1);}
    }

    private IEnumerator RunCombatAudioProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath)) { Application.Quit(1); yield break; }
        Exception? failure = null;
        Sys4Vm? vm = null;
        Sys4AudioPresenter? presenter = null;
        GameObject? owner = null;
        try
        {
            if (_vfs == null) throw new InvalidOperationException("Game data unavailable.");
            owner = new GameObject("Combat channel contract probe");
            presenter = owner.AddComponent<Sys4AudioPresenter>();
            presenter.Initialize(_vfs);
            foreach (var source in owner.GetComponents<AudioSource>()) source.volume = 0;
            vm = new Sys4Vm();
            // Reviewed TITLE hover SFX; no unknown voices/content auditioned.
            vm.AudioState.Play(0x3443,3);
            presenter.Synchronize(vm);
        }
        catch(Exception exception) { failure = exception; }
        var deadline = Time.realtimeSinceStartup + 5f;
        while(failure == null && presenter!.SuccessfulDecodeCount == 0 && presenter.DecodeFailureCount == 0 &&
              Time.realtimeSinceStartup < deadline) yield return null;
        if(failure == null)
        {
            try
            {
                if(presenter!.SuccessfulDecodeCount != 1 || presenter.PlaybackStartCount != 0 || vm!.AudioState.QueryChannelPlaying(3))
                    throw new InvalidOperationException("Loaded SFX must prepare silently before delayed restart.");
                vm.AudioState.DelayedChannels.Schedule(3,0,400,out _);
                vm.AudioState.DelayedChannels.Advance(100,vm.AudioState);
                vm.AudioState.DelayedChannels.Advance(499,vm.AudioState);
                presenter.Synchronize(vm);
                if(presenter.PlaybackStartCount != 0)
                    throw new InvalidOperationException("Unity channel started before authored threshold.");
                vm.AudioState.DelayedChannels.Advance(500,vm.AudioState);
                presenter.Synchronize(vm);
                if(presenter.PlaybackStartCount != 1 || !vm.AudioState.QueryChannelPlaying(3))
                    throw new InvalidOperationException("Prepared Unity channel missed exact restart request.");
                vm.AudioState.DelayedChannels.Advance(501,vm.AudioState);
                presenter.Synchronize(vm);
                if(presenter.PlaybackStartCount != 1 || presenter.SuccessfulDecodeCount != 1)
                    throw new InvalidOperationException("Delayed restart duplicated playback/decode.");
            }
            catch(Exception exception) { failure = exception; }
        }
        presenter?.StopAll();
        if(owner != null) Destroy(owner);
        File.WriteAllLines(resultPath,failure == null ? new[] {
            "PASS","loaded_sfx=prepared_without_playback","delay_ms=400","threshold=exact",
            "playback_starts=1","decodes=1","source_volume=0","unknown_voice_requests=0"
        } : new[] { "FAIL",failure.ToString() });
        Application.Quit(failure == null ? 0 : 1);
    }

    private void VerifyCombatMediaProbe()
    {
        var header = Sys4Header.Parse(_vfs!.ReadAllBytes("BTL.BIN"));
        var instructions = new[]
        {
            new Sys4Instruction(60, 0x23A, "query", new[] { new Sys4Argument(9,0), new Sys4Argument(0,44) }),
            new Sys4Instruction(80, 0x246, "rate", new[] { new Sys4Argument(0,44), new Sys4Argument(0,200) }),
            new Sys4Instruction(100, 0x2C0, "schedule", new[] { new Sys4Argument(0,77), new Sys4Argument(0,0), new Sys4Argument(0,10) }),
            new Sys4Instruction(128, 2, "return", Array.Empty<Sys4Argument>())
        };
        var vm = new Sys4Vm();
        vm.RenderState.CreateTexture(44,512,200,0);
        vm.RenderState.MovieState.BindPreparedMovie(44,88,true);
        vm.RenderState.MovieState.BeginBackendPlayback(44);
        vm.VoiceTextPlaybackState.NativeField14914 = 1;
        var trace = vm.Run(new Sys4Script(header,instructions,132));
        vm.TimerState.AdvanceHostTime(100);
        vm.StepFrame();
        vm.TimerState.AdvanceHostTime(9);
        vm.StepFrame();
        if (vm.AudioState.VoicePlayRequestCount != 0)
            throw new InvalidOperationException("Built-player delayed voice fired early.");
        vm.TimerState.AdvanceHostTime(1);
        vm.StepFrame();
        if (trace.StopReason != Sys4VmStopReason.Completed ||
            !vm.TryGetLocalInteger(0,out var status) || status != 1 ||
            !vm.RenderState.MovieState.TryGet(44,out var movie) || movie.PlaybackRate != 2.0 ||
            vm.DelayedVoiceState.Active || vm.AudioState.VoicePlayRequestCount != 1 || vm.AudioState.VoiceSoundId != 77)
            throw new InvalidOperationException("Built-player combat media contract differs.");
        vm.RenderState.ReleaseTexture(44);
        if (vm.RenderState.QuerySurfaceMovieStatus(44) != 0 || vm.RenderState.MovieState.TryGet(44,out _))
            throw new InvalidOperationException("Built-player movie retirement differs.");
        // Standalone numeric VM is never attached to the presenter: no asset/voice audition.
        Debug.Log("COMBAT_MEDIA_SERVICES PASS query=1 rate=2 delay=10 threshold=exact retirement=clean audio_presenter=detached");
    }

    private IEnumerator RunWorkspacePathProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath) || _vfs == null)
        {
            Application.Quit(1);
            yield break;
        }
        try
        {
            VerifyCombatMediaProbe();
            var candidate = CreateSession(_vfs);
            if(HasArgument("--combat-compact-probe"))ConfigureCompactBattleProbe(candidate,_vfs);
            WorkspaceSaveService.LoadQuick(candidate, _vfs);
            var initial = candidate.Prologue!.VmTrace;
            var forecastProbe = HasArgument("--combat-forecast-probe");
            var stagedBaseline = HasArgument("--combat-staged-baseline");
            var firstForecastCaptured = false;
            var absoluteCalls = 0;
            Action<Sys4VmInstructionEvent> countAbsoluteCalls=item =>
            {
                if (item.Instruction.Opcode == 0x191)
                    absoluteCalls++;
            };
            candidate.Prologue.Vm.AfterInstruction+=countAbsoluteCalls;
            var lines = new List<string>
            {
                "PASS", $"start_script={initial.ActiveScriptName}",
                $"start_offset=0x{initial.StopByteOffset:X}"
            };
            var clockCandidate = CreateSession(_vfs);
            WorkspaceSaveService.LoadQuick(clockCandidate, _vfs);
            var initialCallbacks = clockCandidate.Prologue!.VmTrace.TimerCallbackDispatchCount;
            var initialClock = clockCandidate.Prologue.Vm.TimerState.VirtualTimeMilliseconds;
            var clockTicks = 0;
            GameTickResult? clockResult = null;
            for (var displayFrame = 0; displayFrame < 4; displayFrame++)
            {
                var clockInput = new Sys4InputSnapshot(true, false, false, false, 455, 150);
                var clockTick = clockCandidate.Tick(clockInput);
                clockTicks += 1 + DrainFieldScriptBurst(clockCandidate, clockInput, true, ref clockTick);
                clockTicks += AdvanceFieldHostMilliseconds(clockCandidate, clockInput, 15, ref clockTick);
                clockResult = clockTick;
            }
            var advancedClock = clockCandidate.Prologue.Vm.TimerState.VirtualTimeMilliseconds - initialClock;
            var advancedCallbacks = clockResult!.Value.Trace.TimerCallbackDispatchCount - initialCallbacks;
            if (clockTicks != 64 || advancedClock != 64 || advancedCallbacks != 1 ||
                clockResult.Value.Trace.StopReason != Sys4VmStopReason.Waiting)
                throw new InvalidOperationException("FIELD 50 ms callback did not occur within four 16 ms display frames.");
            lines.Add($"clock_probe=display_frames4:logical_ticks{clockTicks}:virtual_ms{advancedClock}:callbacks{advancedCallbacks}:stop{clockResult.Value.Trace.StopReason}");
            var clockSavePath = Path.Combine(WorkspaceSaveService.SaveDirectory,
                $"FIELDCLOCKPROBE-{Guid.NewGuid():N}.KPS");
            try
            {
                WorkspaceSaveService.Save(clockCandidate, _vfs, clockSavePath);
                var restoredClock = CreateSession(_vfs);
                WorkspaceSaveService.Load(restoredClock, _vfs, clockSavePath);
                if (restoredClock.Prologue?.Vm.TimerState.VirtualTimeMilliseconds !=
                    clockCandidate.Prologue.Vm.TimerState.VirtualTimeMilliseconds)
                    throw new InvalidOperationException("FIELD clock save replay diverged.");
                lines.Add("clock_save_roundtrip=PASS");
            }
            finally
            {
                if (File.Exists(clockSavePath))
                    File.Delete(clockSavePath);
            }
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var previousScript = initial.ActiveScriptName;
            var previousOffset = initial.StopByteOffset;
            var scriptChanges = 0;
            var offsetChanges = 0;
            var stepLimits = 0;
            var totalInstructions = 0L;
            var drainedRouteTicks = 0;
            GameTickResult? last = null;
            const int maxFrames = 1000;
            var locations = new[] { (355, 150), (455, 150), (555, 150), (655, 150),
                (355, 250), (455, 250), (555, 250), (655, 250),
                (355, 350), (455, 350) };
            var priorLayers = new Dictionary<int, string>();
            for (var frame = 0; frame < maxFrames; frame++)
            {
                var location = locations[frame / 100];
                var click = frame is >= 520 and < 555;
                var mask = frame == 520 ? 1u << 4 : 0u;
                var input = new Sys4InputSnapshot(true, click, false, false, location.Item1, location.Item2,
                    mask, mask);
                var instructionsBefore = candidate.Prologue.VmTrace.ExecutedInstructionCount;
                var frameWorkWatch = System.Diagnostics.Stopwatch.StartNew();
                var result = candidate.Tick(input);
                if (stagedBaseline)
                {
                    // Retain the old production scheduler solely to reproduce
                    // the reported partial forecast in a game-owned capture.
                    var neutral = new Sys4InputSnapshot(true, false, false, false, location.Item1, location.Item2);
                    if (previousScript == "FIELD.BIN")
                        for (var drain = 0; drain < 256 && result.Trace.StopReason == Sys4VmStopReason.StepLimit &&
                             !IsFieldPresentationBoundary(result.Trace.ActiveScriptName); drain++)
                        { result = candidate.Tick(neutral); drainedRouteTicks++; }
                }
                else
                {
                    drainedRouteTicks += DrainFieldScriptBurst(candidate, input,
                        previousScript == "FIELD.BIN", ref result);
                    drainedRouteTicks += ImmediatePresentationWork.Drain(candidate, input,
                        ForecastHostClock.OwnsClock(previousScript), ref result);
                }
                frameWorkWatch.Stop();
                if (forecastProbe && !firstForecastCaptured && result.Trace.ActiveScriptName == "SELACT.BIN")
                {
                    firstForecastCaptured = true;
                    var firstVm = candidate.Prologue.Vm;
                    var firstImage = Sys4RenderPreview.Compose(_vfs, firstVm.RenderState,
                        LegacyRenderWidth, LegacyRenderHeight, firstVm.SceneEntityState, firstVm.FieldRenderState);
                    var firstBytes = firstImage.Texture.EncodeToPNG();
                    File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(ArgumentValue("--snapshot"))!, "first-forecast.png"), firstBytes);
                    Destroy(firstImage.Texture);
                    lines.Add($"first_forecast=frame{frame}:stop{result.Trace.StopReason}:offset0x{result.Trace.StopByteOffset:X}:texts{firstVm.RenderState.TextDrawCommands.Count}:sha256{Sha256(firstBytes)}");
                    lines.Add($"first_forecast_work_ms={frameWorkWatch.Elapsed.TotalMilliseconds:0.###}");
                    if (!stagedBaseline && (result.Trace.StopReason != Sys4VmStopReason.Waiting || result.Trace.StopByteOffset != 0x58C))
                        throw new InvalidOperationException("First forecast presentation is incomplete.");
                }
                last = result;
                totalInstructions += result.Trace.ExecutedInstructionCount - instructionsBefore;
                if (result.Trace.StopReason == Sys4VmStopReason.StepLimit)
                    stepLimits++;
                if (result.Trace.ActiveScriptName != previousScript)
                {
                    if (scriptChanges < 20)
                        lines.Add($"script_change_{scriptChanges}=frame{frame}:{result.Trace.ActiveScriptName}:0x{result.Trace.StopByteOffset:X}");
                    scriptChanges++;
                    previousScript = result.Trace.ActiveScriptName;
                }
                if (result.Trace.StopByteOffset != previousOffset)
                {
                    offsetChanges++;
                    previousOffset = result.Trace.StopByteOffset;
                }
                if (forecastProbe && absoluteCalls > 0 && result.Trace.StopReason == Sys4VmStopReason.Waiting)
                    break;
                if (result.Status == GameTickStatus.Terminal)
                    break;
                if (frame % 100 == 99)
                {
                    candidate.Prologue.Vm.TryGetLocalInteger(0x2F55, out var hit);
                    lines.Add($"cursor_{frame / 100}={location.Item1},{location.Item2}:hit{hit}:rev{candidate.Prologue.Vm.RenderState.Revision}:timer{result.Trace.TimerCallbackDispatchCount}");
                    var currentLayers = candidate.Prologue.Vm.RenderState.Layers.ToDictionary(
                        layer => layer.LayerId,
                        layer => $"{layer.TextureId}:{layer.X},{layer.Y},{layer.Width},{layer.Height}:" +
                                 $"{layer.OffsetX},{layer.OffsetY}:{layer.NativeFlags:X}:{layer.PresentationArgb:X}:" +
                                 $"{layer.NativeField30}:{layer.NativeField234},{layer.NativeField238},{layer.NativeField23C}");
                    var changed = currentLayers.Keys.Union(priorLayers.Keys)
                        .Where(id => !currentLayers.TryGetValue(id, out var current) ||
                                     !priorLayers.TryGetValue(id, out var prior) || current != prior).ToArray();
                    lines.Add($"layers_{frame / 100}=count{currentLayers.Count}:changed{changed.Length}:" +
                              string.Join(',', changed.Take(25)) +
                              $":draw{candidate.Prologue.Vm.FieldRenderState.DrawOperations.Count}");
                    priorLayers = currentLayers;
                    if (frame < 400)
                    {
                        var vm = candidate.Prologue.Vm;
                        var renderWatch = System.Diagnostics.Stopwatch.StartNew();
                        var cachedImage = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                            LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
                        renderWatch.Stop();
                        var cachedMs = renderWatch.Elapsed.TotalMilliseconds;
                        var cachedHash = Sha256(cachedImage.Texture.EncodeToPNG());
                        Destroy(cachedImage.Texture);
                        Sys4RenderPreview.UseFieldPrefixCache = false;
                        renderWatch.Restart();
                        var fullImage = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                            LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
                        renderWatch.Stop();
                        var fullHash = Sha256(fullImage.Texture.EncodeToPNG());
                        Destroy(fullImage.Texture);
                        Sys4RenderPreview.UseFieldPrefixCache = true;
                        if (cachedHash != fullHash)
                            throw new InvalidOperationException($"FIELD prefix differs at cursor {frame / 100}.");
                        lines.Add($"image_{frame / 100}=match:cached_ms{cachedMs:0.###}:full_ms{renderWatch.Elapsed.TotalMilliseconds:0.###}:sha256{cachedHash}");
                    }
                }
            }
            watch.Stop();
            lines.Add($"wall_ms={watch.Elapsed.TotalMilliseconds:0.###}");
            lines.Add($"step_limit_frames={stepLimits}");
            if (forecastProbe && !stagedBaseline && (!firstForecastCaptured || stepLimits != 0))
                throw new InvalidOperationException("Immediate forecast work leaked across display frames.");
            lines.Add($"drained_route_ticks={drainedRouteTicks}");
            lines.Add($"script_changes={scriptChanges}");
            lines.Add($"offset_changes={offsetChanges}");
            lines.Add($"executed_instructions={totalInstructions}");
            lines.Add($"end_script={last?.Trace.ActiveScriptName}");
            lines.Add($"end_opcode=0x{last?.Trace.StopOpcode:X}");
            lines.Add($"end_offset=0x{last?.Trace.StopByteOffset:X}");
            lines.Add($"end_reason={last?.Trace.StopReason}");
            if (forecastProbe)
            {
                if (absoluteCalls != 3 || last?.Trace.ActiveScriptName != "SELACT.BIN" ||
                    last?.Trace.StopReason != Sys4VmStopReason.Waiting || last?.Trace.StopByteOffset != 0x58C)
                    throw new InvalidOperationException("Combat forecast did not reach reviewed SELACT wait.");
                var snapshotPath = ArgumentValue("--snapshot");
                if (string.IsNullOrWhiteSpace(snapshotPath))
                    throw new InvalidOperationException("Combat forecast probe requires game-owned snapshot path.");
                var vm = candidate.Prologue.Vm;
                var image = Sys4RenderPreview.Compose(_vfs, vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, vm.SceneEntityState, vm.FieldRenderState);
                var bytes = image.Texture.EncodeToPNG();
                File.WriteAllBytes(snapshotPath, bytes);
                Destroy(image.Texture);
                lines.Add($"absolute_calls={absoluteCalls}");
                lines.Add($"forecast_sha256={Sha256(bytes)}");
                lines.Add("capture_provenance=Sys4RenderPreview.Compose:game-owned-logical-1024x576");
                if(HasArgument("--combat-compact-probe")||HasArgument("--combat-animated-probe"))
                {
                    candidate.Prologue.Vm.AfterInstruction-=countAbsoluteCalls;
                    StartCoroutine(RunCompactBattleProbe(candidate,resultPath,snapshotPath,lines));
                    yield break;
                }
                if (HasArgument("--combat-cancel-probe"))
                {
                    var initialGlobals = vm.CaptureGlobalDataSnapshot().Integers;
                    var initialRng = vm.RandomState;
                    var initialDraws = vm.RandomModuloCount;
                    var textCommands = vm.RenderState.TextDrawCommands;
                    lines.Add($"forecast_text=commands{textCommands.Count}:nonempty{textCommands.Count(command => !string.IsNullOrEmpty(command.Text))}:emptyface{textCommands.Count(command => string.IsNullOrWhiteSpace(command.FontFace))}");
                    vm.TryGetGlobalString(0x27A, out var gameFace);
                    lines.Add($"forecast_game_font={gameFace}");
                    GameTickResult cancelTick = default;
                    foreach (var rowY in new[] {312,332})
                    {
                        for(var tickIndex=0;tickIndex<70;tickIndex++)
                            cancelTick=candidate.Tick(new Sys4InputSnapshot(true,true,false,false,650,rowY));
                        for(var tickIndex=0;tickIndex<200;tickIndex++)
                            cancelTick=candidate.Tick(new Sys4InputSnapshot(true,false,false,false,650,rowY));
                        if(cancelTick.Trace.ActiveScriptName!="SELACT.BIN" || cancelTick.Trace.StopReason!=Sys4VmStopReason.Waiting)
                            throw new InvalidOperationException("Authored action-row click must remain in forecast.");
                    }
                    foreach (var location in new[] { (455,250), (650,312), (650,332), (455,250) })
                        for (var tickIndex = 0; tickIndex < 80; tickIndex++)
                            cancelTick = candidate.Tick(new Sys4InputSnapshot(true,false,false,false,location.Item1,location.Item2));
                    var cancelDisplayMilliseconds = HasArgument("--combat-display-clock-probe") ? 16 : 1;
                    for (var tickIndex=0;tickIndex<(70+cancelDisplayMilliseconds-1)/cancelDisplayMilliseconds;tickIndex++)
                    {
                        var heldInput = new Sys4InputSnapshot(true,false,true,false,455,250);
                        cancelTick=candidate.Tick(heldInput);
                        ForecastHostClock.AdvanceMilliseconds(candidate, heldInput,
                            cancelDisplayMilliseconds-1, ref cancelTick);
                    }
                    if (cancelTick.Trace.ActiveScriptName != "SELACT.BIN")
                        throw new InvalidOperationException("RMB must keep forecast until release.");
                    var cancelReleaseFrames = 0;
                    for (var tickIndex=0;tickIndex<2000;tickIndex++)
                    {
                        var releaseInput = new Sys4InputSnapshot(true,false,false,false,455,250);
                        cancelTick=candidate.Tick(releaseInput);
                        ForecastHostClock.AdvanceMilliseconds(candidate, releaseInput,
                            cancelDisplayMilliseconds-1, ref cancelTick);
                        cancelReleaseFrames++;
                        if (cancelDisplayMilliseconds > 1 && cancelTick.Trace.ActiveScriptName == "FIELD.BIN")
                            DrainFieldScriptBurst(candidate, releaseInput, true, ref cancelTick);
                        if(cancelTick.Status==GameTickStatus.Terminal ||
                           cancelTick.Trace.ActiveScriptName=="FIELD.BIN" && cancelTick.Trace.StopReason==Sys4VmStopReason.Waiting)
                            break;
                    }
                    var finalGlobals = vm.CaptureGlobalDataSnapshot().Integers;
                    if(cancelTick.Trace.ActiveScriptName!="FIELD.BIN" || cancelTick.Trace.StopReason!=Sys4VmStopReason.Waiting ||
                       vm.RandomState!=initialRng || vm.RandomModuloCount!=initialDraws ||
                       initialGlobals.Keys.Union(finalGlobals.Keys).Any(index=>initialGlobals.GetValueOrDefault(index)!=finalGlobals.GetValueOrDefault(index)))
                        throw new InvalidOperationException("Forecast cancel FIELD/state/RNG contract differs.");
                    var cancelImage=Sys4RenderPreview.Compose(_vfs,vm.RenderState,
                        LegacyRenderWidth,LegacyRenderHeight,vm.SceneEntityState,vm.FieldRenderState);
                    var cancelBytes=cancelImage.Texture.EncodeToPNG();
                    var cancelPath=Path.Combine(Path.GetDirectoryName(snapshotPath)!,"cancel.png");
                    File.WriteAllBytes(cancelPath,cancelBytes);
                    Destroy(cancelImage.Texture);
                    lines.Add($"cancel=PASS:{cancelTick.Trace.ActiveScriptName}:0x{cancelTick.Trace.StopByteOffset:X}");
                    lines.Add($"cancel_display_clock=frame_ms{cancelDisplayMilliseconds}:release_frames{cancelReleaseFrames}:release_ms{cancelReleaseFrames*cancelDisplayMilliseconds}");
                    if (cancelDisplayMilliseconds > 1 && cancelReleaseFrames*cancelDisplayMilliseconds > 100)
                        throw new InvalidOperationException("Forecast RMB release exceeded authored polling plus frame rounding.");
                    lines.Add("cancel_integer_global_values=unchanged:sparse-unwritten-reads-zero");
                    lines.Add("cancel_rng=unchanged");
                    lines.Add($"cancel_sha256={Sha256(cancelBytes)}");
                }
            }
            File.WriteAllLines(resultPath, lines);
            Application.Quit(0);
        }
        catch (Exception exception)
        {
            File.WriteAllLines(resultPath, new[] { "FAIL", exception.ToString() });
            Application.Quit(1);
        }
    }

    private static void ConfigureCompactBattleProbe(GameSession session,IReadOnlyVfs vfs)
    {
        var configuration=session.StartConfiguration().Vm;
        var bytes=vfs.ReadAllBytes("CONFIG1.BIN");var document=Sys4ScriptParser.Parse(bytes);
        var rows=document.Instructions;
        var index=Enumerable.Range(0,rows.Count).Single(n=>rows[n].Opcode==0x135&&
            rows[n].Arguments[0].Type==3&&rows[n].Arguments[0].RawValue==0x321D&&rows[n].Arguments[1].RawValue==0);
        var setting=rows[index];var store=rows[index+1];
        if(store.Opcode!=0x1A2||store.Arguments[0].RawValue!=0x321D)
            throw new InvalidOperationException("Authored animation preference store differs.");
        configuration.TryGetGlobalInteger(0x321D,out var before);
        var isolated=new Sys4Vm();isolated.SetGlobalInteger(0x321D,before);
        var end=store.ByteOffset+4+store.Arguments.Count*8;
        isolated.StartRootScript(new Sys4Script(document.Header,new[]{setting,store,
            new Sys4Instruction(end,2,"synthetic-preference-probe-terminal",Array.Empty<Sys4Argument>())},end+4),
            "isolated-CONFIG1-preference-probe");
        if(isolated.StepFrame().StopReason!=Sys4VmStopReason.Completed)
            throw new InvalidOperationException("Authored animation preference fragment failed.");
        configuration.ApplyPreferenceGlobalDataSnapshot(isolated.CapturePreferenceGlobalDataSnapshot());
        session.ReturnToTitle();
    }

    private IEnumerator RunCompactBattleProbe(GameSession candidate,string resultPath,string snapshotPath,List<string> lines)
    {
        var pixelRandom=new System.Random(4017);
        if(Sys4NativePixelKernels.VerifyDivisionForTest()!=65026)
            throw new InvalidOperationException("Native byte-blend division differs from scalar division.");
        lines.Add("native_division=PASS:65026:complete-byte-blend-numerator-domain");
        for(var count=0;count<=17;count++)for(var pattern=0;pattern<6;pattern++)
        {
            var samples=new Color32[count];
            for(var n=0;n<count;n++)samples[n]=new Color32((byte)(pattern==1?n:17),31,127,
                pattern==2?(byte)0:pattern==3?(byte)(n%2==0?0:255):pattern==4&&n==count-1?(byte)0:(byte)255);
            if(pattern==5&&count!=0)samples[0]=new Color32(19,31,127,255);
            var opaque=samples.All(pixel=>pixel.a==255);
            var uniform=count==0||samples.All(pixel=>pixel.r==samples[0].r&&pixel.g==samples[0].g&&
                pixel.b==samples[0].b&&pixel.a==samples[0].a);
            if(!Sys4NativePixelKernels.TryProperties(samples,out var nativeOpaque,out var nativeUniform)||
                nativeOpaque!=opaque||nativeUniform!=uniform)
                throw new InvalidOperationException("Native immutable pixel properties differ from full scalar scan.");
        }
        lines.Add("native_properties=PASS:108:empty-uniform-opaque-transparent-mixed-vector-tail");
        lines.Add($"compose_storage=PASS:{Sys4RenderPreview.VerifyComposeStorageForTest(_vfs!)}:prior-texture-immutable:resize-blacken-reinitialize");
        lines.Add($"glyph_blend=PASS:{Sys4GlyphRasterizer.VerifyBlendProductsForTest()}:coverage-destination-alpha-color");
        for(var pixelCase=0;pixelCase<256;pixelCase++)
        {
            var pixels=new Color32[17*13];
            var color=new Color32((byte)pixelRandom.Next(256),(byte)pixelRandom.Next(256),
                (byte)pixelRandom.Next(256),pixelCase%4==0?(byte)0:pixelCase%4==1?(byte)255:(byte)pixelRandom.Next(256));
            Array.Fill(pixels,color);
            if(pixelCase%4==1)for(var n=0;n<pixels.Length;n++)
                pixels[n]=new Color32((byte)pixelRandom.Next(256),(byte)pixelRandom.Next(256),(byte)pixelRandom.Next(256),255);
            if(pixelCase%4==2)for(var n=0;n<pixels.Length;n++)
                pixels[n]=new Color32((byte)pixelRandom.Next(256),(byte)pixelRandom.Next(256),(byte)pixelRandom.Next(256),
                    n%3==0?(byte)0:n%3==1?(byte)255:(byte)pixelRandom.Next(256));
            var layer=new Sys4LayerRecord(1,1,pixelRandom.Next(-12,12),pixelRandom.Next(-12,12),
                pixelRandom.Next(1,35),pixelRandom.Next(1,30),pixelRandom.Next(-12,12),pixelRandom.Next(-12,12))
                {NativeField30=(pixelCase/4)%4-1,NativeField60Argb=pixelCase%3==0?0xffffffff:
                    unchecked(((uint)pixelRandom.Next()<<1)|(uint)pixelRandom.Next(2))};
            var background=new Color32[31*29];
            for(var n=0;n<background.Length;n++)background[n]=new Color32((byte)n,(byte)(n*17),(byte)(n*113),255);
            var ordinary=Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,1,1,true,background);
            var optimized=Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,1,1,false,background);
            if(!ordinary.SequenceEqual(optimized))throw new InvalidOperationException("Pixel kernel differs from general composition.");
            if(!ordinary.SequenceEqual(Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,1,1,false,background,true)))
                throw new InvalidOperationException("Top-down immutable RGBA differs from bottom-up scalar pixels.");
            foreach(var scale in new[]{0.8f,1.3f,-0.8f})
            {
                if(!Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,scale,scale,true,background).SequenceEqual(
                    Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,scale,scale,false,background)))
                    throw new InvalidOperationException("Scaled uniform sampling/clipping differs.");
                if(!Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,scale,scale,true,background).SequenceEqual(
                    Sys4RenderPreview.BlitScaledForTest(pixels,17,13,layer,31,29,scale,scale,false,background,true)))
                    throw new InvalidOperationException("Top-down scaled RGBA differs from bottom-up scalar pixels.");
            }
            var source=new Color32[background.Length];
            for(var n=0;n<source.Length;n++)source[n]=new Color32((byte)n,(byte)(n*31),(byte)(n*97),
                pixelCase%2==0?(byte)255:n%3==0?(byte)0:n%3==1?(byte)255:(byte)(n*7));
            var blit=new Sys4FieldBlitRecord(0,1,pixelRandom.Next(-20,20),pixelRandom.Next(-20,20),
                pixelRandom.Next(-20,60),pixelRandom.Next(-20,60),pixelRandom.Next(-20,20),pixelRandom.Next(-20,20),
                pixelRandom.Next(-20,60),pixelRandom.Next(-20,60));
            foreach(var alias in new[]{false,true})
                if(!Sys4RenderPreview.BlitFieldForTest(source,background,31,29,blit,alias,true).SequenceEqual(
                    Sys4RenderPreview.BlitFieldForTest(source,background,31,29,blit,alias,false)))
                    throw new InvalidOperationException("FIELD clipping/alias traversal differs.");
        }
        var additiveSource=new Color32[65536];var additiveBackground=new Color32[65536];
        lines.Add($"field_static_prefix=cases{Sys4RenderPreview.VerifyStaticFieldPrefixForTest()}:PASS");
        lines.Add($"layer_prefix_signature=cases{Sys4RenderPreview.VerifyLayerPrefixSignatureForTest()}:PASS");
        lines.Add($"field_bounds=cases{Sys4RenderPreview.VerifyFieldBoundsForTest()}:PASS:conservative:clipping:alias:identity-affine");
        for(var n=0;n<additiveSource.Length;n++)
        {
            var source=(byte)(n>>8);var destination=(byte)n;
            additiveSource[n]=new Color32(source,(byte)(255-source),(byte)(source^128),255);
            additiveBackground[n]=new Color32(destination,(byte)(255-destination),(byte)(destination^128),255);
        }
        var additiveLayer=new Sys4LayerRecord(1,1,0,0,256,256,0,0){NativeField30=1};
        if(!Sys4RenderPreview.BlitScaledForTest(additiveSource,256,256,additiveLayer,256,256,1,1,true,additiveBackground)
            .SequenceEqual(Sys4RenderPreview.BlitScaledForTest(additiveSource,256,256,additiveLayer,256,256,1,1,false,additiveBackground)))
            throw new InvalidOperationException("Opaque additive saturation differs.");
        additiveSource=(Color32[])additiveSource.Clone();
        for(var n=0;n<additiveSource.Length;n++)
        {
            var source=additiveSource[n];source.a=(byte)n;additiveSource[n]=source;
        }
        foreach(var blend in new[]{0,1,-1,2})
        {
            additiveLayer.NativeField30=blend;
            if(!Sys4RenderPreview.BlitScaledForTest(additiveSource,256,256,additiveLayer,256,256,1,1,true,additiveBackground)
                .SequenceEqual(Sys4RenderPreview.BlitScaledForTest(additiveSource,256,256,additiveLayer,256,256,1,1,false,additiveBackground)))
                throw new InvalidOperationException("Untinted alpha blend differs.");
        }
        lines.Add("pixel_kernels=PASS:256:uniform-opaque-translucent:tint:additive:source-destination-clipping:512-field-alias-cases:65536-additive-pairs");
        lines.Add($"native_pixels=available{Sys4NativePixelKernels.Available}:calls{Sys4NativePixelKernels.CallCount}");
        lines.Add($"native_composition_pins=cases{Sys4NativePixelKernels.VerifyCompositionPinsForTest()}:PASS:identity:nesting:return:exception");
        lines.Add($"native_rectangle_fill=cases{Sys4NativePixelKernels.VerifyRectangleFillForTest()}:PASS:all-alpha:clipping:tails:scalar-oracle");
        if(!Sys4NativePixelKernels.Available||Sys4NativePixelKernels.CallCount==0)
            throw new InvalidOperationException("Owned native pixel backend was not exercised in this Windows player.");
        var vm=candidate.Prologue!.Vm;
        var animated=HasArgument("--combat-animated-probe");
        var randomBeforePreparation=vm.RandomState;var drawsBeforePreparation=vm.RandomModuloCount;
        // Production checkpoint Load prepares these shared assets regardless
        // of the authored animation setting. Both probes must use that path.
        var prepare=candidate.PrepareBattleAssetsAsync();
        if(animated)
        {
            _battleMovies=new Sys4PreparedBattleMovieRuntime(vm,_vfs!,
                Path.Combine(Application.streamingAssetsPath,"MovieRuntime","movie_graph_probe.exe"),true,
                Environment.GetCommandLineArgs().Contains("--combat-movie-system-clock"));
            prepare=Task.WhenAll(_battleMovies.PrepareCurrentUnitsAsync(),prepare);
        }
        while(!prepare.IsCompleted)yield return null;
        if(prepare.IsFaulted||prepare.IsCanceled)
        {
            File.WriteAllLines(resultPath,new[]{"FAIL",prepare.Exception?.ToString()??"Battle preparation canceled."});
            Application.Quit(1);yield break;
        }
        if(animated)candidate.AttachMovieRuntime(_battleMovies!);
        // Owned test process remains silent; audio requests still run through
        // actual Unity sources so cache misses cannot hide behind muted movies.
        AudioListener.volume=0;
        if(_audioPresenter==null)throw new InvalidOperationException("Battle audio presenter is missing.");
        _audioPresenter.StopAll();
        yield return _audioPresenter.PrepareCurrentBattle(candidate);
        if(_audioPresenter.LastPreparationError!=null)
            throw new InvalidOperationException(_audioPresenter.LastPreparationError);
        var battlePreparedDecodeCount=_audioPresenter.SuccessfulDecodeCount;
        lines.Add($"battle_audio_readiness=sources{candidate.CurrentBattleSoundSources().Count}:decoded{battlePreparedDecodeCount}:playback_starts{_audioPresenter.PlaybackStartCount}:muted");
        Sys4RenderPreview.PrepareImages(_vfs!,candidate.CurrentBattleImageSources());
        Sys4RenderPreview.PrepareBattleGlyphs(_vfs!,vm);
        Sys4RenderPreview.PrepareFieldReplayStorage(_vfs!,vm,LegacyRenderWidth,LegacyRenderHeight);
        lines.Add($"battle_code_preparation=methods{BattleCodePreparation.MethodCount}:ms{BattleCodePreparation.Milliseconds:0.###}:no-invocation");
        if(vm.RandomState!=randomBeforePreparation||vm.RandomModuloCount!=drawsBeforePreparation)
            throw new InvalidOperationException("Battle readiness executed gameplay RNG.");
        if(vm.TextState.ReadTextSkipEnabled)candidate.ApplyHostEvent(WorkspaceHostEventKind.ToggleSkipAllText);
        if(vm.TextState.AutoMessageEnabled)candidate.ApplyHostEvent(WorkspaceHostEventKind.ToggleAutoMessage);
        Exception? failure=null;var returned=false;var sawScenario=false;var rewardFrames=0;var scenarioFrames=0;
        var captures=new HashSet<string>();var acknowledged=0;var maxWork=0.0;
        var gameplayProfile=HasArgument("--combat-gameplay-profile");
        var gameplayFrames=new List<double>();var gameplaySlowRun=0;var gameplayLongestSlowRun=0;
        var gameplayRenderRevision=int.MinValue;var gameplayEntityRevision=int.MinValue;
        Texture2D? gameplayTarget=null;
        var allocationStart=GC.GetAllocatedBytesForCurrentThread();
        var allocationSample=new byte[65536];GC.KeepAlive(allocationSample);
        var allocationCounterSupported=GC.GetAllocatedBytesForCurrentThread()>allocationStart;
        if(gameplayProfile)lines.Add($"gameplay_allocation_counter=supported{allocationCounterSupported}");
        if(gameplayProfile)
        {
            // Explicit user target for this representative workload probe only.
            // High-frame-rate authored-wait validation remains a separate gate.
            QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
            // Readiness uses reached state only. No speculative execution/RNG.
            var ready=Sys4RenderPreview.Compose(_vfs!,vm.RenderState,LegacyRenderWidth,LegacyRenderHeight,
                vm.SceneEntityState,vm.FieldRenderState);
            gameplayTarget=ready.Texture;
            gameplayRenderRevision=vm.RenderState.Revision;gameplayEntityRevision=vm.SceneEntityState.DirtyMarkCount;
        }
        var displayWall=System.Diagnostics.Stopwatch.StartNew();long priorDisplayWall=0;
        var combatUnspentMilliseconds=0;
        var resolver=vm.ExternalScriptResolver!;
        var textureResolver=vm.TextureDimensionsResolver!;
        var textureMilliseconds=0.0;var textureCalls=0;
        var opcodeTicks=new Dictionary<uint,long>();var opcodeCounts=new Dictionary<uint,int>();
        long instructionStarted=0;uint measuredOpcode=0;
        Action<Sys4VmInstructionEvent> beforeInstruction=ev=>{measuredOpcode=ev.Instruction.Opcode;
            instructionStarted=System.Diagnostics.Stopwatch.GetTimestamp();};
        Action<Sys4VmInstructionEvent> afterInstruction=ev=>{var ticks=System.Diagnostics.Stopwatch.GetTimestamp()-instructionStarted;
            opcodeTicks.TryGetValue(measuredOpcode,out var total);opcodeTicks[measuredOpcode]=total+ticks;
            opcodeCounts.TryGetValue(measuredOpcode,out var count);opcodeCounts[measuredOpcode]=count+1;};
        var profileOpcodes=Environment.GetCommandLineArgs().Contains("--combat-cost-profile");
        vm.ProfileFrameCosts=Environment.GetCommandLineArgs().Contains("--combat-frame-profile");
        if(profileOpcodes){vm.BeforeInstruction+=beforeInstruction;vm.AfterInstruction+=afterInstruction;}
        vm.TextureDimensionsResolver=resource=>
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();var dimensions=textureResolver(resource);watch.Stop();
            textureMilliseconds+=watch.Elapsed.TotalMilliseconds;textureCalls++;
            return dimensions;
        };
        vm.ExternalScriptResolver=resource=>
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();var resolved=resolver(resource);watch.Stop();
            if(watch.Elapsed.TotalMilliseconds>1)
                lines.Add($"compact_resolve={resolved.LogicalId}:ms{watch.Elapsed.TotalMilliseconds:0.###}");
            return resolved;
        };
        var directory=Path.GetDirectoryName(snapshotPath)!;
        var temporalProbe=HasArgument("--combat-presentation-probe");
        if(temporalProbe&&gameplayProfile)throw new InvalidOperationException("Temporal diagnostic captures cannot run in gameplay performance profiles.");
        var temporalPixels=temporalProbe?new byte[72][]:Array.Empty<byte[]>();
        for(var index=0;index<temporalPixels.Length;index++)temporalPixels[index]=new byte[checked(LegacyRenderWidth*LegacyRenderHeight*4)];
        var temporalRows=new List<string>();var temporalCount=0;ulong? temporalOrigin=null;ulong temporalNext=0;
        Texture2D? temporalTarget=null;
        void CaptureTemporal(int frame)
        {
            if(!temporalProbe||temporalCount>=temporalPixels.Length)return;
            var owner=candidate.Prologue!.VmTrace.ActiveScriptName;
            if(owner!="FIELD.BIN"&&owner!="BTL.BIN")return;
            var now=vm.TimerState.VirtualTimeMilliseconds;
            if(now<temporalNext)return;
            temporalOrigin??=now;temporalNext=now+(temporalCount<40?50ul:100ul);
            var composed=Sys4RenderPreview.Compose(_vfs!,vm.RenderState,LegacyRenderWidth,LegacyRenderHeight,
                vm.SceneEntityState,vm.FieldRenderState,presentationTarget:temporalTarget);
            temporalTarget=composed.Texture;
            temporalTarget.GetRawTextureData<byte>().CopyTo(temporalPixels[temporalCount]);
            // Authored participants index HP/SP/FS table545DA with stride3.
            // Reading table base reports unit0, not the selected actor.
            vm.TryGetGlobalInteger(0xF29C8,out var enemyUnit);vm.TryGetGlobalInteger(0xF29C9,out var playerUnit);
            vm.TryGetGlobalInteger(unchecked(0x545DAu+(uint)(enemyUnit*3)),out var enemyHp);
            vm.TryGetGlobalInteger(unchecked(0x545DAu+(uint)(playerUnit*3)),out var playerHp);
            temporalRows.Add($"frame={frame}:sample={temporalCount}:clock={now}:relative_ms={now-temporalOrigin.Value}:owner={owner}:offset=0x{candidate.Prologue!.VmTrace.ResumeByteOffset:X}:enemy_unit={enemyUnit}:enemy_hp={enemyHp}:player_unit={playerUnit}:player_hp={playerHp}:movie_loads={_battleMovies?.LoadCount??0}:movie_eofs={_battleMovies?.EofCount??0}:missing_layers={composed.MissingLayerCount}");
            foreach(var missing in composed.MissingLayers)
                temporalRows.Add($"sample={temporalCount}:missing={missing}");
            foreach(var texture in vm.RenderState.Textures)
                if(texture.Id>=192&&texture.Id<=197)
                    temporalRows.Add($"sample={temporalCount}:surface={texture.Id}:source={texture.SourceId}:size={texture.Width},{texture.Height}:load_mode={texture.LoadMode}:generation={texture.Generation}:movie_pixels={texture.MoviePixels!=null}");
            foreach(var layer in vm.RenderState.Layers)
                if(layer.LayerId>=52000&&layer.LayerId<52200||layer.LayerId==90000)
                {
                    vm.SceneEntityState.TryGetEffectiveTranslation(layer.LayerId,out var translation);
                    var transforming=vm.SceneEntityState.TryGetTransform(layer.LayerId,out var transform)&&transform.NativeFlag2;
                    temporalRows.Add($"sample={temporalCount}:object={layer.LayerId}:texture={layer.TextureId}:flags={layer.NativeFlags:X}:rect={layer.X},{layer.Y},{layer.Width},{layer.Height}:position={layer.OffsetX},{layer.OffsetY}:argb={layer.PresentationArgb:X8}:translation_bits={translation.X},{translation.Y},{translation.Z}:transforming={transforming}");
                }
            temporalCount++;
        }
        void Capture(string stage)
        {
            if(!captures.Add(stage))return;
            if(gameplayProfile){lines.Add($"gameplay_stage={stage}");return;}
            var collectTimings=Sys4RenderPreview.CollectTimings;
            Sys4RenderPreview.CollectTimings=true;
            var composed=Sys4RenderPreview.Compose(_vfs!,vm.RenderState,LegacyRenderWidth,LegacyRenderHeight,
                vm.SceneEntityState,vm.FieldRenderState);
            Sys4RenderPreview.CollectTimings=collectTimings;
            lines.Add($"compact_composition={stage}:total_ms{Sys4RenderPreview.LastTotalMilliseconds:0.###}:field_ms{Sys4RenderPreview.LastFieldMilliseconds:0.###}:layers_ms{Sys4RenderPreview.LastLayerMilliseconds:0.###}:committed_ms{Sys4RenderPreview.LastCommittedMilliseconds:0.###}:decode_ms{Sys4RenderPreview.LastGeneralDecodeMilliseconds:0.###}:text_ms{Sys4RenderPreview.LastTextTextureMilliseconds:0.###}:before_field_ms{Sys4RenderPreview.LastBeforeFieldMilliseconds:0.###}:upload_ms{Sys4RenderPreview.LastUploadMilliseconds:0.###}");
            foreach(var cost in Sys4RenderPreview.LastLayerCosts)lines.Add($"composition_layer={stage}:{cost}");
            lines.Add($"field_static_prefix={stage}:cached_operations{Sys4RenderPreview.LastStaticFieldOperations}:total{vm.FieldRenderState.DrawOperations.Count}");
            lines.Add($"composition_layer_parts={stage}:rendered{composed.RenderedLayerCount}:kernel_ms{Sys4RenderPreview.LastLayerKernelMilliseconds:0.###}:transform_ms{Sys4RenderPreview.LastLayerTransformMilliseconds:0.###}:identity{Sys4RenderPreview.LastIdentityBlits}:affine{Sys4RenderPreview.LastAffineBlits}");
            lines.Add($"field_cache=PASS:{stage}:fresh_surfaces{Sys4RenderPreview.VerifyFieldReplayCacheForTest(vm.RenderState,vm.FieldRenderState)}");
            lines.Add($"text_bounds=PASS:{stage}:surfaces{Sys4RenderPreview.VerifyTextBoundsForTest(vm.RenderState)}");
            lines.Add($"text_cache=PASS:{stage}:fresh_surfaces{Sys4RenderPreview.VerifyTextSurfaceCacheForTest(vm.RenderState)}");
            var prefixPolicy=Sys4RenderPreview.UseFieldPrefixCache;
            try
            {
                Sys4RenderPreview.UseFieldPrefixCache=false;
                var fresh=Sys4RenderPreview.Compose(_vfs!,vm.RenderState,LegacyRenderWidth,LegacyRenderHeight,
                    vm.SceneEntityState,vm.FieldRenderState);
                try
                {
                    if(!fresh.Texture.GetPixels32().SequenceEqual(composed.Texture.GetPixels32()))
                        throw new InvalidOperationException("FIELD prefix cache differs from complete fresh layer composition.");
                    lines.Add($"field_prefix=PASS:{stage}:all-pixels-with-caching-disabled");
                }
                finally{Destroy(fresh.Texture);}
            }
            finally{Sys4RenderPreview.UseFieldPrefixCache=prefixPolicy;}
            try
            {
                var bytes=composed.Texture.EncodeToPNG();File.WriteAllBytes(Path.Combine(directory,stage+".png"),bytes);
                lines.Add($"compact_capture={stage}:sha256{Sha256(bytes)}:game-owned-composition");
            }
            finally{Destroy(composed.Texture);}
        }
        for(var frame=0;frame<1200;frame++)
        {
            try
            {
                var displayNow=displayWall.ElapsedMilliseconds;
                var displayMilliseconds=animated?Math.Max(1,Math.Min(100,(int)(displayNow-priorDisplayWall))):16;
                priorDisplayWall=displayNow;
                var owner=candidate.Prologue.VmTrace.ActiveScriptName;
                if(CombatHostClock.OwnsClock(owner))displayMilliseconds+=combatUnspentMilliseconds;
                combatUnspentMilliseconds=0;
                var reward=owner=="REWARD.BIN";if(reward)rewardFrames++;
                var scenario=owner=="SC4500.BIN";if(scenario){sawScenario=true;scenarioFrames++;}
                var confirm=scenario&&vm.TextState.MessageAcknowledgementPending&&scenarioFrames%5==0;
                var input=new Sys4InputSnapshot(true,frame is >=5 and <10 || confirm,
                    reward&&rewardFrames is >=5 and <10,false,500,450,
                    triggeredActionMask:confirm?1u<<4:0);
                var beforeAcknowledgements=vm.TextState.MessageAcknowledgementCount;
                var instructionsBefore=candidate.Prologue.VmTrace.ExecutedInstructionCount;
                textureMilliseconds=0;textureCalls=0;
                opcodeTicks.Clear();opcodeCounts.Clear();
                var nativeInstructionsBefore=vm.NativeIntegerInstructionCount;
                var nativeCallsBefore=vm.NativeIntegerCallCount;var nativeEmptyBefore=vm.NativeIntegerEmptyCallCount;
                var watch=System.Diagnostics.Stopwatch.StartNew();
                var allocatedBefore=gameplayProfile?GC.GetAllocatedBytesForCurrentThread():0;
                var collectionsBefore=gameplayProfile?GC.CollectionCount(0):0;
                var composeWork=0.0;
                var managerTicks=vm.ProfileManagerTicks;var kernelTicks=vm.ProfileInstructionTicks;
                var combatClockBefore=vm.TimerState.VirtualTimeMilliseconds;
                var result=candidate.Tick(input);
                ImmediatePresentationWork.Drain(candidate,input,true,ref result);
                if(ForecastHostClock.OwnsClock(owner))ForecastHostClock.AdvanceMilliseconds(candidate,input,displayMilliseconds-1,ref result);
                else if(CombatHostClock.OwnsClock(owner))CombatHostClock.AdvanceMilliseconds(candidate,input,
                    CombatHostClock.RemainingMilliseconds(displayMilliseconds,combatClockBefore,vm.TimerState.VirtualTimeMilliseconds),ref result,
                    out combatUnspentMilliseconds);
                else if(owner=="FIELD.BIN"||vm.ActiveNativeContextId!=null)
                    AdvanceFieldHostMilliseconds(candidate,input,displayMilliseconds-1,ref result);
                ImmediatePresentationWork.Drain(candidate,input,true,ref result);
                _audioPresenter.Synchronize(vm,candidate.RegisteredSceneSafety);
                if(_audioPresenter.SuccessfulDecodeCount!=battlePreparedDecodeCount||_audioPresenter.DecodeFailureCount!=0)
                    throw new InvalidOperationException("Battle audio request decoded a cold asset or failed during gameplay.");
                if(gameplayProfile&&(vm.RenderState.Revision!=gameplayRenderRevision||
                    vm.SceneEntityState.DirtyMarkCount!=gameplayEntityRevision))
                {
                    var composeStart=System.Diagnostics.Stopwatch.GetTimestamp();
                    var collect=Sys4RenderPreview.CollectTimings;
                    Sys4RenderPreview.CollectTimings=vm.ProfileFrameCosts;
                    var composed=Sys4RenderPreview.Compose(_vfs!,vm.RenderState,LegacyRenderWidth,LegacyRenderHeight,
                        vm.SceneEntityState,vm.FieldRenderState,presentationTarget:gameplayTarget);
                    Sys4RenderPreview.CollectTimings=collect;
                    if(gameplayTarget!=null&&!ReferenceEquals(gameplayTarget,composed.Texture))Destroy(gameplayTarget);
                    gameplayTarget=composed.Texture;
                    gameplayRenderRevision=vm.RenderState.Revision;
                    gameplayEntityRevision=vm.SceneEntityState.DirtyMarkCount;
                    composeWork=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-composeStart)/System.Diagnostics.Stopwatch.Frequency;
                }
                watch.Stop();maxWork=Math.Max(maxWork,watch.Elapsed.TotalMilliseconds);
                if(gameplayProfile)
                {
                    gameplayFrames.Add(watch.Elapsed.TotalMilliseconds);
                    gameplaySlowRun=watch.Elapsed.TotalMilliseconds>16.67?gameplaySlowRun+1:0;
                    gameplayLongestSlowRun=Math.Max(gameplayLongestSlowRun,gameplaySlowRun);
                    if(watch.Elapsed.TotalMilliseconds>16.67)
                        lines.Add($"gameplay_slow_frame={frame}:from{owner}:to{result.Trace.ActiveScriptName}:ms{watch.Elapsed.TotalMilliseconds:0.###}:compose_ms{composeWork:0.###}:allocated_bytes{(allocationCounterSupported?(GC.GetAllocatedBytesForCurrentThread()-allocatedBefore).ToString():"unsupported")}:collections{GC.CollectionCount(0)-collectionsBefore}:includes-VM-composition-upload");
                }
                if(vm.ProfileFrameCosts&&(watch.Elapsed.TotalMilliseconds>16.67||composeWork>8))
                {
                    lines.Add($"compact_frame_components={frame}:managers_ms{1000.0*(vm.ProfileManagerTicks-managerTicks)/System.Diagnostics.Stopwatch.Frequency:0.###}:instructions_ms{1000.0*(vm.ProfileInstructionTicks-kernelTicks)/System.Diagnostics.Stopwatch.Frequency:0.###}");
                    lines.Add($"gameplay_composition_components={frame}:field_ms{Sys4RenderPreview.LastFieldMilliseconds:0.###}:layers_ms{Sys4RenderPreview.LastLayerMilliseconds:0.###}:committed_ms{Sys4RenderPreview.LastCommittedMilliseconds:0.###}:decode_ms{Sys4RenderPreview.LastGeneralDecodeMilliseconds:0.###}:text_ms{Sys4RenderPreview.LastTextTextureMilliseconds:0.###}:upload_ms{Sys4RenderPreview.LastUploadMilliseconds:0.###}:static_prefix{Sys4RenderPreview.LastStaticFieldOperations}:reason{Sys4RenderPreview.LastStaticFieldReuse}");
                    lines.Add($"gameplay_layer_components={frame}:kernel_ms{Sys4RenderPreview.LastLayerKernelMilliseconds:0.###}:transform_ms{Sys4RenderPreview.LastLayerTransformMilliseconds:0.###}:prefix_validation_ms{Sys4RenderPreview.LastPrefixValidationMilliseconds:0.###}:prefix_capture_ms{Sys4RenderPreview.LastPrefixCaptureMilliseconds:0.###}:mode7_ms{Sys4RenderPreview.LastMode7Milliseconds:0.###}:identity{Sys4RenderPreview.LastIdentityBlits}:affine{Sys4RenderPreview.LastAffineBlits}");
                    foreach(var cost in Sys4RenderPreview.LastLayerCosts)lines.Add($"gameplay_layer_cost={frame}:{cost}");
                    foreach(var cost in Sys4RenderPreview.LastDecodeCosts)lines.Add($"gameplay_decode_cost={frame}:{cost}");
                    lines.Add($"gameplay_glyph_cache_misses={frame}:{Sys4RenderPreview.LastGlyphCacheMisses}");
                    foreach(var cost in Sys4RenderPreview.LastFieldReplayCosts)lines.Add($"gameplay_field_replay_cost={frame}:{cost}");
                }
                if(watch.Elapsed.TotalMilliseconds>16.67)
                    lines.Add($"gameplay_integer_kernel_frame={frame}:instructions{vm.NativeIntegerInstructionCount-nativeInstructionsBefore}:calls{vm.NativeIntegerCallCount-nativeCallsBefore}:empty{vm.NativeIntegerEmptyCallCount-nativeEmptyBefore}");
                if(watch.Elapsed.TotalMilliseconds>16.67)
                    lines.Add($"compact_slow_frame={frame}:from{owner}:to{result.Trace.ActiveScriptName}:offset0x{result.Trace.StopByteOffset:X}:instructions{result.Trace.ExecutedInstructionCount-instructionsBefore}:ms{watch.Elapsed.TotalMilliseconds:0.###}");
                if(textureMilliseconds>1)
                    lines.Add($"compact_texture_headers={frame}:calls{textureCalls}:ms{textureMilliseconds:0.###}");
                if(watch.Elapsed.TotalMilliseconds>16.67)
                    foreach(var cost in opcodeTicks.OrderByDescending(p=>p.Value).Take(8))
                        lines.Add($"compact_opcode_cost={frame}:0x{cost.Key:X}:calls{opcodeCounts[cost.Key]}:ms{1000.0*cost.Value/System.Diagnostics.Stopwatch.Frequency:0.###}");
                var consumed=vm.TextState.MessageAcknowledgementCount-beforeAcknowledgements;
                if(consumed>1)throw new InvalidOperationException("One display-frame input acknowledged multiple tutorial messages.");
                acknowledged+=consumed;
                if(result.Status==GameTickStatus.Terminal || result.Trace.StopReason==Sys4VmStopReason.StepLimit)
                    throw new InvalidOperationException($"Compact player frontier: {result.Reason}/{result.Trace.ActiveScriptName}/0x{result.Trace.StopByteOffset:X}.");
                CaptureTemporal(frame);
                if(result.Trace.ActiveScriptName=="BTL.BIN")
                {
                    Capture("compact-entry");vm.TryGetGlobalInteger(0x545F8,out var targetHp);
                    if(targetHp<12)Capture("compact-result");
                }
                if(result.Trace.ActiveScriptName=="REWARD.BIN")Capture("compact-reward");
                if(animated&&frame%60==0)
                    Debug.Log($"ANIMATED_PROGRESS frame={frame} owner={result.Trace.ActiveScriptName} offset=0x{result.Trace.StopByteOffset:X} clock={vm.TimerState.VirtualTimeMilliseconds} loads={_battleMovies!.LoadCount} starts={_battleMovies.RunCount} eof={_battleMovies.EofCount} pending={_battleMovies.HasPendingHostWork}");
                if(animated&&_battleMovies!.PublishedFrameCount>=10&&result.Trace.ActiveScriptName=="BTL.BIN")Capture("animated-pictures");
                if(sawScenario&&result.Trace.ActiveScriptName=="FIELD.BIN"&&result.Trace.StopOpcode==0xC8&&
                    result.Trace.StopByteOffset==0x5284&&result.Trace.ExternalScriptDepth==0&&vm.ActiveNativeContextId==null)
                {
                    Capture("compact-return");returned=true;
                    lines.Add($"compact_return=frame{frame}:FIELD.BIN:0x5284:external_depth0:native_context_none");
                    break;
                }
            }
            catch(Exception exception){failure=exception;break;}
            if(animated&&!gameplayProfile)yield return new WaitForSecondsRealtime(0.016f); // Diagnostic probe pacing only.
            else yield return null;
        }
        if(failure==null&&!returned)failure=new TimeoutException("Compact battle did not return within bounded display frames.");
        if(temporalTarget!=null)Destroy(temporalTarget);
        if(temporalProbe)
        {
            var target=new Texture2D(LegacyRenderWidth,LegacyRenderHeight,TextureFormat.RGBA32,false,false);
            try
            {
                for(var index=0;index<temporalCount;index++)
                {
                    target.LoadRawTextureData(temporalPixels[index]);target.Apply(false,false);
                    var bytes=target.EncodeToPNG();File.WriteAllBytes(Path.Combine(directory,$"presentation-{index:D3}.png"),bytes);
                    temporalRows.Add($"sample={index}:png_sha256={Sha256(bytes)}");
                }
                File.WriteAllLines(Path.Combine(directory,"presentation-timeline.txt"),temporalRows);
                lines.Add($"presentation_timeline=samples{temporalCount}:full-logical-viewport:muted:diagnostic-only:PNG-after-route");
            }
            finally{Destroy(target);}
        }
        if(gameplayTarget!=null)Destroy(gameplayTarget);
        vm.ExternalScriptResolver=resolver;
        vm.TextureDimensionsResolver=textureResolver;
        if(profileOpcodes){vm.BeforeInstruction-=beforeInstruction;vm.AfterInstruction-=afterInstruction;}
        if(failure==null)
        {
            var save=Path.Combine(WorkspaceSaveService.SaveDirectory,$"COMPACTPLAYER-{Guid.NewGuid():N}.KPS");
            try
            {
                if(!captures.Contains("compact-reward")||acknowledged==0)
                    throw new InvalidOperationException("Reward/tutorial presentation was not exercised.");
                var globals=vm.CaptureGlobalDataSnapshot().Integers;
                WorkspaceSaveService.Save(candidate,_vfs!,save);
                var restored=CreateSession(_vfs!);
                WorkspaceSaveService.Load(restored,_vfs!,save);
                if(restored.Prologue!.Vm.RandomState!=vm.RandomState ||
                    !globals.OrderBy(p=>p.Key).SequenceEqual(restored.Prologue.Vm.CaptureGlobalDataSnapshot().Integers.OrderBy(p=>p.Key)))
                    throw new InvalidOperationException("Compact player save replay diverged with matching configuration.");
                lines.Add($"compact_dialogue=acknowledgements{acknowledged}:one-per-input:text-not-logged-or-captured");
                lines.Add($"compact_frame_work_max_ms={maxWork:0.###}");
        lines.Add($"compact_rng=state{vm.RandomState}:draws{vm.RandomModuloCount}");
        lines.Add($"integer_kernel=available{Sys4NativeIntegerKernel.Available}:instructions{vm.NativeIntegerInstructionCount}:calls{vm.NativeIntegerCallCount}:empty{vm.NativeIntegerEmptyCallCount}:observer-probe-wait-guards");
        foreach(var stop in vm.NativeIntegerStopCounts.OrderByDescending(item=>item.Value).Take(12))
            lines.Add($"integer_kernel_stop=0x{stop.Key:X}:calls{stop.Value}");
                lines.Add("compact_save=PASS:savev4:fresh-unconfigured-session:all-integer-cells-and-RNG");
                if(gameplayProfile)
                {
                    var ordered=gameplayFrames.OrderBy(value=>value).ToArray();
                    var over=ordered.Count(value=>value>16.67);
                    lines.Add($"gameplay_budget=16.67:frames{ordered.Length}:median_ms{ordered[ordered.Length/2]:0.###}:p95_ms{ordered[(ordered.Length-1)*95/100]:0.###}:max_ms{ordered[ordered.Length-1]:0.###}:over_budget{over}:longest_slow_run{gameplayLongestSlowRun}:setup-capture-save-replay-excluded");
                    // Sustained stalls fail automatically; isolated spikes remain
                    // explicit measurements requiring repetition/visible attribution.
                    if(gameplayLongestSlowRun>=2)
                        throw new InvalidOperationException("Repeatable consecutive gameplay frames exceeded16.67ms.");
                }
                lines.Add(animated?"battle_scope=actual-unchanged-BTL:animations-on:muted-agent-proof":"compact_scope=actual-unchanged-BTL:animations-off");
                if(animated){lines.Add($"movie_runtime=loads{_battleMovies!.LoadCount}:starts{_battleMovies.RunCount}:eofs{_battleMovies.EofCount}:frames{_battleMovies.PublishedFrameCount}:journal{candidate.MovieJournal.Count}");lines.AddRange(_battleMovies.TimingEvidence);}
            }
            catch(Exception exception){failure=exception;}
            finally{if(File.Exists(save))File.Delete(save);}
        }
        File.WriteAllLines(resultPath,failure==null?lines:new[]{"FAIL",failure.ToString()}.Concat(lines.Skip(1)));
        if(animated&&_battleMovies!=null)
        {
            var retire=_battleMovies.RetireAsync();while(!retire.IsCompleted)yield return null;
            if(retire.IsFaulted){File.AppendAllText(resultPath,retire.Exception!.ToString());failure=retire.Exception;}
        }
        Application.Quit(failure==null?0:1);
    }

    private IEnumerator RunWorkspaceLiveFrameProbe()
    {
        yield return null;
        var resultPath = ArgumentValue("--test-result");
        if (string.IsNullOrWhiteSpace(resultPath) || _vfs == null)
        {
            Application.Quit(1);
            yield break;
        }
        var candidate = CreateSession(_vfs);
        WorkspaceSaveService.LoadQuick(candidate, _vfs);
        _session = candidate;
        ShowVmRenderPreview();
        const int sampleFrames = 120;
        var frameWatch = System.Diagnostics.Stopwatch.StartNew();
        var deltaSum = 0f;
        var deltaMaximum = 0f;
        for (var frame = 0; frame < sampleFrames; frame++)
        {
            yield return null;
            deltaSum += Time.unscaledDeltaTime;
            deltaMaximum = Math.Max(deltaMaximum, Time.unscaledDeltaTime);
        }
        frameWatch.Stop();
        File.WriteAllLines(resultPath, new[]
        {
            "PASS", $"frames={sampleFrames}",
            $"wall_ms={frameWatch.Elapsed.TotalMilliseconds:0.###}",
            $"average_frame_ms={frameWatch.Elapsed.TotalMilliseconds / sampleFrames:0.###}",
            $"unity_average_delta_ms={deltaSum * 1000 / sampleFrames:0.###}",
            $"unity_max_delta_ms={deltaMaximum * 1000:0.###}",
            $"script={candidate.Prologue?.VmTrace.ActiveScriptName}",
            $"offset=0x{candidate.Prologue?.VmTrace.StopByteOffset:X}"
        });
        Application.Quit(0);
    }

    private void ClearVmRenderPreview()
    {
        _showVmRenderPreview = false;
        _suppressVmInputUntilMouseRelease = false;
        _suppressVmInputFrames = 0;
        _aimPhysicalClickArmed = false;
        _aimReturnDrainPending = false;
        if (_vmRenderPreview != null)
            Destroy(_vmRenderPreview.Texture);
        if (_appendixBackgroundPreview != null)
            Destroy(_appendixBackgroundPreview.Texture);
        if (_transitionSourcePreview != null)
            Destroy(_transitionSourcePreview);
        _vmRenderPreview = null;
        _appendixBackgroundPreview = null;
        _transitionSourcePreview = null;
        _vmRenderRevision = -1;
        _vmSceneEntityRevision = -1;
    }

    private void SuppressVmInputAfterHostControl()
    {
        _suppressVmInputUntilMouseRelease = true;
        _suppressVmInputFrames = 3;
        _leftMouseReleaseArmed = false;
        _rightMouseReleaseArmed = false;
        _aimPhysicalClickArmed = false;
        _aimReturnDrainPending = false;
    }

    private static bool IsVmHostOverlayPosition(int cursorX, int cursorY) =>
        cursorX >= 20 && cursorX <= 620 && cursorY >= 20 && cursorY <= 270;

    private static bool IsVmDiagnosticsTogglePosition(int cursorX, int cursorY) =>
        cursorX >= 20 && cursorX <= 170 && cursorY >= 20 && cursorY <= 48;

    private static bool IsVmMessageControlPosition(int cursorX, int cursorY, bool messagePending) =>
        messagePending && cursorX >= 769 && cursorX <= 924 && cursorY >= 405 && cursorY <= 430;

    private static Sys4InputSnapshot SuppressVmActions(Sys4InputSnapshot input) =>
        new(input.IsAvailable, false, false, input.SwapMouseButtons,
            input.CursorX, input.CursorY, 0, 0);

    private static Sys4InputSnapshot WithoutHostPointerInput(Sys4InputSnapshot input) =>
        new(input.IsAvailable, false, false, input.SwapMouseButtons,
            input.CursorX, input.CursorY, input.HeldActionMask, input.TriggeredActionMask,
            input.WheelDelta);

    private static Sys4InputSnapshot WithoutPhysicalMouseButtons(Sys4InputSnapshot input) =>
        new(input.IsAvailable, false, false, input.SwapMouseButtons,
            input.CursorX, input.CursorY, input.HeldActionMask,
            input.TriggeredActionMask);

    private static Sys4InputSnapshot RouteGameplayInput(Sys4InputSnapshot input,
        bool nativePhysicalMouseLifecycle) =>
        nativePhysicalMouseLifecycle ? input : WithoutPhysicalMouseButtons(input);

    private static Sys4InputSnapshot RouteEushullyRoomInput(Sys4InputSnapshot input,
        bool protectedMessagePending, bool physicalLeftRelease) =>
        protectedMessagePending && physicalLeftRelease ? WithConfirmAction(input) : input;

    private static Sys4InputSnapshot WithConfirmAction(Sys4InputSnapshot input) =>
        new(input.IsAvailable, input.PhysicalLeftButtonDown, input.PhysicalRightButtonDown,
            input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask | (1u << 4), input.TriggeredActionMask | (1u << 4));

    private static Sys4InputSnapshot WithMouseConfirmAction(Sys4InputSnapshot input, bool rightButton) =>
        new(input.IsAvailable,
            input.PhysicalLeftButtonDown || !rightButton,
            input.PhysicalRightButtonDown || rightButton,
            input.SwapMouseButtons, input.CursorX, input.CursorY,
            input.HeldActionMask | (1u << 4), input.TriggeredActionMask | (1u << 4));

    private static int WarmVmHoverBeforeConfirm(GameSession session, Sys4InputSnapshot input, int budget = 64)
    {
        if ((input.TriggeredActionMask & (1u << 4)) == 0 || session.Prologue == null ||
            session.Prologue.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
            session.Prologue.VmTrace.ActiveScriptName != "root" ||
            !session.Prologue.Vm.TryGetLocalInteger(0x3F7, out var selected) || selected >= 0)
            return 0;

        var warmedFrames = 0;
        var movementOnly = SuppressVmActions(input);
        while (selected < 0 && budget-- > 0 &&
               session.Prologue.VmTrace.StopReason == Sys4VmStopReason.Waiting)
        {
            session.Tick(movementOnly);
            warmedFrames++;
            session.Prologue.Vm.TryGetLocalInteger(0x3F7, out selected);
        }
        return warmedFrames;
    }

    private void RefreshVmRenderPreviewIfChanged()
    {
        if (!_showVmRenderPreview || _vfs == null || _session?.Prologue == null ||
            (_session.Prologue.Vm.RenderState.Revision == _vmRenderRevision &&
             _session.Prologue.Vm.SceneEntityState.DirtyMarkCount == _vmSceneEntityRevision))
            return;
        var old = _vmRenderPreview;
        _vmRenderPreview = Sys4RenderPreview.Compose(_vfs, _session.Prologue.Vm.RenderState,
            LegacyRenderWidth, LegacyRenderHeight, _session.Prologue.Vm.SceneEntityState,
            _session.Prologue.Vm.FieldRenderState, null, null, -1,
            _session.RegisteredSceneSafety.ShouldBlackenCg(_session.Prologue.Vm),presentationTarget:old?.Texture);
        _vmRenderRevision = _session.Prologue.Vm.RenderState.Revision;
        _vmSceneEntityRevision = _session.Prologue.Vm.SceneEntityState.DirtyMarkCount;
        if(HasArgument("--vm-render-log"))
            Debug.Log($"VM_RENDER_REFRESH revision={_vmRenderRevision} atomic={_session.Prologue.Vm.RenderState.AtomicUpdateDepth} ends={_session.Prologue.Vm.RenderState.EndCount} entity_revision={_vmSceneEntityRevision} sources={string.Join("|", _vmRenderPreview.Sources)} entity_positions={string.Join("|", _vmRenderPreview.EntityPositions)} rendered_layers={_vmRenderPreview.RenderedLayerCount} missing_layers={_vmRenderPreview.MissingLayerCount} missing={string.Join("|", _vmRenderPreview.MissingLayers)}");
        if (old != null && !ReferenceEquals(old.Texture,_vmRenderPreview.Texture))
            Destroy(old.Texture);
    }

    private void CaptureTransitionPresentationSource(int transitionCountBeforeTick)
    {
        var transitionState = _session?.Prologue?.Vm.TransitionState;
        if (transitionState == null || transitionState.TransitionCount == transitionCountBeforeTick ||
            transitionState.Current == null || transitionState.Current.Immediate || _vmRenderPreview == null)
            return;
        if (_transitionSourcePreview != null)
            Destroy(_transitionSourcePreview);
        var source = _vmRenderPreview.Texture;
        _transitionSourcePreview = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, false)
        {
            name = "SYS4 transition source",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        _transitionSourcePreview.SetPixels32(source.GetPixels32());
        _transitionSourcePreview.Apply(false, false);
        _loggedTransitionPresentationStep = -1;
        Debug.Log($"VM_TRANSITION_PRESENTATION_BEGIN opcode=0x{transitionState.Current.Opcode:X} duration={transitionState.Current.DurationTicks}");
    }

    private void DrawVmTransitionPresentation(Rect stage)
    {
        var transitionState = _session?.Prologue?.Vm.TransitionState;
        if (transitionState?.Current == null || transitionState.Current.Immediate ||
            !transitionState.IsBlocking || _transitionSourcePreview == null)
            return;
        var duration = Mathf.Max(1, transitionState.Current.DurationTicks);
        var progress = Mathf.Clamp01(transitionState.ElapsedTicks / (float)duration);
        if (_loggedTransitionPresentationStep != transitionState.ElapsedTicks)
        {
            _loggedTransitionPresentationStep = transitionState.ElapsedTicks;
            Debug.Log($"VM_TRANSITION_PRESENTATION_FRAME step={transitionState.ElapsedTicks}/{duration} phase={(progress < 0.5f ? "out" : "in")}");
        }
        if (progress < 0.5f)
        {
            GUI.DrawTexture(stage, _transitionSourcePreview, ScaleMode.StretchToFill, false);
            GUI.color = new Color(1f, 1f, 1f, progress * 2f);
            GUI.DrawTexture(stage, Texture2D.blackTexture, ScaleMode.StretchToFill, false);
        }
        else
        {
            GUI.color = new Color(1f, 1f, 1f, (1f - progress) * 2f);
            GUI.DrawTexture(stage, Texture2D.blackTexture, ScaleMode.StretchToFill, false);
        }
        GUI.color = Color.white;
    }

    private void DrawSprite(Rect destination, SpriteRegion source, float scale, Vector2 origin)
    {
        if (_sprites == null)
            return;
        var uv = new Rect(
            source.X / (float)_sprites.width,
            (_sprites.height - source.Y - source.Height) / (float)_sprites.height,
            source.Width / (float)_sprites.width,
            source.Height / (float)_sprites.height);
        GUI.DrawTextureWithTexCoords(ScaleRect(destination, scale, origin), _sprites, uv, true);
    }

    private IEnumerator RunAutomatedTest()
    {
        yield return null;
        yield return new WaitForEndOfFrame();

        var failures = new List<string>();
        TestPreTitleFlow(failures);
        TestLegacyGamepadDetection(failures);
        TestEushullyRoomOverview(failures);
        if (!AssetsLoaded)
            failures.Add(_loadError ?? "Title assets failed to load.");
        if (_background != null && (_background.width != 1024 || _background.height != 576))
            failures.Add($"Unexpected background size: {_background.width}x{_background.height}.");
        if (_sprites != null && (_sprites.width != 720 || _sprites.height != 700))
            failures.Add($"Unexpected sprite-sheet size: {_sprites.width}x{_sprites.height}.");
        if (_disclaimer != null && (_disclaimer.width != 1024 || _disclaimer.height != 576))
            failures.Add($"Unexpected disclaimer size: {_disclaimer.width}x{_disclaimer.height}.");
        if (_vfs != null)
        {
            var disclaimerEntry = _vfs.Resolve(DisclaimerLogicalId);
            var logoMovieEntry = _vfs.Resolve(LogoMovieLogicalId);
            var openingMovieEntry = _vfs.Resolve(OpeningMovieLogicalId);
            if (disclaimerEntry.SourceKind != VfsSourceKind.OriginalLoose ||
                !disclaimerEntry.SourcePath.Contains($"{Path.DirectorySeparatorChar}patch{Path.DirectorySeparatorChar}",
                    StringComparison.OrdinalIgnoreCase))
                failures.Add($"Disclaimer did not honor patch priority: {disclaimerEntry.Provenance}.");
            if (logoMovieEntry.LogicalId != LogoMovieLogicalId || logoMovieEntry.Length != 3178500)
                failures.Add($"LOGO.MPG resolution differs: {logoMovieEntry.Provenance}/{logoMovieEntry.Length}.");
            if (openingMovieEntry.LogicalId != OpeningMovieLogicalId || openingMovieEntry.Length != 114929668)
                failures.Add($"OP.MPG resolution differs: {openingMovieEntry.Provenance}/{openingMovieEntry.Length}.");
        }
        if (_fieldUi == null)
            failures.Add(_loadError ?? "FIELD UI asset failed to load.");
        else if (_fieldUi.width < ObjectiveStageTitleFrame.X + ObjectiveStageTitleFrame.Width ||
                 _fieldUi.height < ObjectiveStageTitleFrame.Y + ObjectiveStageTitleFrame.Height)
            failures.Add($"FIELD UI sheet too small for AIM crops: {_fieldUi.width}x{_fieldUi.height}.");
        if (_messageUi == null)
            failures.Add(_loadError ?? "Message UI asset failed to load.");
        else if (_messageUi.width < MessageWindowFrame.X + MessageWindowFrame.Width ||
                 _messageUi.height < MessageNameFrame.Y + MessageNameFrame.Height)
            failures.Add($"Message UI sheet too small for recovered crops: {_messageUi.width}x{_messageUi.height}.");
        if (_choiceUi == null)
            failures.Add(_loadError ?? "Choice UI asset failed to load.");
        else if (_choiceUi.width < ChoiceTopRight.X + ChoiceTopRight.Width ||
                 _choiceUi.height < ChoiceHighlight.Y + ChoiceHighlight.Height)
            failures.Add($"Choice UI sheet too small for BUNKI crops: {_choiceUi.width}x{_choiceUi.height}.");
        if (Screen.width != 1280 || Screen.height != 720)
            failures.Add($"Expected 1280x720 test surface, got {Screen.width}x{Screen.height}.");
        if (ButtonLabels.Count != 6)
            failures.Add($"Expected 6 buttons, found {ButtonLabels.Count}.");
        const string expectedLabels = "Extra Stories|New Game|Load Data|Eushully's Room|Configuration|Quit";
        if (string.Join("|", ButtonLabels) != expectedLabels)
            failures.Add($"Button labels/order differ: {string.Join("|", ButtonLabels)}.");
        if (HitTitleButton(606, 231) != 5 || HitTitleButton(945, 285) != 5 ||
            HitTitleButton(606, 286) != 0 || HitTitleButton(945, 340) != 0 ||
            HitTitleButton(606, 341) != 1 || HitTitleButton(606, 396) != 2 ||
            HitTitleButton(606, 451) != 3 || HitTitleButton(606, 506) != 4 ||
            HitTitleButton(605, 286) != -1 || HitTitleButton(946, 286) != -1 ||
            HitTitleButton(606, 561) != -1)
            failures.Add("TITLE.BIN authored menu hit rectangles differ.");
        foreach (var button in Buttons)
            Activate(button.Label);
        if (_activationCount != Buttons.Length)
            failures.Add($"Expected {Buttons.Length} activations, got {_activationCount}.");

        var prologue = _session?.Prologue;
        GameTickResult? frameCapResult = null;
        GameTickResult? inputTickResult = null;
        GameTickResult? inputReleaseTickResult = null;
        if (_session?.Screen != GameScreen.PrologueReady || prologue == null)
            failures.Add("New Game did not reach PrologueReady state.");
        else
        {
            if (prologue.StartupScript.SourceKind != VfsSourceKind.OriginalLoose)
                failures.Add($"Expected loose translated GAMESTART.BIN, got {prologue.StartupScript.SourceKind}.");
            if (prologue.FirstScene.SourceKind != VfsSourceKind.OriginalLoose)
                failures.Add($"Expected translated loose SC0000.BIN, got {prologue.FirstScene.SourceKind}.");
            if (_session == null || _session.RegisteredSceneSafety.Enabled ||
                _session.RegisteredSceneSafety.RegisteredSceneCount == 0)
                failures.Add("Normal-play session did not preload the default-off Replay scene registry.");
            if (!prologue.SpeakerNames.TryGetValue(1, out var wilName) || wilName != "Wil" ||
                !prologue.SpeakerNames.TryGetValue(2, out var girlName) || girlName != "Yuela" ||
                !prologue.SpeakerNames.TryGetValue(5, out var legunaName) || legunaName != "Leguna")
                failures.Add("CNINIT speaker-name catalog differs from pinned IDs 1/2/5.");
            var archiveProbe = _vfs?.Resolve("CSC002AAA.AGF");
            if (archiveProbe?.SourceKind != VfsSourceKind.OriginalArchive)
                failures.Add($"Expected archive-only CSC002AAA.AGF, got {archiveProbe?.SourceKind}.");
            else if (archiveProbe.ReadAllBytes().Length != 1238926)
                failures.Add($"Archive probe length differs: {archiveProbe.Length}.");

            var document = prologue.StartupDocument;
            var trace = prologue.VmTrace;
            if (document.Header.Signature != "SYS4433 " || document.Header.EngineVersion != 433)
                failures.Add($"Unexpected GAMESTART header: '{document.Header.Signature}'/{document.Header.EngineVersion}.");
            if (document.Instructions.Count != 1284 || document.InstructionDataEnd != 0x7AAC)
                failures.Add($"Unexpected GAMESTART decode: {document.Instructions.Count} instructions, end 0x{document.InstructionDataEnd:X}.");
            if (document.DataArrays.Count != 82 || document.DataArrays.Values.Sum(array => array.Values.Count) != 374 ||
                !document.TryGetDataArray(0x1E9F, out var firstArray) || firstArray.Values.Count != 4 ||
                firstArray.Values[0] != -1 || firstArray.Values[1] != -1 ||
                firstArray.Values[2] != 0x17 || firstArray.Values[3] != 1)
                failures.Add("GAMESTART inline-array inventory differs from pinned footer evidence.");
            var hasPrologueString = document.TryGetDataString(0x1E9C, out var prologueString);
            if (document.DataStrings.Count != 1 || !hasPrologueString || prologueString != "Prologue")
                failures.Add($"GAMESTART XOR/Shift-JIS inline string differs: count={document.DataStrings.Count}, value='{prologueString}'.");
            if (document.Instructions.Count == 0 || document.Instructions[0].Opcode != 0x1BB ||
                document.Instructions[0].ByteOffset != 0x3C)
                failures.Add("GAMESTART first instruction differs from pinned evidence.");
            if (prologue.FirstSceneHeader.Signature != "SYS4433 " || prologue.FirstSceneHeader.EngineVersion != 433)
                failures.Add("SC0000 header differs from pinned evidence.");
            if (prologue.FirstSceneDocument.Instructions.Count != 32882 ||
                prologue.FirstSceneDocument.Instructions[0].Opcode != 0x1F4 ||
                prologue.FirstSceneDocument.Instructions[1].Opcode != 0x259)
                failures.Add($"SC0000 decode differs: {prologue.FirstSceneDocument.Instructions.Count} instructions.");
            if (prologue.InputDispatcherWordOffset != 0x421)
                failures.Add($"Unexpected external input dispatcher word offset: 0x{prologue.InputDispatcherWordOffset:X}.");
            var hostClick = new Sys4InputSnapshot(true, true, false, false, 325, 535, 1u << 4, 1u << 4);
            var suppressedHostClick = SuppressVmActions(hostClick);
            if (!IsVmHostOverlayPosition(100, 100) || IsVmHostOverlayPosition(734, 401) ||
                suppressedHostClick.PhysicalLeftButtonDown || suppressedHostClick.PhysicalRightButtonDown ||
                suppressedHostClick.HeldActionMask != 0 || suppressedHostClick.TriggeredActionMask != 0 ||
                suppressedHostClick.CursorX != 325 || suppressedHostClick.CursorY != 535)
                failures.Add("Host overlay input isolation contract differs.");
            if (trace.StopReason != Sys4VmStopReason.Waiting || trace.StopOpcode != 0xC8 ||
                trace.StopByteOffset != 0xC34 || trace.ExecutedInstructionCount != 1053 ||
                trace.FrameCount != 2 || trace.FrameExecutedInstructionCount != 7 ||
                trace.ResumeByteOffset != 0xC40 ||
                trace.TbState != 0x80000000 || trace.CurrentDataRestoreCount != 7 ||
                trace.JumpCount != 136 || trace.ConditionalBranchCount != 138 ||
                trace.SubroutineCallCount != 6 || trace.ReturnCount != 6 || trace.MaxCallDepth != 2 ||
                trace.InlineArrayCopyCount != 82 || trace.InlineArrayElementCount != 374 ||
                trace.TextureCreateCount != 2 || trace.TextureLoadCount != 1 || trace.TextureReleaseCount != 2 ||
                trace.ActiveTextureCount != 1 || trace.TextureDrawCount != 49 || trace.ActiveLayerCount != 49 ||
                trace.LayerProperty202Count != 0 || trace.LayerProperty203Count != 38 ||
                trace.RenderResetCount != 1 || trace.LayerInvalidationCount != 116 ||
                trace.RenderTargetBindCount != 4 ||
                trace.RenderTargetBindFailureCount != 0 || trace.RenderTargetClearCount != 2 ||
                trace.RendererPresentCount != 2 || trace.CurrentRenderTargetId != null ||
                trace.TextureSweepCount != 1 || trace.TextureSweepVisitCount != 958 ||
                trace.MessageWindowAlphaReadCount != 1 || trace.BitSetCount != 0 ||
                trace.BitClearCount != 0 || trace.BitTestCount != 6 || trace.TransitionCount != 1 ||
                trace.AnimatedTransitionCount != 1 || trace.ImmediateTransitionCount != 0 ||
                trace.SoundPlayCount != 1 || trace.SoundRestartCount != 0 || trace.SoundStopCount != 0 ||
                trace.ActiveSoundChannelCount != 1 || trace.IgnoredSoundControlCount != 0 ||
                trace.MouseButtonQueryCount != 0 || trace.CursorPositionQueryCount != 1 ||
                trace.CursorPositionSetCount != 0 || trace.InputCallbackRegistrationCount != 11 ||
                trace.InputDispatchBeginCount != 0 || trace.InputCallbackDispatchCount != 0 ||
                trace.InputFlushCount != 0 || trace.SleepRequestCount != 2 || trace.ShortSleepCount != 2 ||
                trace.ScheduledSleepCount != 0 || trace.SuppressedSleepCount != 0 ||
                trace.TimerCallbackRegistrationCount != 1 || trace.TimerCallbackDispatchCount != 0 ||
                trace.VirtualTimeMilliseconds != 2)
                failures.Add($"Unexpected VM stop: {trace.StopReason}, 0x{trace.StopOpcode:X} @ 0x{trace.StopByteOffset:X}, executed={trace.ExecutedInstructionCount}, frameExecuted={trace.FrameExecutedInstructionCount}, jumps={trace.JumpCount}, branches={trace.ConditionalBranchCount}, calls={trace.SubroutineCallCount}, returns={trace.ReturnCount}, mouse={trace.MouseButtonQueryCount}, cursor={trace.CursorPositionQueryCount}, sleeps={trace.SleepRequestCount}, timer={trace.TimerCallbackDispatchCount}, time={trace.VirtualTimeMilliseconds}.");
            try
            {
                TestVmValueOperations(document.Header);
                TestVmBootstrapPrimitives(document.Header);
                TestVmPointer2DAndBlockCopy(document.Header);
                TestVmSceneSlotState(document.Header);
                TestVmEntryControlState(document.Header);
                TestVmNativeContexts(document.Header);
                TestVmIntegerQueues(document.Header);
                TestVmSceneBootstrapState(document.Header);
                TestVmEntityPresentation1FDState(document.Header);
                TestVmEntityPresentation1FEState(document.Header);
                TestVmEntityPresentation1FFState(document.Header);
                TestVmEntityComposition223State(document.Header);
                TestVmSpriteBatch20AState(document.Header);
                TestVmSceneAuxiliaryState(document.Header);
                TestVmSceneTransformState(document.Header);
                TestVmSceneControlState(document.Header);
                TestVmEngineQueries(document.Header);
                TestVmSceneObjectRegistry(document.Header);
                TestVmVoiceTextPlaybackReset(document.Header);
                TestVmVoicePlaybackActivityGate(document.Header);
                TestVmVoiceActivitySource(document.Header);
                TestVmVoicePlayback(document.Header);
                TestVmDisplaySlotState(document.Header);
                TestVmChannelFields(document.Header);
                TestVmMessageWait(document.Header);
                TestVmSceneWorldVector(document.Header);
                TestVmFieldRenderState(document.Header);
                TestVmRecoveredNativeContracts(document.Header);
                TestScenarioFieldRenderContext();
                TestVmFurigana(document.Header);
                TestVmMouseRegionState(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM value-operation test failed: {exception.Message}");
            }
            try
            {
                TestVmControlFlow(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM control-flow test failed: {exception.Message}");
            }
            try
            {
                TestVmConfigurationAndBits(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM configuration/bit test failed: {exception.Message}");
            }
            try
            {
                TestVmTextRuntime(document.Header);
                TestVmStringComparison(document.Header);
                TestVmResourceExistence(document.Header);
                TestCollectionCatalogPredicates();
                TestRegisteredSceneSafetyPolicy();
                TestVmMessageControlReset(document.Header);
                TestVmMessageControlToggle(document.Header);
                TestVmBranchSelectionReset(document.Header);
                TestVmDirectSystemClock(document.Header);
                TestVmPairKeyIndexSort(document.Header);
                TestVmNamedBranchMap(document.Header);
                TestVmStringByteLength(document.Header);
                TestVmTextDraw(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM text-runtime test failed: {exception.Message}");
            }
            try
            {
                TestVmMessageTextRuntime(document.Header);
                TestSrpgObjectivePresentation();
            }
            catch (Exception exception)
            {
                failures.Add($"VM message-text test failed: {exception.Message}");
            }
            try
            {
                TestVmExternalScriptCall(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM external-script test failed: {exception.Message}");
            }
            try
            {
                TestVmRenderState(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM renderer-state test failed: {exception.Message}");
            }
            try
            {
                TestVmTransitionState(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM transition-state test failed: {exception.Message}");
            }
            try
            {
                TestVmAudioState(document.Header);
                TestVmBgmPlaybackPolicy(document.Header);
                TestVmBgmVolumeFade(document.Header);
                TestVmTitleSystemOpcodeFamily(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM audio-state test failed: {exception.Message}");
            }
            try
            {
                TestVmInputState(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM input-state test failed: {exception.Message}");
            }
            try
            {
                TestVmResume(document.Header);
            }
            catch (Exception exception)
            {
                failures.Add($"VM resume test failed: {exception.Message}");
            }

            var startupBytes = prologue.StartupScript.ReadAllBytes();
            var sceneBytes = prologue.FirstScene.ReadAllBytes();
            if (Sha256(startupBytes) != "CDDF66A807380568AA97549FC329EE978FFE852A0D1D4D079C9B4457619BB0F5")
                failures.Add("GAMESTART.BIN hash differs from pinned translated script.");
            if (Sha256(sceneBytes) != "54D6BC4D8CF85E32903808979D16FF851F10E62F06DCB8AB87BC8076A31C1E30")
                failures.Add("SC0000.BIN hash differs from pinned translated script.");
            try
            {
                TestMalformedScripts(startupBytes);
            }
            catch (Exception exception)
            {
                failures.Add($"Malformed SYS4 tests failed: {exception.Message}");
            }

            _automatedFrameDriverEnabled = true;
            var updateBudget = 120;
            while (prologue.VmTrace.FrameCount < 60 && updateBudget-- > 0)
            {
                yield return null;
            }
            _automatedFrameDriverEnabled = false;
            if (prologue.VmTrace.FrameCount != 60)
                failures.Add($"Unity Update frame driver stopped at frame {prologue.VmTrace.FrameCount}.");
            frameCapResult = _session!.Tick(Sys4InputSnapshot.AvailableIdle);
            trace = prologue.VmTrace;
            if (trace.StopReason != Sys4VmStopReason.Waiting || trace.FrameCount != 60 ||
                trace.FrameExecutedInstructionCount != 7 || trace.ExecutedInstructionCount != 1487 ||
                trace.StopOpcode != 0xC8 || trace.StopByteOffset != 0xC34 || trace.ResumeByteOffset != 0xC40 ||
                trace.JumpCount != 201 || trace.ConditionalBranchCount != 262 ||
                trace.InlineArrayCopyCount != 82 || trace.TextureCreateCount != 2 ||
                trace.InputCallbackRegistrationCount != 11 || trace.TimerCallbackRegistrationCount != 1 ||
                trace.TimerCallbackDispatchCount != 1 || trace.SleepRequestCount != 60 ||
                trace.ShortSleepCount != 60 || trace.VirtualTimeMilliseconds != 60)
                failures.Add($"Unexpected 60-frame VM state: frame={trace.FrameCount}, executed={trace.ExecutedInstructionCount}, stop={trace.StopReason}.");
            if (frameCapResult.Value.Status != GameTickStatus.FrameLimitReached ||
                frameCapResult.Value.Trace.FrameCount != 60)
                failures.Add($"Frame ceiling did not pause deterministically: {frameCapResult.Value.Status}, frame={frameCapResult.Value.Trace.FrameCount}.");

            _session.FrameLimit = 61;
            inputTickResult = _session.Tick(new Sys4InputSnapshot(true, false, false, false, 640, 360,
                1u << 4, 1u << 4));
            trace = prologue.VmTrace;
            if (inputTickResult.Value.Status != GameTickStatus.Advanced ||
                trace.StopReason != Sys4VmStopReason.Waiting || trace.FrameCount != 61 ||
                trace.FrameExecutedInstructionCount != 16 || trace.ExecutedInstructionCount != 1503 ||
                trace.StopOpcode != 0xC8 || trace.StopByteOffset != 0xC34 || trace.ResumeByteOffset != 0xC40 ||
                trace.JumpCount != 202 || trace.ConditionalBranchCount != 266 ||
                trace.SubroutineCallCount != 10 || trace.ReturnCount != 10 ||
                prologue.LastDeliveredActionMask != 1u << 4 || prologue.HostInputDispatchCount != 1 ||
                trace.InputDispatchBeginCount != 1 || trace.InputCallbackDispatchCount != 1)
                failures.Add($"Confirm action did not enter authentic callback: frame={trace.FrameCount}, executed={trace.ExecutedInstructionCount}, stop={trace.StopReason}.");

            _session.FrameLimit = 62;
            inputReleaseTickResult = _session.Tick(new Sys4InputSnapshot(true, false, false, false, 640, 360));
            trace = prologue.VmTrace;
            if (inputReleaseTickResult.Value.Status != GameTickStatus.Advanced ||
                trace.FrameCount != 62 || trace.FrameExecutedInstructionCount != 7 ||
                trace.ExecutedInstructionCount != 1510 || trace.JumpCount != 203 ||
                trace.ConditionalBranchCount != 268 || trace.SubroutineCallCount != 10 ||
                trace.ReturnCount != 10 || prologue.HostInputDispatchCount != 1 ||
                trace.InputDispatchBeginCount != 1 || trace.InputCallbackDispatchCount != 1)
                failures.Add($"Released confirm action repeated or altered idle loop: frame={trace.FrameCount}, executed={trace.ExecutedInstructionCount}.");
        }

        var snapshotPath = ArgumentValue("--snapshot") ?? Path.Combine(Application.persistentDataPath, "title-screen.png");
        snapshotPath = Path.GetFullPath(snapshotPath);
        Directory.CreateDirectory(Path.GetDirectoryName(snapshotPath)!);
        var nonBlackPixels = WriteDeterministicSnapshot(snapshotPath);
        if (nonBlackPixels < 800000)
            failures.Add($"Snapshot contains too little rendered content: {nonBlackPixels} non-black pixels.");
        var configurationSnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-entry.png");
        ConfigurationInfo? configurationProof = null;
        var configurationRenderedLayers = 0;
        var configurationMissingLayers = 0;
        var configurationHash = "";
        if (_vfs != null)
        {
            try
            {
                configurationProof = new GameSession(_vfs).StartConfiguration();
                var preview = Sys4RenderPreview.Compose(_vfs, configurationProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, configurationProof.Vm.SceneEntityState,
                    configurationProof.Vm.FieldRenderState,
                    CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight));
                configurationRenderedLayers = preview.RenderedLayerCount;
                configurationMissingLayers = preview.MissingLayerCount;
                var entryPixels = preview.Texture.GetPixels32();
                WriteSnapshot(configurationSnapshotPath, entryPixels,
                    preview.Texture.width, preview.Texture.height);
                configurationHash = Sha256(File.ReadAllBytes(configurationSnapshotPath));
                if (configurationProof.Document.Instructions.Count == 0 || configurationRenderedLayers == 0)
                    failures.Add("CONFIG.BIN authentic entry produced no decoded instructions or rendered layers.");
                var inheritedTitle = CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight);
                var backdropHash = HashPixelRegion(entryPixels, LegacyRenderWidth, 700, 0, 324, 576);
                int ReadConfigGlobal(uint index)
                {
                    configurationProof.Vm.TryGetGlobalInteger(index, out var value);
                    return value;
                }
                void ActivateConfigControl(int expectedIndex, int x, int y)
                {
                    var idle = new Sys4InputSnapshot(true, false, false, false, x, y);
                    configurationProof.Tick(idle, 60);
                    configurationProof.Vm.TryGetLocalInteger(0x3F5, out var hovered);
                    configurationProof.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    configurationProof.Tick(idle, 60);
                    if (hovered != expectedIndex || configurationProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                        failures.Add($"CONFIG1 control {expectedIndex} failed: hovered={hovered}, " +
                                     $"stop={configurationProof.VmTrace.StopReason}, " +
                                     $"opcode=0x{configurationProof.VmTrace.StopOpcode:X}, " +
                                     $"offset=0x{configurationProof.VmTrace.StopByteOffset:X}, " +
                                     $"detail={configurationProof.VmTrace.StopLabel}.");
                }
                var offToggle = new Sys4InputSnapshot(true, false, false, false, 444, 62);
                configurationProof.Tick(offToggle, 60);
                var hoverPreview = Sys4RenderPreview.Compose(_vfs, configurationProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, configurationProof.Vm.SceneEntityState,
                    configurationProof.Vm.FieldRenderState, inheritedTitle);
                var hoverPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-hover.png");
                var hoverPixels = hoverPreview.Texture.GetPixels32();
                WriteSnapshot(hoverPath, hoverPixels, LegacyRenderWidth, LegacyRenderHeight);
                if (HashPixelRegion(hoverPixels, LegacyRenderWidth, 700, 0, 324, 576) != backdropHash)
                    failures.Add("CONFIG1 hover compounded pixels outside copied control layer.");
                Destroy(hoverPreview.Texture);

                ActivateConfigControl(7, 444, 62);
                var activatedPreview = Sys4RenderPreview.Compose(_vfs, configurationProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, configurationProof.Vm.SceneEntityState,
                    configurationProof.Vm.FieldRenderState, inheritedTitle);
                var activatedPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-activated.png");
                var activatedPixels = activatedPreview.Texture.GetPixels32();
                WriteSnapshot(activatedPath, activatedPixels, LegacyRenderWidth, LegacyRenderHeight);
                if (HashPixelRegion(activatedPixels, LegacyRenderWidth, 700, 0, 324, 576) != backdropHash)
                    failures.Add("CONFIG1 activation compounded inherited title dimming.");
                Destroy(activatedPreview.Texture);

                ActivateConfigControl(6, 403, 62);
                if (ReadConfigGlobal(0x4F3) != 1) failures.Add("CONFIG1 Save/Load On did not set global 0x4F3.");
                ActivateConfigControl(7, 444, 62);
                if (ReadConfigGlobal(0x4F3) != 0) failures.Add("CONFIG1 Save/Load Off did not clear global 0x4F3.");
                ActivateConfigControl(8, 403, 84);
                if (ReadConfigGlobal(0x321F) != 1) failures.Add("CONFIG1 Other Alert On did not set global 0x321F.");
                ActivateConfigControl(9, 444, 84);
                if (ReadConfigGlobal(0x321F) != 0) failures.Add("CONFIG1 Other Alert Off did not clear global 0x321F.");

                var bitControls = new (int On, int Off, int XOn, int XOff, int Y, uint Global, int Mask, bool OnSets)[]
                {
                    (10, 11, 403, 444, 128, 0x321D, 1, false),
                    (12, 13, 403, 444, 150, 0x321D, 2, false),
                    (14, 15, 403, 444, 172, 0x321D, 4, false),
                    (16, 17, 403, 444, 216, 0x3087, 1, true),
                    (18, 19, 403, 444, 238, 0x3087, 2, true),
                    (20, 21, 463, 503, 303, 0x3221, 1, false),
                    (22, 23, 463, 503, 325, 0x3221, 2, false),
                    (24, 25, 463, 503, 347, 0x3221, 4, false),
                    (26, 27, 463, 503, 369, 0x3221, 8, false),
                    (28, 29, 463, 503, 391, 0x3221, 16, false)
                };
                foreach (var control in bitControls)
                {
                    ActivateConfigControl(control.On, control.XOn, control.Y);
                    var onBit = (ReadConfigGlobal(control.Global) & control.Mask) != 0;
                    if (onBit != control.OnSets)
                        failures.Add($"CONFIG1 control {control.On} wrote wrong bit 0x{control.Mask:X} at global 0x{control.Global:X}.");
                    ActivateConfigControl(control.Off, control.XOff, control.Y);
                    var offBit = (ReadConfigGlobal(control.Global) & control.Mask) != 0;
                    if (offBit == control.OnSets)
                        failures.Add($"CONFIG1 control {control.Off} wrote wrong bit 0x{control.Mask:X} at global 0x{control.Global:X}.");
                }

                ActivateConfigControl(5, 65, 525);
                var default4F3 = ReadConfigGlobal(0x4F3);
                var default321F = ReadConfigGlobal(0x321F);
                var default321D = ReadConfigGlobal(0x321D);
                var default3087 = ReadConfigGlobal(0x3087);
                var default3221 = ReadConfigGlobal(0x3221);
                // Patched INITCONFIG.BIN is Default's authored oracle: 4F3=1, 321F=1,
                // 321D=0, 3087=3, 3221=0. Entry state is not an oracle because PP3
                // native current-data loading is intentionally still pending.
                if (default4F3 != 1 || default321F != 1 || default321D != 0 ||
                    default3087 != 3 || default3221 != 0)
                    failures.Add($"CONFIG1 Default mismatch: 4F3={default4F3}, 321F={default321F}, " +
                                 $"321D={default321D}, 3087={default3087}, 3221={default3221}.");

                // CONFIG1's authored Text tab is region 1. CONFIG.BIN then dispatches
                // CONFIG2.BIN (numeric script 0x44E7) from global FD431.
                ActivateConfigControl(1, 96, 90);
                if (configurationProof.VmTrace.ActiveScriptName != "CONFIG2.BIN" ||
                    configurationProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                    failures.Add($"CONFIG2 entry failed: active={configurationProof.VmTrace.ActiveScriptName}, " +
                                 $"stop={configurationProof.VmTrace.StopReason}, " +
                                 $"opcode=0x{configurationProof.VmTrace.StopOpcode:X}, " +
                                 $"offset=0x{configurationProof.VmTrace.StopByteOffset:X}, " +
                                 $"detail={configurationProof.VmTrace.StopLabel}.");
                var textPreview = Sys4RenderPreview.Compose(_vfs, configurationProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, configurationProof.Vm.SceneEntityState,
                    configurationProof.Vm.FieldRenderState, inheritedTitle, configurationProof.Vm.TextState,
                    0x11170 + 0x578);
                var textPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-text-entry.png");
                WriteSnapshot(textPath, textPreview.Texture.GetPixels32(), LegacyRenderWidth, LegacyRenderHeight);
                Destroy(textPreview.Texture);

                void ActivateTextControl(int expectedIndex, int x, int y)
                {
                    var idle = new Sys4InputSnapshot(true, false, false, false, x, y);
                    configurationProof.Tick(idle, 60);
                    configurationProof.Vm.TryGetLocalInteger(0x3F6, out var hovered);
                    configurationProof.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    configurationProof.Tick(idle, 60);
                    if (hovered != expectedIndex || configurationProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                        failures.Add($"CONFIG2 control {expectedIndex} failed: hovered={hovered}, " +
                                     $"stop={configurationProof.VmTrace.StopReason}, " +
                                     $"opcode=0x{configurationProof.VmTrace.StopOpcode:X}, " +
                                     $"offset=0x{configurationProof.VmTrace.StopByteOffset:X}, " +
                                     $"detail={configurationProof.VmTrace.StopLabel}.");
                }
                void ExpectTextState(bool condition, string detail)
                {
                    if (!condition) failures.Add($"CONFIG2 {detail}");
                }

                ExpectTextState(configurationProof.Vm.NativeInterfaceMode == 7 &&
                                configurationProof.Vm.InputState.PointerSurfaceId == 7 &&
                                configurationProof.Vm.InputState.PointerSurfaceWidth == 0x29A &&
                                configurationProof.Vm.InputState.PointerSurfaceHeight == 0x18F,
                    "native UI lifetime/surface tuple mismatch.");

                var speedPresets = new[] { 100, 75, 50, 25, 0, 20 };
                for (var i = 0; i < speedPresets.Length; i++)
                {
                    ActivateTextControl(8 + i, 403 + 40 * i, 62);
                    ExpectTextState(configurationProof.Vm.TextState.MessageSpeed == speedPresets[i],
                        $"message-speed preset {i} mismatch: {configurationProof.Vm.TextState.MessageSpeed}.");
                }
                ActivateTextControl(10, 483, 62);
                ActivateTextControl(6, 595, 41);
                ExpectTextState(configurationProof.Vm.TextState.MessageSpeed == 55, "message-speed up arrow mismatch.");
                ActivateTextControl(7, 616, 41);
                ExpectTextState(configurationProof.Vm.TextState.MessageSpeed == 50, "message-speed down arrow mismatch.");

                var delayPresets = new[] { 0, 2500, 5000, 7500, 10000, 1000 };
                for (var i = 0; i < delayPresets.Length; i++)
                {
                    ActivateTextControl(16 + i, 403 + 40 * i, 128);
                    ExpectTextState(configurationProof.Vm.TextState.VoicedAutoMessageTime == delayPresets[i],
                        $"voiced-delay preset {i} mismatch: {configurationProof.Vm.TextState.VoicedAutoMessageTime}.");
                    ActivateTextControl(24 + i, 403 + 40 * i, 173);
                    var expectedUnvoiced = i == 5 ? 2500 : delayPresets[i];
                    ExpectTextState(configurationProof.Vm.TextState.UnvoicedAutoMessageTime == expectedUnvoiced,
                        $"unvoiced-delay preset {i} mismatch: {configurationProof.Vm.TextState.UnvoicedAutoMessageTime}.");
                }
                ActivateTextControl(18, 483, 128);
                ActivateTextControl(14, 595, 107);
                ExpectTextState(configurationProof.Vm.TextState.VoicedAutoMessageTime == 4500, "voiced-delay down arrow mismatch.");
                ActivateTextControl(15, 616, 107);
                ExpectTextState(configurationProof.Vm.TextState.VoicedAutoMessageTime == 5000, "voiced-delay up arrow mismatch.");
                ActivateTextControl(26, 483, 173);
                ActivateTextControl(22, 595, 152);
                ExpectTextState(configurationProof.Vm.TextState.UnvoicedAutoMessageTime == 4500, "unvoiced-delay down arrow mismatch.");
                ActivateTextControl(23, 616, 152);
                ExpectTextState(configurationProof.Vm.TextState.UnvoicedAutoMessageTime == 5000, "unvoiced-delay up arrow mismatch.");

                for (var index = 32; index <= 34; index++)
                {
                    ActivateTextControl(index, 419 + 77 * (index - 32), 305);
                    ExpectTextState(ReadConfigGlobal(0x3224) == 33 - index,
                        $"highlight mode {index} mismatch: {ReadConfigGlobal(0x3224)}.");
                }

                ActivateTextControl(44, 603, 437);
                ExpectTextState(configurationProof.Vm.MessageWindowAlpha == 2 && ReadConfigGlobal(0x3222) == 0x6A003B,
                    $"message-window Default mismatch: alpha={configurationProof.Vm.MessageWindowAlpha}, color=0x{ReadConfigGlobal(0x3222):X}.");
                ActivateTextControl(35, 595, 350);
                ExpectTextState(configurationProof.Vm.MessageWindowAlpha == 3, "opacity up arrow mismatch.");
                ActivateTextControl(36, 616, 350);
                ExpectTextState(configurationProof.Vm.MessageWindowAlpha == 2, "opacity down arrow mismatch.");

                var colors = new[] { 0x6A003B, 0x3B6A00, 0x003B6A, 0x000000, 0xFFFFFF };
                for (var i = 0; i < colors.Length; i++)
                {
                    ActivateTextControl(51 + i, 392 + 21 * i, 437);
                    ExpectTextState(ReadConfigGlobal(0x3222) == colors[i],
                        $"color preset {i} mismatch: 0x{ReadConfigGlobal(0x3222):X}.");
                }
                ActivateTextControl(51, 392, 437);
                ActivateTextControl(37, 595, 372);
                ExpectTextState(ReadConfigGlobal(0x3222) == 0x69003B, "red down arrow mismatch.");
                ActivateTextControl(38, 616, 372);
                ActivateTextControl(52, 413, 437);
                ActivateTextControl(39, 595, 394);
                ExpectTextState(ReadConfigGlobal(0x3222) == 0x3B6900, "green down arrow mismatch.");
                ActivateTextControl(40, 616, 394);
                ActivateTextControl(51, 392, 437);
                ActivateTextControl(41, 595, 416);
                ExpectTextState(ReadConfigGlobal(0x3222) == 0x6A003A, "blue down arrow mismatch.");
                ActivateTextControl(42, 616, 416);
                ExpectTextState(ReadConfigGlobal(0x3222) == 0x6A003B, "RGB arrow restore mismatch.");

                ActivateTextControl(45, 400, 459);
                ExpectTextState((ReadConfigGlobal(0x3223) & 2) != 0, "patterned-background On mismatch.");
                ActivateTextControl(46, 440, 459);
                ExpectTextState((ReadConfigGlobal(0x3223) & 2) == 0, "patterned-background Off mismatch.");
                ActivateTextControl(47, 400, 481);
                ExpectTextState((ReadConfigGlobal(0x3223) & 1) != 0, "window-border On mismatch.");
                ActivateTextControl(48, 440, 481);
                ExpectTextState((ReadConfigGlobal(0x3223) & 1) == 0, "window-border Off mismatch.");

                ActivateTextControl(30, 597, 239);
                configurationProof.Vm.TryGetGlobalString(0x27A, out var systemFont);
                ExpectTextState(systemFont is "メイリオ" or "ＭＳ ゴシック", $"system-font Default mismatch: {systemFont}.");
                ActivateTextControl(31, 597, 283);
                configurationProof.Vm.TryGetGlobalString(0x279, out var gameFont);
                ExpectTextState(gameFont is "メイリオ" or "ＭＳ 明朝", $"game-font Default mismatch: {gameFont}.");

                ActivateTextControl(5, 63, 525);
                ExpectTextState(configurationProof.Vm.TextState.MessageSpeed == 20 &&
                                configurationProof.Vm.TextState.VoicedAutoMessageTime == 1000 &&
                                configurationProof.Vm.TextState.UnvoicedAutoMessageTime == 2500 &&
                                configurationProof.Vm.MessageWindowAlpha == 2 &&
                                ReadConfigGlobal(0x3222) == 0x6A003B,
                    $"page Default mismatch: speed={configurationProof.Vm.TextState.MessageSpeed}, " +
                    $"delays={configurationProof.Vm.TextState.VoicedAutoMessageTime}/{configurationProof.Vm.TextState.UnvoicedAutoMessageTime}, " +
                    $"alpha={configurationProof.Vm.MessageWindowAlpha}, color=0x{ReadConfigGlobal(0x3222):X}.");

                // The seven long regions are authored direct-manipulation sliders.
                // Their midpoint (native x=483) proves each script formula, not a host approximation.
                ActivateTextControl(56, 483, 41);
                ExpectTextState(configurationProof.Vm.TextState.MessageSpeed == 50, "message-speed slider midpoint mismatch.");
                ActivateTextControl(57, 483, 107);
                ExpectTextState(configurationProof.Vm.TextState.VoicedAutoMessageTime == 5000, "voiced-delay slider midpoint mismatch.");
                ActivateTextControl(58, 483, 152);
                ExpectTextState(configurationProof.Vm.TextState.UnvoicedAutoMessageTime == 5000, "unvoiced-delay slider midpoint mismatch.");
                ActivateTextControl(59, 483, 350);
                ExpectTextState(configurationProof.Vm.MessageWindowAlpha == 8, "opacity slider midpoint mismatch.");
                ActivateTextControl(60, 483, 372);
                ActivateTextControl(61, 483, 394);
                ActivateTextControl(62, 483, 416);
                ExpectTextState(ReadConfigGlobal(0x3222) == 0x7F7F7F,
                    $"RGB slider midpoints mismatch: 0x{ReadConfigGlobal(0x3222):X}.");

                var exercisedPreview = Sys4RenderPreview.Compose(_vfs, configurationProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, configurationProof.Vm.SceneEntityState,
                    configurationProof.Vm.FieldRenderState, inheritedTitle, configurationProof.Vm.TextState,
                    0x11170 + 0x578);
                var exercisedPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-text-controls.png");
                WriteSnapshot(exercisedPath, exercisedPreview.Texture.GetPixels32(), LegacyRenderWidth, LegacyRenderHeight);
                Destroy(exercisedPreview.Texture);

                // Rows 49/50 invoke numeric script 0x44EF. SYS4INI proves that ID is
                // SELFONT.BIN. Enter it only after all CONFIG2 mutations are proved;
                // its input/cancel presentation is the next foreground gate.
                ActivateTextControl(49, 470, 239);
                ExpectTextState(configurationProof.VmTrace.ActiveScriptName == "SELFONT.BIN" &&
                                configurationProof.VmTrace.ExternalScriptDepth == 2,
                    $"system-font selector route mismatch: active={configurationProof.VmTrace.ActiveScriptName}, " +
                    $"depth={configurationProof.VmTrace.ExternalScriptDepth}.");
                Destroy(preview.Texture);
            }
            catch (Exception exception)
            {
                failures.Add($"CONFIG.BIN authentic entry failed: {exception.Message}");
            }
        }
        if (_vfs != null)
        {
            try
            {
                var audioSession = new GameSession(_vfs);
                var audioProof = audioSession.StartConfiguration(TitleBgmTrackNumber, 1);
                var idle = new Sys4InputSnapshot(true, false, false, false, 96, 134);
                audioProof.Tick(idle, 60);
                audioProof.Tick(new Sys4InputSnapshot(true, true, false, false, 96, 134), 60);
                audioProof.Tick(idle, 60);
                if (audioProof.VmTrace.ActiveScriptName != "CONFIG3.BIN" ||
                    audioProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                    failures.Add($"CONFIG3 entry failed: active={audioProof.VmTrace.ActiveScriptName}, " +
                                 $"stop={audioProof.VmTrace.StopReason}@0x{audioProof.VmTrace.StopByteOffset:X}, " +
                                 $"opcode=0x{audioProof.VmTrace.StopOpcode:X}, detail={audioProof.VmTrace.StopLabel}.");

                void ActivateAudioControl(int expectedIndex, int x, int y)
                {
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    audioProof.Tick(neutral, 60);
                    audioProof.Vm.TryGetLocalInteger(0x3F6, out var hovered);
                    audioProof.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    audioProof.Tick(neutral, 60);
                    if (hovered != expectedIndex || audioProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                        failures.Add($"CONFIG3 control {expectedIndex} failed: hovered={hovered}, " +
                                     $"stop={audioProof.VmTrace.StopReason}@0x{audioProof.VmTrace.StopByteOffset:X}.");
                }
                int AudioVolume(int bank)
                {
                    audioProof.Vm.AudioState.TryGetNativeVolumeBank(bank, out var value);
                    return value;
                }
                int AudioEnable(int bank)
                {
                    audioProof.Vm.AudioState.TryGetNativeEnableBank(bank, out var value);
                    return value;
                }

                var authoredDefaults = new[] { 10000, 6000, 5000, 10000 };
                for (var bank = 0; bank < 4; bank++)
                {
                    ActivateAudioControl(6 + bank, 595, 41 + bank * 44);
                    if (AudioVolume(bank) != authoredDefaults[bank] - 500)
                        failures.Add($"CONFIG3 bank {bank} decrement mismatch: {AudioVolume(bank)}.");
                    ActivateAudioControl(10 + bank, 616, 41 + bank * 44);
                    if (AudioVolume(bank) != authoredDefaults[bank])
                        failures.Add($"CONFIG3 bank {bank} increment mismatch: {AudioVolume(bank)}.");
                }
                var presetValues = new[] { 0, 2500, 5000, 7500, 10000 };
                for (var preset = 0; preset < presetValues.Length; preset++)
                    for (var bank = 0; bank < 4; bank++)
                    {
                        ActivateAudioControl(22 + preset * 4 + bank, 403 + preset * 40, 62 + bank * 44);
                        if (AudioVolume(bank) != presetValues[preset])
                            failures.Add($"CONFIG3 bank {bank} preset {preset} mismatch: {AudioVolume(bank)}.");
                    }
                for (var bank = 0; bank < 4; bank++)
                {
                    ActivateAudioControl(42 + bank, 686, 62 + bank * 44);
                    if (AudioVolume(bank) != authoredDefaults[bank])
                        failures.Add($"CONFIG3 bank {bank} Default mismatch: {AudioVolume(bank)}.");
                }

                ActivateAudioControl(18, 686, 40);
                if (AudioEnable(1) != 0 || AudioEnable(2) != 0 || AudioEnable(3) != 0)
                    failures.Add("CONFIG3 Overall Off did not disable all three authored audio banks.");
                ActivateAudioControl(14, 648, 40);
                if (AudioEnable(1) != 1 || AudioEnable(2) != 1 || AudioEnable(3) != 1)
                    failures.Add("CONFIG3 Overall On did not enable all three authored audio banks.");
                for (var bank = 1; bank <= 3; bank++)
                {
                    ActivateAudioControl(18 + bank, 686, 40 + bank * 44);
                    if (AudioEnable(bank) != 0) failures.Add($"CONFIG3 bank {bank} Off mismatch.");
                    ActivateAudioControl(14 + bank, 648, 40 + bank * 44);
                    if (AudioEnable(bank) != 1) failures.Add($"CONFIG3 bank {bank} On mismatch.");
                }

                for (var bank = 0; bank < 4; bank++)
                {
                    ActivateAudioControl(49 + bank, 483, 41 + bank * 44);
                    if (AudioVolume(bank) != 5000)
                        failures.Add($"CONFIG3 bank {bank} slider midpoint mismatch: {AudioVolume(bank)}.");
                }
                ActivateAudioControl(46, 603, 106);
                ActivateAudioControl(47, 603, 150);
                audioProof.Vm.AudioState.TryGetChannel(3, out var firstTestSfx);
                var firstTestSfxSerial = firstTestSfx?.PlaybackRequestSerial ?? 0;
                ActivateAudioControl(47, 603, 150);
                ActivateAudioControl(48, 603, 194);
                if (audioProof.Vm.AudioState.BgmSoundId != 0x1D ||
                    audioProof.Vm.AudioState.BgmLoopMode != 1 ||
                    !audioProof.Vm.AudioState.TryGetChannel(3, out var testSfx) || testSfx.SoundId != 0x44F0 ||
                    testSfx.PlaybackRequestSerial <= firstTestSfxSerial ||
                    audioProof.Vm.AudioState.VoiceSoundId != 0x46BB)
                    failures.Add("CONFIG3 authored BGM/SFX/Voice test IDs, buses, or repeat-request identity differ.");

                ActivateAudioControl(5, 63, 525);
                if (AudioVolume(0) != 10000 || AudioVolume(1) != 6000 ||
                    AudioVolume(2) != 5000 || AudioVolume(3) != 10000 ||
                    AudioEnable(1) != 1 || AudioEnable(2) != 1 || AudioEnable(3) != 1)
                    failures.Add("CONFIG3 page Default differs from INITCONFIG/INITCONFIG2 audio state.");

                var audioPreview = Sys4RenderPreview.Compose(_vfs, audioProof.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, audioProof.Vm.SceneEntityState,
                    audioProof.Vm.FieldRenderState, CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight));
                var audioPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-audio-controls.png");
                WriteSnapshot(audioPath, audioPreview.Texture.GetPixels32(), LegacyRenderWidth, LegacyRenderHeight);
                Destroy(audioPreview.Texture);

                // Current settings survive CONFIG closure/re-entry in the live session.
                // PP3 will serialize this same state to the workspace configuration file.
                ActivateAudioControl(27, 443, 106);
                audioSession.ReturnToTitle();
                var reopened = audioSession.StartConfiguration(TitleBgmTrackNumber, 1);
                reopened.Vm.AudioState.TryGetNativeVolumeBank(1, out var reopenedMusic);
                if (reopenedMusic != 2500)
                    failures.Add($"CONFIG3 session persistence mismatch: music={reopenedMusic}.");
            }
            catch (Exception exception)
            {
                failures.Add($"CONFIG3 authentic control replay failed: {exception.Message}");
            }
        }
        if (_vfs != null)
        {
            try
            {
                var characterSession = new GameSession(_vfs);
                var characterProof = characterSession.StartConfiguration(TitleBgmTrackNumber, 1);
                var idle = new Sys4InputSnapshot(true, false, false, false, 96, 178);
                characterProof.Tick(idle, 60);
                characterProof.Tick(new Sys4InputSnapshot(true, true, false, false, 96, 178), 60);
                characterProof.Tick(idle, 60);
                if (characterProof.VmTrace.ActiveScriptName != "CONFIG4.BIN" ||
                    characterProof.VmTrace.ExternalScriptDepth != 1 ||
                    characterProof.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                    failures.Add($"CONFIG4 entry failed: active={characterProof.VmTrace.ActiveScriptName}, " +
                                 $"depth={characterProof.VmTrace.ExternalScriptDepth}, " +
                                 $"stop={characterProof.VmTrace.StopReason}@0x{characterProof.VmTrace.StopByteOffset:X}, " +
                                 $"opcode=0x{characterProof.VmTrace.StopOpcode:X}, detail={characterProof.VmTrace.StopLabel}.");

                (bool Enabled, int X, int Y, int Width, int Height) CharacterControl(int expectedIndex)
                {
                    // CONFIG4 passes parallel local tables to native hit-test opcode
                    // 0x12E: records at local 5 are enable/x-size/y-size metadata,
                    // while locals 0x195 and 0x1F9 contain authored X/Y origins.
                    var record = 5 + expectedIndex * 4;
                    if (!characterProof.Vm.TryGetLocalInteger(unchecked((uint)record), out var disabledMarker) ||
                        !characterProof.Vm.TryGetLocalInteger(unchecked((uint)(record + 1)), out var width) ||
                        !characterProof.Vm.TryGetLocalInteger(unchecked((uint)(record + 3)), out var height) ||
                        !characterProof.Vm.TryGetLocalInteger(unchecked((uint)(0x195 + expectedIndex)), out var x) ||
                        !characterProof.Vm.TryGetLocalInteger(unchecked((uint)(0x1F9 + expectedIndex)), out var y))
                        throw new InvalidOperationException(
                            $"CONFIG4 control {expectedIndex} authored rectangle is unavailable.");
                    return (disabledMarker == 0, x, y, width, height);
                }

                void HoverCharacterControl(int expectedIndex)
                {
                    var control = CharacterControl(expectedIndex);
                    var x = control.X + control.Width / 2;
                    var y = control.Y + control.Height / 2;
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    characterProof.Tick(neutral, 60);
                    characterProof.Vm.TryGetLocalInteger(0x3F6, out var hovered);
                    var expectedHover = control.Enabled ? expectedIndex : -1;
                    if (hovered != expectedHover)
                        failures.Add($"CONFIG4 region {expectedIndex} hover mismatch: " +
                                     $"enabled={control.Enabled}, expected={expectedHover}, actual={hovered}.");
                }

                void ActivateCharacterControl(int expectedIndex)
                {
                    var control = CharacterControl(expectedIndex);
                    if (!control.Enabled)
                        throw new InvalidOperationException($"CONFIG4 control {expectedIndex} is authored disabled.");
                    var x = control.X + control.Width / 2;
                    var y = control.Y + control.Height / 2;
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    characterProof.Tick(neutral, 60);
                    characterProof.Vm.TryGetLocalInteger(0x3F6, out var hovered);
                    var dispatchesBefore = characterProof.Vm.InputState.CallbackDispatchCount;
                    characterProof.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    characterProof.Tick(neutral, 60);
                    if (hovered != expectedIndex ||
                        characterProof.Vm.InputState.CallbackDispatchCount <= dispatchesBefore ||
                        characterProof.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                        characterProof.VmTrace.ActiveScriptName != "CONFIG4.BIN")
                        failures.Add($"CONFIG4 control {expectedIndex} failed: hovered={hovered}, " +
                                     $"dispatch={dispatchesBefore}->{characterProof.Vm.InputState.CallbackDispatchCount}, " +
                                     $"active={characterProof.VmTrace.ActiveScriptName}, " +
                                     $"stop={characterProof.VmTrace.StopReason}@0x{characterProof.VmTrace.StopByteOffset:X}.");
                }

                for (var index = 0; index < 81; index++)
                {
                    var control = CharacterControl(index);
                    if (control.Width <= 0 || control.Height <= 0)
                        failures.Add($"CONFIG4 control {index} has invalid authored size " +
                                     $"{control.Width}x{control.Height}.");
                    HoverCharacterControl(index);
                }

                characterProof.Vm.TryGetLocalInteger(0xBDC, out var maximumScrollOffset);
                var characterCount = maximumScrollOffset + 14;
                if (characterCount < 14)
                    failures.Add($"CONFIG4 character count is invalid: max_scroll={maximumScrollOffset}.");
                var initialColors = new int[Math.Max(14, characterCount)];
                var initialVoiceSuppression = new int[initialColors.Length];
                for (var character = 0; character < initialColors.Length; character++)
                {
                    characterProof.Vm.TryGetGlobalInteger(unchecked((uint)(0x3225 + character)), out initialColors[character]);
                    characterProof.Vm.TryGetGlobalInteger(unchecked((uint)(0x2C84 + character)), out initialVoiceSuppression[character]);
                }

                // CONFIG4's selected row starts at character zero. Prove the six
                // component arrows are reversible and the first preset is the
                // exact script-authored packed color, then restore with Default.
                characterProof.Vm.TryGetGlobalInteger(0x3225, out var initialCharacterColor);
                ActivateCharacterControl(66);
                characterProof.Vm.TryGetGlobalInteger(0x3225, out var redDownColor);
                ActivateCharacterControl(67);
                characterProof.Vm.TryGetGlobalInteger(0x3225, out var redRestoredColor);
                ActivateCharacterControl(68);
                ActivateCharacterControl(69);
                ActivateCharacterControl(70);
                ActivateCharacterControl(71);
                if (redDownColor == initialCharacterColor || redRestoredColor != initialCharacterColor)
                    failures.Add($"CONFIG4 RGB arrow mismatch: initial=0x{initialCharacterColor:X6}, " +
                                 $"down=0x{redDownColor:X6}, restored=0x{redRestoredColor:X6}.");
                ActivateCharacterControl(73);
                characterProof.Vm.TryGetGlobalInteger(0x3225, out var presetCharacterColor);
                if (presetCharacterColor != 0x910049)
                    failures.Add($"CONFIG4 first authored color preset mismatch: 0x{presetCharacterColor:X6}.");
                ActivateCharacterControl(72);

                // Third visible row is the first voiced main-character row in the
                // translated data. Test/Off/On exercise native FE824/2C84 arrays.
                ActivateCharacterControl(12);
                var voiceRequestsBefore = characterProof.Vm.AudioState.VoicePlayRequestCount;
                ActivateCharacterControl(26);
                var voiceRequestsAfterFirst = characterProof.Vm.AudioState.VoicePlayRequestCount;
                ActivateCharacterControl(26);
                if (voiceRequestsAfterFirst <= voiceRequestsBefore ||
                    characterProof.Vm.AudioState.VoicePlayRequestCount <= voiceRequestsAfterFirst)
                    failures.Add("CONFIG4 repeated voiced-character Test did not submit two script-authored requests.");
                // 2C84 is a suppression array: the visible Off button writes one,
                // while On clears it. Preserve that native polarity explicitly.
                ActivateCharacterControl(54);
                characterProof.Vm.TryGetGlobalInteger(0x2C86, out var voiceOff);
                ActivateCharacterControl(40);
                characterProof.Vm.TryGetGlobalInteger(0x2C86, out var voiceOn);
                if (voiceOff != 1 || voiceOn != 0)
                    failures.Add($"CONFIG4 voiced-character Off/On mismatch: {voiceOff}/{voiceOn}.");

                characterProof.Vm.TryGetLocalInteger(0xBDA, out var scrollBefore);
                ActivateCharacterControl(9);
                characterProof.Vm.TryGetLocalInteger(0xBDA, out var scrollAfter);
                if (scrollAfter <= scrollBefore)
                    failures.Add($"CONFIG4 roster down-scroll mismatch: {scrollBefore}->{scrollAfter}.");

                // Every non-navigation CONFIG4 region must dispatch through its
                // authored callback and return to the CONFIG4 wait. Tabs 0..4 are
                // already activated by the CONFIG1/2/3/4 navigation proofs above.
                for (var index = 5; index < 81; index++)
                    if (CharacterControl(index).Enabled)
                        ActivateCharacterControl(index);

                ActivateCharacterControl(5);
                for (var character = 0; character < initialColors.Length; character++)
                {
                    characterProof.Vm.TryGetGlobalInteger(unchecked((uint)(0x3225 + character)), out var defaultColor);
                    characterProof.Vm.TryGetGlobalInteger(unchecked((uint)(0x2C84 + character)), out var defaultVoice);
                    if (defaultColor != initialColors[character] ||
                        defaultVoice != initialVoiceSuppression[character])
                    {
                        failures.Add($"CONFIG4 page Default mismatch at character {character}: " +
                                     $"color=0x{initialColors[character]:X6}->0x{defaultColor:X6}, " +
                                     $"voice={initialVoiceSuppression[character]}->{defaultVoice}.");
                        break;
                    }
                }

                characterProof.Vm.TryGetLocalInteger(0xBDA, out var currentScrollOffset);
                for (var attempt = 0; currentScrollOffset > 0 && attempt <= maximumScrollOffset; attempt++)
                {
                    ActivateCharacterControl(8);
                    characterProof.Vm.TryGetLocalInteger(0xBDA, out currentScrollOffset);
                }
                if (currentScrollOffset != 0)
                    failures.Add($"CONFIG4 roster failed to return to first page: {currentScrollOffset}.");

                ActivateCharacterControl(12);
                ActivateCharacterControl(73);
                characterProof.Vm.TryGetGlobalInteger(0x3227, out var sliderBaseColor);
                ActivateCharacterControl(78);
                characterProof.Vm.TryGetGlobalInteger(0x3227, out var redSliderColor);
                ActivateCharacterControl(73);
                ActivateCharacterControl(79);
                characterProof.Vm.TryGetGlobalInteger(0x3227, out var greenSliderColor);
                ActivateCharacterControl(73);
                ActivateCharacterControl(80);
                characterProof.Vm.TryGetGlobalInteger(0x3227, out var blueSliderColor);
                if (((sliderBaseColor ^ redSliderColor) & 0xFF0000) == 0 ||
                    ((sliderBaseColor ^ greenSliderColor) & 0x00FF00) == 0 ||
                    ((sliderBaseColor ^ blueSliderColor) & 0x0000FF) == 0)
                    failures.Add($"CONFIG4 RGB slider family mismatch: base=0x{sliderBaseColor:X6}, " +
                                 $"red=0x{redSliderColor:X6}, green=0x{greenSliderColor:X6}, " +
                                 $"blue=0x{blueSliderColor:X6}.");

                // Live-session state survives CONFIG closure/re-entry. PP3 will
                // persist the same globals to the workspace configuration file.
                ActivateCharacterControl(12);
                ActivateCharacterControl(73);
                ActivateCharacterControl(54);
                characterProof.Vm.TryGetGlobalInteger(0x3227, out var persistedColor);
                characterProof.Vm.TryGetGlobalInteger(0x2C86, out var persistedVoice);
                characterSession.ReturnToTitle();
                var reopenedCharacter = characterSession.StartConfiguration(TitleBgmTrackNumber, 1);
                const int characterTabIndex = 3;
                var tabRecord = 5 + characterTabIndex * 4;
                reopenedCharacter.Vm.TryGetLocalInteger(unchecked((uint)(tabRecord + 1)), out var tabWidth);
                reopenedCharacter.Vm.TryGetLocalInteger(unchecked((uint)(tabRecord + 3)), out var tabHeight);
                reopenedCharacter.Vm.TryGetLocalInteger(0x195 + characterTabIndex, out var tabLeft);
                reopenedCharacter.Vm.TryGetLocalInteger(0x1F9 + characterTabIndex, out var tabTop);
                var tabX = tabLeft + tabWidth / 2;
                var tabY = tabTop + tabHeight / 2;
                var tabNeutral = new Sys4InputSnapshot(true, false, false, false, tabX, tabY);
                reopenedCharacter.Tick(tabNeutral, 60);
                reopenedCharacter.Tick(new Sys4InputSnapshot(true, true, false, false, tabX, tabY), 60);
                reopenedCharacter.Tick(tabNeutral, 60);
                reopenedCharacter.Vm.TryGetGlobalInteger(0x3227, out var reopenedColor);
                reopenedCharacter.Vm.TryGetGlobalInteger(0x2C86, out var reopenedVoice);
                if (reopenedCharacter.VmTrace.ActiveScriptName != "CONFIG4.BIN" ||
                    reopenedColor != persistedColor || reopenedVoice != persistedVoice)
                    failures.Add($"CONFIG4 session persistence mismatch: " +
                                 $"active={reopenedCharacter.VmTrace.ActiveScriptName}, " +
                                 $"color=0x{persistedColor:X6}->0x{reopenedColor:X6}, " +
                                 $"voice={persistedVoice}->{reopenedVoice}.");

                var characterPreview = Sys4RenderPreview.Compose(_vfs, reopenedCharacter.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, reopenedCharacter.Vm.SceneEntityState,
                    reopenedCharacter.Vm.FieldRenderState, CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight),
                    reopenedCharacter.Vm.TextState, ConfigurationMode7Anchor("CONFIG4.BIN"));
                var characterPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-character-entry.png");
                WriteSnapshot(characterPath, characterPreview.Texture.GetPixels32(), LegacyRenderWidth, LegacyRenderHeight);
                Destroy(characterPreview.Texture);
            }
            catch (Exception exception)
            {
                failures.Add($"CONFIG4 authentic entry failed: {exception.Message}");
            }

            try
            {
                static void EnterGamepadPage(ConfigurationInfo configuration)
                {
                    const int tabIndex = 4;
                    var record = 5 + tabIndex * 4;
                    configuration.Vm.TryGetLocalInteger(unchecked((uint)(record + 1)), out var width);
                    configuration.Vm.TryGetLocalInteger(unchecked((uint)(record + 3)), out var height);
                    configuration.Vm.TryGetLocalInteger(unchecked((uint)(0x195 + tabIndex)), out var left);
                    configuration.Vm.TryGetLocalInteger(unchecked((uint)(0x1F9 + tabIndex)), out var top);
                    var x = left + width / 2;
                    var y = top + height / 2;
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    configuration.Tick(neutral, 60);
                    configuration.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    configuration.Tick(neutral, 60);
                }

                static void ActivateGamepadControl(ConfigurationInfo configuration, int index)
                {
                    var record = 5 + index * 4;
                    var hasMarker = configuration.Vm.TryGetLocalInteger(unchecked((uint)record), out var marker);
                    var hasWidth = configuration.Vm.TryGetLocalInteger(unchecked((uint)(record + 1)), out var width);
                    var hasHeight = configuration.Vm.TryGetLocalInteger(unchecked((uint)(record + 3)), out var height);
                    var hasLeft = configuration.Vm.TryGetLocalInteger(unchecked((uint)(0x325 + index)), out var left);
                    var hasTop = configuration.Vm.TryGetLocalInteger(unchecked((uint)(0x3ED + index)), out var top);
                    // Generated grid records leave enabled marker sparse; absent local
                    // storage has SYS4's integer-zero value and therefore means enabled.
                    if ((hasMarker && marker != 0) || !hasWidth || width <= 0 ||
                        !hasHeight || height <= 0 || !hasLeft || !hasTop)
                        throw new InvalidOperationException($"CONFIG5 control {index} has invalid authored hit-table data: " +
                                                            $"marker={hasMarker}/{marker}, size={hasWidth}/{width}x{hasHeight}/{height}, " +
                                                            $"origin={hasLeft}/{left},{hasTop}/{top}.");
                    var x = left + width / 2;
                    var y = top + height / 2;
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    configuration.Tick(neutral, 60);
                    configuration.Vm.TryGetLocalInteger(0x7DD, out var hovered);
                    if (hovered != index)
                        throw new InvalidOperationException($"CONFIG5 hover mismatch: expected {index}, got {hovered}.");
                    var dispatches = configuration.Vm.InputState.ManagerCallbackDispatchCount;
                    configuration.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
                    configuration.Tick(neutral, 60);
                    if (configuration.Vm.InputState.ManagerCallbackDispatchCount <= dispatches ||
                        configuration.VmTrace.ActiveScriptName != "CONFIG5.BIN" ||
                        configuration.VmTrace.StopReason != Sys4VmStopReason.Waiting)
                        throw new InvalidOperationException($"CONFIG5 control {index} did not dispatch and return to its wait loop.");
                }

                // Native field +0x898 is raw WinMM JOYCAPSA.wNumButtons.
                // Zero blocks CONFIG5 exactly as authored; OS device presence alone is not recognition proof.
                var unavailable = new GameSession(_vfs).StartConfiguration(TitleBgmTrackNumber, 1);
                EnterGamepadPage(unavailable);
                unavailable.Vm.TryGetGlobalInteger(0xFD49B, out var unavailableMaximum);
                if (unavailable.VmTrace.ActiveScriptName != "CONFIG1.BIN" ||
                    unavailableMaximum != 0)
                    failures.Add($"CONFIG5 unavailable-device gate mismatch: active={unavailable.VmTrace.ActiveScriptName}, " +
                                 $"max={unavailableMaximum}.");

                var gamepadSession = new GameSession(_vfs);
                var gamepadProof = gamepadSession.StartConfiguration(TitleBgmTrackNumber, 1, 16);
                EnterGamepadPage(gamepadProof);
                gamepadProof.Vm.TryGetLocalInteger(0, out var gamepadControlCount);
                gamepadProof.Vm.TryGetGlobalInteger(0xFD49B, out var nativeButtonCount);
                if (gamepadProof.VmTrace.ActiveScriptName != "CONFIG5.BIN" ||
                    gamepadControlCount != 102 || nativeButtonCount != 16)
                    failures.Add($"CONFIG5 entry mismatch: active={gamepadProof.VmTrace.ActiveScriptName}, " +
                                 $"controls={gamepadControlCount}, buttons={nativeButtonCount}.");

                // Original-engine oracle: from Confirm / Advance Text button 8
                // (hit index 13), one left-stick sample selects button 7 (index 12).
                // CONFIG5's authored adjacency already encodes 13 -> 12; this also
                // proves one held host sample is not reused by every 1 ms VM slice.
                const int confirmButtonEightIndex = 13;
                var leftNavigationRecord = 5 + confirmButtonEightIndex * 4;
                gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(leftNavigationRecord + 1)),
                    out var leftNavigationWidth);
                gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(leftNavigationRecord + 3)),
                    out var leftNavigationHeight);
                gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(0x325 + confirmButtonEightIndex)),
                    out var leftNavigationX);
                gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(0x3ED + confirmButtonEightIndex)),
                    out var leftNavigationY);
                leftNavigationX += leftNavigationWidth / 2;
                leftNavigationY += leftNavigationHeight / 2;
                gamepadProof.Tick(new Sys4InputSnapshot(true, false, false, false,
                    leftNavigationX, leftNavigationY), 60);
                gamepadProof.Vm.TryGetLocalInteger(0x7DF, out var beforeLeftSelection);
                var managerDispatchesBeforeLeft = gamepadProof.Vm.InputState.ManagerCallbackDispatchCount;
                var callbackDispatchesBeforeLeft = gamepadProof.Vm.InputState.CallbackDispatchCount;
                gamepadProof.Tick(new Sys4InputSnapshot(true, false, false, false,
                    leftNavigationX, leftNavigationY, 0, 1u << 3), 60);
                gamepadProof.Vm.TryGetLocalInteger(0x7DF, out var oneSampleSelection);
                var leftManagerDispatches = gamepadProof.Vm.InputState.ManagerCallbackDispatchCount -
                                            managerDispatchesBeforeLeft;
                var leftCallbackDispatches = gamepadProof.Vm.InputState.CallbackDispatchCount -
                                             callbackDispatchesBeforeLeft;
                gamepadProof.Vm.TryGetLocalInteger(0x35, out var buttonSevenAvailabilityMarker);
                if (beforeLeftSelection != 13 || oneSampleSelection != 12 || leftManagerDispatches != 1)
                    failures.Add($"CONFIG5 one-sample left navigation mismatch: " +
                                 $"before={beforeLeftSelection}, after={oneSampleSelection}, " +
                                 $"manager_dispatches={leftManagerDispatches}, " +
                                 $"callbacks={leftCallbackDispatches}, marker12={buttonSevenAvailabilityMarker}; " +
                                 $"expected 13->12/1.");
                gamepadProof.Tick(new Sys4InputSnapshot(true, false, false, false,
                    leftNavigationX, leftNavigationY), 60);

                // Hover every authored control; activate Default plus all 96 assignments.
                for (var index = 0; index < 102; index++)
                {
                    if (index < 5)
                    {
                        var record = 5 + index * 4;
                        gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(record + 1)), out var width);
                        gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(record + 3)), out var height);
                        gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(0x325 + index)), out var left);
                        gamepadProof.Vm.TryGetLocalInteger(unchecked((uint)(0x3ED + index)), out var top);
                        var neutral = new Sys4InputSnapshot(true, false, false, false,
                            left + width / 2, top + height / 2);
                        gamepadProof.Tick(neutral, 60);
                        gamepadProof.Vm.TryGetLocalInteger(0x7DD, out var hovered);
                        if (hovered != index)
                            failures.Add($"CONFIG5 navigation hover mismatch: expected {index}, got {hovered}.");
                    }
                    else
                    {
                        ActivateGamepadControl(gamepadProof, index);
                    }
                }

                ActivateGamepadControl(gamepadProof, 5);
                var defaultBindings = new[] { 0, 3, 2, 1, 6, 7 };
                for (var index = 0; index < defaultBindings.Length; index++)
                {
                    gamepadProof.Vm.TryGetGlobalInteger(unchecked((uint)(0x3211 + index)), out var globalBinding);
                    gamepadProof.Vm.InputState.TryGetNativeBinding(index, out var nativeBinding);
                    if (globalBinding != defaultBindings[index] || nativeBinding != defaultBindings[index])
                        failures.Add($"CONFIG5 default binding {index} mismatch: global={globalBinding}, " +
                                     $"native={nativeBinding}, expected={defaultBindings[index]}.");
                }

                // Button 3 belongs to action row one. Assigning it to row zero swaps
                // row one's binding with row zero's former button zero.
                ActivateGamepadControl(gamepadProof, 6 + 3);
                gamepadProof.Vm.TryGetGlobalInteger(0x3211, out var remappedFirst);
                gamepadProof.Vm.TryGetGlobalInteger(0x3212, out var remappedSecond);
                gamepadProof.Vm.InputState.TryGetNativeBinding(0, out var nativeFirst);
                gamepadProof.Vm.InputState.TryGetNativeBinding(1, out var nativeSecond);
                if (remappedFirst != 3 || remappedSecond != 0 || nativeFirst != 3 || nativeSecond != 0)
                    failures.Add($"CONFIG5 conflict swap mismatch: globals={remappedFirst},{remappedSecond}, " +
                                 $"native={nativeFirst},{nativeSecond}.");

                gamepadSession.ReturnToTitle();
                var reopenedGamepad = gamepadSession.StartConfiguration(TitleBgmTrackNumber, 1, 16);
                EnterGamepadPage(reopenedGamepad);
                reopenedGamepad.Vm.TryGetGlobalInteger(0x3211, out var reopenedFirst);
                reopenedGamepad.Vm.TryGetGlobalInteger(0x3212, out var reopenedSecond);
                reopenedGamepad.Vm.InputState.TryGetNativeBinding(0, out var reopenedNativeFirst);
                reopenedGamepad.Vm.InputState.TryGetNativeBinding(1, out var reopenedNativeSecond);
                if (reopenedGamepad.VmTrace.ActiveScriptName != "CONFIG5.BIN" ||
                    reopenedFirst != 3 || reopenedSecond != 0 ||
                    reopenedNativeFirst != 3 || reopenedNativeSecond != 0)
                    failures.Add($"CONFIG5 session persistence mismatch: active={reopenedGamepad.VmTrace.ActiveScriptName}, " +
                                 $"globals={reopenedFirst},{reopenedSecond}, " +
                                 $"native={reopenedNativeFirst},{reopenedNativeSecond}.");

                gamepadSession.TitleInputState.TryGetNativeBinding(0, out var titleFirst);
                gamepadSession.TitleInputState.TryGetNativeBinding(1, out var titleSecond);
                if (titleFirst != 3 || titleSecond != 0)
                    failures.Add($"CONFIG5 title binding propagation mismatch: {titleFirst},{titleSecond}.");

                var gamepadPreview = Sys4RenderPreview.Compose(_vfs, reopenedGamepad.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, reopenedGamepad.Vm.SceneEntityState,
                    reopenedGamepad.Vm.FieldRenderState, CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight),
                    reopenedGamepad.Vm.TextState, ConfigurationMode7Anchor("CONFIG5.BIN"));
                var gamepadPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "configuration-gamepad-controls.png");
                WriteSnapshot(gamepadPath, gamepadPreview.Texture.GetPixels32(), LegacyRenderWidth, LegacyRenderHeight);
                Destroy(gamepadPreview.Texture);

                // Physical-controller regression: user changed Text Speed and Overall Volume,
                // then entered CONFIG5 with raw button zero. Native defaults map that button to
                // both action 4 and the internal seventh action 10, yielding sample 0x410.
                // Reproduce that exact VM input shape in-process; capture only Unity framebuffer.
                var crossPageSession = new GameSession(_vfs);
                var crossPage = crossPageSession.StartConfiguration(TitleBgmTrackNumber, 1, 16);
                void ActivateWithPhysicalButtonZero(int x, int y)
                {
                    var neutral = new Sys4InputSnapshot(true, false, false, false, x, y);
                    crossPage.Tick(neutral, 60);
                    crossPage.Tick(new Sys4InputSnapshot(true, false, false, false, x, y,
                        0x410, 0x410), 60);
                    crossPage.Tick(neutral, 60);
                }

                ActivateWithPhysicalButtonZero(96, 90);  // Text tab.
                ActivateWithPhysicalButtonZero(595, 41); // Text Speed decrement.
                ActivateWithPhysicalButtonZero(616, 41); // Text Speed increment.
                ActivateWithPhysicalButtonZero(96, 134); // Audio tab.
                ActivateWithPhysicalButtonZero(595, 41); // Overall Volume decrement.
                ActivateWithPhysicalButtonZero(616, 41); // Overall Volume increment.
                ActivateWithPhysicalButtonZero(96, 222); // Gamepad tab.
                if (crossPage.VmTrace.ActiveScriptName != "CONFIG5.BIN")
                    failures.Add($"CONFIG5 cross-page physical route mismatch: {crossPage.VmTrace.ActiveScriptName}.");
                var crossPagePreview = Sys4RenderPreview.Compose(_vfs, crossPage.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, crossPage.Vm.SceneEntityState,
                    crossPage.Vm.FieldRenderState, CreateTitlePixels(LegacyRenderWidth, LegacyRenderHeight),
                    crossPage.Vm.TextState, ConfigurationMode7Anchor("CONFIG5.BIN"));
                if (crossPagePreview.EntityPositions.Count != 0)
                    failures.Add("CONFIG5 cross-page controls leaked entity transforms: " +
                                 string.Join('|', crossPagePreview.EntityPositions));
                var crossPagePath = Path.Combine(Path.GetDirectoryName(snapshotPath)!,
                    "configuration-gamepad-cross-page.png");
                WriteSnapshot(crossPagePath, crossPagePreview.Texture.GetPixels32(),
                    LegacyRenderWidth, LegacyRenderHeight);
                Destroy(crossPagePreview.Texture);

                gamepadSession.ReturnToTitle();
                var gamepadGameplay = gamepadSession.StartNewGame();
                gamepadGameplay.Vm.InputState.TryGetNativeBinding(0, out var gameplayFirst);
                gamepadGameplay.Vm.InputState.TryGetNativeBinding(1, out var gameplaySecond);
                if (gameplayFirst != 3 || gameplaySecond != 0)
                    failures.Add($"CONFIG5 gameplay binding propagation mismatch: {gameplayFirst},{gameplaySecond}.");
            }
            catch (Exception exception)
            {
                failures.Add($"CONFIG5 authentic entry failed: {exception.Message}");
            }
        }
        var diagnosticSnapshotPath = ArgumentValue("--diagnostic-snapshot") ??
                                     Path.Combine(Path.GetDirectoryName(snapshotPath)!, "prologue-ready.png");
        var diagnosticPixels = WriteDiagnosticSnapshot(Path.GetFullPath(diagnosticSnapshotPath), prologue);
        if (diagnosticPixels < 800000)
            failures.Add($"Diagnostic snapshot contains too little rendered content: {diagnosticPixels} non-black pixels.");

        var vmRenderSnapshotPath = ArgumentValue("--vm-render-snapshot") ??
                                   Path.Combine(Path.GetDirectoryName(snapshotPath)!, "vm-render-preview.png");
        var agfDecodeSnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "so023-decoded.png");
        var vmRenderPixels = 0;
        var vmRenderedLayers = 0;
        var vmMissingLayers = 0;
        var vmRenderSources = "";
        var vmRenderHash = "";
        var agfDecodeHash = "";
        var selectionSnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "vm-selection-preview.png");
        var beginGameSnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "begin-game-boundary.png");
        var beginGamePhaseSnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "begin-game-phase.png");
        var srpgEntrySnapshotPath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "srpg-entry.png");
        var selectionBefore = int.MinValue;
        var selectionIntermediate = int.MinValue;
        var selectionAfter = int.MinValue;
        var selectionHash = "";
        var selectionProbe = "";
        var hostOverlayIsolation = "";
        var coldClickProbe = "";
        var aimClickProbe = "";
        var selectionTooltip = "";
        var selectionTextEmissions = 0;
        var selectionLineEnds = 0;
        GameTickResult? selectionTickResult = null;
        GameTickResult? beginGameTickResult = null;
        var beginGameStateAfterPress = int.MinValue;
        var beginGameStateAfterTimer = int.MinValue;
        var beginGameTimerDispatches = 0;
        var beginGameHash = "";
        var beginGamePhaseHash = "";
        var srpgEntryHash = "";
        var srpgEntryPixels = 0;
        var srpgFieldTextures = "";
        var srpgRenderTextures = "";
        var srpgRenderLayers = "";
        var srpgCommittedLayers = "";
        var srpgTargetSnapshots = "";
        var srpgFieldRectangles = "";
        var srpgFieldBlits = "";
        var beginGameTransition238 = 0;
        var beginGameTransition24E = 0;
        uint beginGameTransitionFlags = 0;
        var beginGameTransition238Count = 0;
        var beginGameTransition24ECount = 0;
        var beginGameTransition21CCount = 0;
        var beginGamePointer2DIndexes = 0;
        var beginGameIntegerBlockCopies = 0;
        var beginGameIntegerBlockElements = 0;
        var beginGameStringAssignments = 0;
        var beginGameIntegerZeroFills = 0;
        var beginGameIntegerZeroFillElements = 0;
        var beginGameExternalCalls = 0;
        var beginGameExternalReturns = 0;
        var beginGameRootTransitions = 0;
        var beginGameStartupStop = 0;
        var beginGameCompletedSceneStop = 0;
        var beginGameCompletedSceneInstructions = 0;
        var beginGameCompletedTutorialInstructions = 0;
        var beginGameSchedulerReturns = 0;
        var beginGameSchedulerStop = 0;
        var beginGameSceneSlotResets = 0;
        var beginGameSceneSlotSets = 0;
        var beginGameSceneSlotPrimary4 = 0;
        var beginGameSceneSlotMirror148 = 0;
        var beginGameBgmResets = 0;
        var beginGameBgmFadeCompletions = 0;
        var beginGameBgmPlayRequests = 0;
        var beginGameBgmBackendStarts = 0;
        var beginGameBgmReuses = 0;
        var beginGameBgmSoundId = 0;
        var beginGameBgmLoopMode = 0;
        var beginGameBgmVolumeApplies = 0;
        var beginGameBgmAppliedVolume = -1;
        var beginGameBgmFadeRequests = 0;
        var beginGameBgmFadeForcedCompletions = 0;
        var beginGameBgmFadeTarget = 0;
        var beginGameBgmFadeRawDuration = 0;
        var beginGameBgmFadeDurationTicks = 0;
        var beginGameBgmFadeStep = 0;
        var beginGameBgmFadeProgress = 0;
        var beginGameSpriteBatchGroups = 0;
        var beginGameSpriteBatchCells = 0;
        var beginGameSpriteBatchLastGroup = 0;
        var beginGameSoundPlays = 0;
        var beginGameSoundRestarts = 0;
        var beginGameSoundLoopRestarts = 0;
        var beginGameSoundStops = 0;
        var beginGameSoundIgnoredControls = 0;
        var beginGameSoundPendingClears = 0;
        var beginGameSoundActiveChannels = 0;
        var beginGameSoundLastRestartChannel = -1;
        var beginGameSoundLastRestartLoopMode = -1;
        var beginGameSoundChannel9Found = false;
        var beginGameSoundChannel9Id = -1;
        var beginGameSoundChannel9LoopMode = -1;
        var beginGameEntityPrimaryReads = 0;
        var beginGameEntitySecondaryReads = 0;
        var beginGameEntityMissingReads = 0;
        var beginGameEntityScalarReads = 0;
        var beginGameEntityScalarMissingReads = 0;
        var beginGameEntityScalarTableReads = 0;
        var beginGameEntitySwapsOrMoves = 0;
        var beginGameEntityPrimaryWrites = 0;
        var beginGameEntitySecondaryWrites = 0;
        var beginGameEntityCreatedOnWrite = 0;
        var beginGameEntityDirtyMarks = 0;
        var beginGameEntityAuxiliaryWrites = 0;
        var beginGameEntityAuxiliaryCreates = 0;
        var beginGameEntityTransform21ECalls = 0;
        var beginGameEntityTransform21FCalls = 0;
        var beginGameEntityTransform220Calls = 0;
        var beginGameEntityTransformApplied = 0;
        var beginGameEntityTransformInactive = 0;
        var beginGameEntityTransformCreated = 0;
        var beginGameEntityTransformSecondaryDirty = 0;
        var beginGameEntityWorldVectorQueries = 0;
        var beginGameEntityWorldVectorSuccesses = 0;
        var beginGameEntityWorldVectorMisses = 0;
        var beginGameEntityPresentation1FDCalls = 0;
        var beginGameEntityPresentation1FDCreates = 0;
        var beginGameEntityPresentation1FDWrites = 0;
        var beginGameEntityPresentation1FDLastId = 0;
        var beginGameEntityPresentation1FDFound = false;
        var beginGameEntityPresentation1FDField68 = 0;
        var beginGameEntityPresentation1FDX = 0;
        var beginGameEntityPresentation1FDY = 0;
        var beginGameEntityPresentation1FDZ = 0;
        var beginGameEntityPresentation1FECalls = 0;
        var beginGameEntityPresentation1FECreates = 0;
        var beginGameEntityPresentation1FEWrites = 0;
        var beginGameEntityPresentation1FELastId = 0;
        var beginGameEntityPresentation1FEFound = false;
        var beginGameEntityPresentation1FEField68 = 0;
        var beginGameEntityPresentation1FEX = 0;
        var beginGameEntityPresentation1FEY = 0;
        var beginGameEntityPresentation1FEZ = 0;
        var beginGameEntityPresentation1FEDegrees = 0;
        var beginGameEntityPresentation1FERadians = 0;
        var beginGameEntityPresentation1FFCalls = 0;
        var beginGameEntityPresentation1FFCreates = 0;
        var beginGameEntityPresentation1FFWrites = 0;
        var beginGameEntityPresentation1FFLastId = 0;
        var beginGameEntityPresentation1FFFound = false;
        var beginGameEntityPresentation1FFField68 = 0;
        var beginGameEntityPresentation1FFX = 0;
        var beginGameEntityPresentation1FFY = 0;
        var beginGameEntityPresentation1FFZ = 0;
        var beginGameSceneControlValue = 0;
        var beginGameSceneControlWrites = 0;
        var beginGameSceneControlTrueWrites = 0;
        var beginGameSceneControlFalseWrites = 0;
        var beginGameEngineQuery1C7 = 0;
        var beginGameEngineQuery1CC = 0;
        var beginGameEngineQuery1C7Result = 0;
        var beginGameEngineQuery1CCResult = 0;
        var beginGameNativeField7207C = 0;
        var beginGameMessageWaits = 0;
        var beginGameMessageWaitValue = 0;
        var beginGameMessageInputResets = 0;
        var beginGameMessageWindowInitializations = 0;
        var beginGameTextSkipCompletions = 0;
        var beginGameAutoMessageSchedules = 0;
        var beginGameFuriganaCount = 0;
        var beginGameFuriganaMode = 0;
        var beginGameFuriganaBase = "";
        var beginGameFuriganaReading = "";
        var beginGameVoiceTextResets = 0;
        var beginGameVoiceTextChannel12Cleanups = 0;
        var beginGameVoiceTextChannel12CleanupSuccesses = 0;
        var beginGameVoiceTextField14908 = 0;
        var beginGameVoiceTextField14934 = 0;
        var beginGameVoiceTextField7209C = 0;
        var beginGameVoiceTextField720A0 = 0;
        var beginGameVoiceTextField7208C = 0;
        var beginGameVoiceActivityCalls = 0;
        var beginGameVoiceActivityWholeClears = 0;
        var beginGameVoiceActivityWrites = 0;
        var beginGameVoiceActivityPreserves = 0;
        var beginGameVoiceActivityField72094 = 0;
        var beginGameVoiceActivityField72098 = 0;
        var beginGameVoiceActivitySourceSets = 0;
        var beginGameVoiceRequests = 0;
        var beginGameVoiceDirectPlays = 0;
        var beginGameVoicePendingStores = 0;
        var beginGameVoiceFadeActivations = 0;
        var beginGameVoiceSourceToggles = 0;
        var beginGameVoiceSourceWholeClears = 0;
        var beginGameVoiceSourceHighBitSets = 0;
        var beginGameVoiceAutoMessageMarks = 0;
        var beginGameVoicePlayRequests = 0;
        var beginGameVoiceBackendStarts = 0;
        var beginGameVoiceIgnoredBackends = 0;
        var beginGameVoiceSoundId = -1;
        var beginGameVoiceLoopMode = -1;
        var beginGameVoiceFadeRequests = 0;
        var beginGameVoiceFadeTarget = -1;
        var beginGameVoiceEventRequests = 0;
        var beginGameVoiceEventChannel = -1;
        uint beginGameVoiceEventCode = 0;
        var beginGameVoiceEventId = -1;
        var beginGameDisplaySlotRequests = 0;
        var beginGameDisplaySlotPendingClears = 0;
        var beginGameDisplaySlotGatedSkips = 0;
        var beginGameDisplaySlot2 = 0;
        var beginGameDisplaySlot3 = 0;
        var beginGameDisplaySlot2Found = false;
        var beginGameDisplaySlot3Found = false;
        var beginGameChannelFieldWrites = 0;
        var beginGameChannelFieldChannel = 0;
        var beginGameChannelFieldMinus10 = 0;
        var beginGameChannelFieldMinus0C = 0;
        var beginGameChannelFieldsFound = false;
        var beginGameCurrentDataStores = 0;
        uint beginGameCurrentDataStoreIndex = 0;
        var beginGameCurrentDataStoreValue = 0;
        var beginGameSceneObjectResets = 0;
        var beginGameSceneObjectTopLevelCount = 0;
        var beginGameSceneObjectCleanups = 0;
        var beginGameSceneObjectFrees = 0;
        var beginGameSceneObjectSentinelRestored = false;
        var beginGameTransition243Count = 0;
        var beginGameTransition28Count = 0;
        uint beginGameTransitionCurrentOpcode = 0;
        var beginGameTransitionCurrentSource = 0;
        var beginGameTransitionCurrentMode = 0;
        var beginGameTransitionCurrentRawDuration = 0;
        var beginGameTransitionCurrentDurationTicks = 0;
        var beginGameTransitionCurrentPixelStep = 0;
        var beginGameTransitionCurrentSegments = 0;
        var beginGameStripedTransitionFailures = 0;
        var beginGameTextureMetricQueries = 0;
        var beginGameMissingTextureMetricQueries = 0;
        var beginGameInvalidTextureMetricQueries = 0;
        var beginGameTextureLoads = 0;
        var beginGameTextureDraws = 0;
        var beginGameCallDepth = 0;
        var beginGameEntryRegistrations = 0;
        var beginGameEntryActivations = 0;
        var beginGameEntryProgressOneMarkers = 0;
        var beginGameEntryProgress = 0;
        var beginGameEntryFirst = -1;
        var beginGameEntrySecond = -1;
        var beginGameTransferFirstRoutes = 0;
        var beginGameTransferSecondRoutes = 0;
        var beginGameTransferCompletions = 0;
        var beginGameTransferResumeProbes = 0;
        uint beginGameTransferFlags = 0;
        uint beginGameTransferSavedFlags = 0;
        var beginGameTransferResume = -1;
        var beginGameTransferPendingScript = "";
        var beginGameMouseRegions = 0;
        var beginGameMouseRegionRegistrations = 0;
        var beginGameMouseRegionUpdates = 0;
        var beginGameMouseRegionUpdateMisses = 0;
        var beginGameMouseRegionOwner = "";
        var beginGameMouseRegionResets = 0;
        var beginGameMouseTrackingBegins = 0;
        var beginGameMouseHitTests = 0;
        var beginGameMouseActiveRegion = -1;
        var beginGameMouseTrackingTimeout = 0;
        var beginGameMouseTrackingInitialized = false;
        var beginGameMouseTrackingPending = false;
        var beginGameMouseLifecycleLatch = false;
        var beginGameGlobalState = int.MinValue;
        var beginGameGlobalMirror = int.MinValue;
        var beginGame228Status = 0;
        var beginGame228EntityId = 0;
        var beginGame228X = 0;
        var beginGame228Y = 0;
        var beginGame228Z = 0;
        Sys4RenderPreviewResult? automatedPreview = null;
        try
        {
            if (_vfs == null || prologue == null)
                throw new InvalidOperationException("VM render state unavailable.");
            var decodedSource = Legacy.TitleAssetResolver.LoadLegacyImage(_vfs, 0x44F3);
            WriteSnapshot(Path.GetFullPath(agfDecodeSnapshotPath), decodedSource.GetPixels32(),
                decodedSource.width, decodedSource.height);
            agfDecodeHash = Sha256(File.ReadAllBytes(agfDecodeSnapshotPath));
            if (decodedSource.width != 1024 || decodedSource.height != 1300 ||
                agfDecodeHash != "27EB755226B58083F0C7745A3CB0268CBBE11068CDA774F94F49A9067B44810B")
                failures.Add($"Translated SO023 decode golden differs: {decodedSource.width}x{decodedSource.height}, {agfDecodeHash}.");
            Destroy(decodedSource);
            automatedPreview = Sys4RenderPreview.Compose(_vfs, prologue.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, prologue.Vm.SceneEntityState,
                prologue.Vm.FieldRenderState);
            vmRenderedLayers = automatedPreview.RenderedLayerCount;
            vmMissingLayers = automatedPreview.MissingLayerCount;
            vmRenderSources = string.Join("|", automatedPreview.Sources);
            vmRenderPixels = WriteSnapshot(Path.GetFullPath(vmRenderSnapshotPath),
                automatedPreview.Texture.GetPixels32(), automatedPreview.Texture.width, automatedPreview.Texture.height);
            vmRenderHash = Sha256(File.ReadAllBytes(vmRenderSnapshotPath));
            if (vmRenderSources != "0x44F3:SO023.AGF:OriginalLoose" || vmRenderedLayers != 48 ||
                vmMissingLayers != 1 || vmRenderPixels != 577675 ||
                vmRenderHash != "86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC")
                failures.Add($"VM render preview differs: sources={vmRenderSources}, layers={vmRenderedLayers}, pixels={vmRenderPixels}.");
        }
        catch (Exception exception)
        {
            failures.Add($"VM render preview failed: {exception.Message}");
        }
        finally
        {
            if (automatedPreview != null)
                Destroy(automatedPreview.Texture);
        }

        try
        {
            if (_vfs == null)
                throw new InvalidOperationException("VM selection state unavailable.");
            var isolationSession = new GameSession(_vfs) { FrameLimit = 210 };
            var isolationPrologue = isolationSession.StartNewGame();
            while (isolationPrologue.VmTrace.FrameCount < 60)
                isolationSession.Tick(Sys4InputSnapshot.AvailableIdle);
            var filteredOverlayClick = SuppressVmActions(new Sys4InputSnapshot(true, true, false, false,
                325, 535, 1u << 4, 1u << 4));
            var isolationResult = isolationSession.Tick(filteredOverlayClick);
            hostOverlayIsolation = $"{isolationResult.Status}:{isolationResult.Trace.StopReason}:" +
                                   $"0x{isolationResult.Trace.StopByteOffset:X}:" +
                                   $"actions=0x{isolationPrologue.LastDeliveredActionMask:X}:" +
                                   $"dispatches={isolationPrologue.HostInputDispatchCount}";
            if (isolationResult.Status != GameTickStatus.Advanced ||
                isolationResult.Trace.StopReason != Sys4VmStopReason.Waiting ||
                isolationResult.Trace.StopOpcode != 0xC8 ||
                isolationResult.Trace.StopByteOffset != 0xC34 ||
                isolationPrologue.LastDeliveredActionMask != 0 ||
                isolationPrologue.HostInputDispatchCount != 0)
                failures.Add($"Host overlay click leaked into GAMESTART: {hostOverlayIsolation}.");
            var coldSession = new GameSession(_vfs);
            var coldPrologue = coldSession.StartNewGame();
            while (coldPrologue.VmTrace.FrameCount < 60)
                coldSession.Tick(Sys4InputSnapshot.AvailableIdle);
            var coldInput = WithMouseConfirmAction(WithConfirmAction(
                new Sys4InputSnapshot(true, false, false, false, 706, 408)), false);
            var coldPreWarmFrames = WarmVmHoverBeforeConfirm(coldSession, coldInput);
            while (coldPrologue.VmTrace.TimerCallbackDispatchCount < 3)
                coldSession.Tick(new Sys4InputSnapshot(true, false, false, false, 706, 408));
            var coldWarmFrames = WarmVmHoverBeforeConfirm(coldSession, coldInput);
            var coldResult = coldSession.Tick(coldInput);
            var coldBudget = 6000;
            while (coldPrologue.SchedulerReturnCount < 1 && coldBudget-- > 0)
                coldResult = coldSession.Tick(new Sys4InputSnapshot(true, false, false, false, 706, 408));
            var coldCooperativeBudget = 100;
            while (coldPrologue.VmTrace.StopReason == Sys4VmStopReason.StepLimit && coldCooperativeBudget-- > 0)
                coldResult = coldSession.Tick(new Sys4InputSnapshot(true, false, false, false, 706, 408));
            coldPrologue.Vm.TryGetLocalInteger(0x3F7, out var coldSelection);
            coldPrologue.Vm.TryGetGlobalInteger(0, out var coldState);
            coldPrologue.Vm.TryGetGlobalInteger(2, out var coldMirror);
            coldClickProbe = $"{coldResult.Status}:{coldPrologue.VmTrace.StopReason}:" +
                             $"0x{coldPrologue.VmTrace.StopByteOffset:X}:selection={coldSelection}:" +
                             $"state={coldState}/{coldMirror}:actions=0x{coldPrologue.LastDeliveredActionMask:X}:" +
                             $"dispatches={coldPrologue.HostInputDispatchCount}:prewarm={coldPreWarmFrames}:" +
                             $"warm={coldWarmFrames}:retries={coldSession.ConfirmRetryCount}:budget={coldBudget}:" +
                             $"cooperative={coldCooperativeBudget}:" +
                             $"reason={coldResult.Reason}";
            if (coldPreWarmFrames <= 0 || coldPreWarmFrames > 64 || coldWarmFrames != 0 ||
                coldSession.ConfirmRetryCount > 1 || coldPrologue.RootTransitionCount != 1 ||
                coldPrologue.SchedulerReturnCount != 3 || coldPrologue.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                coldPrologue.VmTrace.StopOpcode != 0xC8 || coldPrologue.VmTrace.StopByteOffset != 0x3FC ||
                coldPrologue.VmTrace.ActiveScriptName != "AIM.BIN" || coldPrologue.VmTrace.ActiveScriptId != 0x4474 ||
                coldPrologue.VmTrace.ExternalScriptDepth != 1 || coldPrologue.Vm.EntryControlState.Progress != 5 ||
                coldState != 4 || coldMirror != 1 ||
                coldPrologue.HostInputDispatchCount != 1 + coldSession.ConfirmRetryCount)
                failures.Add($"Cold single-click Begin Game route differs: {coldClickProbe}.");
            var selectionSession = new GameSession(_vfs) { FrameLimit = 210 };
            var selectionPrologue = selectionSession.StartNewGame();
            while (selectionPrologue.VmTrace.FrameCount < 60)
                selectionSession.Tick(Sys4InputSnapshot.AvailableIdle);
            selectionPrologue.Vm.TryGetLocalInteger(0x3F7, out selectionBefore);
            _session = selectionSession;
            ShowVmRenderPreview();
            selectionSession.Tick(new Sys4InputSnapshot(true, false, false, false, 734, 401));
            selectionPrologue.Vm.TryGetLocalInteger(0x3F7, out selectionIntermediate);
            var selectionTickBudget = 50;
            while (selectionPrologue.VmTrace.FrameCount < 101 &&
                   selectionPrologue.VmTrace.StopReason == Sys4VmStopReason.Waiting && selectionTickBudget-- > 0)
                selectionTickResult = selectionSession.Tick(new Sys4InputSnapshot(true, false, false, false, 734, 401));
            if (selectionTickBudget < 0)
                throw new InvalidOperationException("VM selection test exceeded its bounded tick budget.");
            selectionPrologue.Vm.TryGetLocalInteger(0x3F7, out selectionAfter);
            selectionTooltip = selectionPrologue.Vm.TextState.LastText;
            selectionTextEmissions = selectionPrologue.Vm.TextState.TextEmissionCount;
            selectionLineEnds = selectionPrologue.Vm.TextState.LineEndCount;
            var probeValues = new List<string>();
            foreach (var probeIndex in new uint[] { 1, 2, 3, 4, 5, 6, 7, 8, 0x195, 0x196, 0x1F9, 0x1FA, 0x3ED, 0x3EE, 0x3F5 })
            {
                selectionPrologue.Vm.TryGetLocalInteger(probeIndex, out var probeValue);
                probeValues.Add($"{probeIndex:X}={probeValue}");
            }
            selectionProbe = string.Join(",", probeValues) +
                             $",timer={selectionPrologue.VmTrace.TimerCallbackDispatchCount}";
            RefreshVmRenderPreviewIfChanged();
            if (_vmRenderPreview == null)
                throw new InvalidOperationException("Live VM preview disappeared after selection input.");
            WriteSnapshot(selectionSnapshotPath, _vmRenderPreview.Texture.GetPixels32(),
                _vmRenderPreview.Texture.width, _vmRenderPreview.Texture.height);
            selectionHash = Sha256(File.ReadAllBytes(selectionSnapshotPath));
            if (selectionBefore != -1 || selectionIntermediate != -1 || selectionAfter != 0 ||
                selectionPrologue.Vm.RenderState.LayerCopyCount != 1 ||
                selectionPrologue.Vm.RenderState.LayerCopyFailureCount != 0 ||
                selectionPrologue.Vm.TextState.FontFaceSetCount != 1 ||
                selectionPrologue.Vm.TextState.FontWeight != 700 ||
                selectionPrologue.Vm.TextState.SecondaryFontSize != 8 ||
                selectionPrologue.Vm.TextState.SecondaryFontHeight != -8 ||
                selectionPrologue.Vm.TextState.SecondaryFontWidth != -4 ||
                selectionPrologue.Vm.TextState.NativeField564 != 10 ||
                selectionPrologue.Vm.TextState.NativeField55C != 3 ||
                selectionPrologue.Vm.TextState.LastText != "Begin the game with the current settings." ||
                selectionPrologue.Vm.TextState.LastTextMode != 0 ||
                selectionPrologue.Vm.TextState.TextEmissionCount != 1 ||
                selectionPrologue.Vm.TextState.LineEndCount != 1 ||
                selectionPrologue.Vm.TextState.MessageSpeedReadCount != 1 ||
                selectionPrologue.Vm.TextState.MessageSpeedSetCount != 2 ||
                selectionPrologue.Vm.TextState.MessageSpeed != 0 ||
                selectionPrologue.VmTrace.ExternalScriptCallCount != 1 ||
                selectionPrologue.VmTrace.ExternalScriptReturnCount != 1 ||
                selectionPrologue.VmTrace.ExternalScriptDepth != 0 ||
                selectionPrologue.VmTrace.ActiveScriptId != null ||
                selectionPrologue.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                selectionPrologue.VmTrace.StopOpcode != 0xC8 ||
                selectionPrologue.VmTrace.StopByteOffset != 0xC34)
                failures.Add($"Authentic hover did not select Begin Game: before={selectionBefore}, immediate={selectionIntermediate}, after={selectionAfter}, copies={selectionPrologue.Vm.RenderState.LayerCopyCount}, probe={selectionProbe}.");

            beginGameTickResult = selectionSession.Tick(new Sys4InputSnapshot(true, true, false, false,
                734, 401, 1u << 4, 1u << 4));
            selectionPrologue.Vm.TryGetLocalInteger(0x3F4, out beginGameStateAfterPress);
            while (selectionPrologue.VmTrace.TimerCallbackDispatchCount < 4 &&
                   selectionPrologue.VmTrace.StopReason == Sys4VmStopReason.Waiting)
                beginGameTickResult = selectionSession.Tick(new Sys4InputSnapshot(true, false, false, false,
                    734, 401));
            var beginGameCooperativeBudget = 100;
            while (selectionPrologue.VmTrace.StopReason == Sys4VmStopReason.StepLimit &&
                   beginGameCooperativeBudget-- > 0)
                beginGameTickResult = selectionSession.Tick(new Sys4InputSnapshot(true, false, false, false,
                    734, 401));
            if (beginGameCooperativeBudget < 0)
                failures.Add("Begin Game route exceeded bounded cooperative FIELD/SETROOM execution budget.");
            beginGameStateAfterTimer = selectionPrologue.StartupCompletionLocalState;
            beginGameTimerDispatches = selectionPrologue.VmTrace.TimerCallbackDispatchCount;
            beginGameTransition238 = selectionPrologue.Vm.TransitionState.NativeField55E08;
            beginGameTransition24E = selectionPrologue.Vm.TransitionState.NativeField55E0C;
            beginGameTransitionFlags = selectionPrologue.Vm.TransitionState.NativeControlFlags;
            beginGameTransition238Count = selectionPrologue.Vm.TransitionState.Opcode238Count;
            beginGameTransition24ECount = selectionPrologue.Vm.TransitionState.Opcode24ECount;
            beginGameTransition21CCount = selectionPrologue.Vm.TransitionState.Opcode21CCount;
            beginGamePointer2DIndexes = selectionPrologue.Vm.Pointer2DIndexCount;
            beginGameIntegerBlockCopies = selectionPrologue.Vm.IntegerBlockCopyCount;
            beginGameIntegerBlockElements = selectionPrologue.Vm.IntegerBlockCopyElementCount;
            beginGameStringAssignments = selectionPrologue.Vm.StringAssignmentCount;
            beginGameIntegerZeroFills = selectionPrologue.Vm.IntegerZeroFillCount;
            beginGameIntegerZeroFillElements = selectionPrologue.Vm.IntegerZeroFillElementCount;
            beginGameExternalCalls = selectionPrologue.VmTrace.ExternalScriptCallCount;
            beginGameExternalReturns = selectionPrologue.VmTrace.ExternalScriptReturnCount;
            beginGameRootTransitions = selectionPrologue.RootTransitionCount;
            beginGameStartupStop = selectionPrologue.StartupCompletionTrace?.StopByteOffset ?? 0;
            beginGameCompletedSceneStop = selectionPrologue.CompletedSceneTrace?.StopByteOffset ?? 0;
            beginGameCompletedSceneInstructions = selectionPrologue.CompletedSceneTrace?.ExecutedInstructionCount ?? 0;
            beginGameCompletedTutorialInstructions = selectionPrologue.CompletedPostFieldSceneTrace?.ExecutedInstructionCount ?? 0;
            beginGameSchedulerReturns = selectionPrologue.SchedulerReturnCount;
            beginGameSchedulerStop = selectionPrologue.SchedulerStartupTrace?.StopByteOffset ?? 0;
            beginGameSceneSlotResets = selectionPrologue.Vm.SceneSlotState.ResetCount;
            beginGameSceneSlotSets = selectionPrologue.Vm.SceneSlotState.SetCount;
            beginGameSceneSlotPrimary4 = selectionPrologue.Vm.SceneSlotState.PrimaryFlags(4);
            beginGameSceneSlotMirror148 = selectionPrologue.Vm.SceneSlotState.MirrorFlags(148);
            beginGameBgmResets = selectionPrologue.Vm.AudioState.BgmResetCount;
            beginGameBgmFadeCompletions = selectionPrologue.Vm.AudioState.BgmFadeCompletionCount;
            beginGameBgmPlayRequests = selectionPrologue.Vm.AudioState.BgmPlayRequestCount;
            beginGameBgmBackendStarts = selectionPrologue.Vm.AudioState.BgmBackendStartCount;
            beginGameBgmReuses = selectionPrologue.Vm.AudioState.BgmReuseCount;
            beginGameBgmSoundId = selectionPrologue.Vm.AudioState.BgmSoundId;
            beginGameBgmLoopMode = selectionPrologue.Vm.AudioState.BgmLoopMode;
            beginGameBgmVolumeApplies = selectionPrologue.Vm.AudioState.BgmVolumeApplyCount;
            beginGameBgmAppliedVolume = selectionPrologue.Vm.AudioState.LastBgmAppliedVolume;
            beginGameBgmFadeRequests = selectionPrologue.Vm.AudioState.BgmFadeRequestCount;
            beginGameBgmFadeForcedCompletions = selectionPrologue.Vm.AudioState.BgmFadeForcedCompletionCount;
            beginGameBgmFadeTarget = selectionPrologue.Vm.AudioState.BgmFadeTargetVolume;
            beginGameBgmFadeRawDuration = selectionPrologue.Vm.AudioState.BgmFadeRawDuration;
            beginGameBgmFadeDurationTicks = selectionPrologue.Vm.AudioState.BgmFadeDurationTicks;
            beginGameBgmFadeStep = selectionPrologue.Vm.AudioState.BgmFadeStep;
            beginGameBgmFadeProgress = selectionPrologue.Vm.AudioState.BgmFadeProgress;
            beginGameSpriteBatchGroups = selectionPrologue.Vm.SpriteBatchState.GroupRenderCount;
            beginGameSpriteBatchCells = selectionPrologue.Vm.SpriteBatchState.CellRenderCount;
            beginGameSpriteBatchLastGroup = selectionPrologue.Vm.SpriteBatchState.LastGroupId;
            beginGameSoundPlays = selectionPrologue.Vm.AudioState.PlayCount;
            beginGameSoundRestarts = selectionPrologue.Vm.AudioState.RestartCount;
            beginGameSoundLoopRestarts = selectionPrologue.Vm.AudioState.LoopRestartCount;
            beginGameSoundStops = selectionPrologue.Vm.AudioState.StopCount;
            beginGameSoundIgnoredControls = selectionPrologue.Vm.AudioState.IgnoredControlCount;
            beginGameSoundPendingClears = selectionPrologue.Vm.AudioState.PendingBackendClearCount;
            beginGameSoundActiveChannels = selectionPrologue.Vm.AudioState.ActiveChannelCount;
            beginGameSoundLastRestartChannel = selectionPrologue.Vm.AudioState.LastRestartChannel;
            beginGameSoundLastRestartLoopMode = selectionPrologue.Vm.AudioState.LastRestartLoopMode;
            beginGameSoundChannel9Found = selectionPrologue.Vm.AudioState.TryGetChannel(9, out var authenticSoundChannel9);
            beginGameSoundChannel9Id = authenticSoundChannel9?.SoundId ?? -1;
            beginGameSoundChannel9LoopMode = authenticSoundChannel9?.LoopMode ?? -1;
            beginGameEntityPrimaryReads = selectionPrologue.Vm.SceneEntityState.PrimaryReadCount;
            beginGameEntitySecondaryReads = selectionPrologue.Vm.SceneEntityState.SecondaryReadCount;
            beginGameEntityMissingReads = selectionPrologue.Vm.SceneEntityState.MissingReadCount;
            beginGameEntityScalarReads = selectionPrologue.Vm.SceneEntityState.ScalarReadCount;
            beginGameEntityScalarMissingReads = selectionPrologue.Vm.SceneEntityState.ScalarMissingReadCount;
            beginGameEntityScalarTableReads = selectionPrologue.Vm.RenderState.TextureResourceQueryCount;
            beginGameEntitySwapsOrMoves = selectionPrologue.Vm.SceneEntityState.SwapOrMoveCount;
            beginGameEntityPrimaryWrites = selectionPrologue.Vm.SceneEntityState.PrimaryWriteCount;
            beginGameEntitySecondaryWrites = selectionPrologue.Vm.SceneEntityState.SecondaryWriteCount;
            beginGameEntityCreatedOnWrite = selectionPrologue.Vm.SceneEntityState.CreatedOnWriteCount;
            beginGameEntityDirtyMarks = selectionPrologue.Vm.SceneEntityState.DirtyMarkCount;
            beginGameEntityAuxiliaryWrites = selectionPrologue.Vm.SceneEntityState.AuxiliaryWriteCount;
            beginGameEntityAuxiliaryCreates = selectionPrologue.Vm.SceneEntityState.AuxiliaryCreatedCount;
            beginGameEntityTransform21ECalls = selectionPrologue.Vm.SceneEntityState.Transform21ECallCount;
            beginGameEntityTransform21FCalls = selectionPrologue.Vm.SceneEntityState.Transform21FCallCount;
            beginGameEntityTransform220Calls = selectionPrologue.Vm.SceneEntityState.Transform220CallCount;
            beginGameEntityTransformApplied = selectionPrologue.Vm.SceneEntityState.TransformAppliedCount;
            beginGameEntityTransformInactive = selectionPrologue.Vm.SceneEntityState.TransformInactiveSkipCount;
            beginGameEntityTransformCreated = selectionPrologue.Vm.SceneEntityState.TransformCreatedCount;
            beginGameEntityTransformSecondaryDirty = selectionPrologue.Vm.SceneEntityState.TransformSecondaryDirtyMarkCount;
            beginGameEntityWorldVectorQueries = selectionPrologue.Vm.SceneEntityState.WorldVectorQueryCount;
            beginGameEntityWorldVectorSuccesses = selectionPrologue.Vm.SceneEntityState.WorldVectorSuccessCount;
            beginGameEntityWorldVectorMisses = selectionPrologue.Vm.SceneEntityState.WorldVectorMissingCount;
            beginGameEntityPresentation1FDCalls = selectionPrologue.Vm.SceneEntityState.Presentation1FDCallCount;
            beginGameEntityPresentation1FDCreates = selectionPrologue.Vm.SceneEntityState.Presentation1FDCreatedCount;
            beginGameEntityPresentation1FDWrites = selectionPrologue.Vm.SceneEntityState.Presentation1FDWriteCount;
            beginGameEntityPresentation1FDLastId = selectionPrologue.Vm.SceneEntityState.LastPresentation1FDEntityId;
            beginGameEntityPresentation1FDFound = selectionPrologue.Vm.SceneEntityState.TryGetPresentation1FD(
                beginGameEntityPresentation1FDLastId, out var authenticPresentation1FD);
            beginGameEntityPresentation1FDField68 = authenticPresentation1FD?.NativeField68 ?? 0;
            beginGameEntityPresentation1FDX = authenticPresentation1FD?.NativeVectorAt6C.X ?? 0;
            beginGameEntityPresentation1FDY = authenticPresentation1FD?.NativeVectorAt6C.Y ?? 0;
            beginGameEntityPresentation1FDZ = authenticPresentation1FD?.NativeVectorAt6C.Z ?? 0;
            beginGameEntityPresentation1FECalls = selectionPrologue.Vm.SceneEntityState.Presentation1FECallCount;
            beginGameEntityPresentation1FECreates = selectionPrologue.Vm.SceneEntityState.Presentation1FECreatedCount;
            beginGameEntityPresentation1FEWrites = selectionPrologue.Vm.SceneEntityState.Presentation1FEWriteCount;
            beginGameEntityPresentation1FELastId = selectionPrologue.Vm.SceneEntityState.LastPresentation1FEEntityId;
            beginGameEntityPresentation1FEFound = selectionPrologue.Vm.SceneEntityState.TryGetPresentation1FE(
                beginGameEntityPresentation1FELastId, out var authenticPresentation1FE);
            beginGameEntityPresentation1FEField68 = authenticPresentation1FE?.NativeField68 ?? 0;
            beginGameEntityPresentation1FEX = authenticPresentation1FE?.AxisAt1EC.X ?? 0;
            beginGameEntityPresentation1FEY = authenticPresentation1FE?.AxisAt1EC.Y ?? 0;
            beginGameEntityPresentation1FEZ = authenticPresentation1FE?.AxisAt1EC.Z ?? 0;
            beginGameEntityPresentation1FEDegrees = authenticPresentation1FE?.DegreesAt204 ?? 0;
            beginGameEntityPresentation1FERadians = authenticPresentation1FE?.RadiansAtEC ?? 0;
            beginGameEntityPresentation1FFCalls = selectionPrologue.Vm.SceneEntityState.Presentation1FFCallCount;
            beginGameEntityPresentation1FFCreates = selectionPrologue.Vm.SceneEntityState.Presentation1FFCreatedCount;
            beginGameEntityPresentation1FFWrites = selectionPrologue.Vm.SceneEntityState.Presentation1FFWriteCount;
            beginGameEntityPresentation1FFLastId = selectionPrologue.Vm.SceneEntityState.LastPresentation1FFEntityId;
            beginGameEntityPresentation1FFFound = selectionPrologue.Vm.SceneEntityState.TryGetPresentation1FF(
                beginGameEntityPresentation1FFLastId, out var authenticPresentation1FF);
            beginGameEntityPresentation1FFField68 = authenticPresentation1FF?.NativeField68 ?? 0;
            beginGameEntityPresentation1FFX = authenticPresentation1FF?.NativeVectorAt16C.X ?? 0;
            beginGameEntityPresentation1FFY = authenticPresentation1FF?.NativeVectorAt16C.Y ?? 0;
            beginGameEntityPresentation1FFZ = authenticPresentation1FF?.NativeVectorAt16C.Z ?? 0;
            beginGameSceneControlValue = selectionPrologue.Vm.SceneControlState.NativeField9D73C;
            beginGameSceneControlWrites = selectionPrologue.Vm.SceneControlState.Opcode21BWriteCount;
            beginGameSceneControlTrueWrites = selectionPrologue.Vm.SceneControlState.Opcode21BTrueWriteCount;
            beginGameSceneControlFalseWrites = selectionPrologue.Vm.SceneControlState.Opcode21BFalseWriteCount;
            beginGameEngineQuery1C7 = selectionPrologue.Vm.EngineQueryState.Opcode1C7QueryCount;
            beginGameEngineQuery1CC = selectionPrologue.Vm.EngineQueryState.Opcode1CCQueryCount;
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD414, out beginGameEngineQuery1C7Result);
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD415, out beginGameEngineQuery1CCResult);
            beginGameNativeField7207C = selectionPrologue.Vm.TextState.NativeField7207C;
            beginGameMessageWaits = selectionPrologue.Vm.TextState.MessageWaitCount;
            beginGameMessageWaitValue = selectionPrologue.Vm.TextState.LastMessageWaitValue;
            beginGameMessageInputResets = selectionPrologue.Vm.TextState.MessageInputResetCount;
            beginGameMessageWindowInitializations = selectionPrologue.Vm.TextState.MessageWindowInitializeCount;
            beginGameTextSkipCompletions = selectionPrologue.Vm.TextState.TextSkipCompletionCount;
            beginGameAutoMessageSchedules = selectionPrologue.Vm.TextState.AutoMessageScheduleCount;
            beginGameFuriganaCount = selectionPrologue.Vm.TextState.FuriganaCount;
            beginGameFuriganaMode = selectionPrologue.Vm.TextState.LastFurigana?.Mode ?? 0;
            beginGameFuriganaBase = selectionPrologue.Vm.TextState.LastFurigana?.BaseText ?? "";
            beginGameFuriganaReading = selectionPrologue.Vm.TextState.LastFurigana?.Reading ?? "";
            beginGameVoiceTextResets = selectionPrologue.Vm.VoiceTextPlaybackState.ResetCount;
            beginGameVoiceTextChannel12Cleanups = selectionPrologue.Vm.VoiceTextPlaybackState.Channel12CleanupRequestCount;
            beginGameVoiceTextChannel12CleanupSuccesses = selectionPrologue.Vm.VoiceTextPlaybackState.Channel12CleanupCount;
            beginGameVoiceTextField14908 = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField14908;
            beginGameVoiceTextField14934 = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField14934;
            beginGameVoiceTextField7209C = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField7209C;
            beginGameVoiceTextField720A0 = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField720A0;
            beginGameVoiceTextField7208C = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField7208C;
            beginGameVoiceActivityCalls = selectionPrologue.Vm.VoiceTextPlaybackState.ActivityGateCount;
            beginGameVoiceActivityWholeClears = selectionPrologue.Vm.VoiceTextPlaybackState.ActivityWholeFieldClearCount;
            beginGameVoiceActivityWrites = selectionPrologue.Vm.VoiceTextPlaybackState.ActivityTargetWriteCount;
            beginGameVoiceActivityPreserves = selectionPrologue.Vm.VoiceTextPlaybackState.ActivityTargetPreserveCount;
            beginGameVoiceActivityField72094 = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72094;
            beginGameVoiceActivityField72098 = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72098;
            beginGameVoiceActivitySourceSets = selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72098SetCount;
            beginGameVoiceRequests = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceRequestCount;
            beginGameVoiceDirectPlays = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceDirectPlayCount;
            beginGameVoicePendingStores = selectionPrologue.Vm.VoiceTextPlaybackState.VoicePendingStoreCount;
            beginGameVoiceFadeActivations = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceFadeActivationCount;
            beginGameVoiceSourceToggles = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceToggleCount;
            beginGameVoiceSourceWholeClears = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceWholeClearCount;
            beginGameVoiceSourceHighBitSets = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceHighBitSetCount;
            beginGameVoiceAutoMessageMarks = selectionPrologue.Vm.VoiceTextPlaybackState.VoiceAutoMessageMarkCount;
            beginGameVoicePlayRequests = selectionPrologue.Vm.AudioState.VoicePlayRequestCount;
            beginGameVoiceBackendStarts = selectionPrologue.Vm.AudioState.VoiceBackendStartCount;
            beginGameVoiceIgnoredBackends = selectionPrologue.Vm.AudioState.VoiceIgnoredBackendCount;
            beginGameVoiceSoundId = selectionPrologue.Vm.AudioState.VoiceSoundId;
            beginGameVoiceLoopMode = selectionPrologue.Vm.AudioState.VoiceLoopMode;
            beginGameVoiceFadeRequests = selectionPrologue.Vm.AudioState.VoiceFadeRequestCount;
            beginGameVoiceFadeTarget = selectionPrologue.Vm.AudioState.LastVoiceFadeTargetVolume;
            beginGameVoiceEventRequests = selectionPrologue.Vm.DisplaySlotState.VoiceEventRequestCount;
            var authenticVoiceEvent = selectionPrologue.Vm.DisplaySlotState.LatestVoiceEvent;
            beginGameVoiceEventChannel = authenticVoiceEvent?.Channel ?? -1;
            beginGameVoiceEventCode = authenticVoiceEvent?.EventCode ?? 0;
            beginGameVoiceEventId = authenticVoiceEvent?.VoiceId ?? -1;
            beginGameDisplaySlotRequests = selectionPrologue.Vm.DisplaySlotState.RequestCount;
            beginGameDisplaySlotPendingClears = selectionPrologue.Vm.DisplaySlotState.PendingClearCount;
            beginGameDisplaySlotGatedSkips = selectionPrologue.Vm.DisplaySlotState.GatedSkipCount;
            beginGameDisplaySlot2Found = selectionPrologue.Vm.DisplaySlotState.TryGetRequestedValue(2, out beginGameDisplaySlot2);
            beginGameDisplaySlot3Found = selectionPrologue.Vm.DisplaySlotState.TryGetRequestedValue(3, out beginGameDisplaySlot3);
            beginGameChannelFieldWrites = selectionPrologue.Vm.DisplaySlotState.ChannelFieldWriteCount;
            beginGameChannelFieldChannel = selectionPrologue.Vm.DisplaySlotState.LastChannelFieldWrite;
            beginGameChannelFieldsFound = selectionPrologue.Vm.DisplaySlotState.TryGetChannelFields(1, out var authenticChannelFields);
            beginGameChannelFieldMinus10 = authenticChannelFields?.NativeFieldMinus10 ?? 0;
            beginGameChannelFieldMinus0C = authenticChannelFields?.NativeFieldMinus0C ?? 0;
            beginGameCurrentDataStores = selectionPrologue.Vm.CurrentDataStoreCount;
            beginGameCurrentDataStoreIndex = selectionPrologue.Vm.LastCurrentDataStoreIndex;
            beginGameCurrentDataStoreValue = selectionPrologue.Vm.LastCurrentDataStoreValue;
            beginGameSceneObjectResets = selectionPrologue.Vm.SceneObjectRegistryState.ResetCount;
            beginGameSceneObjectTopLevelCount = selectionPrologue.Vm.SceneObjectRegistryState.NativeTopLevelCount;
            beginGameSceneObjectCleanups = selectionPrologue.Vm.SceneObjectRegistryState.RecursiveCleanupCount;
            beginGameSceneObjectFrees = selectionPrologue.Vm.SceneObjectRegistryState.FreedNodeCount;
            beginGameSceneObjectSentinelRestored = selectionPrologue.Vm.SceneObjectRegistryState.SentinelLinksRestored;
            beginGameTransition243Count = selectionPrologue.Vm.TransitionState.Opcode243Count;
            beginGameTransition28Count = selectionPrologue.Vm.TransitionState.Opcode28Count;
            beginGameTransitionCurrentOpcode = selectionPrologue.Vm.TransitionState.Current?.Opcode ?? 0;
            beginGameTransitionCurrentSource = selectionPrologue.Vm.TransitionState.Current?.SourceId ?? 0;
            beginGameTransitionCurrentMode = selectionPrologue.Vm.TransitionState.Current?.NativeMode ?? 0;
            beginGameTransitionCurrentRawDuration = selectionPrologue.Vm.TransitionState.Current?.RawDuration ?? 0;
            beginGameTransitionCurrentDurationTicks = selectionPrologue.Vm.TransitionState.Current?.DurationTicks ?? 0;
            beginGameTransitionCurrentPixelStep = selectionPrologue.Vm.TransitionState.Current?.PixelStep ?? 0;
            beginGameTransitionCurrentSegments = selectionPrologue.Vm.TransitionState.Current?.SegmentCount ?? 0;
            beginGameStripedTransitionFailures = selectionPrologue.Vm.TransitionState.StripedTransitionSetupFailureCount;
            beginGameTextureMetricQueries = selectionPrologue.Vm.RenderState.TextureMetricQueryCount;
            beginGameMissingTextureMetricQueries = selectionPrologue.Vm.RenderState.MissingTextureMetricQueryCount;
            beginGameInvalidTextureMetricQueries = selectionPrologue.Vm.RenderState.InvalidTextureMetricQueryCount;
            beginGameTextureLoads = selectionPrologue.Vm.RenderState.TextureLoadCount;
            beginGameTextureDraws = selectionPrologue.Vm.RenderState.DrawCount;
            beginGameCallDepth = selectionPrologue.Vm.CurrentCallDepth;
            beginGameEntryRegistrations = selectionPrologue.Vm.EntryControlState.RegistrationCount;
            beginGameEntryActivations = selectionPrologue.Vm.EntryControlState.ActivationCount;
            beginGameEntryProgressOneMarkers = selectionPrologue.Vm.EntryControlState.ProgressOneMarkerCount;
            beginGameEntryProgress = selectionPrologue.Vm.EntryControlState.Progress;
            beginGameEntryFirst = selectionPrologue.Vm.EntryControlState.FirstTargetByteOffset;
            beginGameEntrySecond = selectionPrologue.Vm.EntryControlState.SecondTargetByteOffset;
            beginGameTransferFirstRoutes = selectionPrologue.Vm.ControlTransferState.FirstRouteCount;
            beginGameTransferSecondRoutes = selectionPrologue.Vm.ControlTransferState.SecondRouteCount;
            beginGameTransferCompletions = selectionPrologue.Vm.ControlTransferState.CompletionCount;
            beginGameTransferResumeProbes = selectionPrologue.Vm.ControlTransferState.ResumeProbeCount;
            beginGameTransferFlags = selectionPrologue.Vm.ControlTransferState.TransferFlags;
            beginGameTransferSavedFlags = selectionPrologue.Vm.ControlTransferState.SavedControlFlags;
            beginGameTransferResume = selectionPrologue.Vm.ControlTransferState.ResumeByteOffset;
            beginGameTransferPendingScript = selectionPrologue.Vm.ControlTransferState.PendingScriptName;
            beginGameMouseRegions = selectionPrologue.Vm.MouseRegionState.Count;
            beginGameMouseRegionRegistrations = selectionPrologue.Vm.MouseRegionState.RegistrationCount;
            beginGameMouseRegionUpdates = selectionPrologue.Vm.MouseRegionState.UpdateCount;
            beginGameMouseRegionUpdateMisses = selectionPrologue.Vm.MouseRegionState.UpdateMissCount;
            beginGameMouseRegionOwner = selectionPrologue.Vm.MouseRegionState.OwnerScriptName;
            beginGameMouseRegionResets = selectionPrologue.Vm.MouseRegionState.ResetCount;
            beginGameMouseTrackingBegins = selectionPrologue.Vm.MouseRegionState.TrackingBeginCount;
            beginGameMouseHitTests = selectionPrologue.Vm.MouseRegionState.HitTestCount;
            beginGameMouseActiveRegion = selectionPrologue.Vm.MouseRegionState.ActiveRegionIndex;
            beginGameMouseTrackingTimeout = selectionPrologue.Vm.MouseRegionState.TrackingTimeoutMilliseconds;
            beginGameMouseTrackingInitialized = selectionPrologue.Vm.MouseRegionState.TrackingInitialized;
            beginGameMouseTrackingPending = selectionPrologue.Vm.MouseRegionState.TrackingPending;
            beginGameMouseLifecycleLatch = selectionPrologue.Vm.MouseRegionState.LifecycleLatch;
            selectionPrologue.Vm.TryGetGlobalInteger(0, out beginGameGlobalState);
            selectionPrologue.Vm.TryGetGlobalInteger(2, out beginGameGlobalMirror);
            selectionPrologue.Vm.TryGetGlobalInteger(0x4F8, out beginGame228Status);
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD43D, out beginGame228EntityId);
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD456, out beginGame228X);
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD457, out beginGame228Y);
            selectionPrologue.Vm.TryGetGlobalInteger(0xFD458, out beginGame228Z);
            RefreshVmRenderPreviewIfChanged();
            if (_vmRenderPreview == null)
                throw new InvalidOperationException("VM preview disappeared after Begin Game activation.");
            WriteSnapshot(beginGameSnapshotPath, _vmRenderPreview.Texture.GetPixels32(),
                _vmRenderPreview.Texture.width, _vmRenderPreview.Texture.height);
            beginGameHash = Sha256(File.ReadAllBytes(beginGameSnapshotPath));
            var beginGamePhasePixels = WriteDiagnosticSnapshot(beginGamePhaseSnapshotPath, selectionPrologue);
            beginGamePhaseHash = Sha256(File.ReadAllBytes(beginGamePhaseSnapshotPath));
            if (beginGamePhasePixels < 800000)
                failures.Add($"Begin Game phase snapshot contains too little rendered content: {beginGamePhasePixels} pixels.");
            var startupCompletion = selectionPrologue.StartupCompletionTrace;
            var completedScene = selectionPrologue.CompletedSceneTrace;
            var completedField = selectionPrologue.CompletedFieldTrace;
            var completedPostFieldScene = selectionPrologue.CompletedPostFieldSceneTrace;
            var schedulerStartup = selectionPrologue.SchedulerStartupTrace;
            selectionPrologue.Vm.TryGetGlobalInteger(0x378B, out var firstFieldStage);
            selectionPrologue.Vm.TryGetGlobalInteger(0x428E, out var firstFieldLab);
            selectionPrologue.Vm.TryGetGlobalInteger(0x428F, out var firstFieldFloor);
            var firstFieldBoundaryMatches =
                startupCompletion?.StopReason == Sys4VmStopReason.Completed &&
                startupCompletion?.StopOpcode == 0x2 && startupCompletion?.StopByteOffset == 0x6BB8 &&
                completedScene?.StopReason == Sys4VmStopReason.Completed &&
                completedScene?.StopOpcode == 0x2 && completedScene?.StopByteOffset == 0x18FC &&
                completedScene?.ExecutedInstructionCount == 29810 &&
                completedScene?.ActiveScriptName == "SC0000.BIN" &&
                completedField?.StopReason == Sys4VmStopReason.Completed &&
                completedField?.StopOpcode == 0x2 && completedField?.StopByteOffset == 0x33784 &&
                completedField?.ExecutedInstructionCount == 73449 && completedField?.ActiveScriptName == "FIELD.BIN" &&
                completedPostFieldScene?.StopReason == Sys4VmStopReason.Completed &&
                completedPostFieldScene?.StopOpcode == 0x2 && completedPostFieldScene?.StopByteOffset == 0x18FC &&
                completedPostFieldScene?.ExecutedInstructionCount == 4447 &&
                completedPostFieldScene?.ActiveScriptName == "SC2000.BIN" &&
                selectionPrologue.RootTransitionCount == 1 && selectionPrologue.SchedulerReturnCount == 3 &&
                selectionPrologue.VmTrace.StopReason == Sys4VmStopReason.Waiting &&
                selectionPrologue.VmTrace.StopOpcode == 0xC8 &&
                selectionPrologue.VmTrace.StopByteOffset == 0x3FC &&
                selectionPrologue.VmTrace.ActiveScriptName == "AIM.BIN" &&
                selectionPrologue.VmTrace.ActiveScriptId == 0x4474 &&
                selectionPrologue.VmTrace.ExternalScriptDepth == 1 &&
                selectionPrologue.VmTrace.ExecutedInstructionCount == 39560 &&
                selectionPrologue.Vm.CurrentCallDepth == 0 &&
                selectionPrologue.Vm.EntryControlState.Progress == 5 &&
                beginGameExternalCalls == 271 && beginGameExternalReturns == 270 &&
                beginGamePointer2DIndexes == 11471 &&
                selectionPrologue.Vm.FieldRenderState.RectangleCount == 147 &&
                selectionPrologue.Vm.FieldRenderState.BlitCount == 120 &&
                selectionPrologue.Vm.FieldRenderState.PresentRangeCount == 3 &&
                selectionPrologue.Vm.FieldRenderState.ColorRangeCount == 3 &&
                selectionPrologue.Vm.FieldRenderState.Command251Count == 1 &&
                beginGameGlobalState == 4 && beginGameGlobalMirror == 1;
            if (!firstFieldBoundaryMatches && (beginGameStateAfterPress != 0 || beginGameStateAfterTimer != 1 ||
                beginGameTimerDispatches != 4 || beginGameTickResult?.Status != GameTickStatus.Advanced ||
                startupCompletion?.StopReason != Sys4VmStopReason.Completed ||
                startupCompletion?.StopOpcode != 0x2 || startupCompletion?.StopByteOffset != 0x6BB8 ||
                startupCompletion?.ActiveScriptName != "root" ||
                selectionPrologue.RootTransitionCount != 1 ||
                selectionPrologue.SchedulerReturnCount != 1 ||
                completedScene?.StopReason != Sys4VmStopReason.Completed ||
                completedScene?.StopOpcode != 0x2 || completedScene?.StopByteOffset != 0x18FC ||
                completedScene?.ExecutedInstructionCount != 29810 ||
                completedScene?.ActiveScriptName != "SC0000.BIN" ||
                schedulerStartup?.StopReason != Sys4VmStopReason.Waiting ||
                schedulerStartup?.StopOpcode != 0xC8 || schedulerStartup?.StopByteOffset != 0xC34 ||
                schedulerStartup?.ActiveScriptName != "root" ||
                selectionPrologue.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                selectionPrologue.VmTrace.StopOpcode != 0xC8 ||
                selectionPrologue.VmTrace.StopByteOffset != 0xC34 ||
                selectionPrologue.VmTrace.ExecutedInstructionCount != 1046 ||
                selectionPrologue.VmTrace.ActiveScriptId != null ||
                selectionPrologue.VmTrace.ActiveScriptName != "root" ||
                selectionPrologue.VmTrace.ExternalScriptDepth != 0 ||
                selectionPrologue.Vm.CurrentCallDepth != 0 ||
                selectionPrologue.Vm.EntryControlState.RegistrationCount != 0 ||
                selectionPrologue.Vm.EntryControlState.ActivationCount != 0 ||
                selectionPrologue.Vm.EntryControlState.ProgressOneMarkerCount != 0 ||
                selectionPrologue.Vm.EntryControlState.Progress != 5 ||
                selectionPrologue.Vm.SceneControlState.NativeField9D73C != 1 ||
                selectionPrologue.Vm.SceneControlState.Opcode21BWriteCount != 357 ||
                selectionPrologue.Vm.SceneControlState.Opcode21BTrueWriteCount != 215 ||
                selectionPrologue.Vm.SceneControlState.Opcode21BFalseWriteCount != 142 ||
                selectionPrologue.Vm.EngineQueryState.Opcode1C7QueryCount != 72 ||
                selectionPrologue.Vm.EngineQueryState.Opcode1CCQueryCount != 72 ||
                beginGameEngineQuery1C7Result != 0 || beginGameEngineQuery1CCResult != 0 ||
                selectionPrologue.Vm.TextState.NativeField7207C != 0 ||
                selectionPrologue.Vm.TextState.MessageWaitCount != 142 ||
                selectionPrologue.Vm.TextState.LastMessageWaitValue != 0 ||
                selectionPrologue.Vm.TextState.MessageInputResetCount != 142 ||
                selectionPrologue.Vm.TextState.MessageWindowInitializeCount != 142 ||
                selectionPrologue.Vm.TextState.TextSkipCompletionCount != 0 ||
                selectionPrologue.Vm.TextState.AutoMessageScheduleCount != 0 ||
                selectionPrologue.Vm.TextState.FuriganaCount != 8 ||
                selectionPrologue.Vm.TextState.LastFurigana?.Mode != 0 ||
                selectionPrologue.Vm.TextState.LastFurigana?.BaseText != " " ||
                selectionPrologue.Vm.TextState.LastFurigana?.Reading != " " ||
                selectionPrologue.Vm.VoiceTextPlaybackState.ResetCount != 168 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.Channel12CleanupRequestCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.Channel12CleanupCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.PendingPlaybackCompletionCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField14908 != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField14934 != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField7209C != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField720A0 != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField7208C != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.ActivityGateCount != 66 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.ActivityWholeFieldClearCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.ActivityTargetWriteCount != 66 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.ActivityTargetPreserveCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72094 != 1 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72098 != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.NativeField72098SetCount != 4 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceRequestCount != 76 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceDirectPlayCount != 76 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoicePendingStoreCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceFadeActivationCount != 45 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceToggleCount != 76 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceWholeClearCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceSourceHighBitSetCount != 0 ||
                selectionPrologue.Vm.VoiceTextPlaybackState.VoiceAutoMessageMarkCount != 0 ||
                selectionPrologue.Vm.AudioState.VoicePlayRequestCount != 76 ||
                selectionPrologue.Vm.AudioState.VoiceBackendStartCount != 76 ||
                selectionPrologue.Vm.AudioState.VoiceIgnoredBackendCount != 0 ||
                selectionPrologue.Vm.AudioState.VoiceSoundId != 59 ||
                selectionPrologue.Vm.AudioState.VoiceLoopMode != 0 ||
                selectionPrologue.Vm.AudioState.VoiceFadeRequestCount != 45 ||
                selectionPrologue.Vm.AudioState.LastVoiceFadeTargetVolume != 5000 ||
                selectionPrologue.Vm.DisplaySlotState.VoiceEventRequestCount != 76 ||
                beginGameVoiceEventChannel != 0 || beginGameVoiceEventCode != 0x40000000u ||
                beginGameVoiceEventId != 59 ||
                selectionPrologue.Vm.DisplaySlotState.RequestCount != 152 ||
                selectionPrologue.Vm.DisplaySlotState.PendingClearCount != 0 ||
                selectionPrologue.Vm.DisplaySlotState.GatedSkipCount != 0 ||
                !beginGameDisplaySlot2Found || beginGameDisplaySlot2 != 1 ||
                !beginGameDisplaySlot3Found || beginGameDisplaySlot3 != 0 ||
                selectionPrologue.Vm.DisplaySlotState.ChannelFieldWriteCount != 76 ||
                selectionPrologue.Vm.DisplaySlotState.LastChannelFieldWrite != 1 ||
                !beginGameChannelFieldsFound || beginGameChannelFieldMinus10 != 40 ||
                beginGameChannelFieldMinus0C != 28 ||
                selectionPrologue.Vm.CurrentDataStoreCount != 2 ||
                selectionPrologue.Vm.LastCurrentDataStoreIndex != 0xF5CB8 ||
                selectionPrologue.Vm.LastCurrentDataStoreValue != 1 ||
                selectionPrologue.Vm.SceneObjectRegistryState.ResetCount != 72 ||
                selectionPrologue.Vm.SceneObjectRegistryState.NativeTopLevelCount != 0 ||
                selectionPrologue.Vm.SceneObjectRegistryState.RecursiveCleanupCount != 0 ||
                selectionPrologue.Vm.SceneObjectRegistryState.FreedNodeCount != 0 ||
                !selectionPrologue.Vm.SceneObjectRegistryState.SentinelLinksRestored ||
                selectionPrologue.Vm.EntryControlState.FirstTargetByteOffset != -1 ||
                selectionPrologue.Vm.EntryControlState.SecondTargetByteOffset != -1 ||
                selectionPrologue.Vm.ControlTransferState.FirstRouteCount != 0 ||
                selectionPrologue.Vm.ControlTransferState.SecondRouteCount != 0 ||
                selectionPrologue.Vm.ControlTransferState.CompletionCount != 0 ||
                selectionPrologue.Vm.ControlTransferState.ResumeProbeCount != 1 ||
                selectionPrologue.Vm.ControlTransferState.TransferFlags != 0 ||
                selectionPrologue.Vm.ControlTransferState.SavedControlFlags != 0 ||
                selectionPrologue.Vm.ControlTransferState.ResumeByteOffset != -1 ||
                selectionPrologue.Vm.ControlTransferState.PendingScriptName != "" ||
                selectionPrologue.Vm.MouseRegionState.Count != 6 ||
                selectionPrologue.Vm.MouseRegionState.RegistrationCount != 6 ||
                selectionPrologue.Vm.MouseRegionState.UpdateCount != 6 ||
                selectionPrologue.Vm.MouseRegionState.UpdateMissCount != 0 ||
                selectionPrologue.Vm.MouseRegionState.OwnerScriptName != "SC0000.BIN" ||
                selectionPrologue.Vm.MouseRegionState.ResetCount != 0 ||
                selectionPrologue.Vm.MouseRegionState.TrackingBeginCount != 1 ||
                selectionPrologue.Vm.MouseRegionState.HitTestCount != 1 ||
                selectionPrologue.Vm.MouseRegionState.ActiveRegionIndex != -1 ||
                selectionPrologue.Vm.MouseRegionState.TrackingTimeoutMilliseconds != 10000 ||
                !selectionPrologue.Vm.MouseRegionState.TrackingInitialized ||
                !selectionPrologue.Vm.MouseRegionState.TrackingPending ||
                !selectionPrologue.Vm.MouseRegionState.LifecycleLatch ||
                selectionPrologue.Vm.MouseRegionState.Regions[0].MatchValue != 0 ||
                selectionPrologue.Vm.MouseRegionState.Regions[1].MatchValue != 1 ||
                selectionPrologue.Vm.MouseRegionState.Regions[2].MatchValue != 2 ||
                selectionPrologue.Vm.MouseRegionState.Regions[3].MatchValue != 3 ||
                selectionPrologue.Vm.MouseRegionState.Regions[4].MatchValue != 8 ||
                selectionPrologue.Vm.MouseRegionState.Regions[5].MatchValue != 7 ||
                beginGameSceneSlotResets != 1 || beginGameSceneSlotSets != 30 ||
                selectionPrologue.Vm.AudioState.BgmResetCount != 1 ||
                selectionPrologue.Vm.AudioState.BgmFadeCompletionCount != 47 ||
                selectionPrologue.Vm.AudioState.BgmPlayRequestCount != 3 ||
                selectionPrologue.Vm.AudioState.BgmBackendStartCount != 3 ||
                selectionPrologue.Vm.AudioState.BgmReuseCount != 0 ||
                selectionPrologue.Vm.AudioState.BgmSoundId != 14 ||
                selectionPrologue.Vm.AudioState.BgmLoopMode != 1 ||
                selectionPrologue.Vm.AudioState.BgmVolumeApplyCount != 0 ||
                selectionPrologue.Vm.AudioState.LastBgmAppliedVolume != -1 ||
                selectionPrologue.Vm.AudioState.BgmFadeRequestCount != 49 ||
                selectionPrologue.Vm.AudioState.BgmFadeForcedCompletionCount != 0 ||
                selectionPrologue.Vm.AudioState.BgmFadeTargetVolume != 5000 ||
                selectionPrologue.Vm.AudioState.BgmFadeRawDuration != 10 ||
                selectionPrologue.Vm.AudioState.BgmFadeDurationTicks != 1 ||
                selectionPrologue.Vm.AudioState.BgmFadeStep != 10 ||
                selectionPrologue.Vm.AudioState.PlayCount != 7 ||
                selectionPrologue.Vm.AudioState.RestartCount != 6 ||
                selectionPrologue.Vm.AudioState.LoopRestartCount != 2 ||
                selectionPrologue.Vm.AudioState.StopCount != 12 ||
                selectionPrologue.Vm.AudioState.IgnoredControlCount != 0 ||
                selectionPrologue.Vm.AudioState.PendingBackendClearCount != 0 ||
                selectionPrologue.Vm.AudioState.ActiveChannelCount != 3 ||
                selectionPrologue.Vm.AudioState.LastRestartChannel != 9 ||
                selectionPrologue.Vm.AudioState.LastRestartLoopMode != 1 ||
                !beginGameSoundChannel9Found || beginGameSoundChannel9Id != 115 ||
                beginGameSoundChannel9LoopMode != 1 ||
                selectionPrologue.Vm.SceneEntityState.PrimaryReadCount != 63 ||
                selectionPrologue.Vm.SceneEntityState.SecondaryReadCount != 56 ||
                selectionPrologue.Vm.SceneEntityState.MissingReadCount != 14 ||
                selectionPrologue.Vm.SceneEntityState.ScalarReadCount != 1086 ||
                selectionPrologue.Vm.SceneEntityState.ScalarMissingReadCount != 1086 ||
                selectionPrologue.Vm.RenderState.TextureResourceQueryCount != 43 ||
                selectionPrologue.Vm.SceneEntityState.SwapOrMoveCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.PrimaryWriteCount != 63 ||
                selectionPrologue.Vm.SceneEntityState.SecondaryWriteCount != 12 ||
                selectionPrologue.Vm.SceneEntityState.CreatedOnWriteCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.DirtyMarkCount != 98 ||
                selectionPrologue.Vm.SceneEntityState.AuxiliaryWriteCount != 43 ||
                selectionPrologue.Vm.SceneEntityState.AuxiliaryCreatedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Transform21ECallCount != 4 ||
                selectionPrologue.Vm.SceneEntityState.Transform21FCallCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Transform220CallCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.TransformAppliedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.TransformInactiveSkipCount != 11 ||
                selectionPrologue.Vm.SceneEntityState.TransformCreatedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.TransformSecondaryDirtyMarkCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.WorldVectorQueryCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.WorldVectorSuccessCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.WorldVectorMissingCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FDCallCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FDCreatedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FDWriteCount != 7 ||
                selectionPrologue.Vm.SceneEntityState.LastPresentation1FDEntityId != 1 ||
                !beginGameEntityPresentation1FDFound || beginGameEntityPresentation1FDField68 != 1 ||
                beginGameEntityPresentation1FDX != unchecked((int)0x3F8CCCCD) ||
                beginGameEntityPresentation1FDY != unchecked((int)0x3F8CCCCD) ||
                beginGameEntityPresentation1FDZ != unchecked((int)0x3F800000) ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FECallCount != 4 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FECreatedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FEWriteCount != 4 ||
                selectionPrologue.Vm.SceneEntityState.LastPresentation1FEEntityId != 5 ||
                !beginGameEntityPresentation1FEFound || beginGameEntityPresentation1FEField68 != 1 ||
                beginGameEntityPresentation1FEX != 0 || beginGameEntityPresentation1FEY != 0 ||
                beginGameEntityPresentation1FEZ != unchecked((int)0x3F800000) ||
                beginGameEntityPresentation1FEDegrees != unchecked((int)0xC2AE0000) ||
                beginGameEntityPresentation1FERadians != unchecked((int)0xBFC25C20) ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FFCallCount != 12 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FFCreatedCount != 0 ||
                selectionPrologue.Vm.SceneEntityState.Presentation1FFWriteCount != 12 ||
                selectionPrologue.Vm.SceneEntityState.LastPresentation1FFEntityId != 2 ||
                !beginGameEntityPresentation1FFFound || beginGameEntityPresentation1FFField68 != 1 ||
                beginGameEntityPresentation1FFX != 0 || beginGameEntityPresentation1FFY != 0 ||
                beginGameEntityPresentation1FFZ != 0 ||
                selectionPrologue.Vm.TransitionState.Opcode243Count != 0 ||
                selectionPrologue.Vm.SpriteBatchState.GroupRenderCount != 38 ||
                selectionPrologue.Vm.SpriteBatchState.CellRenderCount != 38 ||
                selectionPrologue.Vm.SpriteBatchState.LastGroupId != 9 ||
                selectionPrologue.Vm.RenderState.TextureMetricQueryCount != 43 ||
                selectionPrologue.Vm.RenderState.MissingTextureMetricQueryCount != 0 ||
                selectionPrologue.Vm.RenderState.InvalidTextureMetricQueryCount != 0 ||
                selectionPrologue.Vm.RenderState.TextureLoadCount != 46 ||
                selectionPrologue.Vm.RenderState.DrawCount != 335 ||
                selectionPrologue.Vm.SceneSlotState.PrimaryFlags(4) != 1 ||
                selectionPrologue.Vm.SceneSlotState.MirrorFlags(148) != 1 ||
                beginGameExternalCalls != 3 || beginGameExternalReturns != 3 ||
                selectionPrologue.Vm.TransitionState.Opcode238Count != 2 ||
                selectionPrologue.Vm.TransitionState.Opcode24ECount != 2 ||
                selectionPrologue.Vm.TransitionState.Opcode21CCount != 80 ||
                selectionPrologue.Vm.TransitionState.Opcode28Count != 1 ||
                selectionPrologue.Vm.TransitionState.StripedTransitionSetupFailureCount != 0 ||
                selectionPrologue.Vm.TransitionState.Current?.Opcode != 0x25 ||
                selectionPrologue.Vm.TransitionState.Current?.SourceId != 1 ||
                selectionPrologue.Vm.TransitionState.Current?.NativeMode != 4 ||
                selectionPrologue.Vm.TransitionState.Current?.RawDuration != 30 ||
                selectionPrologue.Vm.TransitionState.Current?.DurationTicks != 30 ||
                selectionPrologue.Vm.TransitionState.Current?.PixelStep != 16 ||
                selectionPrologue.Vm.TransitionState.Current?.SegmentCount != 0 ||
                selectionPrologue.Vm.TransitionState.NativeField55E08 != 2000 ||
                selectionPrologue.Vm.TransitionState.NativeField55E0C != 0x10003 ||
                selectionPrologue.Vm.TransitionState.NativeControlFlags != 0xC0004418u ||
                beginGamePointer2DIndexes != 1226 || beginGameIntegerBlockCopies != 5 ||
                beginGameIntegerBlockElements != 48 || beginGameStringAssignments != 4 ||
                beginGameIntegerZeroFills != 150 || beginGameIntegerZeroFillElements != 3944 ||
                beginGameGlobalState != 4 || beginGameGlobalMirror != 1 ||
                beginGame228Status != 0 || beginGame228EntityId != 2 ||
                beginGame228X != 292 || beginGame228Y != -14 || beginGame228Z != 0 ||
                beginGameHash != "86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC" ||
                beginGamePhaseHash != "AD332693A29A3C4E27F7EAE0D7644E44088916541BCFA5A8C0EB9ECE94C60CF4"))
                failures.Add($"Authentic Begin Game route mismatch: {selectionPrologue.VmTrace.StopReason} " +
                    $"0x{selectionPrologue.VmTrace.StopOpcode:X} @ 0x{selectionPrologue.VmTrace.StopByteOffset:X}; " +
                    $"startup={startupCompletion?.StopReason}/0x{startupCompletion?.StopByteOffset:X}; " +
                    $"scene={completedScene?.StopReason}/{completedScene?.ExecutedInstructionCount}; " +
                    $"roots={selectionPrologue.RootTransitionCount}/{selectionPrologue.SchedulerReturnCount}; " +
                    $"script={selectionPrologue.VmTrace.ActiveScriptName}/{selectionPrologue.VmTrace.ActiveScriptId}; " +
                    $"depth={selectionPrologue.VmTrace.ExternalScriptDepth}/{selectionPrologue.Vm.CurrentCallDepth}; " +
                    $"executed={selectionPrologue.VmTrace.ExecutedInstructionCount}; progress={selectionPrologue.Vm.EntryControlState.Progress}; " +
                    $"external={beginGameExternalCalls}/{beginGameExternalReturns}; pointer2d={beginGamePointer2DIndexes}; " +
                    $"field={selectionPrologue.Vm.FieldRenderState.RectangleCount}/{selectionPrologue.Vm.FieldRenderState.BlitCount}/" +
                    $"{selectionPrologue.Vm.FieldRenderState.PresentRangeCount}/{selectionPrologue.Vm.FieldRenderState.ColorRangeCount}; " +
                    $"globals={beginGameGlobalState}/{beginGameGlobalMirror}.");

            var aimButtonQueriesBefore = selectionPrologue.Vm.InputState.ButtonQueryCount;
            var aimDownBudget = 100;
            while (selectionPrologue.Vm.InputState.ButtonQueryCount == aimButtonQueriesBefore &&
                   aimDownBudget-- > 0)
                selectionSession.Tick(new Sys4InputSnapshot(true, true, false, false, 512, 288));
            selectionPrologue.Vm.TryGetLocalInteger(5, out var aimPressedLatch);
            var aimReleaseBudget = 200;
            GameTickResult aimReleaseResult = selectionSession.Tick(
                new Sys4InputSnapshot(true, false, false, false, 512, 288));
            while (selectionPrologue.VmTrace.ActiveScriptName == "AIM.BIN" &&
                   selectionPrologue.VmTrace.StopReason == Sys4VmStopReason.Waiting &&
                   selectionPrologue.VmTrace.StopByteOffset == 0x3FC && aimReleaseBudget-- > 0)
                aimReleaseResult = selectionSession.Tick(
                    new Sys4InputSnapshot(true, false, false, false, 512, 288));
            aimClickProbe = $"down={aimDownBudget}:latch={aimPressedLatch}:release={aimReleaseBudget}:" +
                            $"{aimReleaseResult.Status}:{selectionPrologue.VmTrace.StopReason}:" +
                            $"0x{selectionPrologue.VmTrace.StopOpcode:X}@0x{selectionPrologue.VmTrace.StopByteOffset:X}:" +
                            $"script={selectionPrologue.VmTrace.ActiveScriptName}/{selectionPrologue.VmTrace.ActiveScriptId}:" +
                            $"depth={selectionPrologue.VmTrace.ExternalScriptDepth}:" +
                            $"executed={selectionPrologue.VmTrace.ExecutedInstructionCount}:" +
                            $"progress={selectionPrologue.Vm.EntryControlState.Progress}";
            RefreshVmRenderPreviewIfChanged();
            if (_vmRenderPreview == null)
                throw new InvalidOperationException("VM preview disappeared after AIM click release.");
            srpgEntryPixels = WriteSnapshot(srpgEntrySnapshotPath, _vmRenderPreview.Texture.GetPixels32(),
                _vmRenderPreview.Texture.width, _vmRenderPreview.Texture.height);
            srpgEntryHash = Sha256(File.ReadAllBytes(srpgEntrySnapshotPath));
            // Deterministic compatibility fixture only. Current FIELD affine exposes
            // separated terrain islands; this golden prevents silent drift but is
            // explicitly not visual-parity acceptance (tracked in Doc/Plan.md).
            if (srpgEntryPixels != 356747 ||
                srpgEntryHash != "9011DBA44D6E04169934B5BFAC2183AD4E6439151C3D86840CD359B02F073CC6")
                failures.Add($"Known non-parity SRPG terrain fixture changed: pixels={srpgEntryPixels}, hash={srpgEntryHash}.");
            srpgFieldTextures = string.Join("|", selectionPrologue.Vm.FieldRenderState.Textures.Values
                .OrderBy(record => record.Slot)
                .Select(record => $"t{record.Slot}:s0x{record.SourceId:X}:k0x{record.NativeColorKey:X8}"));
            var srpgRenderState = selectionPrologue.Vm.RenderState;
            srpgRenderTextures = string.Join("|", srpgRenderState.Textures
                .Select(record => $"t{record.Id}:{record.Width}x{record.Height}:s{(record.SourceId is int sourceId ? $"0x{sourceId:X}" : "target")}"));
            srpgRenderLayers = string.Join("|", srpgRenderState.Layers
                .Where(record => record.TextureId == 83 || record.LayerId is >= 5500 and < 5510)
                .Select(record => $"l{record.LayerId}:t{record.TextureId}:src({record.X},{record.Y},{record.Width},{record.Height}):dst({record.OffsetX},{record.OffsetY}):f0x{record.NativeFlags:X}"));
            srpgCommittedLayers = srpgRenderState.CommittedBackbufferSnapshot == null
                ? "none"
                : string.Join("|", srpgRenderState.CommittedBackbufferSnapshot.Layers
                    .Where(record => record.TextureId == 83 || record.LayerId is >= 5500 and < 5510)
                    .Select(record => $"l{record.LayerId}:t{record.TextureId}:src({record.X},{record.Y},{record.Width},{record.Height}):dst({record.OffsetX},{record.OffsetY}):f0x{record.NativeFlags:X}"));
            srpgTargetSnapshots = string.Join("|", srpgRenderState.RenderTargetSnapshots
                .Select(snapshot => $"t{snapshot.TextureId}:{snapshot.Width}x{snapshot.Height}:{snapshot.Textures.Count}tex:{snapshot.Layers.Count}layers"));
            foreach (var atlasSource in new[] { 0x4389, 0x341B })
            {
                var atlasEntry = _vfs!.ResolveNumeric(atlasSource);
                var atlas = AgfDecoder.Decode(atlasEntry.ReadAllBytes(), atlasEntry.LogicalId);
                WriteSnapshot(Path.Combine(Path.GetDirectoryName(srpgEntrySnapshotPath)!,
                        $"srpg-atlas-{atlasSource:X}.png"), atlas.GetPixels32(), atlas.width, atlas.height);
                Destroy(atlas);
            }
            srpgFieldRectangles = string.Join("|", selectionPrologue.Vm.FieldRenderState.Rectangles.TakeLast(20)
                .Select(record => $"d{record.Target}:({record.Left},{record.Top})-({record.Right},{record.Bottom}):a{record.Alpha}:c0x{record.Color:X8}"));
            srpgFieldBlits = string.Join("|", selectionPrologue.Vm.FieldRenderState.Blits.TakeLast(40)
                .Select(record => $"s{record.Source}:d{record.Destination}:({record.SourceLeft},{record.SourceTop})-({record.SourceRight},{record.SourceBottom})->({record.DestinationLeft},{record.DestinationTop})"));
            if ((aimPressedLatch & 1) == 0 || aimDownBudget < 0 || aimReleaseBudget < 0 ||
                (selectionPrologue.VmTrace.ActiveScriptName == "AIM.BIN" &&
                 selectionPrologue.VmTrace.StopByteOffset == 0x3FC))
                failures.Add($"AIM physical click release route differs: {aimClickProbe}.");

            // Authentic FIELD controller gate. FIELD has already registered actions
            // 0..10 and is waiting on manager opcode 0xCD here. One fresh Left sample
            // must dispatch one authored callback; this caught BUNKI-only enablement.
            if (selectionPrologue.VmTrace.ActiveScriptName == "FIELD.BIN")
            {
                var fieldManagerBefore = selectionPrologue.Vm.InputState.ManagerCallbackDispatchCount;
                selectionSession.Tick(new Sys4InputSnapshot(true, false, false, false,
                    512, 288, 1u << 3, 1u << 3));
                var fieldManagerDelta = selectionPrologue.Vm.InputState.ManagerCallbackDispatchCount -
                                        fieldManagerBefore;
                if (fieldManagerDelta != 1)
                    failures.Add($"FIELD controller manager dispatch mismatch: {fieldManagerDelta}, expected 1.");
            }
            else
                failures.Add($"FIELD controller proof unavailable at {selectionPrologue.VmTrace.ActiveScriptName}.");
        }
        catch (Exception exception)
        {
            failures.Add($"VM selection interaction failed: {exception.Message}");
        }

        try
        {
            TestVfsPrecedence(Path.Combine(Path.GetDirectoryName(snapshotPath)!, "vfs-precedence"));
        }
        catch (Exception exception)
        {
            failures.Add($"VFS precedence test failed: {exception.Message}");
        }

        ReturnToTitle();
        if (_session?.Screen != GameScreen.Title)
            failures.Add("Back navigation did not return to title state.");

        var tracePath = Path.Combine(Path.GetDirectoryName(snapshotPath)!, "startup-script.trace.txt");
        if (prologue != null)
            WriteStartupTrace(tracePath, prologue);

        var resultPath = ArgumentValue("--test-result") ?? Path.ChangeExtension(snapshotPath, ".result.txt");
        var resultLines = new List<string>
        {
            failures.Count == 0 ? "PASS" : "FAIL",
            $"assets_loaded={AssetsLoaded}",
            $"screen={Screen.width}x{Screen.height}",
            $"buttons={string.Join("|", ButtonLabels)}",
            $"activation_count={_activationCount}",
            $"last_activated={_lastActivated}",
            $"non_black_pixels={nonBlackPixels}",
            $"vfs_archives={_vfs?.ArchiveCount ?? 0}",
            $"vfs_entries={_vfs?.ArchiveEntryCount ?? 0}",
            $"vfs_unique_ids={_vfs?.UniqueArchiveEntryCount ?? 0}",
            $"replay_structural_choice_owners={_replayStructuralChoiceOwners}",
            $"startup_source={prologue?.StartupScript.SourceKind}",
            $"first_scene_source={prologue?.FirstScene.SourceKind}",
            $"startup_signature={prologue?.StartupDocument.Header.Signature.Trim()}",
            $"startup_engine_version={prologue?.StartupDocument.Header.EngineVersion}",
            $"decoded_instructions={prologue?.VmTrace.DecodedInstructionCount}",
            $"frames={prologue?.VmTrace.FrameCount}",
            $"frame_driver_status={frameCapResult?.Status}",
            $"frame_limit={_session?.FrameLimit}",
            $"input_tick_status={inputTickResult?.Status}",
            $"input_tick_reason={inputTickResult?.Reason}",
            $"input_release_status={inputReleaseTickResult?.Status}",
            $"input_dispatcher_word=0x{prologue?.InputDispatcherWordOffset:X}",
            $"last_action_mask=0x{prologue?.LastDeliveredActionMask:X}",
            $"host_input_dispatches={prologue?.HostInputDispatchCount}",
            $"frame_executed_instructions={prologue?.VmTrace.FrameExecutedInstructionCount}",
            $"resume_offset=0x{prologue?.VmTrace.ResumeByteOffset:X}",
            $"executed_instructions={prologue?.VmTrace.ExecutedInstructionCount}",
            $"stop_reason={prologue?.VmTrace.StopReason}",
            $"stop_opcode=0x{prologue?.VmTrace.StopOpcode:X}",
            $"stop_offset=0x{prologue?.VmTrace.StopByteOffset:X}",
            $"set_tb_state=0x{prologue?.VmTrace.TbState:X8}",
            $"current_data_restores={prologue?.VmTrace.CurrentDataRestoreCount}",
            $"jumps_taken={prologue?.VmTrace.JumpCount}",
            $"conditional_branches={prologue?.VmTrace.ConditionalBranchCount}",
            $"subroutine_calls={prologue?.VmTrace.SubroutineCallCount}",
            $"subroutine_returns={prologue?.VmTrace.ReturnCount}",
            $"max_call_depth={prologue?.VmTrace.MaxCallDepth}",
            $"inline_array_copies={prologue?.VmTrace.InlineArrayCopyCount}",
            $"inline_array_elements={prologue?.VmTrace.InlineArrayElementCount}",
            $"render_begins={prologue?.VmTrace.RenderBeginCount}",
            $"render_ends={prologue?.VmTrace.RenderEndCount}",
            $"render_resets={prologue?.VmTrace.RenderResetCount}",
            $"layer_invalidations={prologue?.VmTrace.LayerInvalidationCount}",
            $"texture_creates={prologue?.VmTrace.TextureCreateCount}",
            $"texture_loads={prologue?.VmTrace.TextureLoadCount}",
            $"texture_releases={prologue?.VmTrace.TextureReleaseCount}",
            $"texture_draws={prologue?.VmTrace.TextureDrawCount}",
            $"layer_property_202={prologue?.VmTrace.LayerProperty202Count}",
            $"layer_property_203={prologue?.VmTrace.LayerProperty203Count}",
            $"active_textures={prologue?.VmTrace.ActiveTextureCount}",
            $"active_layers={prologue?.VmTrace.ActiveLayerCount}",
            $"render_target_binds={prologue?.VmTrace.RenderTargetBindCount}",
            $"render_target_bind_failures={prologue?.VmTrace.RenderTargetBindFailureCount}",
            $"render_target_clears={prologue?.VmTrace.RenderTargetClearCount}",
            $"renderer_presents={prologue?.VmTrace.RendererPresentCount}",
            $"current_render_target={prologue?.VmTrace.CurrentRenderTargetId?.ToString() ?? "backbuffer"}",
            $"texture_sweeps={prologue?.VmTrace.TextureSweepCount}",
            $"texture_sweep_visits={prologue?.VmTrace.TextureSweepVisitCount}",
            $"message_alpha_reads={prologue?.VmTrace.MessageWindowAlphaReadCount}",
            $"bit_sets={prologue?.VmTrace.BitSetCount}",
            $"bit_clears={prologue?.VmTrace.BitClearCount}",
            $"bit_tests={prologue?.VmTrace.BitTestCount}",
            $"transitions={prologue?.VmTrace.TransitionCount}",
            $"animated_transitions={prologue?.VmTrace.AnimatedTransitionCount}",
            $"immediate_transitions={prologue?.VmTrace.ImmediateTransitionCount}",
            $"sound_plays={prologue?.VmTrace.SoundPlayCount}",
            $"sound_restarts={prologue?.VmTrace.SoundRestartCount}",
            $"sound_stops={prologue?.VmTrace.SoundStopCount}",
            $"active_sound_channels={prologue?.VmTrace.ActiveSoundChannelCount}",
            $"ignored_sound_controls={prologue?.VmTrace.IgnoredSoundControlCount}",
            $"new_game_state=PrologueReady",
            $"back_state={_session?.Screen}",
            $"snapshot={snapshotPath}",
            $"configuration_snapshot={Path.GetFullPath(configurationSnapshotPath)}",
            $"configuration_sha256={configurationHash}",
            $"configuration_decoded={configurationProof?.Document.Instructions.Count}",
            $"configuration_executed={configurationProof?.VmTrace.ExecutedInstructionCount}",
            $"configuration_stop_reason={configurationProof?.VmTrace.StopReason}",
            $"configuration_stop_opcode=0x{configurationProof?.VmTrace.StopOpcode:X}",
            $"configuration_stop_offset=0x{configurationProof?.VmTrace.StopByteOffset:X}",
            $"configuration_active_script={configurationProof?.VmTrace.ActiveScriptName}",
            $"configuration_rendered_layers={configurationRenderedLayers}",
            $"configuration_missing_layers={configurationMissingLayers}",
            $"diagnostic_snapshot={Path.GetFullPath(diagnosticSnapshotPath)}",
            $"vm_render_snapshot={Path.GetFullPath(vmRenderSnapshotPath)}",
            $"agf_decode_snapshot={Path.GetFullPath(agfDecodeSnapshotPath)}",
            $"agf_decode_sha256={agfDecodeHash}",
            $"vm_render_sources={vmRenderSources}",
            $"vm_rendered_layers={vmRenderedLayers}",
            $"vm_missing_layers={vmMissingLayers}",
            $"vm_render_non_black_pixels={vmRenderPixels}",
            $"vm_render_sha256={vmRenderHash}",
            $"selection_before={selectionBefore}",
            $"selection_intermediate={selectionIntermediate}",
            $"selection_after={selectionAfter}",
            $"selection_tick_status={selectionTickResult?.Status}",
            $"selection_stop_reason={selectionTickResult?.Trace.StopReason}",
            $"selection_stop_opcode=0x{selectionTickResult?.Trace.StopOpcode:X}",
            $"selection_stop_offset=0x{selectionTickResult?.Trace.StopByteOffset:X}",
            $"selection_active_script_id=0x{selectionTickResult?.Trace.ActiveScriptId:X}",
            $"selection_active_script={selectionTickResult?.Trace.ActiveScriptName}",
            $"selection_external_script_calls={selectionTickResult?.Trace.ExternalScriptCallCount}",
            $"selection_external_script_returns={selectionTickResult?.Trace.ExternalScriptReturnCount}",
            $"selection_external_script_depth={selectionTickResult?.Trace.ExternalScriptDepth}",
            $"selection_tooltip={selectionTooltip}",
            $"selection_text_emissions={selectionTextEmissions}",
            $"selection_line_ends={selectionLineEnds}",
            $"selection_snapshot={Path.GetFullPath(selectionSnapshotPath)}",
            $"selection_sha256={selectionHash}",
            $"selection_probe={selectionProbe}",
            $"host_overlay_isolation={hostOverlayIsolation}",
            $"cold_click_probe={coldClickProbe}",
            $"aim_click_probe={aimClickProbe}",
            $"srpg_entry_snapshot={Path.GetFullPath(srpgEntrySnapshotPath)}",
            $"srpg_entry_non_black_pixels={srpgEntryPixels}",
            $"srpg_entry_sha256={srpgEntryHash}",
            $"srpg_field_textures={srpgFieldTextures}",
            $"srpg_render_textures={srpgRenderTextures}",
            $"srpg_render_layers={srpgRenderLayers}",
            $"srpg_committed_layers={srpgCommittedLayers}",
            $"srpg_target_snapshots={srpgTargetSnapshots}",
            $"srpg_field_rectangles={srpgFieldRectangles}",
            $"srpg_field_blits={srpgFieldBlits}",
            $"begin_game_tick_status={beginGameTickResult?.Status}",
            $"begin_game_stop_reason={beginGameTickResult?.Trace.StopReason}",
            $"begin_game_stop_opcode=0x{beginGameTickResult?.Trace.StopOpcode:X}",
            $"begin_game_stop_offset=0x{beginGameTickResult?.Trace.StopByteOffset:X}",
            $"begin_game_stop_label={beginGameTickResult?.Trace.StopLabel}",
            $"begin_game_active_script_id=0x{beginGameTickResult?.Trace.ActiveScriptId:X}",
            $"begin_game_active_script={beginGameTickResult?.Trace.ActiveScriptName}",
            $"begin_game_external_depth={beginGameTickResult?.Trace.ExternalScriptDepth}",
            $"begin_game_executed_instructions={beginGameTickResult?.Trace.ExecutedInstructionCount}",
            $"begin_game_call_depth={beginGameCallDepth}",
            $"begin_game_entry_registrations={beginGameEntryRegistrations}",
            $"begin_game_entry_activations={beginGameEntryActivations}",
            $"begin_game_entry_progress_one_markers={beginGameEntryProgressOneMarkers}",
            $"begin_game_entry_progress={beginGameEntryProgress}",
            $"begin_game_entry_first=0x{beginGameEntryFirst:X}",
            $"begin_game_entry_second=0x{beginGameEntrySecond:X}",
            $"begin_game_transfer_first_routes={beginGameTransferFirstRoutes}",
            $"begin_game_transfer_second_routes={beginGameTransferSecondRoutes}",
            $"begin_game_transfer_completions={beginGameTransferCompletions}",
            $"begin_game_transfer_resume_probes={beginGameTransferResumeProbes}",
            $"begin_game_transfer_flags=0x{beginGameTransferFlags:X8}",
            $"begin_game_transfer_saved_flags=0x{beginGameTransferSavedFlags:X8}",
            $"begin_game_transfer_resume=0x{beginGameTransferResume:X}",
            $"begin_game_transfer_pending_script={beginGameTransferPendingScript}",
            $"begin_game_mouse_regions={beginGameMouseRegions}",
            $"begin_game_mouse_region_registrations={beginGameMouseRegionRegistrations}",
            $"begin_game_mouse_region_updates={beginGameMouseRegionUpdates}",
            $"begin_game_mouse_region_update_misses={beginGameMouseRegionUpdateMisses}",
            $"begin_game_mouse_region_owner={beginGameMouseRegionOwner}",
            $"begin_game_mouse_region_resets={beginGameMouseRegionResets}",
            $"begin_game_mouse_tracking_begins={beginGameMouseTrackingBegins}",
            $"begin_game_mouse_hit_tests={beginGameMouseHitTests}",
            $"begin_game_mouse_active_region={beginGameMouseActiveRegion}",
            $"begin_game_mouse_tracking_timeout={beginGameMouseTrackingTimeout}",
            $"begin_game_mouse_tracking_initialized={beginGameMouseTrackingInitialized}",
            $"begin_game_mouse_tracking_pending={beginGameMouseTrackingPending}",
            $"begin_game_mouse_lifecycle_latch={beginGameMouseLifecycleLatch}",
            $"begin_game_root_transitions={beginGameRootTransitions}",
            $"begin_game_startup_stop=0x{beginGameStartupStop:X}",
            $"begin_game_completed_scene_stop=0x{beginGameCompletedSceneStop:X}",
            $"begin_game_completed_scene_instructions={beginGameCompletedSceneInstructions}",
            $"begin_game_completed_tutorial_instructions={beginGameCompletedTutorialInstructions}",
            $"begin_game_scheduler_returns={beginGameSchedulerReturns}",
            $"begin_game_scheduler_stop=0x{beginGameSchedulerStop:X}",
            $"begin_game_scene_slot_resets={beginGameSceneSlotResets}",
            $"begin_game_scene_slot_sets={beginGameSceneSlotSets}",
            $"begin_game_scene_slot_primary_4={beginGameSceneSlotPrimary4}",
            $"begin_game_scene_slot_mirror_148={beginGameSceneSlotMirror148}",
            $"begin_game_bgm_resets={beginGameBgmResets}",
            $"begin_game_bgm_fade_completions={beginGameBgmFadeCompletions}",
            $"begin_game_bgm_play_requests={beginGameBgmPlayRequests}",
            $"begin_game_bgm_backend_starts={beginGameBgmBackendStarts}",
            $"begin_game_bgm_reuses={beginGameBgmReuses}",
            $"begin_game_bgm_sound_id={beginGameBgmSoundId}",
            $"begin_game_bgm_loop_mode={beginGameBgmLoopMode}",
            $"begin_game_bgm_volume_applies={beginGameBgmVolumeApplies}",
            $"begin_game_bgm_applied_volume={beginGameBgmAppliedVolume}",
            $"begin_game_bgm_fade_requests={beginGameBgmFadeRequests}",
            $"begin_game_bgm_fade_forced_completions={beginGameBgmFadeForcedCompletions}",
            $"begin_game_bgm_fade_target={beginGameBgmFadeTarget}",
            $"begin_game_bgm_fade_raw_duration={beginGameBgmFadeRawDuration}",
            $"begin_game_bgm_fade_duration_ticks={beginGameBgmFadeDurationTicks}",
            $"begin_game_bgm_fade_step={beginGameBgmFadeStep}",
            $"begin_game_sound_plays={beginGameSoundPlays}",
            $"begin_game_sound_restarts={beginGameSoundRestarts}",
            $"begin_game_sound_loop_restarts={beginGameSoundLoopRestarts}",
            $"begin_game_sound_stops={beginGameSoundStops}",
            $"begin_game_sound_ignored_controls={beginGameSoundIgnoredControls}",
            $"begin_game_sound_pending_clears={beginGameSoundPendingClears}",
            $"begin_game_sound_active_channels={beginGameSoundActiveChannels}",
            $"begin_game_sound_last_restart_channel={beginGameSoundLastRestartChannel}",
            $"begin_game_sound_last_restart_loop_mode={beginGameSoundLastRestartLoopMode}",
            $"begin_game_sound_channel_9_found={beginGameSoundChannel9Found}",
            $"begin_game_sound_channel_9_id={beginGameSoundChannel9Id}",
            $"begin_game_sound_channel_9_loop_mode={beginGameSoundChannel9LoopMode}",
            $"begin_game_entity_primary_reads={beginGameEntityPrimaryReads}",
            $"begin_game_entity_secondary_reads={beginGameEntitySecondaryReads}",
            $"begin_game_entity_missing_reads={beginGameEntityMissingReads}",
            $"begin_game_entity_scalar_reads={beginGameEntityScalarReads}",
            $"begin_game_entity_scalar_missing_reads={beginGameEntityScalarMissingReads}",
            $"begin_game_entity_scalar_table_reads={beginGameEntityScalarTableReads}",
            $"begin_game_entity_swaps_or_moves={beginGameEntitySwapsOrMoves}",
            $"begin_game_entity_primary_writes={beginGameEntityPrimaryWrites}",
            $"begin_game_entity_secondary_writes={beginGameEntitySecondaryWrites}",
            $"begin_game_entity_created_on_write={beginGameEntityCreatedOnWrite}",
            $"begin_game_entity_dirty_marks={beginGameEntityDirtyMarks}",
            $"begin_game_entity_auxiliary_writes={beginGameEntityAuxiliaryWrites}",
            $"begin_game_entity_auxiliary_creates={beginGameEntityAuxiliaryCreates}",
            $"begin_game_entity_transform_21e_calls={beginGameEntityTransform21ECalls}",
            $"begin_game_entity_transform_21f_calls={beginGameEntityTransform21FCalls}",
            $"begin_game_entity_transform_220_calls={beginGameEntityTransform220Calls}",
            $"begin_game_entity_transform_applied={beginGameEntityTransformApplied}",
            $"begin_game_entity_transform_inactive={beginGameEntityTransformInactive}",
            $"begin_game_entity_transform_created={beginGameEntityTransformCreated}",
            $"begin_game_entity_transform_secondary_dirty={beginGameEntityTransformSecondaryDirty}",
            $"begin_game_entity_world_vector_queries={beginGameEntityWorldVectorQueries}",
            $"begin_game_entity_world_vector_successes={beginGameEntityWorldVectorSuccesses}",
            $"begin_game_entity_world_vector_misses={beginGameEntityWorldVectorMisses}",
            $"begin_game_entity_presentation_1fd_calls={beginGameEntityPresentation1FDCalls}",
            $"begin_game_entity_presentation_1fd_creates={beginGameEntityPresentation1FDCreates}",
            $"begin_game_entity_presentation_1fd_writes={beginGameEntityPresentation1FDWrites}",
            $"begin_game_entity_presentation_1fd_last_id={beginGameEntityPresentation1FDLastId}",
            $"begin_game_entity_presentation_1fd_found={beginGameEntityPresentation1FDFound}",
            $"begin_game_entity_presentation_1fd_field_68={beginGameEntityPresentation1FDField68}",
            $"begin_game_entity_presentation_1fd_x={beginGameEntityPresentation1FDX}",
            $"begin_game_entity_presentation_1fd_y={beginGameEntityPresentation1FDY}",
            $"begin_game_entity_presentation_1fd_z={beginGameEntityPresentation1FDZ}",
            $"begin_game_entity_presentation_1fe_calls={beginGameEntityPresentation1FECalls}",
            $"begin_game_entity_presentation_1fe_creates={beginGameEntityPresentation1FECreates}",
            $"begin_game_entity_presentation_1fe_writes={beginGameEntityPresentation1FEWrites}",
            $"begin_game_entity_presentation_1fe_last_id={beginGameEntityPresentation1FELastId}",
            $"begin_game_entity_presentation_1fe_found={beginGameEntityPresentation1FEFound}",
            $"begin_game_entity_presentation_1fe_field_68={beginGameEntityPresentation1FEField68}",
            $"begin_game_entity_presentation_1fe_x={beginGameEntityPresentation1FEX}",
            $"begin_game_entity_presentation_1fe_y={beginGameEntityPresentation1FEY}",
            $"begin_game_entity_presentation_1fe_z={beginGameEntityPresentation1FEZ}",
            $"begin_game_entity_presentation_1fe_degrees={beginGameEntityPresentation1FEDegrees}",
            $"begin_game_entity_presentation_1fe_radians={beginGameEntityPresentation1FERadians}",
            $"begin_game_entity_presentation_1ff_calls={beginGameEntityPresentation1FFCalls}",
            $"begin_game_entity_presentation_1ff_creates={beginGameEntityPresentation1FFCreates}",
            $"begin_game_entity_presentation_1ff_writes={beginGameEntityPresentation1FFWrites}",
            $"begin_game_entity_presentation_1ff_last_id={beginGameEntityPresentation1FFLastId}",
            $"begin_game_entity_presentation_1ff_found={beginGameEntityPresentation1FFFound}",
            $"begin_game_entity_presentation_1ff_field_68={beginGameEntityPresentation1FFField68}",
            $"begin_game_entity_presentation_1ff_x={beginGameEntityPresentation1FFX}",
            $"begin_game_entity_presentation_1ff_y={beginGameEntityPresentation1FFY}",
            $"begin_game_entity_presentation_1ff_z={beginGameEntityPresentation1FFZ}",
            $"begin_game_scene_control_9d73c={beginGameSceneControlValue}",
            $"begin_game_scene_control_writes={beginGameSceneControlWrites}",
            $"begin_game_scene_control_true_writes={beginGameSceneControlTrueWrites}",
            $"begin_game_scene_control_false_writes={beginGameSceneControlFalseWrites}",
            $"begin_game_engine_query_1c7={beginGameEngineQuery1C7}",
            $"begin_game_engine_query_1cc={beginGameEngineQuery1CC}",
            $"begin_game_engine_query_1c7_result={beginGameEngineQuery1C7Result}",
            $"begin_game_engine_query_1cc_result={beginGameEngineQuery1CCResult}",
            $"begin_game_native_field_7207c={beginGameNativeField7207C}",
            $"begin_game_message_waits={beginGameMessageWaits}",
            $"begin_game_message_wait_value={beginGameMessageWaitValue}",
            $"begin_game_message_input_resets={beginGameMessageInputResets}",
            $"begin_game_message_window_initializations={beginGameMessageWindowInitializations}",
            $"begin_game_text_skip_completions={beginGameTextSkipCompletions}",
            $"begin_game_auto_message_schedules={beginGameAutoMessageSchedules}",
            $"begin_game_furigana_count={beginGameFuriganaCount}",
            $"begin_game_furigana_mode={beginGameFuriganaMode}",
            $"begin_game_furigana_base=[{beginGameFuriganaBase}]",
            $"begin_game_furigana_reading=[{beginGameFuriganaReading}]",
            $"begin_game_voice_text_resets={beginGameVoiceTextResets}",
            $"begin_game_voice_text_channel12_cleanups={beginGameVoiceTextChannel12Cleanups}",
            $"begin_game_voice_text_channel12_cleanup_successes={beginGameVoiceTextChannel12CleanupSuccesses}",
            $"begin_game_voice_text_field_14908={beginGameVoiceTextField14908}",
            $"begin_game_voice_text_field_14934={beginGameVoiceTextField14934}",
            $"begin_game_voice_text_field_7209c={beginGameVoiceTextField7209C}",
            $"begin_game_voice_text_field_720a0={beginGameVoiceTextField720A0}",
            $"begin_game_voice_text_field_7208c={beginGameVoiceTextField7208C}",
            $"begin_game_voice_activity_calls={beginGameVoiceActivityCalls}",
            $"begin_game_voice_activity_whole_clears={beginGameVoiceActivityWholeClears}",
            $"begin_game_voice_activity_writes={beginGameVoiceActivityWrites}",
            $"begin_game_voice_activity_preserves={beginGameVoiceActivityPreserves}",
            $"begin_game_voice_activity_field_72094={beginGameVoiceActivityField72094}",
            $"begin_game_voice_activity_field_72098={beginGameVoiceActivityField72098}",
            $"begin_game_voice_activity_source_sets={beginGameVoiceActivitySourceSets}",
            $"begin_game_voice_requests={beginGameVoiceRequests}",
            $"begin_game_voice_direct_plays={beginGameVoiceDirectPlays}",
            $"begin_game_voice_pending_stores={beginGameVoicePendingStores}",
            $"begin_game_voice_fade_activations={beginGameVoiceFadeActivations}",
            $"begin_game_voice_source_toggles={beginGameVoiceSourceToggles}",
            $"begin_game_voice_source_whole_clears={beginGameVoiceSourceWholeClears}",
            $"begin_game_voice_source_high_bit_sets={beginGameVoiceSourceHighBitSets}",
            $"begin_game_voice_auto_message_marks={beginGameVoiceAutoMessageMarks}",
            $"begin_game_voice_play_requests={beginGameVoicePlayRequests}",
            $"begin_game_voice_backend_starts={beginGameVoiceBackendStarts}",
            $"begin_game_voice_ignored_backends={beginGameVoiceIgnoredBackends}",
            $"begin_game_voice_sound_id={beginGameVoiceSoundId}",
            $"begin_game_voice_loop_mode={beginGameVoiceLoopMode}",
            $"begin_game_voice_fade_requests={beginGameVoiceFadeRequests}",
            $"begin_game_voice_fade_target={beginGameVoiceFadeTarget}",
            $"begin_game_voice_event_requests={beginGameVoiceEventRequests}",
            $"begin_game_voice_event_channel={beginGameVoiceEventChannel}",
            $"begin_game_voice_event_code=0x{beginGameVoiceEventCode:X}",
            $"begin_game_voice_event_id={beginGameVoiceEventId}",
            $"begin_game_display_slot_requests={beginGameDisplaySlotRequests}",
            $"begin_game_display_slot_pending_clears={beginGameDisplaySlotPendingClears}",
            $"begin_game_display_slot_gated_skips={beginGameDisplaySlotGatedSkips}",
            $"begin_game_display_slot_2={beginGameDisplaySlot2}",
            $"begin_game_display_slot_3={beginGameDisplaySlot3}",
            $"begin_game_channel_field_writes={beginGameChannelFieldWrites}",
            $"begin_game_channel_field_channel={beginGameChannelFieldChannel}",
            $"begin_game_channel_field_minus_10={beginGameChannelFieldMinus10}",
            $"begin_game_channel_field_minus_0c={beginGameChannelFieldMinus0C}",
            $"begin_game_current_data_stores={beginGameCurrentDataStores}",
            $"begin_game_current_data_store_index=0x{beginGameCurrentDataStoreIndex:X}",
            $"begin_game_current_data_store_value={beginGameCurrentDataStoreValue}",
            $"begin_game_scene_object_resets={beginGameSceneObjectResets}",
            $"begin_game_scene_object_top_level_count={beginGameSceneObjectTopLevelCount}",
            $"begin_game_scene_object_cleanups={beginGameSceneObjectCleanups}",
            $"begin_game_scene_object_frees={beginGameSceneObjectFrees}",
            $"begin_game_scene_object_sentinel_restored={beginGameSceneObjectSentinelRestored}",
            $"begin_game_texture_metric_queries={beginGameTextureMetricQueries}",
            $"begin_game_missing_texture_metric_queries={beginGameMissingTextureMetricQueries}",
            $"begin_game_invalid_texture_metric_queries={beginGameInvalidTextureMetricQueries}",
            $"begin_game_texture_loads={beginGameTextureLoads}",
            $"begin_game_texture_draws={beginGameTextureDraws}",
            $"begin_game_sprite_batch_groups={beginGameSpriteBatchGroups}",
            $"begin_game_sprite_batch_cells={beginGameSpriteBatchCells}",
            $"begin_game_sprite_batch_last_group={beginGameSpriteBatchLastGroup}",
            $"begin_game_bgm_fade_progress={beginGameBgmFadeProgress}",
            $"begin_game_state_after_press={beginGameStateAfterPress}",
            $"begin_game_state_after_timer={beginGameStateAfterTimer}",
            $"begin_game_timer_dispatches={beginGameTimerDispatches}",
            $"begin_game_transition_238={beginGameTransition238}",
            $"begin_game_transition_24e=0x{beginGameTransition24E:X}",
            $"begin_game_transition_flags=0x{beginGameTransitionFlags:X}",
            $"begin_game_transition_238_count={beginGameTransition238Count}",
            $"begin_game_transition_24e_count={beginGameTransition24ECount}",
            $"begin_game_transition_21c_count={beginGameTransition21CCount}",
            $"begin_game_transition_243_count={beginGameTransition243Count}",
            $"begin_game_transition_28_count={beginGameTransition28Count}",
            $"begin_game_transition_current_opcode=0x{beginGameTransitionCurrentOpcode:X}",
            $"begin_game_transition_current_source={beginGameTransitionCurrentSource}",
            $"begin_game_transition_current_mode={beginGameTransitionCurrentMode}",
            $"begin_game_transition_current_raw_duration={beginGameTransitionCurrentRawDuration}",
            $"begin_game_transition_current_duration_ticks={beginGameTransitionCurrentDurationTicks}",
            $"begin_game_transition_current_pixel_step={beginGameTransitionCurrentPixelStep}",
            $"begin_game_transition_current_segments={beginGameTransitionCurrentSegments}",
            $"begin_game_striped_transition_failures={beginGameStripedTransitionFailures}",
            $"begin_game_pointer_2d_indexes={beginGamePointer2DIndexes}",
            $"begin_game_integer_block_copies={beginGameIntegerBlockCopies}",
            $"begin_game_integer_block_elements={beginGameIntegerBlockElements}",
            $"begin_game_string_assignments={beginGameStringAssignments}",
            $"begin_game_integer_zero_fills={beginGameIntegerZeroFills}",
            $"begin_game_integer_zero_fill_elements={beginGameIntegerZeroFillElements}",
            $"begin_game_external_calls={beginGameExternalCalls}",
            $"begin_game_external_returns={beginGameExternalReturns}",
            $"begin_game_global_state={beginGameGlobalState}",
            $"begin_game_global_mirror={beginGameGlobalMirror}",
            $"begin_game_228_status={beginGame228Status}",
            $"begin_game_228_entity_id={beginGame228EntityId}",
            $"begin_game_228_x={beginGame228X}",
            $"begin_game_228_y={beginGame228Y}",
            $"begin_game_228_z={beginGame228Z}",
            $"begin_game_snapshot={Path.GetFullPath(beginGameSnapshotPath)}",
            $"begin_game_sha256={beginGameHash}",
            $"begin_game_phase_snapshot={Path.GetFullPath(beginGamePhaseSnapshotPath)}",
            $"begin_game_phase_sha256={beginGamePhaseHash}",
            $"trace={tracePath}"
        };
        resultLines.AddRange(failures.Select(failure => $"failure={failure}"));
        File.WriteAllLines(resultPath, resultLines);
        Debug.Log(failures.Count == 0 ? "TITLE_TEST_PASS" : $"TITLE_TEST_FAIL {string.Join("; ", failures)}");
        Application.Quit(failures.Count == 0 ? 0 : 1);
    }

    private void TestEushullyRoomOverview(List<string> failures)
    {
        if (_vfs == null)
        {
            failures.Add("Eushully room test has no VFS.");
            return;
        }

        try
        {
            var authoredRoomBgm = _vfs.Resolve("BGM029.OGG");
            if (!string.Equals(authoredRoomBgm.LogicalId, "BGM029.OGG", StringComparison.OrdinalIgnoreCase))
                failures.Add($"ROOM BGM 0x1D resolved as {authoredRoomBgm.LogicalId} instead of BGM029.OGG.");
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            failures.Add($"ROOM authored BGM029.OGG is unavailable: {exception.Message}");
        }

        var cases = new[] { (Tick: 0u, Host: 0), (Tick: 100u, Host: 2), (Tick: 200u, Host: 3), (Tick: 700u, Host: 1) };
        var sourceSets = new List<HashSet<string>>();
        foreach (var item in cases)
        {
            var session = new GameSession(_vfs, item.Tick);
            var room = session.StartEushullyRoom();
            var galleryCatalog = room.GalleryCatalog;
            var replayCatalog = room.ReplayCatalog;
            var distinctReplayIds = replayCatalog.SelectableEntries.Select(entry => entry.SceneId).Distinct().Count();
            room.Vm.TryGetGlobalInteger(0xFEC78, out var firstAuthoredGalleryResource);
            room.Vm.TryGetGlobalInteger(0x1003E7, out var firstAuthoredGalleryCategory);
            room.Vm.TryGetGlobalInteger(0x100F9F, out var firstAuthoredGalleryPage);
            room.Vm.TryGetGlobalInteger(0x101B57, out var firstAuthoredGallerySubindex);
            room.Vm.TryGetGlobalInteger(0x136364, out var firstAuthoredReplayId);
            room.Vm.TryGetGlobalInteger(0xFEC50, out var firstAuthoredCategoryAsset);
            if (firstAuthoredGalleryResource != 0x7B || firstAuthoredGalleryCategory != 1 ||
                firstAuthoredGalleryPage != 1 || firstAuthoredGallerySubindex != 1 ||
                galleryCatalog.EligibleRowCount <= 0 ||
                galleryCatalog.SelectableEntries.Any(entry => !entry.ResourceAvailable) ||
                galleryCatalog.Entries.Count > galleryCatalog.EligibleRowCount ||
                replayCatalog.PopulatedCellCount <= 0 || replayCatalog.SelectableEntries.Count <= 0 ||
                replayCatalog.SelectableEntries.Count > replayCatalog.PopulatedCellCount ||
                replayCatalog.PopulatedEntries.Count != replayCatalog.PopulatedCellCount ||
                replayCatalog.SelectableEntries.Any(entry => !entry.ResourceAvailable) ||
                replayCatalog.NavigableCategories.Count <= 0 ||
                firstAuthoredReplayId != 0x432E || firstAuthoredCategoryAsset != 0x3788 ||
                session.RegisteredSceneSafety.Enabled ||
                session.RegisteredSceneSafety.RegisteredSceneCount != distinctReplayIds ||
                replayCatalog.SelectableEntries.Any(entry => session.RegisteredSceneSafety.Protects(entry.SceneId)))
                failures.Add($"ROOM structural collection catalog/safety registration differs: " +
                             $"gallery={galleryCatalog.EligibleRowCount}/{galleryCatalog.Entries.Count}/" +
                             $"{galleryCatalog.SelectableEntries.Count}, replay={replayCatalog.PopulatedCellCount}/" +
                             $"{replayCatalog.SelectableEntries.Count}, categories={replayCatalog.NavigableCategories.Count}, " +
                             $"gallery_first=0x{firstAuthoredGalleryResource:X}/" +
                             $"{firstAuthoredGalleryCategory}/{firstAuthoredGalleryPage}/{firstAuthoredGallerySubindex}, " +
                             $"first=0x{firstAuthoredReplayId:X}, category_asset=0x{firstAuthoredCategoryAsset:X}, " +
                             $"distinct={distinctReplayIds}, registered={session.RegisteredSceneSafety.RegisteredSceneCount}, " +
                             $"enabled={session.RegisteredSceneSafety.Enabled}.");
            room.Vm.TryGetLocalInteger(0x110, out var hostSlot);
            room.Vm.TryGetLocalInteger(0x107, out var selection);
            if (room.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                room.VmTrace.ActiveScriptName != "ROOM.BIN" || room.VmTrace.ExternalScriptDepth != 0 ||
                room.VmTrace.ExternalScriptCallCount != 0 || room.Vm.RandomModuloCount != 1 ||
                room.Vm.AudioState.BgmPlayRequestCount != 1 || room.Vm.AudioState.BgmSoundId != 0x1D ||
                room.Vm.AudioState.BgmLoopMode != 1 ||
                room.Vm.LastRandomValue != item.Host || hostSlot != item.Host switch
                    { 0 => 0x3C, 1 => 0x3D, 2 => 0x3E, _ => 0x40 } ||
                selection != -1 || room.VmTrace.InputCallbackRegistrationCount != 11)
            {
                failures.Add($"ROOM overview bootstrap differs for tick {item.Tick}: " +
                             $"host={room.Vm.LastRandomValue}/slot=0x{hostSlot:X}, " +
                             $"stop={room.VmTrace.StopReason}@0x{room.VmTrace.StopByteOffset:X}[{room.VmTrace.StopLabel}], " +
                             $"active={room.VmTrace.ActiveScriptName}, selection={selection}, " +
                             $"callbacks={room.VmTrace.InputCallbackRegistrationCount}, " +
                             $"external={room.VmTrace.ExternalScriptCallCount}/{room.VmTrace.ExternalScriptDepth}.");
                continue;
            }
            var preview = Sys4RenderPreview.Compose(_vfs, room.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, room.Vm.SceneEntityState,
                room.Vm.FieldRenderState, null, room.Vm.TextState);
            var expectedEmptyMessageSurface = preview.MissingLayerCount == 1 &&
                preview.MissingLayers[0].StartsWith("l54000:t17:", StringComparison.Ordinal);
            if (preview.RenderedLayerCount != 7 || !expectedEmptyMessageSurface)
                failures.Add($"ROOM authored overview did not compose cleanly for branch {item.Host}: " +
                             $"rendered={preview.RenderedLayerCount}, missing={preview.MissingLayerCount} " +
                             $"[{string.Join("|", preview.MissingLayers)}].");
            if (!TryGetEushullyRoomMessageWindow(room, out var emptyWindow) ||
                emptyWindow.x != 96 || emptyWindow.y != 437 ||
                emptyWindow.width != 833 || emptyWindow.height != 108 ||
                HasVisibleEushullyRoomReaction(room))
                failures.Add($"ROOM bootstrap message surface/neutral visibility differs for branch {item.Host}: " +
                             $"rect={emptyWindow}, visible={HasVisibleEushullyRoomReaction(room)}.");
            sourceSets.Add(new HashSet<string>(preview.Sources));
            Destroy(preview.Texture);
            for (var layerId = 0x7DA; layerId <= 0x7DE; layerId++)
                if (!room.Vm.RenderState.TryGetLayer(layerId, out var layer) || (layer.NativeFlags & 1) == 0)
                    failures.Add($"ROOM authored button layer 0x{layerId:X} missing for branch {item.Host}.");
            if (item.Host == 0)
            {
                room.Vm.TryGetLocalInteger(0xB, out var menuX);
                room.Vm.TryGetLocalInteger(0x37, out var titleY);
                room.Vm.TryGetLocalInteger(0x5C, out var menuWidth);
                room.Vm.TryGetLocalInteger(0x5E, out var menuHeight);
                var hoverX = menuX + menuWidth / 2;
                var titleHoverY = titleY + menuHeight / 2;
                for (var menuIndex = 0; menuIndex < 5; menuIndex++)
                {
                    room.Vm.TryGetLocalInteger(unchecked((uint)(0x33 + menuIndex)), out var menuY);
                    room.Tick(new Sys4InputSnapshot(true, false, false, false,
                        hoverX, menuY + menuHeight / 2), 60);
                    room.Vm.TryGetLocalInteger(0x107, out var hovered);
                    if (hovered != menuIndex || room.VmTrace.ExternalScriptCallCount != menuIndex + 1 ||
                        (room.VmTrace.ActiveScriptName != "ROOM.BIN" &&
                         room.VmTrace.ActiveScriptName != "EUSHMES.BIN"))
                        failures.Add($"ROOM authored mouse-hover {menuIndex} differs: " +
                                     $"selected={hovered}, active={room.VmTrace.ActiveScriptName}, " +
                                     $"external={room.VmTrace.ExternalScriptCallCount}/{room.VmTrace.ExternalScriptDepth}, " +
                                     $"stop={room.VmTrace.StopReason}@0x{room.VmTrace.StopByteOffset:X}.");
                    if (!room.Vm.RenderState.TryGetLayer(0x7E4, out var highlight) ||
                        (highlight.NativeFlags & 1) == 0)
                        failures.Add($"ROOM mouse hover {menuIndex} did not create authored highlight layer 0x7E4.");

                    room.Vm.TryGetGlobalInteger(0xFD42D, out var reactionId);
                    var expectedReactionId = 0xB + item.Host * 10 + menuIndex;
                    if (reactionId != expectedReactionId ||
                        room.Vm.TextState.TextEmissionCount != (menuIndex + 1) * 2 ||
                        room.Vm.TextState.CurrentBlockTextRuns.Count == 0)
                        failures.Add($"ROOM hover {menuIndex} reaction state differs: " +
                                     $"id=0x{reactionId:X}/0x{expectedReactionId:X}, " +
                                     $"emissions={room.Vm.TextState.TextEmissionCount}, " +
                                     $"runs={room.Vm.TextState.CurrentBlockTextRuns.Count}.");
                    room.Vm.TryGetGlobalInteger(0x306D, out var roomSpeakerId);
                    var reactionModel = Sys4MessagePresentationModel.From(room.Vm.TextState,
                        room.Vm.MessageWindowAlpha,
                        Sys4SpeakerNameResolver.ResolveCurrentBlock(room.Vm.TextState,
                            roomSpeakerId, room.SpeakerNames), forceVisible: true);
                    if (!reactionModel.Visible || string.IsNullOrWhiteSpace(reactionModel.SpeakerName))
                        failures.Add($"ROOM hover {menuIndex} did not produce a visible named reaction model.");
                    if (!HasVisibleEushullyRoomReaction(room))
                        failures.Add($"ROOM hover {menuIndex} did not expose its authored completed reaction.");

                    // Retain game-owned visual evidence for reported hover mismatch without
                    // recording host portrait or message/voice content. Crop contains menu only.
                    if (menuIndex == 0 && ArgumentValue("--snapshot") is { } titleSnapshot)
                    {
                        var hoverPreview = Sys4RenderPreview.Compose(_vfs, room.Vm.RenderState,
                            LegacyRenderWidth, LegacyRenderHeight, room.Vm.SceneEntityState,
                            room.Vm.FieldRenderState, null, room.Vm.TextState);
                        const int cropWidth = 280;
                        const int cropHeight = 80;
                        var fullPixels = hoverPreview.Texture.GetPixels32();
                        var cropPixels = new Color32[cropWidth * cropHeight];
                        for (var row = 0; row < cropHeight; row++)
                            Array.Copy(fullPixels, (LegacyRenderHeight - cropHeight + row) * LegacyRenderWidth,
                                cropPixels, row * cropWidth, cropWidth);
                        WriteSnapshot(Path.Combine(Path.GetDirectoryName(titleSnapshot)!,
                            "room-gallery-hover-menu-only.png"), cropPixels, cropWidth, cropHeight);
                        Destroy(hoverPreview.Texture);
                    }
                }


                room.Tick(new Sys4InputSnapshot(true, false, false, false,
                    LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
                room.Vm.TryGetLocalInteger(0x107, out var neutralSelection);
                if (neutralSelection != -1 || HasVisibleEushullyRoomReaction(room) ||
                    room.Vm.TextState.TextEmissionCount != 10)
                    failures.Add("ROOM neutral mouse state did not hide the complete retained reaction: " +
                                 $"selection={neutralSelection}, visible={HasVisibleEushullyRoomReaction(room)}, " +
                                 $"emissions={room.Vm.TextState.TextEmissionCount}.");

                var titleHover = new Sys4InputSnapshot(true, false, false, false, hoverX, titleHoverY);
                room.Tick(new Sys4InputSnapshot(true, true, false, false,
                    hoverX, titleHoverY), 60);
                room.Tick(titleHover, 60);
                if (room.VmTrace.StopReason != Sys4VmStopReason.Completed ||
                    !room.Vm.EngineResetRequested || room.Vm.EngineResetRequestCount != 1 ||
                    room.VmTrace.ExternalScriptCallCount != 6)
                    failures.Add("ROOM authored Title release did not reset and complete cleanly: " +
                                 $"stop={room.VmTrace.StopReason}@0x{room.VmTrace.StopByteOffset:X}, " +
                                 $"reset={room.Vm.EngineResetRequested}/{room.Vm.EngineResetRequestCount}, " +
                                 $"external={room.VmTrace.ExternalScriptCallCount}.");
                session.ReturnToTitle();
                if (session.Screen != GameScreen.Title || session.EushullyRoom != null)
                    failures.Add("ROOM completion did not return managed session to Title.");
            }
        }
        if (sourceSets.Count == 4)
        {
            var commonSources = new HashSet<string>(sourceSets[0]);
            foreach (var sources in sourceSets.Skip(1))
                commonSources.IntersectWith(sources);
            var branchSources = sourceSets
                .Select(sources => sources.Where(source => !commonSources.Contains(source)).ToArray())
                .ToArray();
            if (branchSources.Any(sources => sources.Length != 1) ||
                branchSources.SelectMany(sources => sources).Distinct().Count() != 4)
                failures.Add("ROOM random branches did not compose four distinct opaque host sources.");
        }

        // Enter and leave both quarantined collection shells through authored ROOM input.
        // Composition is in memory only through the mandatory protected-layer predicate; the
        // proof never saves/views it, synchronizes audio, reads text, or selects an entry.
        foreach (var shell in new[]
                 {
                     (MenuIndex: 0, Script: "CGMODE.BIN"),
                     (MenuIndex: 1, Script: "HMODE.BIN")
                 })
        {
            var session = new GameSession(_vfs, 0u);
            var room = session.StartEushullyRoom();
            session.RegisteredSceneSafety.Enabled = true;
            var registeredBefore = session.RegisteredSceneSafety.RegisteredSceneCount;
            var storesBefore = room.Vm.CurrentDataStoreCount;
            room.Vm.TryGetGlobalInteger(RegisteredSceneSafetyPolicy.ActiveSceneGlobalIndex,
                out var activeSceneBefore);
            room.Vm.TryGetLocalInteger(0xB, out var menuX);
            room.Vm.TryGetLocalInteger(unchecked((uint)(0x33 + shell.MenuIndex)), out var menuY);
            room.Vm.TryGetLocalInteger(0x5C, out var menuWidth);
            room.Vm.TryGetLocalInteger(0x5E, out var menuHeight);
            var x = menuX + menuWidth / 2;
            var y = menuY + menuHeight / 2;
            var idle = new Sys4InputSnapshot(true, false, false, false, x, y);
            room.Tick(idle, 60);
            room.Tick(new Sys4InputSnapshot(true, true, false, false, x, y), 60);
            room.Tick(idle, 60);

            room.Vm.TryGetGlobalInteger(RegisteredSceneSafetyPolicy.ActiveSceneGlobalIndex,
                out var activeSceneAfterEntry);
            if (room.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                !string.Equals(room.VmTrace.ActiveScriptName, shell.Script, StringComparison.OrdinalIgnoreCase) ||
                room.VmTrace.ExternalScriptDepth != 1 ||
                !session.RegisteredSceneSafety.Enabled ||
                session.RegisteredSceneSafety.RegisteredSceneCount != registeredBefore ||
                room.Vm.CurrentDataStoreCount != storesBefore ||
                activeSceneAfterEntry != activeSceneBefore)
                failures.Add($"ROOM quarantined {shell.Script} entry differs: " +
                             $"stop={room.VmTrace.StopReason}@0x{room.VmTrace.StopByteOffset:X}[{room.VmTrace.StopLabel}], " +
                             $"active={room.VmTrace.ActiveScriptName}, depth={room.VmTrace.ExternalScriptDepth}, " +
                             $"guard={session.RegisteredSceneSafety.Enabled}/{registeredBefore}/" +
                             $"{session.RegisteredSceneSafety.RegisteredSceneCount}, stores={storesBefore}/" +
                             $"{room.Vm.CurrentDataStoreCount}, scene=0x{activeSceneBefore:X}/0x{activeSceneAfterEntry:X}, " +
                             $"commits={room.Vm.RenderQueueCommitCount}.");

            // Compose authentic shell chrome only through the mandatory quarantine predicate.
            // Keep the result in memory: no snapshot, text projection, audio synchronization, or selection.
            bool MustBlackenShellLayer(Sys4LayerRecord layer) =>
                CollectionShellPresentationPolicy.MustBlacken(shell.Script, layer);
            var shellLayers = room.Vm.RenderState.Layers
                .Concat(room.Vm.RenderState.RenderTargetSnapshots.SelectMany(snapshot => snapshot.Layers))
                .Concat(room.Vm.RenderState.CommittedBackbufferSnapshot?.Layers ??
                    Array.Empty<Sys4LayerRecord>())
                .ToArray();
            var protectedLayers = shellLayers.Where(MustBlackenShellLayer).ToArray();
            var protectedOnlyTextureIds = protectedLayers.Select(layer => layer.TextureId).ToHashSet();
            protectedOnlyTextureIds.ExceptWith(shellLayers
                .Where(layer => !MustBlackenShellLayer(layer))
                .Select(layer => layer.TextureId));
            var protectedOnlySourceIds = room.Vm.RenderState.Textures
                .Where(texture => protectedOnlyTextureIds.Contains(texture.Id) && texture.SourceId.HasValue)
                .Select(texture => texture.SourceId!.Value)
                .ToHashSet();
            var renderRevisionBefore = room.Vm.RenderState.Revision;
            var safeShell = Sys4RenderPreview.Compose(_vfs, room.Vm.RenderState,
                LegacyRenderWidth, LegacyRenderHeight, room.Vm.SceneEntityState,
                room.Vm.FieldRenderState, blackenLayer: MustBlackenShellLayer);
            room.Vm.TryGetGlobalInteger(RegisteredSceneSafetyPolicy.ActiveSceneGlobalIndex,
                out var activeSceneAfterCompose);
            var leakedSource = protectedOnlySourceIds.FirstOrDefault(sourceId => safeShell.Sources.Any(source =>
                source.StartsWith($"0x{sourceId:X}:", StringComparison.OrdinalIgnoreCase)));
            if (protectedLayers.Length == 0 || leakedSource != 0 ||
                room.Vm.RenderState.Revision != renderRevisionBefore ||
                room.Vm.CurrentDataStoreCount != storesBefore ||
                session.RegisteredSceneSafety.RegisteredSceneCount != registeredBefore ||
                activeSceneAfterCompose != activeSceneBefore)
                failures.Add($"ROOM quarantined {shell.Script} safe chrome proof differs: " +
                             $"protected={protectedLayers.Length}, exclusive_sources={protectedOnlySourceIds.Count}, " +
                             $"leak=0x{leakedSource:X}, revision={renderRevisionBefore}/" +
                             $"{room.Vm.RenderState.Revision}, stores={storesBefore}/" +
                             $"{room.Vm.CurrentDataStoreCount}, registered={registeredBefore}/" +
                             $"{session.RegisteredSceneSafety.RegisteredSceneCount}, scene=" +
                             $"0x{activeSceneBefore:X}/0x{activeSceneAfterCompose:X}.");
            Destroy(safeShell.Texture);

            var neutral = new Sys4InputSnapshot(true, false, false, false,
                LegacyRenderWidth - 1, LegacyRenderHeight - 1);
            room.Tick(new Sys4InputSnapshot(true, false, true, false,
                LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
            room.Tick(neutral, 60);
            if (room.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                !string.Equals(room.VmTrace.ActiveScriptName, "ROOM.BIN", StringComparison.OrdinalIgnoreCase) ||
                room.VmTrace.ExternalScriptDepth != 0 ||
                !session.RegisteredSceneSafety.Enabled ||
                session.RegisteredSceneSafety.RegisteredSceneCount != registeredBefore ||
                room.Vm.CurrentDataStoreCount != storesBefore)
                failures.Add($"ROOM quarantined {shell.Script} cancel/return differs: " +
                             $"stop={room.VmTrace.StopReason}@0x{room.VmTrace.StopByteOffset:X}, " +
                             $"active={room.VmTrace.ActiveScriptName}, depth={room.VmTrace.ExternalScriptDepth}, " +
                             $"guard={session.RegisteredSceneSafety.Enabled}/{registeredBefore}/" +
                             $"{session.RegisteredSceneSafety.RegisteredSceneCount}, stores={storesBefore}/" +
                             $"{room.Vm.CurrentDataStoreCount}, transition21={room.Vm.TransitionState.Opcode21Count}.");
        }

        // Appendix entry is classified only by control flow. Do not compose its
        // unknown layers, project message text, synchronize audio, or select content.
        var appendixSession = new GameSession(_vfs, 0u);
        var appendixRoom = appendixSession.StartEushullyRoom();
        if (!AppendixPresentationPolicy.TryCreateRoomBackground(
                appendixRoom.Vm.RenderState, out var appendixBackgroundState))
            failures.Add("ROOM authored Appendix background source/layer differs.");
        else
        {
            var safeBackground = Sys4RenderPreview.Compose(_vfs,
                appendixBackgroundState, LegacyRenderWidth, LegacyRenderHeight);
            if (appendixBackgroundState.Layers.Count != 1 ||
                appendixBackgroundState.TextDrawCommands.Count != 0 ||
                safeBackground.Sources.Count != 1 ||
                !safeBackground.Sources[0].StartsWith("0x4294:",
                    StringComparison.OrdinalIgnoreCase))
                failures.Add("ROOM Appendix background isolation differs: " +
                             $"layers={appendixBackgroundState.Layers.Count}, " +
                             $"text={appendixBackgroundState.TextDrawCommands.Count}, " +
                             $"sources={safeBackground.Sources.Count}.");
            Destroy(safeBackground.Texture);
        }
        appendixRoom.Vm.TryGetLocalInteger(0xB, out var appendixMenuX);
        appendixRoom.Vm.TryGetLocalInteger(0x36, out var appendixMenuY);
        appendixRoom.Vm.TryGetLocalInteger(0x5C, out var appendixMenuWidth);
        appendixRoom.Vm.TryGetLocalInteger(0x5E, out var appendixMenuHeight);
        var appendixX = appendixMenuX + appendixMenuWidth / 2;
        var appendixY = appendixMenuY + appendixMenuHeight / 2;
        var appendixIdle = new Sys4InputSnapshot(true, false, false, false,
            appendixX, appendixY);
        appendixRoom.Tick(appendixIdle, 60);
        appendixRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
            appendixX, appendixY), 60);
        appendixRoom.Tick(appendixIdle, 60);
        if (!string.Equals(appendixRoom.VmTrace.ActiveScriptName, "BUNKI.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            !AppendixPresentationPolicy.IsActive(appendixRoom.Vm) ||
            !appendixRoom.Vm.AudioState.SuppressVoicePresentationRequests ||
            appendixRoom.VmTrace.ExternalScriptDepth != 2 ||
            appendixRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting)
            failures.Add("ROOM Appendix entry control flow differs: " +
                         $"active={appendixRoom.VmTrace.ActiveScriptName}, " +
                         $"depth={appendixRoom.VmTrace.ExternalScriptDepth}, " +
                         $"stop={appendixRoom.VmTrace.StopReason}/" +
                         $"{appendixRoom.VmTrace.StopLabel}@0x{appendixRoom.VmTrace.StopByteOffset:X}.");
        appendixRoom.Vm.TryGetGlobalInteger(0x136F85, out var appendixChoiceCount);
        appendixRoom.Vm.TryGetLocalInteger(0x9, out var appendixChoiceSelection);
        var appendixChoiceValues = new List<int>();
        for (var choice = 0; choice < Math.Clamp(appendixChoiceCount, 0, 8); choice++)
        {
            appendixRoom.Vm.TryGetGlobalInteger(unchecked((uint)(0x136F87 + choice)),
                out var choiceValue);
            appendixChoiceValues.Add(choiceValue);
        }
        Debug.Log($"APPENDIX_CHOICE_METADATA count={appendixChoiceCount} " +
                  $"selected={appendixChoiceSelection} values={string.Join(",", appendixChoiceValues)}");
        var appendixAway = new Sys4InputSnapshot(true, false, false, false,
            LegacyRenderWidth - 1, LegacyRenderHeight - 1);
        var appendixMusicRequestsBeforeReturn = appendixRoom.Vm.AudioState.BgmPlayRequestCount;
        appendixRoom.Tick(new Sys4InputSnapshot(true, false, true, false,
            LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
        appendixRoom.Tick(appendixAway, 60);
        if (!string.Equals(appendixRoom.VmTrace.ActiveScriptName, "ROOM.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            AppendixPresentationPolicy.IsActive(appendixRoom.Vm) ||
            appendixRoom.Vm.AudioState.SuppressVoicePresentationRequests ||
            appendixRoom.VmTrace.ExternalScriptDepth != 0 ||
            appendixRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting)
            failures.Add("ROOM Appendix cancel control flow differs: " +
                         $"active={appendixRoom.VmTrace.ActiveScriptName}, " +
                         $"depth={appendixRoom.VmTrace.ExternalScriptDepth}, " +
                         $"stop={appendixRoom.VmTrace.StopReason}/" +
                         $"{appendixRoom.VmTrace.StopLabel}@0x{appendixRoom.VmTrace.StopByteOffset:X}.");
        if (appendixRoom.Vm.AudioState.BgmSoundId != 0x1D ||
            appendixRoom.Vm.AudioState.BgmPlayRequestCount !=
            appendixMusicRequestsBeforeReturn + 1)
            failures.Add("ROOM Appendix return music differs: " +
                         $"track=0x{appendixRoom.Vm.AudioState.BgmSoundId:X}, " +
                         $"requests={appendixMusicRequestsBeforeReturn}/" +
                         $"{appendixRoom.Vm.AudioState.BgmPlayRequestCount}.");

        // Exercise each non-cancel authored Appendix choice with opaque IDs only.
        for (var choiceIndex = 0; choiceIndex < 2; choiceIndex++)
        {
            var choiceSession = new GameSession(_vfs, 0u);
            var choiceRoom = choiceSession.StartEushullyRoom();
            choiceRoom.Vm.GlobalIntegerWriteProbeIndex = 0x136F86;
            choiceRoom.Vm.TryGetLocalInteger(0xB, out var choiceMenuX);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)0x36), out var choiceMenuY);
            choiceRoom.Vm.TryGetLocalInteger(0x5C, out var choiceMenuWidth);
            choiceRoom.Vm.TryGetLocalInteger(0x5E, out var choiceMenuHeight);
            var choiceX = choiceMenuX + choiceMenuWidth / 2;
            var choiceY = choiceMenuY + choiceMenuHeight / 2;
            var choiceIdle = new Sys4InputSnapshot(true, false, false, false,
                choiceX, choiceY);
            choiceRoom.Tick(choiceIdle, 60);
            choiceRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                choiceX, choiceY), 60);
            choiceRoom.Tick(choiceIdle, 60);
            var storesBeforeChoice = choiceRoom.Vm.CurrentDataStoreCount;
            choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                choiceX, choiceY, 1u << 2, 1u << 2), 1);
            choiceRoom.Tick(choiceIdle, 60);
            choiceRoom.Vm.TryGetLocalInteger(0x9, out var selectedChoice);
            choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                choiceX, choiceY, 1u << 4, 1u << 4), 1);
            choiceRoom.Tick(choiceIdle, 60);
            if (selectedChoice != 0 ||
                !choiceRoom.Vm.GlobalIntegerWriteProbeValues.SequenceEqual(new[] { -1, 1, -1 }))
                failures.Add("Appendix first keyboard choice did not write authored result 1.");
            choiceRoom.Vm.TryGetLocalInteger(0, out var choicePanelX);
            choiceRoom.Vm.TryGetLocalInteger(1, out var choicePanelY);
            choiceRoom.Vm.TryGetLocalInteger(0xD, out var choiceLeftInset);
            choiceRoom.Vm.TryGetLocalInteger(0xE, out var choiceRightInset);
            choiceRoom.Vm.TryGetLocalInteger(0xF, out var choiceBottomInset);
            choiceRoom.Vm.TryGetLocalInteger(0x10, out var choiceTopInset);
            choiceRoom.Vm.TryGetLocalInteger(0x39, out var choiceRectLeft);
            choiceRoom.Vm.TryGetLocalInteger(0x3A, out var choiceRectRight);
            choiceRoom.Vm.TryGetLocalInteger(0x3B, out var choiceRectTop);
            choiceRoom.Vm.TryGetLocalInteger(0x3C, out var choiceRectBottom);
            choiceRoom.Vm.TryGetLocalInteger(0x11, out var choiceOffsetX);
            choiceRoom.Vm.TryGetLocalInteger(0x25, out var choiceOffsetY);
            var choiceRowX = choicePanelX + choiceOffsetX +
                             (choiceRectLeft - choiceRightInset + choiceRectRight - choiceLeftInset) / 2;
            var choiceRowY = choicePanelY + choiceOffsetY +
                             (choiceRectTop - choiceTopInset + choiceRectBottom - choiceBottomInset) / 2;
            var choiceRowIdle = new Sys4InputSnapshot(true, false, false, false,
                choiceRowX, choiceRowY);
            var choiceCallsBefore = choiceRoom.Vm.ExternalScriptCallCount;
            var choiceReturnsBefore = choiceRoom.Vm.ExternalScriptReturnCount;
            choiceRoom.Tick(choiceRowIdle, 60);
            choiceRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                choiceRowX, choiceRowY), 60);
            choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                choiceRowX + 1, choiceRowY), 60);
            if (!string.Equals(choiceRoom.VmTrace.ActiveScriptName, "BUNKI.BIN",
                    StringComparison.OrdinalIgnoreCase) ||
                choiceRoom.Vm.ExternalScriptCallCount != choiceCallsBefore + 3 ||
                choiceRoom.Vm.ExternalScriptReturnCount != choiceReturnsBefore + 3 ||
                choiceRoom.Vm.CurrentDataStoreCount != storesBeforeChoice ||
                !choiceRoom.Vm.GlobalIntegerWriteProbeValues.SequenceEqual(new[] { -1, 1, -1, 1, -1 }) ||
                !AppendixPresentationPolicy.IsActive(choiceRoom.Vm) ||
                !choiceRoom.Vm.AudioState.SuppressVoicePresentationRequests)
                failures.Add($"Appendix first choice did not reach protected second choice: branch={choiceIndex}.");

            // Select both non-cancel values across separate protected runs.
            for (var step = 0; step <= choiceIndex; step++)
            {
                choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    choiceRowX, choiceRowY, 1u << 2, 1u << 2), 1);
                choiceRoom.Tick(choiceRowIdle, 60);
            }
            choiceRoom.Vm.TryGetLocalInteger(0x9, out var secondSelection);
            choiceRoom.Vm.TryGetLocalInteger(0, out var secondPanelX);
            choiceRoom.Vm.TryGetLocalInteger(1, out var secondPanelY);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x39 + choiceIndex * 4)), out var secondRectLeft);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x3A + choiceIndex * 4)), out var secondRectRight);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x3B + choiceIndex * 4)), out var secondRectTop);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x3C + choiceIndex * 4)), out var secondRectBottom);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x11 + choiceIndex)), out var secondOffsetX);
            choiceRoom.Vm.TryGetLocalInteger(unchecked((uint)(0x25 + choiceIndex)), out var secondOffsetY);
            var secondRowX = secondPanelX + secondOffsetX +
                             (secondRectLeft - choiceRightInset + secondRectRight - choiceLeftInset) / 2;
            var secondRowY = secondPanelY + secondOffsetY +
                             (secondRectTop - choiceTopInset + secondRectBottom - choiceBottomInset) / 2;
            var secondIdle = new Sys4InputSnapshot(true, false, false, false, secondRowX, secondRowY);
            choiceRoom.Tick(secondIdle, 60);
            choiceRoom.Tick(new Sys4InputSnapshot(true, true, false, false, secondRowX, secondRowY), 60);
            choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                secondRowX + 1, secondRowY), 60);
            choiceRoom.Vm.TryGetGlobalInteger(0x136F86, out var secondResult);
            Debug.Log($"APPENDIX_FINAL_BRANCH requested={choiceIndex} selected={secondSelection} " +
                      $"result={secondResult} active={choiceRoom.VmTrace.ActiveScriptName} " +
                      $"depth={choiceRoom.VmTrace.ExternalScriptDepth} " +
                      $"calls={choiceRoom.Vm.ExternalScriptCallCount} " +
                      $"returns={choiceRoom.Vm.ExternalScriptReturnCount} " +
                      $"writes={string.Join(",", choiceRoom.Vm.GlobalIntegerWriteProbeValues)} " +
                      $"protected={AppendixPresentationPolicy.IsActive(choiceRoom.Vm)} " +
                      $"voice_suppressed={choiceRoom.Vm.AudioState.SuppressVoicePresentationRequests}");
            var expectedChoiceWrites = new[] { -1, 1, -1, 1, -1, choiceIndex + 1, -1 };
            if (secondSelection != choiceIndex ||
                !choiceRoom.Vm.GlobalIntegerWriteProbeValues.SequenceEqual(expectedChoiceWrites) ||
                !string.Equals(choiceRoom.VmTrace.ActiveScriptName, "BUNKI.BIN",
                    StringComparison.OrdinalIgnoreCase) ||
                choiceRoom.VmTrace.ExternalScriptDepth != 2 ||
                !AppendixPresentationPolicy.IsActive(choiceRoom.Vm) ||
                !choiceRoom.Vm.AudioState.SuppressVoicePresentationRequests)
                failures.Add($"Appendix authored result {choiceIndex + 1} did not return to protected choice loop.");
            var choiceMusicRequestsBeforeReturn = choiceRoom.Vm.AudioState.BgmPlayRequestCount;
            if (choiceIndex == 0)
            {
                var cancelSelections = new List<int>();
                for (var step = 0; step < 4; step++)
                {
                    choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                        secondRowX + 1, secondRowY, 1u << 2, 1u << 2), 1);
                    choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                        secondRowX + 1, secondRowY), 60);
                    choiceRoom.Vm.TryGetLocalInteger(0x9, out var cancelSelection);
                    cancelSelections.Add(cancelSelection);
                }
                choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    secondRowX + 1, secondRowY, 1u << 4, 1u << 4), 1);
                choiceRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    secondRowX + 1, secondRowY), 60);
                Debug.Log($"APPENDIX_NESTED_CANCEL selections={string.Join(",", cancelSelections)} " +
                          $"writes={string.Join(",", choiceRoom.Vm.GlobalIntegerWriteProbeValues)} " +
                          $"active={choiceRoom.VmTrace.ActiveScriptName} " +
                          $"depth={choiceRoom.VmTrace.ExternalScriptDepth}");
                choiceRoom.Vm.TryGetGlobalInteger(0x136F86, out var cancelResult);
                if (!cancelSelections.SequenceEqual(new[] { 0, 1, 2, 2 }) ||
                    !choiceRoom.Vm.GlobalIntegerWriteProbeValues.SequenceEqual(
                        new[] { -1, 1, -1, 1, -1, 1, -1, 0 }) ||
                    cancelResult != 0)
                    failures.Add("Appendix nested Cancel row or result differs.");
            }
            else
            {
                choiceRoom.Tick(new Sys4InputSnapshot(true, false, true, false,
                    LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
                choiceRoom.Tick(appendixAway, 60);
            }
            if (!string.Equals(choiceRoom.VmTrace.ActiveScriptName, "ROOM.BIN",
                    StringComparison.OrdinalIgnoreCase) ||
                choiceRoom.VmTrace.ExternalScriptDepth != 0 ||
                AppendixPresentationPolicy.IsActive(choiceRoom.Vm) ||
                choiceRoom.Vm.AudioState.SuppressVoicePresentationRequests ||
                choiceRoom.Vm.AudioState.BgmSoundId != 0x1D ||
                choiceRoom.Vm.AudioState.BgmPlayRequestCount != choiceMusicRequestsBeforeReturn + 1)
                failures.Add($"Appendix result {choiceIndex + 1} RMB return differs.");
        }

        // Cancel from the first BUNKI surface exits HOSOKU directly.
        var topCancelSession = new GameSession(_vfs, 0u);
        var topCancelRoom = topCancelSession.StartEushullyRoom();
        topCancelRoom.Vm.GlobalIntegerWriteProbeIndex = 0x136F86;
        topCancelRoom.Vm.TryGetLocalInteger(0xB, out var topCancelMenuX);
        topCancelRoom.Vm.TryGetLocalInteger(0x36, out var topCancelMenuY);
        topCancelRoom.Vm.TryGetLocalInteger(0x5C, out var topCancelMenuWidth);
        topCancelRoom.Vm.TryGetLocalInteger(0x5E, out var topCancelMenuHeight);
        var topCancelX = topCancelMenuX + topCancelMenuWidth / 2;
        var topCancelY = topCancelMenuY + topCancelMenuHeight / 2;
        var topCancelIdle = new Sys4InputSnapshot(true, false, false, false, topCancelX, topCancelY);
        topCancelRoom.Tick(topCancelIdle, 60);
        topCancelRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
            topCancelX, topCancelY), 60);
        topCancelRoom.Tick(topCancelIdle, 60);
        var topCancelSelections = new List<int>();
        for (var step = 0; step < 4; step++)
        {
            topCancelRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                topCancelX, topCancelY, 1u << 2, 1u << 2), 1);
            topCancelRoom.Tick(topCancelIdle, 60);
            topCancelRoom.Vm.TryGetLocalInteger(0x9, out var selection);
            topCancelSelections.Add(selection);
        }
        var topCancelMusicBefore = topCancelRoom.Vm.AudioState.BgmPlayRequestCount;
        topCancelRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
            topCancelX, topCancelY, 1u << 4, 1u << 4), 1);
        topCancelRoom.Tick(topCancelIdle, 60);
        topCancelRoom.Vm.TryGetGlobalInteger(0x136F86, out var topCancelResult);
        Debug.Log($"APPENDIX_TOP_CANCEL selections={string.Join(",", topCancelSelections)} " +
                  $"writes={string.Join(",", topCancelRoom.Vm.GlobalIntegerWriteProbeValues)} " +
                  $"active={topCancelRoom.VmTrace.ActiveScriptName} " +
                  $"depth={topCancelRoom.VmTrace.ExternalScriptDepth}");
        if (!topCancelSelections.SequenceEqual(new[] { 0, 1, 2, 2 }) ||
            !topCancelRoom.Vm.GlobalIntegerWriteProbeValues.SequenceEqual(new[] { -1, 0 }) ||
            topCancelResult != 0 ||
            !string.Equals(topCancelRoom.VmTrace.ActiveScriptName, "ROOM.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            topCancelRoom.VmTrace.ExternalScriptDepth != 0 ||
            AppendixPresentationPolicy.IsActive(topCancelRoom.Vm) ||
            topCancelRoom.Vm.AudioState.SuppressVoicePresentationRequests ||
            topCancelRoom.Vm.AudioState.BgmSoundId != 0x1D ||
            topCancelRoom.Vm.AudioState.BgmPlayRequestCount != topCancelMusicBefore + 1)
            failures.Add("Appendix top-level Cancel did not return to ROOM with its music.");

        // MMODE is content-safe: prove authored entry, compact catalog, hover,
        // playback request, and Cancel return without synchronizing an audio backend.
        var musicSession = new GameSession(_vfs, 0u);
        var musicRoom = musicSession.StartEushullyRoom();
        musicRoom.Vm.TryGetLocalInteger(0xB, out var musicMenuX);
        musicRoom.Vm.TryGetLocalInteger(0x35, out var musicMenuY);
        musicRoom.Vm.TryGetLocalInteger(0x5C, out var musicMenuWidth);
        musicRoom.Vm.TryGetLocalInteger(0x5E, out var musicMenuHeight);
        var musicMenuCenterX = musicMenuX + musicMenuWidth / 2;
        var musicMenuCenterY = musicMenuY + musicMenuHeight / 2;
        var musicMenuIdle = new Sys4InputSnapshot(true, false, false, false,
            musicMenuCenterX, musicMenuCenterY);
        musicRoom.Tick(musicMenuIdle, 60);
        musicRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
            musicMenuCenterX, musicMenuCenterY), 60);
        musicRoom.Tick(musicMenuIdle, 60);

        bool MusicResourceExists(int resourceId)
        {
            try
            {
                _vfs.ResolveNumeric(resourceId);
                return true;
            }
            catch (Exception exception) when (exception is IOException or ArgumentException)
            {
                return false;
            }
        }

        if (!string.Equals(musicRoom.VmTrace.ActiveScriptName, "MMODE.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            musicRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
            musicRoom.VmTrace.ExternalScriptDepth != 1)
        {
            failures.Add("ROOM BGM entry differs: " +
                         $"active={musicRoom.VmTrace.ActiveScriptName}, " +
                         $"depth={musicRoom.VmTrace.ExternalScriptDepth}, " +
                         $"stop={musicRoom.VmTrace.StopReason}/" +
                         $"{musicRoom.VmTrace.StopLabel}@0x{musicRoom.VmTrace.StopByteOffset:X}.");
        }
        else
        {
            var musicCatalog = BgmRoomCatalog.Read(musicRoom.Vm, MusicResourceExists);
            if (musicCatalog.SourceEntries.Count != BgmRoomCatalog.SourceEntryCount ||
                musicCatalog.SelectableTrackIds.Count == 0 ||
                musicCatalog.SelectableTrackIds.Count > BgmRoomCatalog.SourceEntryCount)
                failures.Add("MMODE authored/compact catalog counts differ: " +
                             $"source={musicCatalog.SourceEntries.Count}, " +
                             $"selectable={musicCatalog.SelectableTrackIds.Count}.");

            if (!musicRoom.Vm.RenderState.TryGetLayer(0x7D0, out var firstMusicLayer))
            {
                failures.Add("MMODE did not render authored first track layer 0x7D0.");
            }
            else
            {
                var firstMusicX = firstMusicLayer.OffsetX + firstMusicLayer.Width / 2;
                var firstMusicY = firstMusicLayer.OffsetY + firstMusicLayer.Height / 2;
                var firstMusicIdle = new Sys4InputSnapshot(true, false, false, false,
                    firstMusicX, firstMusicY);
                musicRoom.Tick(firstMusicIdle, 60);
                musicRoom.Vm.TryGetLocalInteger(0x144, out var selectedMusicIndex);
                if (selectedMusicIndex != 0 || !musicRoom.Vm.RenderState.TryGetLayer(0x802, out _))
                    failures.Add("MMODE first-track hover/highlight differs: " +
                                 $"selection={selectedMusicIndex}, " +
                                 $"highlight={musicRoom.Vm.RenderState.TryGetLayer(0x802, out _)}.");

                void PulseMusicAction(int action)
                {
                    var mask = 1u << action;
                    musicRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                        firstMusicX, firstMusicY, mask, mask), 1);
                    musicRoom.Tick(firstMusicIdle, 1);
                }

                // MMODE uses thirteen rows per page. Up/Down stop at page and
                // catalog boundaries; Right/Left move exactly one page.
                PulseMusicAction(0);
                musicRoom.Vm.TryGetLocalInteger(0x144, out var firstBoundarySelection);
                if (firstBoundarySelection != 0)
                    failures.Add($"MMODE Up escaped first-row boundary: {firstBoundarySelection}.");

                var lastMusicIndex = musicCatalog.SelectableTrackIds.Count - 1;
                var lastMusicPageBase = lastMusicIndex / 13 * 13;
                var expectedMusicSelection = 0;
                while (expectedMusicSelection < lastMusicPageBase)
                {
                    expectedMusicSelection += 13;
                    PulseMusicAction(1);
                    musicRoom.Vm.TryGetLocalInteger(0x144, out selectedMusicIndex);
                    if (selectedMusicIndex != expectedMusicSelection)
                    {
                        failures.Add("MMODE next-page navigation differs: " +
                                     $"expected={expectedMusicSelection}, actual={selectedMusicIndex}.");
                        break;
                    }
                }
                PulseMusicAction(1);
                musicRoom.Vm.TryGetLocalInteger(0x144, out var finalPageBoundarySelection);
                if (finalPageBoundarySelection != lastMusicPageBase)
                    failures.Add("MMODE Right escaped final-page boundary: " +
                                 $"expected={lastMusicPageBase}, actual={finalPageBoundarySelection}.");

                while (expectedMusicSelection < lastMusicIndex)
                {
                    expectedMusicSelection++;
                    PulseMusicAction(2);
                    musicRoom.Vm.TryGetLocalInteger(0x144, out selectedMusicIndex);
                    if (selectedMusicIndex != expectedMusicSelection)
                    {
                        failures.Add("MMODE final-page Down navigation differs: " +
                                     $"expected={expectedMusicSelection}, actual={selectedMusicIndex}.");
                        break;
                    }
                }
                PulseMusicAction(2);
                musicRoom.Vm.TryGetLocalInteger(0x144, out var lastBoundarySelection);
                if (lastBoundarySelection != lastMusicIndex)
                    failures.Add("MMODE Down escaped final-track boundary: " +
                                 $"expected={lastMusicIndex}, actual={lastBoundarySelection}.");

                // Leave and re-enter first row so MMODE's hit table observes a
                // real hover change and restores selection zero.
                musicRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
                musicRoom.Tick(firstMusicIdle, 60);
                var musicRequestsBeforeConfirm = musicRoom.Vm.AudioState.BgmPlayRequestCount;
                musicRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                    firstMusicX, firstMusicY), 60);
                musicRoom.Tick(firstMusicIdle, 60);
                var expectedTrack = musicCatalog.SelectableTrackIds.Count == 0
                    ? 0
                    : musicCatalog.SelectableTrackIds[0];
                if (expectedTrack == 0 || musicRoom.Vm.AudioState.BgmSoundId != expectedTrack ||
                    musicRoom.Vm.AudioState.BgmPlayRequestCount != musicRequestsBeforeConfirm + 1)
                    failures.Add("MMODE first-track Confirm playback differs: " +
                                 $"expected=0x{expectedTrack:X}, " +
                                 $"actual=0x{musicRoom.Vm.AudioState.BgmSoundId:X}, " +
                                 $"requests={musicRequestsBeforeConfirm}/" +
                                 $"{musicRoom.Vm.AudioState.BgmPlayRequestCount}.");

                musicRoom.Vm.TryGetLocalInteger(0x14F, out var playingMusicIndex);
                var hasFirstPlayingMarker = musicRoom.Vm.RenderState.TryGetLayer(0x834,
                    out var firstPlayingMarker);
                if (playingMusicIndex != 0 || !hasFirstPlayingMarker ||
                    firstPlayingMarker.OffsetX != 0x37 || firstPlayingMarker.OffsetY != 0x2A)
                    failures.Add("MMODE first-track playing marker differs: " +
                                 $"index={playingMusicIndex}, marker={hasFirstPlayingMarker}, " +
                                 $"position={firstPlayingMarker.OffsetX},{firstPlayingMarker.OffsetY}.");

                var repeatedRequestsBefore = musicRoom.Vm.AudioState.BgmPlayRequestCount;
                musicRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                    firstMusicX, firstMusicY), 60);
                musicRoom.Tick(firstMusicIdle, 60);
                if (musicRoom.Vm.AudioState.BgmSoundId != expectedTrack ||
                    musicRoom.Vm.AudioState.BgmPlayRequestCount != repeatedRequestsBefore + 1)
                    failures.Add("MMODE repeated Confirm did not issue a fresh authored BGM request: " +
                                 $"track=0x{musicRoom.Vm.AudioState.BgmSoundId:X}, " +
                                 $"requests={repeatedRequestsBefore}/" +
                                 $"{musicRoom.Vm.AudioState.BgmPlayRequestCount}.");

                if (musicCatalog.SelectableTrackIds.Count > 1 &&
                    musicRoom.Vm.RenderState.TryGetLayer(0x7D1, out var secondMusicLayer))
                {
                    var secondMusicX = secondMusicLayer.OffsetX + secondMusicLayer.Width / 2;
                    var secondMusicY = secondMusicLayer.OffsetY + secondMusicLayer.Height / 2;
                    var secondMusicIdle = new Sys4InputSnapshot(true, false, false, false,
                        secondMusicX, secondMusicY);
                    musicRoom.Tick(secondMusicIdle, 60);
                    var secondRequestsBefore = musicRoom.Vm.AudioState.BgmPlayRequestCount;
                    musicRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                        secondMusicX, secondMusicY), 60);
                    musicRoom.Tick(secondMusicIdle, 60);
                    var expectedSecondTrack = musicCatalog.SelectableTrackIds[1];
                    musicRoom.Vm.TryGetLocalInteger(0x14F, out playingMusicIndex);
                    if (playingMusicIndex != 1 ||
                        musicRoom.Vm.AudioState.BgmSoundId != expectedSecondTrack ||
                        musicRoom.Vm.AudioState.BgmPlayRequestCount != secondRequestsBefore + 1 ||
                        !musicRoom.Vm.RenderState.TryGetLayer(0x834, out var secondPlayingMarker) ||
                        secondPlayingMarker.OffsetX != 0x37 || secondPlayingMarker.OffsetY != 0x4B)
                        failures.Add("MMODE second-track playback/marker differs: " +
                                     $"index={playingMusicIndex}, expected=0x{expectedSecondTrack:X}, " +
                                     $"actual=0x{musicRoom.Vm.AudioState.BgmSoundId:X}, " +
                                     $"requests={secondRequestsBefore}/" +
                                     $"{musicRoom.Vm.AudioState.BgmPlayRequestCount}.");
                }
            }

            var musicRequestsBeforeReturn = musicRoom.Vm.AudioState.BgmPlayRequestCount;
            var musicNeutral = new Sys4InputSnapshot(true, false, false, false,
                LegacyRenderWidth - 1, LegacyRenderHeight - 1);
            musicRoom.Tick(new Sys4InputSnapshot(true, false, true, false,
                LegacyRenderWidth - 1, LegacyRenderHeight - 1), 60);
            musicRoom.Tick(musicNeutral, 60);
            if (!string.Equals(musicRoom.VmTrace.ActiveScriptName, "ROOM.BIN",
                    StringComparison.OrdinalIgnoreCase) ||
                musicRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                musicRoom.VmTrace.ExternalScriptDepth != 0)
                failures.Add("MMODE Cancel did not return to ROOM: " +
                             $"active={musicRoom.VmTrace.ActiveScriptName}, " +
                             $"depth={musicRoom.VmTrace.ExternalScriptDepth}, " +
                             $"stop={musicRoom.VmTrace.StopReason}/" +
                             $"{musicRoom.VmTrace.StopLabel}@0x{musicRoom.VmTrace.StopByteOffset:X}.");
            if (musicRoom.Vm.AudioState.BgmSoundId != 0x1D ||
                musicRoom.Vm.AudioState.BgmPlayRequestCount != musicRequestsBeforeReturn + 1)
                failures.Add("MMODE Cancel did not restore authored ROOM BGM: " +
                             $"track=0x{musicRoom.Vm.AudioState.BgmSoundId:X}, " +
                             $"requests={musicRequestsBeforeReturn}/" +
                             $"{musicRoom.Vm.AudioState.BgmPlayRequestCount}.");
        }

        // Isolated authentic Gallery confirmation. Full-display ownership is
        // already proven as layer 0x15F90; never compose without mandatory
        // blackening, never save/view the result, and never synchronize audio.
        var gallerySession = new GameSession(_vfs, 0u);
        var galleryRoom = gallerySession.StartEushullyRoom();
        gallerySession.RegisteredSceneSafety.Enabled = true;
        var galleryStoresBefore = galleryRoom.Vm.CurrentDataStoreCount;
        var galleryRegistryBefore = gallerySession.RegisteredSceneSafety.RegisteredSceneCount;
        galleryRoom.Vm.TryGetLocalInteger(0xB, out var galleryMenuX);
        galleryRoom.Vm.TryGetLocalInteger(0x33, out var galleryMenuY);
        galleryRoom.Vm.TryGetLocalInteger(0x5C, out var galleryMenuWidth);
        galleryRoom.Vm.TryGetLocalInteger(0x5E, out var galleryMenuHeight);
        var galleryX = galleryMenuX + galleryMenuWidth / 2;
        var galleryY = galleryMenuY + galleryMenuHeight / 2;
        var galleryIdle = new Sys4InputSnapshot(true, false, false, false, galleryX, galleryY);
        galleryRoom.Tick(galleryIdle, 60);
        galleryRoom.Tick(new Sys4InputSnapshot(true, true, false, false, galleryX, galleryY), 60);
        galleryRoom.Tick(galleryIdle, 60);
        if (!string.Equals(galleryRoom.VmTrace.ActiveScriptName, "CGMODE.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            !galleryRoom.Vm.RenderState.TryGetLayer(CollectionShellPresentationPolicy.EntryLayerBase,
                out var firstGalleryLayer))
        {
            failures.Add("ROOM guarded Gallery proof did not expose authored first cell: " +
                         $"active={galleryRoom.VmTrace.ActiveScriptName}, " +
                         $"stop={galleryRoom.VmTrace.StopReason}/" +
                         $"{galleryRoom.VmTrace.StopLabel}@0x{galleryRoom.VmTrace.StopByteOffset:X}.");
        }
        else
        {
            var firstGalleryX = firstGalleryLayer.OffsetX + firstGalleryLayer.Width / 2;
            var firstGalleryY = firstGalleryLayer.OffsetY + firstGalleryLayer.Height / 2;
            var firstGalleryIdle = new Sys4InputSnapshot(true, false, false, false,
                firstGalleryX, firstGalleryY);
            galleryRoom.Tick(firstGalleryIdle, 60);

            // CGMODE owns navigation state. Exercise only opaque indices and
            // authored chrome; protected entry pixels remain untouched.
            galleryRoom.Vm.TryGetLocalInteger(0x270, out var galleryHoverIndex);
            if (galleryHoverIndex != 0 ||
                !galleryRoom.Vm.RenderState.TryGetLayer(0x9C4, out _))
                failures.Add("ROOM guarded Gallery hover did not select/highlight authored cell zero: " +
                             $"selection={galleryHoverIndex}, highlight=" +
                             $"{galleryRoom.Vm.RenderState.TryGetLayer(0x9C4, out _)}.");

            void PulseGalleryAction(int action)
            {
                var mask = 1u << action;
                galleryRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    firstGalleryX, firstGalleryY, mask, mask), 1);
                galleryRoom.Tick(firstGalleryIdle, 60);
            }

            galleryRoom.Vm.TryGetLocalInteger(0x27F, out var initialGalleryPage);
            galleryRoom.Vm.TryGetLocalInteger(0x281, out var galleryPageCount);
            if (galleryPageCount > 1)
            {
                // From column zero, authored Left wraps to the prior page and
                // column three; authored Right then restores the original page.
                PulseGalleryAction(3);
                galleryRoom.Vm.TryGetLocalInteger(0x27F, out var previousGalleryPage);
                galleryRoom.Vm.TryGetLocalInteger(0x270, out var previousGallerySelection);
                var expectedPreviousPage = (initialGalleryPage + galleryPageCount - 1) % galleryPageCount;
                if (previousGalleryPage != expectedPreviousPage || previousGallerySelection != 3)
                    failures.Add("ROOM guarded Gallery previous-page wrap differs: " +
                                 $"page={initialGalleryPage}->{previousGalleryPage}, " +
                                 $"selection={previousGallerySelection}, " +
                                 $"count={galleryPageCount}.");
                PulseGalleryAction(1);
                galleryRoom.Vm.TryGetLocalInteger(0x27F, out var restoredGalleryPage);
                if (restoredGalleryPage != initialGalleryPage)
                    failures.Add("ROOM guarded Gallery next-page wrap did not restore page: " +
                                 $"page={previousGalleryPage}->{restoredGalleryPage}, " +
                                 $"count={galleryPageCount}.");
            }

            galleryRoom.Vm.TryGetLocalInteger(0x30FDB, out var initialGalleryCategory);
            galleryRoom.Vm.TryGetLocalInteger(0x30FDA, out var galleryCategoryCount);
            if (galleryCategoryCount > 1)
            {
                galleryRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    firstGalleryX, firstGalleryY, wheelDelta: 1), 60);
                galleryRoom.Tick(firstGalleryIdle, 60);
                galleryRoom.Vm.TryGetLocalInteger(0x30FDB, out var previousGalleryCategory);
                var expectedPreviousCategory =
                    (initialGalleryCategory + galleryCategoryCount - 1) % galleryCategoryCount;
                if (previousGalleryCategory != expectedPreviousCategory)
                    failures.Add("ROOM guarded Gallery previous-category wrap differs: " +
                                 $"category={initialGalleryCategory}->{previousGalleryCategory}, " +
                                 $"count={galleryCategoryCount}.");
                galleryRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                    firstGalleryX, firstGalleryY, wheelDelta: -1), 60);
                galleryRoom.Tick(firstGalleryIdle, 60);
                galleryRoom.Vm.TryGetLocalInteger(0x30FDB, out var restoredGalleryCategory);
                if (restoredGalleryCategory != initialGalleryCategory)
                    failures.Add("ROOM guarded Gallery next-category wrap did not restore category: " +
                                 $"category={initialGalleryCategory}->{restoredGalleryCategory}, " +
                                 $"count={galleryCategoryCount}.");
            }

            // Reacquire authored cell after page/category rebuild before confirm.
            galleryRoom.Vm.RenderState.TryGetLayer(CollectionShellPresentationPolicy.EntryLayerBase,
                out firstGalleryLayer);
            firstGalleryX = firstGalleryLayer.OffsetX + firstGalleryLayer.Width / 2;
            firstGalleryY = firstGalleryLayer.OffsetY + firstGalleryLayer.Height / 2;
            firstGalleryIdle = new Sys4InputSnapshot(true, false, false, false,
                firstGalleryX, firstGalleryY);
            galleryRoom.Tick(firstGalleryIdle, 60);
            galleryRoom.Tick(new Sys4InputSnapshot(true, true, false, false,
                firstGalleryX, firstGalleryY), 60);
            galleryRoom.Tick(firstGalleryIdle, 60);
            if (!galleryRoom.Vm.RenderState.TryGetLayer(
                    CollectionShellPresentationPolicy.GalleryFullDisplayLayer, out var fullDisplayLayer))
            {
                failures.Add("ROOM guarded Gallery confirmation did not create authored full-display layer: " +
                             $"active={galleryRoom.VmTrace.ActiveScriptName}, " +
                             $"stop={galleryRoom.VmTrace.StopReason}/" +
                             $"{galleryRoom.VmTrace.StopLabel}@0x{galleryRoom.VmTrace.StopByteOffset:X}.");
            }
            else
            {
                bool MustBlackenGalleryLayer(Sys4LayerRecord layer) =>
                    CollectionShellPresentationPolicy.MustBlacken("CGMODE.BIN", layer);
                var galleryLayers = galleryRoom.Vm.RenderState.Layers
                    .Concat(galleryRoom.Vm.RenderState.RenderTargetSnapshots
                        .SelectMany(snapshot => snapshot.Layers))
                    .Concat(galleryRoom.Vm.RenderState.CommittedBackbufferSnapshot?.Layers ??
                        Array.Empty<Sys4LayerRecord>())
                    .ToArray();
                var fullTextureId = fullDisplayLayer.TextureId;
                var fullTextureSourceIds = galleryRoom.Vm.RenderState.Textures
                    .Where(texture => texture.Id == fullTextureId && texture.SourceId.HasValue)
                    .Select(texture => texture.SourceId!.Value)
                    .ToHashSet();
                var safeFullDisplay = Sys4RenderPreview.Compose(_vfs, galleryRoom.Vm.RenderState,
                    LegacyRenderWidth, LegacyRenderHeight, galleryRoom.Vm.SceneEntityState,
                    galleryRoom.Vm.FieldRenderState, blackenLayer: MustBlackenGalleryLayer);
                var leakedFullSource = fullTextureSourceIds.FirstOrDefault(sourceId =>
                    safeFullDisplay.Sources.Any(source =>
                        source.StartsWith($"0x{sourceId:X}:", StringComparison.OrdinalIgnoreCase)));
                var pixels = safeFullDisplay.Texture.GetPixels32();
                var left = Math.Clamp(fullDisplayLayer.OffsetX, 0, LegacyRenderWidth);
                var top = Math.Clamp(fullDisplayLayer.OffsetY, 0, LegacyRenderHeight);
                var right = Math.Clamp(fullDisplayLayer.OffsetX + fullDisplayLayer.Width,
                    0, LegacyRenderWidth);
                var bottom = Math.Clamp(fullDisplayLayer.OffsetY + fullDisplayLayer.Height,
                    0, LegacyRenderHeight);
                var fullDisplayIsBlack = right > left && bottom > top;
                for (var y = top; y < bottom && fullDisplayIsBlack; y++)
                for (var x = left; x < right; x++)
                {
                    var pixel = pixels[(LegacyRenderHeight - 1 - y) * LegacyRenderWidth + x];
                    if (pixel.r != 0 || pixel.g != 0 || pixel.b != 0 || pixel.a != 255)
                    {
                        fullDisplayIsBlack = false;
                        break;
                    }
                }
                if (!MustBlackenGalleryLayer(fullDisplayLayer) || leakedFullSource != 0 ||
                    !fullDisplayIsBlack || galleryRoom.Vm.CurrentDataStoreCount != galleryStoresBefore ||
                    gallerySession.RegisteredSceneSafety.RegisteredSceneCount != galleryRegistryBefore)
                    failures.Add("ROOM guarded Gallery full-display boundary leaked or mutated state: " +
                                 $"layer=0x{fullDisplayLayer.LayerId:X}, rect=" +
                                 $"{fullDisplayLayer.OffsetX},{fullDisplayLayer.OffsetY}," +
                                 $"{fullDisplayLayer.Width},{fullDisplayLayer.Height}, " +
                                 $"sources={fullTextureSourceIds.Count}/0x{leakedFullSource:X}, " +
                                 $"black={fullDisplayIsBlack}, stores={galleryStoresBefore}/" +
                                 $"{galleryRoom.Vm.CurrentDataStoreCount}, registry=" +
                                 $"{galleryRegistryBefore}/" +
                                 $"{gallerySession.RegisteredSceneSafety.RegisteredSceneCount}.");
                Destroy(safeFullDisplay.Texture);

                // Full-display arrows pan by four authored pixels and clamp to
                // image/surface bounds. Prove forward/back symmetry using only
                // local translation and dimension metadata.
                galleryRoom.Vm.TryGetLocalInteger(0x285, out var fullXBefore);
                galleryRoom.Vm.TryGetLocalInteger(0x264, out var fullWidth);
                PulseGalleryAction(3);
                galleryRoom.Vm.TryGetLocalInteger(0x285, out var fullXAfterRight);
                var expectedRight = Math.Min(fullXBefore + 4, 0);
                if (fullXAfterRight != expectedRight)
                    failures.Add("ROOM guarded Gallery full-display right pan differs: " +
                                 $"x={fullXBefore}->{fullXAfterRight}, expected={expectedRight}.");
                PulseGalleryAction(1);
                galleryRoom.Vm.TryGetLocalInteger(0x285, out var fullXAfterLeft);
                var expectedLeft = Math.Max(fullXAfterRight - 4,
                    Math.Min(0, LegacyRenderWidth - fullWidth));
                if (fullXAfterLeft != expectedLeft)
                    failures.Add("ROOM guarded Gallery full-display left pan differs: " +
                                 $"x={fullXAfterRight}->{fullXAfterLeft}, expected={expectedLeft}, " +
                                 $"width={fullWidth}.");

                galleryRoom.Vm.TryGetLocalInteger(0x286, out var fullYBefore);
                galleryRoom.Vm.TryGetLocalInteger(0x265, out var fullHeight);
                PulseGalleryAction(0);
                galleryRoom.Vm.TryGetLocalInteger(0x286, out var fullYAfterUp);
                var expectedUp = Math.Min(fullYBefore + 4, 0);
                if (fullYAfterUp != expectedUp)
                    failures.Add("ROOM guarded Gallery full-display up pan differs: " +
                                 $"y={fullYBefore}->{fullYAfterUp}, expected={expectedUp}.");
                PulseGalleryAction(2);
                galleryRoom.Vm.TryGetLocalInteger(0x286, out var fullYAfterDown);
                var expectedDown = Math.Max(fullYAfterUp - 4,
                    Math.Min(0, LegacyRenderHeight - fullHeight));
                if (fullYAfterDown != expectedDown)
                    failures.Add("ROOM guarded Gallery full-display down pan differs: " +
                                 $"y={fullYAfterUp}->{fullYAfterDown}, expected={expectedDown}, " +
                                 $"height={fullHeight}.");

                bool CurrentGalleryFullDisplayIsBlack()
                {
                    if (!galleryRoom.Vm.RenderState.TryGetLayer(
                            CollectionShellPresentationPolicy.GalleryFullDisplayLayer, out var layer))
                        return false;
                    var protectedSourceIds = galleryRoom.Vm.RenderState.Textures
                        .Where(texture => texture.Id == layer.TextureId && texture.SourceId.HasValue)
                        .Select(texture => texture.SourceId!.Value)
                        .ToHashSet();
                    var composition = Sys4RenderPreview.Compose(_vfs, galleryRoom.Vm.RenderState,
                        LegacyRenderWidth, LegacyRenderHeight, galleryRoom.Vm.SceneEntityState,
                        galleryRoom.Vm.FieldRenderState, blackenLayer: MustBlackenGalleryLayer);
                    var sourceLeaked = protectedSourceIds.Any(sourceId => composition.Sources.Any(source =>
                        source.StartsWith($"0x{sourceId:X}:", StringComparison.OrdinalIgnoreCase)));
                    var compositionPixels = composition.Texture.GetPixels32();
                    var layerLeft = Math.Clamp(layer.OffsetX, 0, LegacyRenderWidth);
                    var layerTop = Math.Clamp(layer.OffsetY, 0, LegacyRenderHeight);
                    var layerRight = Math.Clamp(layer.OffsetX + layer.Width, 0, LegacyRenderWidth);
                    var layerBottom = Math.Clamp(layer.OffsetY + layer.Height, 0, LegacyRenderHeight);
                    var black = layerRight > layerLeft && layerBottom > layerTop;
                    for (var y = layerTop; y < layerBottom && black; y++)
                    for (var x = layerLeft; x < layerRight; x++)
                    {
                        var pixel = compositionPixels[(LegacyRenderHeight - 1 - y) * LegacyRenderWidth + x];
                        if (pixel.r != 0 || pixel.g != 0 || pixel.b != 0 || pixel.a != 255)
                        {
                            black = false;
                            break;
                        }
                    }
                    Destroy(composition.Texture);
                    return MustBlackenGalleryLayer(layer) && !sourceLeaked && black;
                }

                // Confirm advances to the next selectable Gallery row in catalog
                // order. Unavailable resources are skipped by opcode 0x19D.
                galleryRoom.Vm.TryGetLocalInteger(0x283, out var initialGalleryRow);
                var selectableGalleryRows = galleryRoom.GalleryCatalog.SelectableEntries
                    .OrderBy(entry => entry.Row).ToArray();
                var initialSelectableIndex = Array.FindIndex(selectableGalleryRows,
                    entry => entry.Row == initialGalleryRow);
                PulseGalleryAction(4);
                galleryRoom.Vm.TryGetLocalInteger(0x283, out var nextGalleryRow);
                galleryRoom.Vm.TryGetGlobalInteger(0xFD41B, out var nextGalleryResource);
                var expectedNextGallery = initialSelectableIndex >= 0 &&
                                          initialSelectableIndex + 1 < selectableGalleryRows.Length
                    ? selectableGalleryRows[initialSelectableIndex + 1]
                    : default;
                var transitionedBlack = CurrentGalleryFullDisplayIsBlack();
                if (initialSelectableIndex < 0 || expectedNextGallery.Row == 0 ||
                    nextGalleryRow != expectedNextGallery.Row ||
                    nextGalleryResource != expectedNextGallery.ResourceId || !transitionedBlack)
                    failures.Add("ROOM guarded Gallery next-entry continuation differs: " +
                                 $"catalog={initialSelectableIndex}/{selectableGalleryRows.Length}, " +
                                 $"row={initialGalleryRow}->{nextGalleryRow}/" +
                                 $"{expectedNextGallery.Row}, resource=0x{nextGalleryResource:X}/" +
                                 $"0x{expectedNextGallery.ResourceId:X}, black={transitionedBlack}.");

                // First right-button lifecycle closes only full display.
                galleryRoom.Tick(new Sys4InputSnapshot(true, false, true, false,
                    firstGalleryX, firstGalleryY), 60);
                galleryRoom.Tick(firstGalleryIdle, 60);
                if (!string.Equals(galleryRoom.VmTrace.ActiveScriptName, "CGMODE.BIN",
                        StringComparison.OrdinalIgnoreCase) ||
                    galleryRoom.VmTrace.ExternalScriptDepth != 1 ||
                    galleryRoom.Vm.RenderState.TryGetLayer(
                        CollectionShellPresentationPolicy.GalleryFullDisplayLayer, out _))
                    failures.Add("ROOM guarded Gallery full-display cancel did not restore Gallery shell: " +
                                 $"active={galleryRoom.VmTrace.ActiveScriptName}, " +
                                 $"depth={galleryRoom.VmTrace.ExternalScriptDepth}, " +
                                 $"stop={galleryRoom.VmTrace.StopReason}/" +
                                 $"{galleryRoom.VmTrace.StopLabel}@0x{galleryRoom.VmTrace.StopByteOffset:X}.");
            }
        }

        // Isolated authentic Replay confirm. This local session is never presented or retained.
        // Safety is enabled before HMODE entry; first entry comes from HMODE's own navigation table.
        var protectedSession = new GameSession(_vfs, 0u);
        var protectedRoom = protectedSession.StartEushullyRoom();
        protectedSession.RegisteredSceneSafety.Enabled = true;
        var directChoiceOwners = new List<int>();
        var directChoiceCalls = 0;
        var replayModeChoiceGuards = 0;
        foreach (var replayEntry in protectedRoom.ReplayCatalog.SelectableEntries)
        {
            var replayDocument = Sys4ScriptParser.Parse(
                _vfs.ResolveNumeric(replayEntry.SceneId).ReadAllBytes());
            var ownsChoice = false;
            for (var instructionIndex = 0;
                 instructionIndex < replayDocument.Instructions.Count;
                 instructionIndex++)
            {
                var instruction = replayDocument.Instructions[instructionIndex];
                if (instruction.Opcode != 0x3 || instruction.Arguments.Count != 1 ||
                    instruction.Arguments[0].Type != 0 || instruction.Arguments[0].RawValue != 0x35)
                    continue;
                ownsChoice = true;
                directChoiceCalls++;
                var firstCandidate = Math.Max(0, instructionIndex - 32);
                if (replayDocument.Instructions.Skip(firstCandidate)
                    .Take(instructionIndex - firstCandidate)
                    .Any(candidate => candidate.Opcode == 0xA0 && candidate.Arguments.Count == 3 &&
                                      candidate.Arguments[0].Type == 3 &&
                                      candidate.Arguments[0].RawValue == 0xFD41D &&
                                      candidate.Arguments[1].Type == 0 &&
                                      candidate.Arguments[1].RawValue == uint.MaxValue &&
                                      candidate.Arguments[2].Type == 0 &&
                                      candidate.Arguments[2].RawValue > instruction.WordOffset))
                    replayModeChoiceGuards++;
            }
            if (ownsChoice)
                directChoiceOwners.Add(replayEntry.SceneId);
        }
        _replayStructuralChoiceOwners = $"owners:{directChoiceOwners.Count};calls:{directChoiceCalls};" +
                                        $"replay_guards:{replayModeChoiceGuards}";
        if (directChoiceCalls == 0 || replayModeChoiceGuards != directChoiceCalls)
            failures.Add("Replay structural choice guard inventory differs: " +
                         _replayStructuralChoiceOwners + ".");
        var expectedSceneId = protectedRoom.ReplayCatalog.SelectableEntries.First().SceneId;
        protectedRoom.Vm.TryGetLocalInteger(0xB, out var replayMenuX);
        protectedRoom.Vm.TryGetLocalInteger(0x34, out var replayMenuY);
        protectedRoom.Vm.TryGetLocalInteger(0x5C, out var replayMenuWidth);
        protectedRoom.Vm.TryGetLocalInteger(0x5E, out var replayMenuHeight);
        var replayX = replayMenuX + replayMenuWidth / 2;
        var replayY = replayMenuY + replayMenuHeight / 2;
        var replayIdle = new Sys4InputSnapshot(true, false, false, false, replayX, replayY);
        protectedRoom.Tick(replayIdle, 60);
        protectedRoom.Tick(new Sys4InputSnapshot(true, true, false, false, replayX, replayY), 60);
        protectedRoom.Tick(replayIdle, 60);

        if (!protectedRoom.Vm.RenderState.TryGetLayer(CollectionShellPresentationPolicy.EntryLayerBase,
                out var firstReplayLayer))
        {
            failures.Add("ROOM guarded Replay proof has no authored first-entry layer.");
            return;
        }
        var firstReplayX = firstReplayLayer.OffsetX + firstReplayLayer.Width / 2;
        var firstReplayY = firstReplayLayer.OffsetY + firstReplayLayer.Height / 2;
        var firstReplayIdle = new Sys4InputSnapshot(true, false, false, false,
            firstReplayX, firstReplayY);
        protectedRoom.Tick(firstReplayIdle, 60);
        protectedRoom.Vm.TryGetLocalInteger(0x143, out var replaySelection);
        var emissionsBeforeEntry = protectedRoom.Vm.TextState.TextEmissionCount;
        protectedRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
            firstReplayX, firstReplayY, 0, 1u << 4), 60);

        var hasActiveScene = protectedSession.RegisteredSceneSafety.TryResolveSceneId(protectedRoom.Vm,
            out var protectedSceneId);
        if (replaySelection != 0 || !hasActiveScene || protectedSceneId != expectedSceneId ||
            !protectedSession.RegisteredSceneSafety.Protects(protectedRoom.Vm) ||
            string.Equals(protectedRoom.VmTrace.ActiveScriptName, "HMODE.BIN",
                StringComparison.OrdinalIgnoreCase) ||
            protectedRoom.VmTrace.ExternalScriptDepth < 2 ||
            protectedRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
            protectedRoom.VmTrace.StopLabel != $"external-call-yield:{expectedSceneId:X}" ||
            protectedRoom.Vm.ExternalCallYieldCount != 1 ||
            protectedRoom.Vm.LastExternalCallYieldScriptId != expectedSceneId ||
            protectedRoom.Vm.TextState.TextEmissionCount != emissionsBeforeEntry)
        {
            failures.Add("ROOM guarded Replay confirmation did not reach first registered scene wait: " +
                         $"selection={replaySelection}, scene=0x{protectedSceneId:X}/0x{expectedSceneId:X}, " +
                         $"protected={protectedSession.RegisteredSceneSafety.Protects(protectedRoom.Vm)}, " +
                         $"active={protectedRoom.VmTrace.ActiveScriptName}, depth=" +
                         $"{protectedRoom.VmTrace.ExternalScriptDepth}, stop={protectedRoom.VmTrace.StopReason}@" +
                         $"0x{protectedRoom.VmTrace.StopByteOffset:X}.");
        }
        else
        {
            var storesAtWait = protectedRoom.Vm.CurrentDataStoreCount;
            var registryAtWait = protectedSession.RegisteredSceneSafety.RegisteredSceneCount;
            var revisionAtWait = protectedRoom.Vm.RenderState.Revision;
            var protectedFrame = Sys4RenderPreview.Compose(_vfs, protectedRoom.Vm.RenderState,
                4, 4, blacken: protectedSession.RegisteredSceneSafety.ShouldBlackenCg(protectedRoom.Vm));
            var expectedOpaqueText = protectedSession.RegisteredSceneSafety.FilterMessage(protectedSceneId,
                0, 0, "forbidden-text");
            if (protectedFrame.Sources.Count != 0 || protectedFrame.RenderedLayerCount != 0 ||
                protectedFrame.Texture.GetPixels32().Any(pixel =>
                    pixel.r != 0 || pixel.g != 0 || pixel.b != 0 || pixel.a != 255) ||
                expectedOpaqueText != $"ID {unchecked((uint)protectedSceneId):X8}:00000000:00000000" ||
                !protectedSession.RegisteredSceneSafety.ShouldMuteVoice(protectedRoom.Vm) ||
                protectedRoom.Vm.CurrentDataStoreCount != storesAtWait ||
                protectedSession.RegisteredSceneSafety.RegisteredSceneCount != registryAtWait ||
                protectedRoom.Vm.RenderState.Revision != revisionAtWait)
                failures.Add("ROOM guarded Replay presentation boundary leaked or mutated state: " +
                             $"sources={protectedFrame.Sources.Count}, rendered=" +
                             $"{protectedFrame.RenderedLayerCount}, opaque={expectedOpaqueText}, mute=" +
                             $"{protectedSession.RegisteredSceneSafety.ShouldMuteVoice(protectedRoom.Vm)}, " +
                             $"stores={storesAtWait}/{protectedRoom.Vm.CurrentDataStoreCount}, registry=" +
                             $"{registryAtWait}/{protectedSession.RegisteredSceneSafety.RegisteredSceneCount}, " +
                             $"revision={revisionAtWait}/{protectedRoom.Vm.RenderState.Revision}.");
            Destroy(protectedFrame.Texture);

            // Resume only after the protected boundary has been proven. No frame
            // or audio is sampled while the registered child executes.
            protectedRoom.Tick(firstReplayIdle, 60);
            var retainedProtectedScene = protectedSession.RegisteredSceneSafety.TryResolveSceneId(
                protectedRoom.Vm, out var retainedSceneId) && retainedSceneId == expectedSceneId &&
                protectedSession.RegisteredSceneSafety.Protects(protectedRoom.Vm);
            var retainedModel = Sys4MessagePresentationModel.From(protectedRoom.Vm.TextState,
                protectedRoom.Vm.MessageWindowAlpha, "forbidden-speaker", forceVisible: true,
                safetyPolicy: protectedSession.RegisteredSceneSafety, sceneId: retainedSceneId);
            if (!retainedProtectedScene || protectedRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                !protectedRoom.Vm.TextState.MessageAcknowledgementPending || !retainedModel.Visible ||
                retainedModel.SpeakerName != "" ||
                !retainedModel.Text.StartsWith($"ID {unchecked((uint)expectedSceneId):X8}:",
                    StringComparison.Ordinal))
                failures.Add("ROOM guarded Replay child did not retain an opaque interactive message wait.");
            else
            {
                var acknowledgementsBefore = protectedRoom.Vm.TextState.MessageAcknowledgementCount;
                var pendingBefore = protectedRoom.Vm.TextState.MessageAcknowledgementPendingCount;
                var opaqueIdBefore = retainedModel.Text;
                var protectedMouseRelease = RouteEushullyRoomInput(
                    new Sys4InputSnapshot(true, false, false, false,
                        firstReplayX, firstReplayY),
                    protectedMessagePending: true, physicalLeftRelease: true);
                protectedRoom.Tick(protectedMouseRelease, 60);
                var advancedScene = protectedSession.RegisteredSceneSafety.TryResolveSceneId(
                    protectedRoom.Vm, out var advancedSceneId) && advancedSceneId == expectedSceneId;
                var advancedModel = Sys4MessagePresentationModel.From(protectedRoom.Vm.TextState,
                    protectedRoom.Vm.MessageWindowAlpha, "forbidden-speaker", forceVisible: true,
                    safetyPolicy: protectedSession.RegisteredSceneSafety, sceneId: advancedSceneId);
                if (!advancedScene ||
                    protectedRoom.Vm.TextState.MessageAcknowledgementCount != acknowledgementsBefore + 1 ||
                    protectedRoom.Vm.TextState.MessageAcknowledgementPendingCount != pendingBefore + 1 ||
                    !protectedRoom.Vm.TextState.MessageAcknowledgementPending ||
                    protectedRoom.VmTrace.StopReason != Sys4VmStopReason.Waiting ||
                    !advancedModel.Visible || advancedModel.SpeakerName != "" ||
                    advancedModel.Text == opaqueIdBefore ||
                    !advancedModel.Text.StartsWith($"ID {unchecked((uint)expectedSceneId):X8}:",
                        StringComparison.Ordinal))
                    failures.Add("ROOM guarded Replay confirm did not advance exactly one opaque message: " +
                                 $"acks={acknowledgementsBefore}/{protectedRoom.Vm.TextState.MessageAcknowledgementCount}, " +
                                 $"pending={pendingBefore}/{protectedRoom.Vm.TextState.MessageAcknowledgementPendingCount}, " +
                                 $"active={protectedRoom.VmTrace.ActiveScriptName}, " +
                                 $"stop={protectedRoom.VmTrace.StopReason}@0x{protectedRoom.VmTrace.StopByteOffset:X}.");
                else
                {
                    // Continue by opaque control state only. Never enumerate the
                    // protected text runs: this locates the first authored choice
                    // owner without presenting collection content.
                    var returnedToReplay = false;
                    for (var guardedStep = 0; guardedStep < 512; guardedStep++)
                    {
                        if (string.Equals(protectedRoom.VmTrace.ActiveScriptName, "HMODE.BIN",
                                StringComparison.OrdinalIgnoreCase) &&
                            protectedRoom.VmTrace.ExternalScriptDepth == 1)
                        {
                            returnedToReplay = true;
                            break;
                        }
                        if (protectedRoom.VmTrace.StopReason is not
                            (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))
                            break;
                        var triggered = protectedRoom.Vm.TextState.MessageAcknowledgementPending
                            ? 1u << 4
                            : 0u;
                        protectedRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                            firstReplayX, firstReplayY, 0, triggered), 60);
                    }
                    if (!returnedToReplay)
                        failures.Add("ROOM guarded Replay did not complete its protected route within opaque bound: " +
                                     $"active={protectedRoom.VmTrace.ActiveScriptName}, " +
                                     $"stop={protectedRoom.VmTrace.StopReason}/" +
                                     $"{protectedRoom.VmTrace.StopLabel}@0x{protectedRoom.VmTrace.StopByteOffset:X}, " +
                                     $"acks={protectedRoom.Vm.TextState.MessageAcknowledgementCount}.");
                    else
                    {
                        // HMODE polls the native right-button down/release lifecycle
                        // for cancel. Let its ordinary loop settle, then require
                        // the same authored return to ROOM proven for shell exit.
                        protectedRoom.Tick(firstReplayIdle, 60);
                        protectedRoom.Tick(new Sys4InputSnapshot(true, false, false, false,
                            firstReplayX, firstReplayY), 60);
                        protectedRoom.Tick(new Sys4InputSnapshot(true, false, true, false,
                            firstReplayX, firstReplayY), 60);
                        protectedRoom.Tick(firstReplayIdle, 60);
                        if (!string.Equals(protectedRoom.VmTrace.ActiveScriptName, "ROOM.BIN",
                                StringComparison.OrdinalIgnoreCase) ||
                            protectedRoom.VmTrace.ExternalScriptDepth != 0 ||
                            protectedSession.RegisteredSceneSafety.Protects(protectedRoom.Vm))
                            failures.Add("ROOM guarded Replay Cancel did not restore the authored room shell: " +
                                         $"active={protectedRoom.VmTrace.ActiveScriptName}, " +
                                         $"depth={protectedRoom.VmTrace.ExternalScriptDepth}, " +
                                         $"stop={protectedRoom.VmTrace.StopReason}/" +
                                         $"{protectedRoom.VmTrace.StopLabel}@0x{protectedRoom.VmTrace.StopByteOffset:X}.");
                    }
                }
            }
        }
    }

    private int WriteDeterministicSnapshot(string path)
    {
        if (_background == null || _sprites == null)
            return 0;

        const int width = (int)ReferenceWidth;
        const int height = (int)ReferenceHeight;
        var output = CreateTitlePixels(width, height);
        return WriteSnapshot(path, output, width, height);
    }

    private Color32[] CreateTitlePixels(int width, int height)
    {
        var output = new Color32[width * height];
        if (_background == null || _sprites == null)
            return output;
        Rect OutputRect(Rect referenceRect) => new(
            referenceRect.x * width / ReferenceWidth,
            referenceRect.y * height / ReferenceHeight,
            referenceRect.width * width / ReferenceWidth,
            referenceRect.height * height / ReferenceHeight);
        Blit(_background, _background.GetPixels32(), new SpriteRegion(0, 0, _background.width, _background.height),
            new Rect(0, 0, width, height), output, width, height, false);
        Blit(_sprites, _sprites.GetPixels32(), Logo, OutputRect(TitleRect(0x22C, 0x10, 0x1B5, 0x10A)),
            output, width, height, true);
        foreach (var button in Buttons)
            Blit(_sprites, _sprites.GetPixels32(), button.Normal, OutputRect(TitleRect(button.Destination)),
                output, width, height, true);
        return output;
    }

    private static int WriteSnapshot(string path, Color32[] output, int width, int height)
    {
        var nonBlack = output.Count(pixel => pixel.r != 0 || pixel.g != 0 || pixel.b != 0);
        var snapshot = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
        snapshot.SetPixels32(output);
        snapshot.Apply(false, false);
        File.WriteAllBytes(path, snapshot.EncodeToPNG());
        Destroy(snapshot);
        return nonBlack;
    }

    private int WriteDiagnosticSnapshot(string path, PrologueReadyInfo? info)
    {
        const int width = (int)ReferenceWidth;
        const int height = (int)ReferenceHeight;
        var output = CreateTitlePixels(width, height);
        FillRect(output, width, height, new RectInt(180, 92, 920, 536), new Color32(6, 14, 23, 245));
        FillRect(output, width, height, new RectInt(210, 122, 860, 74), new Color32(20, 75, 78, 255));
        FillRect(output, width, height, new RectInt(245, 230, 790, 235), new Color32(18, 32, 48, 255));
        FillRect(output, width, height, new RectInt(490, 535, 300, 62), new Color32(55, 135, 128, 255));
        var trace = info?.VmTrace;
        DrawBitmapText(output, width, height, 274, 144, "STARTUP SCRIPT INSPECTED", 4, new Color32(140, 255, 238, 255));
        DrawBitmapText(output, width, height, 300, 245,
            $"PHASE: {(trace == null ? "UNAVAILABLE" : FormatActiveScript(trace))}", 3, Color.white);
        DrawBitmapText(output, width, height, 300, 290,
            $"DECODED: {trace?.DecodedInstructionCount ?? 0}  FRAMES: {trace?.FrameCount ?? 0}", 3, Color.white);
        DrawBitmapText(output, width, height, 300, 335,
            $"EXECUTED SAFELY: {trace?.ExecutedInstructionCount ?? 0}", 3, Color.white);
        var stopText = trace?.StopReason switch
        {
            Sys4VmStopReason.Waiting => "STOP: COOPERATIVE WAIT",
            Sys4VmStopReason.Completed => "STOP: SCRIPT COMPLETED",
            _ => "STOP: UNSUPPORTED OPCODE"
        };
        var locationPrefix = trace?.StopReason switch
        {
            Sys4VmStopReason.Waiting => "WAIT",
            Sys4VmStopReason.Completed => "EXIT",
            _ => "NEXT"
        };
        DrawBitmapText(output, width, height, 300, 380, stopText, 3, new Color32(255, 210, 110, 255));
        DrawBitmapText(output, width, height, 300, 425,
            $"{locationPrefix}: OPCODE 0X{trace?.StopOpcode ?? 0:X} AT 0X{trace?.StopByteOffset ?? 0:X}", 3,
            new Color32(255, 210, 110, 255));
        DrawBitmapText(output, width, height, 300, 470,
            $"ACTION: {FormatActionMask(info?.LastDeliveredActionMask ?? 0)}", 3,
            new Color32(140, 255, 238, 255));
        DrawBitmapText(output, width, height, 300, 505,
            $"RESTORES: {trace?.CurrentDataRestoreCount ?? 0} JUMPS: {trace?.JumpCount ?? 0} JCC: {trace?.ConditionalBranchCount ?? 0}",
            3, new Color32(140, 255, 238, 255));
        DrawBitmapText(output, width, height, 543, 556, "BACK TO TITLE", 3, Color.white);
        return WriteSnapshot(path, output, width, height);
    }

    private static string FormatActionMask(uint mask) => mask switch
    {
        0 => "NONE",
        1u << 0 => "UP (0X1)",
        1u << 1 => "RIGHT (0X2)",
        1u << 2 => "DOWN (0X4)",
        1u << 3 => "LEFT (0X8)",
        1u << 4 => "CONFIRM (0X10)",
        1u << 5 => "SPACE ACTION (0X20)",
        1u << 6 => "BACKSPACE ACTION (0X40)",
        _ => $"MASK 0X{mask:X}"
    };

    private static string FormatActiveScript(Sys4VmTrace trace) => trace.ActiveScriptId.HasValue
        ? $"{trace.ActiveScriptName} (0x{trace.ActiveScriptId.Value:X})"
        : trace.ActiveScriptName == "root" ? "GAMESTART.BIN" : trace.ActiveScriptName;

    private static void FillRect(Color32[] pixels, int width, int height, RectInt rect, Color32 color)
    {
        for (var topY = Mathf.Max(0, rect.y); topY < Mathf.Min(height, rect.yMax); topY++)
        {
            var outputY = height - topY - 1;
            for (var x = Mathf.Max(0, rect.x); x < Mathf.Min(width, rect.xMax); x++)
            {
                var index = outputY * width + x;
                var destination = pixels[index];
                var alpha = color.a;
                var inverse = 255 - alpha;
                pixels[index] = new Color32(
                    (byte)((color.r * alpha + destination.r * inverse) / 255),
                    (byte)((color.g * alpha + destination.g * inverse) / 255),
                    (byte)((color.b * alpha + destination.b * inverse) / 255), 255);
            }
        }
    }

    private static void DrawBitmapText(Color32[] pixels, int width, int height, int x, int topY, string text,
        int scale, Color32 color)
    {
        var cursor = x;
        foreach (var character in text.ToUpperInvariant())
        {
            var rows = Glyph(character);
            for (var row = 0; row < 7; row++)
            for (var column = 0; column < 5; column++)
            {
                if ((rows[row] & (1 << (4 - column))) == 0)
                    continue;
                for (var dy = 0; dy < scale; dy++)
                for (var dx = 0; dx < scale; dx++)
                {
                    var px = cursor + column * scale + dx;
                    var py = topY + row * scale + dy;
                    if (px >= 0 && px < width && py >= 0 && py < height)
                        pixels[(height - py - 1) * width + px] = color;
                }
            }
            cursor += 6 * scale;
        }
    }

    private static byte[] Glyph(char character) => character switch
    {
        'A' => new byte[] { 14, 17, 17, 31, 17, 17, 17 },
        'B' => new byte[] { 30, 17, 17, 30, 17, 17, 30 },
        'C' => new byte[] { 14, 17, 16, 16, 16, 17, 14 },
        'D' => new byte[] { 30, 17, 17, 17, 17, 17, 30 },
        'E' => new byte[] { 31, 16, 16, 30, 16, 16, 31 },
        'F' => new byte[] { 31, 16, 16, 30, 16, 16, 16 },
        'G' => new byte[] { 14, 17, 16, 23, 17, 17, 14 },
        'H' => new byte[] { 17, 17, 17, 31, 17, 17, 17 },
        'I' => new byte[] { 14, 4, 4, 4, 4, 4, 14 },
        'J' => new byte[] { 1, 1, 1, 1, 17, 17, 14 },
        'K' => new byte[] { 17, 18, 20, 24, 20, 18, 17 },
        'L' => new byte[] { 16, 16, 16, 16, 16, 16, 31 },
        'M' => new byte[] { 17, 27, 21, 21, 17, 17, 17 },
        'N' => new byte[] { 17, 25, 21, 19, 17, 17, 17 },
        'O' => new byte[] { 14, 17, 17, 17, 17, 17, 14 },
        'P' => new byte[] { 30, 17, 17, 30, 16, 16, 16 },
        'Q' => new byte[] { 14, 17, 17, 17, 21, 18, 13 },
        'R' => new byte[] { 30, 17, 17, 30, 20, 18, 17 },
        'S' => new byte[] { 15, 16, 16, 14, 1, 1, 30 },
        'T' => new byte[] { 31, 4, 4, 4, 4, 4, 4 },
        'U' => new byte[] { 17, 17, 17, 17, 17, 17, 14 },
        'V' => new byte[] { 17, 17, 17, 17, 17, 10, 4 },
        'W' => new byte[] { 17, 17, 17, 21, 21, 21, 10 },
        'X' => new byte[] { 17, 17, 10, 4, 10, 17, 17 },
        'Y' => new byte[] { 17, 17, 10, 4, 4, 4, 4 },
        'Z' => new byte[] { 31, 1, 2, 4, 8, 16, 31 },
        '0' => new byte[] { 14, 17, 19, 21, 25, 17, 14 },
        '1' => new byte[] { 4, 12, 4, 4, 4, 4, 14 },
        '2' => new byte[] { 14, 17, 1, 2, 4, 8, 31 },
        '3' => new byte[] { 30, 1, 1, 14, 1, 1, 30 },
        '4' => new byte[] { 2, 6, 10, 18, 31, 2, 2 },
        '5' => new byte[] { 31, 16, 16, 30, 1, 1, 30 },
        '6' => new byte[] { 14, 16, 16, 30, 17, 17, 14 },
        '7' => new byte[] { 31, 1, 2, 4, 8, 8, 8 },
        '8' => new byte[] { 14, 17, 17, 14, 17, 17, 14 },
        '9' => new byte[] { 14, 17, 17, 15, 1, 1, 14 },
        ':' => new byte[] { 0, 4, 4, 0, 4, 4, 0 },
        '.' => new byte[] { 0, 0, 0, 0, 0, 6, 6 },
        '-' => new byte[] { 0, 0, 0, 31, 0, 0, 0 },
        _ => new byte[] { 0, 0, 0, 0, 0, 0, 0 }
    };

    private static void TestVfsPrecedence(string root)
    {
        var data = Path.Combine(root, "data");
        var mods = Path.Combine(root, "mods");
        var remaster = Path.Combine(root, "remaster");
        Directory.CreateDirectory(data);
        Directory.CreateDirectory(mods);
        Directory.CreateDirectory(remaster);
        File.WriteAllText(Path.Combine(data, "PROBE-MOD.BIN"), "original");
        File.WriteAllText(Path.Combine(remaster, "PROBE-MOD.BIN"), "remaster");
        File.WriteAllText(Path.Combine(mods, "PROBE-MOD.BIN"), "mod");
        File.WriteAllText(Path.Combine(data, "PROBE-REMASTER.BIN"), "original");
        File.WriteAllText(Path.Combine(remaster, "PROBE-REMASTER.BIN"), "remaster");
        File.WriteAllText(Path.Combine(data, "PROBE-ORIGINAL.BIN"), "original");
        var probe = new LegacyGameVfs(data, mods, remaster);
        if (probe.Resolve("PROBE-MOD.BIN").SourceKind != VfsSourceKind.Mod ||
            probe.Resolve("PROBE-REMASTER.BIN").SourceKind != VfsSourceKind.Remaster ||
            probe.Resolve("PROBE-ORIGINAL.BIN").SourceKind != VfsSourceKind.OriginalLoose)
            throw new InvalidOperationException("Expected Mods > Remaster > Original precedence.");
    }

    private static string Sha256(byte[] bytes)
    {
        using var algorithm = SHA256.Create();
        return BitConverter.ToString(algorithm.ComputeHash(bytes)).Replace("-", "");
    }

    private static string HashPixelRegion(Color32[] pixels, int stride, int x, int y, int width, int height)
    {
        var bytes = new byte[checked(width * height * 4)];
        var output = 0;
        for (var row = y; row < y + height; row++)
        for (var column = x; column < x + width; column++)
        {
            var pixel = pixels[row * stride + column];
            bytes[output++] = pixel.r;
            bytes[output++] = pixel.g;
            bytes[output++] = pixel.b;
            bytes[output++] = pixel.a;
        }
        return Sha256(bytes);
    }

    private static void TestMalformedScripts(byte[] valid)
    {
        var badSignature = (byte[])valid.Clone();
        badSignature[0] = (byte)'X';
        ExpectFormatFailure(badSignature, "signature");

        var badTable = (byte[])valid.Clone();
        for (var i = 0x28; i < 0x2C; i++)
            badTable[i] = 0xFF;
        ExpectFormatFailure(badTable, "table bounds");

        var badOpcode = (byte[])valid.Clone();
        for (var i = Sys4Header.Size; i < Sys4Header.Size + 4; i++)
            badOpcode[i] = 0;
        ExpectFormatFailure(badOpcode, "zero opcode");

        var parsed = Sys4ScriptParser.Parse(valid);
        var badArray = (byte[])valid.Clone();
        var arrayOffset = parsed.DataArrays.Values.First().ByteOffset;
        for (var i = arrayOffset; i < arrayOffset + 4; i++)
            badArray[i] = 0xFF;
        ExpectFormatFailure(badArray, "inline array bounds");
    }

    private static void ExpectFormatFailure(byte[] bytes, string caseName)
    {
        try
        {
            Sys4ScriptParser.Parse(bytes);
        }
        catch (Sys4FormatException)
        {
            return;
        }
        throw new InvalidOperationException($"Malformed {caseName} input was accepted.");
    }

    private static void WriteStartupTrace(string path, PrologueReadyInfo info)
    {
        var trace = info.VmTrace;
        var lines = new List<string>
        {
            "script=GAMESTART.BIN",
            $"signature={info.StartupDocument.Header.Signature.Trim()}",
            $"engine_version={info.StartupDocument.Header.EngineVersion}",
            $"instruction_data_end=0x{info.StartupDocument.InstructionDataEnd:X}",
            $"decoded_instructions={trace.DecodedInstructionCount}",
            $"frames={trace.FrameCount}",
            $"frame_executed_instructions={trace.FrameExecutedInstructionCount}",
            $"resume_offset=0x{trace.ResumeByteOffset:X}",
            $"executed_instructions={trace.ExecutedInstructionCount}",
            $"stop_reason={trace.StopReason}",
            $"stop_opcode=0x{trace.StopOpcode:X}",
            $"stop_offset=0x{trace.StopByteOffset:X}",
            $"stop_label={trace.StopLabel}",
            $"set_tb_state=0x{trace.TbState:X8}",
            $"current_data_restores={trace.CurrentDataRestoreCount}",
            $"jumps_taken={trace.JumpCount}",
            $"conditional_branches={trace.ConditionalBranchCount}",
            $"subroutine_calls={trace.SubroutineCallCount}",
            $"subroutine_returns={trace.ReturnCount}",
            $"max_call_depth={trace.MaxCallDepth}",
            $"inline_array_copies={trace.InlineArrayCopyCount}",
            $"inline_array_elements={trace.InlineArrayElementCount}"
        };
        lines.Add($"render_begins={trace.RenderBeginCount}");
        lines.Add($"render_ends={trace.RenderEndCount}");
        lines.Add($"render_resets={trace.RenderResetCount}");
        lines.Add($"layer_invalidations={trace.LayerInvalidationCount}");
        lines.Add($"texture_creates={trace.TextureCreateCount}");
        lines.Add($"texture_loads={trace.TextureLoadCount}");
        lines.Add($"texture_releases={trace.TextureReleaseCount}");
        lines.Add($"texture_draws={trace.TextureDrawCount}");
        lines.Add($"layer_property_202={trace.LayerProperty202Count}");
        lines.Add($"layer_property_203={trace.LayerProperty203Count}");
        lines.Add($"active_textures={trace.ActiveTextureCount}");
        lines.Add($"active_layers={trace.ActiveLayerCount}");
        lines.Add($"render_target_binds={trace.RenderTargetBindCount}");
        lines.Add($"render_target_bind_failures={trace.RenderTargetBindFailureCount}");
        lines.Add($"render_target_clears={trace.RenderTargetClearCount}");
        lines.Add($"renderer_presents={trace.RendererPresentCount}");
        lines.Add($"current_render_target={trace.CurrentRenderTargetId?.ToString() ?? "backbuffer"}");
        lines.Add($"texture_sweeps={trace.TextureSweepCount}");
        lines.Add($"texture_sweep_visits={trace.TextureSweepVisitCount}");
        lines.Add($"message_alpha_reads={trace.MessageWindowAlphaReadCount}");
        lines.Add($"bit_sets={trace.BitSetCount}");
        lines.Add($"bit_clears={trace.BitClearCount}");
        lines.Add($"bit_tests={trace.BitTestCount}");
        lines.Add($"transitions={trace.TransitionCount}");
        lines.Add($"animated_transitions={trace.AnimatedTransitionCount}");
        lines.Add($"immediate_transitions={trace.ImmediateTransitionCount}");
        lines.Add($"sound_plays={trace.SoundPlayCount}");
        lines.Add($"sound_restarts={trace.SoundRestartCount}");
        lines.Add($"sound_stops={trace.SoundStopCount}");
        lines.Add($"active_sound_channels={trace.ActiveSoundChannelCount}");
        lines.Add($"ignored_sound_controls={trace.IgnoredSoundControlCount}");
        lines.Add($"mouse_button_queries={trace.MouseButtonQueryCount}");
        lines.Add($"cursor_position_queries={trace.CursorPositionQueryCount}");
        lines.Add($"cursor_position_sets={trace.CursorPositionSetCount}");
        lines.Add($"input_callback_registrations={trace.InputCallbackRegistrationCount}");
        lines.Add($"input_dispatch_begins={trace.InputDispatchBeginCount}");
        lines.Add($"input_callback_dispatches={trace.InputCallbackDispatchCount}");
        lines.Add($"input_flushes={trace.InputFlushCount}");
        lines.Add($"sleep_requests={trace.SleepRequestCount}");
        lines.Add($"short_sleeps={trace.ShortSleepCount}");
        lines.Add($"scheduled_sleeps={trace.ScheduledSleepCount}");
        lines.Add($"suppressed_sleeps={trace.SuppressedSleepCount}");
        lines.Add($"timer_callback_registrations={trace.TimerCallbackRegistrationCount}");
        lines.Add($"timer_callback_dispatches={trace.TimerCallbackDispatchCount}");
        lines.Add($"virtual_time_ms={trace.VirtualTimeMilliseconds}");
        foreach (var texture in info.Vm.RenderState.Textures)
            lines.Add($"texture id={texture.Id} source=0x{texture.SourceId:X} width={texture.Width} height={texture.Height} kind={texture.Kind} color_key=0x{texture.ColorKey:X8}");
        foreach (var layer in info.Vm.RenderState.Layers)
            lines.Add($"layer id={layer.LayerId} texture={layer.TextureId} source={layer.X},{layer.Y},{layer.Width},{layer.Height} destination={layer.OffsetX},{layer.OffsetY} flags=0x{layer.NativeFlags:X} primary=0x{layer.NativeField60Argb:X8} secondary=0x{layer.NativeField64Argb:X8}");
        foreach (var instruction in info.StartupDocument.Instructions.Take(16))
            lines.Add($"decode offset=0x{instruction.ByteOffset:X} opcode=0x{instruction.Opcode:X} label={instruction.Label} argc={instruction.Arguments.Count}");
        File.WriteAllLines(path, lines);
    }

    private static void TestVmTextRuntime(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var dataStrings = new Dictionary<uint, string> { [0x100] = "comment" };
        var vm = new Sys4Vm();
        vm.SetGlobalString(7, "MS Gothic");
        vm.SetLocalString(9, "ABCD");
        vm.SetLocalStringPointer(3, 9);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1A5, "set-font-face", new[] { new Sys4Argument(5, 7) }),
            new Sys4Instruction(0x48, 0x1A4, "set-text-layout", new[] { Literal(12), Literal(34) }),
            new Sys4Instruction(0x5C, 0x1A6, "half-byte-length",
                new[] { new Sys4Argument(9, 0), new Sys4Argument(14, 3) }),
            new Sys4Instruction(0x70, 0x1A7, "comment", new[] { new Sys4Argument(2, 0x100) }),
            new Sys4Instruction(0x7C, 0x2BD, "font-weight", new[] { Literal(1) }),
            new Sys4Instruction(0x88, 0x197, "secondary-font-size", new[] { Literal(9) }),
            new Sys4Instruction(0x94, 0x8B, "native-field-564", new[] { Literal(10) }),
            new Sys4Instruction(0xA0, 0x78, "native-field-55c", new[] { Literal(3) }),
            new Sys4Instruction(0xAC, 0x192, "set-string",
                new[] { new Sys4Argument(14, 3), new Sys4Argument(5, 7) }),
            new Sys4Instruction(0xC0, 0x192, "set-string",
                new[] { new Sys4Argument(5, 8), new Sys4Argument(11, 9) }),
            new Sys4Instruction(0xD4, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xD8, null, dataStrings));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 11 ||
            vm.TextState.FontFace != "MS Gothic" || vm.TextState.FontFaceSetCount != 1 ||
            vm.TextState.LayoutFirst != 12 || vm.TextState.LayoutSecond != 34 ||
            vm.TextState.LayoutSetCount != 1 || vm.TextState.HalfLengthCount != 1 ||
            vm.TextState.CommentCount != 1 || vm.TextState.FontWeight != 700 ||
            vm.TextState.FontWeightSetCount != 1 || vm.TextState.SecondaryFontSize != 9 ||
            vm.TextState.SecondaryFontHeight != -9 || vm.TextState.SecondaryFontWidth != -4 ||
            vm.TextState.SecondaryFontSizeSetCount != 1 || vm.TextState.NativeField564 != 10 ||
            vm.TextState.NativeField564SetCount != 1 || vm.TextState.NativeField55C != 3 ||
            vm.TextState.NativeField55CSetCount != 1 ||
            vm.StringAssignmentCount != 2 ||
            !vm.TryGetLocalInteger(0, out var halfLength) || halfLength != 2 ||
            !vm.TryGetLocalString(9, out var localCopy) || localCopy != "MS Gothic" ||
            !vm.TryGetGlobalString(8, out var globalCopy) || globalCopy != "MS Gothic")
            throw new InvalidOperationException("Text runtime or presentation contract differs from native evidence.");
    }

    private static void TestVmStringByteLength(Sys4Header header)
    {
        var vm = new Sys4Vm();
        vm.SetGlobalString(7, "ユエラ");
        vm.SetGlobalString(8, "HUD");
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x2C5, "string-byte-length",
                new[] { new Sys4Argument(9, 0), new Sys4Argument(5, 7) }),
            new Sys4Instruction(0x50, 0x2C5, "string-byte-length",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(5, 8) }),
            new Sys4Instruction(0x64, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x68));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 5 || vm.StringByteLengthCount != 2 ||
            vm.LastStringByteLength != 3 ||
            !vm.TryGetLocalInteger(0, out var japaneseBytes) || japaneseBytes != 6 ||
            !vm.TryGetLocalInteger(1, out var asciiBytes) || asciiBytes != 3)
            throw new InvalidOperationException("CP932 byte-length contract differs from native opcode 0x2C5.");
    }

    private static void TestVmStringComparison(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(int index) => new(9, unchecked((uint)index));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x194, "string-equals",
                new[] { Local(0), Literal(7), Literal(7) }),
            new Sys4Instruction(0x58, 0x195, "string-not-equals",
                new[] { Local(1), Literal(7), Literal(8) }),
            new Sys4Instruction(0x74, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x78));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            !vm.TryGetLocalInteger(0, out var equal) || equal != 1 ||
            !vm.TryGetLocalInteger(1, out var notEqual) || notEqual != 1)
            throw new InvalidOperationException("Native ordinal string comparison contract differs.");
    }

    private static void TestVmResourceExistence(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(int index) => new(9, unchecked((uint)index));
        var queried = new List<int>();
        var vm = new Sys4Vm
        {
            ResourceExistsResolver = resourceId =>
            {
                queried.Add(resourceId);
                return resourceId is 0x4515 or unchecked((int)0x02000123);
            }
        };
        vm.SetGlobalInteger(8, 0x4515);
        vm.SetLocalInteger(4, unchecked((int)0x02000123));
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x61, "bind-present-pointer",
                new[] { new Sys4Argument(12, 2), new Sys4Argument(3, 8), Literal(0) }),
            new Sys4Instruction(0x58, 0x19D, "literal-present", new[] { Local(10), Literal(0x4515) }),
            new Sys4Instruction(0x6C, 0x19D, "literal-absent", new[] { Local(11), Literal(0x7FFFFFFF) }),
            new Sys4Instruction(0x80, 0x19D, "local-typed-present", new[] { Local(12), Local(4) }),
            new Sys4Instruction(0x94, 0x19D, "pointer-present", new[] { Local(13), new Sys4Argument(12, 2) }),
            new Sys4Instruction(0xA8, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xAC));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 6 ||
            vm.ResourceExistenceTestCount != 4 || queried.Count != 4 ||
            queried[0] != 0x4515 || queried[1] != 0x7FFFFFFF ||
            queried[2] != unchecked((int)0x02000123) || queried[3] != 0x4515 ||
            !vm.TryGetLocalInteger(10, out var literalPresent) || literalPresent != 1 ||
            !vm.TryGetLocalInteger(11, out var literalAbsent) || literalAbsent != 0 ||
            !vm.TryGetLocalInteger(12, out var localTypedPresent) || localTypedPresent != 1 ||
            !vm.TryGetLocalInteger(13, out var pointerPresent) || pointerPresent != 1)
            throw new InvalidOperationException("Native resource-existence contract differs from opcode 0x19D evidence.");
    }

    private void TestRegisteredSceneSafetyPolicy()
    {
        var policy = new RegisteredSceneSafetyPolicy();
        policy.ReplaceRegisteredScenes(new[] { 0x1234, 0x5678 });
        const string original = "synthetic-safe-fixture";
        if (policy.RegisteredSceneCount != 2 || policy.Protects(0x1234) ||
            policy.ShouldBlackenCg(0x1234) || policy.ShouldMuteVoice(0x1234) ||
            policy.FilterMessage(0x1234, 7, 9, original) != original)
            throw new InvalidOperationException("Registered-scene safety policy must be default-off.");

        policy.Enabled = true;
        var protectedVm = new Sys4Vm();
        protectedVm.SetGlobalInteger(RegisteredSceneSafetyPolicy.ActiveSceneGlobalIndex, 0x1234);
        if (!policy.Protects(0x1234) || !policy.ShouldBlackenCg(0x1234) ||
            !policy.ShouldMuteVoice(0x1234) ||
            !policy.Protects(protectedVm) || !policy.ShouldBlackenCg(protectedVm) ||
            !policy.ShouldMuteVoice(protectedVm) ||
            policy.FilterMessage(0x1234, 7, 9, original) != "ID 00001234:00000007:00000009" ||
            policy.Protects(0x9999) || policy.ShouldBlackenCg(0x9999) ||
            policy.ShouldMuteVoice(0x9999) ||
            policy.FilterMessage(0x9999, 7, 9, original) != original)
            throw new InvalidOperationException("Registered-scene safety policy leaked across explicit IDs.");

        var text = new Sys4TextState();
        text.BeginBlock(0);
        text.EmitText(0, original);
        var filtered = Sys4MessagePresentationModel.From(text, 16, "synthetic-speaker",
            forceVisible: true, safetyPolicy: policy, sceneId: 0x1234);
        if (!filtered.Visible || filtered.Text != "ID 00001234:00000001:00000001" || filtered.SpeakerName != "")
            throw new InvalidOperationException("Protected message presentation exposed synthetic source text.");

        if (_vfs == null)
            throw new InvalidOperationException("Registered-scene safety render test has no VFS.");
        var black = Sys4RenderPreview.Compose(_vfs, new Sys4RenderState(), 2, 2, blacken: true);
        if (black.RenderedLayerCount != 0 || black.MissingLayerCount != 0 || black.Sources.Count != 0 ||
            black.Texture.GetPixels32().Any(pixel => pixel.r != 0 || pixel.g != 0 || pixel.b != 0 || pixel.a != 255))
            throw new InvalidOperationException("Protected render boundary was not opaque black before VFS decode.");
        Destroy(black.Texture);

        protectedVm.AudioState.PlayVoice(0x1234, 0);
        var protectedAudioObject = new GameObject("Registered scene protected audio test");
        var protectedAudio = protectedAudioObject.AddComponent<Sys4AudioPresenter>();
        protectedAudio.Initialize(_vfs);
        protectedAudio.Synchronize(protectedVm, policy);
        if (protectedAudio.VoiceLoadScheduleCount != 0 || protectedAudio.PlaybackStartCount != 0 ||
            protectedAudio.SuccessfulDecodeCount != 0)
            throw new InvalidOperationException("Protected voice request reached Unity decode/playback scheduling.");
        protectedVm.SetGlobalInteger(RegisteredSceneSafetyPolicy.ActiveSceneGlobalIndex, 0);
        protectedVm.AudioState.SuppressVoicePresentationRequests = true;
        protectedVm.AudioState.PlayVoice(0x5678, 0);
        protectedVm.AudioState.SuppressVoicePresentationRequests = false;
        protectedAudio.Synchronize(protectedVm, policy);
        if (protectedAudio.VoiceLoadScheduleCount != 0 || protectedAudio.PlaybackStartCount != 0 ||
            protectedAudio.SuccessfulDecodeCount != 0)
            throw new InvalidOperationException("Returned protected voice request reached Unity decode/playback scheduling.");
        protectedAudio.StopAll();
        Destroy(protectedAudioObject);

        var shellState = new Sys4RenderState();
        shellState.LoadTexture(0x7FFFFFFF, 0x70, -1, 2, 2);
        shellState.Draw(CollectionShellPresentationPolicy.EntryLayerBase, 0x70, 0, 0, 2, 2, 1, 1);
        var inheritedWhite = Enumerable.Repeat(new Color32(255, 255, 255, 255), 16).ToArray();
        var shell = Sys4RenderPreview.Compose(_vfs, shellState, 4, 4,
            inheritedBackbuffer: inheritedWhite,
            blackenLayer: layer => CollectionShellPresentationPolicy.MustBlacken("HMODE.BIN", layer));
        var shellPixels = shell.Texture.GetPixels32();
        if (shell.RenderedLayerCount != 1 || shell.MissingLayerCount != 0 || shell.Sources.Count != 0 ||
            shellPixels.Count(pixel => pixel.r == 0 && pixel.g == 0 && pixel.b == 0 && pixel.a == 255) != 4 ||
            !CollectionShellPresentationPolicy.MustBlacken("CGMODE.BIN",
                new Sys4LayerRecord(CollectionShellPresentationPolicy.GalleryFullDisplayLayer, 1, 0, 0, 1, 1, 0, 0)) ||
            !CollectionShellPresentationPolicy.MustBlacken("CGMODE.BIN",
                new Sys4LayerRecord(CollectionShellPresentationPolicy.EntryLayerBase +
                    CollectionShellPresentationPolicy.GalleryEntryLayerCount - 1,
                    1, 0, 0, 1, 1, 0, 0)) ||
            CollectionShellPresentationPolicy.MustBlacken("CGMODE.BIN",
                new Sys4LayerRecord(CollectionShellPresentationPolicy.EntryLayerBase +
                    CollectionShellPresentationPolicy.GalleryEntryLayerCount,
                    1, 0, 0, 1, 1, 0, 0)) ||
            CollectionShellPresentationPolicy.MustBlacken("ROOM.BIN",
                new Sys4LayerRecord(CollectionShellPresentationPolicy.EntryLayerBase, 1, 0, 0, 1, 1, 0, 0)))
            throw new InvalidOperationException("Collection shell media was not blackened before exclusive texture decode.");
        Destroy(shell.Texture);

        policy.Enabled = false;
        if (policy.FilterMessage(0x1234, 7, 9, original) != original)
            throw new InvalidOperationException("Disabling registered-scene safety policy must restore passthrough.");
    }

    private static void TestCollectionCatalogPredicates()
    {
        var galleryVm = new Sys4Vm();
        static void SetGalleryRow(Sys4Vm vm, int row, int category, int page, int subindex, int resourceId)
        {
            vm.SetGlobalInteger(GalleryCgCatalog.CategoryTableBase + (uint)row, category);
            vm.SetGlobalInteger(GalleryCgCatalog.PageTableBase + (uint)row, page);
            vm.SetGlobalInteger(GalleryCgCatalog.SubindexTableBase + (uint)row, subindex);
            vm.SetGlobalInteger(GalleryCgCatalog.ResourceTableBase + (uint)(row * 2), resourceId);
        }

        SetGalleryRow(galleryVm, 1, 2, 4, 3, 0x6001);
        SetGalleryRow(galleryVm, 2, 2, 4, 3, 0x6002); // Duplicate cell: first row owns it.
        SetGalleryRow(galleryVm, 3, 2, 4, 4, 0x6003);
        SetGalleryRow(galleryVm, 4, 3, 1, 5, 0x6004);
        galleryVm.SetGlobalInteger(GalleryCgCatalog.ResourceTableBase + 10, 0x6005); // Zero subindex: ignored.
        var galleryQueries = new List<int>();
        var gallery = GalleryCgCatalog.Read(galleryVm, id =>
        {
            galleryQueries.Add(id);
            return id is 0x6001 or 0x6004;
        });
        if (gallery.EligibleRowCount != 4 || gallery.Entries.Count != 3 ||
            gallery.SelectableEntries.Count != 2 || galleryQueries.Count != 3 ||
            gallery.Entries[0].Row != 1 || gallery.Entries[0].Category != 2 ||
            gallery.Entries[0].Position != 403 || gallery.Entries[0].ResourceId != 0x6001 ||
            !gallery.Entries[0].ResourceAvailable || gallery.Entries[1].ResourceAvailable ||
            gallery.Entries.Any(entry => entry.ResourceId == 0x6002))
            throw new InvalidOperationException("CGMODE structural cell ownership/availability predicate differs from script evidence.");

        var replayVm = new Sys4Vm();
        replayVm.SetGlobalInteger(ReplaySceneCatalog.CategoryMetadataBase + 2, 0x7001);
        replayVm.SetGlobalInteger(ReplaySceneCatalog.CategoryMetadataBase + 4, 0x7002);
        replayVm.SetGlobalInteger(ReplaySceneCatalog.TableBase + 0x32 + 1, 0x7101);
        replayVm.SetGlobalInteger(ReplaySceneCatalog.TableBase + 0x32 + 2, 0x7102);
        var replayQueries = new List<int>();
        var replay = ReplaySceneCatalog.Read(replayVm, id =>
        {
            replayQueries.Add(id);
            return id == 0x7101;
        });
        if (!replay.NavigableCategories.SequenceEqual(new[] { 1, 2 }) ||
            replay.PopulatedCellCount != 2 || replay.PopulatedEntries.Count != 2 ||
            replay.SelectableEntries.Count != 1 || replayQueries.Count != 2 ||
            replay.SelectableEntries[0].SceneId != 0x7101 ||
            replay.PopulatedEntries[1].ResourceAvailable)
            throw new InvalidOperationException("HMODE category/list/confirmation predicates differ from script evidence.");
    }

    private static void TestVmMessageControlReset(Sys4Header header)
    {
        var vm = new Sys4Vm();
        vm.TransitionState.SetNativeControlFlag(0x08000400u);
        vm.TextState.NativeField13DC = 1;
        vm.TextState.NativeField5938C = 2;
        vm.TextState.NativeField71F28 = 3;
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x19B, "reset-message-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x19C, "close-message-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x44, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x48));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 1 || vm.TransitionState.NativeControlFlags != 0x400u ||
            vm.TextState.NativeField13DC != 0 || vm.TextState.NativeField5938C != 1 ||
            vm.TextState.NativeField71F28 != 0)
            throw new InvalidOperationException("Native message-control reset/close contract differs.");

        var active = new Sys4Vm();
        active.TextState.NativeField59388 = 1;
        active.TransitionState.SetNativeControlFlag(0x20000400u);
        var activeTrace = active.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x19C, "close-active-message-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44));
        if (activeTrace.StopReason != Sys4VmStopReason.Completed ||
            active.TransitionState.NativeControlFlags != 0x08000400u ||
            active.TextState.NativeField13DC != 1 || active.TextState.NativeField5938C != 1 ||
            active.TextState.NativeField71F20 != 1 || active.TextState.NativeField71F28 != 0)
            throw new InvalidOperationException("Active native message-control close branch differs.");
    }

    private static void TestVmMessageControlToggle(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.TransitionState.SetNativeControlFlag(0x400u);
        vm.TextState.NativeField63A00 = 9;
        vm.TextState.NativeField71F2C = 17;
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1CE, "enable-message-control", new[] { Literal(1) }),
            new Sys4Instruction(0x48, 0x1CE, "disable-message-control", new[] { Literal(0) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 3 || vm.TransitionState.NativeControlFlags != 0x400u ||
            vm.TextState.NativeField63A08 != 0 || vm.TextState.NativeField63A00 != 0 ||
            vm.MessageControlToggleCount != 2 || vm.MessageControlManagerSubmissionCount != 1)
            throw new InvalidOperationException("Native message-control toggle contract differs.");
    }

    private static void TestVmBranchSelectionReset(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.TextState.NativeField6396C = 3;
        vm.TextState.NativeField63970 = 17;
        vm.TextState.NativeField63974 = 29;
        vm.TextState.NativeField63980 = 4;
        vm.TextState.NativeField63984 = 5;
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xD3, "reset-branch-selection", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0xD4, "build-branch-choices",
                new[] { Literal(10), Literal(2), Literal(3), Literal(4) }),
            new Sys4Instruction(0x64, 0xD6, "build-spaced-branch-choices",
                new[] { Literal(30), Literal(5), Literal(2), Literal(40), Literal(50), Literal(60) }),
            new Sys4Instruction(0x98, 0x23C, "sample-clock", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x9C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xA0));
        var choices = vm.TextState.TimedBranches;
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 5 ||
            vm.EntryControlState.Progress != 1 || vm.TimerState.ClockSampleCount != 1 ||
            vm.TextState.NativeField6396C != -1 ||
            vm.TextState.NativeField63980 != 3 || vm.TextState.NativeField63984 != 0 ||
            vm.TextState.NativeField63974 != 81 || choices.Count != 4 ||
            choices[0].Timestamp != 10 || choices[1].Timestamp != 20 || choices[1].Second != 100 ||
            choices[2].Timestamp != 30 || choices[3].Timestamp != 35 || choices[3].Second != 40 ||
            choices[3].OnTimeTarget != 50 || choices[3].OverdueTarget != 60)
            throw new InvalidOperationException("Native branch-selection reset contract differs.");

        var emptyVm = new Sys4Vm();
        var emptyTrace = emptyVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xD3, "reset-empty-branch-selection", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0xD5, "complete-empty-branch-choice", new[] { Literal(7) }),
            new Sys4Instruction(0x4C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x50));
        if (emptyTrace.StopReason != Sys4VmStopReason.Completed ||
            emptyTrace.ExecutedInstructionCount != 3 || emptyVm.EntryControlState.Progress != 3 ||
            emptyVm.TextState.NativeField6396C != 7)
            throw new InvalidOperationException("Native empty branch-choice completion differs.");

        var timedVm = new Sys4Vm();
        timedVm.TextState.ResetTimedBranches();
        timedVm.TextState.AddTimedBranch(20, 100, -1, -1);
        timedVm.TextState.AddTimedBranch(10, 100, 4, -1);
        var timedScript = new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xD5, "wait-timed-branches", new[] { Literal(9) }),
            new Sys4Instruction(0x48, 0x2, "unselected-exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x4C, 0x2, "selected-exit", Array.Empty<Sys4Argument>())
        }, 0x50);
        timedVm.Start(timedScript);
        var timedFirst = timedVm.StepFrame();
        var timedSecond = timedVm.StepFrame();
        var timedThird = timedVm.StepFrame();
        if (timedFirst.StopReason != Sys4VmStopReason.Waiting ||
            timedFirst.VirtualTimeMilliseconds != 10 || timedVm.TextState.TimedBranches[0].Timestamp != 10 ||
            timedSecond.StopReason != Sys4VmStopReason.Waiting || timedVm.TextState.NativeField63984 != 1 ||
            timedThird.StopReason != Sys4VmStopReason.Completed || timedThird.StopByteOffset != 0x4C ||
            timedVm.TextState.NativeField6396C != 9 || timedVm.JumpCount != 1 ||
            (timedVm.TransitionState.NativeControlFlags & 0x40u) != 0)
            throw new InvalidOperationException("Native timed-branch scheduler contract differs.");
    }

    private static void TestVmDirectSystemClock(Sys4Header header)
    {
        var vm = new Sys4Vm();
        vm.TimerState.RequestSleep(123);
        vm.TimerState.TakeYieldRequest();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xD0, "read-system-clock",
                new[] { new Sys4Argument(9, 7) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 2 ||
            vm.EntryControlState.Progress != 3 || vm.TimerState.DirectClockReadCount != 1 ||
            !vm.TryGetLocalInteger(7, out var clock) || clock != 123)
            throw new InvalidOperationException("Native direct system-clock read contract differs.");
    }

    private static void TestVmPairKeyIndexSort(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.SetGlobalIntegerPointer(0, 300);
        vm.SetGlobalIntegerPointer(1, 100);
        vm.SetGlobalIntegerPointer(2, 200);
        vm.SetGlobalInteger(100, 5);
        vm.SetGlobalInteger(101, 1);
        vm.SetGlobalInteger(102, 3);
        vm.SetGlobalInteger(200, 0);
        vm.SetGlobalInteger(201, 2);
        vm.SetGlobalInteger(202, -1);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x12F, "sort-indices-by-pair-key",
                new[] { new Sys4Argument(6, 0), new Sys4Argument(6, 1),
                    new Sys4Argument(6, 2), Literal(3) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 2 ||
            vm.EntryControlState.Progress != 9 || vm.PairKeyIndexSortCount != 1 ||
            !vm.TryGetGlobalInteger(300, out var first) || first != 2 ||
            !vm.TryGetGlobalInteger(301, out var second) || second != 1 ||
            !vm.TryGetGlobalInteger(302, out var third) || third != 0)
            throw new InvalidOperationException("Native pair-key index sorting contract differs.");
    }

    private static void TestVmNamedBranchMap(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xA1, "reset-named-integer-map", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0xA2, "store-named-integer",
                new[] { new Sys4Argument(2, 0x20), Literal(14) }),
            new Sys4Instruction(0x54, 0xA3, "take-named-branch",
                new[] { new Sys4Argument(2, 0x20), Literal(11) }),
            new Sys4Instruction(0x68, 0x2, "fallback-exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x74, 0x2, "mapped-exit", Array.Empty<Sys4Argument>())
        }, 0x78, null, new Dictionary<uint, string> { [0x20] = "enemy-turn" }));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.StopByteOffset != 0x74 ||
            trace.ExecutedInstructionCount != 4 || vm.EntryControlState.Progress != 0 ||
            vm.NamedBranchMapResetCount != 1 || vm.NamedBranchMapBucketCount != 0xFFF ||
            vm.NamedBranchMapStoreCount != 1 || vm.NamedBranchCount != 1 || vm.JumpCount != 1 ||
            !vm.TryGetNamedBranch("enemy-turn", out var value) || value != 14)
            throw new InvalidOperationException("Native named-branch map contract differs.");
    }

    private static void TestVmTextDraw(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x204, "draw-string",
                new[] { Literal(71), Literal(318), Literal(18), new Sys4Argument(2, 0x100) }),
            new Sys4Instruction(0x60, 0x205, "draw-numeric-string",
                new[] { Literal(71), Literal(297), Literal(18), Literal(42), Literal(3), Literal(0x10000) }),
            new Sys4Instruction(0x94, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x98, null, new Dictionary<uint, string> { [0x100] = "％" }));
        var last = vm.TextState.LastDrawCommand;
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 13 || vm.TextState.DirectDrawCount != 1 ||
            vm.TextState.NumericDrawCount != 1 || vm.TextState.DrawCommands.Count != 2 ||
            vm.TextState.DrawCommands[0].Text != "％" || last == null || !last.Numeric ||
            last.LayerId != 71 || last.X != 297 || last.Y != 18 || last.Text != "42" ||
            last.NumericValue != 42 || last.NumericWidth != 3 || last.NumericFlags != 0x10000)
            throw new InvalidOperationException("Direct/numeric text draw contract differs from native renderer evidence.");
    }

    private static void TestSrpgObjectivePresentation()
    {
        var vm = new Sys4Vm();
        vm.SetGlobalString(0x278, "Guild Test Area");
        vm.SetGlobalString(0x27B, "Pass Your Examination");
        vm.SetGlobalString(0x27C, " ");
        vm.SetGlobalString(0x27D, " ");
        vm.SetGlobalString(0x27E, "Lose Control of Home Base");
        vm.SetGlobalString(0x27F, "30 Turns Pass");
        vm.SetGlobalString(0x280, "Wilfred Defeated");
        if (!SrpgObjectivePresentationModel.TryCreate(vm, out var model) ||
            model.StageTitle != "Guild Test Area" || model.VictoryConditions.Count != 1 ||
            model.VictoryConditions[0] != "Pass Your Examination" || model.DefeatConditions.Count != 3 ||
            model.DefeatConditions[0] != "Lose Control of Home Base" ||
            model.DefeatConditions[1] != "30 Turns Pass" || model.DefeatConditions[2] != "Wilfred Defeated")
            throw new InvalidOperationException("SRPG objective presentation differs from stage globals.");

        var incomplete = new Sys4Vm();
        incomplete.SetGlobalString(0x278, "Guild Test Area");
        if (SrpgObjectivePresentationModel.TryCreate(incomplete, out _))
            throw new InvalidOperationException("Incomplete SRPG objectives became presentable.");
    }

    private static void TestVmMessageTextRuntime(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var text = "message contract";
        var vm = new Sys4Vm();
        vm.TextState.SetMessageSpeed(25);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7F, "get-message-speed", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x1B5, "set-message-speed", new[] { Literal(0) }),
            new Sys4Instruction(0x54, 0x6E, "show-text",
                new[] { Literal(0), new Sys4Argument(2, 0x100) }),
            new Sys4Instruction(0x68, 0x6F, "end-text-line", new[] { Literal(0) }),
            new Sys4Instruction(0x74, 0x1B5, "restore-message-speed", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x80, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x84, null, new Dictionary<uint, string> { [0x100] = text }));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 6 ||
            vm.TextState.MessageSpeed != 25 || vm.TextState.MessageSpeedReadCount != 1 ||
            vm.TextState.MessageSpeedSetCount != 3 || vm.TextState.LastText != text ||
            vm.TextState.LastTextMode != 0 || vm.TextState.TextEmissionCount != 1 ||
            vm.TextState.LastLineEndMode != 0 || vm.TextState.LineEndCount != 1 ||
            vm.TextState.CurrentBlockText != "message contract\n" ||
            !vm.TryGetLocalInteger(0, out var savedSpeed) || savedSpeed != 25)
            throw new InvalidOperationException("Message-speed save/restore or text line contract differs from native evidence.");

        var authoredBreak = new Sys4TextState();
        authoredBreak.BeginBlock(9);
        authoredBreak.EmitText(0, "anybody");
        authoredBreak.EndLine(0);
        authoredBreak.EmitText(0, "else?");
        if (authoredBreak.CurrentBlockText != "anybody\nelse?" ||
            authoredBreak.CurrentBlockTextRuns.Count != 3)
            throw new InvalidOperationException("Authored 0x06F line boundary was not retained for presentation.");
    }

    private static void TestVmFurigana(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var strings = new Dictionary<uint, string> { [0x100] = "錬金術師", [0x110] = "アルケミーマイスター" };
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x196, "display-furigana",
                new[] { Literal(2), new Sys4Argument(2, 0x100), new Sys4Argument(2, 0x110) }),
            new Sys4Instruction(0x58, 0x196, "display-furigana",
                new[] { Literal(0), new Sys4Argument(2, 0x120), new Sys4Argument(2, 0x120) }),
            new Sys4Instruction(0x74, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x78, null, new Dictionary<uint, string>(strings) { [0x120] = "" }));
        var last = vm.TextState.LastFurigana;
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 7 || vm.TextState.FuriganaCount != 2 || last == null ||
            last.Mode != 0 || last.BaseText != "" || last.Reading != "" ||
            vm.TextState.FuriganaRuns[0].Mode != 2 || vm.TextState.FuriganaRuns[0].BaseText != "錬金術師" ||
            vm.TextState.FuriganaRuns[0].Reading != "アルケミーマイスター")
            throw new InvalidOperationException("Furigana text contract differs from native evidence.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x196, "display-furigana",
                new[] { Literal(0), new Sys4Argument(2, 0x100), new Sys4Argument(2, 0x999) })
        }, 0x58, null, strings));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand || invalid.TextState.FuriganaCount != 0 ||
            invalid.EntryControlState.Progress != 7 ||
            !invalidTrace.StopLabel.Contains("missing inline string at word offset 0x999"))
            throw new InvalidOperationException("Furigana missing-string guard differs from native evidence.");
    }

    private static void TestVmExternalScriptCall(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var callee = new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(99) }),
            new Sys4Instruction(0x50, 0x55, "mov", new[] { new Sys4Argument(3, 7), Literal(12) }),
            new Sys4Instruction(0x64, 0xC4, "play-voice", new[] { Literal(0x1234) }),
            new Sys4Instruction(0x70, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x74);
        var caller = new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(41) }),
            new Sys4Instruction(0x50, 0x3, "call-script", new[] { Literal(0x44F4) }),
            new Sys4Instruction(0x5C, 0x50, "add",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(9, 0), Literal(1) }),
            new Sys4Instruction(0x78, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x7C);
        var vm = new Sys4Vm
        {
            ExternalScriptResolver = id => id == 0x44F4
                ? new Sys4ResolvedScript(id, "GSMES.BIN", callee)
                : throw new InvalidOperationException($"unexpected script ID 0x{id:X}")
        };
        var trace = vm.Run(caller);
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 8 ||
            trace.ExternalScriptCallCount != 1 || trace.ExternalScriptReturnCount != 1 ||
            trace.ExternalScriptDepth != 0 || trace.MaxExternalScriptDepth != 1 ||
            trace.ActiveScriptId != null || trace.ActiveScriptName != "root" ||
            !vm.TryGetLocalInteger(0, out var callerLocal) || callerLocal != 41 ||
            !vm.TryGetLocalInteger(1, out var callerResult) || callerResult != 42 ||
            !vm.TryGetGlobalInteger(7, out var sharedGlobal) || sharedGlobal != 12)
            throw new InvalidOperationException("External script context, local isolation, global sharing, or return differs from native evidence.");

        var yielding = new Sys4Vm
        {
            ExternalScriptResolver = vm.ExternalScriptResolver
        };
        yielding.Start(caller);
        yielding.InputState.PhysicalLeftButtonDown = true;
        yielding.InputState.HeldActionMask = 1u << 4;
        yielding.InputState.TriggeredActionMask = 1u << 4;
        yielding.RequestYieldAfterExternalReturn("GSMES.BIN");
        var yieldTrace = yielding.StepFrame();
        if (yieldTrace.StopReason != Sys4VmStopReason.Waiting ||
            yieldTrace.StopLabel != "external-return-yield:GSMES.BIN" ||
            yieldTrace.ActiveScriptName != "root" || yieldTrace.ExternalScriptDepth != 0 ||
            yielding.ExternalReturnYieldCount != 1 || yielding.LastExternalReturnYieldScriptName != "GSMES.BIN" ||
            yielding.InputState.PhysicalLeftButtonDown || yielding.InputState.PhysicalRightButtonDown ||
            (yielding.InputState.HeldActionMask & (1u << 4)) != 0 ||
            (yielding.InputState.TriggeredActionMask & (1u << 4)) != 0 ||
            yielding.InputState.MouseConfirmConsumeCount != 1 ||
            yielding.TryGetLocalInteger(1, out _))
            throw new InvalidOperationException("External-return input-consumption yield differs.");
        var resumedTrace = yielding.StepFrame();
        if (resumedTrace.StopReason != Sys4VmStopReason.Completed ||
            !yielding.TryGetLocalInteger(1, out var resumedResult) || resumedResult != 42 ||
            yielding.ExternalReturnYieldCount != 1)
            throw new InvalidOperationException("Caller did not resume cleanly after external-return yield.");

        var entryYielding = new Sys4Vm
        {
            ExternalScriptResolver = vm.ExternalScriptResolver,
            YieldAfterExternalCallPredicate = id => id == 0x44F4
        };
        entryYielding.Start(caller);
        var entryTrace = entryYielding.StepFrame();
        if (entryTrace.StopReason != Sys4VmStopReason.Waiting ||
            entryTrace.StopLabel != "external-call-yield:44F4" ||
            entryTrace.ActiveScriptId != 0x44F4 || entryTrace.ActiveScriptName != "GSMES.BIN" ||
            entryTrace.ExternalScriptDepth != 1 || entryYielding.ExternalCallYieldCount != 1 ||
            entryYielding.LastExternalCallYieldScriptId != 0x44F4 ||
            entryYielding.TryGetGlobalInteger(7, out _))
            throw new InvalidOperationException("External-call entry safety yield differs.");
        var entryResumedTrace = entryYielding.StepFrame();
        if (entryResumedTrace.StopReason != Sys4VmStopReason.Completed ||
            !entryYielding.TryGetGlobalInteger(7, out var entrySharedGlobal) || entrySharedGlobal != 12 ||
            entryYielding.ExternalCallYieldCount != 1 ||
            !entryYielding.AudioState.LastVoiceRequestSuppressed ||
            entryYielding.AudioState.SuppressVoicePresentationRequests)
            throw new InvalidOperationException("External-call entry safety resume differs.");
    }

    private static void TestVmConfigurationAndBits(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var instructions = new[]
        {
            new Sys4Instruction(0x3C, 0x131, "get-message-window-alpha",
                new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x135, "bit-set",
                new[] { new Sys4Argument(9, 0), Literal(3) }),
            new Sys4Instruction(0x5C, 0x136, "bit-clear",
                new[] { new Sys4Argument(9, 0), Literal(0) }),
            new Sys4Instruction(0x70, 0x135, "bit-set",
                new[] { new Sys4Argument(9, 0), Literal(31) }),
            new Sys4Instruction(0x84, 0x13F, "bit-test",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(9, 0), Literal(31) }),
            new Sys4Instruction(0xA0, 0x13F, "bit-test",
                new[] { new Sys4Argument(9, 2), new Sys4Argument(9, 0), Literal(30) }),
            new Sys4Instruction(0xBC, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var vm = new Sys4Vm { MessageWindowAlpha = 5 };
        var trace = vm.Run(new Sys4Script(header, instructions, 0xC0));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 7 ||
            trace.MessageWindowAlphaReadCount != 1 || trace.BitSetCount != 2 || trace.BitClearCount != 1 ||
            trace.BitTestCount != 2 || !vm.TryGetLocalInteger(0, out var flags) || flags != unchecked((int)0x8000000C) ||
            !vm.TryGetLocalInteger(1, out var highBit) || highBit != 1 ||
            !vm.TryGetLocalInteger(2, out var clearBit) || clearBit != 0)
            throw new InvalidOperationException("MesWinAlpha getter or 32-bit set/clear/test contract differs from native evidence.");

        var defaultVm = new Sys4Vm();
        var defaultTrace = defaultVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x131, "get-message-window-alpha",
                new[] { new Sys4Argument(3, 7) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (defaultTrace.StopReason != Sys4VmStopReason.Completed ||
            !defaultVm.TryGetGlobalInteger(7, out var defaultAlpha) || defaultAlpha != 8)
            throw new InvalidOperationException("Native MesWinAlpha default differs from pinned value 8.");

        var invalidTrace = new Sys4Vm().Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x135, "bit-set",
                new[] { new Sys4Argument(9, 0), Literal(32) })
        }, 0x50));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidTrace.ExecutedInstructionCount != 0 || invalidTrace.BitSetCount != 0)
            throw new InvalidOperationException("Out-of-range bit index was accepted or mutated state.");

        var configVm = new Sys4Vm { NativeField898 = 12 };
        var configTrace = configVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x142, "set-native-field-a51c4", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0x106, "write-native-field-898", new[] { new Sys4Argument(3, 0xFD49B) }),
            new Sys4Instruction(0x54, 0x142, "set-native-field-a51c4", new[] { Literal(1) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (configTrace.StopReason != Sys4VmStopReason.Completed ||
            configVm.NativeFieldA51C4 != 1 || configVm.NativeFieldA51C4WriteCount != 2 ||
            configVm.NativeField898ReadCount != 1 ||
            !configVm.TryGetGlobalInteger(0xFD49B, out var nativeField898) || nativeField898 != 12)
            throw new InvalidOperationException("CONFIG native entry-field contracts differ from opcode 0x106/0x142 evidence.");

        var messageAlphaVm = new Sys4Vm();
        var messageAlphaTrace = messageAlphaVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x141, "set-message-window-alpha", new[] { Literal(2) }),
            new Sys4Instruction(0x48, 0x131, "get-message-window-alpha", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (messageAlphaTrace.StopReason != Sys4VmStopReason.Completed ||
            messageAlphaVm.EntryControlState.Progress != 3 || messageAlphaVm.MessageWindowAlphaWriteCount != 1 ||
            !messageAlphaVm.TryGetLocalInteger(0, out var writtenMessageAlpha) || writtenMessageAlpha != 2)
            throw new InvalidOperationException("Message-window alpha write differs from opcode 0x141 native evidence.");

        var stringConfigVm = new Sys4Vm();
        stringConfigVm.SetGlobalString(0x279, "ＭＳゴシック");
        var storeStringTrace = stringConfigVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1A9, "store-current-data-string",
                new[] { new Sys4Argument(5, 0x279) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        stringConfigVm.SetGlobalString(0x279, "changed");
        var restoreStringTrace = stringConfigVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1AA, "restore-current-data-string",
                new[] { new Sys4Argument(5, 0x279) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (storeStringTrace.StopReason != Sys4VmStopReason.Completed ||
            restoreStringTrace.StopReason != Sys4VmStopReason.Completed ||
            stringConfigVm.CurrentDataStringStoreCount != 1 ||
            stringConfigVm.CurrentDataStringRestoreCount != 1 ||
            !stringConfigVm.TryGetGlobalString(0x279, out var restoredFont) || restoredFont != "ＭＳゴシック")
            throw new InvalidOperationException("Current-data string store/restore differs from opcode 0x1A9/0x1AA evidence.");

        var volumeVm = new Sys4Vm();
        var volumeTrace = volumeVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC6, "set-sound-volume-bank", new[] { Literal(0), Literal(10000) }),
            new Sys4Instruction(0x50, 0xC6, "set-sound-volume-bank", new[] { Literal(1), Literal(6000) }),
            new Sys4Instruction(0x64, 0xC6, "set-sound-volume-bank", new[] { Literal(2), Literal(5000) }),
            new Sys4Instruction(0x78, 0xC6, "set-sound-volume-bank", new[] { Literal(3), Literal(10000) }),
            new Sys4Instruction(0x8C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x90));
        if (volumeTrace.StopReason != Sys4VmStopReason.Completed ||
            volumeVm.EntryControlState.Progress != 5 || volumeVm.AudioState.VolumeBankWriteCount != 4 ||
            !volumeVm.AudioState.TryGetNativeVolumeBank(0, out var volume0) || volume0 != 10000 ||
            !volumeVm.AudioState.TryGetNativeVolumeBank(1, out var volume1) || volume1 != 6000 ||
            !volumeVm.AudioState.TryGetNativeVolumeBank(2, out var volume2) || volume2 != 5000 ||
            !volumeVm.AudioState.TryGetNativeVolumeBank(3, out var volume3) || volume3 != 10000)
            throw new InvalidOperationException("Sound volume-bank write differs from opcode 0x0C6 native evidence.");

        var audioQueryVm = new Sys4Vm();
        audioQueryVm.AudioState.SeedCurrentBgm(0x24, 1);
        audioQueryVm.AudioState.TrySetNativeVolumeBank(0, 10000);
        audioQueryVm.AudioState.TrySetNativeVolumeBank(3, 7500);
        audioQueryVm.AudioState.TrySetNativeEnableBank(1, 1);
        audioQueryVm.AudioState.TrySetNativeEnableBank(3, 0);
        var audioQueryTrace = audioQueryVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC0, "get-current-bgm", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0xC5, "get-sound-volume-bank",
                new[] { Literal(0), new Sys4Argument(9, 1) }),
            new Sys4Instruction(0x5C, 0xC5, "get-sound-volume-bank",
                new[] { Literal(3), new Sys4Argument(9, 2) }),
            new Sys4Instruction(0x70, 0xC7, "get-sound-enable-bank",
                new[] { Literal(1), new Sys4Argument(9, 3) }),
            new Sys4Instruction(0x84, 0xC7, "get-sound-enable-bank",
                new[] { Literal(3), new Sys4Argument(9, 4) }),
            new Sys4Instruction(0x98, 0xB7, "play-bgm-looping", new[] { Literal(0x1D) }),
            new Sys4Instruction(0xA4, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xA8));
        if (audioQueryTrace.StopReason != Sys4VmStopReason.Completed ||
            audioQueryVm.EntryControlState.Progress != 3 ||
            !audioQueryVm.TryGetLocalInteger(0, out var currentBgm) || currentBgm != 0x24 ||
            !audioQueryVm.TryGetLocalInteger(1, out var queriedMaster) || queriedMaster != 10000 ||
            !audioQueryVm.TryGetLocalInteger(2, out var queriedVoice) || queriedVoice != 7500 ||
            !audioQueryVm.TryGetLocalInteger(3, out var queriedMusicEnable) || queriedMusicEnable != 1 ||
            !audioQueryVm.TryGetLocalInteger(4, out var queriedVoiceEnable) || queriedVoiceEnable != 0 ||
            audioQueryVm.AudioState.BgmPlayRequestCount != 1 ||
            audioQueryVm.AudioState.BgmBackendStartCount != 1 ||
            audioQueryVm.AudioState.BgmSoundId != 0x1D || audioQueryVm.AudioState.BgmLoopMode != 1)
            throw new InvalidOperationException("CONFIG3 audio queries or looping BGM test differ from native 0xC0/0xC5/0xC7/0xB7 evidence.");

        var configRuntimeVm = new Sys4Vm();
        var configRuntimeTrace = configRuntimeVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1B9, "set-auto-message-time", new[] { Literal(0), Literal(1000) }),
            new Sys4Instruction(0x50, 0x1B9, "set-auto-message-time", new[] { Literal(1), Literal(2500) }),
            new Sys4Instruction(0x64, 0x1BA, "set-sound-enable-bank", new[] { Literal(1), Literal(1) }),
            new Sys4Instruction(0x78, 0x1BA, "set-sound-enable-bank", new[] { Literal(4), Literal(0) }),
            new Sys4Instruction(0x8C, 0x107, "set-native-input-binding", new[] { Literal(5), Literal(9) }),
            new Sys4Instruction(0xA0, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xA4));
        if (configRuntimeTrace.StopReason != Sys4VmStopReason.Completed ||
            configRuntimeVm.TextState.VoicedAutoMessageTime != 1000 ||
            configRuntimeVm.TextState.UnvoicedAutoMessageTime != 2500 ||
            configRuntimeVm.TextState.AutoMessageTimeWriteCount != 2 ||
            configRuntimeVm.AudioState.EnableBankWriteCount != 2 ||
            !configRuntimeVm.AudioState.TryGetNativeEnableBank(1, out var soundEnable1) || soundEnable1 != 1 ||
            !configRuntimeVm.AudioState.TryGetNativeEnableBank(4, out var soundEnable4) || soundEnable4 != 0 ||
            configRuntimeVm.InputState.NativeBindingWriteCount != 1 ||
            !configRuntimeVm.InputState.TryGetNativeBinding(5, out var binding5) || binding5 != 9)
            throw new InvalidOperationException("CONFIG runtime setters differ from opcodes 0x1B9/0x1BA/0x107 native evidence.");

        var fontVm = new Sys4Vm
        {
            FontCatalog = new[] { "Arial", "ＭＳ ゴシック" },
            FontIndexResolver = name => name == "ＭＳ ゴシック" ? 4 : -1
        };
        var fontTrace = fontVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x2DC, "font-count", new[] { new Sys4Argument(9, 2) }),
            new Sys4Instruction(0x48, 0x2DD, "font-name",
                new[] { new Sys4Argument(11, 3), Literal(1) }),
            new Sys4Instruction(0x5C, 0x2DE, "query-font-index",
                new[] { new Sys4Argument(9, 0), new Sys4Argument(2, 0x100) }),
            new Sys4Instruction(0x70, 0x2DE, "query-font-index",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(2, 0x110) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88, null, new Dictionary<uint, string> { [0x100] = "ＭＳ ゴシック", [0x110] = "missing" }));
        if (fontTrace.StopReason != Sys4VmStopReason.Completed || fontVm.FontIndexQueryCount != 2 ||
            fontVm.FontCatalogReadCount != 2 ||
            !fontVm.TryGetLocalInteger(2, out var fontCount) || fontCount != 2 ||
            !fontVm.TryGetLocalString(3, out var enumeratedFont) || enumeratedFont != "ＭＳ ゴシック" ||
            !fontVm.TryGetLocalInteger(0, out var foundFontIndex) || foundFontIndex != 4 ||
            !fontVm.TryGetLocalInteger(1, out var missingFontIndex) || missingFontIndex != -1)
            throw new InvalidOperationException("Font catalog differs from opcodes 0x2DC/0x2DD/0x2DE native evidence.");
    }

    private static void TestVmRenderState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var instructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1F4, "begin-atomic-update", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x1F4, "begin-atomic-update", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x44, 0x1F5, "end-atomic-update", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x48, 0x1F5, "end-atomic-update", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x4C, 0x1F5, "end-atomic-update", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x50, 0x1F6, "reset-render-batch", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0x1F7, "invalidate-layers", new[] { Literal(10), Literal(3) }),
            new Sys4Instruction(0x68, 0x1F7, "invalidate-layers", new[] { Literal(20), Literal(0) }),
            new Sys4Instruction(0x7C, 0x1F8, "create-texture", new[]
                { Literal(5), Literal(640), Literal(480), Literal(2) }),
            new Sys4Instruction(0xA0, 0x1F8, "create-texture", new[]
                { Literal(5), Literal(1024), Literal(576), Literal(3) }),
            new Sys4Instruction(0xC4, 0x1F9, "load-texture", new[]
                { Literal(777), Literal(5), Literal(-1) }),
            new Sys4Instruction(0xE0, 0x1FB, "draw-texture-layer", new[]
                { Literal(9), Literal(5), Literal(1), Literal(2), Literal(3), Literal(4), Literal(5), Literal(6) }),
            new Sys4Instruction(0x124, 0x203, "set-layer-primary-property", new[]
                { Literal(9), Literal(77), Literal(128), Literal(0x123456) }),
            new Sys4Instruction(0x148, 0x203, "set-layer-primary-property", new[]
                { Literal(9), Literal(88), Literal(-1), Literal(0xabcdef) }),
            new Sys4Instruction(0x16C, 0x202, "set-layer-secondary-property", new[]
                { Literal(9), Literal(11), Literal(22), Literal(33), Literal(0x010203) }),
            new Sys4Instruction(0x198, 0x202, "set-layer-secondary-property", new[]
                { Literal(9), Literal(12), Literal(23), Literal(300), Literal(-1) }),
            new Sys4Instruction(0x1C4, 0x202, "set-layer-secondary-property", new[]
                { Literal(10), Literal(1), Literal(2), Literal(3), Literal(4) }),
            new Sys4Instruction(0x1F0, 0x1FA, "release-texture", new[] { Literal(5) }),
            new Sys4Instruction(0x1FC, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, instructions, 0x200));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 19 ||
            trace.RenderBeginCount != 2 || trace.RenderEndCount != 3 || vm.RenderState.AtomicUpdateDepth != 0 ||
            trace.RenderResetCount != 1 || trace.LayerInvalidationCount != 4 ||
            trace.TextureCreateCount != 2 || trace.TextureLoadCount != 1 ||
            trace.TextureReleaseCount != 3 || trace.TextureDrawCount != 1 ||
            trace.ActiveTextureCount != 0 || trace.ActiveLayerCount != 2 ||
            trace.LayerProperty202Count != 2 || trace.LayerProperty203Count != 2 ||
            !vm.RenderState.IsLayerInvalidated(9) ||
            !vm.RenderState.TryGetLayer(9, out var layer) || layer.TextureId != 5 ||
            layer.X != 1 || layer.Y != 2 || layer.Width != 3 || layer.Height != 4 ||
            layer.OffsetX != 5 || layer.OffsetY != 6 || layer.NativeFlags != 3 ||
            layer.NativeField30 != 88 || layer.NativeField34 != 0 || layer.NativeField38 != 12 ||
            layer.NativeField4C != 23 || layer.NativeField60Argb != 0x80abcdef ||
            layer.NativeField64Argb != 0xff010203 ||
            !vm.RenderState.TryGetLayer(10, out var inactiveLayer) || inactiveLayer.NativeFlags != 0 ||
            inactiveLayer.NativeField64Argb != 0xffffffff)
            throw new InvalidOperationException("Texture lifecycle, layer placement, or native layer-property state differs from evidence.");

        var animatedLayerState = new Sys4RenderState();
        animatedLayerState.Draw(1, 2, 0, 0, 10, 10, 0, 0);
        animatedLayerState.ApplyLayerProperty202(1, 16, 32, 255, 0xffffff);
        animatedLayerState.ApplyLayerProperty203(1, 0, 0, 0xffffff);
        if (!animatedLayerState.TryGetLayer(1, out var animatedLayer) ||
            animatedLayer.PresentationArgb != 0x00ffffff)
            throw new InvalidOperationException("Animated layer did not begin at its primary ARGB endpoint.");
        animatedLayerState.AdvanceAnimations(16);
        if (animatedLayer.PresentationArgb != 0x00ffffff)
            throw new InvalidOperationException("Animated layer ignored its native delay field.");
        animatedLayerState.AdvanceAnimations(16);
        if ((animatedLayer.PresentationArgb >> 24) != 0x7f || (animatedLayer.NativeFlags & 2) == 0)
            throw new InvalidOperationException("Animated layer midpoint does not interpolate primary to secondary ARGB.");
        animatedLayerState.AdvanceAnimations(16);
        if (animatedLayer.PresentationArgb != 0xffffffff || animatedLayer.NativeField60Argb != 0xffffffff ||
            (animatedLayer.NativeFlags & 2) != 0)
            throw new InvalidOperationException("Animated layer did not commit its secondary endpoint on completion.");

        var targetInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1F8, "create-texture", new[]
                { Literal(1), Literal(1024), Literal(576), Literal(2) }),
            new Sys4Instruction(0x60, 0x20D, "set-render-target", new[] { Literal(1) }),
            new Sys4Instruction(0x6C, 0x20E, "clear-render-target", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x70, 0x20C, "present-renderer", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x74, 0x20D, "set-render-target", new[] { Literal(2) }),
            new Sys4Instruction(0x80, 0x20D, "set-render-target", new[] { Literal(1000) }),
            new Sys4Instruction(0x8C, 0x20E, "clear-render-target", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x90, 0x20C, "present-renderer", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x94, 0x20D, "set-render-target", new[] { Literal(-1) }),
            new Sys4Instruction(0xA0, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var targetVm = new Sys4Vm();
        var targetTrace = targetVm.Run(new Sys4Script(header, targetInstructions, 0xA4));
        if (targetTrace.StopReason != Sys4VmStopReason.Completed || targetTrace.ExecutedInstructionCount != 10 ||
            targetTrace.RenderTargetBindCount != 3 || targetTrace.RenderTargetBindFailureCount != 1 ||
            targetTrace.RenderTargetClearCount != 2 || targetTrace.RendererPresentCount != 2 ||
            targetTrace.CurrentRenderTargetId != null || !targetVm.RenderState.HasClearedRenderTarget ||
            targetVm.RenderState.LastClearedRenderTargetId != null ||
            targetVm.RenderState.RenderTargetSnapshots.Count != 1 ||
            targetVm.RenderState.RenderTargetSnapshots[0].TextureId != 1 ||
            targetVm.RenderState.RenderTargetSnapshots[0].Width != 1024 ||
            targetVm.RenderState.RenderTargetSnapshots[0].Height != 576)
            throw new InvalidOperationException("Render-target texture/default selection, missing-texture handling, clear, or present differs from native evidence.");

        var preservationState = new Sys4RenderState();
        preservationState.CreateTexture(1, 1, 1, 2);
        if (!preservationState.BindRenderTarget(1) || preservationState.BindRenderTarget(2) ||
            preservationState.CurrentRenderTargetId != 1)
            throw new InvalidOperationException("Failed render-target bind changed current target.");

        static void PutInt32(byte[] bytes, int offset, int value) =>
            BitConverter.GetBytes(value).CopyTo(bytes, offset);
        var bmp = new byte[54];
        bmp[0] = (byte)'B';
        bmp[1] = (byte)'M';
        PutInt32(bmp, 18, 320);
        PutInt32(bmp, 22, -200);
        var acgf = new byte[80];
        acgf[0] = (byte)'A';
        acgf[1] = (byte)'C';
        acgf[2] = (byte)'G';
        acgf[3] = (byte)'F';
        PutInt32(acgf, 4, 1);
        PutInt32(acgf, 12, 56);
        PutInt32(acgf, 16, 56);
        PutInt32(acgf, 20, 56);
        PutInt32(acgf, 44, 640);
        PutInt32(acgf, 48, 360);
        var untaggedAcgf = (byte[])acgf.Clone();
        Array.Clear(untaggedAcgf, 0, 4);
        if (!LegacyImageMetadata.TryRead(bmp, out var bmpDimensions) ||
            bmpDimensions.Width != 320 || bmpDimensions.Height != 200 ||
            !LegacyImageMetadata.TryRead(acgf, out var acgfDimensions) ||
            acgfDimensions.Width != 640 || acgfDimensions.Height != 360 ||
            !LegacyImageMetadata.TryRead(untaggedAcgf, out var untaggedDimensions) ||
            untaggedDimensions.Width != 640 || untaggedDimensions.Height != 360 ||
            LegacyImageMetadata.TryRead(new byte[32], out _))
            throw new InvalidOperationException("Legacy BMP/ACGF image metadata probing differs from native container evidence.");

        var metricVm = new Sys4Vm
        {
            TextureDimensionsResolver = sourceId => sourceId == 777
                ? new LegacyImageDimensions(320, 200)
                : null
        };
        var metricTrace = metricVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1F9, "load-texture",
                new[] { Literal(777), Literal(5), Literal(-1) }),
            new Sys4Instruction(0x58, 0x208, "query-texture-metrics",
                new[] { Literal(5), new Sys4Argument(9, 0), new Sys4Argument(9, 1) }),
            new Sys4Instruction(0x74, 0x208, "query-missing-texture-metrics",
                new[] { Literal(6), new Sys4Argument(9, 2), new Sys4Argument(9, 3) }),
            new Sys4Instruction(0x90, 0x208, "query-invalid-texture-metrics",
                new[] { Literal(1000), new Sys4Argument(9, 4), new Sys4Argument(9, 5) }),
            new Sys4Instruction(0xAC, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xB0));
        if (metricTrace.StopReason != Sys4VmStopReason.Completed || metricTrace.ExecutedInstructionCount != 5 ||
            metricVm.RenderState.TextureMetricQueryCount != 3 ||
            metricVm.RenderState.MissingTextureMetricQueryCount != 1 ||
            metricVm.RenderState.InvalidTextureMetricQueryCount != 1 ||
            metricVm.EntryControlState.Progress != 7 ||
            !metricVm.RenderState.TryGetTexture(5, out var metricTexture) ||
            metricTexture.Width != 320 || metricTexture.Height != 200 ||
            !metricVm.TryGetLocalInteger(0, out var metricWidth) || metricWidth != 320 ||
            !metricVm.TryGetLocalInteger(1, out var metricHeight) || metricHeight != 200 ||
            !metricVm.TryGetLocalInteger(2, out var missingWidth) || missingWidth != 0 ||
            !metricVm.TryGetLocalInteger(3, out var missingHeight) || missingHeight != 0 ||
            !metricVm.TryGetLocalInteger(4, out var invalidWidth) || invalidWidth != 0 ||
            !metricVm.TryGetLocalInteger(5, out var invalidHeight) || invalidHeight != 0)
            throw new InvalidOperationException("Texture metric query differs from native loaded/missing/invalid behavior.");

        var sweepInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1F8, "create-texture", new[]
                { Literal(41), Literal(1), Literal(1), Literal(2) }),
            new Sys4Instruction(0x60, 0x1F8, "create-texture", new[]
                { Literal(42), Literal(1), Literal(1), Literal(2) }),
            new Sys4Instruction(0x84, 0x1F8, "create-texture", new[]
                { Literal(999), Literal(1), Literal(1), Literal(2) }),
            new Sys4Instruction(0xA8, 0x1F8, "create-texture", new[]
                { Literal(1000), Literal(1), Literal(1), Literal(2) }),
            new Sys4Instruction(0xCC, 0x23D, "release-transient-textures", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0xD0, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var sweepVm = new Sys4Vm();
        var sweepTrace = sweepVm.Run(new Sys4Script(header, sweepInstructions, 0xD4));
        if (sweepTrace.StopReason != Sys4VmStopReason.Completed || sweepTrace.ExecutedInstructionCount != 6 ||
            sweepTrace.TextureCreateCount != 4 || sweepTrace.TextureReleaseCount != 2 ||
            sweepTrace.TextureSweepCount != 1 || sweepTrace.TextureSweepVisitCount != 958 ||
            sweepTrace.ActiveTextureCount != 2 || !sweepVm.RenderState.TryGetTexture(41, out _) ||
            sweepVm.RenderState.TryGetTexture(42, out _) || sweepVm.RenderState.TryGetTexture(999, out _) ||
            !sweepVm.RenderState.TryGetTexture(1000, out _))
            throw new InvalidOperationException("Transient texture sweep boundaries or ownership release differ from native evidence.");

        var invalid = new[]
        {
            new Sys4Instruction(0x3C, 0x1F8, "create-texture", new[]
                { new Sys4Argument(2, 0), Literal(1), Literal(1), Literal(2) })
        };
        var invalidTrace = new Sys4Vm().Run(new Sys4Script(header, invalid, 0x60));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidTrace.ExecutedInstructionCount != 0 || invalidTrace.TextureCreateCount != 0)
            throw new InvalidOperationException("Renderer opcode accepted an unsupported operand type or mutated state on failure.");
    }

    private static void TestVmTransitionState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var hmodeBoundaryVm = new Sys4Vm();
        var hmodeBoundaryTrace = hmodeBoundaryVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x85, "commit-presentation-queues", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x21, "mode-5-transition",
                new[] { Literal(2), Literal(0x1E) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        var hmodeTransition = hmodeBoundaryVm.TransitionState.Current;
        if (hmodeBoundaryTrace.StopReason != Sys4VmStopReason.Completed ||
            hmodeBoundaryVm.RenderQueueCommitCount != 1 ||
            hmodeBoundaryVm.TransitionState.Opcode21Count != 1 || hmodeTransition == null ||
            hmodeTransition.Opcode != 0x21 || hmodeTransition.SourceId != 2 ||
            hmodeTransition.NativeMode != 5 || hmodeTransition.RawDuration != 0x1E ||
            hmodeTransition.DurationTicks != 0x1E || hmodeTransition.PixelStep != 16)
            throw new InvalidOperationException("HMODE presentation commit or mode-5 transition differs from native evidence.");

        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x22, "transition-from-color",
                new[] { Literal(1), Literal(0) }),
            new Sys4Instruction(0x50, 0x24, "transition-to-color",
                new[] { Literal(2), Literal(64) }),
            new Sys4Instruction(0x64, 0x25, "transition-between-images",
                new[] { Literal(3), Literal(4), Literal(1024) }),
            new Sys4Instruction(0x80, 0x238, "transition-field-238", new[] { Literal(700) }),
            new Sys4Instruction(0x8C, 0x24E, "transition-field-24e", new[] { Literal(0x10003) }),
            new Sys4Instruction(0x98, 0x21C, "transition-control-signal", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x9C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xA0));
        var request = vm.TransitionState.Current;
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 7 ||
            trace.TransitionCount != 3 || trace.AnimatedTransitionCount != 3 ||
            trace.ImmediateTransitionCount != 0 || vm.TransitionState.NativeControlFlags != 0x408 ||
            vm.TransitionState.Opcode22Count != 1 || vm.TransitionState.Opcode24Count != 1 ||
            vm.TransitionState.Opcode25Count != 1 || request == null || request.Opcode != 0x25 ||
            vm.TransitionState.Opcode238Count != 1 || vm.TransitionState.Opcode24ECount != 1 ||
            vm.TransitionState.Opcode21CCount != 1 || vm.TransitionState.NativeField55E04 != 0 ||
            vm.TransitionState.NativeField55E08 != 700 || vm.TransitionState.NativeField55E0C != 0x10003 ||
            request.SourceId != 3 || request.DestinationId != 4 || request.NativeMode != 4 ||
            request.RawDuration != 1024 || request.DurationTicks != 64 || request.PixelStep != 1 ||
            request.Immediate)
            throw new InvalidOperationException("Animated transition modes, operands, or duration normalization differ from native evidence.");

        var commitVm = new Sys4Vm();
        var commitTrace = commitVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1F8, "create-transition-target",
                new[] { Literal(2), Literal(1024), Literal(576), Literal(2) }),
            new Sys4Instruction(0x60, 0x20D, "bind-transition-target", new[] { Literal(2) }),
            new Sys4Instruction(0x6C, 0x20E, "clear-transition-target", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x70, 0x20C, "present-transition-target", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x74, 0x25, "commit-transition-target",
                new[] { Literal(1), Literal(2), Literal(8) }),
            new Sys4Instruction(0x90, 0x1FA, "release-transition-target", new[] { Literal(2) }),
            new Sys4Instruction(0x9C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xA0));
        if (commitTrace.StopReason != Sys4VmStopReason.Completed ||
            commitVm.RenderState.BackbufferCommitCount != 1 ||
            commitVm.RenderState.BackbufferCommitFailureCount != 0 ||
            commitVm.RenderState.CommittedBackbufferSnapshot == null ||
            commitVm.RenderState.CommittedBackbufferSnapshot.TextureId != 2 ||
            commitVm.RenderState.TextureCount != 0)
            throw new InvalidOperationException("Transition destination did not survive temporary target release.");

        var handoff = new Sys4RenderState();
        handoff.LoadTexture(0x51, 4, 0, 1024, 576);
        handoff.Draw(0, 4, 0, 0, 1024, 576, 0, 0);
        handoff.CreateTexture(2, 1024, 576, 2);
        handoff.BindRenderTarget(2);
        handoff.Present();
        if (!handoff.CommitRenderTargetToBackbuffer(2) || handoff.CommittedBackbufferSnapshot == null)
            throw new InvalidOperationException("Scenario handoff fixture could not commit FIELD destination.");
        handoff.PrepareScenarioSceneHandoff();
        if (handoff.TextureCount != 0 || handoff.LayerCount != 0 ||
            handoff.RenderTargetSnapshots.Count != 0 || handoff.CurrentRenderTargetId != null ||
            handoff.AtomicUpdateDepth != 0 || handoff.ScenarioHandoffResetCount != 1 ||
            handoff.CommittedBackbufferSnapshot == null || handoff.BackbufferCommitCount != 1)
            throw new InvalidOperationException("Scenario handoff did not retire live FIELD state while preserving committed pixels.");

        var zeroDuration = new Sys4TransitionState();
        zeroDuration.Begin(0x22, 7, -1, 0);
        if (zeroDuration.Current == null || zeroDuration.Current.DurationTicks != 1 ||
            zeroDuration.Current.PixelStep != 16 || zeroDuration.Current.NativeMode != 1)
            throw new InvalidOperationException("Zero-duration transition normalization differs from native timer behavior.");

        var suppressedVm = new Sys4Vm();
        suppressedVm.TransitionState.EffectsSuppressed = true;
        var suppressedTrace = suppressedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x24, "transition-to-color",
                new[] { Literal(9), Literal(5) }),
            new Sys4Instruction(0x50, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x54));
        var suppressed = suppressedVm.TransitionState.Current;
        if (suppressedTrace.StopReason != Sys4VmStopReason.Completed ||
            suppressedTrace.ImmediateTransitionCount != 1 || suppressed == null || !suppressed.Immediate ||
            suppressed.ImmediateSourceId != -1 || suppressed.ImmediateColor != 0x00ffffff ||
            suppressedVm.TransitionState.NativeControlFlags != 0)
            throw new InvalidOperationException("Suppressed transition fallback differs from native white-fill path.");

        var stripedVm = new Sys4Vm();
        var stripedTrace = stripedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x28, "striped-image-transition",
                new[] { Literal(2), Literal(15), Literal(64), Literal(0) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        var striped = stripedVm.TransitionState.Current;
        if (stripedTrace.StopReason != Sys4VmStopReason.Completed ||
            stripedVm.EntryControlState.Progress != 9 || stripedVm.TransitionState.Opcode28Count != 1 ||
            stripedVm.TransitionState.StripedTransitionSetupFailureCount != 0 || striped == null ||
            striped.Opcode != 0x28 || striped.SourceId != 2 || striped.NativeMode != 8 ||
            striped.RawDuration != 15 || striped.DurationTicks != 15 || striped.PixelStep != 64 ||
            striped.SegmentCount != 20 || striped.Immediate ||
            stripedVm.TransitionState.NativeControlFlags != 0x10)
            throw new InvalidOperationException("Striped transition setup, direction mapping, segmentation, or timer differs from native evidence.");

        var lifecycle = new Sys4TransitionState();
        if (!lifecycle.TryBeginStripedAnimated(2, 64, 0) || lifecycle.Current == null)
            throw new InvalidOperationException("Striped transition lifecycle could not start.");
        lifecycle.SetStripedDuration(3);
        if (!lifecycle.IsBlocking || !lifecycle.AdvanceTick() || !lifecycle.AdvanceTick() ||
            lifecycle.AdvanceTick() || lifecycle.IsBlocking || lifecycle.NativeControlFlags != 0 ||
            lifecycle.ElapsedTicks != 3 || lifecycle.CompletedTransitionCount != 1)
            throw new InvalidOperationException("Striped transition did not block, advance, and clear native flag 0x10.");

        var stripedImmediateVm = new Sys4Vm();
        stripedImmediateVm.TransitionState.SetNativeControlFlag(0x08000000u);
        var stripedImmediateTrace = stripedImmediateVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x28, "striped-image-transition",
                new[] { Literal(9), Literal(77), Literal(64), Literal(2) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        var stripedImmediate = stripedImmediateVm.TransitionState.Current;
        if (stripedImmediateTrace.StopReason != Sys4VmStopReason.Completed || stripedImmediate == null ||
            !stripedImmediate.Immediate || stripedImmediate.SourceId != 9 || stripedImmediate.NativeMode != 10 ||
            stripedImmediate.RawDuration != 0 || stripedImmediate.DurationTicks != 0 ||
            stripedImmediateVm.TransitionState.NativeControlFlags != 0x08000000u)
            throw new InvalidOperationException("Suppressed striped transition evaluated timer data or changed native control flags.");

        var stripedFailureVm = new Sys4Vm();
        var stripedFailureTrace = stripedFailureVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x28, "striped-image-transition",
                new[] { Literal(2), Literal(15), Literal(64), Literal(4) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (stripedFailureTrace.StopReason != Sys4VmStopReason.Completed ||
            stripedFailureVm.TransitionState.Opcode28Count != 1 ||
            stripedFailureVm.TransitionState.StripedTransitionSetupFailureCount != 1 ||
            stripedFailureVm.TransitionState.Current != null ||
            stripedFailureVm.TransitionState.NativeControlFlags != 0)
            throw new InvalidOperationException("Native mode-12 striped transition setup failure changed active transition state.");

        var stripedInvalidVm = new Sys4Vm();
        var stripedInvalidTrace = stripedInvalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x28, "striped-image-transition",
                new[] { Literal(2), Literal(15), Literal(64), Literal(5) })
        }, 0x60));
        if (stripedInvalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            stripedInvalidVm.EntryControlState.Progress != 9 ||
            stripedInvalidVm.TransitionState.Opcode28Count != 0 ||
            stripedInvalidVm.TransitionState.NativeControlFlags != 0)
            throw new InvalidOperationException("Out-of-range striped transition direction was accepted or mutated transition state.");
    }

    private static void TestVmTitleSystemOpcodeFamily(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(int index) => new(9, unchecked((uint)index));
        static Sys4Argument GlobalString(int index) => new(5, unchecked((uint)index));

        var vm = new Sys4Vm();
        vm.TransitionState.SetNativeControlFlag(0x200);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xB9, "play-bgm-once", new[] { Literal(0x24) }),
            new Sys4Instruction(0x48, 0xB4, "play-sound-effect", new[] { Literal(99), Literal(11) }),
            new Sys4Instruction(0x5C, 0x1BE, "query-sound-channel-playing", new[] { Local(0), Literal(11) }),
            new Sys4Instruction(0x70, 0x1BE, "query-sound-channel-playing", new[] { Local(1), Literal(12) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88));
        if (trace.StopReason != Sys4VmStopReason.Completed || vm.AudioState.BgmSoundId != 0x24 ||
            vm.AudioState.BgmLoopMode != 0 || vm.AudioState.BgmPlayRequestCount != 1 ||
            vm.AudioState.BgmBackendStartCount != 1 || vm.AudioState.ChannelPlayingQueryCount != 2 ||
            !vm.TryGetLocalInteger(0, out var playing) || playing != 1 ||
            !vm.TryGetLocalInteger(1, out var missing) || missing != 0 ||
            (vm.TransitionState.NativeControlFlags & 0x200) != 0)
            throw new InvalidOperationException("TITLE one-shot BGM or sound-channel query differs from native evidence.");

        var gated = new Sys4Vm();
        gated.AudioState.Play(99, 11);
        gated.AudioState.SoundControlAvailable = false;
        var gatedTrace = gated.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1BE, "query-sound-channel-playing", new[] { Local(0), Literal(11) }),
            new Sys4Instruction(0x50, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x54));
        if (gatedTrace.StopReason != Sys4VmStopReason.Completed ||
            !gated.TryGetLocalInteger(0, out var gatedResult) || gatedResult != 0)
            throw new InvalidOperationException("Unavailable native sound manager reported active channel.");

        var lookup = new Sys4Vm();
        lookup.SetGlobalString(1, "BIN");
        lookup.SetGlobalString(2, "SC????.BIN");
        var callbackCount = 0;
        lookup.HostMetadataLookup = (category, pattern, input) =>
        {
            if (category != "BIN" || pattern != "SC????.BIN" || input != 7)
                throw new InvalidOperationException("Host metadata lookup changed authored argument order.");
            callbackCount++;
            return 0x442C;
        };
        var lookupTrace = lookup.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x140, "host-metadata-lookup",
                new[] { Local(0), GlobalString(1), GlobalString(2), Literal(7) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (lookupTrace.StopReason != Sys4VmStopReason.Completed || callbackCount != 1 ||
            !lookup.TryGetLocalInteger(0, out var lookupResult) || lookupResult != 0x442C)
            throw new InvalidOperationException("AGE host command-8 metadata lookup contract changed.");

        var missingLookup = new Sys4Vm();
        missingLookup.SetGlobalString(1, "LABEL");
        missingLookup.SetGlobalString(2, "J");
        var missingLookupTrace = missingLookup.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x140, "host-metadata-lookup",
                new[] { Local(0), GlobalString(1), GlobalString(2), Literal(0) })
        }, 0x60));
        if (missingLookupTrace.StopReason != Sys4VmStopReason.InvalidOperand)
            throw new InvalidOperationException("Missing AGE host callback was silently guessed.");

        var terminate = new Sys4Vm();
        var terminateTrace = terminate.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1, "terminate-engine", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x55, "mov", new[] { Local(0), Literal(1) })
        }, 0x4C));
        if (terminateTrace.StopReason != Sys4VmStopReason.EngineTermination ||
            terminateTrace.ExecutedInstructionCount != 1 || !terminate.EngineTerminationRequested ||
            terminate.TryGetLocalInteger(0, out _))
            throw new InvalidOperationException("Native control exception 1 did not terminate engine execution.");
    }

    private static void TestVmAudioState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xB4, "play-sound-effect", new[] { Literal(100), Literal(2) }),
            new Sys4Instruction(0x50, 0xB5, "restart-sound-channel", new[] { Literal(2) }),
            new Sys4Instruction(0x5C, 0xB4, "play-sound-effect", new[] { Literal(200), Literal(2) }),
            new Sys4Instruction(0x70, 0xB6, "stop-sound-channel", new[] { Literal(2) }),
            new Sys4Instruction(0x7C, 0xB5, "restart-sound-channel", new[] { Literal(2) }),
            new Sys4Instruction(0x88, 0xB6, "stop-sound-channel", new[] { Literal(13) }),
            new Sys4Instruction(0x94, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x98));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 7 ||
            trace.SoundPlayCount != 2 || trace.SoundRestartCount != 1 || trace.SoundStopCount != 1 ||
            trace.ActiveSoundChannelCount != 0 || trace.IgnoredSoundControlCount != 2 ||
            vm.AudioState.TryGetChannel(2, out _))
            throw new InvalidOperationException("Sound channel replace, restart, stop, or ignored-control behavior differs from native evidence.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xB4, "play-sound-effect", new[] { Literal(1), Literal(13) })
        }, 0x50));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidTrace.ExecutedInstructionCount != 0 || invalidTrace.SoundPlayCount != 0)
            throw new InvalidOperationException("Unsafe sound channel was accepted by play operation.");

        var loopingVm = new Sys4Vm();
        loopingVm.AudioState.Play(115, 9);
        if (!loopingVm.AudioState.MarkPendingBackendState(9))
            throw new InvalidOperationException("Synthetic sound channel pending state was not installed.");
        var loopingTrace = loopingVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xBA, "restart-sound-channel-looping", new[] { Literal(9) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (loopingTrace.StopReason != Sys4VmStopReason.Completed ||
            loopingVm.EntryControlState.Progress != 3 ||
            loopingVm.AudioState.RestartCount != 1 || loopingVm.AudioState.LoopRestartCount != 1 ||
            loopingVm.AudioState.PendingBackendClearCount != 1 ||
            loopingVm.AudioState.LastRestartChannel != 9 || loopingVm.AudioState.LastRestartLoopMode != 1 ||
            !loopingVm.AudioState.TryGetChannel(9, out var loopingChannel) ||
            loopingChannel.SoundId != 115 || !loopingChannel.IsPlaying || loopingChannel.LoopMode != 1 ||
            loopingChannel.HasPendingBackendState)
            throw new InvalidOperationException("Looping sound restart differs from native 0x0BA helper contract.");

        var unavailableVm = new Sys4Vm();
        unavailableVm.AudioState.Play(115, 9);
        unavailableVm.AudioState.SoundControlAvailable = false;
        var unavailableTrace = unavailableVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xBA, "restart-sound-channel-looping", new[] { Literal(9) }),
            new Sys4Instruction(0x48, 0xBA, "restart-sound-channel-looping", new[] { Literal(12) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (unavailableTrace.StopReason != Sys4VmStopReason.Completed ||
            unavailableVm.AudioState.RestartCount != 0 || unavailableVm.AudioState.LoopRestartCount != 0 ||
            unavailableVm.AudioState.IgnoredControlCount != 2)
            throw new InvalidOperationException("Unavailable or missing looping sound control was not ignored.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xBA, "restart-sound-channel-looping", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 || malformedVm.AudioState.RestartCount != 0)
            throw new InvalidOperationException("Malformed looping sound restart mutated audio state.");
    }

    private static void TestVmBgmPlaybackPolicy(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4VmTrace RunPlay(Sys4Vm vm, Sys4Header scriptHeader, int soundId) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0xBF, "play-bgm", new[] { Literal(soundId) }),
                new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x4C));

        var vm = new Sys4Vm();
        vm.TransitionState.SetNativeControlFlag(0x200);
        vm.AudioState.KeepMusicVolume = 1;
        var trace = RunPlay(vm, header, 5);
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 2 ||
            vm.EntryControlState.Progress != 3 || (vm.TransitionState.NativeControlFlags & 0x200) != 0 ||
            vm.AudioState.BgmPlayRequestCount != 1 || vm.AudioState.BgmBackendStartCount != 1 ||
            vm.AudioState.BgmReuseCount != 0 || vm.AudioState.BgmSoundId != 5 ||
            vm.AudioState.BgmLoopMode != 1 || vm.AudioState.LastBgmFadeAdvanceTicks != 100 ||
            vm.AudioState.BgmFadeProgress != 100 || vm.AudioState.BgmFadeCompletionCount != 1 ||
            vm.AudioState.BgmVolumeApplyCount != 1 || vm.AudioState.LastBgmAppliedVolume != 5000)
            throw new InvalidOperationException("BGM play, fade completion, or default voice-fade volume differs from native evidence.");

        RunPlay(vm, header, 5);
        if (vm.AudioState.BgmPlayRequestCount != 2 || vm.AudioState.BgmBackendStartCount != 1 ||
            vm.AudioState.BgmReuseCount != 1 || vm.AudioState.BgmVolumeApplyCount != 2)
            throw new InvalidOperationException("Repeated matching BGM request did not preserve native backend reuse behavior.");

        var keepDisabled = new Sys4Vm();
        keepDisabled.AudioState.KeepMusicVolume = 0;
        RunPlay(keepDisabled, header, 6);
        var fadeDisabled = new Sys4Vm();
        fadeDisabled.AudioState.KeepMusicVolume = 1;
        fadeDisabled.AudioState.MusicFadeOnVoicePlaying = 0;
        RunPlay(fadeDisabled, header, 6);
        var voiceActive = new Sys4Vm();
        voiceActive.AudioState.KeepMusicVolume = 1;
        voiceActive.VoiceTextPlaybackState.SetActivityFields(0, 1);
        RunPlay(voiceActive, header, 6);
        if (keepDisabled.AudioState.BgmVolumeApplyCount != 0 ||
            fadeDisabled.AudioState.BgmVolumeApplyCount != 0 ||
            voiceActive.AudioState.BgmVolumeApplyCount != 0)
            throw new InvalidOperationException("BGM conditional volume policy applied outside its three native gates.");
    }

    private static void TestVmBgmVolumeFade(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4VmTrace RunFade(Sys4Vm vm, Sys4Header scriptHeader, int target, int duration) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0xC2, "fade-bgm-volume",
                    new[] { Literal(target), Literal(duration) }),
                new Sys4Instruction(0x50, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x54));

        var shortFade = new Sys4Vm();
        var shortTrace = RunFade(shortFade, header, 35, 999);
        if (shortTrace.StopReason != Sys4VmStopReason.Completed || shortTrace.ExecutedInstructionCount != 2 ||
            shortFade.EntryControlState.Progress != 5 || shortFade.AudioState.BgmFadeRequestCount != 1 ||
            shortFade.AudioState.BgmFadeTargetVolume != 35 || shortFade.AudioState.BgmFadeRawDuration != 999 ||
            shortFade.AudioState.BgmFadeDurationTicks != 99 || shortFade.AudioState.BgmFadeStep != 10 ||
            shortFade.AudioState.BgmFadeProgress != 0 || shortFade.AudioState.BgmFadeCompletionCount != 0 ||
            shortFade.TransitionState.NativeControlFlags != 0x200)
            throw new InvalidOperationException("Short BGM volume fade normalization differs from native evidence.");

        var longFade = new Sys4Vm();
        RunFade(longFade, header, 0, 1000);
        if (longFade.AudioState.BgmFadeDurationTicks != 10 || longFade.AudioState.BgmFadeStep != 1 ||
            longFade.AudioState.BgmFadeTargetVolume != 0 || longFade.TransitionState.NativeControlFlags != 0x200)
            throw new InvalidOperationException("Long BGM volume fade normalization differs at native threshold.");

        var negativeFade = new Sys4Vm();
        RunFade(negativeFade, header, 10, -25);
        if (negativeFade.AudioState.BgmFadeDurationTicks != -2 || negativeFade.AudioState.BgmFadeStep != 10)
            throw new InvalidOperationException("Signed BGM volume fade division differs from native truncation.");

        var suppressed = new Sys4Vm();
        suppressed.TransitionState.SetNativeControlFlag(0x08000000u);
        RunFade(suppressed, header, 60, 7);
        if (suppressed.AudioState.BgmFadeRequestCount != 1 ||
            suppressed.AudioState.BgmFadeForcedCompletionCount != 1 ||
            suppressed.AudioState.BgmFadeDurationTicks != 7 || suppressed.AudioState.BgmFadeStep != 7 ||
            suppressed.AudioState.LastBgmFadeAdvanceTicks != 100 || suppressed.AudioState.BgmFadeProgress != 100 ||
            suppressed.AudioState.BgmFadeCompletionCount != 1 ||
            suppressed.TransitionState.NativeControlFlags != 0x08000000u)
            throw new InvalidOperationException("Suppressed BGM volume fade did not force native completion.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC2, "fade-bgm-volume", new[] { Literal(1) })
        }, 0x48));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.AudioState.BgmFadeRequestCount != 0)
            throw new InvalidOperationException("Malformed BGM volume fade mutated audio state.");
    }

    private static void TestVmVoiceTextPlaybackReset(Sys4Header header)
    {
        static Sys4VmTrace RunReset(Sys4Vm vm, Sys4Header scriptHeader) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0x1BC, "reset-voice-text-playback", Array.Empty<Sys4Argument>()),
                new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x44));

        var empty = new Sys4Vm();
        empty.VoiceTextPlaybackState.SetNativeFields(0, 11, 22, 33, 44);
        var emptyTrace = RunReset(empty, header);
        if (emptyTrace.StopReason != Sys4VmStopReason.Completed || emptyTrace.ExecutedInstructionCount != 2 ||
            empty.EntryControlState.Progress != 1 || empty.VoiceTextPlaybackState.ResetCount != 1 ||
            empty.VoiceTextPlaybackState.Channel12CleanupRequestCount != 0 ||
            empty.VoiceTextPlaybackState.Channel12CleanupCount != 0 ||
            empty.VoiceTextPlaybackState.NativeField14908 != 0 ||
            empty.VoiceTextPlaybackState.NativeField14934 != 0 ||
            empty.VoiceTextPlaybackState.NativeField7209C != 0 ||
            empty.VoiceTextPlaybackState.NativeField720A0 != 0 ||
            empty.VoiceTextPlaybackState.NativeField7208C != 0 || empty.AudioState.StopCount != 0)
            throw new InvalidOperationException("Empty voice/text playback reset differs from native evidence.");

        var occupied = new Sys4Vm();
        occupied.AudioState.Play(77, 12);
        occupied.VoiceTextPlaybackState.SetNativeFields(99, -1, 2, 3, 4);
        var occupiedTrace = RunReset(occupied, header);
        if (occupiedTrace.StopReason != Sys4VmStopReason.Completed || occupiedTrace.ExecutedInstructionCount != 2 ||
            occupied.EntryControlState.Progress != 1 || occupied.VoiceTextPlaybackState.ResetCount != 1 ||
            occupied.VoiceTextPlaybackState.Channel12CleanupRequestCount != 1 ||
            occupied.VoiceTextPlaybackState.Channel12CleanupCount != 1 ||
            occupied.VoiceTextPlaybackState.NativeField14908 != 99 ||
            occupied.VoiceTextPlaybackState.NativeField14934 != 0 ||
            occupied.VoiceTextPlaybackState.NativeField7209C != 0 ||
            occupied.VoiceTextPlaybackState.NativeField720A0 != 0 ||
            occupied.VoiceTextPlaybackState.NativeField7208C != 0 ||
            occupied.AudioState.StopCount != 1 || occupied.AudioState.TryGetChannel(12, out _))
            throw new InvalidOperationException("Occupied voice/text playback reset or channel-12 cleanup differs from native evidence.");
    }

    private static void TestVmVoicePlaybackActivityGate(Sys4Header header)
    {
        static Sys4Vm RunGate(Sys4Header scriptHeader, int source, int target)
        {
            var vm = new Sys4Vm();
            vm.VoiceTextPlaybackState.SetActivityFields(source, target);
            var trace = vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0x1BF, "update-voice-playback-activity", Array.Empty<Sys4Argument>()),
                new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x44));
            if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 2 ||
                vm.EntryControlState.Progress != 1 || vm.VoiceTextPlaybackState.ActivityGateCount != 1)
                throw new InvalidOperationException("Voice-playback activity gate execution differs from native evidence.");
            return vm;
        }

        var inactive = RunGate(header, 0, 9);
        var active = RunGate(header, 1, 9);
        var clear = RunGate(header, 0x10000, 9);
        var clearActive = RunGate(header, 0x10001, 9);
        if (inactive.VoiceTextPlaybackState.NativeField72098 != 0 ||
            inactive.VoiceTextPlaybackState.NativeField72094 != 1 ||
            inactive.VoiceTextPlaybackState.ActivityTargetWriteCount != 1 ||
            active.VoiceTextPlaybackState.NativeField72098 != 1 ||
            active.VoiceTextPlaybackState.NativeField72094 != 9 ||
            active.VoiceTextPlaybackState.ActivityTargetPreserveCount != 1 ||
            clear.VoiceTextPlaybackState.NativeField72098 != 0 ||
            clear.VoiceTextPlaybackState.NativeField72094 != 1 ||
            clear.VoiceTextPlaybackState.ActivityWholeFieldClearCount != 1 ||
            clear.VoiceTextPlaybackState.ActivityTargetWriteCount != 1 ||
            clearActive.VoiceTextPlaybackState.NativeField72098 != 0 ||
            clearActive.VoiceTextPlaybackState.NativeField72094 != 1 ||
            clearActive.VoiceTextPlaybackState.ActivityWholeFieldClearCount != 1 ||
            clearActive.VoiceTextPlaybackState.ActivityTargetWriteCount != 1)
            throw new InvalidOperationException("Voice-playback activity source-bit clearing or target preserve/write behavior differs from native evidence.");
    }

    private static void TestVmVoiceActivitySource(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1CF, "set-voice-activity-source", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0x1CF, "set-voice-activity-source", new[] { Literal(1) }),
            new Sys4Instruction(0x54, 0x1CF, "set-voice-activity-source", new[] { Literal(int.MinValue) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 4 ||
            vm.EntryControlState.Progress != 3 || vm.VoiceTextPlaybackState.NativeField72098SetCount != 3 ||
            vm.VoiceTextPlaybackState.NativeField72098 != int.MinValue ||
            vm.VoiceTextPlaybackState.ActivityGateCount != 0)
            throw new InvalidOperationException("Voice activity source setter differs from native raw-write behavior.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1CF, "set-voice-activity-source", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.VoiceTextPlaybackState.NativeField72098SetCount != 0)
            throw new InvalidOperationException("Malformed voice activity source setter mutated state.");
    }

    private static void TestVmVoicePlayback(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4VmTrace RunVoice(Sys4Vm vm, Sys4Header scriptHeader, int voiceId) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0xC4, "play-voice",
                    new[] { new Sys4Argument(0, unchecked((uint)voiceId)) }),
                new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x4C));

        var direct = new Sys4Vm();
        direct.DisplaySlotState.SetCurrentChannel(3);
        direct.DisplaySlotState.SetPending(3, true);
        direct.VoiceTextPlaybackState.SetNativeFields(0, 1, 91, 17, 0);
        direct.VoiceTextPlaybackState.SetActivityFields(0, 9);
        direct.VoiceTextPlaybackState.NativeFieldA5050 = 77;
        var directTrace = RunVoice(direct, header, 59);
        if (directTrace.StopReason != Sys4VmStopReason.Completed || directTrace.ExecutedInstructionCount != 2 ||
            direct.EntryControlState.Progress != 3 || direct.VoiceTextPlaybackState.VoiceRequestCount != 1 ||
            direct.VoiceTextPlaybackState.NativeField14934 != 0x10001 ||
            direct.VoiceTextPlaybackState.VoiceSourceHighBitSetCount != 1 ||
            direct.VoiceTextPlaybackState.VoiceFadeActivationCount != 1 ||
            direct.VoiceTextPlaybackState.NativeField72090 != 77 ||
            direct.VoiceTextPlaybackState.NativeField72094 != 0 ||
            direct.VoiceTextPlaybackState.NativeField7209C != 0 ||
            direct.VoiceTextPlaybackState.NativeField720A0 != 0 ||
            direct.VoiceTextPlaybackState.VoiceDirectPlayCount != 1 ||
            direct.AudioState.VoicePlayRequestCount != 1 || direct.AudioState.VoiceBackendStartCount != 1 ||
            direct.AudioState.VoiceSoundId != 59 || direct.AudioState.VoiceLoopMode != 0 ||
            direct.AudioState.VoiceFadeRequestCount != 1 || direct.AudioState.LastVoiceFadeTargetVolume != 5000 ||
            direct.TransitionState.NativeControlFlags != 0x4000 ||
            direct.DisplaySlotState.VoiceEventRequestCount != 1 ||
            direct.DisplaySlotState.LatestVoiceEvent?.Channel != 3 ||
            direct.DisplaySlotState.LatestVoiceEvent?.EventCode != 0x40000001u ||
            direct.DisplaySlotState.LatestVoiceEvent?.VoiceId != 59 || direct.DisplaySlotState.IsPending(3))
            throw new InvalidOperationException("Direct voice playback, fade, or pending event differs from native evidence.");

        var skipped = new Sys4Vm();
        skipped.TransitionState.SetNativeControlFlag(0x08000000);
        skipped.VoiceTextPlaybackState.SetNativeFields(0, 0x10001, 0, 4, 0);
        skipped.VoiceTextPlaybackState.SetActivityFields(1, 9);
        skipped.VoiceTextPlaybackState.NativeField14914 = 1;
        var skippedTrace = skipped.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1BB, "set-tb", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0xC4, "play-voice", new[] { Literal(-2) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (skippedTrace.StopReason != Sys4VmStopReason.Completed ||
            skipped.VoiceTextPlaybackState.NativeField14934 != 0 ||
            skipped.VoiceTextPlaybackState.VoiceSourceWholeClearCount != 1 ||
            skipped.VoiceTextPlaybackState.NativeField7209C != -2 ||
            skipped.VoiceTextPlaybackState.VoicePendingStoreCount != 1 ||
            skipped.VoiceTextPlaybackState.VoiceDirectPlayCount != 0 ||
            skipped.AudioState.VoicePlayRequestCount != 0 || skipped.AudioState.VoiceFadeRequestCount != 0 ||
            skipped.DisplaySlotState.VoiceEventRequestCount != 0 ||
            skipped.VoiceTextPlaybackState.NativeField7208C != 1 ||
            skipped.VoiceTextPlaybackState.VoiceAutoMessageMarkCount != 1)
            throw new InvalidOperationException("Skipped or TB-gated voice playback differs from native evidence.");

        var noBackend = new Sys4Vm();
        noBackend.AudioState.VoiceBackendAvailable = false;
        noBackend.AudioState.VoiceFadeBackendAvailable = false;
        RunVoice(noBackend, header, 7);
        if (noBackend.AudioState.VoicePlayRequestCount != 1 || noBackend.AudioState.VoiceBackendStartCount != 0 ||
            noBackend.AudioState.VoiceIgnoredBackendCount != 1 || noBackend.AudioState.VoiceFadeRequestCount != 0)
            throw new InvalidOperationException("Unavailable voice backend branch differs from native helper.");

        var fadeDisabled = new Sys4Vm();
        fadeDisabled.AudioState.MusicFadeOnVoicePlaying = 0;
        RunVoice(fadeDisabled, header, 8);
        var fadeBusy = new Sys4Vm();
        fadeBusy.TransitionState.SetNativeControlFlag(0x200);
        RunVoice(fadeBusy, header, 9);
        if (fadeDisabled.AudioState.VoiceFadeRequestCount != 0 || fadeBusy.AudioState.VoiceFadeRequestCount != 0)
            throw new InvalidOperationException("Voice fade setting or active-fade gate differs from native evidence.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC4, "play-voice", new[] { new Sys4Argument(2, 0) })
        }, 0x48));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.EntryControlState.Progress != 3 || invalid.VoiceTextPlaybackState.VoiceRequestCount != 0)
            throw new InvalidOperationException("Invalid voice operand mutated playback state.");

        var malformed = new Sys4Vm();
        var malformedTrace = malformed.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC4, "play-voice", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformed.EntryControlState.Progress != 0 || malformed.VoiceTextPlaybackState.VoiceRequestCount != 0)
            throw new InvalidOperationException("Malformed voice opcode mutated state.");
    }

    private static void TestVmDisplaySlotState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Global(uint index) => new(3, index);

        var vm = new Sys4Vm();
        vm.DisplaySlotState.SetCurrentChannel(4);
        vm.DisplaySlotState.SetPending(4, true);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { Global(0x306D), Literal(17) }),
            new Sys4Instruction(0x50, 0x55, "mov", new[] { Global(0x306F), Literal(29) }),
            new Sys4Instruction(0x64, 0x1D2, "set-display-slot", new[] { Literal(2), Global(0x306D) }),
            new Sys4Instruction(0x78, 0x1D2, "set-display-slot", new[] { Literal(3), Global(0x306F) }),
            new Sys4Instruction(0x8C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x90));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 5 ||
            vm.EntryControlState.Progress != 5 || vm.DisplaySlotState.RequestCount != 2 ||
            vm.DisplaySlotState.PendingClearCount != 1 || vm.DisplaySlotState.GatedSkipCount != 0 ||
            vm.DisplaySlotState.Events.Count != 2 || vm.DisplaySlotState.Events[0].Channel != 4 ||
            vm.DisplaySlotState.Events[0].EventCode != 0x20000001u ||
            vm.DisplaySlotState.Events[0].Slot != 2 || vm.DisplaySlotState.Events[0].Value != 17 ||
            vm.DisplaySlotState.Events[1].EventCode != 0x20000000u ||
            vm.DisplaySlotState.Events[1].Slot != 3 || vm.DisplaySlotState.Events[1].Value != 29 ||
            vm.DisplaySlotState.IsPending(4) ||
            !vm.DisplaySlotState.TryGetRequestedValue(2, out var slot2) || slot2 != 17 ||
            !vm.DisplaySlotState.TryGetRequestedValue(3, out var slot3) || slot3 != 29)
            throw new InvalidOperationException("Display-slot queue or pending-latch behavior differs from native evidence.");

        var gated = new Sys4Vm();
        var gatedTrace = gated.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1BB, "set-tb", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0x1D2, "set-display-slot",
                new[] { new Sys4Argument(2, 0), new Sys4Argument(2, 0) }),
            new Sys4Instruction(0x5C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x60));
        if (gatedTrace.StopReason != Sys4VmStopReason.Completed || gatedTrace.ExecutedInstructionCount != 3 ||
            gated.EntryControlState.Progress != 5 || gated.DisplaySlotState.RequestCount != 0 ||
            gated.DisplaySlotState.GatedSkipCount != 1)
            throw new InvalidOperationException("TB-gated display-slot call evaluated operands or mutated queue.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1D2, "set-display-slot", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.EntryControlState.Progress != 0 || invalid.DisplaySlotState.RequestCount != 0)
            throw new InvalidOperationException("Malformed display-slot call mutated state.");

        var invalidValue = new Sys4Vm();
        var invalidValueTrace = invalidValue.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1D2, "set-display-slot",
                new[] { Literal(2), new Sys4Argument(2, 0) })
        }, 0x50));
        if (invalidValueTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidValue.EntryControlState.Progress != 5 || invalidValue.DisplaySlotState.RequestCount != 0)
            throw new InvalidOperationException("Invalid display-slot value did not fail before slot read and queue mutation.");
    }

    private static void TestVmChannelFields(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint index) => new(9, index);

        var vm = new Sys4Vm();
        vm.DisplaySlotState.SetCurrentChannel(4);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { Local(0), Literal(40) }),
            new Sys4Instruction(0x50, 0x7A, "set-channel-fields",
                new[] { Literal(0), Local(0), Literal(28) }),
            new Sys4Instruction(0x6C, 0x7A, "set-channel-fields",
                new[] { Literal(1), Literal(-7), Literal(int.MinValue) }),
            new Sys4Instruction(0x88, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x8C));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 4 ||
            vm.EntryControlState.Progress != 7 || vm.DisplaySlotState.ChannelFieldWriteCount != 2 ||
            vm.DisplaySlotState.LastChannelFieldWrite != 1 ||
            !vm.DisplaySlotState.TryGetChannelFields(4, out var current) ||
            current.NativeFieldMinus10 != 40 || current.NativeFieldMinus0C != 28 ||
            !vm.DisplaySlotState.TryGetChannelFields(1, out var direct) ||
            direct.NativeFieldMinus10 != -7 || direct.NativeFieldMinus0C != int.MinValue)
            throw new InvalidOperationException("Channel field writes differ from native current/direct-channel behavior.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7A, "set-channel-fields",
                new[] { Literal(1), Literal(2), new Sys4Argument(2, 0) })
        }, 0x58));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.EntryControlState.Progress != 7 || invalid.DisplaySlotState.ChannelFieldWriteCount != 0)
            throw new InvalidOperationException("Channel field opcode did not evaluate operand three first without mutation.");

        var malformed = new Sys4Vm();
        var malformedTrace = malformed.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7A, "set-channel-fields", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformed.EntryControlState.Progress != 0 || malformed.DisplaySlotState.ChannelFieldWriteCount != 0)
            throw new InvalidOperationException("Malformed channel field opcode mutated state.");
    }

    private static void TestVmMessageWait(Sys4Header header)
    {
        static Sys4VmTrace RunWait(Sys4Vm vm, Sys4Header scriptHeader, int value) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0x72, "wait-for-input",
                    new[] { new Sys4Argument(0, unchecked((uint)value)) }),
                new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x4C));

        var normal = new Sys4Vm();
        normal.VoiceTextPlaybackState.SetNativeFields(0, 0, 91, 17, 0);
        var normalTrace = RunWait(normal, header, 7);
        if (normalTrace.StopReason != Sys4VmStopReason.Completed || normalTrace.ExecutedInstructionCount != 2 ||
            normal.EntryControlState.Progress != 3 || normal.TextState.MessageWaitCount != 1 ||
            normal.TextState.LastMessageWaitValue != 7 || normal.TextState.MessageInputResetCount != 1 ||
            normal.TextState.MessageWindowInitializeCount != 1 ||
            normal.VoiceTextPlaybackState.PendingPlaybackCompletionCount != 1 ||
            normal.VoiceTextPlaybackState.NativeField7209C != 0 ||
            normal.TextState.NativeField7207C != 0 ||
            normal.TransitionState.NativeControlFlags != 0xC0000000u)
            throw new InvalidOperationException("Normal message wait initialization differs from native evidence.");

        var skipped = new Sys4Vm();
        skipped.TextState.ReadTextSkipEnabled = true;
        skipped.TextState.ReadTextSkipMatchesCurrentBlock = true;
        var skippedTrace = RunWait(skipped, header, 3);
        if (skippedTrace.StopReason != Sys4VmStopReason.Completed || skipped.TextState.NativeField7207C != 1 ||
            skipped.TransitionState.NativeControlFlags != 0x08000000u ||
            skipped.TextState.MessageInputResetCount != 0 || skipped.TextState.MessageWindowInitializeCount != 0 ||
            skipped.TextState.TextSkipCompletionCount != 1)
            throw new InvalidOperationException("Read-text-skip message wait branch differs from native evidence.");

        var forced = new Sys4Vm();
        forced.TextState.NativeField13DC = 1;
        forced.TransitionState.SetNativeControlFlag(0x08000000);
        forced.VoiceTextPlaybackState.SetNativeFields(0, 0, 44, 55, 0);
        RunWait(forced, header, 2);
        if (forced.TransitionState.NativeControlFlags != 0x08000000u ||
            forced.VoiceTextPlaybackState.NativeField7209C != 44 ||
            forced.VoiceTextPlaybackState.PendingPlaybackCompletionCount != 0 ||
            forced.TextState.MessageWindowInitializeCount != 0 ||
            forced.TextState.TextSkipCompletionCount != 1)
            throw new InvalidOperationException("Forced-advance message wait input gate differs from native evidence.");

        var automatic = new Sys4Vm();
        automatic.TextState.AutoMessageEnabled = true;
        automatic.TextState.AutoMessageTime = 240;
        RunWait(automatic, header, 1);
        if (automatic.TextState.AutoMessageScheduleCount != 1 || automatic.TextState.AutoMessageDelay != 240)
            throw new InvalidOperationException("Automatic-message wait scheduling differs from native evidence.");

        var interactive = new Sys4Vm { InteractiveMessageWaits = true, MessageWindowAlpha = 8 };
        interactive.TextState.SetFontSize(18);
        interactive.TextState.SetColor(false, 0x123456);
        interactive.TextState.EmitText(0, "interactive-line");
        var pendingTrace = RunWait(interactive, header, 9);
        var pendingModel = Sys4MessagePresentationModel.From(interactive.TextState,
            interactive.MessageWindowAlpha);
        var idleTrace = interactive.StepFrame();
        interactive.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            100, 100, 0, 1u << 6));
        var acknowledgedTrace = interactive.StepFrame();
        if (pendingTrace.StopReason != Sys4VmStopReason.Waiting || pendingTrace.StopOpcode != 0x72 ||
            pendingTrace.FrameExecutedInstructionCount != 1 ||
            idleTrace.StopReason != Sys4VmStopReason.Waiting || idleTrace.FrameExecutedInstructionCount != 0 ||
            acknowledgedTrace.StopReason != Sys4VmStopReason.Completed ||
            interactive.TextState.MessageAcknowledgementPending ||
            interactive.TextState.MessageAcknowledgementPendingCount != 1 ||
            interactive.TextState.MessageAcknowledgementCount != 1 ||
            interactive.InputState.TriggeredActionMask != 0 || !pendingModel.Visible ||
            pendingModel.Text != "interactive-line" || pendingModel.X != 93 || pendingModel.Y != 434 ||
            pendingModel.Width != 838 || pendingModel.Height != 112 || pendingModel.FontSize != 25 ||
            pendingModel.NameX != 93 || pendingModel.NameY != 385 || pendingModel.NameWidth != 108 ||
            pendingModel.NameHeight != 43 || pendingModel.ControlsX != 769 || pendingModel.ControlsY != 405 ||
            pendingModel.ControlWidth != 29 || pendingModel.ControlHeight != 25 || pendingModel.SpeakerName != "" ||
            pendingModel.TextRed != 0x12 || pendingModel.TextGreen != 0x34 || pendingModel.TextBlue != 0x56 ||
            pendingModel.WindowAlpha != 120 ||
            Sys4MessagePresentationModel.From(interactive.TextState, interactive.MessageWindowAlpha).Visible)
            throw new InvalidOperationException("Interactive message acknowledgement lifecycle differs.");

        interactive.TextState.BeginBlock(9);
        interactive.TextState.EmitText(9, "");
        interactive.TextState.EmitText(0, "spoken-line");
        var speakerNames = new Dictionary<int, string> { [5] = "Leguna" };
        var speakerModel = Sys4MessagePresentationModel.From(interactive.TextState,
            interactive.MessageWindowAlpha,
            Sys4SpeakerNameResolver.ResolveCurrentBlock(interactive.TextState, 5, speakerNames));
        interactive.TextState.BeginBlock(0);
        interactive.TextState.EmitText(0, "narration");
        if (speakerModel.SpeakerName != "Leguna" ||
            Sys4SpeakerNameResolver.ResolveCurrentBlock(interactive.TextState, 5, speakerNames) != "" ||
            Sys4SpeakerNameResolver.ResolveCurrentBlock(interactive.TextState, 99, speakerNames) != "")
            throw new InvalidOperationException("Evidence-backed speaker-name resolution differs.");
    }

    private static void TestVmRecoveredNativeContracts(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument FloatLiteral(float value) =>
            new(1, unchecked((uint)BitConverter.SingleToInt32Bits(value)));
        var vm = new Sys4Vm
        {
            NativeMediaClockAvailable = true,
            NativeMediaPositionMilliseconds = 321
        };
        vm.RenderState.LoadTexture(0xAAAA, 19, -1);
        vm.FieldRenderState.LoadTexture(0xBBBB, 7, -1);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x24B, "derive-field-texture-mask",
                new[] { Literal(7), Literal(19) }),
            new Sys4Instruction(0x50, 0x24C, "set-field-texture-color-key",
                new[] { Literal(7), Literal(0x123456) }),
            new Sys4Instruction(0x64, 0x2CA, "query-media-position-ms",
                new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x70, 0x2CB, "set-native-field-4bd4",
                new[] { Literal(73) }),
            new Sys4Instruction(0x7C, 0x2D4, "float-fmod",
                new[] { new Sys4Argument(10, 1), FloatLiteral(5.75f), FloatLiteral(2f) }),
            new Sys4Instruction(0x98, 0x2D6, "integer-to-float",
                new[] { new Sys4Argument(10, 2), Literal(16777217) }),
            new Sys4Instruction(0xAC, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xB0));

        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 7 ||
            vm.FieldRenderState.TextureMaskDerivationCount != 1 ||
            vm.FieldRenderState.LastMaskFieldSlot != 7 || vm.FieldRenderState.LastMaskSourceTextureId != 19 ||
            vm.FieldRenderState.TextureColorKeyWriteCount != 1 ||
            !vm.FieldRenderState.Textures.TryGetValue(7, out var texture) ||
            texture.NativeColorKey != 0xFF123456u ||
            !vm.TryGetLocalInteger(0, out var mediaPosition) || mediaPosition != 321 ||
            vm.NativeMediaPositionQueryCount != 1 || vm.NativeField4BD4 != 73 ||
            vm.NativeField4BD4WriteCount != 1 ||
            !vm.TryGetLocalFloat(1, out var remainder) || remainder != 1.75f ||
            !vm.TryGetLocalFloat(2, out var converted) || converted != 16777216f ||
            vm.EntryControlState.Progress != 5)
            throw new InvalidOperationException("Recovered native opcode family contract differs.");
    }

    private static void TestVmFieldRenderState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var command13AVm = new Sys4Vm();
        var command13ATrace = command13AVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x13A, "set-field-command-slot-13a",
                new[] { Literal(0), Literal(64), Literal(768), Literal(261), Literal(10), Literal(12) }),
            new Sys4Instruction(0x70, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x74));
        if (command13ATrace.StopReason != Sys4VmStopReason.Completed ||
            command13ATrace.ExecutedInstructionCount != 2 ||
            command13AVm.FieldRenderState.Command13ACount != 1 ||
            !command13AVm.FieldRenderState.Commands13A.TryGetValue(0, out var command13A) ||
            command13A.First != 64 || command13A.Second != 768 || command13A.Third != 261 ||
            command13A.Fourth != 10 || command13A.Fifth != 12 || command13A.Sixth != 0 ||
            command13A.Seventh != 0)
            throw new InvalidOperationException("Native FIELD command 0x13A forwarding contract differs.");

        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x249, "load-field-texture",
                new[] { Literal(0x1234), Literal(7), Literal(0x112233) }),
            new Sys4Instruction(0x58, 0x230, "submit-field-command-230", new[] { Literal(9) }),
            new Sys4Instruction(0x64, 0x231, "submit-field-command-231",
                new[] { Literal(1), Literal(2), Literal(3), Literal(4) }),
            new Sys4Instruction(0x88, 0x2DA, "set-field-command-slot-2da",
                new[] { Literal(3), Literal(64), Literal(927), Literal(796), Literal(14), Literal(20), Literal(1), Literal(1) }),
            new Sys4Instruction(0xCC, 0x23B, "draw-field-digits",
                new[] { Literal(200), Literal(3), Literal(42), Literal(100), Literal(200), Literal(3), Literal(0) }),
            new Sys4Instruction(0x108, 0x239, "configure-field-layer-animation",
                new[] { Literal(200), Literal(0), Literal(9), Literal(4), Literal(4), Literal(3) }),
            new Sys4Instruction(0x13C, 0x20B, "fill-field-rectangle",
                new[] { Literal(64), Literal(10), Literal(20), Literal(30), Literal(40), Literal(300), Literal(0x123456) }),
            new Sys4Instruction(0x178, 0x207, "blit-field-rectangle",
                new[] { Literal(64), Literal(65), Literal(1), Literal(2), Literal(30), Literal(40), Literal(50), Literal(60) }),
            new Sys4Instruction(0x1BC, 0x222, "present-field-range",
                new[] { Literal(90000), Literal(2) }),
            new Sys4Instruction(0x1D0, 0x232, "color-field-range",
                new[] { Literal(50003), Literal(2000), Literal(0), Literal(0xFFFFFF) }),
            new Sys4Instruction(0x1F4, 0x229, "field-view-setup",
                new[] { Literal(1), Literal(2), Literal(300), Literal(400), Literal(500) }),
            new Sys4Instruction(0x220, 0x22C, "field-vector-direct",
                new[] { Literal(6), Literal(7), Literal(8) }),
            new Sys4Instruction(0x23C, 0x22A, "field-vector-normalized",
                new[] { Literal(100), Literal(200), Literal(300) }),
            new Sys4Instruction(0x258, 0x22D, "field-vector-normalized-timed",
                new[] { Literal(16), Literal(32), Literal(200), Literal(300), Literal(400) }),
            new Sys4Instruction(0x284, 0x22F, "field-vector-direct-timed",
                new[] { Literal(16), Literal(32), Literal(16), Literal(17), Literal(18) }),
            new Sys4Instruction(0x2B0, 0x251, "submit-field-command-251",
                new[] { Literal(90), Literal(14), Literal(23), Literal(100), Literal(512), Literal(204),
                    Literal(0), Literal(512), Literal(204), Literal(100), Literal(500), Literal(77) }),
            new Sys4Instruction(0x314, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x318));
        vm.RenderState.AdvanceAnimations(16);
        if (!vm.RenderState.TryGetLayer(200, out var animatedLayer) ||
            vm.RenderState.LayerProperty239Count != 1 ||
            !animatedLayer.NativeAtlasAnimationActive || animatedLayer.NativeColorAnimationActive ||
            (animatedLayer.NativeFlags & 2) == 0 || animatedLayer.NativeField34 != 0 ||
            animatedLayer.NativeField48 != 0 || animatedLayer.NativeField5C != 9 ||
            animatedLayer.NativeField238 != 4 || animatedLayer.NativeField23C != 4 ||
            animatedLayer.NativeField234 != 3)
            throw new InvalidOperationException($"Native layer 0x239 forwarding/animation isolation differs: " +
                $"present={animatedLayer != null} count={vm.RenderState.LayerProperty239Count} " +
                $"flags=0x{animatedLayer?.NativeFlags ?? 0:X} atlas={animatedLayer?.NativeAtlasAnimationActive} " +
                $"color={animatedLayer?.NativeColorAnimationActive} fields=" +
                $"{animatedLayer?.NativeField34},{animatedLayer?.NativeField48},{animatedLayer?.NativeField5C}," +
                $"{animatedLayer?.NativeField238},{animatedLayer?.NativeField23C},{animatedLayer?.NativeField234}");
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 17 ||
            vm.EntryControlState.Progress != 25)
            throw new InvalidOperationException($"Native FIELD command trace differs: stop={trace.StopReason} " +
                $"executed={trace.ExecutedInstructionCount} progress={vm.EntryControlState.Progress}.");
        if (vm.FieldRenderState.TextureLoadCount != 1 ||
            vm.FieldRenderState.TextureReplacementCount != 0 ||
            !vm.FieldRenderState.Textures.TryGetValue(7, out var texture) ||
            texture.SourceId != 0x1234 || texture.NativeColorKey != 0xFF112233u ||
            vm.FieldRenderState.Command230Count != 1 || vm.FieldRenderState.Last230Value != 9 ||
            vm.FieldRenderState.Command231Count != 1 || vm.FieldRenderState.Last231First != 1 ||
            vm.FieldRenderState.Last231Second != 2 || vm.FieldRenderState.Last231Third != 3 ||
            vm.FieldRenderState.Last231Fourth != 4 || vm.FieldRenderState.Command2DACount != 1 ||
            !vm.FieldRenderState.Commands2DA.TryGetValue(3, out var command2DA) ||
            command2DA.First != 64 || command2DA.Second != 927 || command2DA.Third != 796 ||
            command2DA.Fourth != 14 || command2DA.Fifth != 20 || command2DA.Sixth != 1 ||
            command2DA.Seventh != 1 || vm.RenderState.DrawCount != 2 ||
            vm.RenderState.LayerInvalidationCount != 3 ||
            !vm.RenderState.Layers.Any(layer => layer.LayerId == 200 && layer.TextureId == 64 &&
                layer.X == 957 && layer.Y == 796 && layer.Width == 14 && layer.Height == 20 &&
                layer.OffsetX == 130 && layer.OffsetY == 200) ||
            !vm.RenderState.Layers.Any(layer => layer.LayerId == 201 && layer.X == 987 &&
                layer.OffsetX == 115) || vm.FieldRenderState.RectangleCount != 1 ||
            vm.FieldRenderState.Rectangles[0].Target != 64 ||
            vm.FieldRenderState.Rectangles[0].Right != 40 ||
            vm.FieldRenderState.Rectangles[0].Bottom != 60 ||
            vm.FieldRenderState.Rectangles[0].Alpha != 255 ||
            vm.FieldRenderState.Rectangles[0].Color != 0xFF123456u ||
            vm.FieldRenderState.BlitCount != 1 || vm.FieldRenderState.Blits[0].Source != 64 ||
            vm.FieldRenderState.Blits[0].Destination != 65 ||
            vm.FieldRenderState.Blits[0].SourceRight != 31 ||
            vm.FieldRenderState.Blits[0].SourceBottom != 42 ||
            vm.FieldRenderState.Blits[0].DestinationRight != 80 ||
            vm.FieldRenderState.Blits[0].DestinationBottom != 100 ||
            vm.FieldRenderState.PresentRangeCount != 1 ||
            vm.FieldRenderState.LastPresentRangeStart != 90000 ||
            vm.FieldRenderState.LastPresentRangeLength != 2 ||
            vm.FieldRenderState.ColorRangeCount != 1 ||
            vm.FieldRenderState.LastColorRangeStart != 50003 ||
            vm.FieldRenderState.LastColorRangeLength != 2000 ||
            vm.FieldRenderState.LastColorRangeArgb != 0x00FFFFFFu ||
            vm.FieldRenderState.ViewResetCount != 1 || vm.FieldRenderState.ViewSetupCount != 1 ||
            vm.FieldRenderState.ViewFirst != 1 || vm.FieldRenderState.ViewSecond != 2 ||
            vm.FieldRenderState.ViewXRaw != BitConverter.SingleToInt32Bits(300f) ||
            vm.FieldRenderState.ViewYRaw != BitConverter.SingleToInt32Bits(400f) ||
            vm.FieldRenderState.ViewZRaw != BitConverter.SingleToInt32Bits(500f) ||
            vm.FieldRenderState.DirectVectorWriteCount != 1 ||
            vm.FieldRenderState.DirectXRaw != BitConverter.SingleToInt32Bits(6f) ||
            vm.FieldRenderState.DirectYRaw != BitConverter.SingleToInt32Bits(7f) ||
            vm.FieldRenderState.DirectZRaw != BitConverter.SingleToInt32Bits(8f) ||
            vm.FieldRenderState.NormalizedVectorWriteCount != 1 ||
            vm.FieldRenderState.NormalizedXRaw != BitConverter.SingleToInt32Bits(1f) ||
            vm.FieldRenderState.NormalizedYRaw != BitConverter.SingleToInt32Bits(2f) ||
            vm.FieldRenderState.NormalizedZRaw != BitConverter.SingleToInt32Bits(3f) ||
            vm.FieldRenderState.TimedNormalizedVectorWriteCount != 1 ||
            vm.FieldRenderState.LastNormalizedDelayMilliseconds != 16 ||
            vm.FieldRenderState.LastNormalizedDurationMilliseconds != 32 ||
            vm.FieldRenderState.TimedDirectVectorWriteCount != 1 ||
            vm.FieldRenderState.LastDirectDelayMilliseconds != 16 ||
            vm.FieldRenderState.LastDirectDurationMilliseconds != 32 ||
            vm.FieldRenderState.Command251Count != 1 ||
            !vm.FieldRenderState.Commands251.TryGetValue(90, out var command251) ||
            command251.Values.Count != 12 || command251.Values[1] != 14 ||
            command251.Values[2] != 23 || command251.Values[11] != 77)
            throw new InvalidOperationException("Native FIELD texture/command forwarding contract differs.");

        vm.FieldRenderState.AdvanceAnimations(16);
        if (vm.FieldRenderState.DirectXRaw != BitConverter.SingleToInt32Bits(6f) ||
            vm.FieldRenderState.NormalizedXRaw != BitConverter.SingleToInt32Bits(1f))
            throw new InvalidOperationException("Timed FIELD vector changed before native delay elapsed.");
        vm.FieldRenderState.AdvanceAnimations(16);
        if (vm.FieldRenderState.DirectXRaw != BitConverter.SingleToInt32Bits(11f) ||
            vm.FieldRenderState.DirectYRaw != BitConverter.SingleToInt32Bits(12f) ||
            vm.FieldRenderState.NormalizedXRaw != BitConverter.SingleToInt32Bits(1.5f) ||
            vm.FieldRenderState.NormalizedYRaw != BitConverter.SingleToInt32Bits(2.5f))
            throw new InvalidOperationException("Timed FIELD vector midpoint interpolation differs.");
        vm.FieldRenderState.AdvanceAnimations(16);
        if (vm.FieldRenderState.DirectXRaw != BitConverter.SingleToInt32Bits(16f) ||
            vm.FieldRenderState.DirectYRaw != BitConverter.SingleToInt32Bits(17f) ||
            vm.FieldRenderState.DirectZRaw != BitConverter.SingleToInt32Bits(18f) ||
            vm.FieldRenderState.NormalizedXRaw != BitConverter.SingleToInt32Bits(2f) ||
            vm.FieldRenderState.NormalizedYRaw != BitConverter.SingleToInt32Bits(3f) ||
            vm.FieldRenderState.NormalizedZRaw != BitConverter.SingleToInt32Bits(4f))
            throw new InvalidOperationException("Timed FIELD vector did not commit native target.");

        var authenticView = new Sys4FieldRenderState();
        authenticView.LoadTexture(0x1234, 83, -1);
        authenticView.ResetAndSetupView(0, 0, 250f, 150f, 0f);
        authenticView.SetNormalizedVector(0.8f, 0.8f, 1f);
        authenticView.SetDirectVector(262f, 138f, 0f);
        var destinationX = 0;
        var destinationY = 0;
        var m11 = 1f;
        var m22 = 1f;
        var m12 = 0f;
        var m21 = 0f;
        if (!Sys4RenderPreview.TryApplyFieldViewForTest(authenticView, 200, 100,
                ref destinationX, ref destinationY, ref m11, ref m22, ref m12, ref m21) ||
            destinationX != 472 || destinationY != 248 ||
            Math.Abs(m11 - 0.8f) > 0.0001f || Math.Abs(m22 - 0.8f) > 0.0001f ||
            m12 != 0f || m21 != 0f ||
            !Sys4RenderPreview.IsFieldWorldLayerForTest(true, 1) ||
            Sys4RenderPreview.IsFieldWorldLayerForTest(true, 50001) ||
            Sys4RenderPreview.IsFieldWorldLayerForTest(false, 1))
            throw new InvalidOperationException("FIELD view affine no longer maps rendered cells to native hit geometry.");
    }

    private static void TestScenarioFieldRenderContext()
    {
        var state = new Sys4RenderState();
        state.LoadTexture(0x1234, 62, -1, 512, 512);
        // Submit out of order: native snapshot presentation must still be layer-ID ordered.
        state.Draw(25500, 62, 0, 0, 50, 50, 200, 100);
        state.Draw(5500, 62, 0, 0, 50, 50, 200, 100);
        state.Draw(70012, 62, 0, 0, 50, 50, 262, 126);
        state.CreateTexture(83, 100, 100, 0);
        if (!state.BindRenderTarget(83))
            throw new InvalidOperationException("Synthetic FIELD target did not bind.");
        state.Present();
        if (!state.CommitRenderTargetToBackbuffer(83))
            throw new InvalidOperationException("Synthetic FIELD target did not commit.");
        state.PrepareScenarioSceneHandoff();
        if (state.TextureCount != 0 || state.LayerCount != 0 || state.PresentationContextRevision != 1 ||
            !Sys4RenderPreview.HasFieldWorldContextForTest(state))
            throw new InvalidOperationException("Scenario handoff did not isolate FIELD renderer tables.");
        state.LoadTexture(0x75, 6, -1, 440, 590);
        state.Draw(2, 6, 0, 0, 440, 590, 292, -14);
        state.InvalidateLayers(70000, 100);
        if (state.RestoreScenarioFieldContext() == false ||
            !state.TryGetTexture(62, out var atlas) || atlas.SourceId != 0x1234 ||
            !state.TryGetTexture(83, out var target) || target.Width != 100 || target.Height != 100 ||
            !state.TryGetLayer(5500, out var tile) || tile.TextureId != 62 ||
            state.TryGetLayer(2, out _) || state.TryGetLayer(70012, out _) ||
            state.RenderTargetSnapshots.Count != 1 ||
            state.CommittedBackbufferSnapshot?.TextureId != 83 ||
            !state.CommittedBackbufferSnapshot.Layers
                .Select(layer => layer.LayerId).SequenceEqual(
                    state.CommittedBackbufferSnapshot.Layers.Select(layer => layer.LayerId).OrderBy(id => id)) ||
            state.CommittedBackbufferSnapshot.Layers.Any(layer => layer.LayerId == 70012) ||
            !state.RequiresLayerRecomposition ||
            state.PresentationContextRevision != 2 ||
            state.RestoreScenarioFieldContext())
            throw new InvalidOperationException("FIELD renderer context suspend/restore contract differs.");
    }

    private static void TestVmSceneWorldVector(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint index) => new(9, index);
        static Sys4VmTrace RunQuery(Sys4Vm vm, Sys4Header scriptHeader, int entityId) =>
            vm.Run(new Sys4Script(scriptHeader, new[]
            {
                new Sys4Instruction(0x3C, 0x228, "query-scene-world-vector",
                    new[] { Local(0), Literal(entityId), Local(1), Local(2), Local(3) }),
                new Sys4Instruction(0x68, 0x2, "exit", Array.Empty<Sys4Argument>())
            }, 0x6C));

        var success = new Sys4Vm();
        success.SceneEntityState.Set(7,
            new Sys4RawVector3(unchecked((int)0x3FC00000), unchecked((int)0xC0100000), 0x41200000),
            new Sys4RawVector3(1, 2, 3));
        var successTrace = RunQuery(success, header, 7);
        if (successTrace.StopReason != Sys4VmStopReason.Completed || successTrace.ExecutedInstructionCount != 2 ||
            success.EntryControlState.Progress != 11 || success.SceneEntityState.WorldVectorQueryCount != 1 ||
            success.SceneEntityState.WorldVectorSuccessCount != 1 || success.SceneEntityState.WorldVectorMissingCount != 0 ||
            !success.TryGetLocalInteger(0, out var successStatus) || successStatus != 0 ||
            !success.TryGetLocalInteger(1, out var x) || x != unchecked((int)0x3FC00000) ||
            !success.TryGetLocalInteger(2, out var y) || y != unchecked((int)0xC0100000) ||
            !success.TryGetLocalInteger(3, out var z) || z != 0x41200000)
            throw new InvalidOperationException("Successful scene world-vector query differs from native evidence.");

        var missing = new Sys4Vm();
        var missingTrace = RunQuery(missing, header, 99);
        if (missingTrace.StopReason != Sys4VmStopReason.Completed || missing.EntryControlState.Progress != 11 ||
            missing.SceneEntityState.WorldVectorQueryCount != 1 || missing.SceneEntityState.WorldVectorSuccessCount != 0 ||
            missing.SceneEntityState.WorldVectorMissingCount != 1 ||
            !missing.TryGetLocalInteger(0, out var missingStatus) || missingStatus != 1 ||
            missing.TryGetLocalInteger(1, out _) || missing.TryGetLocalInteger(2, out _) ||
            missing.TryGetLocalInteger(3, out _))
            throw new InvalidOperationException("Missing scene world-vector query mutated component destinations.");
    }

    private static void TestVmInputState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var cursorVm = new Sys4Vm();
        var cursorTrace = cursorVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x87, "apply-configured-cursor", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44));
        if (cursorTrace.StopReason != Sys4VmStopReason.Completed ||
            cursorTrace.ExecutedInstructionCount != 2 || cursorVm.EntryControlState.Progress != 1 ||
            cursorVm.InputState.ConfiguredCursorApplyCount != 1)
            throw new InvalidOperationException("Configured cursor application differs from native opcode 0x87.");

        var vm = new Sys4Vm();
        vm.InputState.PhysicalLeftButtonDown = true;
        vm.InputState.SetPosition(320, 240);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x108, "get-mouse-buttons", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x109, "get-cursor-position",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(3, 2) }),
            new Sys4Instruction(0x5C, 0x10A, "set-cursor-position", new[] { Literal(640), Literal(480) }),
            new Sys4Instruction(0x70, 0x109, "get-cursor-position",
                new[] { new Sys4Argument(9, 3), new Sys4Argument(9, 4) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 5 ||
            trace.MouseButtonQueryCount != 1 || trace.CursorPositionQueryCount != 2 ||
            trace.CursorPositionSetCount != 2 || !vm.TryGetLocalInteger(0, out var buttons) || buttons != 1 ||
            !vm.TryGetLocalInteger(1, out var firstX) || firstX != 320 ||
            !vm.TryGetGlobalInteger(2, out var firstY) || firstY != 240 ||
            !vm.TryGetLocalInteger(3, out var secondX) || secondX != 640 ||
            !vm.TryGetLocalInteger(4, out var secondY) || secondY != 480)
            throw new InvalidOperationException("Mouse buttons, cursor query, cursor set, or destination writes differ from native evidence.");

        var unavailable = new Sys4Vm();
        unavailable.InputState.IsAvailable = false;
        unavailable.InputState.PhysicalLeftButtonDown = true;
        var unavailableTrace = unavailable.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x108, "get-mouse-buttons", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x109, "get-cursor-position",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(9, 2) }),
            new Sys4Instruction(0x5C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x60));
        if (unavailableTrace.StopReason != Sys4VmStopReason.Completed ||
            !unavailable.TryGetLocalInteger(0, out var unavailableButtons) || unavailableButtons != 0 ||
            !unavailable.TryGetLocalInteger(1, out var unavailableX) || unavailableX != Sys4InputState.UnavailableCoordinate ||
            !unavailable.TryGetLocalInteger(2, out var unavailableY) || unavailableY != Sys4InputState.UnavailableCoordinate)
            throw new InvalidOperationException("Unavailable-window input sentinel differs from native evidence.");

        var swapped = new Sys4InputState
        {
            PhysicalLeftButtonDown = true,
            SwapMouseButtons = true
        };
        if (swapped.ReadButtonMask() != 2)
            throw new InvalidOperationException("Swapped physical-button mapping differs from SM_SWAPBUTTON behavior.");

        var hostInput = new Sys4InputState();
        hostInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, true, false, false, 123, 456, 4, 8));
        hostInput.ReadPosition(out var hostX, out var hostY);
        if (hostInput.ReadButtonMask() != 1 || hostX != 123 || hostY != 456 ||
            hostInput.HeldActionMask != 4 || hostInput.TriggeredActionMask != 8 ||
            hostInput.PositionSetCount != 0)
            throw new InvalidOperationException("Host input snapshot did not preserve deterministic input state.");

        var wheelVm = new Sys4Vm();
        wheelVm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            0, 0, wheelDelta: 240));
        var wheelTrace = wheelVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x10D, "consume-mouse-wheel-delta", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x10D, "consume-empty-mouse-wheel-delta", new[] { new Sys4Argument(9, 1) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (wheelTrace.StopReason != Sys4VmStopReason.Completed || wheelTrace.ExecutedInstructionCount != 3 ||
            wheelVm.EntryControlState.Progress != 3 || wheelVm.InputState.WheelDeltaConsumeCount != 2 ||
            wheelVm.InputState.PendingWheelDelta != 0 ||
            !wheelVm.TryGetLocalInteger(0, out var wheelValue) || wheelValue != 240 ||
            !wheelVm.TryGetLocalInteger(1, out var emptyWheelValue) || emptyWheelValue != 0)
            throw new InvalidOperationException("Mouse-wheel accumulator consume/reset differs from WM_MOUSEWHEEL evidence.");

        var nativeFieldVm = new Sys4Vm();
        var nativeFieldTrace = nativeFieldVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1B6, "read-native-field-59390", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x1B7, "write-native-field-59390", new[] { Literal(-1) }),
            new Sys4Instruction(0x54, 0x1B6, "read-native-field-59390", new[] { new Sys4Argument(3, 1) }),
            new Sys4Instruction(0x60, 0x1B7, "write-native-field-59390", new[] { Literal(0) }),
            new Sys4Instruction(0x6C, 0x1B6, "read-native-field-59390", new[] { new Sys4Argument(9, 2) }),
            new Sys4Instruction(0x78, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x7C));
        if (nativeFieldTrace.StopReason != Sys4VmStopReason.Completed ||
            nativeFieldTrace.ExecutedInstructionCount != 6 || nativeFieldVm.EntryControlState.Progress != 3 ||
            nativeFieldVm.NativeField59390 != 0 || nativeFieldVm.NativeField59390ReadCount != 3 ||
            nativeFieldVm.NativeField59390WriteCount != 2 ||
            !nativeFieldVm.TryGetLocalInteger(0, out var initialNativeField) || initialNativeField != 0 ||
            !nativeFieldVm.TryGetGlobalInteger(1, out var normalizedNativeField) || normalizedNativeField != 1 ||
            !nativeFieldVm.TryGetLocalInteger(2, out var clearedNativeField) || clearedNativeField != 0)
            throw new InvalidOperationException("Opcodes 0x1B6/0x1B7 native field 0x59390 contract differs from native evidence.");

        var mouseControlVm = new Sys4Vm();
        var mouseControlTrace = mouseControlVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x88, "set-mouse-region-control", new[] { Literal(7) }),
            new Sys4Instruction(0x48, 0x19A, "read-mouse-region-control", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x54, 0x88, "clear-mouse-region-control", new[] { Literal(0) }),
            new Sys4Instruction(0x60, 0x19A, "read-mouse-region-control", new[] { new Sys4Argument(3, 1) }),
            new Sys4Instruction(0x6C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x70));
        if (mouseControlTrace.StopReason != Sys4VmStopReason.Completed ||
            mouseControlTrace.ExecutedInstructionCount != 5 || mouseControlVm.EntryControlState.Progress != 3 ||
            mouseControlVm.MouseRegionState.ControlReadCount != 2 ||
            !mouseControlVm.TryGetLocalInteger(0, out var enabledMouseControl) || enabledMouseControl != 7 ||
            !mouseControlVm.TryGetGlobalInteger(1, out var disabledMouseControl) || disabledMouseControl != 0)
            throw new InvalidOperationException("Opcode 0x19A mouse-region control query differs from native field 0x59388 evidence.");

        var readTextSkipVm = new Sys4Vm();
        readTextSkipVm.TextState.ReadTextSkipEnabled = true;
        var readTextSkipTrace = readTextSkipVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1CB, "read-ReadTextSkip", new[] { new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (readTextSkipTrace.StopReason != Sys4VmStopReason.Completed ||
            readTextSkipTrace.ExecutedInstructionCount != 2 || readTextSkipVm.EntryControlState.Progress != 3 ||
            readTextSkipVm.ReadTextSkipQueryCount != 1 ||
            !readTextSkipVm.TryGetLocalInteger(0, out var readTextSkip) || readTextSkip != 1)
            throw new InvalidOperationException("Opcode 0x1CB ReadTextSkip query differs from native configuration-manager evidence.");

        var flagClearVm = new Sys4Vm();
        flagClearVm.TransitionState.SetNativeControlFlag(0x1008u);
        flagClearVm.SpriteBatchState.UseActiveScriptControlFlags = true;
        flagClearVm.SpriteBatchState.ActiveScriptControlFlags = 0x5000u;
        var flagClearTrace = flagClearVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xD9, "clear-native-flag-1000", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44));
        if (flagClearTrace.StopReason != Sys4VmStopReason.Completed ||
            flagClearTrace.ExecutedInstructionCount != 2 || flagClearVm.EntryControlState.Progress != 1 ||
            flagClearVm.NativeFlag1000ClearCount != 1 || flagClearVm.TransitionState.NativeControlFlags != 8 ||
            flagClearVm.SpriteBatchState.ActiveScriptControlFlags != 0x4000u)
            throw new InvalidOperationException("Opcode 0x0D9 flag 0x1000 clearing differs from native engine/context evidence.");

        var callbackVm = new Sys4Vm();
        callbackVm.InputState.HeldActionMask = 1u << 2;
        callbackVm.InputState.TriggeredActionMask = 0xffffffff;
        var callbackTrace = callbackVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xFB, "register-input-callback", new[] { Literal(2), Literal(25) }),
            new Sys4Instruction(0x50, 0xFF, "begin-input-dispatch", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0x100, "dispatch-input-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x58, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(1) }),
            new Sys4Instruction(0x6C, 0x101, "flush-input", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x70, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0xA0, 0x55, "mov", new[] { new Sys4Argument(9, 1), Literal(7) }),
            new Sys4Instruction(0xB4, 0x5, "ret", Array.Empty<Sys4Argument>())
        }, 0xB8));
        if (callbackTrace.StopReason != Sys4VmStopReason.Completed || callbackTrace.ExecutedInstructionCount != 8 ||
            callbackTrace.InputCallbackRegistrationCount != 1 || callbackTrace.InputDispatchBeginCount != 1 ||
            callbackTrace.InputCallbackDispatchCount != 1 || callbackTrace.InputFlushCount != 1 ||
            callbackTrace.SubroutineCallCount != 1 || callbackTrace.ReturnCount != 1 ||
            !callbackVm.TryGetLocalInteger(0, out var resumed) || resumed != 1 ||
            !callbackVm.TryGetLocalInteger(1, out var callbackValue) || callbackValue != 7 ||
            callbackVm.InputState.TriggeredActionMask != 0)
            throw new InvalidOperationException("Input callback registration, dispatch, return, or flush differs from native evidence.");

        var managerCallbackVm = new Sys4Vm();
        managerCallbackVm.InputState.ManagerInputDispatchEnabled = true;
        managerCallbackVm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true, true, false, false,
            123, 456));
        var managerCallbackTrace = managerCallbackVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xFB, "register-mouse-callback", new[] { Literal(10), Literal(25) }),
            new Sys4Instruction(0x50, 0xCD, "dispatch-manager-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(1) }),
            new Sys4Instruction(0x68, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0xA0, 0x55, "mov", new[] { new Sys4Argument(9, 1), Literal(11) }),
            new Sys4Instruction(0xB4, 0x5, "ret", Array.Empty<Sys4Argument>())
        }, 0xB8));
        if (managerCallbackTrace.StopReason != Sys4VmStopReason.Completed ||
            managerCallbackTrace.ExecutedInstructionCount != 6 ||
            managerCallbackVm.InputState.ManagerCallbackDispatchCount != 1 ||
            managerCallbackTrace.SubroutineCallCount != 1 || managerCallbackTrace.ReturnCount != 1 ||
            !managerCallbackVm.TryGetLocalInteger(0, out var managerResumed) || managerResumed != 1 ||
            !managerCallbackVm.TryGetLocalInteger(1, out var managerCallbackValue) || managerCallbackValue != 11)
            throw new InvalidOperationException("Opcode 0xCD did not dispatch native manager-selected mouse callback.");

        var sampledManagerInput = new Sys4InputState { ManagerInputDispatchEnabled = true };
        sampledManagerInput.RegisterCallback(3, 25);
        var heldLeft = new Sys4InputSnapshot(true, false, false, false, 320, 240,
            1u << 3, 1u << 3);
        sampledManagerInput.ApplyHostSnapshot(heldLeft);
        if (!sampledManagerInput.TryTakeManagerCallback(out var firstLeftTarget) || firstLeftTarget != 25 ||
            sampledManagerInput.TryTakeManagerCallback(out _))
            throw new InvalidOperationException("One host action sample dispatched more than one manager callback.");
        sampledManagerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            320, 240, 1u << 3, 0));
        if (sampledManagerInput.TryTakeManagerCallback(out _))
            throw new InvalidOperationException("Held-only input leaked into fresh-edge manager dispatch.");
        sampledManagerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            320, 240, 1u << 3, 1u << 3));
        if (!sampledManagerInput.TryTakeManagerCallback(out var repeatedLeftTarget) || repeatedLeftTarget != 25 ||
            sampledManagerInput.TryTakeManagerCallback(out _))
            throw new InvalidOperationException("Next fresh action edge did not dispatch exactly once.");

        var simultaneousManagerInput = new Sys4InputState { ManagerInputDispatchEnabled = true };
        simultaneousManagerInput.RegisterCallback(4, 40);
        simultaneousManagerInput.RegisterCallback(10, 100);
        // Registration of action 10 schedules native neutral once; consume that
        // setup event before testing one physical sample containing both bits.
        if (!simultaneousManagerInput.TryTakeManagerCallback(out var neutralTarget) || neutralTarget != 100)
            throw new InvalidOperationException("Manager neutral setup callback was not delivered.");
        simultaneousManagerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            0, 0, (1u << 4) | (1u << 10), (1u << 4) | (1u << 10)));
        if (!simultaneousManagerInput.TryTakeManagerCallback(out var simultaneousTarget) ||
            simultaneousTarget != 40 || simultaneousManagerInput.TryTakeManagerCallback(out _))
            throw new InvalidOperationException("One simultaneous manager sample leaked a second callback.");

        var replacementManagerInput = new Sys4InputState { ManagerInputDispatchEnabled = true };
        replacementManagerInput.RegisterCallback(4, 40);
        replacementManagerInput.RegisterCallback(10, 100);
        if (!replacementManagerInput.TryTakeManagerCallback(out neutralTarget) || neutralTarget != 100)
            throw new InvalidOperationException("Replacement manager neutral setup callback was not delivered.");
        replacementManagerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            0, 0, 1u << 4, 1u << 4));
        replacementManagerInput.ApplyHostSnapshot(Sys4InputSnapshot.AvailableIdle);
        replacementManagerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true, false, false, false,
            0, 0, (1u << 4) | (1u << 10), (1u << 4) | (1u << 10)));
        if (!replacementManagerInput.TryTakeManagerCallback(out var replacementTarget) ||
            replacementTarget != 40 || replacementManagerInput.TryTakeManagerCallback(out _))
            throw new InvalidOperationException("Fresh manager action did not replace stale neutral target.");

        var invalidCallbackTrace = new Sys4Vm().Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xFB, "register-input-callback", new[] { Literal(32), Literal(1) })
        }, 0x50));
        if (invalidCallbackTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidCallbackTrace.ExecutedInstructionCount != 0 ||
            invalidCallbackTrace.InputCallbackRegistrationCount != 0)
            throw new InvalidOperationException("Input callback accepted native-invalid index 32.");

        var shortSleepVm = new Sys4Vm();
        var shortSleepTrace = shortSleepVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC8, "sleep", new[] { Literal(9) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (shortSleepTrace.StopReason != Sys4VmStopReason.Waiting || shortSleepTrace.ExecutedInstructionCount != 1 ||
            shortSleepTrace.StopOpcode != 0xC8 ||
            shortSleepTrace.SleepRequestCount != 1 || shortSleepTrace.ShortSleepCount != 1 ||
            shortSleepTrace.ScheduledSleepCount != 0 || shortSleepTrace.VirtualTimeMilliseconds != 9)
            throw new InvalidOperationException("Short sleep path or cooperative VM boundary differs from native evidence.");

        var scheduledSleepVm = new Sys4Vm();
        var scheduledSleepTrace = scheduledSleepVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC8, "sleep", new[] { Literal(10) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (scheduledSleepTrace.StopReason != Sys4VmStopReason.Waiting ||
            scheduledSleepTrace.ExecutedInstructionCount != 1 || scheduledSleepTrace.StopOpcode != 0xC8 ||
            scheduledSleepTrace.ScheduledSleepCount != 1 || scheduledSleepTrace.VirtualTimeMilliseconds != 10)
            throw new InvalidOperationException("Scheduled sleep did not yield VM context at native threshold.");

        var timerVm = new Sys4Vm();
        timerVm.Start(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xCC, "register-timer-callback", new[] { Literal(0), Literal(25) }),
            new Sys4Instruction(0x50, 0xCD, "dispatch-timer-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0xC8, "sleep", new[] { Literal(1) }),
            new Sys4Instruction(0x60, 0xCD, "dispatch-timer-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x64, 0x55, "mov", new[] { new Sys4Argument(9, 5), Literal(1) }),
            new Sys4Instruction(0x78, 0xCD, "dispatch-timer-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x7C, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0xA0, 0x55, "mov", new[] { new Sys4Argument(9, 6), Literal(9) }),
            new Sys4Instruction(0xB4, 0x5, "ret", Array.Empty<Sys4Argument>())
        }, 0xB8));
        var timerWaitingTrace = timerVm.StepFrame();
        var timerTrace = timerVm.StepFrame();
        if (timerWaitingTrace.StopReason != Sys4VmStopReason.Waiting ||
            timerWaitingTrace.TimerCallbackDispatchCount != 0 ||
            timerTrace.StopReason != Sys4VmStopReason.Completed || timerTrace.ExecutedInstructionCount != 9 ||
            timerTrace.TimerCallbackRegistrationCount != 1 || timerTrace.TimerCallbackDispatchCount != 1 ||
            timerTrace.VirtualTimeMilliseconds != 1 ||
            timerVm.TimerState.CallbackDuration != 1 || timerTrace.SubroutineCallCount != 1 ||
            timerTrace.ReturnCount != 1 || !timerVm.TryGetLocalInteger(5, out var timerResumed) || timerResumed != 1 ||
            !timerVm.TryGetLocalInteger(6, out var timerValue) || timerValue != 9)
            throw new InvalidOperationException("Sleep split, zero-duration normalization, timer callback, or virtual clock differs from native evidence.");

        var hitVm = new Sys4Vm();
        hitVm.SetLocalInteger(0, -1);
        hitVm.SetLocalInteger(1, 0);
        hitVm.SetLocalInteger(2, 0);
        hitVm.SetLocalInteger(3, 0);
        hitVm.SetLocalInteger(4, 0);
        hitVm.SetLocalInteger(10, 100);
        hitVm.SetLocalInteger(11, 200);
        hitVm.SetLocalInteger(12, 300);
        hitVm.SetLocalInteger(13, 400);
        hitVm.SetLocalInteger(20, 0);
        hitVm.SetLocalInteger(30, 0);
        var hitTrace = hitVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x12E, "rectangle-hit-test", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(9, 1), Literal(150), Literal(350),
                new Sys4Argument(9, 10), new Sys4Argument(9, 20), new Sys4Argument(9, 30), Literal(1)
            }),
            new Sys4Instruction(0x80, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x84));
        if (hitTrace.StopReason != Sys4VmStopReason.Completed ||
            !hitVm.TryGetLocalInteger(0, out var hitIndex) || hitIndex != 0)
            throw new InvalidOperationException("Rectangle array hit-test differs from native inclusive bounds.");

        var suppressedTimerVm = new Sys4Vm();
        suppressedTimerVm.TimerState.WaitsSuppressed = true;
        var suppressedTimerTrace = suppressedTimerVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xC8, "sleep", new[] { Literal(100) }),
            new Sys4Instruction(0x48, 0xCD, "dispatch-timer-callback", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x4C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x50));
        if (suppressedTimerTrace.StopReason != Sys4VmStopReason.Completed ||
            suppressedTimerTrace.SuppressedSleepCount != 1 || suppressedTimerTrace.SleepRequestCount != 0 ||
            suppressedTimerTrace.TimerCallbackDispatchCount != 0 || suppressedTimerTrace.VirtualTimeMilliseconds != 0)
            throw new InvalidOperationException("Suppressed wait or missing timer callback differs from native control path.");
    }

    private static void TestVmResume(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var vm = new Sys4Vm();
        var script = new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(40) }),
            new Sys4Instruction(0x50, 0x8F, "call", new[] { Literal(25) }),
            new Sys4Instruction(0x5C, 0x50, "add",
                new[] { new Sys4Argument(9, 1), new Sys4Argument(9, 0), Literal(1) }),
            new Sys4Instruction(0x78, 0xC8, "sleep", new[] { Literal(1) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0xA0, 0x55, "mov", new[] { new Sys4Argument(9, 0), Literal(41) }),
            new Sys4Instruction(0xB4, 0xC8, "sleep", new[] { Literal(1) }),
            new Sys4Instruction(0xC0, 0x5, "ret", Array.Empty<Sys4Argument>())
        }, 0xC4);
        vm.Start(script);
        var first = vm.StepFrame(20);
        if (first.StopReason != Sys4VmStopReason.Waiting || first.FrameCount != 1 ||
            first.FrameExecutedInstructionCount != 4 || first.ExecutedInstructionCount != 4 ||
            first.ResumeByteOffset != 0xC0 || first.SubroutineCallCount != 1 || first.ReturnCount != 0 ||
            !vm.TryGetLocalInteger(0, out var firstValue) || firstValue != 41)
            throw new InvalidOperationException("First resumable frame lost instruction pointer, local state, or call stack.");

        var second = vm.StepFrame(20);
        if (second.StopReason != Sys4VmStopReason.Waiting || second.FrameCount != 2 ||
            second.FrameExecutedInstructionCount != 3 || second.ExecutedInstructionCount != 7 ||
            second.ResumeByteOffset != 0x84 || second.SubroutineCallCount != 1 || second.ReturnCount != 1 ||
            second.SleepRequestCount != 2 || second.VirtualTimeMilliseconds != 2 ||
            !vm.TryGetLocalInteger(1, out var resumedValue) || resumedValue != 42)
            throw new InvalidOperationException("Second resumable frame restarted script or lost stack/local/timer state.");
    }

    private static void TestVmSceneSlotState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x258, "set-native-slot-flags", new[] { Literal(5), Literal(3) }),
            new Sys4Instruction(0x50, 0x258, "set-native-slot-flags", new[] { Literal(6), Literal(0) }),
            new Sys4Instruction(0x64, 0x259, "reset-native-slot-flags", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x68, 0x258, "set-native-slot-flags", new[] { Literal(7), Literal(2) }),
            new Sys4Instruction(0x7C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x80));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 5 ||
            vm.SceneSlotState.ResetCount != 1 || vm.SceneSlotState.SetCount != 3 ||
            vm.SceneSlotState.PrimaryFlags(5) != 0 || vm.SceneSlotState.MirrorFlags(5) != 0 ||
            vm.SceneSlotState.PrimaryFlags(7) != 2 || vm.SceneSlotState.MirrorFlags(7) != 2)
            throw new InvalidOperationException("Native slot reset/set or mirrored mask bits differ from handler evidence.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x258, "set-native-slot-flags",
                new[] { Literal(Sys4SceneSlotState.Capacity), Literal(1) })
        }, 0x50));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand || invalidVm.SceneSlotState.SetCount != 0)
            throw new InvalidOperationException("Native slot flags accepted out-of-range index.");
    }

    private static void TestVmEntryControlState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7B, "register-entry-control",
                new[] { Literal(17), Literal(21) }),
            new Sys4Instruction(0x50, 0x1AD, "activate-entry-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0x199, "route-entry-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x58, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x80, 0x199, "route-entry-control-second", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x90, 0x7C, "complete-entry-control", Array.Empty<Sys4Argument>())
        }, 0x94));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 6 ||
            vm.EntryControlState.RegistrationCount != 1 || vm.EntryControlState.ActivationCount != 1 ||
            vm.EntryControlState.CompletionCount != 1 || vm.EntryControlState.Progress != 0 ||
            vm.EntryControlState.FirstTargetByteOffset != 0x80 ||
            vm.EntryControlState.SecondTargetByteOffset != 0x90 ||
            vm.ControlTransferState.FirstRouteCount != 1 ||
            vm.ControlTransferState.SecondRouteCount != 1 ||
            vm.ControlTransferState.CompletionCount != 1 ||
            vm.ControlTransferState.TransferFlags != 0 || vm.ControlTransferState.SavedControlFlags != 0 ||
            vm.ControlTransferState.ResumeByteOffset != 0x58 ||
            vm.ControlTransferState.PendingScriptName != "")
            throw new InvalidOperationException("Entry-control route/resume lifecycle differs from handler evidence.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7B, "register-entry-control",
                new[] { Literal(0x4000), Literal(-1) })
        }, 0x50));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidVm.EntryControlState.RegistrationCount != 0)
            throw new InvalidOperationException("Entry-control accepted a non-boundary target or mutated on failure.");

        var completionVm = new Sys4Vm();
        var completionTrace = completionVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7C, "complete-entry-control", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (completionTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            completionVm.ControlTransferState.CompletionCount != 0)
            throw new InvalidOperationException("Entry-control completion accepted missing pending transfer state.");

        var identityContext = new Sys4EntryControlState();
        identityContext.Register(0x80, 0x90);
        if (!identityContext.TryActivate(out var identityActivationError))
            throw new InvalidOperationException(identityActivationError);
        var identityTransfer = new Sys4ControlTransferState();
        if (!identityTransfer.TryRoute(identityContext, 0x58, "script-a", out _, out var routeError))
            throw new InvalidOperationException(routeError);
        if (identityTransfer.TryComplete(identityContext, "script-b", out _, out _) ||
            identityTransfer.TransferFlags != 0x06000000 || identityTransfer.ResumeByteOffset != 0x58 ||
            identityTransfer.PendingScriptName != "script-a" || identityTransfer.CompletionCount != 0)
            throw new InvalidOperationException("Entry-control completion accepted the wrong script identity or mutated pending state.");

        var probeVm = new Sys4Vm();
        var probeTrace = probeVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xAE, "probe-context-resume", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44));
        if (probeTrace.StopReason != Sys4VmStopReason.Completed ||
            probeVm.ControlTransferState.ResumeProbeCount != 1)
            throw new InvalidOperationException("Idle context-resume probe differs from native no-op branch.");

        var markerVm = new Sys4Vm();
        var markerTrace = markerVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x7B, "register-entry-control",
                new[] { Literal(-1), Literal(-1) }),
            new Sys4Instruction(0x50, 0x1A8, "set-entry-progress", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (markerTrace.StopReason != Sys4VmStopReason.Completed ||
            markerVm.EntryControlState.Progress != 1 ||
            markerVm.EntryControlState.ProgressOneMarkerCount != 1 ||
            markerVm.EntryControlState.ActivationCount != 0)
            throw new InvalidOperationException("Entry-progress marker differs from native direct write.");

        var fieldContextVm = new Sys4Vm();
        var fieldContextTrace = fieldContextVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1A8, "set-field-entry-progress", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x1AD, "publish-field-entry-control", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x44, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x48));
        if (fieldContextTrace.StopReason != Sys4VmStopReason.Completed ||
            fieldContextVm.EntryControlState.Progress != 1 ||
            fieldContextVm.EntryControlState.ProgressOneMarkerCount != 1 ||
            fieldContextVm.EntryControlState.ActivationCount != 1)
            throw new InvalidOperationException("FIELD progress-one 0x1AD publication differs from native direct write.");
    }

    private static void TestVmNativeContexts(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var service = new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x50, "increment-retained-local", new[]
                { new Sys4Argument(9, 0), new Sys4Argument(9, 0), Literal(1) }),
            new Sys4Instruction(0x58, 0x55, "publish-retained-local", new[]
                { new Sys4Argument(3, 0x100), new Sys4Argument(9, 0) }),
            new Sys4Instruction(0x6C, 0x2, "exit-native-context", Array.Empty<Sys4Argument>())
        }, 0x70);
        var vm = new Sys4Vm
        {
            NativeContextResolver = contextId => contextId == 29
                ? new Sys4ResolvedScript(0x453D, "ATSEEK.BIN", service)
                : throw new InvalidOperationException($"context {contextId} is absent")
        };
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x8, "activate-native-context", new[] { Literal(29) }),
            new Sys4Instruction(0x48, 0x8, "activate-native-context", new[] { Literal(29) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (trace.StopReason != Sys4VmStopReason.Completed ||
            vm.NativeContextActivationCount != 2 || vm.NativeContextReturnCount != 2 ||
            vm.ActiveNativeContextId != null ||
            !vm.TryGetGlobalInteger(0x100, out var retainedValue) || retainedValue != 2)
            throw new InvalidOperationException("Native retained-context activation/return/local lifetime differs.");

        var missing = new Sys4Vm
        {
            NativeContextResolver = _ => throw new InvalidOperationException("not preloaded")
        };
        var missingTrace = missing.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x8, "activate-missing-native-context", new[] { Literal(28) })
        }, 0x48));
        if (missingTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            missing.NativeContextActivationCount != 0)
            throw new InvalidOperationException("Missing native context was accepted or mutated state.");
    }

    private static void TestVmIntegerQueues(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint index) => new(9, index);
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x132, "reset-integer-queue", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0x133, "enqueue-integer", new[] { Literal(0), Literal(37) }),
            new Sys4Instruction(0x5C, 0x133, "enqueue-integer", new[] { Literal(0), Literal(91) }),
            new Sys4Instruction(0x70, 0x134, "dequeue-integer", new[] { Literal(0), Local(0), Local(1) }),
            new Sys4Instruction(0x8C, 0x134, "dequeue-integer", new[] { Literal(0), Local(2), Local(3) }),
            new Sys4Instruction(0xA8, 0x134, "dequeue-integer", new[] { Literal(0), Local(4), Local(5) }),
            new Sys4Instruction(0xC4, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xC8));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 7 ||
            vm.EntryControlState.Progress != 7 || vm.IntegerQueueResetCount != 1 ||
            vm.IntegerQueueEnqueueCount != 2 || vm.IntegerQueueDequeueCount != 2 ||
            vm.IntegerQueueEmptyReadCount != 1 ||
            !vm.TryGetLocalInteger(0, out var firstPresent) || firstPresent != 1 ||
            !vm.TryGetLocalInteger(1, out var firstValue) || firstValue != 37 ||
            !vm.TryGetLocalInteger(2, out var secondPresent) || secondPresent != 1 ||
            !vm.TryGetLocalInteger(3, out var secondValue) || secondValue != 91 ||
            !vm.TryGetLocalInteger(4, out var emptyPresent) || emptyPresent != 0 ||
            !vm.TryGetLocalInteger(5, out var emptyValue) || emptyValue != 0)
            throw new InvalidOperationException("Native integer queue FIFO/reset/empty-read contract differs.");

        var invalid = new Sys4Vm();
        var invalidTrace = invalid.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x132, "reset-invalid-integer-queue", new[] { Literal(11) })
        }, 0x48));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalid.EntryControlState.Progress != 3 || invalid.IntegerQueueResetCount != 0)
            throw new InvalidOperationException("Integer queue accepted native out-of-range index or mutated before failure.");
    }

    private static void TestVmSceneBootstrapState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint index) => new(9, index);
        var vm = new Sys4Vm();
        vm.TransitionState.SetNativeControlFlag(0x200);
        vm.SceneEntityState.Set(7,
            new Sys4RawVector3(unchecked((int)0x3F800000), unchecked((int)0x40000000), unchecked((int)0x40400000)),
            new Sys4RawVector3(unchecked((int)0x40800000), unchecked((int)0x40A00000), unchecked((int)0x40C00000)));
        vm.SceneEntityState.SetScalar(7, 77);
        vm.SceneEntityState.SetScalar(8, 88);
        vm.RenderState.LoadTexture(33, 3, -1, 2, 2);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0xB8, "reset-bgm", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x218, "read-entity-primary-vector",
                new[] { Literal(7), Local(0), Local(1), Local(2) }),
            new Sys4Instruction(0x64, 0x21A, "read-entity-secondary-vector",
                new[] { Literal(7), Local(3), Local(4), Local(5) }),
            new Sys4Instruction(0x88, 0x218, "read-missing-entity-primary-vector",
                new[] { Literal(99), Local(6), Local(7), Local(8) }),
            new Sys4Instruction(0xAC, 0x215, "read-active-entity-scalar",
                new[] { Local(9), Literal(7) }),
            new Sys4Instruction(0xC0, 0x215, "read-missing-entity-scalar",
                new[] { Local(10), Literal(99) }),
            new Sys4Instruction(0xD4, 0x216, "read-surface-resource-identity",
                new[] { Local(11), Literal(3) }),
            new Sys4Instruction(0xE8, 0x214, "swap-entities", new[] { Literal(7), Literal(8) }),
            new Sys4Instruction(0xFC, 0x215, "read-swapped-entity-scalar",
                new[] { Local(12), Literal(7) }),
            new Sys4Instruction(0x110, 0x217, "write-entity-primary-vector",
                new[] { Literal(7), Literal(1), Literal(2), Literal(3) }),
            new Sys4Instruction(0x134, 0x219, "write-entity-secondary-vector",
                new[] { Literal(9), Literal(4), Literal(5), Literal(6) }),
            new Sys4Instruction(0x158, 0x218, "read-written-primary-vector",
                new[] { Literal(7), Local(13), Local(14), Local(15) }),
            new Sys4Instruction(0x17C, 0x21A, "read-written-secondary-vector",
                new[] { Literal(9), Local(16), Local(17), Local(18) }),
            new Sys4Instruction(0x1A0, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x1A4));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 14 ||
            vm.AudioState.BgmResetCount != 1 || vm.AudioState.BgmFadeCompletionCount != 1 ||
            (vm.TransitionState.NativeControlFlags & 0x200) != 0 ||
            vm.SceneEntityState.PrimaryReadCount != 3 || vm.SceneEntityState.SecondaryReadCount != 2 ||
            vm.SceneEntityState.MissingReadCount != 1 || vm.SceneEntityState.ScalarReadCount != 3 ||
            vm.SceneEntityState.ScalarMissingReadCount != 1 || vm.RenderState.TextureResourceQueryCount != 1 ||
            vm.SceneEntityState.SwapOrMoveCount != 1 || vm.SceneEntityState.PrimaryWriteCount != 1 ||
            vm.SceneEntityState.SecondaryWriteCount != 1 || vm.SceneEntityState.CreatedOnWriteCount != 1 ||
            vm.SceneEntityState.DirtyMarkCount != 3 || vm.EntryControlState.Progress != 9 ||
            !vm.TryGetLocalInteger(0, out var primaryX) || primaryX != 1 ||
            !vm.TryGetLocalInteger(1, out var primaryY) || primaryY != 2 ||
            !vm.TryGetLocalInteger(2, out var primaryZ) || primaryZ != 3 ||
            !vm.TryGetLocalInteger(3, out var secondaryX) || secondaryX != 4 ||
            !vm.TryGetLocalInteger(4, out var secondaryY) || secondaryY != 5 ||
            !vm.TryGetLocalInteger(5, out var secondaryZ) || secondaryZ != 6 ||
            !vm.TryGetLocalInteger(6, out var missingX) || missingX != 0 ||
            !vm.TryGetLocalInteger(7, out var missingY) || missingY != 0 ||
            !vm.TryGetLocalInteger(8, out var missingZ) || missingZ != 0 ||
            !vm.TryGetLocalInteger(9, out var scalar) || scalar != 77 ||
            !vm.TryGetLocalInteger(10, out var missingScalar) || missingScalar != -1 ||
            !vm.TryGetLocalInteger(11, out var tableScalar) || tableScalar != 33 ||
            !vm.TryGetLocalInteger(12, out var swappedScalar) || swappedScalar != 88 ||
            !vm.TryGetLocalInteger(13, out var writtenPrimaryX) || writtenPrimaryX != 1 ||
            !vm.TryGetLocalInteger(14, out var writtenPrimaryY) || writtenPrimaryY != 2 ||
            !vm.TryGetLocalInteger(15, out var writtenPrimaryZ) || writtenPrimaryZ != 3 ||
            !vm.TryGetLocalInteger(16, out var writtenSecondaryX) || writtenSecondaryX != 4 ||
            !vm.TryGetLocalInteger(17, out var writtenSecondaryY) || writtenSecondaryY != 5 ||
            !vm.TryGetLocalInteger(18, out var writtenSecondaryZ) || writtenSecondaryZ != 6 ||
            !vm.SceneEntityState.TryGetWrittenSecondaryVector(9, out var presentationPosition) ||
            presentationPosition.X != unchecked((int)0x40800000) ||
            presentationPosition.Y != unchecked((int)0x40A00000) ||
            vm.SceneEntityState.TryGetWrittenSecondaryVector(7, out _))
            throw new InvalidOperationException("Scene-bootstrap BGM, vector, or scalar behavior differs from native evidence.");

        var typedVm = new Sys4Vm();
        typedVm.SceneEntityState.Set(4,
            new Sys4RawVector3(BitConverter.SingleToInt32Bits(1.5f),
                BitConverter.SingleToInt32Bits(-2.25f), BitConverter.SingleToInt32Bits(0.125f)), default);
        var typedTrace = typedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x218, "read-fractional-vector-to-float-cells", new[]
            {
                Literal(4), new Sys4Argument(10, 0), new Sys4Argument(10, 1), new Sys4Argument(10, 2)
            }),
            new Sys4Instruction(0x60, 0x217, "write-fractional-vector-from-float-cells", new[]
            {
                Literal(5), new Sys4Argument(10, 0), new Sys4Argument(10, 1), new Sys4Argument(10, 2)
            }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88));
        if (typedTrace.StopReason != Sys4VmStopReason.Completed ||
            !typedVm.TryGetLocalFloat(0, out var floatX) || floatX != 1.5f ||
            !typedVm.TryGetLocalFloat(1, out var floatY) || floatY != -2.25f ||
            !typedVm.TryGetLocalFloat(2, out var floatZ) || floatZ != 0.125f ||
            !typedVm.SceneEntityState.TryGet(5, out var typedWritten) ||
            typedWritten.Primary.X != BitConverter.SingleToInt32Bits(1.5f) ||
            typedWritten.Primary.Y != BitConverter.SingleToInt32Bits(-2.25f) ||
            typedWritten.Primary.Z != BitConverter.SingleToInt32Bits(0.125f))
            throw new InvalidOperationException("Entity vector float destinations lost fractional values.");
    }

    private static void TestVmEntityPresentation1FDState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument FloatLiteral(float value) =>
            new(1, unchecked((uint)BitConverter.SingleToInt32Bits(value)));
        var vm = new Sys4Vm();
        vm.SceneEntityState.Set(7, new Sys4RawVector3(1, 2, 3), new Sys4RawVector3(4, 5, 6));
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FD, "set-existing-normalized-presentation-vector",
                new[] { Literal(7), Literal(300), Literal(-200), Literal(100) }),
            new Sys4Instruction(0x60, 0x1FD, "set-missing-normalized-presentation-vector",
                new[] { Literal(9), Literal(int.MaxValue), Literal(0), Literal(0) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88));
        var maxRaw = BitConverter.SingleToInt32Bits((float)(int.MaxValue / 100.0));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 9 ||
            vm.SceneEntityState.Presentation1FDCallCount != 2 ||
            vm.SceneEntityState.Presentation1FDCreatedCount != 1 ||
            vm.SceneEntityState.Presentation1FDWriteCount != 2 ||
            vm.SceneEntityState.LastPresentation1FDEntityId != 9 ||
            vm.SceneEntityState.DirtyMarkCount != 2 ||
            !vm.SceneEntityState.TryGetPresentation1FD(7, out var existing) ||
            existing.NativeField68 != 1 ||
            existing.NativeVectorAt6C.X != unchecked((int)0x40400000) ||
            existing.NativeVectorAt6C.Y != unchecked((int)0xC0000000) ||
            existing.NativeVectorAt6C.Z != unchecked((int)0x3F800000) ||
            !vm.SceneEntityState.TryGetPresentation1FD(9, out var created) ||
            created.NativeField68 != 1 || created.NativeVectorAt6C.X != maxRaw ||
            created.NativeVectorAt6C.Y != 0 || created.NativeVectorAt6C.Z != 0 ||
            !vm.SceneEntityState.TryGet(9, out var ensured) || ensured.ScalarActive)
            throw new InvalidOperationException("Entity 0x1FD normalization, creation, field, vector, or dirty behavior differs from native evidence.");

        vm.SceneEntityState.SwapOrMove(7, 11);
        if (vm.SceneEntityState.TryGetPresentation1FD(7, out _) ||
            !vm.SceneEntityState.TryGetPresentation1FD(11, out var moved) ||
            moved.NativeVectorAt6C.X != unchecked((int)0x40400000))
            throw new InvalidOperationException("Complete entity move detached 0x1FD presentation state.");

        var orderVm = new Sys4Vm();
        var orderTrace = orderVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FD, "invalid-ordered-normalized-presentation-vector",
                new[] { new Sys4Argument(0xEF, 0), new Sys4Argument(0xEE, 0), Literal(0), Literal(0) })
        }, 0x60));
        if (orderTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            orderVm.EntryControlState.Progress != 9 ||
            orderVm.SceneEntityState.Presentation1FDCallCount != 0)
            throw new InvalidOperationException("Entity 0x1FD invalid operand mutated presentation state.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FD, "malformed-normalized-presentation-vector",
                new[] { Literal(7), Literal(1), Literal(2) })
        }, 0x58));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 ||
            malformedVm.SceneEntityState.Presentation1FDCallCount != 0)
            throw new InvalidOperationException("Malformed entity 0x1FD mutated runtime state.");

        var fractionalVm = new Sys4Vm();
        var fractionalTrace = fractionalVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FD, "set-fractional-scale",
                new[] { Literal(7), FloatLiteral(37.5f), FloatLiteral(62.5f), Literal(100) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x64));
        if (fractionalTrace.StopReason != Sys4VmStopReason.Completed ||
            !fractionalVm.SceneEntityState.TryGetPresentation1FD(7, out var fractional) ||
            fractional.NativeVectorAt6C.X != BitConverter.SingleToInt32Bits(0.375f) ||
            fractional.NativeVectorAt6C.Y != BitConverter.SingleToInt32Bits(0.625f) ||
            fractional.NativeVectorAt6C.Z != BitConverter.SingleToInt32Bits(1f))
            throw new InvalidOperationException("Entity 0x1FD lost typed fractional scale literals.");

        var scaledPixels = Sys4RenderPreview.BlitScaledForTest(new[]
        {
            new Color32(255, 0, 0, 255), new Color32(0, 0, 255, 255)
        }, 2, 1, new Sys4LayerRecord(7, 1, 0, 0, 2, 1, 0, 0), 3, 1, 1.5f, 1f);
        if (scaledPixels.Length != 3 || scaledPixels[0].r != 255 || scaledPixels[1].r != 255 ||
            scaledPixels[2].b != 255)
            throw new InvalidOperationException("Entity 0x1FD fractional scale did not reach pixel composition.");

        var additivePixel = Sys4RenderPreview.BlendLayerPixelForTest(
            new Color32(100, 80, 40, 255), new Color32(100, 80, 40, 255), 0xC0, 1);
        if (additivePixel.r != 175 || additivePixel.g != 140 || additivePixel.b != 70 ||
            additivePixel.a != 255)
            throw new InvalidOperationException("Layer property 0x203 mode 1 did not use additive highlight blending.");
    }

    private static void TestVmEntityPresentation1FEState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.SceneEntityState.Set(7, new Sys4RawVector3(1, 2, 3), new Sys4RawVector3(4, 5, 6));
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FE, "set-existing-axis-angle-presentation",
                new[] { Literal(7), Literal(0), Literal(0), Literal(1), Literal(90) }),
            new Sys4Instruction(0x68, 0x1FE, "set-missing-axis-angle-presentation",
                new[] { Literal(9), Literal(-2), Literal(3), Literal(int.MaxValue), Literal(-180) }),
            new Sys4Instruction(0x94, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x98));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 11 ||
            vm.SceneEntityState.Presentation1FECallCount != 2 ||
            vm.SceneEntityState.Presentation1FECreatedCount != 1 ||
            vm.SceneEntityState.Presentation1FEWriteCount != 2 ||
            vm.SceneEntityState.LastPresentation1FEEntityId != 9 ||
            vm.SceneEntityState.DirtyMarkCount != 2 ||
            !vm.SceneEntityState.TryGetPresentation1FE(7, out var existing) ||
            existing.NativeField68 != 1 || existing.AxisAt1EC.X != 0 || existing.AxisAt1EC.Y != 0 ||
            existing.AxisAt1EC.Z != unchecked((int)0x3F800000) ||
            existing.DegreesAt204 != unchecked((int)0x42B40000) ||
            existing.RadiansAtEC != unchecked((int)0x3FC90FDB) ||
            !vm.SceneEntityState.TryGetPresentation1FE(9, out var created) ||
            created.NativeField68 != 1 || created.AxisAt1EC.X != unchecked((int)0xC0000000) ||
            created.AxisAt1EC.Y != unchecked((int)0x40400000) ||
            created.AxisAt1EC.Z != BitConverter.SingleToInt32Bits((float)int.MaxValue) ||
            created.DegreesAt204 != unchecked((int)0xC3340000) ||
            created.RadiansAtEC != unchecked((int)0xC0490FDB) ||
            !vm.SceneEntityState.TryGet(9, out var ensured) || ensured.ScalarActive)
            throw new InvalidOperationException("Entity 0x1FE axis, angle, radians, creation, or dirty behavior differs from native evidence.");

        vm.SceneEntityState.SwapOrMove(7, 11);
        if (vm.SceneEntityState.TryGetPresentation1FE(7, out _) ||
            !vm.SceneEntityState.TryGetPresentation1FE(11, out var moved) ||
            moved.RadiansAtEC != unchecked((int)0x3FC90FDB))
            throw new InvalidOperationException("Complete entity move detached 0x1FE presentation state.");

        var orderVm = new Sys4Vm();
        var orderTrace = orderVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FE, "invalid-ordered-axis-angle-presentation",
                new[] { new Sys4Argument(0xEF, 0), new Sys4Argument(0xEE, 0), Literal(0), Literal(1), Literal(90) })
        }, 0x68));
        if (orderTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            orderVm.EntryControlState.Progress != 11 ||
            orderVm.SceneEntityState.Presentation1FECallCount != 0)
            throw new InvalidOperationException("Entity 0x1FE invalid operand mutated presentation state.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FE, "malformed-axis-angle-presentation",
                new[] { Literal(7), Literal(0), Literal(0), Literal(1) })
        }, 0x64));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 ||
            malformedVm.SceneEntityState.Presentation1FECallCount != 0)
            throw new InvalidOperationException("Malformed entity 0x1FE mutated runtime state.");
    }

    private static void TestVmEntityPresentation1FFState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.SceneEntityState.Set(7, new Sys4RawVector3(1, 2, 3), new Sys4RawVector3(4, 5, 6));
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FF, "set-existing-entity-presentation-vector",
                new[] { Literal(7), Literal(1), Literal(-2), Literal(int.MaxValue) }),
            new Sys4Instruction(0x60, 0x1FF, "set-missing-entity-presentation-vector",
                new[] { Literal(9), Literal(0), Literal(0), Literal(0) }),
            new Sys4Instruction(0x84, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x88));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 9 ||
            vm.SceneEntityState.Presentation1FFCallCount != 2 ||
            vm.SceneEntityState.Presentation1FFCreatedCount != 1 ||
            vm.SceneEntityState.Presentation1FFWriteCount != 2 ||
            vm.SceneEntityState.LastPresentation1FFEntityId != 9 ||
            vm.SceneEntityState.DirtyMarkCount != 2 ||
            !vm.SceneEntityState.TryGetPresentation1FF(7, out var existing) ||
            existing.NativeField68 != 1 ||
            existing.NativeVectorAt16C.X != unchecked((int)0x3F800000) ||
            existing.NativeVectorAt16C.Y != unchecked((int)0xC0000000) ||
            existing.NativeVectorAt16C.Z != unchecked((int)0x4F000000) ||
            !vm.SceneEntityState.TryGetPresentation1FF(9, out var created) ||
            created.NativeField68 != 1 || created.NativeVectorAt16C.X != 0 ||
            created.NativeVectorAt16C.Y != 0 || created.NativeVectorAt16C.Z != 0 ||
            !vm.SceneEntityState.TryGet(9, out var ensured) || ensured.ScalarActive)
            throw new InvalidOperationException("Entity 0x1FF creation, float conversion, field, vector, or dirty behavior differs from native evidence.");

        vm.SceneEntityState.SwapOrMove(7, 11);
        if (vm.SceneEntityState.TryGetPresentation1FF(7, out _) ||
            !vm.SceneEntityState.TryGetPresentation1FF(11, out var moved) ||
            moved.NativeVectorAt16C.Z != unchecked((int)0x4F000000))
            throw new InvalidOperationException("Complete entity move detached 0x1FF presentation state.");

        var orderVm = new Sys4Vm();
        var orderTrace = orderVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FF, "invalid-ordered-entity-presentation-vector",
                new[] { new Sys4Argument(0xEF, 0), new Sys4Argument(0xEE, 0), Literal(0), Literal(0) })
        }, 0x60));
        if (orderTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            orderVm.EntryControlState.Progress != 9 ||
            orderVm.SceneEntityState.Presentation1FFCallCount != 0)
            throw new InvalidOperationException("Entity 0x1FF invalid operand mutated presentation state.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1FF, "malformed-entity-presentation-vector",
                new[] { Literal(7), Literal(1), Literal(2) })
        }, 0x58));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 ||
            malformedVm.SceneEntityState.Presentation1FFCallCount != 0)
            throw new InvalidOperationException("Malformed entity 0x1FF mutated runtime state.");
    }

    private static void TestVmEntityComposition223State(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x223, "set-entity-composition", new[]
            {
                Literal(10), Literal(20), Literal(30), Literal(40),
                Literal(50), Literal(60), Literal(70), Literal(80)
            }),
            new Sys4Instruction(0x80, 0x223, "replace-entity-composition", new[]
            {
                Literal(10), Literal(21), Literal(31), Literal(41),
                Literal(51), Literal(61), Literal(71), Literal(81)
            }),
            new Sys4Instruction(0xC4, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0xC8));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 17 || vm.SceneEntityState.Composition223CallCount != 2 ||
            vm.SceneEntityState.Composition223CreatedCount != 1 ||
            vm.SceneEntityState.Composition223SourceEnsureCount != 2 ||
            vm.SceneEntityState.LastComposition223TargetId != 10 ||
            !vm.SceneEntityState.TryGet(20, out _) || !vm.SceneEntityState.TryGet(21, out _) ||
            !vm.SceneEntityState.TryGetComposition223(10, out var state) ||
            state.NativeField0 != 0 || state.NativeField4 != 0 || state.NativeField8 != 71 ||
            state.NativeFieldC != 81 || state.SourceEntityIdAt10 != 21 || state.NativeField14 != 31 ||
            state.NativeField1C != 41 || state.NativeField18 != 51 || state.NativeField20 != 61)
            throw new InvalidOperationException("Entity composition 0x223 creation, replacement, or native field mapping differs from evidence.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x223, "invalid-entity-composition", new[]
            {
                new Sys4Argument(0xEF, 0), Literal(2), Literal(3), Literal(4),
                Literal(5), Literal(6), Literal(7), Literal(8)
            })
        }, 0x80));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidVm.EntryControlState.Progress != 17 ||
            invalidVm.SceneEntityState.Composition223CallCount != 0)
            throw new InvalidOperationException("Entity composition 0x223 accepted invalid operand or mutated state.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x223, "malformed-entity-composition",
                new[] { Literal(1), Literal(2), Literal(3), Literal(4), Literal(5), Literal(6), Literal(7) })
        }, 0x7C));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 ||
            malformedVm.SceneEntityState.Composition223CallCount != 0)
            throw new InvalidOperationException("Malformed entity composition 0x223 mutated runtime state.");
    }

    private static void TestVmSpriteBatch20AState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));

        var vm = new Sys4Vm();
        vm.SpriteBatchState.CurrentGroupId = 7;
        vm.SpriteBatchState.CurrentCellIndex = 11;
        vm.TransitionState.SetNativeControlFlag(0x40000000u);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x20A, "render-explicit-sprite-batch", new[] { Literal(3) }),
            new Sys4Instruction(0x48, 0x20A, "render-current-sprite-batch", new[] { Literal(0) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.EntryControlState.Progress != 3 || vm.SpriteBatchState.GroupRenderCount != 2 ||
            vm.SpriteBatchState.CellRenderCount != 2 || vm.SpriteBatchState.LastGroupId != 7 ||
            vm.SpriteBatchState.LastCellIndex != 11 || vm.SpriteBatchState.LastCellMode != 0)
            throw new InvalidOperationException("Sprite-batch 0x20A group/current-cell submission differs from native evidence.");

        var gatedVm = new Sys4Vm();
        gatedVm.SpriteBatchState.UseActiveScriptControlFlags = true;
        gatedVm.SpriteBatchState.ActiveScriptControlFlags = 0;
        gatedVm.TransitionState.SetNativeControlFlag(0x40000000u);
        var gatedTrace = gatedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x20A, "render-gated-sprite-batch", new[] { Literal(int.MinValue) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x4C));
        if (gatedTrace.StopReason != Sys4VmStopReason.Completed || gatedTrace.ExecutedInstructionCount != 2 ||
            gatedVm.SpriteBatchState.GroupRenderCount != 1 || gatedVm.SpriteBatchState.CellRenderCount != 0 ||
            gatedVm.SpriteBatchState.LastGroupId != int.MinValue)
            throw new InvalidOperationException("Sprite-batch 0x20A active-script flag gate or signed ID handling differs.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x20A, "invalid-sprite-batch", new[] { new Sys4Argument(0xEF, 0) })
        }, 0x48));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidVm.EntryControlState.Progress != 3 || invalidVm.SpriteBatchState.GroupRenderCount != 0)
            throw new InvalidOperationException("Invalid sprite-batch 0x20A operand mutated batch state.");

        var malformedVm = new Sys4Vm();
        var malformedTrace = malformedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x20A, "malformed-sprite-batch", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (malformedTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedVm.EntryControlState.Progress != 0 || malformedVm.SpriteBatchState.GroupRenderCount != 0)
            throw new InvalidOperationException("Malformed sprite-batch 0x20A mutated runtime state.");
    }

    private static void TestVmSceneAuxiliaryState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var primary = new Sys4RawVector3(1, 2, 3);
        var secondary = new Sys4RawVector3(4, 5, 6);
        vm.SceneEntityState.Set(7, primary, secondary);
        vm.SceneEntityState.SetScalar(7, 77);
        vm.TransitionState.SetNative238(700);
        vm.TransitionState.SetNative24E(0);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x242, "write-entity-native-field-2d0",
                new[] { Literal(7), Literal(91) }),
            new Sys4Instruction(0x50, 0x242, "write-missing-entity-native-field-2d0",
                new[] { Literal(9), Literal(-3) }),
            new Sys4Instruction(0x64, 0x243, "reset-native-transition-fields",
                Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x68, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x6C));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 4 ||
            vm.SceneEntityState.AuxiliaryWriteCount != 2 || vm.SceneEntityState.AuxiliaryCreatedCount != 1 ||
            vm.SceneEntityState.DirtyMarkCount != 0 ||
            !vm.SceneEntityState.TryGet(7, out var existing) || existing.NativeField2D0 != 91 ||
            existing.Primary.X != 1 || existing.Primary.Y != 2 || existing.Primary.Z != 3 ||
            existing.Secondary.X != 4 || existing.Secondary.Y != 5 || existing.Secondary.Z != 6 ||
            existing.ActiveScalar != 77 || !existing.ScalarActive ||
            !vm.SceneEntityState.TryGetNativeField2D0(9, out var createdValue) || createdValue != -3 ||
            vm.EntryControlState.Progress != 1 || vm.TransitionState.Opcode243Count != 1 ||
            vm.TransitionState.NativeField55DFC != 1 || vm.TransitionState.NativeField55E04 != 0 ||
            vm.TransitionState.NativeField55E08 != 0)
            throw new InvalidOperationException("Entity +0x2D0 write or transition reset differs from native evidence.");

        var guardedVm = new Sys4Vm();
        guardedVm.TransitionState.SetNative238(701);
        guardedVm.TransitionState.SetNative24E(2);
        var guardedTrace = guardedVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x243, "guarded-native-transition-reset",
                Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44));
        if (guardedTrace.StopReason != Sys4VmStopReason.Completed ||
            guardedVm.EntryControlState.Progress != 1 || guardedVm.TransitionState.Opcode243Count != 1 ||
            guardedVm.TransitionState.NativeField55DFC != 0 ||
            guardedVm.TransitionState.NativeField55E08 != 701 ||
            guardedVm.TransitionState.NativeField55E0C != 2)
            throw new InvalidOperationException("Transition bit-2 guard failed to preserve native fields.");
    }

    private static void TestVmSceneTransformState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        vm.SceneEntityState.Set(7, new Sys4RawVector3(1, 2, 3), new Sys4RawVector3(4, 5, 6));
        vm.SceneEntityState.SetScalar(7, 77);
        vm.SceneEntityState.Set(20, default, default);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x21E, "set-entity-matrix-channel-21e",
                new[] { Literal(7), Literal(8), Literal(9), Literal(100), Literal(250), Literal(-50) }),
            new Sys4Instruction(0x70, 0x21F, "set-entity-axis-rotation",
                new[] { Literal(7), Literal(10), Literal(11), Literal(0), Literal(0), Literal(1), Literal(90) }),
            new Sys4Instruction(0xAC, 0x220, "set-entity-matrix-channel-220",
                new[] { Literal(7), Literal(12), Literal(13), Literal(2), Literal(3), Literal(4) }),
            new Sys4Instruction(0xE0, 0x21E, "skip-inactive-entity-matrix-channel-21e",
                new[] { Literal(20), Literal(21), Literal(22), Literal(100), Literal(100), Literal(100) }),
            new Sys4Instruction(0x114, 0x220, "ensure-missing-inactive-entity",
                new[] { Literal(30), Literal(31), Literal(32), Literal(1), Literal(1), Literal(1) }),
            new Sys4Instruction(0x148, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x14C));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 6 ||
            vm.EntryControlState.Progress != 13 || vm.SceneEntityState.Transform21ECallCount != 2 ||
            vm.SceneEntityState.Transform21FCallCount != 1 || vm.SceneEntityState.Transform220CallCount != 2 ||
            vm.SceneEntityState.TransformAppliedCount != 3 ||
            vm.SceneEntityState.TransformInactiveSkipCount != 2 ||
            vm.SceneEntityState.TransformCreatedCount != 1 ||
            vm.SceneEntityState.TransformSecondaryDirtyMarkCount != 3 ||
            vm.SceneEntityState.DirtyMarkCount != 4 ||
            !vm.SceneEntityState.TryGetTransform(7, out var state) || !state.NativeFlag2 ||
            state.NativeField34 != 0 || state.NativeField68 != 1 ||
            state.Transform21E.NativeField3C != 8 || state.Transform21E.NativeField50 != 9 ||
            state.Transform21E.MatrixParametersAtAC.X != unchecked((int)0x3F800000) ||
            state.Transform21E.MatrixParametersAtAC.Y != unchecked((int)0x40200000) ||
            state.Transform21E.MatrixParametersAtAC.Z != unchecked((int)0xBF000000) ||
            state.Transform21F.NativeField40 != 10 || state.Transform21F.NativeField54 != 11 ||
            state.Transform21F.AxisAt1F8.X != 0 || state.Transform21F.AxisAt1F8.Y != 0 ||
            state.Transform21F.AxisAt1F8.Z != unchecked((int)0x3F800000) ||
            state.Transform21F.DegreesAt208 != unchecked((int)0x42B40000) ||
            state.Transform21F.Radians != unchecked((int)0x3FC90FDB) ||
            state.Transform220.NativeField44 != 12 || state.Transform220.NativeField58 != 13 ||
            state.Transform220.MatrixParametersAt1AC.X != unchecked((int)0x40000000) ||
            state.Transform220.MatrixParametersAt1AC.Y != unchecked((int)0x40400000) ||
            state.Transform220.MatrixParametersAt1AC.Z != unchecked((int)0x40800000) ||
            vm.SceneEntityState.TryGetTransform(20, out _) || vm.SceneEntityState.TryGetTransform(30, out _) ||
            !vm.SceneEntityState.TryGet(30, out var ensured) || ensured.ScalarActive)
            throw new InvalidOperationException("Triple-entity transform family differs from native fields, conversion, or active guard.");
        vm.SceneEntityState.SwapOrMove(7, 40);
        if (vm.SceneEntityState.TryGetTransform(7, out _) ||
            !vm.SceneEntityState.TryGetTransform(40, out var movedState) ||
            movedState.Transform21F.Radians != unchecked((int)0x3FC90FDB) ||
            vm.SceneEntityState.TryGet(7, out _) || !vm.SceneEntityState.TryGet(40, out var movedEntity) ||
            movedEntity.ActiveScalar != 77)
            throw new InvalidOperationException("Complete entity move detached transform-family state.");

        var timed = new Sys4SceneEntityState();
        timed.Set(1, default, default);
        timed.SetScalar(1, 1);
        timed.ApplyPresentation1FD(1, new Sys4RawVector3(
            BitConverter.SingleToInt32Bits(1f), BitConverter.SingleToInt32Bits(1f),
            BitConverter.SingleToInt32Bits(1f)));
        timed.ApplyPresentation1FE(1, new Sys4RawVector3(0, 0, BitConverter.SingleToInt32Bits(1f)),
            0, 0);
        timed.ApplyPresentation1FF(1, default);
        timed.ApplyTransform21E(1, 16, 32, new Sys4RawVector3(
            BitConverter.SingleToInt32Bits(2f), BitConverter.SingleToInt32Bits(3f),
            BitConverter.SingleToInt32Bits(1f)));
        timed.ApplyTransform21F(1, 16, 32,
            new Sys4RawVector3(0, 0, BitConverter.SingleToInt32Bits(1f)),
            BitConverter.SingleToInt32Bits(90f), BitConverter.SingleToInt32Bits((float)(Math.PI / 2.0)));
        timed.ApplyTransform220(1, 16, 32, new Sys4RawVector3(
            BitConverter.SingleToInt32Bits(10f), BitConverter.SingleToInt32Bits(-4f), 0));
        timed.AdvanceAnimations(16);
        timed.TryGetEffectiveScale(1, out var delayedScale);
        timed.TryGetEffectiveTranslation(1, out var delayedTranslation);
        if (BitConverter.Int32BitsToSingle(delayedScale.X) != 1f ||
            BitConverter.Int32BitsToSingle(delayedTranslation.X) != 0f)
            throw new InvalidOperationException("Entity transform changed during native delay window.");
        timed.AdvanceAnimations(16);
        timed.TryGetEffectiveScale(1, out delayedScale);
        if (BitConverter.Int32BitsToSingle(delayedScale.X) != 1f)
            throw new InvalidOperationException("Entity transform changed at native delay boundary.");
        timed.AdvanceAnimations(16);
        timed.TryGetEffectiveScale(1, out var midpointScale);
        timed.TryGetEffectiveTranslation(1, out var midpointTranslation);
        timed.TryGetEffectiveAffine2D(1, out var midpointAffine);
        if (BitConverter.Int32BitsToSingle(midpointScale.X) != 1.5f ||
            BitConverter.Int32BitsToSingle(midpointScale.Y) != 2f ||
            BitConverter.Int32BitsToSingle(midpointTranslation.X) != 5f ||
            BitConverter.Int32BitsToSingle(midpointTranslation.Y) != -2f ||
            Math.Abs(midpointAffine.M11 - 0.75f) > 0.0001f ||
            Math.Abs(midpointAffine.M12 - 0.75f) > 0.0001f ||
            Math.Abs(midpointAffine.M21 + 1f) > 0.0001f ||
            Math.Abs(midpointAffine.M22 - 1f) > 0.0001f)
            throw new InvalidOperationException("Entity transform midpoint differs from native linear matrix interpolation.");
        timed.AdvanceAnimations(16);
        timed.TryGetEffectiveScale(1, out var completedScale);
        timed.TryGetEffectiveTranslation(1, out var completedTranslation);
        if (!timed.TryGetTransform(1, out var completedState) || completedState.NativeFlag2 ||
            completedState.NativeField34 != 0 ||
            BitConverter.Int32BitsToSingle(completedScale.X) != 2f ||
            BitConverter.Int32BitsToSingle(completedTranslation.X) != 10f ||
            !timed.TryGetPresentation1FE(1, out var completedRotation) ||
            BitConverter.Int32BitsToSingle(completedRotation.RadiansAtEC) != (float)(Math.PI / 2.0))
            throw new InvalidOperationException("Entity transform targets did not commit exactly at native completion time.");
    }

    private static void TestVmSceneControlState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x21B, "set-native-scene-control-false", new[] { Literal(0) }),
            new Sys4Instruction(0x48, 0x21B, "set-native-scene-control-negative", new[] { Literal(-7) }),
            new Sys4Instruction(0x54, 0x21B, "set-native-scene-control-minimum", new[] { Literal(int.MinValue) }),
            new Sys4Instruction(0x60, 0x21B, "clear-native-scene-control", new[] { Literal(0) }),
            new Sys4Instruction(0x6C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x70));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 5 ||
            vm.EntryControlState.Progress != 3 || vm.SceneControlState.NativeField9D73C != 0 ||
            vm.SceneControlState.Opcode21BWriteCount != 4 ||
            vm.SceneControlState.Opcode21BTrueWriteCount != 2 ||
            vm.SceneControlState.Opcode21BFalseWriteCount != 2)
            throw new InvalidOperationException("Scene-control opcode 0x21B differs from native boolean normalization.");
    }

    private static void TestVmEngineQueries(Sys4Header header)
    {
        static Sys4Argument Local(uint index) => new(9, index);
        static Sys4Script Script(Sys4Header header) => new(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1C7, "query-native-control-flag-08000000", new[] { Local(0) }),
            new Sys4Instruction(0x48, 0x1CC, "query-native-field-7207c", new[] { Local(1) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x58);

        var clearVm = new Sys4Vm();
        var clearTrace = clearVm.Run(Script(header));
        if (clearTrace.StopReason != Sys4VmStopReason.Completed || clearTrace.ExecutedInstructionCount != 3 ||
            clearVm.EntryControlState.Progress != 3 ||
            !clearVm.TryGetLocalInteger(0, out var clearFlag) || clearFlag != 0 ||
            !clearVm.TryGetLocalInteger(1, out var clearLatch) || clearLatch != 0 ||
            clearVm.EngineQueryState.Opcode1C7QueryCount != 1 ||
            clearVm.EngineQueryState.Opcode1CCQueryCount != 1)
            throw new InvalidOperationException("Clear engine-query state differs from native result publisher.");

        var setVm = new Sys4Vm();
        setVm.TransitionState.SetNativeControlFlag(0x08000000u);
        setVm.TextState.SetNativeField7207C(1);
        var setTrace = setVm.Run(Script(header));
        if (setTrace.StopReason != Sys4VmStopReason.Completed || setTrace.ExecutedInstructionCount != 3 ||
            setVm.EntryControlState.Progress != 3 ||
            !setVm.TryGetLocalInteger(0, out var setFlag) || setFlag != 1 ||
            !setVm.TryGetLocalInteger(1, out var setLatch) || setLatch != 1 ||
            setVm.TransitionState.NativeControlFlags != 0x08000000u || setVm.TextState.NativeField7207C != 1 ||
            setVm.EngineQueryState.Opcode1C7QueryCount != 1 ||
            setVm.EngineQueryState.Opcode1CCQueryCount != 1)
            throw new InvalidOperationException("Set engine-query state mutated source fields or returned wrong values.");
    }

    private static void TestVmSceneObjectRegistry(Sys4Header header)
    {
        static Sys4Script Script(Sys4Header header) => new(header, new[]
        {
            new Sys4Instruction(0x3C, 0x224, "reset-scene-object-registry", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x44);

        var emptyVm = new Sys4Vm();
        var emptyTrace = emptyVm.Run(Script(header));
        if (emptyTrace.StopReason != Sys4VmStopReason.Completed || emptyTrace.ExecutedInstructionCount != 2 ||
            emptyVm.EntryControlState.Progress != 1 || emptyVm.SceneObjectRegistryState.ResetCount != 1 ||
            emptyVm.SceneObjectRegistryState.NativeTopLevelCount != 0 ||
            emptyVm.SceneObjectRegistryState.RecursiveCleanupCount != 0 ||
            emptyVm.SceneObjectRegistryState.FreedNodeCount != 0 ||
            !emptyVm.SceneObjectRegistryState.SentinelLinksRestored)
            throw new InvalidOperationException("Empty scene-object registry reset differs from native sentinel contract.");

        var populatedVm = new Sys4Vm();
        var first = populatedVm.SceneObjectRegistryState.AddRoot(10);
        first.AddChild(11).AddChild(12);
        first.AddChild(13);
        populatedVm.SceneObjectRegistryState.AddRoot(20);
        var populatedTrace = populatedVm.Run(Script(header));
        if (populatedTrace.StopReason != Sys4VmStopReason.Completed || populatedTrace.ExecutedInstructionCount != 2 ||
            populatedVm.EntryControlState.Progress != 1 || populatedVm.SceneObjectRegistryState.ResetCount != 1 ||
            populatedVm.SceneObjectRegistryState.NativeTopLevelCount != 0 ||
            populatedVm.SceneObjectRegistryState.RecursiveCleanupCount != 5 ||
            populatedVm.SceneObjectRegistryState.FreedNodeCount != 5 ||
            !populatedVm.SceneObjectRegistryState.SentinelLinksRestored)
            throw new InvalidOperationException("Hierarchical scene-object registry reset differs from native recursive cleanup.");
    }

    private static void TestVmMouseRegionState(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x90, "register-mouse-region", new[]
            {
                Literal(10), Literal(20), Literal(30), Literal(40),
                Literal(-1), Literal(-1), Literal(26)
            }),
            new Sys4Instruction(0x78, 0x97, "update-mouse-region", new[]
            {
                Literal(10), Literal(20), Literal(30), Literal(40), Literal(77)
            }),
            new Sys4Instruction(0xA4, 0x2, "exit", System.Array.Empty<Sys4Argument>())
        }, 0xA8));
        var region = vm.MouseRegionState.Regions[0];
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            vm.MouseRegionState.Count != 1 || vm.MouseRegionState.RegistrationCount != 1 ||
            vm.MouseRegionState.UpdateCount != 1 || vm.MouseRegionState.UpdateMissCount != 0 ||
            vm.MouseRegionState.OwnerScriptName != "root" || region.X != 10 || region.Y != 20 ||
            region.Right != 40 || region.Bottom != 60 || region.PrimaryTargetWordOffset != -1 ||
            region.SecondaryTargetWordOffset != -1 || region.TertiaryTargetWordOffset != 26 ||
            region.MatchValue != 77)
            throw new InvalidOperationException("Mouse-region registration/update differs from native helper evidence.");

        var missingVm = new Sys4Vm();
        var missingTrace = missingVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x97, "update-mouse-region", new[]
            {
                Literal(1), Literal(2), Literal(3), Literal(4), Literal(5)
            }),
            new Sys4Instruction(0x68, 0x2, "exit", System.Array.Empty<Sys4Argument>())
        }, 0x6C));
        if (missingTrace.StopReason != Sys4VmStopReason.Completed ||
            missingVm.MouseRegionState.UpdateMissCount != 1 || missingVm.MouseRegionState.Count != 0)
            throw new InvalidOperationException("Mouse-region missing rectangle did not remain mutation-free.");

        var invalidVm = new Sys4Vm();
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x90, "register-mouse-region", new[]
            {
                Literal(0), Literal(0), Literal(1), Literal(1),
                Literal(-1), Literal(-1), Literal(0x4000)
            })
        }, 0x78));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand || invalidVm.MouseRegionState.Count != 0)
            throw new InvalidOperationException("Mouse-region accepted invalid callback target or mutated on failure.");

        var capacity = new Sys4MouseRegionState();
        for (var index = 0; index < Sys4MouseRegionState.Capacity; index++)
        {
            if (!capacity.TryRegister(new Sys4MouseRegion(index, 0, index + 1, 1, -1, -1, -1),
                    "capacity", out var capacityError))
                throw new InvalidOperationException(capacityError);
        }
        if (capacity.TryRegister(new Sys4MouseRegion(100, 0, 101, 1, -1, -1, -1),
                "overflow", out _) || capacity.Count != Sys4MouseRegionState.Capacity)
            throw new InvalidOperationException("Mouse-region accepted entry beyond native 100-record capacity.");

        var lifecycleVm = new Sys4Vm();
        lifecycleVm.InputState.SetPosition(15, 25);
        var lifecycleTrace = lifecycleVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x90, "register-mouse-region", new[]
            {
                Literal(10), Literal(20), Literal(10), Literal(10),
                Literal(-1), Literal(-1), Literal(-1)
            }),
            new Sys4Instruction(0x78, 0x94, "begin-mouse-region-tracking", System.Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x7C, 0x2, "exit", System.Array.Empty<Sys4Argument>())
        }, 0x80));
        if (lifecycleTrace.StopReason != Sys4VmStopReason.Completed ||
            lifecycleVm.MouseRegionState.ActiveRegionIndex != 0 ||
            lifecycleVm.MouseRegionState.TrackingBeginCount != 1 ||
            lifecycleVm.MouseRegionState.HitTestCount != 1 ||
            lifecycleVm.MouseRegionState.TrackingTimeoutMilliseconds != 10000 ||
            !lifecycleVm.MouseRegionState.TrackingInitialized ||
            !lifecycleVm.MouseRegionState.TrackingPending || !lifecycleVm.MouseRegionState.LifecycleLatch)
            throw new InvalidOperationException("Mouse-region tracking activation or inclusive first hit differs from native helpers.");

        var resetVm = new Sys4Vm();
        resetVm.InputState.SetPosition(15, 25);
        var resetTrace = resetVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x90, "register-mouse-region", new[]
            {
                Literal(10), Literal(20), Literal(10), Literal(10),
                Literal(-1), Literal(-1), Literal(-1)
            }),
            new Sys4Instruction(0x78, 0x94, "begin-mouse-region-tracking", System.Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x7C, 0x93, "reset-mouse-regions", System.Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x80, 0x88, "set-mouse-region-control", new[] { Literal(1) }),
            new Sys4Instruction(0x8C, 0x2, "exit", System.Array.Empty<Sys4Argument>())
        }, 0x90));
        if (resetTrace.StopReason != Sys4VmStopReason.Completed || resetVm.MouseRegionState.Count != 0 ||
            resetVm.MouseRegionState.ResetCount != 1 || resetVm.MouseRegionState.ActiveRegionIndex != -1 ||
            resetVm.MouseRegionState.TrackingPending || resetVm.MouseRegionState.LifecycleLatch ||
            resetVm.MouseRegionState.DeferredReset || resetVm.MouseRegionState.ControlValue != 1 ||
            !resetVm.MouseRegionState.ControlEnableRequested)
            throw new InvalidOperationException("Mouse-region reset/latch/control lifecycle differs from native handlers.");

        var deferredReset = new Sys4MouseRegionState();
        deferredReset.Reset();
        deferredReset.SetControl(0);
        if (!deferredReset.DeferredReset || deferredReset.ControlDisableCount != 1)
            throw new InvalidOperationException("Mouse-region idle reset or disabled control path differs from native handlers.");

        var handoffReset = new Sys4MouseRegionState();
        if (!handoffReset.TryRegister(new Sys4MouseRegion(0, 0, 1, 1, -1, -1, -1),
                "SC2000.BIN", out var handoffError))
            throw new InvalidOperationException(handoffError);
        handoffReset.ResetForScriptHandoff();
        if (handoffReset.Count != 0 || handoffReset.OwnerScriptName != "" || handoffReset.ResetCount != 1)
            throw new InvalidOperationException("Mouse-region script-handoff ownership was not retired.");
    }

    private static void TestVmPointer2DAndBlockCopy(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Global(uint index) => new(3, index);
        static Sys4Argument LocalPointer(uint index) => new(12, index);
        static Sys4Argument GlobalString(uint index) => new(5, index);
        static Sys4Argument LocalStringPointer(uint index) => new(14, index);

        var vm = new Sys4Vm();
        vm.SetGlobalString(13, "grid-value");
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { Global(100), Literal(11) }),
            new Sys4Instruction(0x50, 0x55, "mov", new[] { Global(101), Literal(22) }),
            new Sys4Instruction(0x64, 0x55, "mov", new[] { Global(102), Literal(33) }),
            new Sys4Instruction(0x78, 0x55, "mov", new[] { Global(103), Literal(44) }),
            new Sys4Instruction(0x8C, 0x12C, "index-pointer-2d",
                new[] { LocalPointer(0), Global(100), Literal(2), Literal(1), Literal(0) }),
            new Sys4Instruction(0xB8, 0x12C, "index-pointer-2d",
                new[] { LocalPointer(1), Global(200), Literal(2), Literal(0), Literal(0) }),
            new Sys4Instruction(0xE4, 0x1B0, "copy-integer-block",
                new[] { LocalPointer(0), LocalPointer(1), Literal(2) }),
            new Sys4Instruction(0x100, 0x6C, "zero-integer-block",
                new[] { LocalPointer(0), Literal(2) }),
            new Sys4Instruction(0x114, 0x12C, "index-pointer-2d",
                new[] { LocalStringPointer(0), GlobalString(10), Literal(2), Literal(1), Literal(1) }),
            new Sys4Instruction(0x140, 0x6E, "show-text",
                new[] { Literal(0), LocalStringPointer(0) }),
            new Sys4Instruction(0x154, 0x61, "index-pointer",
                new[] { LocalStringPointer(1), GlobalString(12), Literal(1) }),
            new Sys4Instruction(0x170, 0x6E, "show-text",
                new[] { Literal(0), LocalStringPointer(1) }),
            new Sys4Instruction(0x184, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x188));

        vm.TryGetGlobalInteger(200, out var copied0);
        vm.TryGetGlobalInteger(201, out var copied1);
        vm.TryGetGlobalInteger(102, out var cleared0);
        vm.TryGetGlobalInteger(103, out var cleared1);
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 13 ||
            vm.Pointer2DIndexCount != 3 || vm.IntegerBlockCopyCount != 1 ||
            vm.IntegerBlockCopyElementCount != 2 || copied0 != 33 || copied1 != 44 ||
            vm.IntegerZeroFillCount != 1 || vm.IntegerZeroFillElementCount != 2 ||
            cleared0 != 0 || cleared1 != 0 ||
            vm.TextState.TextEmissionCount != 2 || vm.TextState.LastText != "grid-value")
            throw new InvalidOperationException("2D pointer indexing, integer block copy, or zero fill differs from native evidence.");

        var invalidVm = new Sys4Vm();
        invalidVm.SetLocalIntegerPointer(0, 0);
        invalidVm.SetLocalIntegerPointer(1, 10);
        var invalidTrace = invalidVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1B0, "copy-integer-block",
                new[] { LocalPointer(0), LocalPointer(1), Literal(-1) })
        }, 0x58));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidVm.IntegerBlockCopyCount != 0 || invalidVm.IntegerBlockCopyElementCount != 0)
            throw new InvalidOperationException("Integer block copy accepted unsafe negative count.");

        var noOpVm = new Sys4Vm();
        var noOpTrace = noOpVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[] { Global(5), Literal(77) }),
            new Sys4Instruction(0x50, 0x6C, "zero-integer-block", new[] { Global(5), Literal(-1) }),
            new Sys4Instruction(0x64, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x68));
        if (noOpTrace.StopReason != Sys4VmStopReason.Completed || noOpVm.IntegerZeroFillCount != 1 ||
            noOpVm.IntegerZeroFillElementCount != 0 ||
            !noOpVm.TryGetGlobalInteger(5, out var retained) || retained != 77)
            throw new InvalidOperationException("Integer zero fill did not preserve native nonpositive-count no-op.");
    }

    private static void TestVmBootstrapPrimitives(Sys4Header header)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint index) => new(9, index);
        static Sys4Argument Global(uint index) => new(3, index);
        var vm = new Sys4Vm();
        vm.SetRandomSeed(1);
        var trace = vm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x143, "flush-module-handles", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x40, 0x60, "random-modulo", new[] { Local(0), Literal(10) }),
            new Sys4Instruction(0x54, 0x2D8, "fill-integer-block",
                new[] { Global(100), Literal(7), Literal(3) }),
            new Sys4Instruction(0x70, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x74));
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 4 ||
            vm.ModuleHandleFlushCount != 1 || vm.RandomModuloCount != 1 || vm.RandomPhase != 1 ||
            vm.LastRandomValue != 1 || !vm.TryGetLocalInteger(0, out var random) || random != 1 ||
            vm.IntegerFillCount != 1 || vm.IntegerFillElementCount != 3 ||
            !vm.TryGetGlobalInteger(100, out var first) || first != 7 ||
            !vm.TryGetGlobalInteger(102, out var last) || last != 7)
            throw new InvalidOperationException("INIT2 flush, MSVCRT random, or integer-fill contract differs.");

        vm.SetGlobalInteger(500, 123);
        vm.SetGlobalString(501, "bootstrap");
        var gameplay = new Sys4Vm();
        gameplay.ApplyGlobalDataSnapshot(vm.CaptureGlobalDataSnapshot());
        if (!gameplay.TryGetGlobalInteger(500, out var copiedInteger) || copiedInteger != 123 ||
            !gameplay.TryGetGlobalString(501, out var copiedString) || copiedString != "bootstrap" ||
            gameplay.ModuleHandleFlushCount != 0 || gameplay.RandomModuloCount != 0 ||
            gameplay.IntegerFillCount != 0)
            throw new InvalidOperationException("Bootstrap global snapshot leaked initializer execution counters.");
    }

    private static void TestVmValueOperations(Sys4Header header)
    {
        var instructions = new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(0, 2)
            }),
            new Sys4Instruction(0x50, 0x50, "add", new[]
            {
                new Sys4Argument(9, 1), new Sys4Argument(9, 0), new Sys4Argument(0, 3)
            }),
            new Sys4Instruction(0x6C, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var vm = new Sys4Vm();
        var trace = vm.Run(new Sys4Script(header, instructions, 0x70));
        var result = 0;
        if (trace.StopReason != Sys4VmStopReason.Completed || trace.ExecutedInstructionCount != 3 ||
            !vm.TryGetLocalInteger(1, out result) || result != 5)
            throw new InvalidOperationException(
                $"Expected completed 3-step trace and local[1]=5, got {trace.StopReason}/{trace.ExecutedInstructionCount}/{result}.");

        var shiftVm = new Sys4Vm();
        var shiftTrace = shiftVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x58, "sar", new[]
                { new Sys4Argument(9, 0), new Sys4Argument(0, unchecked((uint)-16)), new Sys4Argument(0, 2) }),
            new Sys4Instruction(0x58, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x5C));
        if (shiftTrace.StopReason != Sys4VmStopReason.Completed ||
            !shiftVm.TryGetLocalInteger(0, out var shifted) || shifted != -4)
            throw new InvalidOperationException("Arithmetic right shift did not preserve the native sign bit.");

        var setTbInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1BB, "set-tb", new[] { new Sys4Argument(0, 0) }),
            new Sys4Instruction(0x48, 0x1BB, "set-tb", new[] { new Sys4Argument(0, 1) }),
            new Sys4Instruction(0x54, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var setTbVm = new Sys4Vm();
        var beforeCount = 0;
        var afterStates = new List<uint>();
        setTbVm.BeforeInstruction += _ => beforeCount++;
        setTbVm.AfterInstruction += state => afterStates.Add(state.TbState);
        var setTbTrace = setTbVm.Run(new Sys4Script(header, setTbInstructions, 0x58));
        if (setTbTrace.StopReason != Sys4VmStopReason.Completed || setTbTrace.ExecutedInstructionCount != 3 ||
            setTbTrace.TbState != 0 || beforeCount != 3 || afterStates.Count != 3 ||
            afterStates[0] != 0x80000000 || afterStates[1] != 0)
            throw new InvalidOperationException("SetTB state transition or before/after hooks differ from native evidence.");

        var invalidSetTb = new[]
        {
            new Sys4Instruction(0x3C, 0x1BB, "set-tb", new[] { new Sys4Argument(0, 2) })
        };
        var invalidTrace = new Sys4Vm().Run(new Sys4Script(header, invalidSetTb, 0x48));
        if (invalidTrace.StopReason != Sys4VmStopReason.InvalidOperand || invalidTrace.ExecutedInstructionCount != 0)
            throw new InvalidOperationException("SetTB accepted a value outside the native 0/1 contract.");

        var restoreInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(3, 0x42) }),
            new Sys4Instruction(0x48, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(3, 0x43) }),
            new Sys4Instruction(0x54, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(6, 4) }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var restoreVm = new Sys4Vm();
        restoreVm.SetCurrentDataInteger(0x42, 77);
        restoreVm.SetGlobalIntegerPointer(4, 0x42);
        var restoreTrace = restoreVm.Run(new Sys4Script(header, restoreInstructions, 0x64));
        var restored = 0;
        var missing = -1;
        if (restoreTrace.StopReason != Sys4VmStopReason.Completed ||
            restoreTrace.ExecutedInstructionCount != 4 || restoreTrace.CurrentDataRestoreCount != 3 ||
            restoreVm.EntryControlState.Progress != 3 ||
            !restoreVm.TryGetGlobalInteger(0x42, out restored) || restored != 77 ||
            !restoreVm.TryGetGlobalInteger(0x43, out missing) || missing != 0)
            throw new InvalidOperationException("Current-data integer restore differs for hit, miss, or pointer target.");

        var storeVm = new Sys4Vm();
        storeVm.SetCurrentDataInteger(0x42, 11);
        storeVm.SetGlobalIntegerPointer(4, 0x42);
        var storeTrace = storeVm.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov",
                new[] { new Sys4Argument(3, 0x42), new Sys4Argument(0, unchecked((uint)-77)) }),
            new Sys4Instruction(0x50, 0x1A2, "store-current-data-int",
                new[] { new Sys4Argument(6, 4) }),
            new Sys4Instruction(0x5C, 0x55, "mov",
                new[] { new Sys4Argument(3, 0x42), new Sys4Argument(0, 0) }),
            new Sys4Instruction(0x70, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(3, 0x42) }),
            new Sys4Instruction(0x7C, 0x2, "exit", Array.Empty<Sys4Argument>())
        }, 0x80));
        if (storeTrace.StopReason != Sys4VmStopReason.Completed || storeTrace.ExecutedInstructionCount != 5 ||
            storeVm.EntryControlState.Progress != 3 || storeVm.CurrentDataStoreCount != 1 ||
            storeVm.CurrentDataRestoreCount != 1 || !storeVm.TryGetGlobalInteger(0x42, out var stored) ||
            stored != -77)
            throw new InvalidOperationException("Current-data integer store failed pointer canonicalization, overwrite, or inverse restore.");

        var invalidStore = new Sys4Vm();
        var invalidStoreTrace = invalidStore.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1A2, "store-current-data-int",
                new[] { new Sys4Argument(12, 99) })
        }, 0x48));
        if (invalidStoreTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidStore.EntryControlState.Progress != 3 || invalidStore.CurrentDataStoreCount != 0)
            throw new InvalidOperationException("Invalid current-data source mutated map or bypassed read-first failure.");

        var malformedStore = new Sys4Vm();
        var malformedStoreTrace = malformedStore.Run(new Sys4Script(header, new[]
        {
            new Sys4Instruction(0x3C, 0x1A2, "store-current-data-int", Array.Empty<Sys4Argument>())
        }, 0x40));
        if (malformedStoreTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            malformedStore.EntryControlState.Progress != 0 || malformedStore.CurrentDataStoreCount != 0)
            throw new InvalidOperationException("Malformed current-data store mutated state.");

        var invalidRestore = new[]
        {
            new Sys4Instruction(0x3C, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(0, 0) })
        };
        var invalidRestoreTrace = new Sys4Vm().Run(new Sys4Script(header, invalidRestore, 0x48));
        if (invalidRestoreTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            invalidRestoreTrace.ExecutedInstructionCount != 0)
            throw new InvalidOperationException("Current-data restore accepted unsupported destination type.");

        var pointerInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 10), new Sys4Argument(0, 2)
            }),
            new Sys4Instruction(0x50, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 18), new Sys4Argument(0, 33)
            }),
            new Sys4Instruction(0x64, 0x61, "index-int-pointer", new[]
            {
                new Sys4Argument(12, 0), new Sys4Argument(3, 100), new Sys4Argument(9, 10)
            }),
            new Sys4Instruction(0x80, 0x55, "mov", new[]
            {
                new Sys4Argument(12, 0), new Sys4Argument(0, 77)
            }),
            new Sys4Instruction(0x94, 0x62, "reverse-index-int-pointer", new[]
            {
                new Sys4Argument(12, 1), new Sys4Argument(9, 20), new Sys4Argument(0, 2)
            }),
            new Sys4Instruction(0xB0, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 11), new Sys4Argument(12, 1)
            }),
            new Sys4Instruction(0xC4, 0x63, "copy-int-pointer", new[]
            {
                new Sys4Argument(6, 2), new Sys4Argument(9, 20)
            }),
            new Sys4Instruction(0xD8, 0x55, "mov", new[]
            {
                new Sys4Argument(6, 2), new Sys4Argument(0, 55)
            }),
            new Sys4Instruction(0xEC, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var pointerVm = new Sys4Vm();
        var pointerTrace = pointerVm.Run(new Sys4Script(header, pointerInstructions, 0xF0));
        if (pointerTrace.StopReason != Sys4VmStopReason.Completed ||
            pointerTrace.ExecutedInstructionCount != 9 ||
            !pointerVm.TryGetGlobalInteger(102, out var indexedGlobal) || indexedGlobal != 77 ||
            !pointerVm.TryGetLocalInteger(11, out var reverseIndexedLocal) || reverseIndexedLocal != 33 ||
            !pointerVm.TryGetLocalInteger(20, out var copiedPointerWrite) || copiedPointerWrite != 55)
            throw new InvalidOperationException("Integer pointer index/copy batch differs from native contract.");

        var inlineArrays = new Dictionary<uint, Sys4DataArray>
        {
            [0x20] = new Sys4DataArray(0x20, 0xBC, new[] { -1, 7, 0, 22 }),
            [0x30] = new Sys4DataArray(0x30, 0xFC, Array.Empty<int>())
        };
        var inlineArrayInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x64, "copy-local-array", new[]
            {
                new Sys4Argument(9, 5), new Sys4Argument(0, 0x20)
            }),
            new Sys4Instruction(0x50, 0x64, "copy-local-array", new[]
            {
                new Sys4Argument(12, 2), new Sys4Argument(0, 0x20)
            }),
            new Sys4Instruction(0x64, 0x64, "copy-local-array", new[]
            {
                new Sys4Argument(3, 200), new Sys4Argument(0, 0x30)
            }),
            new Sys4Instruction(0x78, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var inlineArrayVm = new Sys4Vm();
        inlineArrayVm.SetLocalIntegerPointer(2, 100);
        var inlineArrayTrace = inlineArrayVm.Run(
            new Sys4Script(header, inlineArrayInstructions, 0x7C, inlineArrays));
        if (inlineArrayTrace.StopReason != Sys4VmStopReason.Completed ||
            inlineArrayTrace.ExecutedInstructionCount != 4 || inlineArrayTrace.InlineArrayCopyCount != 3 ||
            inlineArrayTrace.InlineArrayElementCount != 8 ||
            !inlineArrayVm.TryGetLocalInteger(5, out var localFirst) || localFirst != -1 ||
            !inlineArrayVm.TryGetLocalInteger(8, out var localLast) || localLast != 22 ||
            !inlineArrayVm.TryGetGlobalInteger(100, out var pointerFirst) || pointerFirst != -1 ||
            !inlineArrayVm.TryGetGlobalInteger(103, out var pointerLast) || pointerLast != 22)
            throw new InvalidOperationException("Inline integer-array copy differs from native logical values.");

        var missingInlineArray = new[]
        {
            new Sys4Instruction(0x3C, 0x64, "copy-local-array", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(0, 0x99)
            })
        };
        var missingInlineTrace = new Sys4Vm().Run(new Sys4Script(header, missingInlineArray, 0x50));
        if (missingInlineTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            missingInlineTrace.ExecutedInstructionCount != 0)
            throw new InvalidOperationException("Missing inline array was not rejected safely.");
    }

    private static void TestVmControlFlow(Sys4Header header)
    {
        var forwardInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8C, "jmp", new[] { new Sys4Argument(0, 4) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x4C, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(0, 7)
            }),
            new Sys4Instruction(0x60, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var forwardVm = new Sys4Vm();
        var forwardTrace = forwardVm.Run(new Sys4Script(header, forwardInstructions, 0x64));
        var result = 0;
        if (forwardTrace.StopReason != Sys4VmStopReason.Completed ||
            forwardTrace.ExecutedInstructionCount != 3 || forwardTrace.JumpCount != 1 ||
            !forwardVm.TryGetLocalInteger(0, out result) || result != 7)
            throw new InvalidOperationException("Forward jump did not skip fallthrough and reach target.");

        var sentinelInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8C, "jmp", new[] { new Sys4Argument(0, uint.MaxValue) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var sentinelTrace = new Sys4Vm().Run(new Sys4Script(header, sentinelInstructions, 0x4C));
        if (sentinelTrace.StopReason != Sys4VmStopReason.Completed ||
            sentinelTrace.ExecutedInstructionCount != 2 || sentinelTrace.JumpCount != 0)
            throw new InvalidOperationException("Jump -1 sentinel did not preserve fallthrough.");

        var missingInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8C, "jmp", new[] { new Sys4Argument(0, 0x40) })
        };
        var missingTrace = new Sys4Vm().Run(new Sys4Script(header, missingInstructions, 0x48));
        if (missingTrace.StopReason != Sys4VmStopReason.MissingInstruction ||
            missingTrace.ExecutedInstructionCount != 1 || missingTrace.StopByteOffset != 0x13C)
            throw new InvalidOperationException("Missing jump target was not reported safely.");

        var loopInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8C, "jmp", new[] { new Sys4Argument(0, 0) })
        };
        var loopTrace = new Sys4Vm().Run(new Sys4Script(header, loopInstructions, 0x48), 5);
        if (loopTrace.StopReason != Sys4VmStopReason.StepLimit ||
            loopTrace.ExecutedInstructionCount != 5 || loopTrace.JumpCount != 5 ||
            loopTrace.StopByteOffset != 0x3C)
            throw new InvalidOperationException("Backward jump loop did not stop at deterministic step limit.");

        var trueBranchInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x1A3, "restore-current-data-int",
                new[] { new Sys4Argument(3, 0x42) }),
            new Sys4Instruction(0x48, 0xA0, "jcc", new[]
            {
                new Sys4Argument(12, 2), new Sys4Argument(0, 0xB),
                new Sys4Argument(0, uint.MaxValue)
            }),
            new Sys4Instruction(0x64, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x68, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var trueBranchVm = new Sys4Vm();
        trueBranchVm.SetCurrentDataInteger(0x42, 1);
        trueBranchVm.SetLocalIntegerPointer(2, 0x42);
        var trueBranchTrace = trueBranchVm.Run(new Sys4Script(header, trueBranchInstructions, 0x6C));
        if (trueBranchTrace.StopReason != Sys4VmStopReason.Completed ||
            trueBranchTrace.StopByteOffset != 0x68 || trueBranchTrace.ExecutedInstructionCount != 3 ||
            trueBranchTrace.JumpCount != 1 || trueBranchTrace.ConditionalBranchCount != 1)
            throw new InvalidOperationException("True conditional branch or pointer condition selected wrong target.");

        var falseBranchInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0xA0, "jcc", new[]
            {
                new Sys4Argument(0, 0), new Sys4Argument(0, uint.MaxValue),
                new Sys4Argument(0, 8)
            }),
            new Sys4Instruction(0x58, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x5C, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var falseBranchTrace = new Sys4Vm().Run(new Sys4Script(header, falseBranchInstructions, 0x60));
        if (falseBranchTrace.StopReason != Sys4VmStopReason.Completed ||
            falseBranchTrace.StopByteOffset != 0x5C || falseBranchTrace.ExecutedInstructionCount != 2 ||
            falseBranchTrace.JumpCount != 1 || falseBranchTrace.ConditionalBranchCount != 1)
            throw new InvalidOperationException("False conditional branch selected wrong target.");

        var branchSentinelInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0xA0, "jcc", new[]
            {
                new Sys4Argument(0, 1), new Sys4Argument(0, uint.MaxValue),
                new Sys4Argument(0, 8)
            }),
            new Sys4Instruction(0x58, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var branchSentinelTrace = new Sys4Vm().Run(new Sys4Script(header, branchSentinelInstructions, 0x5C));
        if (branchSentinelTrace.StopReason != Sys4VmStopReason.Completed ||
            branchSentinelTrace.StopByteOffset != 0x58 || branchSentinelTrace.JumpCount != 0 ||
            branchSentinelTrace.ConditionalBranchCount != 1)
            throw new InvalidOperationException("Conditional -1 target did not preserve fallthrough.");

        var missingBranchInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0xA0, "jcc", new[]
            {
                new Sys4Argument(0, 1), new Sys4Argument(0, 0x40),
                new Sys4Argument(0, uint.MaxValue)
            })
        };
        var missingBranchTrace = new Sys4Vm().Run(new Sys4Script(header, missingBranchInstructions, 0x58));
        if (missingBranchTrace.StopReason != Sys4VmStopReason.MissingInstruction ||
            missingBranchTrace.ExecutedInstructionCount != 1 || missingBranchTrace.StopByteOffset != 0x13C)
            throw new InvalidOperationException("Missing conditional target was not reported safely.");

        var branchLoopInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0xA0, "jcc", new[]
            {
                new Sys4Argument(0, 1), new Sys4Argument(0, 0),
                new Sys4Argument(0, uint.MaxValue)
            })
        };
        var branchLoopTrace = new Sys4Vm().Run(new Sys4Script(header, branchLoopInstructions, 0x58), 5);
        if (branchLoopTrace.StopReason != Sys4VmStopReason.StepLimit ||
            branchLoopTrace.ExecutedInstructionCount != 5 || branchLoopTrace.JumpCount != 5 ||
            branchLoopTrace.ConditionalBranchCount != 5)
            throw new InvalidOperationException("Conditional backward loop bypassed deterministic step limit.");

        var callInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8F, "call", new[] { new Sys4Argument(0, 9) }),
            new Sys4Instruction(0x48, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(0, 9)
            }),
            new Sys4Instruction(0x5C, 0x2, "exit", Array.Empty<Sys4Argument>()),
            new Sys4Instruction(0x60, 0x55, "mov", new[]
            {
                new Sys4Argument(9, 0), new Sys4Argument(0, 7)
            }),
            new Sys4Instruction(0x74, 0x5, "ret", Array.Empty<Sys4Argument>())
        };
        var callVm = new Sys4Vm();
        var callTrace = callVm.Run(new Sys4Script(header, callInstructions, 0x78));
        if (callTrace.StopReason != Sys4VmStopReason.Completed ||
            callTrace.ExecutedInstructionCount != 5 || callTrace.SubroutineCallCount != 1 ||
            callTrace.ReturnCount != 1 || callTrace.MaxCallDepth != 1 ||
            !callVm.TryGetLocalInteger(0, out var afterReturn) || afterReturn != 9)
            throw new InvalidOperationException("Same-script call/return did not resume at saved next instruction.");

        var callSentinelInstructions = new[]
        {
            new Sys4Instruction(0x3C, 0x8F, "call", new[] { new Sys4Argument(0, uint.MaxValue) }),
            new Sys4Instruction(0x48, 0x2, "exit", Array.Empty<Sys4Argument>())
        };
        var callSentinelTrace = new Sys4Vm().Run(new Sys4Script(header, callSentinelInstructions, 0x4C));
        if (callSentinelTrace.StopReason != Sys4VmStopReason.Completed ||
            callSentinelTrace.ExecutedInstructionCount != 2 || callSentinelTrace.SubroutineCallCount != 0 ||
            callSentinelTrace.ReturnCount != 0 || callSentinelTrace.MaxCallDepth != 0)
            throw new InvalidOperationException("Call -1 sentinel changed return stack or fallthrough.");

        var emptyReturn = new[]
        {
            new Sys4Instruction(0x3C, 0x5, "ret", Array.Empty<Sys4Argument>())
        };
        var emptyReturnTrace = new Sys4Vm().Run(new Sys4Script(header, emptyReturn, 0x40));
        if (emptyReturnTrace.StopReason != Sys4VmStopReason.InvalidOperand ||
            emptyReturnTrace.ExecutedInstructionCount != 0)
            throw new InvalidOperationException("Empty subroutine return stack was not rejected safely.");
    }

    private static void Blit(Texture2D texture, Color32[] sourcePixels, SpriteRegion source, Rect destination,
        Color32[] output, int outputWidth, int outputHeight, bool alphaBlend)
    {
        var left = Mathf.Max(0, Mathf.FloorToInt(destination.x));
        var right = Mathf.Min(outputWidth, Mathf.CeilToInt(destination.xMax));
        var top = Mathf.Max(0, Mathf.FloorToInt(destination.y));
        var bottom = Mathf.Min(outputHeight, Mathf.CeilToInt(destination.yMax));
        for (var topY = top; topY < bottom; topY++)
        {
            var v = (topY + 0.5f - destination.y) / destination.height;
            var sourceTopY = Mathf.Clamp(source.Y + Mathf.FloorToInt(v * source.Height), source.Y,
                source.Y + source.Height - 1);
            var sourceY = texture.height - sourceTopY - 1;
            var outputY = outputHeight - topY - 1;
            for (var x = left; x < right; x++)
            {
                var u = (x + 0.5f - destination.x) / destination.width;
                var sourceX = Mathf.Clamp(source.X + Mathf.FloorToInt(u * source.Width), source.X,
                    source.X + source.Width - 1);
                var sourcePixel = sourcePixels[sourceY * texture.width + sourceX];
                var outputIndex = outputY * outputWidth + x;
                if (!alphaBlend || sourcePixel.a == 255)
                {
                    output[outputIndex] = sourcePixel;
                }
                else if (sourcePixel.a != 0)
                {
                    var destinationPixel = output[outputIndex];
                    var alpha = sourcePixel.a;
                    var inverse = 255 - alpha;
                    output[outputIndex] = new Color32(
                        (byte)((sourcePixel.r * alpha + destinationPixel.r * inverse) / 255),
                        (byte)((sourcePixel.g * alpha + destinationPixel.g * inverse) / 255),
                        (byte)((sourcePixel.b * alpha + destinationPixel.b * inverse) / 255),
                        255);
                }
            }
        }
    }

    private static void TestPreTitleFlow(List<string> failures)
    {
        var natural = new PreTitleFlow();
        natural.MarkDisclaimerPresented();
        natural.Advance(4.499f, false, false, false);
        if (natural.Stage != PreTitleStage.Disclaimer)
            failures.Add("Pre-title natural disclaimer hold ended early.");
        natural.Advance(0.002f, false, false, false);
        if (natural.Stage != PreTitleStage.DisclaimerFade)
            failures.Add("Pre-title natural route did not enter disclaimer fade.");
        natural.Advance(0.501f, false, false, false);
        if (natural.Stage != PreTitleStage.LogoMovie)
            failures.Add("Pre-title natural route did not enter logo movie.");
        natural.Advance(0f, false, true, true);
        if (natural.Stage != PreTitleStage.OpeningMovie)
            failures.Add("Pre-title logo completion did not enter opening movie.");
        natural.Advance(0f, true, false, true);
        if (natural.Stage != PreTitleStage.Title)
            failures.Add("Pre-title opening click did not enter title.");

        var clicked = new PreTitleFlow();
        clicked.Advance(0f, true, false, false);
        if (clicked.Stage != PreTitleStage.Disclaimer)
            failures.Add("Pre-title accepted a click before disclaimer presentation.");
        clicked.MarkDisclaimerPresented();
        clicked.Advance(0f, true, false, false);
        clicked.Advance(0.501f, false, false, false);
        if (clicked.Stage != PreTitleStage.OpeningMovie)
            failures.Add("Pre-title disclaimer click did not bypass logo.");
    }

    private static Rect ScaleRect(Rect rect, float scale, Vector2 origin) =>
        new(origin.x + rect.x * scale, origin.y + rect.y * scale, rect.width * scale, rect.height * scale);

    private static bool HasArgument(string name) =>
        Environment.GetCommandLineArgs().Any(argument => string.Equals(argument, name, StringComparison.OrdinalIgnoreCase));

    private static void TestLegacyGamepadDetection(ICollection<string> failures)
    {
        try
        {
            if (System.Runtime.InteropServices.Marshal.SizeOf<LegacyJoystickCapabilities>() != 0x194 ||
                System.Runtime.InteropServices.Marshal.SizeOf<LegacyJoystickPosition>() != 0x34)
                throw new InvalidOperationException("WinMM structure sizes differ from native 0x194/0x34.");

            var none = new LegacyGamepadDevice(new TestJoystickApi { DeviceSlots = 0 });
            if (none.IsRecognized || none.NativeButtonCount != 0)
                throw new InvalidOperationException("Zero-slot fixture was recognized.");

            var unsupportedApi = new TestJoystickApi { DeviceSlots = 2, CapabilitiesResult = 1 };
            var unsupported = new LegacyGamepadDevice(unsupportedApi);
            if (unsupported.IsRecognized || unsupportedApi.LastCapabilitiesDeviceId != 0)
                throw new InvalidOperationException("Unsupported/multiple-device policy differs from ID zero probe.");

            var failedPositionApi = TestJoystickApi.Supported(16);
            failedPositionApi.PositionResult = 1;
            var failedPosition = new LegacyGamepadDevice(failedPositionApi);
            failedPositionApi.PositionResult = 0;
            if (failedPosition.IsRecognized)
                throw new InvalidOperationException("Initial-position failure did not remain unavailable until restart.");
            var reconnected = new LegacyGamepadDevice(failedPositionApi);
            if (!reconnected.IsRecognized || reconnected.NativeButtonCount != 16)
                throw new InvalidOperationException("Restart fixture did not recognize 16-button ID zero device.");

            var bindings = new Sys4InputState();
            for (var index = 0; index < 7; index++) bindings.TrySetNativeBinding(index, index);
            failedPositionApi.X = 100;
            failedPositionApi.Y = 500;
            failedPositionApi.Buttons = 1;
            var first = reconnected.Poll(bindings, 21);
            var pollsAfterFirst = failedPositionApi.PositionCalls;
            var throttled = reconnected.Poll(bindings, 30);
            if (first.HeldActionMask != ((1u << 3) | (1u << 4)) ||
                first.TriggeredActionMask != first.HeldActionMask ||
                throttled.HeldActionMask != first.HeldActionMask || throttled.TriggeredActionMask != 0 ||
                failedPositionApi.PositionCalls != pollsAfterFirst)
                throw new InvalidOperationException("Direction/button mapping, edge, or strict 20 ms throttle differs.");
            failedPositionApi.X = 500;
            failedPositionApi.Buttons = 0;
            var released = reconnected.Poll(bindings, 42);
            if (released.HeldActionMask != 0 || released.TriggeredActionMask != 0)
                throw new InvalidOperationException("Released fixture retained an action.");

            var controllerConfirm = new Sys4InputSnapshot(true, false, false, false,
                320, 240, 1u << 4, 1u << 4);
            var routedNative = RouteGameplayInput(controllerConfirm, true);
            var routedGeneral = RouteGameplayInput(controllerConfirm, false);
            if (routedNative.HeldActionMask != (1u << 4) ||
                routedNative.TriggeredActionMask != (1u << 4) ||
                routedGeneral.HeldActionMask != (1u << 4) ||
                routedGeneral.TriggeredActionMask != (1u << 4) ||
                routedGeneral.PhysicalLeftButtonDown || routedGeneral.PhysicalRightButtonDown)
                throw new InvalidOperationException("Gameplay routing removed controller Confirm with mouse state.");

            var overlayRouted = WithoutHostPointerInput(new Sys4InputSnapshot(true, true, true, false,
                100, 100, (1u << 2) | (1u << 4), (1u << 2) | (1u << 4)));
            if (overlayRouted.PhysicalLeftButtonDown || overlayRouted.PhysicalRightButtonDown ||
                overlayRouted.HeldActionMask != ((1u << 2) | (1u << 4)) ||
                overlayRouted.TriggeredActionMask != ((1u << 2) | (1u << 4)))
                throw new InvalidOperationException("Host overlay suppressed controller gameplay actions.");
        }
        catch (Exception exception)
        {
            failures.Add($"Legacy gamepad detector test failed: {exception.Message}");
        }
    }

    private int EffectiveGamepadButtonCount()
    {
        var raw = ArgumentValue("--test-gamepad-button-count");
        if (raw != null && int.TryParse(raw, out var value) && value is >= 0 and <= 32)
            return value;
        // Compatibility for earlier automation only: maximum index 15 meant 16 buttons.
        raw = ArgumentValue("--test-gamepad-max-button-index");
        if (raw != null && int.TryParse(raw, out value) && value is >= 0 and < 32)
            return value + 1;
        return _legacyGamepad?.NativeButtonCount ?? 0;
    }

    private static string? ArgumentValue(string name)
    {
        var args = Environment.GetCommandLineArgs();
        for (var i = 0; i + 1 < args.Length; i++)
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        return null;
    }

    private readonly struct SpriteRegion
    {
        public readonly int X;
        public readonly int Y;
        public readonly int Width;
        public readonly int Height;

        public SpriteRegion(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }

    private sealed class TestJoystickApi : ILegacyJoystickApi
    {
        public uint DeviceSlots;
        public uint CapabilitiesResult;
        public uint PositionResult;
        public uint ButtonCount;
        public uint X = 500;
        public uint Y = 500;
        public uint Buttons;
        public uint LastCapabilitiesDeviceId = uint.MaxValue;
        public int PositionCalls;

        public static TestJoystickApi Supported(uint buttons) => new()
        {
            DeviceSlots = 2,
            ButtonCount = buttons
        };

        public uint GetDeviceSlotCount() => DeviceSlots;

        public uint GetCapabilities(uint deviceId, ref LegacyJoystickCapabilities capabilities,
            uint capabilitiesSize)
        {
            LastCapabilitiesDeviceId = deviceId;
            capabilities.XMin = 0;
            capabilities.XMax = 1000;
            capabilities.YMin = 0;
            capabilities.YMax = 1000;
            capabilities.ButtonCount = ButtonCount;
            return CapabilitiesResult;
        }

        public uint GetPosition(uint deviceId, ref LegacyJoystickPosition position)
        {
            PositionCalls++;
            position.X = X;
            position.Y = Y;
            position.Buttons = Buttons;
            return PositionResult;
        }
    }

    private readonly struct ButtonDefinition
    {
        public readonly int NativeIndex;
        public readonly string Label;
        public readonly SpriteRegion Normal;
        public readonly SpriteRegion Selected;
        public readonly Rect Destination;
        public readonly Rect HitRegion;

        public ButtonDefinition(int nativeIndex, string label, SpriteRegion normal, SpriteRegion selected,
            Rect destination, Rect hitRegion)
        {
            NativeIndex = nativeIndex;
            Label = label;
            Normal = normal;
            Selected = selected;
            Destination = destination;
            HitRegion = hitRegion;
        }
    }
}
}
