#nullable enable
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using Kamidori.Legacy;

namespace Kamidori.Scripting
{

public enum Sys4VmStopReason
{
    Completed,
    EngineTermination,
    UnsupportedOpcode,
    InvalidOperand,
    MissingInstruction,
    Waiting,
    StepLimit
}

public sealed class Sys4GlobalDataSnapshot
{
    internal IReadOnlyDictionary<uint, int> Integers { get; }
    internal IReadOnlyDictionary<uint, float> Floats { get; }
    internal IReadOnlyDictionary<uint, string> Strings { get; }

    internal Sys4GlobalDataSnapshot(Dictionary<uint, int> integers, Dictionary<uint, float> floats,
        Dictionary<uint, string> strings)
    {
        Integers = integers;
        Floats = floats;
        Strings = strings;
    }
}

public sealed class Sys4VmTrace
{
    public int DecodedInstructionCount { get; }
    public int ExecutedInstructionCount { get; }
    public int FrameCount { get; }
    public int FrameExecutedInstructionCount { get; }
    public int ResumeByteOffset { get; }
    public Sys4VmStopReason StopReason { get; }
    public uint StopOpcode { get; }
    public int StopByteOffset { get; }
    public string StopLabel { get; }
    public uint TbState { get; }
    public int CurrentDataRestoreCount { get; }
    public int JumpCount { get; }
    public int ConditionalBranchCount { get; }
    public int SubroutineCallCount { get; }
    public int ReturnCount { get; }
    public int MaxCallDepth { get; }
    public int InlineArrayCopyCount { get; }
    public int InlineArrayElementCount { get; }
    public int RenderBeginCount { get; }
    public int RenderEndCount { get; }
    public int RenderResetCount { get; }
    public int LayerInvalidationCount { get; }
    public int TextureCreateCount { get; }
    public int TextureLoadCount { get; }
    public int TextureReleaseCount { get; }
    public int TextureDrawCount { get; }
    public int LayerProperty202Count { get; }
    public int LayerProperty203Count { get; }
    public int LayerCopyCount { get; }
    public int LayerCopyFailureCount { get; }
    public int ActiveTextureCount { get; }
    public int ActiveLayerCount { get; }
    public int RenderTargetBindCount { get; }
    public int RenderTargetBindFailureCount { get; }
    public int RenderTargetClearCount { get; }
    public int RendererPresentCount { get; }
    public int? CurrentRenderTargetId { get; }
    public int TextureSweepCount { get; }
    public int TextureSweepVisitCount { get; }
    public int MessageWindowAlphaReadCount { get; }
    public int BitSetCount { get; }
    public int BitClearCount { get; }
    public int BitTestCount { get; }
    public int TransitionCount { get; }
    public int AnimatedTransitionCount { get; }
    public int ImmediateTransitionCount { get; }
    public int SoundPlayCount { get; }
    public int SoundRestartCount { get; }
    public int SoundStopCount { get; }
    public int ActiveSoundChannelCount { get; }
    public int IgnoredSoundControlCount { get; }
    public int MouseButtonQueryCount { get; }
    public int CursorPositionQueryCount { get; }
    public int CursorPositionSetCount { get; }
    public int InputCallbackRegistrationCount { get; }
    public int InputDispatchBeginCount { get; }
    public int InputCallbackDispatchCount { get; }
    public int InputFlushCount { get; }
    public int SleepRequestCount { get; }
    public int ShortSleepCount { get; }
    public int ScheduledSleepCount { get; }
    public int SuppressedSleepCount { get; }
    public int TimerCallbackRegistrationCount { get; }
    public int TimerCallbackDispatchCount { get; }
    public ulong VirtualTimeMilliseconds { get; }
    public int TextBlockBeginCount { get; }
    public int CurrentTextMode { get; }
    public int ExternalScriptCallCount { get; }
    public int ExternalScriptReturnCount { get; }
    public int ExternalScriptDepth { get; }
    public int MaxExternalScriptDepth { get; }
    public int? ActiveScriptId { get; }
    public string ActiveScriptName { get; }

    public Sys4VmTrace(int decodedInstructionCount, int executedInstructionCount, int frameCount,
        int frameExecutedInstructionCount, int resumeByteOffset, Sys4VmStopReason stopReason,
        uint stopOpcode, int stopByteOffset, string stopLabel, uint tbState, int currentDataRestoreCount, int jumpCount,
        int conditionalBranchCount, int subroutineCallCount, int returnCount, int maxCallDepth,
        int inlineArrayCopyCount, int inlineArrayElementCount, Sys4RenderState renderState,
        Sys4TransitionState transitionState, Sys4AudioState audioState, Sys4InputState inputState,
        Sys4TimerState timerState, Sys4TextState textState,
        int messageWindowAlphaReadCount, int bitSetCount, int bitClearCount, int bitTestCount,
        int externalScriptCallCount, int externalScriptReturnCount, int externalScriptDepth,
        int maxExternalScriptDepth, int? activeScriptId, string activeScriptName)
    {
        DecodedInstructionCount = decodedInstructionCount;
        ExecutedInstructionCount = executedInstructionCount;
        FrameCount = frameCount;
        FrameExecutedInstructionCount = frameExecutedInstructionCount;
        ResumeByteOffset = resumeByteOffset;
        StopReason = stopReason;
        StopOpcode = stopOpcode;
        StopByteOffset = stopByteOffset;
        StopLabel = stopLabel;
        TbState = tbState;
        CurrentDataRestoreCount = currentDataRestoreCount;
        JumpCount = jumpCount;
        ConditionalBranchCount = conditionalBranchCount;
        SubroutineCallCount = subroutineCallCount;
        ReturnCount = returnCount;
        MaxCallDepth = maxCallDepth;
        InlineArrayCopyCount = inlineArrayCopyCount;
        InlineArrayElementCount = inlineArrayElementCount;
        RenderBeginCount = renderState.BeginCount;
        RenderEndCount = renderState.EndCount;
        RenderResetCount = renderState.ResetCount;
        LayerInvalidationCount = renderState.LayerInvalidationCount;
        TextureCreateCount = renderState.TextureCreateCount;
        TextureLoadCount = renderState.TextureLoadCount;
        TextureReleaseCount = renderState.TextureReleaseCount;
        TextureDrawCount = renderState.DrawCount;
        LayerProperty202Count = renderState.LayerProperty202Count;
        LayerProperty203Count = renderState.LayerProperty203Count;
        LayerCopyCount = renderState.LayerCopyCount;
        LayerCopyFailureCount = renderState.LayerCopyFailureCount;
        ActiveTextureCount = renderState.TextureCount;
        ActiveLayerCount = renderState.LayerCount;
        RenderTargetBindCount = renderState.RenderTargetBindCount;
        RenderTargetBindFailureCount = renderState.RenderTargetBindFailureCount;
        RenderTargetClearCount = renderState.ClearCount;
        RendererPresentCount = renderState.PresentCount;
        CurrentRenderTargetId = renderState.CurrentRenderTargetId;
        TextureSweepCount = renderState.TextureSweepCount;
        TextureSweepVisitCount = renderState.TextureSweepVisitCount;
        MessageWindowAlphaReadCount = messageWindowAlphaReadCount;
        BitSetCount = bitSetCount;
        BitClearCount = bitClearCount;
        BitTestCount = bitTestCount;
        TransitionCount = transitionState.TransitionCount;
        AnimatedTransitionCount = transitionState.AnimatedTransitionCount;
        ImmediateTransitionCount = transitionState.ImmediateTransitionCount;
        SoundPlayCount = audioState.PlayCount;
        SoundRestartCount = audioState.RestartCount;
        SoundStopCount = audioState.StopCount;
        ActiveSoundChannelCount = audioState.ActiveChannelCount;
        IgnoredSoundControlCount = audioState.IgnoredControlCount;
        MouseButtonQueryCount = inputState.ButtonQueryCount;
        CursorPositionQueryCount = inputState.PositionQueryCount;
        CursorPositionSetCount = inputState.PositionSetCount;
        InputCallbackRegistrationCount = inputState.CallbackRegistrationCount;
        InputDispatchBeginCount = inputState.DispatchBeginCount;
        InputCallbackDispatchCount = inputState.CallbackDispatchCount;
        InputFlushCount = inputState.InputFlushCount;
        SleepRequestCount = timerState.SleepRequestCount;
        ShortSleepCount = timerState.ShortSleepCount;
        ScheduledSleepCount = timerState.ScheduledSleepCount;
        SuppressedSleepCount = timerState.SuppressedSleepCount;
        TimerCallbackRegistrationCount = timerState.CallbackRegistrationCount;
        TimerCallbackDispatchCount = timerState.CallbackDispatchCount;
        VirtualTimeMilliseconds = timerState.VirtualTimeMilliseconds;
        TextBlockBeginCount = textState.BeginBlockCount;
        CurrentTextMode = textState.CurrentMode;
        ExternalScriptCallCount = externalScriptCallCount;
        ExternalScriptReturnCount = externalScriptReturnCount;
        ExternalScriptDepth = externalScriptDepth;
        MaxExternalScriptDepth = maxExternalScriptDepth;
        ActiveScriptId = activeScriptId;
        ActiveScriptName = activeScriptName;
    }
}

public sealed class Sys4ResolvedScript
{
    public int NumericId { get; }
    public string LogicalId { get; }
    public Sys4Script Script { get; }

