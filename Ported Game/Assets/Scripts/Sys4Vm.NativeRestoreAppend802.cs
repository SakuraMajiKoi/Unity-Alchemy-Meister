#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreIdleCallbacksKnown802;
    private Dictionary<int,Sys4NativeAuxiliarySource791>? nativeRestoreAppendSources802;
    private Func<int,Sys4ResolvedScript>? nativeRestorePreviousResolver802;
    private Sys4NativeInitializationResult718 RunNativeRestoreAppend802(Sys4NativeLoadPreparation733 preparation,int instructions)
    {
        var at=_instructionsByOffset![_instructionPointer];
        Sys4NativeInitializationResult718 Refuse(Sys4NativeInitializationStop718 stop)=>new(stop,0,_instructionPointer,at.Opcode);
        if(instructions==0)return Refuse(Sys4NativeInitializationStop718.Budget);
        if(at.ArgumentCount!=0)return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        if(!nativeRestoreIdleCallbacksKnown802||NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||NativeHostField635D8!=0||
            nativeRestoreAppendSources802!=null||NativeMountedAppendNamespaces==null)
            return Refuse(Sys4NativeInitializationStop718.UnadmittedConfiguration);
        int next=checked(at.ByteOffset+4);
        if(!_instructionsByOffset.ContainsKey(next))return Refuse(Sys4NativeInitializationStop718.UnadmittedContinuation);
        try
        {
            var sources=new Dictionary<int,Sys4NativeAuxiliarySource791>();
            foreach(int selector in NativeMountedAppendNamespaces())
            {
                if(selector is <1 or >=128)throw new InvalidOperationException("Unsupported native append selector.");
                int id=selector<<24;sources.Add(id,preparation.PrepareRuntimeSupport797(id));
            }
            var parent=_nativeContexts[_nativeInputSlot];
            nativeRestoreAppendSources802=sources;nativeRestorePreviousResolver802=ExternalScriptResolver;
            ExternalScriptResolver=id=>sources.TryGetValue(id,out var source)?source.Resolved:
                throw new InvalidOperationException("Append callback source outside prepared closure.");
            if(!TryNativeAppendLaunchQueue(at,out _,out var error))throw new InvalidOperationException("Admitted append launch refused: "+error);
            parent.SavedResumeByte717=next;
            if(NativeHostCallbackActive)InstallNativeRestoreHost802();else CompleteNativeRestoreHostReturn802();
            NativeInitializationInstructions718++;
            return new Sys4NativeInitializationResult718(Sys4NativeInitializationStop718.Budget,1,_instructionPointer,_instructionsByOffset![_instructionPointer].Opcode);
        }
        catch{FaultNativeRestoreConstruction790();throw;}
    }
    private void InstallNativeRestoreHost802()
    {
        if(!NativeHostCallbackActive||_nativeInputSlot!=37||_activeScriptId is not int id||nativeRestoreAppendSources802==null||
            !nativeRestoreAppendSources802.TryGetValue(id,out var source)||_externalFrames.Count==0||!_externalFrames.Peek().IsNativeHostCallback)
            throw new InvalidOperationException("Append continuation requires its exact positive callback source/frame.");
        var local=source.CreateLocals();var integers=new Sys4IntegerCells();integers.FillRange(0,local.Count(0),0);
        var context=new Sys4NativeContext(source.Resolved){NativeLoadParent57FEC=-10,NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1,
            LocalIntegers=integers,LocalFloats=local.Floats,LocalIntegerPointers=local.IntegerPointers,LocalStrings=local.Strings,
            LocalStringPointers=local.StringPointers,EntryControlState=local.Entry,SavedResumeByte717=Sys4Header.Size};
        _nativeContexts[37]=context;_activeNativeContextId=37;_activeScript=context.Resolved.Script;_instructionsByOffset=context.Instructions;
        _returnStack=context.ReturnStack;_localIntegers=context.LocalIntegers;_localFloats=context.LocalFloats;
        _localIntegerPointers=context.LocalIntegerPointers;_localStrings=context.LocalStrings;_localStringPointers=context.LocalStringPointers;
        EntryControlState=context.EntryControlState;_instructionPointer=Sys4Header.Size;
        restoreAuxiliary791.Push(new RestoreAuxiliary791(context,_externalFrames.Peek(),37,local,true));
    }
    private void CompleteNativeRestoreHostReturn802()
    {
        if(nativeRestoreAppendSources802==null)throw new InvalidOperationException("Foreign restored host callback return.");
        if(NativeHostCallbackActive){InstallNativeRestoreHost802();return;}
        if(NativeHostCallbackQueueCount!=0)throw new InvalidOperationException("Restored append callback queue did not drain.");
        // The last slot37 remains retained, as in the canonical -10 return.
        ExternalScriptResolver=nativeRestorePreviousResolver802;nativeRestorePreviousResolver802=null;nativeRestoreAppendSources802=null;
    }
}
}
