#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Native3.20 only: 40FAA0 staging -> callback return418360 ->40F0C0
// fresh source entry -> authored0xAE/416F10. This is a prepared control owner,
// not a VM executor or a session-adoption permit. The host must join source,
// local/frame/input/entry/resource/clock/audio owners before connecting it.
internal sealed class Sys4NativeLoadSequence713
{
    internal enum Phase { Prepared, Callback, InitializingFrame, Complete }
    internal sealed class PreparedFrame
    {
        internal readonly Sys4NativeFrameOwner711 Owner;
        internal readonly Sys4NativeInstructionBoundaries711 Boundaries;
        internal readonly uint? BlockWord,CodeWord;
        internal readonly Sys4NativeLocalBanks714? LocalBanks714;
        internal PreparedFrame(Sys4NativeSaveSlot710.Frame saved,ReadOnlySpan<byte> source,
            Sys4NativeInstructionBoundaries711 boundaries,int maximumLocalCells,bool includeLocalBanks714=false)
        {
            // Validate the aggregate native bank/shadow budget before allocating
            // the integer owner. Existing713 subset keeps its original contract.
            if(includeLocalBanks714)LocalBanks714=Sys4NativeLocalBanks714.Create(source,boundaries,maximumLocalCells);
            Owner=Sys4NativeFrameOwner711.Create(saved,source,boundaries,maximumLocalCells);
            var targets=Sys4NativeSaveFrame710.Resolve(saved,source);
            BlockWord=targets.BlockWord;CodeWord=targets.CodeWord;Boundaries=boundaries;
            if(!boundaries.Contains(0))throw new InvalidDataException("Native load source has no entry instruction.");
        }
    }
    internal readonly struct Activation
    {
        internal readonly int Slot,Parent;
        internal readonly PreparedFrame Frame;
        // Source code begins at SYS4 header0x3C. Never saved-PC shortcut.
        internal int EntryByte=>0x3c;
        internal Activation(int slot,int parent,PreparedFrame frame){Slot=slot;Parent=parent;Frame=frame;}
    }
    internal readonly struct MarkerResult
    {
        internal readonly int Slot,ResumeByte,Progress;
        internal readonly uint? UpdatedBlockWord,UpdatedCodeWord;
        internal readonly Activation? Next;
        internal MarkerResult(int slot,int resume,int progress,uint? block,uint? code,Activation? next)
        {Slot=slot;ResumeByte=resume;Progress=progress;UpdatedBlockWord=block;UpdatedCodeWord=code;Next=next;}
    }
    private readonly PreparedFrame[] frames;
    internal readonly int Cutoff,CutoffParent;
    internal Phase CurrentPhase {get;private set;}=Phase.Prepared;
    internal int SelectedSlot {get;private set;}
    // Null means not supplied by native startup/callback yet; no guessed parent.
    internal int? StagingParent {get;private set;}
    internal bool Pending=>CurrentPhase!=Phase.Complete;
    // Models the native write event only, not a guessed initial59398 value.
    internal bool CompletionWrite59398 {get;private set;}
    private Sys4NativeLoadSequence713(int cutoff,int parent,PreparedFrame[] prepared)
    {Cutoff=cutoff;CutoffParent=parent;frames=prepared;}

