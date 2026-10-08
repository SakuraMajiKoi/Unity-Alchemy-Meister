#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Prepared host contracts for a versioned session policy. No production factory
// is installed until view, movie, device, input and audio owners are accepted.
internal sealed class WorkspaceNativePresentationBindings : IDisposable
{
    internal readonly ISys4NativeGraphicsOwnerHost Graphics;
    internal readonly Sys4NativeSurfaceTransitionQueue Queue;
    internal readonly Sys4NativeRangeRenderPass Range;
    internal readonly Action<int> PrepareTarget;
    internal readonly ISys4NativeFlaggedInputHost Input;
    internal readonly ISys4NativeBgmFadeBackend Bgm;
    internal readonly Func<bool> VoiceEnded,ShortSleepCompleted;
    internal readonly Func<uint> Sample;
    internal readonly Action<uint> Sleep,SleepTail;
    internal readonly Action<Sys4InputSnapshot> ApplyLiveInput;
    internal readonly Action ValidateCheckpoint,RestoreLiveState,Release;
    internal WorkspaceNativePresentationBindings(ISys4NativeGraphicsOwnerHost graphics,Sys4NativeSurfaceTransitionQueue queue,
        Sys4NativeRangeRenderPass range,Action<int> prepareTarget,ISys4NativeFlaggedInputHost input,
        ISys4NativeBgmFadeBackend bgm,Func<bool> voiceEnded,Func<uint> sample,Action<uint> sleep,
        Func<bool> shortSleepCompleted,Action<uint> sleepTail,Action<Sys4InputSnapshot> applyLiveInput,
        Action validateCheckpoint,Action restoreLiveState,Action release)
    {
        Graphics=graphics??throw new ArgumentNullException(nameof(graphics));Queue=queue??throw new ArgumentNullException(nameof(queue));
        Range=range??throw new ArgumentNullException(nameof(range));PrepareTarget=prepareTarget??throw new ArgumentNullException(nameof(prepareTarget));
        Input=input??throw new ArgumentNullException(nameof(input));Bgm=bgm??throw new ArgumentNullException(nameof(bgm));
        VoiceEnded=voiceEnded??throw new ArgumentNullException(nameof(voiceEnded));Sample=sample??throw new ArgumentNullException(nameof(sample));
        Sleep=sleep??throw new ArgumentNullException(nameof(sleep));ShortSleepCompleted=shortSleepCompleted??throw new ArgumentNullException(nameof(shortSleepCompleted));
        SleepTail=sleepTail??throw new ArgumentNullException(nameof(sleepTail));ApplyLiveInput=applyLiveInput??throw new ArgumentNullException(nameof(applyLiveInput));
        ValidateCheckpoint=validateCheckpoint??throw new ArgumentNullException(nameof(validateCheckpoint));
        RestoreLiveState=restoreLiveState??throw new ArgumentNullException(nameof(restoreLiveState));Release=release??throw new ArgumentNullException(nameof(release));
    }
    public void Dispose()=>Release();
}