    public Sys4ResolvedScript(int numericId, string logicalId, Sys4Script script)
    {
        NumericId = numericId;
        LogicalId = logicalId ?? throw new ArgumentNullException(nameof(logicalId));
        Script = script ?? throw new ArgumentNullException(nameof(script));
    }
}

public readonly struct Sys4VmInstructionEvent
{
    public Sys4Instruction Instruction { get; }
    public int ExecutedInstructionCount { get; }
    public uint TbState { get; }
    public int CurrentDataRestoreCount { get; }
    public int JumpCount { get; }
    public int ConditionalBranchCount { get; }

    public Sys4VmInstructionEvent(Sys4Instruction instruction, int executedInstructionCount, uint tbState,
        int currentDataRestoreCount, int jumpCount, int conditionalBranchCount)
    {
        Instruction = instruction;
        ExecutedInstructionCount = executedInstructionCount;
        TbState = tbState;
        CurrentDataRestoreCount = currentDataRestoreCount;
        JumpCount = jumpCount;
        ConditionalBranchCount = conditionalBranchCount;
    }
}

internal readonly struct Sys4IntegerAddress
{
    public bool IsGlobal { get; }
    public uint Index { get; }

    public Sys4IntegerAddress(bool isGlobal, uint index)
    {
        IsGlobal = isGlobal;
        Index = index;
    }

    public Sys4IntegerAddress Offset(int amount) =>
        new(IsGlobal, unchecked(Index + (uint)amount));
}

internal readonly struct Sys4StringAddress
{
    public bool IsGlobal { get; }
    public uint Index { get; }

    public Sys4StringAddress(bool isGlobal, uint index)
    {
        IsGlobal = isGlobal;
        Index = index;
    }

    public Sys4StringAddress Offset(int amount) =>
        new(IsGlobal, unchecked(Index + (uint)amount));
}

public sealed partial class Sys4Vm
{
    public Sys4Vm()
    {
        SceneEntityState.BindNativeGraphicsObjects(id=>RenderState.TryGetLayer(id,out var layer)?layer:null);
        RenderState.BindOtherFiniteChannels(SceneEntityState.HasTransformChannels);
    }
    public ISys4MovieRuntime? MovieRuntime { get; set; }
    private readonly Sys4IntegerCells _globalIntegers = new();
    private Sys4IntegerCells _localIntegers = new();
    private readonly Dictionary<uint, float> _globalFloats = new();
    private Dictionary<uint, float> _localFloats = new();
    private readonly Dictionary<uint, int> _currentDataIntegers = new();
    private readonly Dictionary<uint, string> _currentDataStrings = new();
    private readonly Dictionary<string, int> _namedBranchOffsets = new(StringComparer.Ordinal);
    private readonly Sys4IntegerPointers _globalIntegerPointers = new();
    private Sys4IntegerPointers _localIntegerPointers = new();
    private readonly Dictionary<uint, string> _globalStrings = new();
    private uint _randomState = 1;
    private Dictionary<uint, string> _localStrings = new();
    private readonly Dictionary<uint, Sys4StringAddress> _globalStringPointers = new();
    private Dictionary<uint, Sys4StringAddress> _localStringPointers = new();
    private Sys4IntegerReturnStack _returnStack = new();
    private readonly Stack<Sys4ExternalFrame> _externalFrames = new();
    private readonly Dictionary<int, Sys4NativeContext> _nativeContexts = new();
    private Sys4NativeInputCallbacks? _nativeInputCallbacks;
    private ISys4NativeInputHost? _nativeInputHost;
    private Func<bool>? _nativeVoiceEnded;
    private ISys4NativeGraphicsWaitHost? _nativeGraphicsWaitHost;
    private Sys4NativeSurfaceTransitionQueue? _nativeSurfaceTransitionQueue;
    private Action<int>? _nativePrepareTransitionTarget;
    private Sys4NativeRangeRenderPass? _nativeRangeRenderPass;
    private Sys4NativeConfiguredViewState? _nativeConfiguredViewState;
    private Sys4NativeConfiguredViewPrefix? _nativeConfiguredViewPrefix;
    internal Sys4NativeConfiguredViewState RecoverStaticNativeViewPrefix(Sys4NativeGraphicsWaitState manager)
    {
        if(!manager.IsOwnedBy(TransitionState)||_nativeRangeRenderPass!=null||_nativeConfiguredViewState!=null||_externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native view prefix requires matching inactive view graph at root boundary.");
        if(_nativeConfiguredViewPrefix==null)throw new InvalidOperationException("Native view prefix has no reached229 reset witness.");
        return _nativeConfiguredViewPrefix.RecoverStatic(manager,FieldRenderState);
    }
    private static bool SupportedNativeViewPrefixNumber(Sys4Argument argument,double value)
        =>(argument.Type is 0 or 3 or 9)&&value>=-16777216.0&&value<=16777216.0;
    // Validate the complete presentation policy before publishing any owner.
    // No physical input/audio/graphics callbacks execute during attachment.
    internal void AttachRecordedNativePresentation(ISys4RecordedHostClock clock,ISys4NativeFlaggedInputHost input,
        ISys4NativeBgmFadeBackend bgm,Func<bool> voiceEnded,ISys4NativeGraphicsOwnerHost graphics,
        Sys4NativeSurfaceTransitionQueue queue,Action<int> prepareTarget,Sys4NativeRangeRenderPass range)
        =>AttachNativePresentation(clock,input,bgm,voiceEnded,graphics,queue,prepareTarget,range,false);
    // Development resume only. Same ownership/idle guards; timer provenance and
    // saving refusal remain distinct from authentic recorded-startup activation.
    internal void AttachCompatibilityNativePresentation(ISys4RecordedHostClock clock,ISys4NativeFlaggedInputHost input,
        ISys4NativeBgmFadeBackend bgm,Func<bool> voiceEnded,ISys4NativeGraphicsOwnerHost graphics,
        Sys4NativeSurfaceTransitionQueue queue,Action<int> prepareTarget,Sys4NativeRangeRenderPass range)
        =>AttachNativePresentation(clock,input,bgm,voiceEnded,graphics,queue,prepareTarget,range,true);
    private void AttachNativePresentation(ISys4RecordedHostClock clock,ISys4NativeFlaggedInputHost input,
        ISys4NativeBgmFadeBackend bgm,Func<bool> voiceEnded,ISys4NativeGraphicsOwnerHost graphics,
        Sys4NativeSurfaceTransitionQueue queue,Action<int> prepareTarget,Sys4NativeRangeRenderPass range,bool compatibilityCallbackPhase)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        if(bgm==null)throw new ArgumentNullException(nameof(bgm));
        if(voiceEnded==null)throw new ArgumentNullException(nameof(voiceEnded));
        if(graphics==null)throw new ArgumentNullException(nameof(graphics));
        if(queue==null)throw new ArgumentNullException(nameof(queue));
        if(prepareTarget==null)throw new ArgumentNullException(nameof(prepareTarget));
        if(range==null)throw new ArgumentNullException(nameof(range));
        ValidateNativePresentationOwners(graphics,queue,range);
        TimerState.ValidateNativeClockOrigin(clock);
        if(compatibilityCallbackPhase)TimerState.AttachCompatibilityClockFromLegacyCallbackPhase(clock);
        else TimerState.AttachNativeClock(clock);
        AttachNativeInputHost(input);
        AttachNativeGraphicsWaitHost(graphics);
        AttachNativeSurfaceTransitionQueue(queue,prepareTarget);
        AttachNativeRangeRenderPass(range);
        AttachNativeBgmBackend(bgm,voiceEnded);
    }
    internal void ValidateNativePresentationOwners(ISys4NativeGraphicsOwnerHost graphics,Sys4NativeSurfaceTransitionQueue queue,Sys4NativeRangeRenderPass range)
    {
        if(_activeScript==null||!CanPromoteNativeInputBank||TimerState.NativeClockEnabled||AudioState.NativeBgm!=null||
            _nativeGraphicsWaitHost!=null||_nativeSurfaceTransitionQueue!=null||_nativeRangeRenderPass!=null||_nativeVoiceEnded!=null)
            throw new InvalidOperationException("Native presentation activation requires an untouched promotable root policy.");
        if(!queue.IsOwnedBy(TransitionState)||!queue.IsOwnedBy(graphics.GraphicsState)||
            !range.IsOwnedBy(RenderState,graphics.GraphicsState)||
            range.ConfiguredViewState is {} view&&!view.IsOwnedBy(graphics.GraphicsState))
            throw new InvalidOperationException("Native presentation requires one VM record/transition/graphics owner.");
    }
    // Actual223/224 ownership is separate from the legacy entity approximation.
    // Keep activation behind the same recorded root policy as graphics waits.
    internal void AttachNativeSurfaceTransitionQueue(Sys4NativeSurfaceTransitionQueue queue, Action<int> prepareTarget)
    {
        if(queue==null)throw new ArgumentNullException(nameof(queue));
        if(prepareTarget==null)throw new ArgumentNullException(nameof(prepareTarget));
        if(!TimerState.NativeClockEnabled||_nativeInputHost is not ISys4NativeFlaggedInputHost||
            _nativeInputCallbacks==null||_nativeGraphicsWaitHost is not ISys4NativeGraphicsOwnerHost||
            _externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native surface commands require recorded clock/input and graphics waits at a root boundary.");
        if(_nativeSurfaceTransitionQueue!=null)throw new InvalidOperationException("Native surface queue already attached.");
        if(!queue.IsOwnedBy(TransitionState))throw new InvalidOperationException("Native surface queue requires the VM graphics owner.");
        if(!queue.IsOwnedBy(((ISys4NativeGraphicsOwnerHost)_nativeGraphicsWaitHost).GraphicsState))
            throw new InvalidOperationException("Native surface queue requires the graphics wait manager.");
        _nativePrepareTransitionTarget=prepareTarget;
        _nativeSurfaceTransitionQueue=queue;
    }
    internal void AttachNativeRangeRenderPass(Sys4NativeRangeRenderPass pass)
    {
        if(pass==null)throw new ArgumentNullException(nameof(pass));
        if(_nativeSurfaceTransitionQueue==null||_nativeGraphicsWaitHost is not ISys4NativeGraphicsOwnerHost host||
            !TimerState.NativeClockEnabled||_externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native ranges require the coupled recorded surface/wait policy at a root boundary.");
        if(_nativeRangeRenderPass!=null)throw new InvalidOperationException("Native range pass already attached.");
        if(!pass.IsOwnedBy(RenderState,host.GraphicsState))throw new InvalidOperationException("Native range pass requires the VM records and wait manager.");
        if(pass.ConfiguredViewState is {} view&&!view.IsOwnedBy(host.GraphicsState))
            throw new InvalidOperationException("Native configured view requires the same graphics manager.");
        _nativeRangeRenderPass=pass;
        _nativeConfiguredViewState=pass.ConfiguredViewState;
    }
    private Sys4NativeTargetTransition? _nativeTargetTransition;
    private int _nativeTargetTransitionByteOffset;
    private uint _nativeTargetTransitionOpcode=0x25;
    internal Sys4NativeTargetTransition? NativeTargetTransition=>_nativeTargetTransition;
    internal void AttachNativeTargetTransition(Sys4NativeTargetTransition transition)
    {
        if(transition==null)throw new ArgumentNullException(nameof(transition));
        if(_nativeRangeRenderPass==null||_nativeGraphicsWaitHost==null||_nativeInputHost is not ISys4NativeDeviceInputHost||
            _nativeInputCallbacks==null||(NativeHostFlagsA5198&8)!=0)
            throw new InvalidOperationException("Native0x25 owner requires attached range/graphics/physical input owners and an idle transition flag.");
        if(_nativeTargetTransition!=null)throw new InvalidOperationException("Native transition owner already attached.");
        _nativeTargetTransition=transition;
    }
    private int _nativeGraphicsWaitByteOffset;
    internal void AttachNativeGraphicsWaitHost(ISys4NativeGraphicsWaitHost host)
    {
        if(host==null)throw new ArgumentNullException(nameof(host));
        if(!TimerState.NativeClockEnabled||_nativeInputHost is not ISys4NativeFlaggedInputHost||
            _nativeInputCallbacks==null||_externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native graphics waits require recorded clock/input at a root boundary.");
        if(_nativeGraphicsWaitHost!=null)throw new InvalidOperationException("Native graphics wait host already attached.");
        _nativeGraphicsWaitHost=host;
    }
    internal void AttachNativeBgmBackend(ISys4NativeBgmFadeBackend backend,Func<bool> actualVoiceEnded)
    {
        if(!TimerState.NativeClockEnabled)throw new InvalidOperationException("Native BGM requires recorded clock policy.");
        if(actualVoiceEnded==null)throw new ArgumentNullException(nameof(actualVoiceEnded));
        AudioState.AttachNativeBgmBackend(backend,TransitionState,TimerState.ObserveNativeManager);
        _nativeVoiceEnded=actualVoiceEnded;
    }
    private int _nativeInputSlot;
    private Queue<int>? _nativeHostCallbacks;
    internal bool NativeHostCallbackActive {get;private set;}
    internal int NativeHostCallbackQueueCount=>_nativeHostCallbacks?.Count??0;
    internal int NativeHostCallbackActivationCount {get;private set;}
    internal Sys4NativeInputCallbacks? NativeInputCallbacks=>_nativeInputCallbacks;
    internal int NativeInputSlot=>_nativeInputSlot;
    private bool _nativeInputShadowInvalid;
    internal bool CanPromoteNativeInputBank=>_nativeInputCallbacks!=null&&!_nativeInputShadowInvalid&&
        _nativeInputHost==null&&_externalFrames.Count==0&&!_activeNativeContextId.HasValue&&_nativeInputSlot==0;
    internal void EnableNativeInputBankShadow()
    {
        if(_activeScript!=null||_nativeInputCallbacks!=null)
            throw new InvalidOperationException("Native input bank shadow must begin before root startup.");
        _nativeInputCallbacks=new Sys4NativeInputCallbacks(TextState.NativeSkipClickLatch721);
    }
    internal void AttachNativeInputHost(ISys4NativeInputHost host)
    {
        if(host==null)throw new ArgumentNullException(nameof(host));
        if(!TimerState.NativeClockEnabled||_externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native input activation requires recorded timing at a root boundary.");
        if(_nativeInputHost!=null)throw new InvalidOperationException("Native input host already attached.");
        if(_nativeInputShadowInvalid)throw new InvalidOperationException("Legacy input context history cannot be promoted.");
        _nativeInputCallbacks??=new Sys4NativeInputCallbacks(TextState.NativeSkipClickLatch721);_nativeInputHost=host;_nativeInputSlot=0;
    }
    internal void FlushNativeInput()
    {
        // 004050F0 is separate from101: discard full edges, query raw held
        // buttons, suppress one selected mouse event if held, clear A519C.
        if(_nativeInputHost is not ISys4NativeDeviceInputHost device||_nativeInputCallbacks==null)
            throw new InvalidOperationException("Native physical input host is unavailable.");
        device.ReadConsumingActionMask();
        if(device.ReadRawMouseHeldMask()!=0)device.SuppressNextMouseEvent();
        _nativeInputCallbacks.ClearPendingMask();
    }
    private Func<int>? _nativeCancelMesSkipOnClick;
    private Func<int>? _nativeSettingsCallbackResource;
    private Action? _nativeClearReadTextSkipSetting;
    private Action<int>? _nativeHideMessageCaret;
    internal void AttachNativeMouseRegionPolicy(Action<int> hideMessageCaret)
    {
        if(_nativeCancelMesSkipOnClick==null)
            throw new InvalidOperationException("Native mouse dispatch requires recorded skip/input policy.");
        _nativeHideMessageCaret=hideMessageCaret??throw new ArgumentNullException(nameof(hideMessageCaret));
    }
    private bool CompleteNativeSkipMouseInstruction(out string? error)
    {
        error=null;
        if(_nativeHideMessageCaret==null||_nativeCancelMesSkipOnClick!()!=0||!MouseRegionState.LifecycleLatch)return true;
        var bank=_nativeInputCallbacks!;
        var click=(bank.PendingMask&0x10)!=0;
        int target;
        if(click)
        {
            bank.RemovePendingMask(0x10);
            if(TextState.NativeField71F20!=0||MouseRegionState.ActiveRegionIndex<0||MouseRegionState.ActiveRegionIndex>=MouseRegionState.Count)return true;
            target=MouseRegionState.ReadNativeClickTarget();
        }
        else
        {
            TextState.NativeField71F20=0;target=MouseRegionState.PollNativeHoverTarget();
            if(target==-1)return true;
        }
        //00407D40 checks the owner before return-stack or PC publication.
        if(!string.Equals(MouseRegionState.OwnerScriptName,_activeScriptName,StringComparison.OrdinalIgnoreCase))
        {error="native mouse callback belongs to a different script";return false;}
        if(!IsStoredTargetValid(target,out error)||target==-1)
        {error??="native mouse click target is absent";return false;}
        if(_returnStack.Count>=256)
        {error="subroutine return stack exceeds native 256-entry capacity";return false;}
        _returnStack.Push(_instructionPointer);_instructionPointer=unchecked(Sys4Header.Size+target*4);
        SubroutineCallCount++;
        MaxCallDepth=Math.Max(MaxCallDepth,_returnStack.Count);
        if(click)MouseRegionState.ClearNativeHoverSelection();
        else
        {
            TransitionState.ClearNativeControlFlag(0x80000000);
            //00404F30 hides the rendering caret, never a voice activity gate.
            TransitionState.ClearNativeControlFlag(0x40000000);
            if((NativeHostFlagsA5198&0x100000)==0)_nativeHideMessageCaret(TextState.NativeField71F2C);
        }
        return true;
    }
    internal void AttachNativeSkipInputPolicy(Func<int> cancelMesSkipOnClick,
        Func<int> settingsCallbackResource,Action clearReadTextSkipSetting)
    {
        if(_nativeInputHost is not ISys4NativeDeviceInputHost||!TimerState.NativeClockEnabled)
            throw new InvalidOperationException("Native skip polling requires recorded physical input and clock.");
        _nativeCancelMesSkipOnClick=cancelMesSkipOnClick??throw new ArgumentNullException(nameof(cancelMesSkipOnClick));
        _nativeSettingsCallbackResource=settingsCallbackResource??throw new ArgumentNullException(nameof(settingsCallbackResource));
        _nativeClearReadTextSkipSetting=clearReadTextSkipSetting??throw new ArgumentNullException(nameof(clearReadTextSkipSetting));
    }
    private bool PrepareNativeSkipInstruction(out bool callbackReplacesInstruction,out string? error)
    {
        callbackReplacesInstruction=false;error=null;
        var device=(ISys4NativeDeviceInputHost)_nativeInputHost!;
        var sampled=device.ReadFlaggedActionMask();
        if(TextState.NativeField13DC!=0)sampled|=0x40;
        _nativeInputCallbacks!.ProcessFlaggedMask(sampled,_nativeCancelMesSkipOnClick!(),out var clearSkip);
        if(clearSkip)
        {
            FlushNativeInput();TransitionState.ClearNativeControlFlag(0x08000000);
            TextState.NativeField13DC=0;TextState.NativeField59388=0;
            TextState.ReadTextSkipEnabled=false;_nativeClearReadTextSkipSetting!();
            // Native re-reads the setting AFTER flush and registry mutation.
            if(_nativeCancelMesSkipOnClick!()==2)
            {
                callbackReplacesInstruction=true;
                return QueueNativeHostCallback(_nativeSettingsCallbackResource!(),out error);
            }
        }
        if(TextState.NativeField7207C==0&&(_nativeInputCallbacks.PendingMask&0x40)==0)
        {
            TransitionState.ClearNativeControlFlag(0x08000000);
            if(VoiceTextPlaybackState.NativeField7209C!=0)
            {
                VoiceTextPlaybackState.DispatchIndexedVoice(VoiceTextPlaybackState.NativeField7209C,
                    VoiceTextPlaybackState.NativeField720A0,false,AudioState);
                VoiceTextPlaybackState.CompletePendingPlayback();
            }
        }
        return true;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private Sys4VmTrace? PrepareNativeInstructionRoute(int executed,out bool skipInstruction,out bool replacement)
    {
        replacement=false;skipInstruction=false;
        var route=Sys4NativeInstructionRouting.Select(NativeHostFlagsA5198,NativeHostField635D8);
        if(route==Sys4NativeInstructionRoute.Blocked)
            return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,0,_instructionPointer,"native-manager-pending");
        skipInstruction=route==Sys4NativeInstructionRoute.SkipInput;
        if(skipInstruction&&!PrepareNativeSkipInstruction(out replacement,out var error))
            return Trace(_activeScript!,executed,Sys4VmStopReason.InvalidOperand,0,_instructionPointer,error!);
        return null;
    }
    private Sys4Script? _activeScript;
    private IReadOnlyDictionary<int, Sys4Instruction>? _instructionsByOffset;
    private int _instructionPointer;
    private bool _movieInstructionContinuation;
    private bool _nativeInstructionBudgetContinuation;
    private bool _canonicalInstructionBudgetMode,_lastStopWasInstructionBudget;
    internal void EnableCanonicalInstructionContinuations()
    {
        if(_lastStopWasInstructionBudget)throw new InvalidOperationException("Canonical adoption requires a complete host-pass boundary.");
        _canonicalInstructionBudgetMode=true;
    }
    // 539: the Sleep(0) the timed-branch manager (004085D0) requests after a record dispatch ends the native host pass (00411A40 runs the movie scan and that
    // manager in one pass; Doc/CombatMovieTimedCallbacks.md), so the next pass services the movie bank: it is not a research-budget instruction continuation.
    private bool _timedBranchHostPassYield;
    // 669W: the last pass ended at the Sleep(0) the timed-branch manager (004085D0) requests after dispatching a record. Natively 00411A40
    // returns to its loop immediately (no wait); a Unity host may run the next complete host pass in the same Update while nothing was presented.
    private bool _timedBranchDispatchYield;
    internal bool LastPassEndedTimedBranchDispatch{get;private set;}
    private int _cumulativeExecuted;
    private bool _completed;
    private int? _activeScriptId;
    private string _activeScriptName = "root";
    private int _pendingMessageWaitByteOffset;
    private Sys4Script? _timedBranchScript;
    private int _timedBranchWaitByteOffset = -1;
    private ulong _timedBranchClockOrigin;
    private int? _activeNativeContextId;
    private readonly Queue<int>?[] _nativeIntegerQueues = new Queue<int>?[11];

    private sealed class Sys4ExternalFrame
    {
        public Sys4Script Script { get; }
        public IReadOnlyDictionary<int, Sys4Instruction> Instructions { get; }
        public int ResumeOffset { get; }
        public Sys4IntegerReturnStack ReturnStack { get; }
        public Sys4IntegerCells LocalIntegers { get; }
        public Dictionary<uint, float> LocalFloats { get; }
        public Sys4IntegerPointers LocalIntegerPointers { get; }
        public Dictionary<uint, string> LocalStrings { get; }
        public Dictionary<uint, Sys4StringAddress> LocalStringPointers { get; }
        public Sys4EntryControlState EntryControlState { get; }
        public int? ScriptId { get; }
        public string ScriptName { get; }
        public int? NativeContextId { get; }
        public bool IsNativeActivation { get; }
        public bool InteractiveMessageWaits { get; }
        public int NativeInputSlot {get;}
        public bool IsNativeHostCallback {get;}
        public uint SavedNativeHostFlags {get;}
        public bool IsRestoredSource815 {get;}
        // Native footer code entries identify the reached caller instruction:
        // the saved one of a restored caller, or (964) the opcode 3 that pushed
        // this frame (419F90 writes its word to 58010 at 41A014). Null otherwise.
        // ResumeOffset is the separately decoded managed return continuation.
        public int? NativeCallByte944 {get;}

        public Sys4ExternalFrame(Sys4Script script, IReadOnlyDictionary<int, Sys4Instruction> instructions,
            int resumeOffset, Sys4IntegerReturnStack returnStack, Sys4IntegerCells localIntegers,
            Dictionary<uint, float> localFloats,
            Sys4IntegerPointers localIntegerPointers, Dictionary<uint, string> localStrings,
            Dictionary<uint, Sys4StringAddress> localStringPointers, Sys4EntryControlState entryControlState,
            int? scriptId, string scriptName, int? nativeContextId, bool isNativeActivation,
            bool interactiveMessageWaits, int nativeInputSlot=0,
            bool isNativeHostCallback=false,uint savedNativeHostFlags=0,bool isRestoredSource815=false,int? nativeCallByte944=null)
        {
            Script = script;
            Instructions = instructions;
            ResumeOffset = resumeOffset;
            ReturnStack = returnStack;
            LocalIntegers = localIntegers;
            LocalFloats = localFloats;
            LocalIntegerPointers = localIntegerPointers;
            LocalStrings = localStrings;
            LocalStringPointers = localStringPointers;
            EntryControlState = entryControlState;
            ScriptId = scriptId;
            ScriptName = scriptName;
            NativeContextId = nativeContextId;
            IsNativeActivation = isNativeActivation;
            InteractiveMessageWaits = interactiveMessageWaits;
            NativeInputSlot=nativeInputSlot;
            IsNativeHostCallback=isNativeHostCallback;
            SavedNativeHostFlags=savedNativeHostFlags;
            IsRestoredSource815=isRestoredSource815;
            NativeCallByte944=nativeCallByte944;
        }
    }

    private sealed class Sys4NativeContext
    {
        //716 blocked saved-source binding only; ordinary producers/consumers
        //and complete runtime persistence of58010 remain unadmitted.
        internal int SavedCodeWord58010716=-1;
        internal int SavedResumeByte717;
        internal bool NativePreloaded;
        internal bool LiveCall964; // Loaded by a running opcode 3 of this session, not from the save.
        internal int NativeLoadParent57FEC,NativeRestoreFlag59524,NativeFirstHistory71F30,NativeLastHistory71FD0;
        public Sys4ResolvedScript Resolved { get; }
        public IReadOnlyDictionary<int, Sys4Instruction> Instructions { get; }
        public Sys4IntegerReturnStack ReturnStack { get; set; } = new();
        public Sys4IntegerCells LocalIntegers { get; set; } = new();
        public Dictionary<uint, float> LocalFloats { get; set; } = new();
        public Sys4IntegerPointers LocalIntegerPointers { get; set; } = new();
        public Dictionary<uint, string> LocalStrings { get; set; } = new();
        public Dictionary<uint, Sys4StringAddress> LocalStringPointers { get; set; } = new();
        public Sys4EntryControlState EntryControlState { get; set; } = new();

        public Sys4NativeContext(Sys4ResolvedScript resolved)
        {
            Resolved = resolved;
            Instructions = IndexInstructions(resolved.Script);
        }
    }

    public event Action<Sys4VmInstructionEvent>? BeforeInstruction;
    public event Action<Sys4VmInstructionEvent>? AfterInstruction;
    // Host observation of every instruction the managed path executes (owner script, instruction). Unlike BeforeInstruction it does not disable the native integer
    // kernel: kernel runs execute only pure integer instructions (no host, wait, input or entry-control effect) and are not reported here.
    internal event Action<Sys4Script,Sys4Instruction>? ManagedInstruction;
    // 666 host admission for 0x086: true only when the resource resolves to a loadable CUR through the single VFS.
    internal Func<int,bool>? ResourceCursorAvailable { get; set; }
    // The opcodes the native integer kernel may execute (ManagedInstruction does not report them while the kernel is enabled).
    internal static bool IsNativeIntegerKernelOpcode(uint opcode)=>opcode is >=0x50 and <=0x5F or 0x61 or 0x62 or 0x12C or 0x8C or 0xA0 or 0x8F or 0x5;
    // Scripts whose every instruction a host must observe on ManagedInstruction (e.g. a script entry that is itself an integer opcode): the kernel never runs inside them.
    private readonly HashSet<Sys4Script> _managedObservedScripts=new();
    internal void ObserveScriptOnManagedPath(Sys4Script script)=>_managedObservedScripts.Add(script);
    // 665 development-only authored branch redirect (Doc/DebugFieldMap665.md): the next time `script` reaches byte `from`, execution continues at
    // authored byte `to` instead, once. Both offsets must be existing instructions and `from` must stay on the managed path (never a native
    // integer kernel opcode), so the redirect cannot be stepped over. Default sessions never arm it.
    private (Sys4Script Script,int From,int To)? _developmentRedirect;
    internal int DevelopmentRedirectsTaken{get;private set;}
    internal bool DevelopmentRedirectArmed=>_developmentRedirect!=null;
    internal void ArmDevelopmentBranchRedirect(Sys4Script script,int from,int to)
    {
        if(script==null)throw new ArgumentNullException(nameof(script));
        if(_developmentRedirect!=null)throw new InvalidOperationException("A development branch redirect is already armed.");
        if(!script.TryGetInstruction(from,out var source)||!script.TryGetInstruction(to,out _))throw new InvalidOperationException("Development branch redirect offsets must be authored instructions.");
        if(IsNativeIntegerKernelOpcode(source.Opcode))throw new InvalidOperationException("Development branch redirect source must stay on the managed path.");
        _developmentRedirect=(script,from,to);
    }
    internal bool UseNativeIntegerKernel { get; set; } = true;
    internal Sys4OpcodeAudit707? OpcodeAudit707 {get;set;}
    private int[]? _nativeIntegerInsertionWords;
    private Sys4NativeIntegerKernel.Pins? _nativeIntegerPins;
    private int _nativeIntegerPinDepth;
    private sealed class IntegerPinLease : IDisposable
    {
        private Sys4Vm? owner;
        internal IntegerPinLease(Sys4Vm vm)=>owner=vm;
        public void Dispose()
        {
            var vm=owner;if(vm==null)return;owner=null;
            if(--vm._nativeIntegerPinDepth==0)
            {vm._nativeIntegerPins!.Dispose();vm._nativeIntegerPins=null;}
        }
    }
    // Synchronous immediate work may contain hundreds of unchanged logical
    // slices. Retain owned pins across that call only; resizes repin on use.
    internal IDisposable? PinIntegerBuffersForImmediateWork()
    {
        if(!UseNativeIntegerKernel||!Sys4NativeIntegerKernel.Available)return null;
        _nativeIntegerPins??=new Sys4NativeIntegerKernel.Pins(_nativeIntegerInsertionWords??=
            new int[Sys4NativeIntegerKernel.InsertionCapacity*2]);
        _nativeIntegerPinDepth++;
        return new IntegerPinLease(this);
    }
    public int NativeIntegerInstructionCount { get; private set; }
    public int NativeIntegerCallCount { get; private set; }
    public int NativeIntegerEmptyCallCount { get; private set; }
    public Dictionary<uint,int> NativeIntegerStopCounts { get; } = new();
    public uint TbState { get; private set; }
    public int CurrentDataRestoreCount { get; private set; }
    public int CurrentDataStoreCount { get; private set; }
    public int CurrentDataStringStoreCount { get; private set; }
    public int CurrentDataStringRestoreCount { get; private set; }
    public uint LastCurrentDataStoreIndex { get; private set; }
    public int LastCurrentDataStoreValue { get; private set; }
    public int JumpCount { get; private set; }
    public int ConditionalBranchCount { get; private set; }
    public int SubroutineCallCount { get; private set; }
    public int ReturnCount { get; private set; }
    public int MaxCallDepth { get; private set; }
    public int InlineArrayCopyCount { get; private set; }
    public int InlineArrayElementCount { get; private set; }
    public Sys4RenderState RenderState { get; } = new();
    public Sys4FieldRenderState FieldRenderState { get; } = new();
    public Sys4SpriteBatchState SpriteBatchState { get; } = new();
    public Sys4TransitionState TransitionState { get; } = new();
    public Sys4AudioState AudioState { get; } = new();
    public Sys4InputState InputState { get; } = new();
    public Sys4TimerState TimerState { get; } = new();
    private int _nativeSleepByteOffset;
    private string? _nativeTimerCallbackOwner;
    public Sys4TextState TextState { get; } = new();
    public Sys4SceneSlotState SceneSlotState { get; } = new();
    public Sys4MouseRegionState MouseRegionState { get; } = new();
    public Sys4EntryControlState EntryControlState { get; private set; } = new();
    public Sys4ControlTransferState ControlTransferState { get; } = new();
    public Sys4SceneEntityState SceneEntityState { get; } = new();
    public Sys4SceneControlState SceneControlState { get; } = new();
    public Sys4EngineQueryState EngineQueryState { get; } = new();
    public Sys4SceneObjectRegistryState SceneObjectRegistryState { get; } = new();
    public Sys4VoiceTextPlaybackState VoiceTextPlaybackState { get; } = new();
    public Sys4DelayedVoiceState DelayedVoiceState { get; } = new();
    // Main-loop service gate, recovered at 00411C5D before script execution.
    public int NativeHostField635D8 { get; set; }
    internal int NativeHostField635DC { get; private set; }
    // A5198 is one native word. Movie/voice manager gates, transitions, fades,
    // skip and authored waits must observe the same owner.
    public uint NativeHostFlagsA5198
    {
        get => TransitionState.NativeControlFlags;
        set => TransitionState.SetNativeControlFlags(value);
    }
    public Sys4DisplaySlotState DisplaySlotState { get; } = new();
    public int MessageWindowAlpha { get; set; } = 8;
    public int MessageWindowAlphaReadCount { get; private set; }
    public int MessageWindowAlphaWriteCount { get; private set; }
    public int BitSetCount { get; private set; }
    public int BitClearCount { get; private set; }
    public int BitTestCount { get; private set; }
    public int FrameCount { get; private set; }
    public Func<int, Sys4ResolvedScript>? ExternalScriptResolver { get; set; }
    // Optional host safety boundary. When an authored external-script ID matches,
    // yield immediately after the call switches context and before its first opcode.
    public Func<int, bool>? YieldAfterExternalCallPredicate { get; set; }
    // Additional presentation-only voice guard for opaque external-call families.
    public Func<int, bool>? SuppressVoiceForExternalCallPredicate { get; set; }
    public Func<int, bool>? InteractiveExternalCallPredicate { get; set; }
    public Func<int, Sys4ResolvedScript>? NativeContextResolver { get; set; }
    public Func<int, LegacyImageDimensions?>? TextureDimensionsResolver { get; set; }
    // Native opcode 0x19D asks AGE's resource-table manager whether the resolved
    // numeric resource ID exists. The VM receives that read-only host predicate.
    public Func<int, bool>? ResourceExistsResolver { get; set; }
    // Opcode 0x140 forwards AGE host command 8 with these three authored operands.
    public Func<string, string, int, int>? HostMetadataLookup { get; set; }
    // Native 0x2DE searches AGE's enumerated font collection and returns its index, or -1.
    public Func<string, int>? FontIndexResolver { get; set; }
    public IReadOnlyList<string> FontCatalog { get; set; } = Array.Empty<string>();
    public int FontIndexQueryCount { get; private set; }
    public int FontCatalogReadCount { get; private set; }
    public bool EngineTerminationRequested { get; private set; }
    public bool EngineResetRequested { get; private set; }
    public int EngineResetRequestCount { get; private set; }
    public int ExternalScriptCallCount { get; private set; }
    public int ExternalScriptReturnCount { get; private set; }
    public int ExternalReturnYieldCount { get; private set; }
    public string LastExternalReturnYieldScriptName { get; private set; } = "";
    public int ExternalCallYieldCount { get; private set; }
    public int? LastExternalCallYieldScriptId { get; private set; }
    public int MaxExternalScriptDepth { get; private set; }
    public int NativeContextActivationCount { get; private set; }
    public int NativeContextReturnCount { get; private set; }
    public int? ActiveNativeContextId => _activeNativeContextId;
    public int Pointer2DIndexCount { get; private set; }
    public int RectangleHitTestCount { get; private set; }
    public int LastRectangleHitResult { get; private set; } = -1;
    public uint? GlobalIntegerWriteProbeIndex { get; set; }
    public List<int> GlobalIntegerWriteProbeValues { get; } = new();
    public int LastRectangleHitX { get; private set; }
    public int LastRectangleHitY { get; private set; }
    public int LastRectangleHitEntryCount { get; private set; }
    public int IntegerBlockCopyCount { get; private set; }
    public int IntegerBlockCopyElementCount { get; private set; }
    public int StringAssignmentCount { get; private set; }
    public int MessageControlToggleCount { get; private set; }
    public int MessageControlManagerSubmissionCount { get; private set; }
    public int RenderQueueCommitCount { get; private set; }
    public int StringByteLengthCount { get; private set; }
    public int LastStringByteLength { get; private set; }
    public int IntegerZeroFillCount { get; private set; }
    public int IntegerZeroFillElementCount { get; private set; }
    public int IntegerFillCount { get; private set; }
    public int IntegerFillElementCount { get; private set; }
    public int IntegerQueueResetCount { get; private set; }
    public int IntegerQueueEnqueueCount { get; private set; }
    public int IntegerQueueDequeueCount { get; private set; }
    public int IntegerQueueEmptyReadCount { get; private set; }
    public int PairKeyIndexSortCount { get; private set; }
    public int NamedBranchMapResetCount { get; private set; }
    public int NamedBranchMapStoreCount { get; private set; }
    public int NamedBranchMapBucketCount { get; private set; }
    public int NamedBranchCount { get; private set; }
    public int ModuleHandleFlushCount { get; private set; }
    public int ResourceExistenceTestCount { get; private set; }
    public int RandomModuloCount { get; private set; }
    public int RandomPhase { get; private set; }
    public int LastRandomValue { get; private set; }
    public uint RandomState => _randomState;
    public bool NativeMediaClockAvailable { get; set; }
    public int NativeMediaPositionMilliseconds { get; set; }
    public int NativeMediaPositionQueryCount { get; private set; }
    public int NativeField4BD4 { get; private set; }
    public int NativeField4BD4WriteCount { get; private set; }
    // Exact AGE host fields recovered from opcode handlers 0x106 and 0x142.
    // Their higher-level meaning remains deliberately unnamed until native evidence proves it.
    public int NativeField898 { get; set; }
    public int NativeField898ReadCount { get; private set; }
    public int NativeFieldA51C4 { get; private set; }
    public int NativeFieldA51C4WriteCount { get; private set; }
    // Exact AGE host field recovered from paired opcode handlers 0x1B6/0x1B7.
    // Keep offset-qualified until native evidence proves its higher-level meaning.
    public int NativeField59390 { get; private set; }
    public int NativeField59390ReadCount { get; private set; }
    public int NativeField59390WriteCount { get; private set; }
    public int ReadTextSkipQueryCount { get; private set; }
    public int NativeFlag1000ClearCount { get; private set; }
    // Native 0x80 handler 0041CE30 stores its operand at VM+0x14E04, the text
    // engine's current ADV layout (text+0x4CC). Once the canonical ADV owner is
    // attached that owner holds the single field; before, only this value exists.
    public int NativeInterfaceMode
    {
        get => nativeAdvLayouts?.CurrentSlot ?? nativeInterfaceModeDetached;
        private set { if (nativeAdvLayouts != null) nativeAdvLayouts.CurrentSlot = value; else nativeInterfaceModeDetached = value; }
    }
    private int nativeInterfaceModeDetached;
    public int NativeInterfaceModeWriteCount { get; private set; }
    public int CurrentCallDepth => _returnStack.Count;
    internal bool IsExecutingScript(Sys4Script script)=>ReferenceEquals(_activeScript,script);
    public bool InteractiveMessageWaits { get; set; }

    public bool TryGetLocalInteger(uint index, out int value) => _localIntegers.TryGetValue(index, out value);
    public bool TryGetGlobalInteger(uint index, out int value) => _globalIntegers.TryGetValue(index, out value);
    public bool TryGetLocalFloat(uint index, out float value) => _localFloats.TryGetValue(index, out value);
    public bool TryGetGlobalFloat(uint index, out float value) => _globalFloats.TryGetValue(index, out value);
    public bool TryGetLocalString(uint index, out string value) => _localStrings.TryGetValue(index, out value!);
    public bool TryGetGlobalString(uint index, out string value) => _globalStrings.TryGetValue(index, out value!);
    public bool TryGetNamedBranch(string key, out int value) => _namedBranchOffsets.TryGetValue(key, out value);
    public void SetLocalInteger(uint index, int value) => _localIntegers[index] = value;
    public void SetGlobalInteger(uint index, int value) => _globalIntegers[index] = value;
    public void SetLocalFloat(uint index, float value) => _localFloats[index] = value;
    public void SetGlobalFloat(uint index, float value) => _globalFloats[index] = value;
    public void SetGlobalString(uint index, string value) => _globalStrings[index] = value;
    public void SetRandomSeed(uint seed) => _randomState = seed;

    public Sys4GlobalDataSnapshot CaptureGlobalDataSnapshot() => new(
        new Dictionary<uint,int>(_globalIntegers), new Dictionary<uint, float>(_globalFloats),
        new Dictionary<uint, string>(_globalStrings));

    // Only addresses actually stored by authored current-data instructions belong
    // to persistent preferences. CONFIG's other globals include gameplay tables.
    public Sys4GlobalDataSnapshot CapturePreferenceGlobalDataSnapshot()
    {
        var integers = new Dictionary<uint, int>();
        var strings = new Dictionary<uint, string>();
        foreach (var index in _currentDataIntegers.Keys)
            integers[index] = _globalIntegers.TryGetValue(index, out var value) ? value : 0;
        foreach (var index in _currentDataStrings.Keys)
            strings[index] = _globalStrings.TryGetValue(index, out var value) ? value : "";
        return new Sys4GlobalDataSnapshot(integers, new Dictionary<uint, float>(), strings);
    }

    public void ApplyPreferenceGlobalDataSnapshot(Sys4GlobalDataSnapshot snapshot)
    {
        ApplyGlobalDataSnapshot(snapshot);
        foreach (var pair in snapshot.Integers)
            _currentDataIntegers[pair.Key] = pair.Value;
        foreach (var pair in snapshot.Strings)
            _currentDataStrings[pair.Key] = pair.Value;
    }

    public void ApplyGlobalDataSnapshot(Sys4GlobalDataSnapshot snapshot)
    {
        if (snapshot == null)
            throw new ArgumentNullException(nameof(snapshot));
        foreach (var pair in snapshot.Integers)
            _globalIntegers[pair.Key] = pair.Value;
        foreach (var pair in snapshot.Floats)
            _globalFloats[pair.Key] = pair.Value;
        foreach (var pair in snapshot.Strings)
            _globalStrings[pair.Key] = pair.Value;
    }
    public void SetLocalString(uint index, string value) => _localStrings[index] = value;
    public void SetGlobalStringPointer(uint pointerIndex, uint targetIndex) =>
        _globalStringPointers[pointerIndex] = new Sys4StringAddress(true, targetIndex);
    public void SetLocalStringPointer(uint pointerIndex, uint targetIndex) =>
        _localStringPointers[pointerIndex] = new Sys4StringAddress(false, targetIndex);
    public void SetCurrentDataInteger(uint index, int value) => _currentDataIntegers[index] = value;
    public void SetGlobalIntegerPointer(uint pointerIndex, uint targetIndex) =>
        _globalIntegerPointers[pointerIndex] = new Sys4IntegerAddress(true, targetIndex);
    public void SetLocalIntegerPointer(uint pointerIndex, uint targetIndex) =>
        _localIntegerPointers[pointerIndex] = new Sys4IntegerAddress(true, targetIndex);

    public Sys4VmTrace Run(Sys4Script script, int stepLimit = 100000)
    {
        Start(script);
        return StepFrame(stepLimit);
    }

    public void Start(Sys4Script script)
    {
        ActivateRoot(script, "root");
    }

    public void StartRootScript(Sys4Script script, string logicalName)
    {
        if(nativeModalStartPending||nativeModalMovies?.Active==true||(nativeDirectMovies!=null&&(NativeHostFlagsA5198&0x2000)!=0))
            throw new InvalidOperationException("Root replacement cannot cross native modal movie ownership.");
        if (string.IsNullOrWhiteSpace(logicalName))
            throw new ArgumentException("Root script name is required.", nameof(logicalName));
        _localIntegers = new Sys4IntegerCells();
        _localFloats = new Dictionary<uint, float>();
        _localIntegerPointers = new Sys4IntegerPointers();
        _localStrings = new Dictionary<uint, string>();
        _localStringPointers = new Dictionary<uint, Sys4StringAddress>();
        ActivateRoot(script, logicalName);
        NativeCatalogUse952?.MarkRoot(logicalName);
    }

    private void ActivateRoot(Sys4Script script, string logicalName)
    {
        RequireNativeSharedStartupUsable767();
        NativeSaveBoundary709=new Sys4NativeSaveBoundary709();
        _nativeHostCallbacks?.Clear();NativeHostCallbackActive=false;
        if(_nativeInputCallbacks!=null)
        {_nativeInputSlot=0;DisposeNativeContextRecord(0);}
        _movieInstructionContinuation=false;
        _nativeInstructionBudgetContinuation=false;
        _lastStopWasInstructionBudget=false;
        _activeScript = script;
        _instructionsByOffset = IndexInstructions(script);
        _instructionPointer = script.Instructions.Count == 0 ? Sys4Header.Size : script.Instructions[0].ByteOffset;
        _cumulativeExecuted = 0;
        FrameCount = 0;
        _completed = script.Instructions.Count == 0;
        EngineTerminationRequested = false;
        EngineResetRequested = false;
        _externalFrames.Clear();
        _returnStack.Clear();
        EntryControlState = new Sys4EntryControlState();
        _activeScriptId = null;
        _activeScriptName = logicalName;
        _activeNativeContextId = null;
        ResetTimedBranchScheduler();
    }

    public bool TryInvokeHostSubroutine(uint targetWordOffset, out string? error)
    {
        error = null;
        if (_activeScript == null || _instructionsByOffset == null)
        {
            error = "VM must be started before host subroutine invocation.";
            return false;
        }
        var target = checked(Sys4Header.Size + (int)targetWordOffset * 4);
        if (!_activeScript!.TryGetInstruction(target,out _))
        {
            error = $"host subroutine target 0x{target:X} is not an instruction boundary";
            return false;
        }
        if (_returnStack.Count >= 256)
        {
            error = "subroutine return stack exceeds native 256-entry capacity";
            return false;
        }
        _returnStack.Push(_instructionPointer);
        _instructionPointer = target;
        SubroutineCallCount++;
        if (_returnStack.Count > MaxCallDepth)
            MaxCallDepth = _returnStack.Count;
        return true;
    }

    public Sys4VmTrace StepFrame(int stepLimit = 100000)
    {
        RequireNativeSharedStartupUsable767();
        if(nativeSaveCandidateIncomplete712)
            throw new InvalidOperationException("Native save candidate is incomplete; execution and session adoption remain disabled.");
        return StepFrameCore824(stepLimit);
    }

    // Both admitted hosts use the same interpreter/manager pass. The public
    // candidate guard above stays unconditional; private restoration must hold
    // its exact validated session permit instead of temporarily clearing it.
    private Sys4VmTrace StepFrameCore824(int stepLimit)
    {
        var cost902=ExecutionCostProbe902;
        using var measured902=cost902?.Enter();
        using var captureExecution=EnterIntegerCaptureExecution();
        if(ProfileFrameCosts){_profileBegin=System.Diagnostics.Stopwatch.GetTimestamp();_profileLoop=0;}
        if (_activeScript == null || _instructionsByOffset == null)
            throw new InvalidOperationException("VM must be started before StepFrame.");
        if(NativeSaveCapturePending945)return PollNativeSaveCapture945(0)!;
        if(PollNativeLoadHandoff834(0) is {} heldLoad834)return heldLoad834;
        using var integerLease=PinIntegerBuffersForImmediateWork();
        var integerPins=_nativeIntegerPins;
        FrameCount++;LastPassEndedTimedBranchDispatch=false;
        var frameExecuted = 0;
        //Native Run/cancellation blocks the outer thread. Poll transport first:
        //no additional clock/input/audio/movie-manager pass before acknowledgment.
        if(CompleteNativeModalStart() is {} modalStartWait)return modalStartWait;
        if(nativeModalMovies?.Active==true&&PollNativeModalMovies(0) is {} modalCancelWait)return modalCancelWait;
        var nativeTimingEnabled=TimerState.NativeClockEnabled;
        var nativeSkipPolicy=_nativeCancelMesSkipOnClick!=null;
        // An execution-budget chunk is still the same native host pass.
        // Resume its instructions without re-polling managers/input/audio or aging time.
        if(!_nativeInstructionBudgetContinuation)
        {
        if(nativeTimingEnabled&&BeginRecordedTimingPass() is {} pendingShort)return pendingShort;
        if (NativeHostField635D8 == 0 || (NativeHostFlagsA5198 & 0x400u) != 0)
        {
            UpdateVoicePresentationSuppression();
            AudioState.DelayedChannels.Advance(unchecked((uint)TimerState.VirtualTimeMilliseconds), AudioState);
            if (DelayedVoiceState.Advance(unchecked((uint)TimerState.VirtualTimeMilliseconds),
                VoiceTextPlaybackState, AudioState))
            {
                VoiceTextPlaybackState.LowerMusic968(AudioState, TransitionState); // 00411C8C
                VoiceTextPlaybackState.ApplyDelayedPlaybackActivity();
            }
        }
        var presentationClock = unchecked((uint)TimerState.VirtualTimeMilliseconds);
        if(!_movieInstructionContinuation || MovieRuntime is not ISys4AuthoredMoviePass authoredMovies ||
            !authoredMovies.DeferInstructionContinuation)
            MovieRuntime?.Update(presentationClock, NativeHostField635D8 == 0 || (NativeHostFlagsA5198 & 0x400u) != 0);
        if(MovieRuntime is ISys4MovieHostWork movieWork&&movieWork.HasPendingHostWork)
            return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,0,_instructionPointer,"movie-host-work");
        if(PollNativeModalMovies(frameExecuted) is {} modalWait)return modalWait;
        // The recovered range/frame draw helper owns each reached finite
        // record. A legacy whole-registry update here would start unrelated
        // entrances before their native queue/draw visit, using another clock.
        if(_nativeRangeRenderPass==null)
        {
            RenderState.UpdateAnimations(presentationClock);
            SceneEntityState.UpdateAnimations(presentationClock);
        }
        if(_nativeConfiguredViewState==null)FieldRenderState.UpdateAnimations(presentationClock);
        // 00411A40: delayed effects, delayed voice (00411C81), movies and drawing come first,
        // then the music return and fade (00412048..EC), then the waits.
        if(_nativeVoiceEnded!=null)
            AudioState.PollNativeBgm(_nativeVoiceEnded,VoiceTextPlaybackState.NativeField72094,
                VoiceTextPlaybackState.NativeField72098);
        if(nativeTimingEnabled&&PollRecordedTimingWait() is {} pendingWait)return pendingWait;
        if(_nativeGraphicsWaitHost!=null&&PollNativeGraphicsWait() is {} graphicsWait)return graphicsWait;
        if(_nativeTargetTransition!=null&&PollNativeTargetTransition() is {} transitionWait)return transitionWait;
        if(PollNativeTimedText() is {} timedTextWait)return timedTextWait;
        if(PollNativeMessageWait() is {} messageWait)return messageWait;
        if (InteractiveMessageWaits && TransitionState.IsBlocking)
        {
            if (TransitionState.AdvanceTick())
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting,
                    TransitionState.Current?.Opcode ?? 0, _instructionPointer, "wait-for-transition");
        }
        if (InteractiveMessageWaits && TextState.MessageAcknowledgementPending)
        {
            if (!TextState.TryAcknowledgeMessage(InputState.TriggeredActionMask))
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting, 0x72,
                    _pendingMessageWaitByteOffset, "wait-for-message-acknowledgement");
            InputState.FlushTriggeredInput();
        }
        if (_completed)
            return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Completed, 0,
                _instructionPointer, "completed");

        }

        while (frameExecuted < stepLimit)
        {
            cost902?.BeginLoop();
            if(ProfileFrameCosts&&_profileLoop==0)_profileLoop=System.Diagnostics.Stopwatch.GetTimestamp();
            var nativeSkipInstruction=false;
            if(nativeSkipPolicy)
            {
                if(PrepareNativeInstructionRoute(frameExecuted,out nativeSkipInstruction,out var replacement) is {} routeWait)
                    return routeWait;
                if(replacement)continue;
            }
            if (!_activeScript.TryGetInstruction(_instructionPointer, out var instruction))
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.MissingInstruction, 0,
                    _instructionPointer, "missing");
            if(_developmentRedirect is {} redirect&&ReferenceEquals(_activeScript,redirect.Script)&&_instructionPointer==redirect.From)
            {_instructionPointer=redirect.To;_developmentRedirect=null;DevelopmentRedirectsTaken++;continue;}

            // These integer instructions change no host/wait/entry-control manager.
            // Observed/probed execution and every side-effecting service stay on the
            // managed instruction path. Native fallback stops BEFORE its instruction.
            if(!nativeSkipInstruction&&UseNativeIntegerKernel&&BeforeInstruction==null&&AfterInstruction==null&&
                !GlobalIntegerWriteProbeIndex.HasValue&&!TimerState.HasYieldRequest&&
                !TransitionState.IsBlocking&&!TextState.MessageAcknowledgementPending&&
                IsNativeIntegerKernelOpcode(instruction.Opcode)&&
                (_managedObservedScripts.Count==0||!_managedObservedScripts.Contains(_activeScript))&&
                _activeScript.IntegerProgram is { } integerProgram&&Sys4NativeIntegerKernel.Available)
            {
                long integerStart902=cost902?.BeginOperation()??-1;
                var executed=Sys4NativeIntegerKernel.Run(integerProgram,_globalIntegers,_localIntegers,
                    _globalIntegerPointers,_localIntegerPointers,_returnStack,_instructionPointer,stepLimit-frameExecuted,integerPins!);
                cost902?.Kernel(integerStart902);
                NativeIntegerCallCount++;
                if(executed.Executed==0)NativeIntegerEmptyCallCount++;
                if(ProfileFrameCosts&&executed.Executed<stepLimit-frameExecuted&&
                    _activeScript.TryGetInstruction(executed.Offset,out var stoppedInteger))
                {
                    NativeIntegerStopCounts.TryGetValue(stoppedInteger.Opcode,out var stoppedCount);
                    NativeIntegerStopCounts[stoppedInteger.Opcode]=stoppedCount+1;
                }
                if(executed.Executed!=0)
                {
                    OpcodeAudit707?.Kernel(instruction.Opcode,executed.Executed);
                    frameExecuted+=executed.Executed;_cumulativeExecuted+=executed.Executed;
                    NativeIntegerInstructionCount+=executed.Executed;
                    JumpCount+=executed.Jumps;ConditionalBranchCount+=executed.Conditional;
                    Pointer2DIndexCount+=executed.Pointer2D;_instructionPointer=executed.Offset;
                    SubroutineCallCount+=executed.Calls;ReturnCount+=executed.Returns;
                    MaxCallDepth=Math.Max(MaxCallDepth,executed.MaxDepth);
                    _returnStack.ApplyNativeCount(executed.StackCount);
                    continue;
                }
            }

            if(!ResumeObservedSaveInstruction945())
            {
                OpcodeAudit707?.Attempt(instruction.Opcode);
                ManagedInstruction?.Invoke(_activeScript,instruction);
            }
            if(PollNativeLoadHandoff834(frameExecuted) is {} loadHandoff834)return loadHandoff834;
            if(instruction.Opcode==0x19E&&PollNativeSaveCapture945(frameExecuted) is {} saveCapture945)return saveCapture945;
            BeforeInstruction?.Invoke(new Sys4VmInstructionEvent(instruction, _cumulativeExecuted, TbState,
                CurrentDataRestoreCount, JumpCount, ConditionalBranchCount));

            if (instruction.Opcode == 0x2)
            {
                OpcodeAudit707?.Success(instruction.Opcode);
                frameExecuted++;
                _cumulativeExecuted++;
                AfterInstruction?.Invoke(new Sys4VmInstructionEvent(instruction, _cumulativeExecuted, TbState,
                    CurrentDataRestoreCount, JumpCount, ConditionalBranchCount));
                if (_externalFrames.Count != 0)
                {
                    var returnedScriptName = _activeScriptName;
                    RestoreExternalCaller();
                    if (string.Equals(_yieldAfterExternalReturnScriptName, returnedScriptName,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        _yieldAfterExternalReturnScriptName = null;
                        InputState.ConsumeMouseConfirm();
                        ExternalReturnYieldCount++;
                        LastExternalReturnYieldScriptName = returnedScriptName;
                        return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting,
                            instruction.Opcode, instruction.ByteOffset,
                            $"external-return-yield:{returnedScriptName}");
                    }
                    continue;
                }
                _instructionPointer = instruction.ByteOffset + 4;
                _completed = true;
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Completed, instruction.Opcode,
                    instruction.ByteOffset, instruction.Label);
            }

