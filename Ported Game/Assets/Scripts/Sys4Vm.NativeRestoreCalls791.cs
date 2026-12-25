#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private sealed class RestoreAuxiliary791
    {
        internal readonly Sys4NativeContext Context;
        internal readonly Sys4ExternalFrame Caller;
        internal readonly int Slot;
        internal readonly Sys4NativeLocalBanks714 Locals;
        internal readonly bool HostCallback;
        internal RestoreAuxiliary791(Sys4NativeContext context,Sys4ExternalFrame caller,int slot,Sys4NativeLocalBanks714 locals,bool hostCallback=false)
        {Context=context;Caller=caller;Slot=slot;Locals=locals;HostCallback=hostCallback;}
    }
    private readonly Stack<RestoreAuxiliary791> restoreAuxiliary791=new();
    internal int NativeRestoreAuxiliaryDepth791=>restoreAuxiliary791.Count;
    internal int NativeRestoreAuxiliaryReturns793{get;private set;}
    private bool NativeRestoreAuxiliaryActive791()
    {
        if(restoreAuxiliary791.Count==0)return false;
        if(NativeSavedCallbackStaged717||!nativeSavedActivation717.HasValue||PendingNativeLoad713==null||
            !PendingNativeLoad713.IsCurrentActivation(nativeSavedActivation717.Value)||_externalFrames.Count!=restoreAuxiliary791.Count)
            return false;
        var top=restoreAuxiliary791.Peek();
        if(_nativeInputSlot!=top.Slot||_activeNativeContextId!=top.Slot||!_nativeContexts.TryGetValue(top.Slot,out var active)||
            !ReferenceEquals(active,top.Context))return false;
        // 963: asked several times for each source instruction; both stacks are walked from the top without copying them.
        var frames=_externalFrames.GetEnumerator();Sys4ExternalFrame root=null!;
        foreach(var link in restoreAuxiliary791)
        {
            if(!frames.MoveNext())return false;root=frames.Current;
            if(!ReferenceEquals(root,link.Caller)||root.IsNativeHostCallback!=link.HostCallback||root.IsNativeActivation)return false;
        }
        var activation=nativeSavedActivation717.Value;
        return root.NativeContextId==activation.Slot&&root.NativeInputSlot==activation.Slot&&
            ReferenceEquals(root.LocalIntegers,activation.Frame.Owner.LocalIntegers)&&
            ReferenceEquals(root.ReturnStack,activation.Frame.Owner.Returns)&&ReferenceEquals(root.EntryControlState,activation.Frame.LocalBanks714!.Entry);
    }
    internal Sys4NativeInitializationResult718 RunNativeRestoreCalls791(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,int instructionLimit,int maximumEraseSpan)
    {
        RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(preparation==null||!ReferenceEquals(preparation.Candidate,this))throw new InvalidOperationException("Foreign auxiliary preparation.");
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreShared790(session,instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(prior.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&prior.Opcode==0x143)
            {
                var append=RunNativeRestoreAppend802(preparation,instructionLimit-executed);executed+=append.Executed;
                if(append.Executed==0||append.Stop!=Sys4NativeInitializationStop718.Budget)return Stop(append.Stop,append.Opcode);
                continue;
            }
            if(prior.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&prior.Opcode==6)
            {
                var preload=RunNativeRestorePreload797(preparation,instructionLimit-executed);executed+=preload.Executed;
                if(preload.Executed==0||preload.Stop!=Sys4NativeInitializationStop718.Budget)return Stop(preload.Stop,preload.Opcode);
                continue;
            }
            if(prior.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&prior.Opcode is 0x192 or 0x61 or 0x63 or 0x12c or 0x1b0 or 0x64 or 0x6c or 0x2de or 0x1a5 or 0x1a6 or 0x1cb or 0x135 or 0x136 or 0x13f or 0x12f or 0x2d8)
            {
                var prepared=RunNativeRestoreMemory792(instructionLimit-executed,maximumEraseSpan);
                executed+=prepared.Executed;
                if(prepared.Executed==0||prepared.Stop!=Sys4NativeInitializationStop718.Budget)return Stop(prepared.Stop,prepared.Opcode);
                continue;
            }
            bool returning=prior.Stop==Sys4NativeInitializationStop718.ReturnBoundary&&NativeRestoreAuxiliaryActive791();
            if(!returning&&(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||prior.Opcode!=3))return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];
            if(returning)
            {
                if(at.ArgumentCount!=0)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                try
                {
                    var top=restoreAuxiliary791.Peek();
                    RestoreExternalCaller(); // Same native parent/input disposal/caller alias service as ordinary opcode2.
                    if(!top.HostCallback)_nativeContexts.Remove(top.Slot);
                    restoreAuxiliary791.Pop();
                    if(top.HostCallback)CompleteNativeRestoreHostReturn802();
                    NativeRestoreAuxiliaryReturns793++;
                    executed++;NativeInitializationInstructions718++;
                }
                catch{FaultNativeRestoreConstruction790();throw;}
                continue;
            }
            if(NativeSavedCallbackStaged717||!NativeRestoreCallbackReturned787||_nativeInputSlot>=39||at.ArgumentCount!=1||
                !KnownScalarRead718(at.Argument(0),out int id))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            int next=checked(at.ByteOffset+12),slot=_nativeInputSlot+1;
            if(!_instructionsByOffset.ContainsKey(next)||_nativeContexts.ContainsKey(slot))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            try
            {
                var source=preparation.PrepareAuxiliary791(id);var locals=source.CreateLocals();
                session.Fonts?.PrepareRestoreQueries793(this,source.Resolved.Script);
                var parent=_nativeContexts[_nativeInputSlot];
                var integers=new Sys4IntegerCells();integers.FillRange(0,locals.Count(0),0);
                var context=new Sys4NativeContext(source.Resolved){NativeLoadParent57FEC=_nativeInputSlot,NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1,
                    LocalIntegers=integers,LocalFloats=locals.Floats,LocalIntegerPointers=locals.IntegerPointers,LocalStrings=locals.Strings,
                    LocalStringPointers=locals.StringPointers,EntryControlState=locals.Entry,SavedResumeByte717=Sys4Header.Size};
                // All source/local preparation precedes caller publication. No
                // live VFS resolver remains inside the canonical call service.
                var previousResolver=ExternalScriptResolver;
                try
                {
                    ExternalScriptResolver=requested=>requested==id?source.Resolved:throw new InvalidOperationException("Unprepared auxiliary source.");
                    EntryControlState.SetProgress(3);
                    if(!TryCallScript(at,out int? entry,out var error)||entry!=Sys4Header.Size||_nativeInputSlot!=slot)
                        throw new InvalidOperationException("Restored call-script refused: "+error);
                }
                finally{ExternalScriptResolver=previousResolver;}
                parent.SavedResumeByte717=next;parent.SavedCodeWord58010716=(next-Sys4Header.Size)/4;
                _nativeContexts.Add(slot,context);_activeNativeContextId=slot;
                _activeScript=context.Resolved.Script;_instructionsByOffset=context.Instructions;
                _returnStack=context.ReturnStack;_localIntegers=context.LocalIntegers;_localFloats=context.LocalFloats;
                _localIntegerPointers=context.LocalIntegerPointers;_localStrings=context.LocalStrings;_localStringPointers=context.LocalStringPointers;
                EntryControlState=context.EntryControlState;_instructionPointer=Sys4Header.Size;
                restoreAuxiliary791.Push(new RestoreAuxiliary791(context,_externalFrames.Peek(),slot,locals));
                executed++;NativeInitializationInstructions718++;
            }
            catch{FaultNativeRestoreConstruction790();throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