// Stable proxies keep VM-owned clock/input/BGM instances intact when consumed
// replay resumes recording. Rebase excludes load pause from gameplay time.
internal sealed class WorkspaceNativePresentationRuntime : ISys4RecordedHostClock,ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost,ISys4NativeBgmFadeBackend,IDisposable
{
    internal readonly WorkspaceHostClockJournal Journal;
    private readonly Sys4Vm vm;
    private readonly WorkspaceNativePresentationBindings bindings;
    private readonly Func<int> inputIndex;
    private WorkspaceHostClockJournal.Clock clock;
    private ISys4RecordedHostClock boundClock=null!;
    private ISys4NativeDeviceInputHost boundInput=null!;
    private ISys4NativeBgmFadeBackend boundBgm=null!;
    private bool disposed;
    internal bool IsReplay=>clock.IsReplay;
    internal WorkspaceNativePresentationRuntime(Sys4Vm vm,WorkspaceNativePresentationBindings bindings,Func<int> inputIndex,
        WorkspaceHostClockJournal? replay)
    {
        this.vm=vm;this.bindings=bindings;this.inputIndex=inputIndex;
        // Validate the root/clock origin before sampling physical time.
        if(!vm.CanPromoteNativeInputBank||vm.TimerState.NativeClockEnabled)
            throw new InvalidOperationException("Native session requires a promotable legacy root.");
        vm.ValidateNativePresentationOwners(bindings.Graphics,bindings.Queue,bindings.Range);
        vm.TimerState.ValidateNativeClockOrigin(vm.TimerState.VirtualTimeMilliseconds);
        if(replay!=null)
        {
            if(replay.ActivationInput!=inputIndex()||replay.VirtualOrigin!=vm.TimerState.VirtualTimeMilliseconds)
                throw new InvalidOperationException("Native activation boundary differs from recorded clock origin.");
            Journal=replay;clock=replay.Replay();
        }
        else
        {
            var recorded=WorkspaceHostClockJournal.Record(inputIndex(),vm.TimerState.VirtualTimeMilliseconds,
                bindings.Sample,bindings.Sleep,bindings.ShortSleepCompleted,bindings.SleepTail);
            Journal=recorded.Journal;clock=recorded.Clock;
        }
        Bind();
        vm.AttachRecordedNativePresentation(this,this,this,ReadVoiceEnded,bindings.Graphics,bindings.Queue,bindings.PrepareTarget,bindings.Range);
    }
    private void Bind()
    {
        boundClock=clock.Bind(inputIndex);
        boundInput=(ISys4NativeDeviceInputHost)clock.BindInput(inputIndex,IsReplay?null:bindings.Input,
            IsReplay?bindings.Input as ISys4NativeDeviceBindingHost:null);
        boundBgm=clock.BindBgm(inputIndex,IsReplay?null:bindings.Bgm);
    }
    private bool ReadVoiceEnded()=>clock.VoiceEnded(inputIndex(),IsReplay?null:bindings.VoiceEnded);
    internal void ApplyInput(Sys4InputSnapshot input){RequireLiveOwner();if(!IsReplay)bindings.ApplyLiveInput(input);}
    internal void RequireConsumed(){RequireLiveOwner();clock.RequireConsumed(inputIndex());}
    internal void Resume()
    {
        RequireConsumed();bindings.ValidateCheckpoint();
        clock=clock.Resume(inputIndex(),bindings.Sample,bindings.Sleep,bindings.ShortSleepCompleted,bindings.SleepTail);
        Bind();bindings.RestoreLiveState();
    }
    internal void ValidateSave()
    {
        RequireLiveOwner();
        if(IsReplay)throw new InvalidOperationException("Native checkpoint replay must finish and resume before saving.");
        bindings.ValidateCheckpoint();
    }
    private void RequireLiveOwner()
    {if(disposed||!vm.TimerState.IsNativeClock(this))throw new InvalidOperationException("Native session presentation owner changed.");}
    public ulong Time=>boundClock.Time;
    public uint Observe(Sys4ClockOperation operation)=>boundClock.Observe(operation);
    public void Sleep(Sys4ClockOperation operation,int milliseconds)=>boundClock.Sleep(operation,milliseconds);
    public bool ShortSleepCompleted()=>boundClock.ShortSleepCompleted();
    public uint ReadHeldActionMask()=>boundInput.ReadHeldActionMask();
    public bool BindingsAvailable=>(boundInput as ISys4NativeDeviceBindingHost)?.BindingsAvailable==true;
    public bool TryBindScanCode(int action,int scan,out string? error)
    {
        RequireLiveOwner();error=null;
        return boundInput is ISys4NativeDeviceBindingHost owner&&owner.TryBindScanCode(action,scan,out error);
    }
    public bool TryBindMouse(int action,int index,out string? error)
    {
        RequireLiveOwner();error=null;
        return boundInput is ISys4NativeDeviceBindingHost owner&&owner.TryBindMouse(action,index,out error);
    }
    public uint ReadFlaggedActionMask()=>boundInput.ReadFlaggedActionMask();
    public uint ReadConsumingActionMask()=>boundInput.ReadConsumingActionMask();
    public uint ReadRawMouseHeldMask()=>boundInput.ReadRawMouseHeldMask();
    public void ConsumeEdges()=>boundInput.ConsumeEdges();
    public void SuppressNextMouseEvent()=>boundInput.SuppressNextMouseEvent();
    public int ReadStoredBaseVolume()=>boundBgm.ReadStoredBaseVolume();
    public void SetBaseAndPhysicalVolume(int value)=>boundBgm.SetBaseAndPhysicalVolume(value);
    public void StoreBaseVolume(int value)=>boundBgm.StoreBaseVolume(value);
    public void ApplyPhysicalVolume(int value)=>boundBgm.ApplyPhysicalVolume(value);
    public void Start(int id,int loop)=>boundBgm.Start(id,loop);
    public bool IsPlaying()=>boundBgm.IsPlaying();
    public void Stop()=>boundBgm.Stop();
    public void Dispose(){if(disposed)return;disposed=true;bindings.Dispose();}
}
}