    // Caller must enforce content admission before source resolution. Every
    // frame is source-bound and budget-checked before publishing the sequence.
    internal static Sys4NativeLoadSequence713 Prepare(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve,
        int maximumLocalCells,bool includeLocalBanks714=false)
    {
        admission.RequireSlot(slot);
        if(resolve==null)throw new ArgumentNullException(nameof(resolve));
        //714 caps the entire slot before any frame value owners are allocated.
        // All source admission/identity checks also precede owner publication.
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)[]? admitted=null;
        if(includeLocalBanks714)
        {
            admitted=new (ReadOnlyMemory<byte>,Sys4NativeInstructionBoundaries711)[slot.Frames.Length];
            long totalWords=0;
            for(int n=0;n<admitted.Length;n++)
            {
                admitted[n]=resolve(slot.Frames[n].ScriptId);
                totalWords+=Sys4NativeLocalBanks714.MeasureNativeWords(admitted[n].Source.Span,admitted[n].Boundaries,maximumLocalCells);
                if(totalWords>maximumLocalCells)throw new InvalidDataException("Native saved sequence local banks/shadows exceed caller budget.");
            }
        }
        var fresh=new PreparedFrame[slot.Frames.Length];
        for(int n=0;n<fresh.Length;n++)
        {
            var source=admitted==null?resolve(slot.Frames[n].ScriptId):admitted[n];
            fresh[n]=new PreparedFrame(slot.Frames[n],source.Source.Span,source.Boundaries,maximumLocalCells,includeLocalBanks714);
        }
        return new Sys4NativeLoadSequence713(slot.Cutoff,slot.CutoffParent,fresh);
    }
    internal void BeginCallback()
    {
        Require(Phase.Prepared);SelectedSlot=0;StagingParent=-11;CurrentPhase=Phase.Callback;
    }
    internal Activation ReturnFromCallback(int nativeParent)
    {
        var next=PreviewCallbackReturn717(nativeParent);return Activate(next.Slot,next.Parent);
    }
    internal Activation PreviewCallbackReturn717(int nativeParent)
    {
        Require(Phase.Callback);
        if(nativeParent!=-11)throw new InvalidDataException("Native load callback return requires parent-11.");
        return new Activation(0,-1,frames[0]);
    }
    internal Activation BeginWithoutCallback(int existingStagingParent)
    {
        //40FAA0's absent-callback branch preserves caller staging parent.
        Require(Phase.Prepared);return Activate(0,existingStagingParent);
    }
    private Activation Activate(int slot,int parent)
    {
        SelectedSlot=slot;StagingParent=parent;CurrentPhase=Phase.InitializingFrame;
        return new Activation(slot,parent,frames[slot]);
    }
    internal bool IsCurrentActivation(Activation activation)=>CurrentPhase==Phase.InitializingFrame&&
        activation.Slot==SelectedSlot&&activation.Parent==StagingParent&&ReferenceEquals(activation.Frame,frames[SelectedSlot]);
    internal MarkerResult ResumeAtMarker(int currentSlot,int continuationByte)
    {
        var result=PreviewMarker717(currentSlot,continuationByte);
        if(result.Next.HasValue)Activate(result.Next.Value.Slot,result.Next.Value.Parent);
        else
        {
            SelectedSlot=Cutoff;StagingParent=CutoffParent;CurrentPhase=Phase.Complete;
            CompletionWrite59398=true;
        }
        return result;
    }
    internal MarkerResult PreviewMarker717(int currentSlot,int continuationByte)
    {
        Require(Phase.InitializingFrame);
        if(currentSlot!=SelectedSlot)throw new InvalidDataException("Native load marker is not in selected frame.");
        var frame=frames[currentSlot];
        if(continuationByte<0x3c||(continuationByte-0x3c)%4!=0||
            !frame.Boundaries.Contains((uint)((continuationByte-0x3c)/4)))
            throw new InvalidDataException("Native load continuation is not an instruction boundary.");
        //416F20 writes1, then format3 first tests93824 (code), else93820
        // (block). Neither valid retains the caller's current continuation.
        int progress=1,resume=continuationByte;uint? block=null,code=null;
        if(frame.CodeWord.HasValue){code=frame.CodeWord;resume=ToByte(code.Value);progress=3;}
        else if(frame.BlockWord.HasValue){block=frame.BlockWord;resume=ToByte(block.Value);progress=0;}
        Activation? next=currentSlot==Cutoff?null:new Activation(currentSlot+1,currentSlot,frames[currentSlot+1]);
        return new MarkerResult(currentSlot,resume,progress,block,code,next);
    }
    private static int ToByte(uint word)=>checked((int)(0x3cL+(long)word*4));
    private void Require(Phase phase)
    {if(CurrentPhase!=phase)throw new InvalidOperationException("Native load sequence phase does not admit this transition.");}
}
}
