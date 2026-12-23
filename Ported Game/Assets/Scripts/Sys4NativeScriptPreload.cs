#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeScriptLoadGuard
{
    private readonly uint key,encodedZero;
    private readonly Func<int>? debugger;
    internal Sys4NativeScriptLoadGuard(uint key,uint encodedZero,Func<int>? debugger)
    {this.key=key;this.encodedZero=encodedZero;this.debugger=debugger;}
    internal Sys4NativeScriptLoadGuard(Sys4NativeConstructorRandom constructor,Func<int>? debugger)
        :this(constructor.Key593AC,constructor.EncodedZero593B0,debugger){}
    internal bool Check()=>!(debugger!=null&&debugger()!=0)&&key!=0&&((encodedZero<<11)|(encodedZero>>21))==key;
    //Owned process/System32 query only; no original process or code executes.
    [DllImport("kernel32.dll",EntryPoint="IsDebuggerPresent")]
    internal static extern int ReadOwnDebuggerPresence();
}
public sealed partial class Sys4Vm
{
    private Sys4NativeScriptLoadGuard? nativeScriptLoadGuard;
    private readonly Dictionary<(int Slot,int Resource),Queue<Sys4NativeContext>> nativePreloadOccurrences=new();
    internal int NativePreloadCount {get;private set;}
    internal void AttachNativeScriptPreloader(Sys4NativeScriptLoadGuard guard)
    {
        if(guard==null||nativeScriptLoadGuard!=null||_nativeInputCallbacks==null||_nativeRangeRenderPass==null||_externalFrames.Count!=0||_activeNativeContextId.HasValue)
            throw new InvalidOperationException("Native preload requires pristine same-VM startup/input/presentation ownership");
        nativeScriptLoadGuard=guard;_nativeContexts.EnsureCapacity(Sys4NativeInputCallbacks.ContextCount);
    }
    internal void PrepareNativeScriptPreload(int slot,Sys4ResolvedScript resolved)
    {
        if(nativeScriptLoadGuard==null||NativePreloadCount!=0||(uint)slot>=40||resolved==null||_externalFrames.Count!=0)
            throw new InvalidOperationException("Native context preload requires valid cold allocation occurrence");
        var key=(slot,resolved.NumericId);
        if(!nativePreloadOccurrences.TryGetValue(key,out var pool))nativePreloadOccurrences.Add(key,pool=new Queue<Sys4NativeContext>());
        pool.Enqueue(new Sys4NativeContext(resolved));
    }
    internal bool TryReadPreloadedContext(int slot,out int resource,out int parent,out int progress,out int restoreFlag,out int firstHistory,out int lastHistory)
    {
        resource=parent=progress=restoreFlag=firstHistory=lastHistory=0;
        if(!_nativeContexts.TryGetValue(slot,out var context)||!context.NativePreloaded)return false;
        resource=context.Resolved.NumericId;parent=context.NativeLoadParent57FEC;progress=context.EntryControlState.Progress;
        restoreFlag=context.NativeRestoreFlag59524;firstHistory=context.NativeFirstHistory71F30;lastHistory=context.NativeLastHistory71FD0;return true;
    }
    internal bool TryReadPreloadedLocalInteger(int slot,uint index,out int value)
    {
        value=0;return _nativeContexts.TryGetValue(slot,out var context)&&context.NativePreloaded&&context.LocalIntegers.TryGetValue(index,out value);
    }
    private bool TryNativePreloadScript(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=2){error="Native preload expects two arguments";return false;}
        EntryControlState.SetProgress(5);
        if(!nativeScriptLoadGuard!.Check()){error="Native script preload guard rejected (exception0)";return false;}
        var resource=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var slot=Read(instruction.Argument(1),out error);if(error!=null)return false;
        return TryConsumeNativePreload798(resource,slot,out error);
    }
    private bool TryConsumeNativePreload798(int resource,int slot,out string? error)
    {
        error=null;
        if(slot>=40){error="Native script preload context exceeds39 (10001); failed selected-context state unrecovered";return false;}
        //Negative unchecked writes, active slot replacement and failed loads
        //need their native partial-state/error owners; retain honest stop.
        if(slot<0||slot==_nativeInputSlot)return false;
        foreach(var frame in _externalFrames)if(frame.NativeInputSlot==slot)return false;
        if(!nativePreloadOccurrences.TryGetValue((slot,resource),out var pool)||pool.Count==0)return false;
        var context=pool.Dequeue();MarkNativeResourceOpen952(resource);
        DisposeNativeContextRecord(slot); //40E6B0 ->40E380.
        context.NativePreloaded=true;context.NativeLoadParent57FEC=_nativeInputSlot;
        context.NativeRestoreFlag59524=0;context.NativeFirstHistory71F30=-1;context.NativeLastHistory71FD0=-1;
        context.EntryControlState.SetProgress(0);_nativeContexts[slot]=context;NativePreloadCount++;
        return true;
    }
}
}
