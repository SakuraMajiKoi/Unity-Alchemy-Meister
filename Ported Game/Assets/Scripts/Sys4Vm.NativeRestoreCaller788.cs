#nullable enable
using System;
namespace Kamidori.Scripting
{
internal sealed class Sys4NativeRestoreCaller788
{
    internal readonly uint Flags,Random;
    internal readonly ulong Time;
    internal readonly int ActionCount,Skip13DC;
    internal readonly int? InitialRoot;
    internal readonly Sys4NativeInputCallbacks.Snapshot788? Callbacks;
    internal readonly Sys4NativeDeviceInput.Snapshot788? Device;
    internal readonly Sys4NativeScriptLoadGuard.Snapshot797? ScriptGuard797;
    internal readonly int? HostGate802,HostQueue802;
    internal readonly bool? HostActive802;
    internal readonly Sys4NativeMessageConfig.Snapshot819? MessageConfig819;
    internal readonly bool? InteractiveMessageWaits824;
    internal readonly int? MessageWindowAlpha882;
    internal readonly int? Host59390_883;
    internal readonly int? Message7207C_884,Message73D14_884;
    internal readonly Sys4MouseRegionState.NativeLoadCaller886? Mouse886;
    internal readonly Sys4NativeRestorePointer886? Pointer886;
    // 964: the graphics device belongs to the process, not to a save. Native writes the shader level B614 only when the
    // window starts (484DF0, then 481D70 from 4067D0); the load 40FAA0 calls neither, so the loaded game keeps the level.
    internal (byte[] Alpha201,byte[] Blur203)? Effects964 {get;set;}
    internal Sys4NativeTextCaller972? Text972 {get;set;} // null: a caller without a native text object
    private readonly uint[]? viewMatrix;
    internal Sys4NativeRestoreCaller788(uint flags,uint random,ulong time,int count,int skip,int? root,
        Sys4NativeInputCallbacks.Snapshot788? callbacks,Sys4NativeDeviceInput.Snapshot788? device,uint[]? matrix,Sys4NativeScriptLoadGuard.Snapshot797? scriptGuard797=null,
        int? hostGate802=null,int? hostQueue802=null,bool? hostActive802=null,Sys4NativeMessageConfig.Snapshot819? messageConfig819=null,bool? interactiveMessageWaits824=null,int? messageWindowAlpha882=null,int? host59390_883=null,int? message7207C_884=null,int? message73D14_884=null,Sys4MouseRegionState.NativeLoadCaller886? mouse886=null,Sys4NativeRestorePointer886? pointer886=null)
    {Flags=flags;Random=random;Time=time;ActionCount=count;Skip13DC=skip;InitialRoot=root;Callbacks=callbacks;Device=device;viewMatrix=matrix==null?null:(uint[])matrix.Clone();ScriptGuard797=scriptGuard797;
        HostGate802=hostGate802;HostQueue802=hostQueue802;HostActive802=hostActive802;MessageConfig819=messageConfig819;InteractiveMessageWaits824=interactiveMessageWaits824;
        if(messageWindowAlpha882.HasValue&&(uint)messageWindowAlpha882.Value>16)throw new ArgumentOutOfRangeException(nameof(messageWindowAlpha882));
        MessageWindowAlpha882=messageWindowAlpha882;
        if(host59390_883.HasValue&&host59390_883.Value is not (0 or 1))throw new ArgumentOutOfRangeException(nameof(host59390_883));
        Host59390_883=host59390_883;Message7207C_884=message7207C_884;Message73D14_884=message73D14_884;Mouse886=mouse886;Pointer886=pointer886;}
    internal uint[] RequireView788()=>viewMatrix==null?throw new InvalidOperationException("Caller configured matrix is unknown."):(uint[])viewMatrix.Clone();
    internal bool MatrixMatches788(Sys4PreparedConfiguredViewHost? view)
    {
        if(viewMatrix==null)return view==null;
        if(view==null||!view.MatrixReady)return false;
        for(int i=0;i<viewMatrix.Length;i++)if(view.MatrixWord(i)!=viewMatrix[i])return false;
        return true;
    }
}
public sealed partial class Sys4Vm
{
    internal bool NativeRestoreCallerBound788{get;private set;}
    internal bool NativeRestoreMessageAlphaKnown882{get;private set;}
    internal bool NativeRestoreHost59390Known883{get;private set;}
    internal bool NativeRestoreMessageCloseKnown884{get;private set;}
    internal bool NativeRestoreMouseResetKnown886{get;private set;}
    internal bool NativeRestorePointerKnown886{get;private set;}
    private Sys4MouseRegionState.NativeLoadCaller886? nativeRestoreMouseCaller886;
    internal Sys4NativeRestoreCaller788 CaptureNativeRestoreCaller788(Sys4Script source,Sys4Instruction at,
        Sys4NativeDeviceInput? device,Sys4PreparedConfiguredViewHost? view,int budget)
    {
        CaptureNativeLoadCaller737(source,at); // owning execution/source/thread proof
        uint[]? matrix=null;
        if(view!=null)
        {
            if(_nativeConfiguredViewState==null||_nativeGraphicsWaitHost is not ISys4NativeGraphicsOwnerHost host||
                !view.IsOwnedBy(_nativeConfiguredViewState,host.GraphicsState)||!view.MatrixReady)
                throw new InvalidOperationException("Restore caller view lacks exact live ownership.");
            matrix=new uint[16];for(int i=0;i<16;i++)matrix[i]=view.MatrixWord(i);
        }
        return new Sys4NativeRestoreCaller788(NativeHostFlagsA5198,RandomState,TimerState.VirtualTimeMilliseconds,
            InputState.NativeActionCount,TextState.NativeField13DC,TryReadNativeInitialRootRun(out int root)?root:null,
            _nativeInputCallbacks?.Capture788(budget),device?.Capture788(budget),matrix,nativeScriptLoadGuard?.Capture797(),NativeHostField635D8,NativeHostCallbackQueueCount,NativeHostCallbackActive,nativeAdvText?.Config.Capture819(),InteractiveMessageWaits,MessageWindowAlpha,NativeField59390,TextState.NativeField7207C,TextState.NativeField73D14,MouseRegionState.CaptureNativeLoadCaller886(),new Sys4NativeRestorePointer886(InputState)){Effects964=_nativeSurfaceTransitionQueue?.Effects964,Text972=CallerText972()};
    }
    private Sys4NativeTextCaller972? CallerText972()=>nativeFontCommands is Sys4PreparedNativeFontSession?Sys4NativeTextCaller972.Of(TextState,nativeAdvLayouts):null;
    internal void RequireNativeRestoreCallerUnchanged788(Sys4NativeRestoreCaller788 snapshot,Sys4Script source,Sys4Instruction at,
        Sys4NativeDeviceInput? device,Sys4PreparedConfiguredViewHost? view)
    {
        CaptureNativeLoadCaller737(source,at);
        int? root=TryReadNativeInitialRootRun(out int value)?value:null;
        if(snapshot.Flags!=NativeHostFlagsA5198||snapshot.Random!=RandomState||snapshot.Time!=TimerState.VirtualTimeMilliseconds||
            snapshot.ActionCount!=InputState.NativeActionCount||snapshot.Skip13DC!=TextState.NativeField13DC||snapshot.InitialRoot!=root||
            (snapshot.Callbacks==null?_nativeInputCallbacks!=null:_nativeInputCallbacks==null||!snapshot.Callbacks.Matches788(_nativeInputCallbacks))||
            (snapshot.Device==null?device!=null:device==null||!snapshot.Device.Matches788(device))||!snapshot.MatrixMatches788(view)||
            (snapshot.ScriptGuard797==null?nativeScriptLoadGuard!=null:nativeScriptLoadGuard==null||!snapshot.ScriptGuard797.Matches797(nativeScriptLoadGuard)))
            throw new InvalidOperationException("Native restore caller changed during private preparation.");
        if(snapshot.HostGate802!=NativeHostField635D8||snapshot.HostQueue802!=NativeHostCallbackQueueCount||snapshot.HostActive802!=NativeHostCallbackActive)
            throw new InvalidOperationException("Native restore caller callback scheduler changed during preparation.");
        if(snapshot.MessageConfig819==null?nativeAdvText!=null:nativeAdvText==null||!snapshot.MessageConfig819.Matches819(nativeAdvText.Config))
            throw new InvalidOperationException("Native restore caller message configuration changed during preparation.");
        if(snapshot.InteractiveMessageWaits824.HasValue&&snapshot.InteractiveMessageWaits824.Value!=InteractiveMessageWaits)
            throw new InvalidOperationException("Native restore caller interaction policy changed during preparation.");
        if(snapshot.MessageWindowAlpha882.HasValue&&snapshot.MessageWindowAlpha882.Value!=MessageWindowAlpha)
            throw new InvalidOperationException("Native restore caller message window alpha changed during preparation.");
        if(snapshot.Host59390_883.HasValue&&snapshot.Host59390_883.Value!=NativeField59390)
            throw new InvalidOperationException("Native restore caller host59390 changed during preparation.");
        if(snapshot.Message7207C_884.HasValue&&snapshot.Message7207C_884.Value!=TextState.NativeField7207C||
            snapshot.Message73D14_884.HasValue&&snapshot.Message73D14_884.Value!=TextState.NativeField73D14)
            throw new InvalidOperationException("Native restore caller message close state changed during preparation.");
        if(snapshot.Mouse886!=null&&!snapshot.Mouse886.Matches(MouseRegionState)||snapshot.Pointer886.HasValue&&!snapshot.Pointer886.Value.Matches(InputState))
            throw new InvalidOperationException("Native restore caller mouse/pointer changed during preparation.");
        if(!Equals(snapshot.Text972,CallerText972()))throw new InvalidOperationException("Native restore caller text state changed during preparation.");
    }
    internal Sys4NativeDeviceInput BindNativeRestoreCaller788(Sys4NativeRestoreCaller788 snapshot)
    {
        RunNativeSaveInitialization718(0);
        if(snapshot==null||NativeRestoreCallerBound788||NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729||
            _nativeInputCallbacks!=null||_nativeInputHost!=null||nativeScriptLoadGuard!=null||nativeInitialRootRunKnown||snapshot.Callbacks==null||snapshot.Device==null||
            snapshot.InitialRoot is not (0 or 1)||(uint)snapshot.ActionCount>=32||(snapshot.Flags&8)!=0)
            throw new InvalidOperationException("Restore graph requires complete observed caller input/root/flags before execution.");
        using var execution=EnterIntegerCaptureExecution();
        var device=snapshot.Device.Create788();
        var callbacks=snapshot.Callbacks.Create788(TextState.NativeSkipClickLatch721);
        //40E6B0/40E380 clears the entering callback's target bank. Preserve
        //other captured banks/scans/counts/shared fields, never blanket-reset.
        callbacks.DisposeContext(0);
        _nativeInputCallbacks=callbacks;_nativeInputShadowInvalid=false;
        if(snapshot.ScriptGuard797!=null)nativeScriptLoadGuard=snapshot.ScriptGuard797.Create797();
        nativeRestoreIdleCallbacksKnown802=snapshot.HostGate802==0&&snapshot.HostQueue802==0&&snapshot.HostActive802==false;
        InputState.TrySetNativeActionCount(snapshot.ActionCount);
        TextState.NativeField13DC=snapshot.Skip13DC;
        if(snapshot.InteractiveMessageWaits824.HasValue)InteractiveMessageWaits=snapshot.InteractiveMessageWaits824.Value;
        if(snapshot.MessageWindowAlpha882.HasValue){MessageWindowAlpha=snapshot.MessageWindowAlpha882.Value;NativeRestoreMessageAlphaKnown882=true;}
        if(snapshot.Host59390_883.HasValue){NativeField59390=snapshot.Host59390_883.Value;NativeRestoreHost59390Known883=true;}
        if(snapshot.Message7207C_884.HasValue&&snapshot.Message73D14_884.HasValue)
        {TextState.SetNativeField7207C(snapshot.Message7207C_884.Value);TextState.NativeField73D14=snapshot.Message73D14_884.Value;NativeRestoreMessageCloseKnown884=true;}
        nativeRestoreMouseCaller886=snapshot.Mouse886;
        if(snapshot.Pointer886.HasValue){InputState.AdoptObservedPointer886(snapshot.Pointer886.Value);NativeRestorePointerKnown886=true;}
        NativeHostFlagsA5198=snapshot.Flags;SetRandomSeed(snapshot.Random);
        nativeInitialRootRun5927C=snapshot.InitialRoot.Value;nativeInitialRootRunKnown=true;
        TimerState.AdoptObservedRestoreOrigin788(snapshot.Time);
        NativeRestoreCallerBound788=true;return device;
    }
    internal void ResetNativeSavedMouse886()
    {
        if(nativeRestoreMouseCaller886==null)return; //No mouse-route grant for older incomplete caller profiles.
        if(NativeRestoreMouseResetKnown886||!NativeRestoreCallerBound788||!NativeSavedSeReloadAttempted729||NativeInitializationInstructions718!=0||FrameCount!=0)
            throw new InvalidOperationException("Load mouse reset requires its once-only post-SE/pre-callback owner.");
        MouseRegionState.ApplyNativeLoadReset886(nativeRestoreMouseCaller886);NativeRestoreMouseResetKnown886=true;
    }
}
}

