#nullable enable
using System;
using System.Linq;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal sealed class CurrentSaveCensus943
    {
        internal readonly int? Source,ActiveContext,Cutoff;
        internal readonly int InstructionByte,InputSlot,ExternalCallers,Callbacks,AtomicDepth,HostWork;
        internal readonly bool CutoffKnown,CallbackActive;
        internal readonly Context943[] Contexts;
        internal CurrentSaveCensus943(int? source,int? active,int instruction,int slot,int? cutoff,bool known,int callers,int callbacks,bool callbackActive,int atomic,int work,Context943[] contexts)
        {Source=source;ActiveContext=active;InstructionByte=instruction;InputSlot=slot;Cutoff=cutoff;CutoffKnown=known;ExternalCallers=callers;Callbacks=callbacks;CallbackActive=callbackActive;AtomicDepth=atomic;HostWork=work;Contexts=contexts;}
    }
    internal readonly struct Context943
    {
        internal readonly int Slot,Source,ImportedCodeWord,ImportedResumeByte,Parent,Progress,Returns;
        internal readonly bool ActiveValueAliases;
        internal Context943(int slot,int source,int code,int resume,int parent,int progress,int returns,bool aliases)
        {Slot=slot;Source=source;ImportedCodeWord=code;ImportedResumeByte=resume;Parent=parent;Progress=progress;Returns=returns;ActiveValueAliases=aliases;}
    }
    // Numeric audit only, outside execution/pins. Imported code/resume metadata
    // is labelled explicitly: it is not asserted to be a current writer PC.
    // An authored cutoff alone never creates a save/adoption permission.
    internal CurrentSaveCensus943 InspectCurrentSaveCensus943()
    {
        using var capture=EnterOwnerCapture();
        int? cutoff=NativeSaveBoundary709.Known?NativeSaveBoundary709.RequireCutoff(_nativeInputSlot):null;
        var contexts=_nativeContexts.OrderBy(p=>p.Key).Select(p=>new Context943(p.Key,p.Value.Resolved.NumericId,
            p.Value.SavedCodeWord58010716,p.Value.SavedResumeByte717,p.Value.NativeLoadParent57FEC,p.Value.EntryControlState.Progress,p.Value.ReturnStack.Count,
            p.Key==_activeNativeContextId&&ReferenceEquals(_localIntegers,p.Value.LocalIntegers)&&ReferenceEquals(_localFloats,p.Value.LocalFloats)&&
            ReferenceEquals(_localStrings,p.Value.LocalStrings)&&ReferenceEquals(_localIntegerPointers,p.Value.LocalIntegerPointers)&&
            ReferenceEquals(_localStringPointers,p.Value.LocalStringPointers)&&ReferenceEquals(_returnStack,p.Value.ReturnStack)&&ReferenceEquals(EntryControlState,p.Value.EntryControlState))).ToArray();
        return new CurrentSaveCensus943(_activeScriptId,_activeNativeContextId,_instructionPointer,_nativeInputSlot,cutoff,NativeSaveBoundary709.Known,
            _externalFrames.Count,NativeHostCallbackQueueCount,NativeHostCallbackActive,RenderState.AtomicUpdateDepth,NativeHostField635D8,contexts);
    }
}
}