            if (instruction.Opcode == 0x1)
            {
                if (instruction.ArgumentCount != 0)
                    return Trace(_activeScript, frameExecuted, Sys4VmStopReason.InvalidOperand,
                        instruction.Opcode, instruction.ByteOffset,
                        $"terminate-engine expects 0 arguments, got {instruction.ArgumentCount}");
                frameExecuted++;
                _cumulativeExecuted++;
                EngineTerminationRequested = true;
                OpcodeAudit707?.Success(instruction.Opcode);
                _completed = true;
                AfterInstruction?.Invoke(new Sys4VmInstructionEvent(instruction, _cumulativeExecuted, TbState,
                    CurrentDataRestoreCount, JumpCount, ConditionalBranchCount));
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.EngineTermination,
                    instruction.Opcode, instruction.ByteOffset, instruction.Label);
            }

            // 667 canonical 0x009 (00423B90): native tears down services, clears every global bank and VM+5927C, frees 40 contexts and reloads the root
            // script, so execution resumes as a fresh SYSTEM4 run that skips LOGO/OP. The canonical owner graph cannot be torn down in place: the VM
            // records the request and completes here (no following instruction runs); the host replaces the whole session with a fresh one whose
            // initial-root-run flag is 0. The ROOM/legacy path keeps its managed request-and-continue contract below.
            if (instruction.Opcode == 0x9 && nativeInitialRootRunKnown)
            {
                if (instruction.ArgumentCount != 0)
                    return Trace(_activeScript, frameExecuted, Sys4VmStopReason.InvalidOperand, instruction.Opcode, instruction.ByteOffset,
                        $"engine reset expects 0 arguments, got {instruction.ArgumentCount}");
                frameExecuted++; _cumulativeExecuted++;
                EngineResetRequested = true; EngineResetRequestCount++; _completed = true;
                OpcodeAudit707?.Success(instruction.Opcode);
                AfterInstruction?.Invoke(new Sys4VmInstructionEvent(instruction, _cumulativeExecuted, TbState, CurrentDataRestoreCount, JumpCount, ConditionalBranchCount));
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Completed, instruction.Opcode, instruction.ByteOffset, "native-engine-reset");
            }

            int nextOffset;
            string? error;
            var integerKernel=instruction.Opcode is >=0x50 and <=0x64 or 0x12C;
            bool succeeded;
            long managedStart902=cost902?.BeginOperation()??-1;
            string managedSource902=_activeScriptName;
            if(integerKernel)
            {
                succeeded=TryExecuteIntegerKernel(_activeScript,instruction,out error);
                nextOffset=instruction.ByteOffset + 4 + instruction.ArgumentCount * 8;
            }
            else
            {
                // 672 diagnostic (opt-in, null by default): report single non-kernel instructions at or above SlowInstructionTicks.
                var slowStart=SlowInstruction!=null?System.Diagnostics.Stopwatch.GetTimestamp():0L;
                succeeded=TryExecuteInstruction(_activeScript,instruction,out var nextInstructionPointer,out error);
                nextOffset=nextInstructionPointer ?? instruction.ByteOffset + 4 + instruction.ArgumentCount * 8;
                if(slowStart!=0){var slowTicks=System.Diagnostics.Stopwatch.GetTimestamp()-slowStart;if(slowTicks>=SlowInstructionTicks)SlowInstruction!(_activeScriptName,instruction,slowTicks);}
            }
            cost902?.Managed(managedStart902,managedSource902,instruction.Opcode,instruction.ByteOffset);
            if (!succeeded)
            {
                OpcodeAudit707?.Refused(instruction.Opcode);
                var reason = error == null ? Sys4VmStopReason.UnsupportedOpcode : Sys4VmStopReason.InvalidOperand;
                return Trace(_activeScript, frameExecuted, reason, instruction.Opcode, instruction.ByteOffset,
                    error ?? instruction.Label);
            }

            frameExecuted++;
            _cumulativeExecuted++;
            _instructionPointer = nextOffset;
            OpcodeAudit707?.Success(instruction.Opcode);
            AfterInstruction?.Invoke(new Sys4VmInstructionEvent(instruction, _cumulativeExecuted, TbState,
                CurrentDataRestoreCount, JumpCount, ConditionalBranchCount));
            if(nativeModalStartPending)
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,0x20F,instruction.ByteOffset,"native-modal-Run-submitted");
            if(nativeSkipInstruction&&!CompleteNativeSkipMouseInstruction(out var mouseError))
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.InvalidOperand,
                    instruction.Opcode,instruction.ByteOffset,mouseError!);
            if (instruction.Opcode == 0x3 && _activeScriptId is int calledScriptId &&
                YieldAfterExternalCallPredicate?.Invoke(calledScriptId) == true)
            {
                ExternalCallYieldCount++;
                LastExternalCallYieldScriptId = calledScriptId;
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting, instruction.Opcode,
                    instruction.ByteOffset, $"external-call-yield:{calledScriptId:X}");
            }
            if (TimerState.TakeYieldRequest())
            {
                if(nativeTimingEnabled)return RecordedTimingYield(instruction,frameExecuted);
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting, instruction.Opcode,
                    instruction.ByteOffset, instruction.Label);
            }
            if (InteractiveMessageWaits && TransitionState.IsBlocking)
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting, instruction.Opcode,
                    instruction.ByteOffset, "wait-for-transition");
            if(_nativeGraphicsWaitHost!=null&&instruction.Opcode==0x21C)
            {
                _nativeGraphicsWaitByteOffset=instruction.ByteOffset;
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,0x21C,
                    instruction.ByteOffset,"native-graphics-wait-requested");
            }
            // 0041AE80 leaves flag8 set; 004198D0 routing (mask 0x045005D8) blocks the
            // next instruction until the 00411A40 pump clears it.
            if(_nativeTargetTransition!=null&&(instruction.Opcode is 0x22 or 0x24 or 0x25&&(NativeHostFlagsA5198&8)!=0||instruction.Opcode is 0x27 or 0x28&&(NativeHostFlagsA5198&0x10)!=0))
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,instruction.Opcode,
                    instruction.ByteOffset,"native-transition-requested");
            // 0041C410 timed branch leaves bit0x20000000 set; the 0xB0800021 routing mask
            // blocks the next instruction until 004070A0 clears it.
            if(nativeAdvText!=null&&instruction.Opcode is 0x6e or 0x196&&(NativeHostFlagsA5198&0x20000000u)!=0)
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,instruction.Opcode,
                    instruction.ByteOffset,"native-timed-text-requested");
            // 0041C780 sets bit0x80000000 (routing mask0xB0800021);00411390 services it next pass.
            // 00417560 (0xFA) sets the same bit.
            if(nativeAdvText!=null&&instruction.Opcode is 0x72 or 0xfa&&(NativeHostFlagsA5198&0x80000000u)!=0)
                return Trace(_activeScript,frameExecuted,Sys4VmStopReason.Waiting,instruction.Opcode,
                    instruction.ByteOffset,"native-message-wait-requested");
            if (instruction.Opcode == 0x72 && InteractiveMessageWaits &&
                TextState.MessageAcknowledgementPending)
                return Trace(_activeScript, frameExecuted, Sys4VmStopReason.Waiting, instruction.Opcode,
                    instruction.ByteOffset, "wait-for-message-acknowledgement");
        }

        return Trace(_activeScript, frameExecuted, Sys4VmStopReason.StepLimit, 0,
            _instructionPointer, "step-limit");
    }

    private string? _yieldAfterExternalReturnScriptName;

    private Sys4VmTrace? PollNativeGraphicsWait()
    {
        if((NativeHostFlagsA5198&0x400)==0)return null;
        var host=_nativeGraphicsWaitHost!;
        //00411A40 queries graphics first; movie activity was already sampled
        // by the movie manager. No next instruction runs on the completion pass.
        var pending=host.QueryGraphicsPending();
        var movies=host.QueryMoviesPending();
        if(!pending&&!movies)
        {
            TransitionState.ClearNativeControlFlag(0x400);
            return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,0x21C,
                _nativeGraphicsWaitByteOffset,"native-graphics-wait-completed");
        }
        if(host.ReadEffectSkipOnClick()!=0&&(TransitionState.NativeField55E0C&1)==0)
        {
            _nativeInputCallbacks!.AccumulatePendingMask(
                ((ISys4NativeFlaggedInputHost)_nativeInputHost!).ReadConsumingActionMask());
            if((_nativeInputCallbacks.PendingMask&0x10)!=0)
            {
                _nativeInputCallbacks.RemovePendingMask(0x10);
                TransitionState.ClearNativeControlFlag(0x400);
                host.RequestForceCompletion();host.UpdateForcedManagers();host.CompleteMovieEffects();
                return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,0x21C,
                    _nativeGraphicsWaitByteOffset,"native-graphics-wait-skipped");
            }
        }
        return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,0x21C,
            _nativeGraphicsWaitByteOffset,"native-graphics-wait-pending");
    }

    //00411A40 @00412445: flag8 pump. 0044C950 ticks, EffectSkipOnClick click
    // forces 0x10000000 ticks, 0043B180 frame, then Sleep(0); no instruction.
    private Sys4VmTrace? PollNativeTargetTransition()
    {
        if((NativeHostFlagsA5198&8)==0)return (NativeHostFlagsA5198&0x10)!=0?PollNativeStripeTransition():null;
        // Earlier 00411A40 branches (message 0x100000, caret 0x40000000,
        // direct movie 0x2000) are not modelled alongside an active transition.
        if((NativeHostFlagsA5198&0x40100000u)!=0||NativeHostField635D8==0&&(NativeHostFlagsA5198&0x2000)!=0)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,
                "Native transition pump with preceding 00411A40 manager branch is not modelled.");
        var transition=_nativeTargetTransition!;
        var ticks=TimerState.PollNativeDeadline(transition.Timer);
        if(_nativeGraphicsWaitHost!.ReadEffectSkipOnClick()!=0)
        {
            _nativeInputCallbacks!.AccumulatePendingMask(((ISys4NativeFlaggedInputHost)_nativeInputHost!).ReadConsumingActionMask());
            if((_nativeInputCallbacks.PendingMask&0x10)!=0)
            {_nativeInputCallbacks.RemovePendingMask(0x10);ticks=0x10000000;}
        }
        var completed=false;
        if(ticks>=0)
        {
            try{completed=!transition.Advance(ticks);}
            catch(NotSupportedException e)
            {return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,e.Message);}
            if(completed)TransitionState.ClearNativeControlFlag(8);
        }
        TimerState.SleepNativeModalZero();
        return completed
            ?Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,"native-transition-completed")
            :Trace(_activeScript!,0,Sys4VmStopReason.Waiting,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,"native-transition-pending");
    }
    //00411A40 @004124CA (else of flag8):r=0044C950(VM+63650);EffectSkipOnClick (576160) click edge 0x10 forces 0x10000000;
    // r>=0 runs 0043D6B0(r),clearing 0x10 when it returns 0;then Sleep(0) and no instruction.
    private Sys4VmTrace? PollNativeStripeTransition()
    {
        if((NativeHostFlagsA5198&0x40100000u)!=0||NativeHostField635D8==0&&(NativeHostFlagsA5198&0x2000)!=0)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,
                "Native stripe transition pump with preceding 00411A40 manager branch is not modelled.");
        var transition=_nativeTargetTransition!;
        var ticks=TimerState.PollNativeDeadline(transition.StripeTimer);
        if(_nativeGraphicsWaitHost!.ReadEffectSkipOnClick()!=0)
        {
            _nativeInputCallbacks!.AccumulatePendingMask(((ISys4NativeFlaggedInputHost)_nativeInputHost!).ReadConsumingActionMask());
            if((_nativeInputCallbacks.PendingMask&0x10)!=0)
            {_nativeInputCallbacks.RemovePendingMask(0x10);ticks=0x10000000;}
        }
        var completed=false;
        if(ticks>=0)
        {
            try{completed=!transition.AdvanceStripes(ticks);}
            catch(NotSupportedException e)
            {return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,e.Message);}
            if(completed)TransitionState.ClearNativeControlFlag(0x10);
        }
        TimerState.SleepNativeModalZero();
        return completed
            ?Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,"native-transition-completed")
            :Trace(_activeScript!,0,Sys4VmStopReason.Waiting,_nativeTargetTransitionOpcode,_nativeTargetTransitionByteOffset,"native-transition-pending");
    }
    // 0041AE80: progress7; skip bit draws 0043A3D0(destination,0); otherwise
    // set flag8, start 0044C8C0, 0043A780 case4, then the 004050F0 input flush.
    // 004198D0 evaluation order is duration (x3), destination, source.
    private bool TryNativeTargetTransition(Sys4Instruction instruction,out string? error)
    {
        error=null;
        var transition=_nativeTargetTransition;
        if(transition==null)
        {error="Native 0x25 transition (0041AE80/0043A780) requires the attached canonical transition owner.";return false;}
        if(instruction.ArgumentCount!=3)
        {error=$"native 0x25 expects 3 arguments, got {instruction.ArgumentCount}";return false;}
        EntryControlState.SetProgress(7);
        try
        {
            if((NativeHostFlagsA5198&0x08000000u)!=0)
            {
                var skippedDestination=Read(instruction.Argument(1),out error);
                if(error!=null)return false;
                transition.DrawSkipped(skippedDestination);
                return true;
            }
            TransitionState.SetNativeControlFlag(8);
            var duration=Read(instruction.Argument(2),out error);
            if(error!=null)return false;
            var destination=Read(instruction.Argument(1),out error);
            if(error!=null)return false;
            var source=Read(instruction.Argument(0),out error);
            if(error!=null)return false;
            _nativeTargetTransitionByteOffset=instruction.ByteOffset;_nativeTargetTransitionOpcode=0x25;
            transition.Start(source,destination,duration,TimerState.ObserveNativeDeadlineOrigin());
        }
        catch(NotSupportedException e){error=e.Message;return false;}
        FlushNativeInput();
        return true;
    }
    // 0041B150 (0x28):progress9;op4 (direction) read twice and validated 0..4 (failure logs 407AB0/4034F0);op3 strip count;
    // count<1 or skip bit 0x08000000 draws 0043A3D0(op1,0);else 0043CE80(op1,op3,op4+8),on success A5198|=0x10 and
    // 0044C8C0(op2) on VM+63650. No input flush.
    // 0041B070 (0x27) is the same handler with op4+4 instead of op4+8 (modes4..8).
    private bool TryNativeStripeTransition(Sys4Instruction instruction,out string? error)
    {
        error=null;
        var transition=_nativeTargetTransition;
        if(transition==null){error=$"Native 0x{instruction.Opcode:X} transition ({(instruction.Opcode==0x27?"0041B070":"0041B150")}/0043CE80) requires the attached canonical transition owner.";return false;}
        if(instruction.ArgumentCount!=4){error=$"native 0x{instruction.Opcode:X} expects 4 arguments, got {instruction.ArgumentCount}";return false;}
        EntryControlState.SetProgress(9);
        try
        {
            var direction=Read(instruction.Argument(3),out error);if(error!=null)return false;
            if(direction<0){error=$"Native 0x{instruction.Opcode:X} negative direction error report (407AB0/4034F0) is not modelled";return false;}
            direction=Read(instruction.Argument(3),out error);if(error!=null)return false;
            if(direction>4){error=$"Native 0x{instruction.Opcode:X} direction above4 error report (407AB0/4034F0) is not modelled";return false;}
            var count=Read(instruction.Argument(2),out error);if(error!=null)return false;
            if(count<1||(NativeHostFlagsA5198&0x08000000u)!=0)
            {
                var shown=Read(instruction.Argument(0),out error);if(error!=null)return false;
                transition.DrawSkipped(shown);return true;
            }
            var mode=Read(instruction.Argument(3),out error);if(error!=null)return false;
            count=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var source=Read(instruction.Argument(0),out error);if(error!=null)return false;
            transition.SetupStripes(source,count,unchecked(mode+(instruction.Opcode==0x27?4:8)));
            TransitionState.SetNativeControlFlag(0x10);
            var duration=Read(instruction.Argument(1),out error);if(error!=null)return false;
            _nativeTargetTransitionByteOffset=instruction.ByteOffset;_nativeTargetTransitionOpcode=instruction.Opcode;
            transition.StripeTimer.Start(TimerState.ObserveNativeDeadlineOrigin(),duration);
        }
        catch(NotSupportedException e){error=e.Message;return false;}
        return true;
    }
    // 0041AB80 (0x22, mode1 black) / 0041AD80 (0x24, mode3 white): progress5;
    // the skip bit draws 0043A3D0(-1,rgb) without reading operands; otherwise
    // set flag8, start 0044C8C0, 0043A780(image,-1,mode,step,0), then the
    // 004661C0/00465C00 input flush. 004198D0 order is duration (x3), image.
    private bool TryNativeTargetFade(Sys4Instruction instruction,out string? error)
    {
        error=null;
        var transition=_nativeTargetTransition;
        if(transition==null)
        {error=$"Native 0x{instruction.Opcode:X2} fade (0043A780 case1/3) requires the attached canonical transition owner.";return false;}
        if(instruction.ArgumentCount!=2)
        {error=$"native 0x{instruction.Opcode:X2} expects 2 arguments, got {instruction.ArgumentCount}";return false;}
        EntryControlState.SetProgress(5);
        try
        {
            if((NativeHostFlagsA5198&0x08000000u)!=0)
            {
                transition.DrawSkipped(-1);
                return true;
            }
            TransitionState.SetNativeControlFlag(8);
            var duration=Read(instruction.Argument(1),out error);
            if(error!=null)return false;
            var image=Read(instruction.Argument(0),out error);
            if(error!=null)return false;
            _nativeTargetTransitionByteOffset=instruction.ByteOffset;_nativeTargetTransitionOpcode=instruction.Opcode;
            transition.StartFade(image,instruction.Opcode==0x22?1:3,duration,TimerState.ObserveNativeDeadlineOrigin());
        }
        catch(NotSupportedException e){error=e.Message;return false;}
        FlushNativeInput();
        return true;
    }

    private Sys4VmTrace? BeginRecordedTimingPass()
    {
        if(TimerState.NativeShortSleepPending&&!TimerState.PollNativeShortSleep())
            return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,0xC8,
                _nativeSleepByteOffset,"native-short-sleep-pending");
        TimerState.BeginNativeHostPass();
        return null;
    }
    private Sys4VmTrace? PollRecordedTimingWait()
    {
        if(!TimerState.NativeSleepPending)return null;
        if(!TimerState.PollNativeSleep())
            return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,0xC8,
                _nativeSleepByteOffset,"native-wait-pending");
        TransitionState.ClearNativeControlFlag(1);
        return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,0,
            _instructionPointer,"native-wait-completed");
    }
    private Sys4VmTrace RecordedTimingYield(Sys4Instruction instruction,int executed)
    {
        if(TimerState.NativeShortSleepPending)
        {
            _nativeSleepByteOffset=instruction.ByteOffset;
            return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,instruction.Opcode,
                instruction.ByteOffset,"native-short-sleep-pending");
        }
        if(!TimerState.NativeSleepPending)
        {
            var completed=Trace(_activeScript!,executed,Sys4VmStopReason.StepLimit,instruction.Opcode,
                instruction.ByteOffset,"native-short-sleep-completed");
            if(_timedBranchHostPassYield)_movieInstructionContinuation=false; // native host pass boundary (see field)
            LastPassEndedTimedBranchDispatch=_timedBranchDispatchYield;
            _timedBranchHostPassYield=_timedBranchDispatchYield=false;return completed;
        }
        _nativeSleepByteOffset=instruction.ByteOffset;
        TransitionState.SetNativeControlFlag(1);
        return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,instruction.Opcode,
            instruction.ByteOffset,instruction.Label);
    }

    public void RequestYieldAfterExternalReturn(string logicalName)
    {
        if (string.IsNullOrWhiteSpace(logicalName))
            throw new ArgumentException("External-return yield script name is required.", nameof(logicalName));
        _yieldAfterExternalReturnScriptName = logicalName;
    }

    public bool TryFindActiveScriptId(Func<int, bool> predicate, out int scriptId)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));
        if (_activeScriptId is int activeId && predicate(activeId))
        {
            scriptId = activeId;
            return true;
        }
        foreach (var frame in _externalFrames)
        {
            if (frame.ScriptId is not int frameId || !predicate(frameId))
                continue;
            scriptId = frameId;
            return true;
        }
        scriptId = 0;
        return false;
    }

    private bool TryExecuteIntegerKernel(Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        error = null;
        if(instruction.Opcode==0x55)
            return TryMoveInteger(instruction,out error);
        // Integer/pointer instructions dominate authentic calculation and FIELD
        // bursts. Reach the same handlers before the unrelated service chain.
        if(instruction.Opcode is >=0x50 and <=0x5F)
            return TryIntegerArithmetic(instruction,out error);
        if(instruction.Opcode is 0x61 or 0x62)
            return TryIndexPointer(instruction,instruction.Opcode==0x62,out error);
        if(instruction.Opcode==0x12C)
            return TryIndexPointer2D(instruction,out error);
        if(instruction.Opcode==0x63)
            return TryCopyIntegerPointer(instruction,out error);
        if(instruction.Opcode==0x60)
            return TryRandomModulo(instruction,out error);
        if(instruction.Opcode==0x64)
            return TryCopyInlineIntegerArray(script,instruction,out error);
        return false;
    }

    // 672 diagnostic hook (measurement only, no state change): called after a non-kernel instruction that took at least SlowInstructionTicks.
    internal static Action<string,Sys4Instruction,long>? SlowInstruction;
    internal static long SlowInstructionTicks=long.MaxValue;
    private bool TryExecuteInstruction(Sys4Script script, Sys4Instruction instruction,
        out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer=null;error=null;
        if(instruction.Opcode==0xA0)
            return TryConditionalJump(instruction,out nextInstructionPointer,out error);
        if(instruction.Opcode==0x8C)
            return TryJump(instruction,out nextInstructionPointer,out error);
        if(instruction.Opcode==0x8F)
            return TryCall(instruction,out nextInstructionPointer,out error);
        if(instruction.Opcode==0x5)
            return TryReturn(instruction,out nextInstructionPointer,out error);
        return TryExecuteServiceInstruction(script,instruction,out nextInstructionPointer,out error);
    }

    // Keep cold service dispatch/JIT work out of the scalar instruction path.
    // This is still one dispatch per original instruction, with unchanged
    // observers, errors, counters and presentation boundaries.
    private bool TryExecuteServiceInstruction(Sys4Script script,Sys4Instruction instruction,
        out int? nextInstructionPointer,out string? error)
    {
        nextInstructionPointer=null;
        error=null;
        var nativeRecords=_nativeRangeRenderPass?.NativeRecordRegistry;
        if(instruction.Opcode==0x32&&TryQuarantinedSaveCopy945(script,instruction))return true;
        if(instruction.Opcode is 0x19E or 0x1AE&&OwnsSaveMenu956(script))return TryNativeSaveMenuResult956(instruction,out error);
        if(instruction.Opcode==0x19E&&ReferenceEquals(script,developmentMapSaveRefusal681))return TryDevelopmentMapSaveRefusal681(instruction,out error);
        if(instruction.Opcode==0x1A1&&nativeLoadRefused970!=null)return TryNativeLoadRefused970(script,instruction,out error);
        if(instruction.Opcode==6&&nativeScriptLoadGuard!=null)return TryNativePreloadScript(instruction,out error);
        if(instruction.Opcode==0x25a&&nativeDisplayBackground!=null)return TryNativeDisplayBackground(instruction,out error);
        if(instruction.Opcode is 0x10b or 0x10c&&_nativeInputHost is ISys4NativeDeviceBindingHost {BindingsAvailable:true})return TryNativeDeviceBinding(instruction,out error);
        if(nativeAdvLayouts!=null)
        {
            if(instruction.Opcode==0x20a&&nativeAdvText!=null)return TryNativeRedraw680(instruction,out error);
            if(instruction.Opcode is 0x1d0 or 0x1d2 or 0x1d3 or 0x1d4)return TryNativeHistory679(instruction,out error);
            if(instruction.Opcode==0x1d1&&nativeAdvText!=null)return TryNativeHistoryRender679(instruction,out error);
            if(instruction.Opcode==0x83)return TryNativeHistoryEntry970(instruction,out error);
            if(instruction.Opcode==0x82&&nativeAdvText!=null)return TryNativeMessageRedraw970(instruction,out error);
            if(instruction.Opcode is 0x70 or 0x79 or 0x1c1)return TryNativeAdvLayout(instruction,out error);
            if(instruction.Opcode==0x71)return TryNativeAdvReset(instruction,out error);
            if(instruction.Opcode==0x1bb)return TryNativeAdvHistoryFlag(instruction,out error);
            if(instruction.Opcode==0x2bc)return TryNativeAdvWaitIndicator(instruction,out error);
            if(instruction.Opcode==0x1b1)return TryNativeAdvIndicatorAnchor(instruction,out error);
            if(instruction.Opcode is 0x212 or 0x213)return TryNativeAdvRecordRange(instruction,out error);
            if(nativeAdvText!=null&&instruction.Opcode is 0x6e or 0x6f or 0x72 or 0xfa or 0x7f or 0x1b5 or 0x8b or 0x196)return TryNativeAdvTextInstruction(script,instruction,out error);
            // Do not cross into legacy ADV rendering/history after native layout
            // activation. Without the canonical text owner fail closed.
            if(instruction.Opcode is 0x6e or 0x6f or 0x72 or 0x196)return false;
        }
        if(nativeRecords!=null&&IsNativeRawRecordCommand(instruction.Opcode))
            return TryNativeRawRecordInstruction(nativeRecords,script,instruction,out error);
        if (instruction.Opcode is 0x236 or 0x23E or 0x23F)
            return TryMovieRuntimeInstruction(instruction, out error);
        if(instruction.Opcode==0x20F)return TryNativeModalMovieInstruction(instruction,out error);
        if(instruction.Opcode==0x130)return TryNativeInitialRootRunInstruction(instruction,out error);
        if (instruction.Opcode == 0x9)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"engine reset expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            if(nativeInitialRootRunKnown){error="Canonical engine reset is handled before service dispatch.";return false;}
            // Native 0x009 performs broad engine/service teardown before ROOM executes
            // its following root 0x002. Managed ROOM state is owned by this VM and is
            // discarded by GameSession.ReturnToTitle after completion, which gives the
            // same externally observable lifetime without partially imitating native heaps.
            EngineResetRequested = true;
            EngineResetRequestCount++;
            return true;
        }
        if (instruction.Opcode == 0x3)
            return TryCallScript(instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode == 0x8)
            return TryActivateNativeContext(instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode == 0x1A2)
            return TryStoreCurrentDataInteger(instruction, out error);
        if (instruction.Opcode == 0x1A3)
            return TryRestoreCurrentDataInteger(instruction, out error);
        if (instruction.Opcode is 0x1A9 or 0x1AA)
            return TryCurrentDataStringInstruction(script, instruction, out error);
        if (instruction.Opcode == 0x1BB)
            return TrySetTb(instruction, out error);
        if (instruction.Opcode == 0x80)
            return TrySetInterfaceModeInstruction(instruction, out error);
        if (instruction.Opcode == 0x85)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"render-queue commit expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            // Native handler 0x00416B50 writes context state 1, then 0x00455130
            // clears the message history (records D24, groups D34), not a render
            // queue. The counter keeps its old name: TitleScreen checks read it.
            if(nativeAdvLayouts!=null){EntryControlState.SetProgress(1);ClearNativeHistory950();}
            RenderQueueCommitCount++;
            return true;
        }
        if (instruction.Opcode == 0x198)
            return TryConfigurePointerSurfaceInstruction(instruction, out error);
        if (instruction.Opcode == 0x19A)
            return TryReadMouseRegionControlInstruction(instruction, out error);
        if (instruction.Opcode == 0x1B8)
            return TryReadAutoMessageTimeInstruction(instruction, out error);
        if (instruction.Opcode is 0x106 or 0x142)
            return TryConfigurationEntryInstruction(instruction, out error);
        if (instruction.Opcode is 0x107 or 0x1B9 or 0x1BA)
            return TryConfigurationRuntimeInstruction(instruction, out error);
        if (instruction.Opcode is 0x1B6 or 0x1B7)
            return TryNativeField59390Instruction(instruction, out error);
        if (instruction.Opcode == 0x1CB)
            return TryReadTextSkipConfigurationInstruction(instruction, out error);
        if (instruction.Opcode == 0x1CA)
            return TrySetReadTextSkipConfigurationInstruction(instruction, out error);
        if (instruction.Opcode == 0x143)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"flush-module-handles expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            ModuleHandleFlushCount++;
            if(_nativeInputCallbacks!=null&&TimerState.NativeClockEnabled)
                return TryNativeAppendLaunchQueue(instruction,out nextInstructionPointer,out error);
            EntryControlState.SetProgress(1);
            return true;
        }
        // Native 0x25 (dispatch slot 9F794 -> 0041AE80 -> transition core 0043A780 case4):
        // canonical presentation uses the recovered transition owner, never the legacy path.
        if (instruction.Opcode == 0x25 && _nativeRangeRenderPass != null)
            return TryNativeTargetTransition(instruction, out error);
        if (instruction.Opcode is 0x22 or 0x24 && _nativeRangeRenderPass != null)
            return TryNativeTargetFade(instruction, out error);
        if (instruction.Opcode is 0x27 or 0x28 && _nativeRangeRenderPass != null)
            return TryNativeStripeTransition(instruction, out error);
        if (instruction.Opcode == 0x21 && _nativeRangeRenderPass != null)
            return TryNativeRevealTransition698(instruction,out error);
        if (instruction.Opcode is 0x21 or 0x22 or 0x24 or 0x25 or 0x28)
            return TryTransitionInstruction(instruction, out error);
        if (instruction.Opcode is 0x21C or 0x238 or 0x24E)
            return TryTransitionControlInstruction(instruction, out error);
        if (instruction.Opcode is 0xB4 or 0xB5 or 0xB6 or 0xB7 or 0xB8 or 0xB9 or 0xBA or 0xBF or
            0xC0 or 0xC2 or 0xC5 or 0xC6 or 0xC7)
            return TryAudioInstruction(instruction, out error);
        if (instruction.Opcode is 0xC4 or 0x1BD)
            return TryVoicePlaybackInstruction(instruction, out error);
        if (instruction.Opcode is 0x1BC or 0x1BF or 0x1CF or 0x1D5)
            return TryVoiceTextPlaybackInstruction(instruction, out error);
        if (instruction.Opcode is 0x1BE or 0x1C4)
            return TrySoundChannelPlayingInstruction(instruction, out error);
        if (instruction.Opcode == 0x1D2)
            return TryDisplaySlotInstruction(instruction, out error);
        if (instruction.Opcode == 0x86)
        {
            // 666 resource cursor (Doc/Game Systems/Opcodes/Cursor086CallerContract-Codex-2026-10-13.md, Cursor086NativeWorker-Codex-2026-10-13.md):
            // caller 0041D1C0 writes progress 3, reads operand 1 and resolves/opens the resource; worker 0048D710 loads it, stores the handle as the active
            // cursor (R+0x40C) and SetCursor's it when nonnull. The null-load path (wsprintf + 004034E0) is unproven, so a resource the host cannot load as a
            // cursor fails closed here instead of guessing a fallback. Conditional 0048C7D0 (VM+0x462C) is unmodelled exactly as for 0x087.
            if (instruction.ArgumentCount != 1)
            {
                error = $"set-resource-cursor expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(3);
            var cursorResource = Read(instruction.Argument(0), out error);
            if (error != null) return false;
            if (ResourceCursorAvailable == null || cursorResource <= 0 || !ResourceCursorAvailable(cursorResource))
            {
                error = "Resource cursor " + cursorResource + " has no proven loadable CUR source (native null-load path unrecovered).";
                return false;
            }
            MarkNativeResourceOpen952(cursorResource);
            InputState.ApplyResourceCursor(cursorResource);
            return true;
        }
        if (instruction.Opcode == 0x87)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"apply-configured-cursor expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(1);
            InputState.ApplyConfiguredCursor();
            return true;
        }
        if (instruction.Opcode is 0x108 or 0x109 or 0x10A or 0x10D)
            return TryInputInstruction(instruction, out error);
        if (instruction.Opcode is 0xFB or 0xFE or 0xFF or 0x100 or 0x101)
            return TryInputCallbackInstruction(instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode is 0xC8 or 0xCC or 0xCD)
            return TryTimerInstruction(instruction, out nextInstructionPointer, out error);
        if (_nativeRangeRenderPass!=null&&instruction.Opcode is 0x1F4 or 0x1F5)
            return TryNativeAtomicInstruction(instruction,out nextInstructionPointer,out error);
        if (instruction.Opcode is >= 0x1F4 and <= 0x1FB)
            return TryRenderInstruction(instruction, out error);
        if (instruction.Opcode == 0x21D)
            return TryCopyLayer(instruction, out error);
        if (instruction.Opcode is 0x23A or 0x246 or 0x2C0 or 0x2BF)
            return TryCombatMediaInstruction(instruction, out error);
        if (instruction.Opcode == 0x223)
            return TryEntityComposition223Instruction(instruction, out error);
        if (instruction.Opcode == 0x24F && _nativeSurfaceTransitionQueue != null)
            return TryStripWipe24FInstruction(instruction, out error);
        if (instruction.Opcode == 0x250)
            return TrySlideBlur250Instruction(instruction, out error);
        if (instruction.Opcode == 0x71)
            return TryBeginTextBlock(instruction, out error);
        if (instruction.Opcode == 0x72)
            return TryMessageWaitInstruction(instruction, out error);
        if (instruction.Opcode == 0x7A)
            return TryChannelFieldInstruction(instruction, out error);
        if (instruction.Opcode is >= 0x75 and <= 0x77)
            return TryTextStyleInstruction(instruction, out error);
        if (instruction.Opcode is >= 0x1A4 and <= 0x1A7)
            return TryTextRuntimeInstruction(script, instruction, out error);
        if (instruction.Opcode is 0x6E or 0x6F or 0x7F or 0x1B5)
            return TryMessageTextInstruction(script, instruction, out error);
        if (instruction.Opcode == 0x196)
            return TryFuriganaInstruction(script, instruction, out error);
        if (instruction.Opcode is 0x78 or 0x8B or 0x197 or 0x2BD)
            return TryTextPresentationInstruction(instruction, out error);
        if (instruction.Opcode == 0x12E)
            return TryHitTestRectangles(instruction, out error);
        if (instruction.Opcode == 0x1A0)
            return TrySaveSlotListingInstruction(instruction, out error);
        if (instruction.Opcode == 0x1AF)
            return TrySaveThumbnail735(instruction,out error);
        if (instruction.Opcode == 0x12F)
            return TrySortIndicesByPairKey(instruction, out error);
        if (instruction.Opcode == 0xA1)
            return TryResetNamedBranchMap(instruction, out error);
        if (instruction.Opcode == 0xA2)
            return TryStoreNamedBranch(script, instruction, out error);
        if (instruction.Opcode == 0xA3)
            return TryTakeNamedBranch(script, instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode == 0x1B0)
            return TryCopyIntegerBlock(instruction, out error);
        if (instruction.Opcode == 0x6C)
            return TryZeroIntegerBlock(instruction, out error);
        if (instruction.Opcode == 0x2D8)
            return TryFillIntegerBlock(instruction, out error);
        if (instruction.Opcode is 0x2CA or 0x2CB or 0x2D4 or 0x2D6)
            return TryRecoveredNativeInstruction(instruction, out error);
        if (instruction.Opcode == 0x192)
            return TryAssignString(script, instruction, out error);
        if (instruction.Opcode == 0x193)
            return TryConcatStrings(script, instruction, out error);
        if (instruction.Opcode == 0x1C8)
            return TryFormatInteger1C8(instruction, out error);
        if (instruction.Opcode == 0x147)
            return TryPolygonHitInstruction(instruction, out error);
        if (instruction.Opcode is 0x194 or 0x195)
            return TryCompareStrings(script, instruction, out error);
        if (instruction.Opcode is 0x19B or 0x19C)
            return TryMessageControlLifecycle(instruction, out error);
        if (instruction.Opcode == 0x19D)
            return TryTestResourceExists(instruction, out error);
        if (instruction.Opcode == 0xD3)
            return TryResetBranchSelection(instruction, out error);
        if (instruction.Opcode == 0xD9)
            return TryClearNativeFlag1000Instruction(instruction, out error);
        if (instruction.Opcode is 0xD4 or 0xD6)
            return TryBuildBranchChoices(instruction, out error);
        if (instruction.Opcode == 0xD5)
            return TryWaitTimedBranch(instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode == 0x23C)
            return TrySampleClock(instruction, out error);
        if (instruction.Opcode == 0xD0)
            return TryReadSystemClock(instruction, out error);
        if (instruction.Opcode == 0x1CE)
            return TryToggleMessageControl(instruction, out error);
        if (instruction.Opcode is 0x204 or 0x205)
            return TryTextDrawInstruction(script, instruction, out error);
        if (instruction.Opcode == 0x2C5)
            return TryStringByteLengthInstruction(script, instruction, out error);
        if (instruction.Opcode is 0x2DC or 0x2DD or 0x2DE)
            return TryFontIndexQuery(script, instruction, out error);
        if (instruction.Opcode is 0x202 or 0x203)
            return TryLayerPropertyInstruction(instruction, out error);
        if (instruction.Opcode == 0x239)
            return TryLayerProperty239Instruction(instruction, out error);
        if (instruction.Opcode == 0x1FD)
            return TryEntityPresentation1FDInstruction(instruction, out error);
        if (instruction.Opcode == 0x1FE)
            return TryEntityPresentation1FEInstruction(instruction, out error);
        if (instruction.Opcode == 0x1FF)
            return TryEntityPresentation1FFInstruction(instruction, out error);
        if (instruction.Opcode == 0x20A)
            return TrySpriteBatchInstruction(instruction, out error);
        if (instruction.Opcode == 0x208)
            return TryTextureMetricsInstruction(instruction, out error);
        if (instruction.Opcode is >= 0x20C and <= 0x20E)
            return TryRenderTargetInstruction(instruction, out error);
        if (instruction.Opcode == 0x23D)
            return TryReleaseTransientTextures(instruction, out error);
        if (instruction.Opcode is 0x24B or 0x24C)
            return TryFieldTextureAuxiliaryInstruction(instruction, out error);
        if (instruction.Opcode == 0x131)
            return TryGetMessageWindowAlpha(instruction, out error);
        if (instruction.Opcode == 0x141)
            return TrySetMessageWindowAlpha(instruction, out error);
        if (instruction.Opcode is 0x132 or 0x133 or 0x134)
            return TryIntegerQueueInstruction(instruction, out error);
        if (instruction.Opcode == 0x137)
            return TryResetNativeIndexedOwner881(instruction, out error);
        if (instruction.Opcode is 0x135 or 0x136 or 0x13F)
            return TryBitOperation(instruction, out error);
        if (instruction.Opcode == 0x140)
            return TryHostMetadataLookup(script, instruction, out error);
        if (instruction.Opcode is 0x258 or 0x259)
            return TrySceneSlotInstruction(instruction, out error);
        if (instruction.Opcode is >= 0x214 and <= 0x21A)
            return TrySceneEntityInstruction(instruction, out error);
        if (instruction.Opcode == 0x13A)
            return TryFieldCommand13AInstruction(instruction, out error);
        if (instruction.Opcode == 0x228)
            return TrySceneWorldVectorInstruction(instruction, out error);
        if (instruction.Opcode is 0x230 or 0x231 or 0x249 or 0x251 or 0x2DA)
            return TryFieldRenderInstruction(instruction, out error);
        if (instruction.Opcode == 0x20B)
            return TryFieldRectangleInstruction(instruction, out error);
        if (instruction.Opcode == 0x207)
            return TryFieldBlitInstruction(instruction, out error);
        if (instruction.Opcode == 0x222)
            return TryFieldPresentRangeInstruction(instruction, out error);
        if (instruction.Opcode == 0x248)
            return TryTiledSurfaceEdgeInstruction(instruction, out error);
        if (instruction.Opcode == 0x232)
            return TryFieldColorRangeInstruction(instruction, out error);
        if (instruction.Opcode == 0x229)
            return TryFieldViewSetupInstruction(instruction, out error);
        if (instruction.Opcode is 0x22A or 0x22C)
            return TryFieldVectorInstruction(instruction, out error);
        if (instruction.Opcode is 0x22D or 0x22F)
            return TryTimedFieldVectorInstruction(instruction, out error);
        if (instruction.Opcode == 0x22E)
            return TryTimedViewRotationInstruction(instruction, out error);
        if (instruction.Opcode == 0x23B)
            return TryFieldDigitDrawInstruction(instruction, out error);
        if (instruction.Opcode == 0x21B)
            return TrySceneControlInstruction(instruction, out error);
        if (instruction.Opcode is 0x1C7 or 0x1CC)
            return TryEngineQueryInstruction(instruction, out error);
        if (instruction.Opcode == 0x224)
            return TrySceneObjectRegistryInstruction(instruction, out error);
        if (instruction.Opcode is 0x242 or 0x243)
            return TrySceneAuxiliaryInstruction(instruction, out error);
        if (instruction.Opcode is >= 0x21E and <= 0x220)
            return TrySceneTransformInstruction(instruction, out error);
        if (instruction.Opcode is 0x7B or 0x7C or 0xAE or 0x199 or 0x1A8 or 0x1AD)
            return TryEntryControlInstruction(instruction, out nextInstructionPointer, out error);
        if (instruction.Opcode is 0x88 or 0x90 or 0x93 or 0x94 or 0x97)
            return TryMouseRegionInstruction(instruction, out error);
        if (instruction.Opcode == 0x191)
            return TryIntegerAbsolute(instruction, out error);
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryMoveInteger(Sys4Instruction instruction,out string? error)
    {
        error=null;
        return TryWrite(instruction.Argument(0),Read(instruction.Argument(1),out error),ref error);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryIntegerArithmetic(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if (instruction.Opcode == 0x55)
            return TryWrite(instruction.Argument(0), Read(instruction.Argument(1), out error), ref error);

        if (instruction.Opcode is < 0x50 or > 0x5F)
            return false;
        var left = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var right = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        if(instruction.Opcode is 0x53 or 0x54 && right==0)
        {
            error=nameof(DivideByZeroException);
            return false;
        }
        var value = instruction.Opcode switch
            {
                0x50 => unchecked(left + right),
                0x51 => unchecked(left - right),
                0x52 => unchecked(left * right),
                0x53 => left / right,
                0x54 => left % right,
                0x56 => left & right,
                0x57 => left | right,
                0x58 => left >> (right & 31),
                0x59 => left << (right & 31),
                0x5A => left == right ? 1 : 0,
                0x5B => left != right ? 1 : 0,
                0x5C => left < right ? 1 : 0,
                0x5D => left <= right ? 1 : 0,
                0x5E => left > right ? 1 : 0,
                0x5F => left >= right ? 1 : 0,
                _ => throw new NotSupportedException()
            };
        return TryWrite(instruction.Argument(0), value, ref error);
    }

    // Native 0x0041CE30: evaluate operand 1 and store it at engine +0x14E04.
    // CONFIG2/CONFIG4 bracket their interactive UI lifetime with values 7 and 1.
    private bool TrySetInterfaceModeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"set-interface-mode expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        NativeInterfaceMode = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        NativeInterfaceModeWriteCount++;
        return true;
    }

    // Native 0x0041D560 evaluates operands 3,2,1, then passes the tuple
    // unchanged to text 0x0044F6B0, which writes the ADV layout origin words
    // +0xC/+0x10 of (slot or current) - a window position, not a pointer
    // surface (658 static evidence). CONFIG2 authors (7, 0x29A, 0x18F); FELLOW
    // (7, 323, 480). The InputState record is kept as legacy proof metadata.
    private bool TryConfigurePointerSurfaceInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"configure-pointer-surface expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var id = Read(instruction.Argument(0), out error);
        if (error != null) return false;
        var width = Read(instruction.Argument(1), out error);
        if (error != null) return false;
        var height = Read(instruction.Argument(2), out error);
        if (error != null) return false;
        InputState.ConfigurePointerSurface(id, width, height);
        nativeAdvLayouts?.SetPosition(id, width, height);
        return true;
    }

    // Native 0x00427F80 reads message.AutoMessageTime0/1 and publishes it
    // through operand 2; any selector other than 0/1 is rejected.
    private bool TryReadAutoMessageTimeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"read-auto-message-time expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var selector = Read(instruction.Argument(0), out error);
        if (error != null) return false;
        if (!TextState.TryGetAutoMessageTime(selector, out var value))
        {
            error = $"read-auto-message-time rejected selector {selector}";
            return false;
        }
        return TryWrite(instruction.Argument(1), value, ref error);
    }

    private bool TryIntegerAbsolute(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"integer-absolute expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        // SYS4433 0x00427B60: progress 5, read operand 2, then write operand 1.
        // Native signed negation wraps INT_MIN; Math.Abs(int) would throw.
        EntryControlState.SetProgress(5);
        var source = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        return TryWrite(instruction.Argument(0), source < 0 ? unchecked(-source) : source, ref error);
    }

    private bool TryRandomModulo(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"random-modulo expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(5);
        RandomPhase++;
        if (RandomPhase > 12)
            RandomPhase = 0;
        _randomState = unchecked(_randomState * 0x343FDu + 0x269EC3u);
        var random = (int)((_randomState >> 16) & 0x7FFFu);
        var modulus = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if (modulus == 0)
        {
            error = nameof(DivideByZeroException);
            return false;
        }
        LastRandomValue = random % modulus;
        RandomModuloCount++;
        return TryWrite(instruction.Argument(0), LastRandomValue, ref error);
    }

    private bool TryFieldRenderInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode switch { 0x230 => 1, 0x231 => 4, 0x251 => 12, 0x2DA => 8, _ => 3 };
        if (instruction.ArgumentCount != expected)
        {
            error = $"field-render opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0x251)
        {
            EntryControlState.SetProgress(25);
            var values = new int[12];
            for (var index = values.Length - 1; index >= 0; index--)
            {
                values[index] = Read(instruction.Argument(index), out error);
                if (error != null)
                    return false;
            }
            if(_nativeSurfaceTransitionQueue!=null&&_nativeSurfaceTransitionQueue.Type3Enabled)
            {
                try{_nativeSurfaceTransitionQueue.Enqueue251(values,_nativePrepareTransitionTarget!);}
                catch(NotSupportedException e){error=e.Message;return false;}
                _nativeSurfaceTransitionQueue.PrepareKeyTraversal();
            }
            else FieldRenderState.Submit251(values);
            return true;
        }

        if (instruction.Opcode == 0x2DA)
        {
            EntryControlState.SetProgress(17);
            var values = new int[8];
            for (var index = 0; index < values.Length; index++)
            {
                values[index] = Read(instruction.Argument(index), out error);
                if (error != null)
                    return false;
            }
            if ((uint)values[0] >= 11)
            {
                error = $"field command 0x2DA index outside native 0..10 range: {values[0]}";
                return false;
            }
            FieldRenderState.Submit2DA(values[0], values[1], values[2], values[3], values[4],
                values[5], values[6], values[7]);
            return true;
        }
        if (instruction.Opcode == 0x230)
        {
            EntryControlState.SetProgress(3);
            var value = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            FieldRenderState.Submit230(value);
            return true;
        }
        if (instruction.Opcode == 0x231)
        {
            EntryControlState.SetProgress(9);
            var values = new int[4];
            // Native evaluates arguments four through one before forwarding them in logical order.
            for (var index = 3; index >= 0; index--)
            {
                values[index] = Read(instruction.Argument(index), out error);
                if (error != null)
                    return false;
            }
            FieldRenderState.Submit231(values[0], values[1], values[2], values[3]);
            return true;
        }

        EntryControlState.SetProgress(7);
        // Native first releases the existing operand-two slot, then resolves source and color key.
        var slot = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var sourceId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var colorKey = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var repeatedSlot = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        FieldRenderState.LoadTexture(sourceId, repeatedSlot, colorKey);
        var dimensions = TextureDimensionsResolver?.Invoke(sourceId);
        RenderState.LoadTexture(sourceId, repeatedSlot, colorKey,
            dimensions?.Width ?? 0, dimensions?.Height ?? 0, loadMode: 1);
        return true;
    }

    private bool TryFieldCommand13AInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 6)
        {
            error = $"field command 0x13A expects 6 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native resolves and validates the table index before evaluating the five payload values.
        var index = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if ((uint)index >= 11)
        {
            error = $"field command 0x13A index outside native 0..10 range: {index}";
            return false;
        }

        var values = new int[5];
        for (var valueIndex = 0; valueIndex < values.Length; valueIndex++)
        {
            values[valueIndex] = Read(instruction.Argument(valueIndex + 1), out error);
            if (error != null)
                return false;
        }

        FieldRenderState.Submit13A(index, values[0], values[1], values[2], values[3], values[4]);
        return true;
    }

    private bool TryFieldRectangleInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 7)
        {
            error = $"field rectangle expects 7 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(15);
        var values = new int[7];
        for (var index = 1; index < values.Length; index++)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        values[0] = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        FieldRenderState.SubmitRectangle(values[0], values[1], values[2], values[3], values[4],
            values[5], values[6]);
        RenderState.RecordOpaqueFullTextureFill(values[0], values[1], values[2], values[3], values[4],
            values[5], values[6]);
        return true;
    }

    private bool TryFieldBlitInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 8)
        {
            error = $"field blit expects 8 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(17);
        Span<int> values = stackalloc int[8];
        // Native builds source and destination rectangles before resolving the surface IDs.
        var evaluationOrder = new[] { 2, 3, 4, 2, 5, 3, 6, 7, 6, 4, 7, 5, 1, 0 };
        foreach (var index in evaluationOrder)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        FieldRenderState.SubmitBlit(values[0], values[1], values[2], values[3], values[4],
            values[5], values[6], values[7]);
        return true;
    }

    private bool TryTiledSurfaceEdgeInstruction(Sys4Instruction instruction, out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="tiled surface edge expects 1 argument";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);
        if(error!=null)return false;
        RenderState.TiledSurfaceEdgeLength=value;
        return true;
    }

    private bool TryFieldPresentRangeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"field present range expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        // Native resolves length first, then the first object ID.
        var length = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var start = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if(_nativeRangeRenderPass!=null)
            _nativeRangeRenderPass.Execute(start,length,((ISys4NativeGraphicsOwnerHost)_nativeGraphicsWaitHost!).GraphicsState.ClockB56C);
        else FieldRenderState.PresentRange(start, length);
        return true;
    }

    private bool TryFieldColorRangeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 4)
        {
            error = $"field color range expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(9);
        var alpha = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var rgb = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var currentAlpha = 0xFFFFFFFFu;
        if (alpha < 0)
        {
            var startForAlpha = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            if (RenderState.TryGetLayer(startForAlpha, out var alphaLayer))
                currentAlpha = alphaLayer.PresentationArgb;
        }
        var nativeAlpha = alpha < 0 ? (int)(currentAlpha >> 24) : Math.Min(alpha, 255);
        var nativeRgb = unchecked((uint)rgb);
        if (rgb < 0)
        {
            var startForRgb = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            nativeRgb = RenderState.TryGetLayer(startForRgb, out var rgbLayer)
                ? rgbLayer.PresentationArgb
                : 0xFFFFFFFFu;
        }
        var packed = unchecked((uint)(nativeAlpha << 24)) | (nativeRgb & 0x00FFFFFFu);
        var length = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var start = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        FieldRenderState.SetColorRange(start, length, packed);
        return true;
    }

    private bool TryFieldViewSetupInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 5)
        {
            error = $"field view setup expects 5 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(11);
        _nativeConfiguredViewState?.Reset();
        if(_nativeConfiguredViewState==null){_nativeConfiguredViewPrefix??=new Sys4NativeConfiguredViewPrefix();_nativeConfiguredViewPrefix.BeginSetup();}
        var second = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var first = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        _nativeConfiguredViewState?.SetRange(first,second);
        if(_nativeConfiguredViewState==null)_nativeConfiguredViewPrefix!.SetRange(first,second);
        var x = _nativeConfiguredViewState==null?Read(instruction.Argument(2), out error):ReadNumeric(instruction.Argument(2),out error);
        if (error != null)
            return false;
        var y = _nativeConfiguredViewState==null?Read(instruction.Argument(3), out error):ReadNumeric(instruction.Argument(3),out error);
        if (error != null)
            return false;
        var z = _nativeConfiguredViewState==null?Read(instruction.Argument(4), out error):ReadNumeric(instruction.Argument(4),out error);
        if (error != null)
            return false;
        if(_nativeConfiguredViewState!=null)_nativeConfiguredViewState.SetPivot((float)x,(float)y,(float)z);
        else
        {
            FieldRenderState.ResetAndSetupView(first, second, (float)x, (float)y, (float)z);
            _nativeConfiguredViewPrefix!.CompletePivot((float)x,(float)y,(float)z,
                SupportedNativeViewPrefixNumber(instruction.Argument(2),x)&&SupportedNativeViewPrefixNumber(instruction.Argument(3),y)&&SupportedNativeViewPrefixNumber(instruction.Argument(4),z));
        }
        return true;
    }

    private bool TryFieldVectorInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"field vector opcode 0x{instruction.Opcode:X} expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(7);
        Span<float> values = stackalloc float[3];
        var prefixSupported=true;
        for (var index = 0; index < values.Length; index++)
        {
            var value = _nativeConfiguredViewState==null?Read(instruction.Argument(index), out error):ReadNumeric(instruction.Argument(index),out error);
            if (error != null)
                return false;
            prefixSupported&=SupportedNativeViewPrefixNumber(instruction.Argument(index),value);
            values[index] = instruction.Opcode == 0x22A ? (float)(value / 100.0) : (float)value;
        }
        if(_nativeConfiguredViewState==null&&!prefixSupported)_nativeConfiguredViewPrefix?.Invalidate();
        if (instruction.Opcode == 0x22A)
        {
            if(_nativeConfiguredViewState!=null)_nativeConfiguredViewState.SetScale(values[0],values[1],values[2]);
            else{FieldRenderState.SetNormalizedVector(values[0], values[1], values[2]);_nativeConfiguredViewPrefix?.SetScale(values[0],values[1],values[2]);}
        }
        else
        {
            if(_nativeConfiguredViewState!=null)_nativeConfiguredViewState.SetTranslation(values[0],values[1],values[2]);
            else{FieldRenderState.SetDirectVector(values[0], values[1], values[2]);_nativeConfiguredViewPrefix?.SetTranslation(values[0],values[1],values[2]);}
        }
        return true;
    }

    private bool TryTimedFieldVectorInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 5)
        {
            error = $"timed field vector opcode 0x{instruction.Opcode:X} expects 5 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(11);
        // Native order: float operands 3..5, then integer operands 2 and 1.
        Span<float> values = stackalloc float[3];
        var prefixSupported=true;
        for (var index = 0; index < values.Length; index++)
        {
            var value = _nativeConfiguredViewState==null?Read(instruction.Argument(index + 2), out error):ReadNumeric(instruction.Argument(index + 2),out error);
            if (error != null)
                return false;
            prefixSupported&=SupportedNativeViewPrefixNumber(instruction.Argument(index+2),value);
            values[index] = instruction.Opcode == 0x22D ? (float)(value / 100.0) : (float)value;
        }
        var duration = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var delay = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if(_nativeConfiguredViewState==null&&!prefixSupported)_nativeConfiguredViewPrefix?.Invalidate();
        if (instruction.Opcode == 0x22D)
        {
            if(_nativeConfiguredViewState!=null)_nativeConfiguredViewState.SetTimedScale(delay,duration,values[0],values[1],values[2]);
            else{FieldRenderState.SetTimedNormalizedVector(delay, duration, values[0], values[1], values[2]);_nativeConfiguredViewPrefix?.SetTimedScale(delay,duration,values[0],values[1],values[2]);}
        }
        else
        {
            if(_nativeConfiguredViewState!=null)_nativeConfiguredViewState.SetTimedTranslation(delay,duration,values[0],values[1],values[2]);
            else{FieldRenderState.SetTimedDirectVector(delay, duration, values[0], values[1], values[2]);_nativeConfiguredViewPrefix?.SetTimedTranslation(delay,duration,values[0],values[1],values[2]);}
        }
        return true;
    }

    // 00421940 (0x22E): progress 13, operands 3..6 as float, then 2 and 1; 00479020 schedules the rotation of the embedded view record.
    private bool TryTimedViewRotationInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 6)
        {
            error = $"native 0x22E expects 6 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (_nativeConfiguredViewState == null || _nativeRangeRenderPass?.NativeRecordRegistry is not { RotationCommandsPrepared: true })
        {
            error = "Native 0x22E view rotation (00421940/00479020) requires the attached configured view and prepared rotation owners.";
            return false;
        }
        EntryControlState.SetProgress(13);
        Span<float> values = stackalloc float[4];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = ReadRawRecordNumber(instruction.Argument(index + 2), false, out error);
            if (error != null)
                return false;
        }
        var duration = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var delay = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        try { _nativeConfiguredViewState.SetTimedRotation(delay, duration, values[0], values[1], values[2], values[3]); }
        catch (NotSupportedException e) { error = e.Message; return false; }
        return true;
    }

    private bool TryFieldDigitDrawInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 7)
        {
            error = $"field digit draw expects 7 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(15);
        var layerId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var configIndex = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if ((uint)configIndex >= 11 || !FieldRenderState.TryGetCommand2DA(configIndex, out var config) ||
            config.First == 0)
        {
            error = $"field digit draw references unavailable configuration: {configIndex}";
            return false;
        }
        var value = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var destinationX = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var destinationY = Read(instruction.Argument(4), out error);
        if (error != null)
            return false;
        var digitCount = Read(instruction.Argument(5), out error);
        if (error != null)
            return false;
        var flags = Read(instruction.Argument(6), out error);
        if (error != null)
            return false;
        if (digitCount <= 0)
        {
            error = $"field digit draw count must be positive: {digitCount}";
            return false;
        }

        RenderState.InvalidateLayers(layerId, digitCount);
        var remaining = value;
        var actualDigits = System.Math.Max(1, System.Math.Abs((long)value).ToString(
            System.Globalization.CultureInfo.InvariantCulture).Length);
        var advance = config.Fourth + config.Seventh;
        for (var position = digitCount - 1; position >= 0; position--)
        {
            var digit = System.Math.Abs(remaining % 10);
            var visible = (flags & 1) != 0 || position == digitCount - 1 || remaining != 0;
            if (visible)
            {
                var alignedPosition = position;
                if ((flags & 2) != 0)
                    alignedPosition -= (digitCount - actualDigits + 1) / 2;
                else if ((flags & 4) != 0)
                    alignedPosition = actualDigits - (digitCount - position);
                RenderState.Draw(layerId, config.First,
                    config.Second + digit * (config.Fourth + config.Sixth), config.Third,
                    config.Fourth, config.Fifth, destinationX + advance * alignedPosition, destinationY);
                layerId++;
            }
            remaining /= 10;
        }
        return true;
    }

    private bool TrySceneSlotInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x259)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"native slot reset expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(1);SceneSlotState.Reset();_nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces.ResetDescriptorFlagsForCommand();
            return true;
        }

        if (instruction.ArgumentCount != 2)
        {
            error = $"native slot flags expect 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5); //423090 reads mask before index.
        var mask = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var index = Read(instruction.Argument(0), out error);
        if (error != null || !SceneSlotState.TrySet(index, mask, out error))
            return false;
        _nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces.SetDescriptorFlagsForCommand(index, mask);
        return true;
    }

    private bool TrySceneEntityInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode is >= 0x214 and <= 0x216)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"entity-scalar opcode 0x{instruction.Opcode:X} expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(5);
            if (instruction.Opcode == 0x214)
            {
                var secondId = Read(instruction.Argument(1), out error);
                if (error != null)
                    return false;
                var firstId = Read(instruction.Argument(0), out error);
                if (error != null)
                    return false;
                SceneEntityState.SwapOrMove(firstId, secondId);
            }
            else
            {
                var source = Read(instruction.Argument(1), out error);
                if (error != null)
                    return false;
                var value = instruction.Opcode == 0x215
                    ? SceneEntityState.ReadScalar(source)
                    : RenderState.QueryTextureResourceIdentity(source);
                if (!TryWrite(instruction.Argument(0), value, ref error))
                    return false;
            }
            EntryControlState.SetProgress(5);
            return true;
        }
        if (instruction.ArgumentCount != 4)
        {
            error = $"entity-vector opcode 0x{instruction.Opcode:X} expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var entityId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (instruction.Opcode is 0x217 or 0x219)
        {
            var x = ReadNumeric(instruction.Argument(1), out error);
            if (error != null)
                return false;
            var y = ReadNumeric(instruction.Argument(2), out error);
            if (error != null)
                return false;
            var z = ReadNumeric(instruction.Argument(3), out error);
            if (error != null)
                return false;
            SceneEntityState.WriteVector(entityId, new Sys4RawVector3(
                BitConverter.SingleToInt32Bits((float)x),
                BitConverter.SingleToInt32Bits((float)y),
                BitConverter.SingleToInt32Bits((float)z)), instruction.Opcode == 0x219);
            EntryControlState.SetProgress(9);
            return true;
        }
        var vector = SceneEntityState.Read(entityId, instruction.Opcode == 0x21A);
        if (!TryWriteNumeric(instruction.Argument(1), BitConverter.Int32BitsToSingle(vector.X), ref error) ||
            !TryWriteNumeric(instruction.Argument(2), BitConverter.Int32BitsToSingle(vector.Y), ref error) ||
            !TryWriteNumeric(instruction.Argument(3), BitConverter.Int32BitsToSingle(vector.Z), ref error))
            return false;
        EntryControlState.SetProgress(9);
        return true;
    }

    private bool TryEntityPresentation1FDInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 4)
        {
            error = $"entity presentation opcode 0x1FD expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(9);
        var x = ReadNumeric(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var y = ReadNumeric(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var z = ReadNumeric(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var entityId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;

        static int Raw(double value) => BitConverter.SingleToInt32Bits((float)(value / 100.0));
        SceneEntityState.ApplyPresentation1FD(entityId,
            new Sys4RawVector3(Raw(x), Raw(y), Raw(z)));
        return true;
    }

    private bool TryEntityPresentation1FFInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 4)
        {
            error = $"entity presentation opcode 0x1FF expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(9);
        var x = ReadNumeric(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var y = ReadNumeric(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var z = ReadNumeric(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var entityId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;

        static int Raw(double value) => BitConverter.SingleToInt32Bits((float)value);
        SceneEntityState.ApplyPresentation1FF(entityId,
            new Sys4RawVector3(Raw(x), Raw(y), Raw(z)));
        return true;
    }

    private bool TryEntityPresentation1FEInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 5)
        {
            error = $"entity presentation opcode 0x1FE expects 5 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(11);
        var x = ReadNumeric(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var y = ReadNumeric(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var z = ReadNumeric(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var degreesValue = ReadNumeric(instruction.Argument(4), out error);
        if (error != null)
            return false;
        var entityId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;

        static int Raw(float value) => BitConverter.SingleToInt32Bits(value);
        var degrees = (float)degreesValue;
        var radians = (float)((double)degrees * Math.PI / 180.0);
        SceneEntityState.ApplyPresentation1FE(entityId,
            new Sys4RawVector3(Raw((float)x), Raw((float)y), Raw((float)z)),
            Raw(degrees), Raw(radians));
        return true;
    }

    // 00422ED0: marker 21, integer operands 10 to 1, then the producer 00486800.
    private bool TryStripWipe24FInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != Sys4NativeQueueType2.Operands)
        {
            error = $"strip wipe opcode 0x24F expects 10 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(21);
        var values = new int[Sys4NativeQueueType2.Operands];
        for (var index = values.Length - 1; index >= 0; index--)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        try{_nativeSurfaceTransitionQueue!.Enqueue24F(values,_nativePrepareTransitionTarget!);}
        catch(NotSupportedException e){error=e.Message;return false;}
        _nativeSurfaceTransitionQueue.PrepareKeyTraversal();
        return true;
    }

    // 00422F60: marker 21, integer operands 10 to 1, then the producer 004869E0.
    private bool TrySlideBlur250Instruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 10)
        {
            error = $"slide blur opcode 0x250 expects 10 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (_nativeSurfaceTransitionQueue == null || !_nativeSurfaceTransitionQueue.Type3Enabled)
        {
            error = "slide blur opcode 0x250 requires the native graphics queue with shader level 2 and effect 203; the native fallback 481200 is not modelled";
            return false;
        }
        EntryControlState.SetProgress(21);
        var values = new int[10];
        for (var index = values.Length - 1; index >= 0; index--)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        try{_nativeSurfaceTransitionQueue.Enqueue250(values,_nativePrepareTransitionTarget!);}
        catch(NotSupportedException e){error=e.Message;return false;}
        _nativeSurfaceTransitionQueue.PrepareKeyTraversal();
        return true;
    }

    private bool TryEntityComposition223Instruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 8)
        {
            error = $"entity composition opcode 0x223 expects 8 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(17);
        var values = new int[8];
        for (var index = 7; index >= 0; index--)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        if(_nativeSurfaceTransitionQueue!=null)
        {
            //The target-preparation owner fails closed for unrecovered 004862B0 target kinds/dimensions.
            try{_nativeSurfaceTransitionQueue.Enqueue(values[0],values[1],values[2],values[3],
                values[4],values[5],values[6],values[7],_nativePrepareTransitionTarget!);}
            catch(NotSupportedException e){error=e.Message;return false;}
            //Native 00484730 allocates the tree node during the enqueue;the ordered key snapshot is rebuilt here,never in a pass.
            _nativeSurfaceTransitionQueue.PrepareKeyTraversal();
        }
        else
            SceneEntityState.ApplyComposition223(values[0], values[1], values[2], values[3],
                values[4], values[5], values[6], values[7]);
        return true;
    }

    private bool TrySceneAuxiliaryInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x242 ? 2 : 0;
        if (instruction.ArgumentCount != expected)
        {
            error = $"scene auxiliary opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (instruction.Opcode == 0x243)
        {
            EntryControlState.SetProgress(1);
            TransitionState.ApplyNative243();
            return true;
        }
        var entityId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var value = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        SceneEntityState.WriteNativeField2D0(entityId, value);
        EntryControlState.SetProgress(5);
        return true;
    }

    private bool TrySceneWorldVectorInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 5)
        {
            error = $"scene world-vector query expects 5 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var entityId = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        EntryControlState.SetProgress(11);
        if (!SceneEntityState.TryReadWorldVector(entityId, out var vector))
            return TryWrite(instruction.Argument(0), 1, ref error);
        if (!TryWrite(instruction.Argument(2), vector.X, ref error) ||
            !TryWrite(instruction.Argument(3), vector.Y, ref error) ||
            !TryWrite(instruction.Argument(4), vector.Z, ref error))
            return false;
        return TryWrite(instruction.Argument(0), 0, ref error);
    }

    private bool TrySceneTransformInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x21F ? 7 : 6;
        if (instruction.ArgumentCount != expected)
        {
            error = $"scene transform opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var values = new int[expected];
        for (var index = 0; index < expected; index++)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }

        static int Raw(float value) => BitConverter.SingleToInt32Bits(value);
        if (instruction.Opcode == 0x21E)
        {
            var parameters = new Sys4RawVector3(
                Raw((float)((double)values[3] / 100.0)),
                Raw((float)((double)values[4] / 100.0)),
                Raw((float)((double)values[5] / 100.0)));
            SceneEntityState.ApplyTransform21E(values[0], values[1], values[2], parameters);
            EntryControlState.SetProgress(13);
            return true;
        }

        var first = Raw((float)values[3]);
        var second = Raw((float)values[4]);
        var third = Raw((float)values[5]);
        if (instruction.Opcode == 0x21F)
        {
            var degrees = (float)values[6];
            var radians = (float)((double)degrees * Math.PI / 180.0);
            SceneEntityState.ApplyTransform21F(values[0], values[1], values[2],
                new Sys4RawVector3(first, second, third), Raw(degrees), Raw(radians));
            EntryControlState.SetProgress(15);
            return true;
        }

        SceneEntityState.ApplyTransform220(values[0], values[1], values[2],
            new Sys4RawVector3(first, second, third));
        EntryControlState.SetProgress(13);
        return true;
    }

    private bool TrySceneControlInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = "Opcode 0x21B requires one argument.";
            return false;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        SceneControlState.WriteNativeField9D73C(value);
        EntryControlState.SetProgress(3);
        return true;
    }

    private bool TryEngineQueryInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"Opcode 0x{instruction.Opcode:X} requires one destination argument.";
            return false;
        }

        var value = instruction.Opcode == 0x1C7
            ? EngineQueryState.QueryNativeControlFlag08000000(TransitionState.NativeControlFlags)
            : EngineQueryState.QueryNativeField7207C(TextState.NativeField7207C);
        if (!TryWrite(instruction.Argument(0), value, ref error))
            return false;
        EntryControlState.SetProgress(3);
        return true;
    }

    private bool TrySceneObjectRegistryInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = "Opcode 0x224 requires no arguments.";
            return false;
        }

        if(_nativeSurfaceTransitionQueue!=null){_nativeSurfaceTransitionQueue.Clear();_nativeSurfaceTransitionQueue.PrepareKeyTraversal();}
        else SceneObjectRegistryState.Reset();
        EntryControlState.SetProgress(1);
        return true;
    }

    private bool TryEntryControlInstruction(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.Opcode == 0x7B)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"entry-control register expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }

            if (!TryResolveStoredTarget(instruction.Argument(0), out var firstTarget, out error) ||
                !TryResolveStoredTarget(instruction.Argument(1), out var secondTarget, out error))
                return false;
            EntryControlState.Register(firstTarget, secondTarget);
            return true;
        }

        if (instruction.ArgumentCount != 0)
        {
            error = $"entry-control 0x{instruction.Opcode:X} expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (instruction.Opcode == 0x1AD)
        {
            if(!EntryControlState.TryActivate(out error))return false;
            NativeSaveBoundary709.Publish(_nativeInputSlot);
            return true;
        }
        if (instruction.Opcode == 0x1A8)
        {
            EntryControlState.MarkProgressOne();
            return true;
        }
        if (instruction.Opcode == 0x199)
        {
            var resumeOffset = instruction.ByteOffset + 4;
            if(_nativeInputCallbacks!=null)
            {
                _nativeInputCallbacks.ClearPendingMask();var flags=NativeHostFlagsA5198;
                var ok=ControlTransferState.TryNativeRoute(EntryControlState,resumeOffset,_activeScriptName,ref flags,out nextInstructionPointer,out error);
                if(ok)NativeHostFlagsA5198=flags;return ok;
            }
            return ControlTransferState.TryRoute(EntryControlState, resumeOffset, _activeScriptName,
                out nextInstructionPointer, out error);
        }
        if (instruction.Opcode == 0x7C)
        {
            if(_nativeInputCallbacks!=null&&(ControlTransferState.TransferFlags&0x02000000u)==0)EntryControlState.SetProgress(1);
            var ok=ControlTransferState.TryComplete(EntryControlState,_activeScriptName,out nextInstructionPointer,out error);
            if(ok&&_nativeInputCallbacks!=null){NativeHostFlagsA5198=ControlTransferState.SavedControlFlags;ResumeNativeMessageCancel966();MouseRegionState.ClearNativeHoverSelection();}
            return ok;
        }
        // Native0xAE/416F10 writes progress1 even when load57FB0 is clear.
        // Pending native restoration still refuses until its owners are joined.
        EntryControlState.SetProgress(1);
        return ControlTransferState.TryProbeContextResume(out error);
    }

    private bool TryMouseRegionInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x88)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"mouse-region control expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            var value = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            //0041D250: the two addresses alias inputFD4 and the persistent
            //engine59388 setting. Nonzero arms71F20; zero clears skip only.
            ApplyNativeSkipValue719(value);
            MouseRegionState.SetControl(value);
            return true;
        }
        if (instruction.Opcode is 0x93 or 0x94)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"mouse-region lifecycle 0x{instruction.Opcode:X} expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            if (instruction.Opcode == 0x93)
            {EntryControlState.SetProgress(1);NativeHostFlagsA5198&=0xFF7FFFFFu;MouseRegionState.Reset();}
            else
            {EntryControlState.SetProgress(1);MouseRegionState.BeginTracking(10000, InputState.CursorX, InputState.CursorY);}
            return true;
        }
        var expectedArguments = instruction.Opcode == 0x90 ? 7 : 5;
        if (instruction.ArgumentCount != expectedArguments)
        {
            error = $"mouse-region 0x{instruction.Opcode:X} expects {expectedArguments} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        var x = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var y = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var width = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var height = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var right = unchecked(x + width);
        var bottom = unchecked(y + height);

        if (instruction.Opcode == 0x97)
        {
            var value = Read(instruction.Argument(4), out error);
            if (error != null)
                return false;
            MouseRegionState.UpdateFirstExactRectangle(x, y, right, bottom, value);
            return true;
        }

        var primary = Read(instruction.Argument(4), out error);
        if (error != null || !IsStoredTargetValid(primary, out error))
            return false;
        var secondary = Read(instruction.Argument(5), out error);
        if (error != null || !IsStoredTargetValid(secondary, out error))
            return false;
        var tertiary = Read(instruction.Argument(6), out error);
        if (error != null || !IsStoredTargetValid(tertiary, out error))
            return false;
        return MouseRegionState.TryRegister(new Sys4MouseRegion(x, y, right, bottom,
            primary, secondary, tertiary), _activeScriptName, out error);
    }

    private bool IsStoredTargetValid(int targetWordOffset, out string? error)
    {
        error = null;
        if (targetWordOffset == -1)
            return true;
        var targetByteOffset = unchecked(Sys4Header.Size + targetWordOffset * 4);
        if (_instructionsByOffset != null && _activeScript!.TryGetInstruction(targetByteOffset,out _))
            return true;
        error = $"stored target 0x{targetByteOffset:X} is not an instruction boundary";
        return false;
    }

    private bool TryResolveStoredTarget(Sys4Argument argument, out int targetByteOffset, out string? error)
    {
        targetByteOffset = -1;
        var targetWordOffset = Read(argument, out error);
        if (error != null || targetWordOffset == -1)
            return error == null;
        targetByteOffset = unchecked(Sys4Header.Size + targetWordOffset * 4);
        if (_instructionsByOffset == null || !_activeScript!.TryGetInstruction(targetByteOffset,out _))
        {
            error = $"entry-control target 0x{targetByteOffset:X} is not an instruction boundary";
            return false;
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryJump(Sys4Instruction instruction, out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            return InvalidArity("jmp",1,instruction.ArgumentCount,out error);
        }

        return TryResolveBranchTarget(instruction.Argument(0), out nextInstructionPointer, out error);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryConditionalJump(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            return InvalidArity("jcc",3,instruction.ArgumentCount,out error);
        }

        var condition = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var target = condition != 0 ? instruction.Argument(1) : instruction.Argument(2);
        if (!TryResolveBranchTarget(target, out nextInstructionPointer, out error))
            return false;
        ConditionalBranchCount++;
        return true;
    }

    private bool TryCall(Sys4Instruction instruction, out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"call expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        var targetWordOffset = Read(instruction.Argument(0), out error);
        if (error != null || targetWordOffset == -1)
            return error == null;
        if (_returnStack.Count >= 256)
        {
            error = "subroutine return stack exceeds native 256-entry capacity";
            return false;
        }

        _returnStack.Push(instruction.ByteOffset + 4 + instruction.ArgumentCount * 8);
        nextInstructionPointer = unchecked(Sys4Header.Size + targetWordOffset * 4);
        SubroutineCallCount++;
        if (_returnStack.Count > MaxCallDepth)
            MaxCallDepth = _returnStack.Count;
        return true;
    }

    private bool TryCallScript(Sys4Instruction instruction, out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"call-script expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        if (ExternalScriptResolver == null)
        {
            error = "call-script has no external script resolver";
            return false;
        }
        if (_activeScript == null || _instructionsByOffset == null)
        {
            error = "call-script requires active script context";
            return false;
        }
        if (_externalFrames.Count >= 39)
        {
            error = "external script stack exceeds native 40-context capacity";
            return false;
        }
        if(_nativeInputHost!=null&&_nativeInputSlot>=39)
        {error="external script stack exceeds native 40-context capacity (10001)";return false;}

        var scriptId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        Sys4ResolvedScript resolved;
        try
        {
            resolved = ExternalScriptResolver(scriptId);
        }
        catch (Exception exception)
        {
            error = $"call-script 0x{scriptId:X} resolution failed: {exception.Message}";
            return false;
        }
        MarkNativeResourceOpen952(scriptId);
        if (resolved.Script.Instructions.Count == 0)
        {
            error = $"call-script 0x{scriptId:X} resolved empty script {resolved.LogicalId}";
            return false;
        }

        var resumeOffset = instruction.ByteOffset + 4 + instruction.ArgumentCount * 8;
        AdoptFreshRoot974();
        _externalFrames.Push(new Sys4ExternalFrame(_activeScript, _instructionsByOffset, resumeOffset,
            _returnStack, _localIntegers, _localFloats, _localIntegerPointers, _localStrings, _localStringPointers,
            EntryControlState, _activeScriptId, _activeScriptName, _activeNativeContextId, false,
            InteractiveMessageWaits,_nativeInputSlot,nativeCallByte944:instruction.ByteOffset));
        int parentSlot964=_nativeInputSlot;
        if(_nativeInputCallbacks!=null)
        {
            _nativeInputSlot++;
            if(_nativeInputSlot<Sys4NativeInputCallbacks.ContextCount)DisposeNativeContextRecord(_nativeInputSlot);
            else _nativeInputShadowInvalid=true;
        }
        var record964=RecordLiveCall964(resolved,parentSlot964);
        _activeScript = resolved.Script;
        _instructionsByOffset = IndexInstructions(resolved.Script);
        _returnStack = record964?.ReturnStack ?? new Sys4IntegerReturnStack();
        _localIntegers = record964?.LocalIntegers ?? new Sys4IntegerCells();
        _localFloats = record964?.LocalFloats ?? new Dictionary<uint, float>();
        _localIntegerPointers = record964?.LocalIntegerPointers ?? new Sys4IntegerPointers();
        _localStrings = record964?.LocalStrings ?? new Dictionary<uint, string>();
        _localStringPointers = record964?.LocalStringPointers ?? new Dictionary<uint, Sys4StringAddress>();
        EntryControlState = record964?.EntryControlState ?? new Sys4EntryControlState();
        _activeScriptId = resolved.NumericId;
        _activeScriptName = resolved.LogicalId;
        _activeNativeContextId = record964 != null ? _nativeInputSlot : null;
        if (InteractiveExternalCallPredicate?.Invoke(resolved.NumericId) == true)
            InteractiveMessageWaits = true;
        UpdateVoicePresentationSuppression();
        nextInstructionPointer = resolved.Script.Instructions[0].ByteOffset;
        ExternalScriptCallCount++;
        if (_externalFrames.Count > MaxExternalScriptDepth)
            MaxExternalScriptDepth = _externalFrames.Count;
        return true;
    }

    private bool TryActivateNativeContext(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"activate-native-context expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        if(NativeContextResolver==null&&nativeScriptLoadGuard==null)
        {error="activate-native-context has no native context resolver";return false;}
        if (_activeScript == null || _instructionsByOffset == null)
        {
            error = "activate-native-context requires active script context";
            return false;
        }

        if(nativeScriptLoadGuard!=null)EntryControlState.SetProgress(3);
        var contextId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (contextId < 0 || contextId >= 40)
        {
            error = $"native context index outside 0..39: {contextId}";
            return false;
        }

        if (!_nativeContexts.TryGetValue(contextId, out var context))
        {
            if(nativeScriptLoadGuard!=null){error="Native context has no loaded script (10005)";return false;}
            if(NativeContextResolver==null){error="activate-native-context has no native context resolver";return false;}
            Sys4ResolvedScript resolved;
            try
            {
                resolved = NativeContextResolver(contextId);
            }
            catch (Exception exception)
            {
                error = $"native context {contextId} resolution failed: {exception.Message}";
                return false;
            }
            if (resolved.Script.Instructions.Count == 0)
            {
                error = $"native context {contextId} resolved empty script {resolved.LogicalId}";
                return false;
            }
            context = new Sys4NativeContext(resolved);
            _nativeContexts.Add(contextId, context);
        }

        var resumeOffset = instruction.ByteOffset + 4 + instruction.ArgumentCount * 8;
        if(context.NativePreloaded){EntryControlState.SetProgress(3);context.NativeLoadParent57FEC=_nativeInputSlot;context.EntryControlState.SetProgress(0);}
        _externalFrames.Push(new Sys4ExternalFrame(_activeScript, _instructionsByOffset, resumeOffset,
            _returnStack, _localIntegers, _localFloats, _localIntegerPointers, _localStrings, _localStringPointers,
            EntryControlState, _activeScriptId, _activeScriptName, _activeNativeContextId, true,
            InteractiveMessageWaits,_nativeInputSlot));
        if(_nativeInputCallbacks!=null)_nativeInputSlot=contextId;
        _activeScript = context.Resolved.Script;
        _instructionsByOffset = context.Instructions;
        _returnStack = context.ReturnStack;
        _localIntegers = context.LocalIntegers;
        _localFloats = context.LocalFloats;
        _localIntegerPointers = context.LocalIntegerPointers;
        _localStrings = context.LocalStrings;
        _localStringPointers = context.LocalStringPointers;
        EntryControlState = context.EntryControlState;
        _activeScriptId = context.Resolved.NumericId;
        _activeScriptName = context.Resolved.LogicalId;
        _activeNativeContextId = contextId;
        nextInstructionPointer = context.Resolved.Script.Instructions[0].ByteOffset;
        NativeContextActivationCount++;
        return true;
    }

    private bool TryReturn(Sys4Instruction instruction, out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"ret expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (_returnStack.Count == 0 && _externalFrames.Count != 0)
        {
            RestoreExternalCaller();
            nextInstructionPointer = _instructionPointer;
            ReturnCount++;
            return true;
        }
        if (_returnStack.Count == 0)
        {
            error = "subroutine return stack is empty";
            return false;
        }

        nextInstructionPointer = _returnStack.Pop();
        ReturnCount++;
        return true;
    }

    private void RestoreExternalCaller()
    {
        var pendingCaller815=_externalFrames.Peek();
        if(pendingCaller815.IsRestoredSource815&&(_nativeInputCallbacks==null||pendingCaller815.IsNativeHostCallback||
            _activeNativeContextId!=_nativeInputSlot||pendingCaller815.NativeInputSlot+1!=_nativeInputSlot||!_nativeContexts.ContainsKey(_nativeInputSlot)))
            throw new InvalidOperationException("Restored source return lost its exact sequential child/context owner.");
        if (_activeNativeContextId.HasValue && _nativeContexts.TryGetValue(_activeNativeContextId.Value, out var context))
        {
            context.ReturnStack = _returnStack;
            context.LocalIntegers = _localIntegers;
            context.LocalFloats = _localFloats;
            context.LocalIntegerPointers = _localIntegerPointers;
            context.LocalStrings = _localStrings;
            context.LocalStringPointers = _localStringPointers;
            context.EntryControlState = EntryControlState;
        }
        var caller = _externalFrames.Pop();
        if(_nativeInputCallbacks!=null)
        {
            // 00418360 disposes the returning slot only when parent+1==current.
            if(!caller.IsNativeHostCallback&&caller.NativeInputSlot+1==_nativeInputSlot&&
                _nativeInputSlot<Sys4NativeInputCallbacks.ContextCount)
            {
                DisposeNativeContextRecord(_nativeInputSlot);
                // Same logical source retirement as the restoration-only791
                // ordinary return. Do not leave a disposed saved child available
                // for a later opcode8 activation. Host slot37 remains retained.
                // 964: the same for a child that a running call loaded.
                if(caller.IsRestoredSource815||_nativeContexts.TryGetValue(_nativeInputSlot,out var ended)&&ended.LiveCall964)_nativeContexts.Remove(_nativeInputSlot);
            }
            _nativeInputSlot=caller.NativeInputSlot;
        }
        _activeScript = caller.Script;
        _instructionsByOffset = caller.Instructions;
        _returnStack = caller.ReturnStack;
        _localIntegers = caller.LocalIntegers;
        _localFloats = caller.LocalFloats;
        _localIntegerPointers = caller.LocalIntegerPointers;
        _localStrings = caller.LocalStrings;
        _localStringPointers = caller.LocalStringPointers;
        EntryControlState = caller.EntryControlState;
        _activeScriptId = caller.ScriptId;
        _activeScriptName = caller.ScriptName;
        _activeNativeContextId = caller.NativeContextId;
        if(caller.IsRestoredSource815)NativeSavedValueSlot714=caller.NativeContextId;
        InteractiveMessageWaits = caller.InteractiveMessageWaits;
        _instructionPointer = caller.ResumeOffset;
        if(!caller.IsNativeHostCallback)NativeSaveBoundary709.ReturnedTo(_nativeInputSlot);
        if(caller.IsNativeHostCallback)
        {
            // Native -10 sentinel: original PC retained, no returning-bank
            // disposal, preserve callback's voice4000, remove saved200000.
            EntryControlState.SetProgress(0);NativeHostCallbackActive=false;
            NativeHostFlagsA5198=(NativeHostFlagsA5198&0x4000u)|(caller.SavedNativeHostFlags&0xFFDFFFFFu);
            if(!TryDispatchNativeHostCallback(out var callbackError))
                throw new InvalidOperationException(callbackError);
        }
        UpdateVoicePresentationSuppression();
        if(caller.IsNativeHostCallback)return;
        if (caller.IsNativeActivation)
            NativeContextReturnCount++;
        else
            ExternalScriptReturnCount++;
    }

    // 668 native 0x143 (handler 00417BA0, Doc/Game Systems/Opcodes/AppendAutorunQueue.md): frame progress 58014=1 and gate 73D60=1 while
    // slots 1..255 of the mount table are scanned ascending; each mounted slot appends `selector<<24` through 40F600, whose dispatch is
    // suppressed by the gate. Then gate and progress are cleared, the PC advances by 4 and 40F4D0 dispatches the first item (subject to
    // 635D8). Each queued child's -10 return (RestoreExternalCaller) releases the next item, so INIT2 resumes after the last autorun.
    // The mount provider is the VFS mount table; none mounted queues nothing. Selectors >=128 (negative records) are refused.
    internal Func<IReadOnlyList<int>>? NativeMountedAppendNamespaces { get; set; }
    internal int NativeAppendAutorunsQueued { get; private set; }
    private bool TryNativeAppendLaunchQueue(Sys4Instruction instruction,out int? nextInstructionPointer,out string? error)
    {
        nextInstructionPointer=null;error=null;
        EntryControlState.SetProgress(1);
        foreach(var ns in NativeMountedAppendNamespaces?.Invoke()??Array.Empty<int>())
        {
            if(ns is <1 or >=128){error=$"Native 0x143 mount slot {ns} would queue a negative/unsupported record.";return false;}
            (_nativeHostCallbacks??=new Queue<int>()).Enqueue(ns<<24);NativeAppendAutorunsQueued++;
        }
        EntryControlState.SetProgress(0);
        _instructionPointer=instruction.ByteOffset+4;
        var dispatched=TryDispatchNativeHostCallback(out error);
        nextInstructionPointer=_instructionPointer;
        return dispatched;
    }

    internal bool QueueNativeHostCallback(int resourceId,out string? error)
    {
        error=null;
        if(_nativeInputCallbacks==null||!TimerState.NativeClockEnabled)
        {error="Native host callbacks require recorded timing/input ownership.";return false;}
        if(resourceId==-1)return true;
        (_nativeHostCallbacks??=new Queue<int>()).Enqueue(resourceId);
        return NativeHostCallbackActive||TryDispatchNativeHostCallback(out error);
    }
    internal bool TryDispatchNativeHostCallback(out string? error)
    {
        error=null;
        if(NativeHostCallbackActive||NativeHostField635D8!=0||_nativeHostCallbacks==null||_nativeHostCallbacks.Count==0)
            return true;
        var resourceId=_nativeHostCallbacks.Dequeue();
        if(resourceId==0)return true; // Native pops one zero without activation.
        Sys4NativeContext? retained=null;Sys4ResolvedScript resolved;
        if(resourceId<0)
        {
            var slot=-(long)resourceId;
            if(slot>=40||(NativeContextResolver==null&&!_nativeContexts.ContainsKey((int)slot)))
            {error="Native callback retained context is absent (10001).";return false;}
            if(!_nativeContexts.TryGetValue((int)slot,out retained))
            {
                try {retained=new Sys4NativeContext(NativeContextResolver!((int)slot));}
                catch(Exception exception){error=$"Native callback context resolution failed: {exception.Message}";return false;}
                _nativeContexts[(int)slot]=retained;
            }
            resolved=retained.Resolved;
        }
        else
        {
            if(ExternalScriptResolver==null){error="Native host callback script resolver is absent.";return false;}
            try{resolved=ExternalScriptResolver(resourceId);}
            catch(Exception exception){error=$"Native host callback resolution failed: {exception.Message}";return false;}
            MarkNativeResourceOpen952(resourceId);
        }
        if(_activeScript==null||_instructionsByOffset==null||resolved.Script.Instructions.Count==0)
        {error="Native host callback requires nonempty started contexts.";return false;}
        _externalFrames.Push(new Sys4ExternalFrame(_activeScript,_instructionsByOffset,_instructionPointer,
            _returnStack,_localIntegers,_localFloats,_localIntegerPointers,_localStrings,_localStringPointers,
            EntryControlState,_activeScriptId,_activeScriptName,_activeNativeContextId,retained!=null,
            InteractiveMessageWaits,_nativeInputSlot,true,NativeHostFlagsA5198));
        NativeHostFlagsA5198=0;NativeHostCallbackActive=true;NativeHostCallbackActivationCount++;
        _nativeInputSlot=retained!=null?-resourceId:37;
        if(retained==null)
        {
            DisposeNativeContextRecord(37);_nativeContexts.Remove(37);
            _returnStack=new Sys4IntegerReturnStack();_localIntegers=new Sys4IntegerCells();
            _localFloats=new Dictionary<uint,float>();_localIntegerPointers=new Sys4IntegerPointers();
            _localStrings=new Dictionary<uint,string>();_localStringPointers=new Dictionary<uint,Sys4StringAddress>();
            EntryControlState=new Sys4EntryControlState();
            // Slot37 is mutable: a later negative callback must see this loaded
            // resource and its retained data, not the fixed startup resolver.
            var loaded=new Sys4NativeContext(resolved){ReturnStack=_returnStack,LocalIntegers=_localIntegers,
                LocalFloats=_localFloats,LocalIntegerPointers=_localIntegerPointers,LocalStrings=_localStrings,
                LocalStringPointers=_localStringPointers,EntryControlState=EntryControlState};
            _nativeContexts[37]=loaded;
        }
        else
        {
            _returnStack=retained.ReturnStack;_localIntegers=retained.LocalIntegers;_localFloats=retained.LocalFloats;
            _localIntegerPointers=retained.LocalIntegerPointers;_localStrings=retained.LocalStrings;
            _localStringPointers=retained.LocalStringPointers;EntryControlState=retained.EntryControlState;
        }
        _activeScript=resolved.Script;_instructionsByOffset=IndexInstructions(resolved.Script);
        _activeScriptId=resolved.NumericId;_activeScriptName=resolved.LogicalId;
        _activeNativeContextId=_nativeInputSlot;
        _instructionPointer=resolved.Script.Instructions[0].ByteOffset;EntryControlState.SetProgress(0);
        UpdateVoicePresentationSuppression();return true;
    }

    private void UpdateVoicePresentationSuppression()
    {
        AudioState.SuppressVoicePresentationRequests =
            YieldAfterExternalCallPredicate != null &&
            TryFindActiveScriptId(YieldAfterExternalCallPredicate, out _) ||
            SuppressVoiceForExternalCallPredicate != null &&
            TryFindActiveScriptId(SuppressVoiceForExternalCallPredicate, out _);
    }

    private static IReadOnlyDictionary<int, Sys4Instruction> IndexInstructions(Sys4Script script) =>
        script.InstructionIndex;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryResolveBranchTarget(Sys4Argument target, out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        var targetWordOffset = Read(target, out error);
        if (error != null || targetWordOffset == -1)
            return error == null;
        nextInstructionPointer = unchecked(Sys4Header.Size + targetWordOffset * 4);
        JumpCount++;
        return true;
    }

    private bool TrySetTb(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"SetTB expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (value == 0)
            TbState = 0x80000000;
        else if (value == 1)
            TbState = 0;
        else
        {
            error = $"SetTB expects 0 or 1, got {value}";
            return false;
        }
        return true;
    }

    private bool TryConfigurationEntryInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"configuration entry opcode 0x{instruction.Opcode:X} expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0x106)
        {
            if (!TryWrite(instruction.Argument(0), NativeField898, ref error))
                return false;
            NativeField898ReadCount++;
            return true;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        NativeFieldA51C4 = value;
        NativeFieldA51C4WriteCount++;
        return true;
    }

    private bool TryReadMouseRegionControlInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"mouse-region control query expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(3);
        return TryWrite(instruction.Argument(0), TextState.NativeField59388, ref error);
    }

    private bool TryConfigurationRuntimeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"configuration runtime opcode 0x{instruction.Opcode:X} expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        // Native 0x107 handler 41F530 reads operand 2 before operand 1 (codex-response-6a08892b); the other two keep their recorded order.
        var valueFirst = instruction.Opcode == 0x107;
        int selector = 0, value = 0;
        if (valueFirst)
        {
            value = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
        }
        selector = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (!valueFirst)
        {
            value = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
        }
        var accepted = instruction.Opcode switch
        {
            0x107 => InputState.TrySetNativeBinding(selector, value),
            0x1B9 => TextState.TrySetAutoMessageTime(selector, value),
            _ => AudioState.TrySetNativeEnableBank(selector, value)
        };
        if (!accepted)
        {
            error = $"configuration runtime opcode 0x{instruction.Opcode:X} rejected selector {selector}";
            return false;
        }
        return true;
    }

    private bool TryNativeField59390Instruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"native field 0x59390 opcode 0x{instruction.Opcode:X} expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        if (instruction.Opcode == 0x1B6)
        {
            if (!TryWrite(instruction.Argument(0), NativeField59390 != 0 ? 1 : 0, ref error))
                return false;
            NativeField59390ReadCount++;
            return true;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        NativeField59390 = value != 0 ? 1 : 0;
        NativeField59390WriteCount++;
        return true;
    }

    private bool TrySetReadTextSkipConfigurationInstruction(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="ReadTextSkip setter expects one argument";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        //41D990 forwards operand one to the message:ReadTextSkip setter.
        //Keep this recovery within the reached boolean settings domain;
        //general setting coercion/persistence remains a separate owner.
        if(value is not (0 or 1)){error="Native ReadTextSkip nonboolean setting policy requires recovery";return false;}
        ApplyNativeReadTextSkipValue720(value);
        return true;
    }

    private bool TryReadTextSkipConfigurationInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"ReadTextSkip query expects 1 destination argument, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(3);
        if (!TryWrite(instruction.Argument(0), TextState.Configuration720.ReadTextSkipValue, ref error))
            return false;
        ReadTextSkipQueryCount++;
        return true;
    }

    private bool TryClearNativeFlag1000Instruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"native flag 0x1000 clear expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(1);
        TransitionState.ClearNativeControlFlag(0x1000u);
        if (SpriteBatchState.UseActiveScriptControlFlags)
            SpriteBatchState.ActiveScriptControlFlags &= ~0x1000u;
        NativeFlag1000ClearCount++;
        return true;
    }

    private bool TryNativeAtomicInstruction(Sys4Instruction instruction,out int? nextInstructionPointer,out string? error)
    {
        nextInstructionPointer=null;error=null;
        if(instruction.ArgumentCount!=0)
        {error="Native atomic opcode expects no arguments.";return false;}
        EntryControlState.SetProgress(1);
        if(instruction.Opcode==0x1F4)
        {
            if(NativeHostField635D8!=0)NativeHostField635DC=unchecked(NativeHostField635DC+1);
            else
            {
                NativeHostField635D8=1;
                TimerState.SampleNativeGraphicsClock(((ISys4NativeGraphicsOwnerHost)_nativeGraphicsWaitHost!).GraphicsState);
            }
            return true;
        }
        if(NativeHostField635DC>=1){NativeHostField635DC--;return true;}
        if(NativeHostField635D8==0)return true;
        NativeHostField635D8=0;
        if(NativeHostCallbackActive)return true;
        // Dispatch may replace the active script. Store the caller continuation
        // first, then preserve the callback PC through StepFrame's normal tail.
        _instructionPointer=instruction.ByteOffset+4;
        var dispatched=TryDispatchNativeHostCallback(out error);
        nextInstructionPointer=_instructionPointer;
        return dispatched;
    }

    private bool TryRenderInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode switch
        {
            0x1F4 or 0x1F5 or 0x1F6 => 0,
            0x1F7 => 2,
            0x1F8 => 4,
            0x1F9 => 3,
            0x1FA => 1,
            0x1FB => 8,
            _ => -1
        };
        if (instruction.ArgumentCount != expected)
        {
            error = $"render opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if(instruction.Opcode==0x1F7)
        {
            EntryControlState.SetProgress(5);
            var count=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var first=Read(instruction.Argument(0),out error);if(error!=null)return false;
            RenderState.InvalidateLayers(first,count);SceneEntityState.InvalidateLayerScaleRange(first,count);return true;
        }
        var values = new int[expected];
        for (var index = 0; index < expected; index++)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }

        switch (instruction.Opcode)
        {
            case 0x1F4: RenderState.BeginAtomicUpdate(); break;
            case 0x1F5: RenderState.EndAtomicUpdate(); break;
            case 0x1F6: RenderState.ResetBatch(); break;
            case 0x1F7:
                RenderState.InvalidateLayers(values[0], values[1]);
                SceneEntityState.InvalidateLayerScaleRange(values[0], values[1]);
                break;
            case 0x1F8:
                FieldRenderState.ForgetTexture(values[0]);
                RenderState.CreateTexture(values[0], values[1], values[2], values[3]);
                break;
            case 0x1F9:
                FieldRenderState.ForgetTexture(values[1]);
                var dimensions = TextureDimensionsResolver?.Invoke(values[0]);
                RenderState.LoadTexture(values[0], values[1], values[2],
                    dimensions?.Width ?? 0, dimensions?.Height ?? 0);
                break;
            case 0x1FA:
                FieldRenderState.ForgetTexture(values[0]);
                RenderState.ReleaseTexture(values[0]);
                break;
            case 0x1FB:
                RenderState.Draw(values[0], values[1], values[2], values[3], values[4], values[5],
                    values[6], values[7]);
                break;
        }
        return true;
    }

    private bool TryTextureMetricsInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"texture metrics expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var id = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        RenderState.QueryTextureMetrics(id, out var width, out var height);
        if (!TryWrite(instruction.Argument(1), width, ref error) ||
            !TryWrite(instruction.Argument(2), height, ref error))
            return false;
        EntryControlState.SetProgress(7);
        return true;
    }

    private bool TryMovieRuntimeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        // Preserve old honest frontier until a reviewed host backend is attached.
        if (MovieRuntime == null) return false;
        var count = instruction.Opcode == 0x236 ? 4 : 2;
        if (instruction.ArgumentCount != count)
        { error = $"movie opcode 0x{instruction.Opcode:X} expects {count} arguments"; return false; }
        EntryControlState.SetProgress(count * 2 + 1);
        var surface = Read(instruction.Argument(1), out error);
        if (error != null) return false;
        if (instruction.Opcode != 0x236)
        {
            if (!RenderState.MovieState.TryGet(surface, out _))
                return TryWrite(instruction.Argument(0), -1, ref error);
            var seconds = instruction.Opcode == 0x23E
                ? MovieRuntime.QueryCurrentSeconds(surface) : MovieRuntime.QueryStopSeconds(surface);
            return TryWrite(instruction.Argument(0), Sys4MovieQueryConversion.StoredDoubleMilliseconds(seconds), ref error);
        }
        RenderState.MovieState.EnsureOwner(surface); // Allocation precedes destination/resource evaluation.
        if (!RenderState.TryGetTexture(surface, out _) &&
            !(MovieRuntime is ISys4NativeDirectMovieRuntime prepared && // raw prepared runtime or its recording journal (same canonical-destination rule)
                prepared.OwnsCanonicalDestination(this,_nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces,surface)))
        { error = "Movie destination surface is absent."; return false; }
        var resource = Read(instruction.Argument(0), out error);
        if (error != null) return false;
        MovieRuntime.Load(resource, surface);
        MarkNativeResourceOpen952(resource);
        var flags = Read(instruction.Argument(2), out error);
        if (error != null) return false;
        MovieRuntime.Configure(surface, flags, AudioState);
        var delay = Read(instruction.Argument(3), out error);
        if (error != null) return false;
        MovieRuntime.Schedule(surface, flags, delay);
        return true;
    }

    private bool TryCombatMediaInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode is 0x2C0 or 0x2BF ? 3 : 2;
        if (instruction.ArgumentCount != expected)
        {
            error = $"combat media opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(expected * 2 + 1);
        if (instruction.Opcode == 0x23A)
        {
            EntryControlState.SetProgress(5); //0042B380.
            var surface = Read(instruction.Argument(1), out error);
            if(error!=null)return false;
            if(_nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces is {} nativeSources)
            {
                if(!nativeSources.TryReadTextSource(surface,out var source)){error="Native source movie-status index outside prepared table.";return false;}
                if(source==null)return TryWrite(instruction.Argument(0),0,ref error);
                if(!source.TryReadMovieStatus(out var status)){error="Native source movie status42C is not captured.";return false;}
                return TryWrite(instruction.Argument(0),status!=0?1:0,ref error);
            }
            return TryWrite(instruction.Argument(0), RenderState.QuerySurfaceMovieStatus(surface), ref error);
        }
        if (instruction.Opcode == 0x246)
        {
            var surface = Read(instruction.Argument(0), out error);
            if (error != null) return false;
            // Null native movie slot skips operand 2 evaluation altogether.
            if (!RenderState.MovieState.TryGet(surface, out _)) return true;
            var percent = Read(instruction.Argument(1), out error);
            if (error != null) return false;
            if (RenderState.MovieState.SetPlaybackRate(surface, percent)) return true;
            error = "Movie playback interface is unavailable.";
            return false;
        }
        var delay = Read(instruction.Argument(2), out error);
        if (error != null) return false;
        var loopMode = Read(instruction.Argument(1), out error);
        if (error != null) return false;
        var resource = Read(instruction.Argument(0), out error);
        if (error != null) return false;
        if (instruction.Opcode == 0x2BF)
            return AudioState.DelayedChannels.Schedule(resource, loopMode, delay, out error);
        DelayedVoiceState.Schedule(resource, loopMode, delay, AudioState.SuppressVoicePresentationRequests);
        return true;
    }

    private bool TryCopyLayer(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"copy-layer expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var destination = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var source = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        // Native logs a missing source and returns without turning it into script failure.
        RenderState.CopyLayer(source, destination);
        return true;
    }

    private bool TryBeginTextBlock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"begin-text-block expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        var mode = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        TextState.BeginBlock(mode);
        return true;
    }

    private bool TryMessageWaitInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"wait-for-input expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        EntryControlState.SetProgress(3);
        TextState.WaitForMessageInput(value, InputState.TriggeredActionMask, TransitionState,
            VoiceTextPlaybackState, InteractiveMessageWaits);
        if (InteractiveMessageWaits && TextState.MessageAcknowledgementPending)
            _pendingMessageWaitByteOffset = instruction.ByteOffset;
        return true;
    }

    private bool TryTransitionInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x28)
        {
            if (instruction.ArgumentCount != 4)
            {
                error = $"striped transition expects 4 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(9);
            var direction = Read(instruction.Argument(3), out error);
            if (error != null)
                return false;
            if (direction is < 0 or > 4)
            {
                error = $"striped transition direction must be 0..4, got {direction}";
                return false;
            }
            var stripSize = Read(instruction.Argument(2), out error);
            if (error != null)
                return false;
            var stripedSourceId = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            if (stripSize < 1 || (TransitionState.NativeControlFlags & 0x08000000u) != 0)
            {
                TransitionState.BeginStripedImmediate(stripedSourceId, stripSize, direction);
                return true;
            }
            if (!TransitionState.TryBeginStripedAnimated(stripedSourceId, stripSize, direction))
                return true;
            var stripedDuration = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            TransitionState.SetStripedDuration(stripedDuration);
            return true;
        }
        var expected = instruction.Opcode == 0x25 ? 3 : 2;
        if (instruction.ArgumentCount != expected)
        {
            error = $"transition opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var sourceId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var destinationId = instruction.Opcode == 0x25
            ? Read(instruction.Argument(1), out error)
            : -1;
        if (error != null)
            return false;
        var durationIndex = instruction.Opcode == 0x25 ? 2 : 1;
        var duration = Read(instruction.Argument(durationIndex), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x25)
            RenderState.CommitRenderTargetToBackbuffer(destinationId);
        TransitionState.Begin(instruction.Opcode, sourceId, destinationId, duration);
        return true;
    }

    private bool TryTransitionControlInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x21C ? 0 : 1;
        if (instruction.ArgumentCount != expected)
        {
            error = $"transition-control opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (instruction.Opcode == 0x21C)
        {
            if(_nativeGraphicsWaitHost!=null)EntryControlState.SetProgress(1);
            TransitionState.SignalNative21C();
            return true;
        }
        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x238)
            TransitionState.SetNative238(value);
        else
            TransitionState.SetNative24E(value);
        return true;
    }

    private bool TryAudioInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0xC0)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"query-current-bgm expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(3);
            return TryWrite(instruction.Argument(0), AudioState.BgmSoundId, ref error);
        }
        if (instruction.Opcode is 0xC5 or 0xC7)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"audio query opcode 0x{instruction.Opcode:X} expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(5);
            var bank = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            int value;
            var accepted = instruction.Opcode == 0xC5
                ? AudioState.TryGetNativeVolumeBank(bank, out value)
                : AudioState.TryGetNativeEnableBank(bank, out value);
            if (!accepted)
            {
                error = $"audio query opcode 0x{instruction.Opcode:X} rejected bank {bank}";
                return false;
            }
            return TryWrite(instruction.Argument(1), value, ref error);
        }
        if (instruction.Opcode == 0xC6)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"set-sound-volume-bank expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(5);
            var bank = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var value = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            if (!AudioState.TrySetNativeVolumeBank(bank, value))
            {
                error = $"sound volume bank must be 0..4, got {bank}";
                return false;
            }
            return true;
        }
        if (instruction.Opcode == 0xC2)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"fade-bgm-volume expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(5);
            var rawDuration = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            var targetVolume = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var effectsSuppressed = (TransitionState.NativeControlFlags & 0x08000000u) != 0;
            if (!effectsSuppressed)
                TransitionState.SetNativeControlFlag(0x200);
            AudioState.StartBgmFade(targetVolume, rawDuration, effectsSuppressed);
            return true;
        }
        if (instruction.Opcode == 0xB8)
        {
            if (instruction.ArgumentCount != 0)
            {
                error = $"reset-bgm expects 0 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(1);
            AudioState.ResetBgm(TransitionState.ClearNativeControlFlag(0x200));
            return true;
        }
        if (instruction.Opcode is 0xB7 or 0xB9 or 0xBF)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"{instruction.Label} expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            var canonicalAudio=nativeInitialRootRunKnown&&AudioState.NativeBgm!=null;
            //Native publishes progress/completes prior fade before operand read.
            //Keep historical noncanonical checkpoint semantics separate.
            if(canonicalAudio)
            {
                EntryControlState.SetProgress(3);
                if(TransitionState.ClearNativeControlFlag(0x200))AudioState.AdvanceBgmFade(100);
            }
            var soundId = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            if(!canonicalAudio)
            {
                EntryControlState.SetProgress(3);
                if(TransitionState.ClearNativeControlFlag(0x200))AudioState.AdvanceBgmFade(100);
            }
            if(canonicalAudio&&instruction.Opcode==0xB7)AudioState.PlayNativeBgmLoop724(soundId);
            else if(canonicalAudio&&instruction.Opcode==0xB9)AudioState.PlayNativeBgmOnce(soundId);
            else AudioState.PlayBgm(soundId, instruction.Opcode is 0xB7 or 0xBF ? 1 : 0);
            if (instruction.Opcode == 0xBF)
                AudioState.ApplyVoiceFadeVolumePolicy(VoiceTextPlaybackState.NativeField72094);
            return true;
        }
        var expected = instruction.Opcode == 0xB4 ? 2 : 1;
        if (instruction.ArgumentCount != expected)
        {
            error = $"audio opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(instruction.Opcode == 0xB4 ? 5 : 3);
        var first = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0xB4)
        {
            var channel = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            if (!AudioState.Play(first, channel))
            {
                error = $"sound channel must be 0..12, got {channel}";
                return false;
            }
        }
        else if (instruction.Opcode is 0xB5 or 0xBA)
            AudioState.Restart(first, instruction.Opcode == 0xBA ? 1 : 0);
        else
            AudioState.Stop(first);
        return true;
    }

    private bool TryVoiceTextPlaybackInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x1CF)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"set-voice-activity-source expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(3);
            var value = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            VoiceTextPlaybackState.SetNativeField72098(value);
            return true;
        }
        if (instruction.ArgumentCount != 0)
        {
            error = $"voice/text playback opcode 0x{instruction.Opcode:X} expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(1);
        if (instruction.Opcode == 0x1BC)
            VoiceTextPlaybackState.Reset(AudioState);
        else if (instruction.Opcode == 0x1D5)
            VoiceTextPlaybackState.MuteNextVoice1D5();
        else
            VoiceTextPlaybackState.ApplyActivityGate();
        return true;
    }

    private bool TrySoundChannelPlayingInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x1C4)
        {
            // 00429530: 1 while the voice channel plays, 0 otherwise or without Sound; silent and looped voices count.
            if (instruction.ArgumentCount != 1) { error = $"query-voice-playing expects 1 argument, got {instruction.ArgumentCount}"; return false; }
            EntryControlState.SetProgress(3);
            if (!VoiceTextPlaybackState.HasSoundReceiver786) return TryWrite(instruction.Argument(0), 0, ref error);
            if (TimerState.NativeClockEnabled && !AudioState.NativeSoundPlayingRecorded)
            { error = "Native sound query requires the shared recorded Sound channel owner."; return false; }
            return TryWrite(instruction.Argument(0), AudioState.QueryChannelPlaying(12) ? 1 : 0, ref error);
        }
        if (instruction.ArgumentCount != 2)
        {
            error = $"query-sound-channel-playing expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var channel = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if(TimerState.NativeClockEnabled&&!AudioState.NativeSoundPlayingRecorded)
        {error="Native sound query requires the shared recorded Sound channel owner.";return false;}
        return TryWrite(instruction.Argument(0), AudioState.QueryChannelPlaying(channel) ? 1 : 0, ref error);
    }

    private bool TryHostMetadataLookup(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 4)
        {
            error = $"host-metadata-lookup expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(9);
        var category = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        var patternOrKey = ReadString(script, instruction.Argument(2), out error);
        if (error != null)
            return false;
        var input = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        if (HostMetadataLookup == null)
        {
            error = "host metadata callback is unavailable";
            return false;
        }
        var result = HostMetadataLookup(category, patternOrKey, input);
        return TryWrite(instruction.Argument(0), result, ref error);
    }

    private bool TryVoicePlaybackInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"play-voice expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        var voiceId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var textSkipActive = (TransitionState.NativeControlFlags & 0x08000000) != 0;
        int loopMode = instruction.Opcode == 0x1BD ? 1 : 0;
        VoiceTextPlaybackState.BeginVoice(voiceId, textSkipActive, AudioState, TransitionState, loopMode);
        if (TbState == 0)
        {
            if(nativeAdvLayouts!=null)
            {
                var recordedVoice=Read(instruction.Argument(0),out error);if(error!=null)return false;
                nativeAdvLayouts.AddHistoryMetadata(0,0x40000000u,recordedVoice,loopMode);
            }
            else DisplaySlotState.EnqueueVoice(0, voiceId, loopMode);
        }
        return true;
    }

    private bool TryDisplaySlotInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"set-display-slot expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(5);
        if (TbState != 0)
        {
            DisplaySlotState.RecordGatedSkip();
            return true;
        }

        // Native handler evaluates payload/value first, then slot.
        var value = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var slot = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        DisplaySlotState.Enqueue(slot, value);
        return true;
    }

    private bool TryInputInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode is 0x108 or 0x10D ? 1 : 2;
        if (instruction.ArgumentCount != expected)
        {
            error = $"input opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // 00429A70 writes progress3 (0x108); 00429AC0/0041F570 write progress5 (0x109/0x10A) before input access.
        if (instruction.Opcode == 0x108)
        {
            EntryControlState.SetProgress(3);
            return TryWrite(instruction.Argument(0), InputState.ReadButtonMask(), ref error);
        }
        if (instruction.Opcode == 0x10D)
        {
            EntryControlState.SetProgress(3);
            return TryWrite(instruction.Argument(0), InputState.ConsumeWheelDelta(), ref error);
        }

        if (instruction.Opcode == 0x109)
        {
            EntryControlState.SetProgress(5);
            InputState.ReadPosition(out var x, out var y);
            if (!TryWrite(instruction.Argument(0), x, ref error))
                return false;
            return TryWrite(instruction.Argument(1), y, ref error);
        }

        EntryControlState.SetProgress(5);
        var setX = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var setY = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        InputState.SetPosition(setX, setY);
        return true;
    }

    private bool TryInputCallbackInstruction(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        var expected = instruction.Opcode == 0xFB ? 2 : instruction.Opcode==0xFE?1:0;
        if (instruction.ArgumentCount != expected)
        {
            error = $"input callback opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if(instruction.Opcode==0xFE)
        {
            EntryControlState.SetProgress(3);
            var count=Read(instruction.Argument(0),out error);
            if(error!=null)return false;
            if(!InputState.TrySetNativeActionCount(count))
            {error="Native input action count must be 0..31 (10005).";return false;}
            return true;
        }
        if(_nativeInputHost!=null)
            return TryRecordedInputCallbackInstruction(instruction,out nextInstructionPointer,out error);

        if (instruction.Opcode == 0xFB)
        {
            var actionIndex = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var targetWordOffset = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            if (!InputState.RegisterCallback(actionIndex, targetWordOffset))
            {
                error = $"input callback index must be 0..31, got {actionIndex}";
                return false;
            }
            if(_nativeInputCallbacks!=null&&!_nativeInputShadowInvalid)
                _nativeInputCallbacks.Register(_nativeInputSlot,actionIndex,targetWordOffset);
            return true;
        }

        if (instruction.Opcode == 0xFF)
        {
            InputState.BeginDispatch();
            return true;
        }

        if (instruction.Opcode == 0x101)
        {
            InputState.FlushTriggeredInput();
            return true;
        }

        if (!InputState.TryTakeNextCallback(out var target))
            return true;
        if (_returnStack.Count >= 256)
        {
            error = "subroutine return stack exceeds native 256-entry capacity";
            return false;
        }
        _returnStack.Push(instruction.ByteOffset + 4);
        nextInstructionPointer = unchecked(Sys4Header.Size + target * 4);
        SubroutineCallCount++;
        if (_returnStack.Count > MaxCallDepth)
            MaxCallDepth = _returnStack.Count;
        return true;
    }

    private bool TryRecordedInputCallbackInstruction(Sys4Instruction instruction,out int? next,out string? error)
    {
        next=null;error=null;
        var bank=_nativeInputCallbacks!;
        if(instruction.Opcode==0xFB)
        {
            EntryControlState.SetProgress(5);
            var action=Read(instruction.Argument(0),out error);
            if(error!=null)return false;
            if((uint)action>=32){error="Native input callback index must be 0..31 (10005).";return false;}
            var target=Read(instruction.Argument(1),out error);
            if(error!=null)return false;
            bank.Register(_nativeInputSlot,action,target);return true;
        }
        EntryControlState.SetProgress(1);
        if(instruction.Opcode==0xFF)
        {
            bank.ClearPendingMask();
            var held=_nativeInputHost!.ReadHeldActionMask();
            bank.Begin(_nativeInputSlot,InputState.NativeActionCount,held);
            return true;
        }
        if(instruction.Opcode==0x101)
        {
            _nativeInputHost!.ConsumeEdges();TransitionState.ClearNativeControlFlag(0x08000000);
            bank.FinishFlush();
            return true;
        }
        if(!bank.Select(_nativeInputSlot,InputState.NativeActionCount,out _,out var selected,out var resumeDispatch))
            return true;
        if(_returnStack.Count>=256)
        {error="subroutine return stack exceeds native 256-entry capacity";return false;}
        _returnStack.Push(instruction.ByteOffset+(resumeDispatch?0:4));
        if(selected==-1){_returnStack.Pop();return true;}
        next=unchecked(Sys4Header.Size+selected*4);
        EntryControlState.SetProgress(0);SubroutineCallCount++;
        MaxCallDepth=Math.Max(MaxCallDepth,_returnStack.Count);return true;
    }

    private bool TryTimerInstruction(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        var expected = instruction.Opcode switch
        {
            0xC8 => 1,
            0xCC => 2,
            _ => 0
        };
        if (instruction.ArgumentCount != expected)
        {
            error = $"timer opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0xC8)
        {
            if(TimerState.NativeClockEnabled)
            {
                EntryControlState.SetProgress(3);
                if(TimerState.WaitsSuppressed||(NativeHostFlagsA5198&0x08000000u)!=0)
                {TimerState.RecordSuppressedSleep();return true;}
            }
            var duration = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            if(TimerState.NativeClockEnabled&&duration<0)
            {error="Native DWORD sleep cancellation is not implemented.";return false;}
            TimerState.RequestSleep(duration);
            return true;
        }

        if(TimerState.NativeClockEnabled)
        {
            if(instruction.Opcode==0xCC)
            {
                EntryControlState.SetProgress(5);
                var target=Read(instruction.Argument(1),out error);
                if(error!=null)return false;
                TimerState.SetNativeCallbackTarget(target);
                // VFS logical script names are the normalized resource identity
                // for roots and numeric external contexts in this bounded host.
                _nativeTimerCallbackOwner=_activeScriptName;
                var duration=Read(instruction.Argument(0),out error);
                if(error!=null)return false;
                TimerState.RegisterCallback(duration,target);
                return true;
            }
            EntryControlState.SetProgress(1);
            if(!TimerState.TryDispatchNativeCallback((NativeHostFlagsA5198&0x08000000u)!=0,out var targetOffset))return true;
            if(_returnStack.Count>=256)
            {error="subroutine return stack exceeds native 256-entry capacity";return false;}
            _returnStack.Push(instruction.ByteOffset+4);
            if(!string.Equals(_nativeTimerCallbackOwner,_activeScriptName,StringComparison.OrdinalIgnoreCase))
            {error="Native timer callback script owner differs (10007).";return false;}
            nextInstructionPointer=unchecked(Sys4Header.Size+targetOffset*4);
            EntryControlState.SetProgress(0);
            SubroutineCallCount++;
            MaxCallDepth=Math.Max(MaxCallDepth,_returnStack.Count);
            return true;
        }

        if (instruction.Opcode == 0xCC)
        {
            var duration = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var target = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            TimerState.RegisterCallback(duration, target);
            return true;
        }

        // 0xCD consumes the one target selected by AGE's manager. A physical input
        // event replaces the periodic timer target before the opcode runs: SELFONT's
        // retained redraw timer otherwise starves its registered Escape callback.
        // When no input target is pending, the due timer remains the selected target.
        if (!InputState.TryTakeManagerCallback(out var callbackTarget) &&
            !TimerState.TryDispatchCallback(out callbackTarget))
            return true;
        if (_returnStack.Count >= 256)
        {
            error = "subroutine return stack exceeds native 256-entry capacity";
            return false;
        }
        _returnStack.Push(instruction.ByteOffset + 4);
        nextInstructionPointer = unchecked(Sys4Header.Size + callbackTarget * 4);
        SubroutineCallCount++;
        if (_returnStack.Count > MaxCallDepth)
            MaxCallDepth = _returnStack.Count;
        return true;
    }

    private bool TrySortIndicesByPairKey(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 4)
        {
            error = $"pair-key index sort expects 4 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(9);
        if (!TryResolveIntegerAddress(instruction.Argument(0), out var output, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(1), out var firstKeys, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(2), out var secondKeys, out error))
            return false;
        var count = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;

        // Native stores integers obfuscated in memory. Managed cells are already logical,
        // so preserve insertion-sort order while omitting rotate/XOR storage encoding.
        // Disjoint keys cannot change during output writes. Stable signed key/index
        // ordering has exactly the same final cells without quadratic dictionary shifts.
        if(count>1 && count<=65536 && SortRangesAreDisjoint(output,firstKeys,count) &&
            SortRangesAreDisjoint(output,secondKeys,count) &&
            !(output.IsGlobal && GlobalIntegerWriteProbeIndex is uint watched &&
              watched>=output.Index && (ulong)watched<(ulong)output.Index+(uint)count))
        {
            var indices=new int[count];var keys=new int[count];
            for(var index=0;index<count;index++)
            {
                indices[index]=index;
                keys[index]=unchecked(ReadIntegerAddress(firstKeys.Offset(index))+
                                      ReadIntegerAddress(secondKeys.Offset(index)));
            }
            Array.Sort(indices,(left,right)=>
            {
                var comparison=keys[left].CompareTo(keys[right]);
                return comparison!=0?comparison:left.CompareTo(right);
            });
            for(var index=0;index<count;index++)WriteIntegerAddress(output.Offset(index),indices[index]);
            PairKeyIndexSortCount++;
            return true;
        }
        WriteIntegerAddress(output, 0);
        for (var index = 1; index < count; index++)
        {
            var insertion = index - 1;
            var candidateKey = unchecked(ReadIntegerAddress(firstKeys.Offset(index)) +
                                         ReadIntegerAddress(secondKeys.Offset(index)));
            while (insertion >= 0)
            {
                var priorIndex = ReadIntegerAddress(output.Offset(insertion));
                var priorKey = unchecked(ReadIntegerAddress(firstKeys.Offset(priorIndex)) +
                                         ReadIntegerAddress(secondKeys.Offset(priorIndex)));
                if (priorKey <= candidateKey)
                    break;
                WriteIntegerAddress(output.Offset(insertion + 1), priorIndex);
                insertion--;
            }
            WriteIntegerAddress(output.Offset(insertion + 1), index);
        }
        PairKeyIndexSortCount++;
        return true;
    }

    private static bool SortRangesAreDisjoint(Sys4IntegerAddress output,Sys4IntegerAddress keys,int count)
    {
        var outputEnd=(ulong)output.Index+(uint)count;
        var keysEnd=(ulong)keys.Index+(uint)count;
        if(outputEnd>0x100000000UL||keysEnd>0x100000000UL)return false;
        return output.IsGlobal!=keys.IsGlobal||outputEnd<=keys.Index||keysEnd<=output.Index;
    }

    // 663: read-only listing owner for 0x1A0; absent means the opcode stays unavailable (fails closed).
    internal ISys4NativeSaveListing? NativeSaveListing { get; private set; }
    internal void AttachNativeSaveListing(ISys4NativeSaveListing owner)
    {
        if (owner == null || NativeSaveListing != null)
            throw new InvalidOperationException("Native save listing requires a fresh explicit owner.");
        NativeSaveListing = owner;
    }

    // 0x1A0 handler 00428900: progress 0x13, root (0040B680), slot operand 2, read-only open. Missing file:
    // status operand 1 = 1, the seven field outputs (3..9) are not written.
    private bool TrySaveSlotListingInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 9)
        {
            error = $"save slot listing expects 9 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (NativeSaveListing == null)
        {
            error = "save slot listing has no read-only owner attached";
            return false;
        }
        EntryControlState.SetProgress(0x13);
        var slot = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if(NativeSaveListing is ISys4NativeSaveMetadataListing734 metadata)
        {
            var row=metadata.ReadSlotMetadata(slot);
            // Native success publishes outputs3..9 BEFORE status1. Keep this
            // order for aliased destinations; failure leaves all seven untouched.
            if(row.Status==0)
                for(int n=0;n<7;n++)
                    if(!TryWrite(instruction.Argument(n+2),row.Field(n),ref error))return false;
            return TryWrite(instruction.Argument(0),row.Status,ref error);
        }
        var status = NativeSaveListing.ReadSlotStatus(slot);
        return TryWrite(instruction.Argument(0), status, ref error);
    }

    internal Sys4NativeSaveThumbnail735? NativeSaveThumbnail735 {get;private set;}
    internal void AttachNativeSaveThumbnail735(Sys4NativeSaveThumbnail735 owner)
    {
        if(owner==null||NativeSaveThumbnail735!=null)throw new InvalidOperationException("Thumbnail requires fresh explicit development owner.");
        NativeSaveThumbnail735=owner;
    }
    private bool TrySaveThumbnail735(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=3||NativeSaveThumbnail735==null){error="thumbnail requires3operands and explicit guarded development owner";return false;}
        EntryControlState.SetProgress(7); //428FD4
        int slot=Read(instruction.Argument(1),out error);if(error!=null)return false;
        using var file=NativeSaveThumbnail735.Open(slot);
        if(file==null)return TryWrite(instruction.Argument(0),1,ref error);
        int destination=Read(instruction.Argument(2),out error);if(error!=null)return false;
        return TryWrite(instruction.Argument(0),NativeSaveThumbnail735.Load(file,destination),ref error);
    }
    private bool TryHitTestRectangles(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 8)
        {
            error = $"rectangle hit-test expects 8 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        var output = instruction.Argument(0);
        if (!TryResolveIntegerAddress(instruction.Argument(1), out var boundsBase, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(4), out var rectanglesBase, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(5), out var xOffsetsBase, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(6), out var yOffsetsBase, out error))
            return false;
        var x = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var y = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var count = Read(instruction.Argument(7), out error);
        if (error != null)
            return false;
        if (count < 0)
        {
            error = $"rectangle hit-test count cannot be negative: {count}";
            return false;
        }

        var start = Read(output, out error) + 1;
        if (error != null)
            return false;
        var leftInset = ReadIntegerAddress(boundsBase);
        var rightInset = ReadIntegerAddress(boundsBase.Offset(1));
        var bottomInset = ReadIntegerAddress(boundsBase.Offset(2));
        var topInset = ReadIntegerAddress(boundsBase.Offset(3));
        var result = -1;
        for (var index = Math.Max(0, start); index < count; index++)
        {
            var rectangle = rectanglesBase.Offset(index * 4);
            var localX = x - ReadIntegerAddress(xOffsetsBase.Offset(index));
            var localY = y - ReadIntegerAddress(yOffsetsBase.Offset(index));
            var left = ReadIntegerAddress(rectangle) - rightInset;
            var right = ReadIntegerAddress(rectangle.Offset(1)) - leftInset;
            var top = ReadIntegerAddress(rectangle.Offset(2)) - topInset;
            var bottom = ReadIntegerAddress(rectangle.Offset(3)) - bottomInset;
            if (localX >= left && localX <= right && localY >= top && localY <= bottom)
            {
                result = index;
                break;
            }
        }
        RectangleHitTestCount++;
        LastRectangleHitResult = result;
        LastRectangleHitX = x;
        LastRectangleHitY = y;
        LastRectangleHitEntryCount = count;
        return TryWrite(output, result, ref error);
    }

    private bool TryTextStyleInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"text style opcode 0x{instruction.Opcode:X} expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x75)
            TextState.SetFontSize(value);
        else
            TextState.SetColor(instruction.Opcode == 0x77, value);
        return true;
    }

    private bool TryTextRuntimeInstruction(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode switch
        {
            0x1A4 => 2,
            0x1A6 => 2,
            _ => 1
        };
        if (instruction.ArgumentCount != expected)
        {
            error = $"text runtime opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0x1A7)
        {
            TextState.RecordComment();
            return true;
        }
        if (instruction.Opcode == 0x1A4)
        {
            var first = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var second = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            TextState.SetLayoutPair(first, second);
            return true;
        }

        var stringArgument = instruction.Opcode == 0x1A5
            ? instruction.Argument(0)
            : instruction.Argument(1);
        var value = instruction.Opcode == 0x1A5
            ? ReadOperandText(script, stringArgument, out error)
            : ReadString(script, stringArgument, out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x1A5)
        {
            TextState.SetFontFace(value);
            return true;
        }

        TextState.RecordHalfLength();
        var byteLength = Sys4TextEncoding.ShiftJis.GetByteCount(value);
        return TryWrite(instruction.Argument(0), byteLength >> 1, ref error);
    }

    private bool TryStringByteLengthInstruction(Sys4Script script, Sys4Instruction instruction,
        out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"string-byte-length expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(5);
        var value = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        var byteLength = Sys4TextEncoding.ShiftJis.GetByteCount(value);
        if (!TryWrite(instruction.Argument(0), byteLength, ref error))
            return false;
        LastStringByteLength = byteLength;
        StringByteLengthCount++;
        return true;
    }

    private bool TryFontIndexQuery(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x2DC)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"font-count expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            FontCatalogReadCount++;
            var count = FontCatalog.Count == 0 ? -1 : FontCatalog.Count;
            return TryWrite(instruction.Argument(0), count, ref error);
        }
        if (instruction.Opcode == 0x2DD)
        {
            if (instruction.ArgumentCount != 2)
            {
                error = $"font-name expects 2 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            var catalogIndex = Read(instruction.Argument(1), out error);
            if (error != null || !TryResolveStringAddress(instruction.Argument(0), out var destination, out error))
                return false;
            WriteStringAddress(destination, catalogIndex >= 0 && catalogIndex < FontCatalog.Count
                ? FontCatalog[catalogIndex]
                : "");
            FontCatalogReadCount++;
            return true;
        }
        if (instruction.ArgumentCount != 2)
        {
            error = $"query-font-index expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var name = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        var index = FontIndexResolver?.Invoke(name) ?? FindFontIndex(name);
        if (!TryWrite(instruction.Argument(0), index, ref error))
            return false;
        FontIndexQueryCount++;
        return true;
    }

    private int FindFontIndex(string name)
    {
        for (var index = 0; index < FontCatalog.Count; index++)
            if (string.Equals(FontCatalog[index], name, StringComparison.OrdinalIgnoreCase))
                return index;
        return -1;
    }

    private bool TryTextDrawInstruction(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x204 ? 4 : 6;
        if (instruction.ArgumentCount != expected)
        {
            error = $"text draw opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(instruction.Opcode == 0x204 ? 9 : 13);
        var layerId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var x = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var y = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x204)
        {
            var value = ReadString(script, instruction.Argument(3), out error);
            if (error != null)
                return false;
            RenderState.RecordTextDraw(TextState.DrawText(layerId, x, y, value));
            return true;
        }

        var numericValue = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var width = Read(instruction.Argument(4), out error);
        if (error != null)
            return false;
        var flags = Read(instruction.Argument(5), out error);
        if (error != null)
            return false;
        if (width <= 0 || width > 31)
        {
            error = $"numeric text width outside native 31-byte buffer: {width}";
            return false;
        }
        var text = FormatNativeDecimal(numericValue, width, flags);
        RenderState.RecordTextDraw(TextState.DrawNumericText(layerId, x, y, text, numericValue, width, flags));
        return true;
    }

    private static string FormatNativeDecimal(int value, int width, int flags)
    {
        var negative = value < 0;
        var magnitude = negative ? -(long)value : value;
        var digits = magnitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var showSign = negative || (value > 0 && (flags & 0x8) != 0) ||
                       (value == 0 && (flags & 0x30) != 0);
        var capacity = width - (showSign ? 1 : 0);
        if (capacity <= 0 || digits.Length > capacity)
            return showSign ? "#" : digits[^width..];
        if ((flags & 0x1) != 0)
            digits = digits.PadLeft(capacity, '0');
        if (!showSign)
            return digits;
        var sign = negative || (value == 0 && (flags & 0x20) != 0) ? '-' : '+';
        return sign + digits;
    }

    private bool TryTextPresentationInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"text presentation opcode 0x{instruction.Opcode:X} expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        switch (instruction.Opcode)
        {
            case 0x78: TextState.SetNativeField55C(value); break;
            case 0x8B: TextState.SetNativeField564(value); break;
            case 0x197: TextState.SetSecondaryFontSize(value); break;
            case 0x2BD: TextState.SetFontWeightEnabled(value); break;
        }
        return true;
    }

    private bool TryChannelFieldInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"set-channel-fields expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(7);
        var nativeFieldMinus0C = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var nativeFieldMinus10 = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var channel = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if(nativeAdvLayouts!=null)nativeAdvLayouts.SetCurrentPen(channel,nativeFieldMinus10,nativeFieldMinus0C);
        else DisplaySlotState.SetChannelFields(channel, nativeFieldMinus10, nativeFieldMinus0C);
        return true;
    }

    private bool TryMessageTextInstruction(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x6E ? 2 : 1;
        if (instruction.ArgumentCount != expected)
        {
            error = $"message text opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0x7F)
            return TryWrite(instruction.Argument(0), TextState.ReadMessageSpeed(), ref error);

        var modeOrSpeed = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (instruction.Opcode == 0x1B5)
        {
            TextState.SetMessageSpeed(modeOrSpeed);
            return true;
        }
        if (instruction.Opcode == 0x6F)
        {
            TextState.EndLine(modeOrSpeed);
            return true;
        }

        var value = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        TextState.EmitText(modeOrSpeed, value);
        return true;
    }

    private bool TryFuriganaInstruction(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"display-furigana expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(7);
        // Native 0x0041D3C0 resolves operand three first into a bounded temporary buffer.
        var reading = ReadString(script, instruction.Argument(2), out error);
        if (error != null)
            return false;
        var baseText = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        var mode = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        TextState.EmitFurigana(mode, baseText, reading);
        return true;
    }

    private string ReadString(Sys4Script script, Sys4Argument argument, out string? error)
    {
        error = null;
        switch (argument.Type)
        {
            case 0:
                return unchecked((int)argument.RawValue).ToString(System.Globalization.CultureInfo.InvariantCulture);
            case 2:
                if (script.TryGetDataString(argument.RawValue, out var literal))
                    return literal;
                error = $"missing inline string at word offset 0x{argument.RawValue:X}";
                return "";
            case 3:
                return (_globalIntegers.TryGetValue(argument.RawValue, out var globalInteger) ? globalInteger : 0)
                    .ToString(System.Globalization.CultureInfo.InvariantCulture);
            case 5:
                return _globalStrings.TryGetValue(argument.RawValue, out var globalString) ? globalString : "";
            case 8:
                return ReadStringPointer(argument, _globalStringPointers, out error);
            case 9:
                return (_localIntegers.TryGetValue(argument.RawValue, out var localInteger) ? localInteger : 0)
                    .ToString(System.Globalization.CultureInfo.InvariantCulture);
            case 11:
                return _localStrings.TryGetValue(argument.RawValue, out var localString) ? localString : "";
            case 14:
                return ReadStringPointer(argument, _localStringPointers, out error);
            default:
                error = $"unsupported string read type 0x{argument.Type:X}";
                return "";
        }
    }

    // Generic native string operand reader 418FF0 (A2/A3/1A5) and the shared tag stages of the 425750
    // object resolver (192): integer tags 0/3/6/9/12 become signed decimal expanded by 4181F0 into
    // two-byte CP932 text (codex-response-eafc54ad/c5b6b631). Float tags 1/4/10 (407AB0 "%lf") and the
    // native error tags 7/13/>14 stay fail-closed; 425750's 8003/8005/8009/800B vector forms are unrecovered.
    private string ReadOperandText(Sys4Script script, Sys4Argument argument, out string? error)
    {
        error = null;
        switch (argument.Type)
        {
            case 0: case 3: case 6: case 9: case 12:
                var value = argument.Type switch
                {
                    0 => unchecked((int)argument.RawValue),
                    3 => _globalIntegers.ValueOrZero(argument.RawValue),
                    9 => _localIntegers.ValueOrZero(argument.RawValue),
                    6 => ReadIntegerPointer(argument, _globalIntegerPointers, out error),
                    _ => ReadIntegerPointer(argument, _localIntegerPointers, out error)
                };
                if (error != null) return "";
                OperandIntegerTextCount++;
                return Sys4NativeOperandText.IntegerText(value);
            case 2: case 5: case 8: case 11: case 14:
                return ReadString(script, argument, out error);
            default:
                error = $"unsupported native operand text type 0x{argument.Type:X}";
                return "";
        }
    }

    public int OperandIntegerTextCount { get; private set; }

    private string ReadStringPointer(Sys4Argument argument,
        IReadOnlyDictionary<uint, Sys4StringAddress> pointers, out string? error)
    {
        if (!pointers.TryGetValue(argument.RawValue, out var address))
        {
            error = $"unbound string pointer type 0x{argument.Type:X} index 0x{argument.RawValue:X}";
            return "";
        }
        error = null;
        var storage = address.IsGlobal ? _globalStrings : _localStrings;
        return storage.TryGetValue(address.Index, out var value) ? value : "";
    }

    private bool TryAssignString(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"set-string expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native 0042C950 writes progress 5 to VM+0x58014+0x78*frame before resolving operand 2 (C-019, codex-response-632baa08/0c3db451).
        EntryControlState.SetProgress(5);
        var value = ReadOperandText(script, instruction.Argument(1), out error);
        if (error != null || !TryResolveStringAddress(instruction.Argument(0), out var destination, out error))
            return false;
        WriteStringAddress(destination, value);
        StringAssignmentCount++;
        return true;
    }

    // Native 0x193 (handler 0042CA00, Codex exhaustive export opcode-193.txt): progress 7 at VM+0x58014+0x78*frame, then the shared
    // string-operand resolver 00425750 for operand 3 and THEN operand 2, 00425D90(&tmp, operand2, operand3), and the same operand-1
    // writer 0042C600 that 0x192 uses. 00425D90 is not exported; operand2 + operand3 (byte concatenation) is inferred from its call
    // shape and confirmed by the authentic FIELD 0x78EF site (name + " captured!"). Operand kinds outside the proven 425750 routes
    // fail closed exactly as for 0x192. See Doc/NativeOpcodeEvidence.md "String concatenation (0x193)".
    private bool TryConcatStrings(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"concat expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(7);
        var right = ReadOperandText(script, instruction.Argument(2), out error);
        if (error != null)
            return false;
        var left = ReadOperandText(script, instruction.Argument(1), out error);
        if (error != null || !TryResolveStringAddress(instruction.Argument(0), out var destination, out error))
            return false;
        WriteStringAddress(destination, left + right);
        StringConcatenationCount++;
        return true;
    }

    public int StringConcatenationCount { get; private set; }

    // Native 0x1C8 (handler 0042CB10): progress 5, integer operand 2 through 004198D0, sprintf_s 00407AB0 into 256 bytes with the
    // format at 00577240 ("%d"), then the operand-1 string writer 0042C600 of 0x192. The digits stay half-width: the width expansion
    // 004181F0 belongs to the integer operands of 0x193/0x204 only.
    private bool TryFormatInteger1C8(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"integer-to-string opcode 0x1C8 expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var value = Read(instruction.Argument(1), out error);
        if (error != null || !TryResolveStringAddress(instruction.Argument(0), out var destination, out error))
            return false;
        WriteStringAddress(destination, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return true;
    }

    private bool TryCompareStrings(Sys4Script script, Sys4Instruction instruction,
        out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"string comparison opcode 0x{instruction.Opcode:X} expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(7);
        // Native resolves operand three before operand two, compares ordinal bytes, then writes
        // equality (0x194) or inequality (0x195) through operand one.
        var right = ReadString(script, instruction.Argument(2), out error);
        if (error != null)
            return false;
        var left = ReadString(script, instruction.Argument(1), out error);
        if (error != null)
            return false;
        var equal = string.Equals(left, right, StringComparison.Ordinal);
        var result = instruction.Opcode == 0x194 ? equal : !equal;
        return TryWrite(instruction.Argument(0), result ? 1 : 0, ref error);
    }

    private bool TryMessageControlLifecycle(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"message-control lifecycle opcode 0x{instruction.Opcode:X} expects no arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (instruction.Opcode == 0x19B)
        {
            ApplyNativeMessageControlReset721();
            return true;
        }

        EntryControlState.SetProgress(1);
        // Native 0x19C closes the paired message-control scope. Exported handler
        // 0x00416D20 proves these fields and control-flag branches.
        TextState.NativeField5938C = 1;
        TextState.NativeField71F28 = 0;
        if (TextState.NativeField59388 != 0)
            TextState.NativeField13DC = 1;
        if (TextState.NativeField59388 != 0 || TextState.NativeField7207C != 0)
        {
            TransitionState.SetNativeControlFlag(0x08000000u);
            TextState.NativeField71F20 = 1;
            TransitionState.ClearNativeControlFlag(0x20000000u);
        }
        else if (TextState.NativeField73D14 == 0)
        {
            TextState.NativeField13DC = 0;
            TransitionState.ClearNativeControlFlag(0x08000000u);
        }
        return true;
    }

    private bool TryTestResourceExists(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"resource-existence test expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // FUN_004198D0 resolves operand two to its integer value before
        // FUN_00416170 receives it. Thus literals, globals, locals and pointers all
        // carry a resource ID; they are not backing cells to inspect.
        var resourceId = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var exists = ResourceExistsResolver?.Invoke(resourceId) ?? false;
        ResourceExistenceTestCount++;
        return TryWrite(instruction.Argument(0), exists ? 1 : 0, ref error);
    }

    private bool TryResetBranchSelection(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"branch-selection reset expects no arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(1);
        TextState.ResetTimedBranches();
        ResetTimedBranchScheduler();
        return true;
    }

    private bool TryBuildBranchChoices(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0xD4 ? 4 : 6;
        if (instruction.ArgumentCount != expected)
        {
            error = $"branch-choice opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(instruction.Opcode == 0xD4 ? 9 : 13);
        if (instruction.Opcode == 0xD4)
        {
            var count = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            for (var choiceIndex = 0; choiceIndex < count; choiceIndex++)
            {
                var x = Read(instruction.Argument(0), out error);
                if (error != null)
                    return false;
                if (TextState.TimedBranches.Count > 0)
                    x = unchecked(x + TextState.TimedBranches[^1].Timestamp);
                var third = Read(instruction.Argument(2), out error);
                if (error != null)
                    return false;
                var fourth = Read(instruction.Argument(3), out error);
                if (error != null)
                    return false;
                TextState.AddTimedBranch(x, 100, third, fourth);
                count = Read(instruction.Argument(1), out error);
                if (error != null)
                    return false;
            }
            return true;
        }

        var start = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var count6 = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        for (var choiceIndex = 0; choiceIndex < count6; choiceIndex++)
        {
            var step = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            var x = start < 0
                ? unchecked(step + (TextState.TimedBranches.Count > 0 ? TextState.TimedBranches[^1].Timestamp : 0))
                : unchecked(start + step * choiceIndex);
            var y = Read(instruction.Argument(3), out error);
            if (error != null)
                return false;
            var third = Read(instruction.Argument(4), out error);
            if (error != null)
                return false;
            var fourth = Read(instruction.Argument(5), out error);
            if (error != null)
                return false;
            TextState.AddTimedBranch(x, y, third, fourth);
            count6 = Read(instruction.Argument(2), out error);
            if (error != null)
                return false;
        }
        return true;
    }

    private bool TrySampleClock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"clock sample expects no arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(1);
        TimerState.SampleClock();
        return true;
    }

    private bool TryReadSystemClock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"system-clock read expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(3);
        return TryWrite(instruction.Argument(0), TimerState.ReadSystemClock(), ref error);
    }

    private bool TryResetNamedBranchMap(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"named-branch map reset expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native FUN_0042cd30 initializes the hash map at engine +0x6399c with
        // 0xFFF buckets and clears its chained 0x1c-byte key/value records.
        EntryControlState.SetProgress(1);
        _namedBranchOffsets.Clear();
        NamedBranchMapBucketCount = 0xFFF;
        NamedBranchMapResetCount++;
        return true;
    }

    private bool TryStoreNamedBranch(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"named-branch map store expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native FUN_0042df90 evaluates operand two first as the integer value,
        // then operand one as the string key and inserts/updates it through
        // FUN_0042dd80's hash-chain path.
        EntryControlState.SetProgress(5);
        var value = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var key = ReadOperandText(script, instruction.Argument(0), out error);
        if (error != null)
            return false;
        _namedBranchOffsets[key] = value;
        NamedBranchMapStoreCount++;
        return true;
    }

    private bool TryTakeNamedBranch(Sys4Script script, Sys4Instruction instruction,
        out int? nextInstructionPointer, out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"named branch expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(5);
        var key = ReadOperandText(script, instruction.Argument(0), out error);
        if (error != null)
            return false;
        var targetWordOffset = _namedBranchOffsets.TryGetValue(key, out var mapped)
            ? mapped
            : Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var targetByteOffset = unchecked(Sys4Header.Size + targetWordOffset * 4);
        if (_instructionsByOffset == null || !_activeScript!.TryGetInstruction(targetByteOffset,out _))
        {
            error = $"named-branch target 0x{targetByteOffset:X} is not an instruction boundary";
            return false;
        }
        EntryControlState.SetProgress(0);
        nextInstructionPointer = targetByteOffset;
        NamedBranchCount++;
        JumpCount++;
        return true;
    }

    // A 0xD5 timed-branch wait is in progress (native 004085D0 manager; between records it yields with Sleep(0)/Sleep(1), not a frame). Host pacing query (539).
    internal bool TimedBranchWaitActive => _timedBranchScript != null;
    internal int TimedBranchInputFlushCount744 {get;private set;}
    internal int TimedBranchManagerPollCount745 {get;private set;}
    internal int NativeTimedSortCount746 {get;private set;}
    internal int LastNativeTimedSortRows746 {get;private set;}

    private void ResetTimedBranchScheduler()
    {
        _timedBranchScript = null;
        _timedBranchWaitByteOffset = -1;
        _timedBranchClockOrigin = 0;
        _timedBranchHostPassYield = false;_timedBranchDispatchYield = false;
    }

    private bool TryWaitTimedBranch(Sys4Instruction instruction, out int? nextInstructionPointer,
        out string? error)
    {
        nextInstructionPointer = null;
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"timed-branch wait expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(0);
        var initializing = !ReferenceEquals(_timedBranchScript, _activeScript) ||
                           _timedBranchWaitByteOffset != instruction.ByteOffset;
        if (initializing)
        {
            // 425FFB/426011/42602A: canonical input flush before reading the
            // D5 operand or restarting its timer. Managed wait reentry is a
            // continuation of the host40 manager, not another native D5 call.
            // The clock-only compatibility profile has no native input owner.
            if (TextState.NativeField63984 == 0 && _nativeInputHost != null)
            {
                FlushNativeInput();
                TimedBranchInputFlushCount744++;
            }
            TextState.NativeField6396C = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            var origin = TimerState.NativeClockEnabled
                ? TimerState.ObserveNativeTimedBranchOrigin742()
                : TimerState.VirtualTimeMilliseconds;
            if(_nativeInputHost!=null)
            {
                TextState.SortNativeTimedBranches746();
                NativeTimedSortCount746++;LastNativeTimedSortRows746=TextState.TimedBranches.Count;
            }
            else TextState.SortTimedBranchesByTimestamp();
            _timedBranchScript = _activeScript;
            _timedBranchWaitByteOffset = instruction.ByteOffset;
            _timedBranchClockOrigin = origin;
        }
        if (TextState.NativeField63984 >= TextState.NativeField63980)
        {
            EntryControlState.SetProgress(3);
            ResetTimedBranchScheduler();
            return true;
        }

        TransitionState.SetNativeControlFlag(0x40u);
        var recordIndex = TextState.NativeField63984;
        if (recordIndex < 0 || recordIndex >= TextState.TimedBranches.Count)
        {
            error = $"timed-branch record index {recordIndex} is outside {TextState.TimedBranches.Count} records";
            return false;
        }

        // Native0044CA10 returns wrapping uint32 elapsed;004085D0 subtracts
        // it from timestamps in signed32 arithmetic before testing the sign.
        int? cancelledByteOffset745=null;
        if(_nativeInputHost!=null)
        {
            //4085E8→408621→408633: consume/clear actions and install a cancel
            //PC BEFORE observing elapsed. Cancellation does not skip the rest
            //of this manager invocation; a due callback can still run.
            if(_nativeInputHost is not ISys4NativeFlaggedInputHost input745||_nativeInputCallbacks==null)
            {error="Timed manager requires its canonical consuming-input owner.";return false;}
            _nativeInputCallbacks.AccumulatePendingMask(input745.ReadConsumingActionMask());
            if(_nativeInputCallbacks.PendingMask!=0)
            {
                _nativeInputCallbacks.ClearPendingMask();
                if(TextState.NativeField6396C!=-1)
                {
                    cancelledByteOffset745=unchecked(Sys4Header.Size+TextState.NativeField6396C*4);
                    TransitionState.ClearNativeControlFlag(0x40u);
                    if(_instructionsByOffset==null||!_activeScript!.TryGetInstruction(cancelledByteOffset745.Value,out _))
                    {error="Timed manager cancel target is not an instruction boundary.";return false;}
                    JumpCount++;
                }
            }
            TimerState.ObserveNativeManager();
            TimedBranchManagerPollCount745++;
        }
        var elapsed = unchecked((uint)(TimerState.VirtualTimeMilliseconds - _timedBranchClockOrigin));
        if(cancelledByteOffset745.HasValue)ResetTimedBranchScheduler();
        var record = TextState.TimedBranches[recordIndex];
        var delay = unchecked(record.Timestamp - (int)elapsed);
        if (delay >= 50)
        {
            // Native manager returns after Sleep1; it does not schedule a C8 deadline for the whole delay.
            if(TimerState.NativeClockEnabled){TimerState.SleepNativeTimedBranch(1,true);_timedBranchHostPassYield=true;}
            else TimerState.RequestSleep((int)Math.Min(delay, int.MaxValue));
            nextInstructionPointer = cancelledByteOffset745??instruction.ByteOffset;
            return true;
        }
        if (delay > 0)
        {
            if(TimerState.NativeClockEnabled)TimerState.SleepNativeTimedBranch(delay,false);
            else{
                // Legacy synthetic-clock compatibility retains its existing scheduled reentry.
                TimerState.RequestSleep(delay);
                nextInstructionPointer = instruction.ByteOffset;
                return true;
            }
        }

        TransitionState.ClearNativeControlFlag(0x40u);
        var nextRecordIsOverdue = recordIndex + 1 < TextState.TimedBranches.Count &&
                                  unchecked(TextState.TimedBranches[recordIndex + 1].Timestamp - (int)elapsed) < 0;
        var targetWordOffset = nextRecordIsOverdue ? record.OverdueTarget : record.OnTimeTarget;
        TextState.NativeField63984++;
        if(TimerState.NativeClockEnabled)TimerState.SleepNativeTimedBranch(0,true);
        else TimerState.RequestSleep(0);
        _timedBranchHostPassYield=true;_timedBranchDispatchYield=TimerState.NativeClockEnabled;
        if (targetWordOffset == -1)
        {
            nextInstructionPointer = cancelledByteOffset745??instruction.ByteOffset;
            return true;
        }

        var targetByteOffset = unchecked(Sys4Header.Size + targetWordOffset * 4);
        if (_instructionsByOffset == null || !_activeScript!.TryGetInstruction(targetByteOffset,out _))
        {
            error = $"timed-branch target 0x{targetByteOffset:X} is not an instruction boundary";
            return false;
        }
        // Native004085D0 calls00405090(0) before redirecting: a callback's
        // authored0x5 returns to the interrupted wait, including nested calls.
        if (_returnStack.Count >= 256)
        {
            error = "subroutine return stack exceeds native 256-entry capacity";
            return false;
        }
        //408621may already have redirected PC;405090pushes that address.
        _returnStack.Push(cancelledByteOffset745??instruction.ByteOffset);
        if (_returnStack.Count > MaxCallDepth)
            MaxCallDepth = _returnStack.Count;
        nextInstructionPointer = targetByteOffset;
        JumpCount++;
        return true;
    }

    private bool TryToggleMessageControl(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"message-control toggle expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        var firstValue = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        TextState.NativeField63A08 = firstValue;
        var enabled = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;

        if (enabled != 0)
        {
            TransitionState.SetNativeControlFlag(0x40000000u);
            TextState.NativeField63A00 = 0;
        }
        else if ((TransitionState.NativeControlFlags & 0x40000000u) != 0)
        {
            if ((TransitionState.NativeControlFlags & 0x00100000u) == 0)
            {
                MessageControlManagerSubmissionCount++;
                nativeAdvText?.DrawWaitIndicator(TextState.NativeField71F2C, -2); // 41DA2C: 452730(71F2C,-2) erases the waiting sign.
            }
            TransitionState.ClearNativeControlFlag(0x40000000u);
        }
        MessageControlToggleCount++;
        return true;
    }

    private bool TryRenderTargetInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x20D ? 1 : 0;
        if (instruction.ArgumentCount != expected)
        {
            error = $"render-target opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if(_nativeRangeRenderPass!=null)
        {
            EntryControlState.SetProgress(instruction.Opcode==0x20D?3:1);
            if(instruction.Opcode==0x20D)
            {
                var target=Read(instruction.Argument(0),out error);if(error!=null)return false;
                _nativeRangeRenderPass.SelectExplicitTarget(target);
            }
            else if(instruction.Opcode==0x20E)_nativeRangeRenderPass.ClearExplicitTarget();
            else
            {
                var manager=((ISys4NativeGraphicsOwnerHost)_nativeGraphicsWaitHost!).GraphicsState;
                if(NativeHostField635D8==0)TimerState.SampleNativeGraphicsClock(manager);
                _nativeRangeRenderPass.ExecuteFrame(manager.ClockB56C);
            }
            return true;
        }

        switch (instruction.Opcode)
        {
            case 0x20C:
                RenderState.Present();
                break;
            case 0x20D:
                var id = Read(instruction.Argument(0), out error);
                if (error != null)
                    return false;
                RenderState.BindRenderTarget(id);
                break;
            case 0x20E:
                RenderState.ClearRenderTarget();
                break;
        }
        return true;
    }

    private bool TrySpriteBatchInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"sprite-batch opcode 0x20A expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        var groupId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        SpriteBatchState.RenderGroup(groupId);
        if ((SpriteBatchState.SelectControlFlags(TransitionState.NativeControlFlags) & 0x40000000u) == 0)
            return true;

        // Native handler evaluates operand one again before its optional current-cell submission.
        groupId = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        SpriteBatchState.RenderCell(groupId, SpriteBatchState.CurrentCellIndex, 0);
        return true;
    }

    private bool TryLayerPropertyInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x202 ? 5 : 4;
        if (instruction.ArgumentCount != expected)
        {
            error = $"layer-property opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }
        var values = new int[expected];
        for (var index = 0; index < expected; index++)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        if (instruction.Opcode == 0x202)
            RenderState.ApplyLayerProperty202(values[0], values[1], values[2], values[3], values[4]);
        else
            RenderState.ApplyLayerProperty203(values[0], values[1], values[2], values[3]);
        return true;
    }

    private bool TryLayerProperty239Instruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 6)
        {
            error = $"layer-property opcode 0x239 expects 6 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(13);
        var values = new int[6];
        // Native handler evaluates operands six through one before forwarding logical order.
        for (var index = values.Length - 1; index >= 0; index--)
        {
            values[index] = Read(instruction.Argument(index), out error);
            if (error != null)
                return false;
        }
        RenderState.ApplyLayerProperty239(values[0], values[1], values[2], values[3], values[4],
            values[5]);
        return true;
    }

    private bool TryFieldTextureAuxiliaryInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"field texture auxiliary 0x{instruction.Opcode:X} expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var fieldSlot = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var value = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;

        if (instruction.Opcode == 0x24C)
        {
            if (!FieldRenderState.TrySetTextureColorKey(fieldSlot, value))
            {
                error = $"FIELD texture slot {fieldSlot} is not loaded";
                return false;
            }
            return true;
        }

        if (!RenderState.TryGetTexture(value, out _))
        {
            error = $"renderer texture {value} is not loaded";
            return false;
        }
        if (!FieldRenderState.TryDeriveTextureMask(fieldSlot, value))
        {
            error = $"FIELD texture slot {fieldSlot} is not loaded";
            return false;
        }
        return true;
    }

    private bool TryRecoveredNativeInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.Opcode == 0x2CA)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"query-media-position-ms expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(3);
            NativeMediaPositionQueryCount++;
            return TryWrite(instruction.Argument(0),
                NativeMediaClockAvailable ? NativeMediaPositionMilliseconds : 0, ref error);
        }
        if (instruction.Opcode == 0x2CB)
        {
            if (instruction.ArgumentCount != 1)
            {
                error = $"set-native-field-4bd4 expects 1 argument, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(3);
            NativeField4BD4 = Read(instruction.Argument(0), out error);
            if (error != null)
                return false;
            NativeField4BD4WriteCount++;
            return true;
        }
        if (instruction.Opcode == 0x2D4)
        {
            if (instruction.ArgumentCount != 3)
            {
                error = $"float-fmod expects 3 arguments, got {instruction.ArgumentCount}";
                return false;
            }
            EntryControlState.SetProgress(7);
            var dividend = ReadNumeric(instruction.Argument(1), out error);
            if (error != null)
                return false;
            var divisor = ReadNumeric(instruction.Argument(2), out error);
            if (error != null)
                return false;
            return TryWriteNumeric(instruction.Argument(0), (float)(dividend % divisor), ref error);
        }
        if (instruction.ArgumentCount != 2)
        {
            error = $"integer-to-float expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(5);
        var integer = Read(instruction.Argument(1), out error);
        return error == null && TryWriteNumeric(instruction.Argument(0), integer, ref error);
    }

    private bool TryReleaseTransientTextures(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 0)
        {
            error = $"release-transient-textures expects 0 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        RenderState.ReleaseTransientTextures();
        foreach (var slot in new List<int>(FieldRenderState.Textures.Keys))
            if (slot >= 42 && slot < 1000)
                FieldRenderState.ForgetTexture(slot);
        return true;
    }

    private bool TryGetMessageWindowAlpha(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"get-message-window-alpha expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        if (!TryWrite(instruction.Argument(0), MessageWindowAlpha, ref error))
            return false;
        MessageWindowAlphaReadCount++;
        return true;
    }

    private bool TrySetMessageWindowAlpha(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"set-message-window-alpha expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(3);
        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (unchecked((uint)value) > 16)
        {
            error = $"message window alpha must be 0..16, got {value}";
            return false;
        }
        MessageWindowAlpha = value;
        MessageWindowAlphaWriteCount++;
        return true;
    }

    private bool TryIntegerQueueInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode switch { 0x132 => 1, 0x133 => 2, _ => 3 };
        if (instruction.ArgumentCount != expected)
        {
            error = $"integer-queue opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native handlers publish progress 3/5/7 before evaluating their operands.
        EntryControlState.SetProgress(instruction.Opcode switch { 0x132 => 3, 0x133 => 5, _ => 7 });
        var queueIndex = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        if (unchecked((uint)queueIndex) >= _nativeIntegerQueues.Length)
        {
            error = $"integer queue index must be 0..{_nativeIntegerQueues.Length - 1}, got {queueIndex}";
            return false;
        }

        if (instruction.Opcode == 0x132)
        {
            _nativeIntegerQueues[queueIndex] = new Queue<int>(256);
            IntegerQueueResetCount++;
            return true;
        }

        var queue = _nativeIntegerQueues[queueIndex];
        if (queue == null)
        {
            error = $"integer queue {queueIndex} has not been initialized by opcode 0x132";
            return false;
        }
        if (instruction.Opcode == 0x133)
        {
            var value = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            queue.Enqueue(value);
            IntegerQueueEnqueueCount++;
            return true;
        }

        var present = queue.Count > 0;
        var dequeued = present ? queue.Dequeue() : 0;
        if (!TryWrite(instruction.Argument(1), present ? 1 : 0, ref error) ||
            !TryWrite(instruction.Argument(2), dequeued, ref error))
            return false;
        if (present)
            IntegerQueueDequeueCount++;
        else
            IntegerQueueEmptyReadCount++;
        return true;
    }

    private bool TryBitOperation(Sys4Instruction instruction, out string? error)
    {
        error = null;
        var expected = instruction.Opcode == 0x13F ? 3 : 2;
        if (instruction.ArgumentCount != expected)
        {
            error = $"bit opcode 0x{instruction.Opcode:X} expects {expected} arguments, got {instruction.ArgumentCount}";
            return false;
        }

        var bitArgument = instruction.Opcode == 0x13F ? instruction.Argument(2) : instruction.Argument(1);
        var bit = Read(bitArgument, out error);
        if (error != null)
            return false;
        if (unchecked((uint)bit) >= 32)
        {
            error = $"bit index must be 0..31, got {bit}";
            return false;
        }

        if (instruction.Opcode == 0x13F)
        {
            var source = Read(instruction.Argument(1), out error);
            if (error != null)
                return false;
            if (!TryWrite(instruction.Argument(0), (source & (1 << bit)) != 0 ? 1 : 0, ref error))
                return false;
            BitTestCount++;
            return true;
        }

        var value = Read(instruction.Argument(0), out error);
        if (error != null)
            return false;
        var result = instruction.Opcode == 0x135 ? value | (1 << bit) : value & ~(1 << bit);
        if (!TryWrite(instruction.Argument(0), result, ref error))
            return false;
        if (instruction.Opcode == 0x135)
            BitSetCount++;
        else
            BitClearCount++;
        return true;
    }

    private bool TryRestoreCurrentDataInteger(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"restore-current-data-int expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        var destination = instruction.Argument(0);
        if (!TryResolveIntegerAddress(destination, out var target, out error))
            return false;
        if (!target.IsGlobal)
        {
            error = "current-data integer destination must resolve to global storage";
            return false;
        }

        _globalIntegers[target.Index] = _currentDataIntegers.TryGetValue(target.Index, out var value) ? value : 0;
        CurrentDataRestoreCount++;
        return true;
    }

    private bool TryStoreCurrentDataInteger(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"store-current-data-int expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }

        EntryControlState.SetProgress(3);
        var source = instruction.Argument(0);
        var value = Read(source, out error);
        if (error != null)
            return false;
        if (!TryResolveIntegerAddress(source, out var target, out error))
            return false;
        if (!target.IsGlobal)
        {
            error = "current-data integer source must resolve to global storage";
            return false;
        }

        _currentDataIntegers[target.Index] = value;
        LastCurrentDataStoreIndex = target.Index;
        LastCurrentDataStoreValue = value;
        CurrentDataStoreCount++;
        return true;
    }

    private bool TryCurrentDataStringInstruction(Sys4Script script, Sys4Instruction instruction,
        out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 1)
        {
            error = $"current-data string opcode 0x{instruction.Opcode:X} expects 1 argument, got {instruction.ArgumentCount}";
            return false;
        }
        EntryControlState.SetProgress(3);
        var operand = instruction.Argument(0);
        if (!TryResolveStringAddress(operand, out var address, out error))
            return false;
        if (!address.IsGlobal)
        {
            error = "current-data string operand must resolve to global storage";
            return false;
        }
        if (instruction.Opcode == 0x1A9)
        {
            var value = ReadString(script, operand, out error);
            if (error != null)
                return false;
            _currentDataStrings[address.Index] = value;
            CurrentDataStringStoreCount++;
        }
        else
        {
            WriteStringAddress(address,
                _currentDataStrings.TryGetValue(address.Index, out var value) ? value : "");
            CurrentDataStringRestoreCount++;
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryIndexPointer(Sys4Instruction instruction, bool subtract, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            return InvalidArity("index-pointer",3,instruction.ArgumentCount,out error);
        }

        var index = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        if (subtract)
            index = unchecked(-index);

        if (instruction.Argument(1).Type is 3 or 6 or 9 or 12)
        {
            if (!TryResolveIntegerAddress(instruction.Argument(1), out var integerBase, out error))
                return false;
            return TryAssignIntegerPointer(instruction.Argument(0), integerBase.Offset(index), out error);
        }
        return TryIndexedStringStorage(instruction.Argument(1),instruction.Argument(0),index,"index-pointer",out error);
    }
    private bool TryIndexedStringStorage(Sys4Argument source,Sys4Argument destination,int index,string operation,out string? error)
    {
        if(source.Type is 5 or 8 or 11 or 14)
        {
            if(!TryResolveStringAddress(source,out var stringBase,out error))return false;
            return TryAssignStringPointer(destination,stringBase.Offset(index),out error);
        }
        error=$"{operation} base must resolve to integer or string storage, got 0x{source.Type:X}";
        return false;
    }

    private bool TryCopyIntegerPointer(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"copy-int-pointer expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        // Native427850 publishes five-word progress before resolving source2.
        EntryControlState.SetProgress(5);

        //715 native0x63 ->4261A0 returns ordinary string-record addresses for
        // tags5/8/B/E too;416810 accepts string-pointer destinations8/E.
        // Preserve owner/index aliasing instead of copying the string value.
        if(instruction.Argument(1).Type is 5 or 8 or 11 or 14)
        {
            if(!TryResolveStringAddress(instruction.Argument(1),out var textAddress,out error))return false;
            return TryAssignStringPointer(instruction.Argument(0),textAddress,out error);
        }
        if (!TryResolveIntegerAddress(instruction.Argument(1), out var address, out error))
            return false;
        return TryAssignIntegerPointer(instruction.Argument(0), address, out error);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryIndexPointer2D(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 5)
        {
            return InvalidArity("index-pointer-2d",5,instruction.ArgumentCount,out error);
        }

        // Native00429C80 evaluates row4 before width3, then column5.
        var row = Read(instruction.Argument(3), out error);
        if (error != null)
            return false;
        var width = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        var column = Read(instruction.Argument(4), out error);
        if (error != null)
            return false;
        var offset = unchecked(row * width + column);

        if (instruction.Argument(1).Type is 3 or 6 or 9 or 12)
        {
            if (!TryResolveIntegerAddress(instruction.Argument(1), out var integerBase, out error) ||
                !TryAssignIntegerPointer(instruction.Argument(0), integerBase.Offset(offset), out error))
                return false;
        }
        else if(!TryIndexedStringStorage(instruction.Argument(1),instruction.Argument(0),offset,"index-pointer-2d",out error))
            return false;

        Pointer2DIndexCount++;
        return true;
    }

    private bool TryCopyIntegerBlock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"copy-integer-block expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (!TryResolveIntegerAddress(instruction.Argument(0), out var source, out error) ||
            !TryResolveIntegerAddress(instruction.Argument(1), out var destination, out error))
            return false;
        var count = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        if (count < 0 || count > 1000000)
        {
            error = $"copy-integer-block count must be 0..1000000, got {count}";
            return false;
        }

        var values = new int[count];
        for (var index = 0; index < count; index++)
            values[index] = ReadIntegerAddress(source.Offset(index));
        for (var index = 0; index < count; index++)
            WriteIntegerAddress(destination.Offset(index), values[index]);
        IntegerBlockCopyCount++;
        IntegerBlockCopyElementCount += count;
        return true;
    }

    private bool TryZeroIntegerBlock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"zero-integer-block expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (!TryResolveIntegerAddress(instruction.Argument(0), out var destination, out error))
            return false;
        var count = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if (count > 1000000)
        {
            error = $"zero-integer-block count must be at most 1000000, got {count}";
            return false;
        }

        if (count > 0)
            FillIntegerAddress(destination,count,0);
        IntegerZeroFillCount++;
        IntegerZeroFillElementCount += Math.Max(count, 0);
        return true;
    }

    private bool TryFillIntegerBlock(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 3)
        {
            error = $"fill-integer-block expects 3 arguments, got {instruction.ArgumentCount}";
            return false;
        }
        if (!TryResolveIntegerAddress(instruction.Argument(0), out var destination, out error))
            return false;
        var value = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        var count = Read(instruction.Argument(2), out error);
        if (error != null)
            return false;
        if (count > 1_000_000)
        {
            error = $"fill-integer-block count must be at most 1000000, got {count}";
            return false;
        }
        if (count > 0)
            FillIntegerAddress(destination,count,value);
        IntegerFillCount++;
        IntegerFillElementCount += Math.Max(count, 0);
        return true;
    }

    private bool TryCopyInlineIntegerArray(Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 2)
        {
            error = $"copy-local-array expects 2 arguments, got {instruction.ArgumentCount}";
            return false;
        }

        if (!TryResolveIntegerAddress(instruction.Argument(0), out var destination, out error))
            return false;
        var sourceWordOffset = Read(instruction.Argument(1), out error);
        if (error != null)
            return false;
        if (!script.TryGetDataArray(unchecked((uint)sourceWordOffset), out var dataArray))
        {
            error = $"missing inline array at word offset 0x{unchecked((uint)sourceWordOffset):X}";
            return false;
        }

        for (var index = 0; index < dataArray.Values.Count; index++)
            WriteIntegerAddress(destination.Offset(index), dataArray.Values[index]);
        InlineArrayCopyCount++;
        InlineArrayElementCount += dataArray.Values.Count;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int Read(Sys4Argument argument, out string? error)
    {
        error = null;
        if(argument.Type==0)return unchecked((int)argument.RawValue);
        if(argument.Type==3)return _globalIntegers.ValueOrZero(argument.RawValue);
        if(argument.Type==9)return _localIntegers.ValueOrZero(argument.RawValue);
        return ReadPointerOrInvalid(argument,out error);
    }

    private int ReadPointerOrInvalid(Sys4Argument argument,out string? error)
    {
        error=null;
        return argument.Type switch
        {
            6 => ReadIntegerPointer(argument, _globalIntegerPointers, out error),
            12 => ReadIntegerPointer(argument, _localIntegerPointers, out error),
            _ => InvalidRead(argument, out error)
        };
    }

    // SYS4 keeps integer and single-precision cells in distinct stores. Float-consuming
    // native handlers must not reinterpret IEEE-754 literal/cell bits as integers.
    private double ReadNumeric(Sys4Argument argument, out string? error)
    {
        error = null;
        return argument.Type switch
        {
            0 => unchecked((int)argument.RawValue),
            1 => BitConverter.Int32BitsToSingle(unchecked((int)argument.RawValue)),
            3 => _globalIntegers.TryGetValue(argument.RawValue, out var integer) ? integer : 0,
            4 => _globalFloats.TryGetValue(argument.RawValue, out var globalFloat) ? globalFloat : 0f,
            9 => _localIntegers.TryGetValue(argument.RawValue, out var localInteger) ? localInteger : 0,
            10 => _localFloats.TryGetValue(argument.RawValue, out var localFloat) ? localFloat : 0f,
            _ => InvalidNumericRead(argument, out error)
        };
    }

    private static double InvalidNumericRead(Sys4Argument argument, out string? error)
    {
        error = $"unsupported numeric read type 0x{argument.Type:X}";
        return 0;
    }

    private bool TryWriteNumeric(Sys4Argument destination, float value, ref string? error)
    {
        if (error != null)
            return false;
        if (destination.Type == 4)
            _globalFloats[destination.RawValue] = value;
        else if (destination.Type == 10)
            _localFloats[destination.RawValue] = value;
        else
        {
            int integer;
            try
            {
                integer = checked((int)value);
            }
            catch (OverflowException)
            {
                error = nameof(OverflowException);
                return false;
            }
            return TryWrite(destination, integer, ref error);
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int ReadIntegerPointer(Sys4Argument argument,
        Sys4IntegerPointers pointers,
        out string? error)
    {
        if (!pointers.TryGetValue(argument.RawValue, out var target))
            return MissingIntegerPointer(argument,out error);
        error = null;
        return ReadIntegerAddress(target);
    }
    private static int MissingIntegerPointer(Sys4Argument argument,out string? error)
    {
        error=$"unbound integer pointer type 0x{argument.Type:X} index 0x{argument.RawValue:X}";
        return 0;
    }
    private static bool InvalidArity(string name,int expected,int actual,out string? error)
    {
        error=$"{name} expects {expected} arguments, got {actual}";return false;
    }

    private static int InvalidRead(Sys4Argument argument, out string? error)
    {
        error = $"unsupported read type 0x{argument.Type:X}";
        return 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryWrite(Sys4Argument destination, int value, ref string? error)
    {
        if (error != null)
            return false;
        if (destination.Type == 3)
            WriteIntegerAddress(new Sys4IntegerAddress(true, destination.RawValue), value);
        else if (destination.Type == 9)
            _localIntegers[destination.RawValue] = value;
        else return TryWritePointerOrInvalid(destination,value,ref error);
        return true;
    }

    private bool TryWritePointerOrInvalid(Sys4Argument destination,int value,ref string? error)
    {
        if (destination.Type is 6 or 12)
        {
            if (!TryResolveIntegerAddress(destination, out var target, out error))
                return false;
            WriteIntegerAddress(target, value);
        }
        else
        {
            return UnsupportedIntegerWrite(destination,ref error);
        }
        return true;
    }
    private static bool UnsupportedIntegerWrite(Sys4Argument destination,ref string? error)
    {error=$"unsupported write type 0x{destination.Type:X}";return false;}

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryResolveIntegerAddress(Sys4Argument argument, out Sys4IntegerAddress address,
        out string? error)
    {
        error = null;
        if (argument.Type == 3)
        {
            address = new Sys4IntegerAddress(true, argument.RawValue);
            return true;
        }
        if (argument.Type == 9)
        {
            address = new Sys4IntegerAddress(false, argument.RawValue);
            return true;
        }

        var pointers = argument.Type switch
        {
            6 => _globalIntegerPointers,
            12 => _localIntegerPointers,
            _ => null
        };
        if (pointers != null && pointers.TryGetValue(argument.RawValue, out address))
            return true;

        return InvalidIntegerAddress(argument,out address,out error);
    }
    private static bool InvalidIntegerAddress(Sys4Argument argument,out Sys4IntegerAddress address,out string? error)
    {
        address=default;
        error=argument.Type is 6 or 12
            ?$"unbound integer pointer type 0x{argument.Type:X} index 0x{argument.RawValue:X}"
            :$"unsupported integer address type 0x{argument.Type:X}";
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryAssignIntegerPointer(Sys4Argument destination, Sys4IntegerAddress address,
        out string? error)
    {
        error = null;
        if (destination.Type == 6)
            _globalIntegerPointers[destination.RawValue] = address;
        else if (destination.Type == 12)
            _localIntegerPointers[destination.RawValue] = address;
        else
        {
            return InvalidPointerDestination(destination,out error);
        }
        return true;
    }
    private static bool InvalidPointerDestination(Sys4Argument destination,out string? error)
    {error=$"integer pointer destination must use type 0x6 or 0xC, got 0x{destination.Type:X}";return false;}

    private bool TryResolveStringAddress(Sys4Argument argument, out Sys4StringAddress address,
        out string? error)
    {
        error = null;
        if (argument.Type == 5)
        {
            address = new Sys4StringAddress(true, argument.RawValue);
            return true;
        }
        if (argument.Type == 11)
        {
            address = new Sys4StringAddress(false, argument.RawValue);
            return true;
        }
        var pointers = argument.Type switch
        {
            8 => _globalStringPointers,
            14 => _localStringPointers,
            _ => null
        };
        if (pointers != null && pointers.TryGetValue(argument.RawValue, out address))
            return true;
        address = default;
        error = argument.Type is 8 or 14
            ? $"unbound string pointer type 0x{argument.Type:X} index 0x{argument.RawValue:X}"
            : $"unsupported string address type 0x{argument.Type:X}";
        return false;
    }

    private bool TryAssignStringPointer(Sys4Argument destination, Sys4StringAddress address,
        out string? error)
    {
        error = null;
        if (destination.Type == 8)
            _globalStringPointers[destination.RawValue] = address;
        else if (destination.Type == 14)
            _localStringPointers[destination.RawValue] = address;
        else
        {
            error = $"string pointer destination must use type 0x8 or 0xE, got 0x{destination.Type:X}";
            return false;
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int ReadIntegerAddress(Sys4IntegerAddress address)
    {
        var storage = address.IsGlobal ? _globalIntegers : _localIntegers;
        return storage.ValueOrZero(address.Index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void WriteIntegerAddress(Sys4IntegerAddress address, int value)
    {
        var storage = address.IsGlobal ? _globalIntegers : _localIntegers;
        storage[address.Index] = value;
        if (address.IsGlobal && GlobalIntegerWriteProbeIndex is uint watched && watched == address.Index)
        {
            if (GlobalIntegerWriteProbeValues.Count == 32)
                GlobalIntegerWriteProbeValues.RemoveAt(0);
            GlobalIntegerWriteProbeValues.Add(value);
        }
    }

    private void FillIntegerAddress(Sys4IntegerAddress address,int count,int value)
    {
        if(address.IsGlobal&&GlobalIntegerWriteProbeIndex.HasValue)
        {
            for(var index=0;index<count;index++)WriteIntegerAddress(address.Offset(index),value);
            return;
        }
        (address.IsGlobal?_globalIntegers:_localIntegers).FillRange(address.Index,count,value);
    }

    private void WriteStringAddress(Sys4StringAddress address, string value)
    {
        var storage = address.IsGlobal ? _globalStrings : _localStrings;
        storage[address.Index] = value;
    }

    private Sys4VmTrace Trace(Sys4Script script, int frameExecuted, Sys4VmStopReason reason, uint opcode,
        int offset, string label)
    {
        ExecutionCostProbe902?.Trace(_activeScriptName,opcode,offset,label,frameExecuted);
        _movieInstructionContinuation=reason==Sys4VmStopReason.StepLimit;
        _lastStopWasInstructionBudget=reason==Sys4VmStopReason.StepLimit&&label=="step-limit";
        _nativeInstructionBudgetContinuation=_canonicalInstructionBudgetMode&&TimerState.NativeClockEnabled&&_lastStopWasInstructionBudget;
        if(ProfileFrameCosts)
        {
            var end=System.Diagnostics.Stopwatch.GetTimestamp();
            ProfileManagerTicks+=(_profileLoop==0?end:_profileLoop)-_profileBegin;
            if(_profileLoop!=0)ProfileInstructionTicks+=end-_profileLoop;
        }
        return new Sys4VmTrace(script.Instructions.Count, _cumulativeExecuted, FrameCount,
            frameExecuted, _instructionPointer, reason, opcode, offset, label, TbState,
            CurrentDataRestoreCount, JumpCount, ConditionalBranchCount, SubroutineCallCount, ReturnCount,
            MaxCallDepth, InlineArrayCopyCount, InlineArrayElementCount, RenderState,
            TransitionState, AudioState, InputState, TimerState, TextState,
            MessageWindowAlphaReadCount, BitSetCount, BitClearCount, BitTestCount,
            ExternalScriptCallCount, ExternalScriptReturnCount, _externalFrames.Count,
            MaxExternalScriptDepth, _activeScriptId, _activeScriptName);
    }
    public bool ProfileFrameCosts {get;set;}
    public long ProfileManagerTicks {get;private set;}
    public long ProfileInstructionTicks {get;private set;}
    private long _profileBegin,_profileLoop;
}
}
