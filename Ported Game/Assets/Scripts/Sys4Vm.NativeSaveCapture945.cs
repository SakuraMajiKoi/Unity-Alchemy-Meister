#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal const string NativeSaveCaptureLabel945="development-pre-save-capture945";
    private Sys4Script? saveCaptureSource945;
    private int saveCapturePhase945; // 0 absent,1 armed,2 held,3 staged,4 released,5 resumed
    private int saveCaptureFrame945,saveCaptureCutoff945,saveCaptureSlot945,saveCaptureInputSlot945;
    private bool saveCaptureWorkshop945;
    internal int SaveMenuCaptureMode954 {get;private set;}=Kamidori.Runtime.Sys4CanonicalRestoreModes837.Workshop871;
    internal int QuarantinedSaveCopies945 {get;private set;}
    private int SaveCaptureByte945=>saveCaptureWorkshop945?0x33F0:0x12E4;
    private long saveCaptureExecuted945;
    internal bool NativeSaveCapturePending945=>saveCapturePhase945 is 2 or 3;
    internal NativeSaveStage945? LastNativeSaveStage945 {get;private set;}
    private bool ResumeObservedSaveInstruction945()
    {
        if(saveCapturePhase945!=4||!ReferenceEquals(_activeScript,saveCaptureSource945)||_instructionPointer!=SaveCaptureByte945)return false;
        saveCapturePhase945=5;return true; // Attempt/ManagedInstruction already ran before the hold.
    }

    // First admission uses the existing explicitly refused ALLMAP automatic
    // save. Its exact authored contract is validated by681, before attachment.
    // SAVE's screenshot/child path and other19E sites stay unadmitted.
    internal void ArmNativeMapSaveCapture945(Sys4Script source)
    {
        using var lease=EnterOwnerCapture();
        if(saveCapturePhase945!=0||!nativeSaveCandidateIncomplete712||
            !ReferenceEquals(source,developmentMapSaveRefusal681))
            throw new InvalidOperationException("Capture945 requires its fresh restored development Map refusal owner.");
        saveCaptureSource945=source;saveCapturePhase945=1;
    }
    internal void ArmNativeWorkshopSaveCapture945(Sys4Script source,int mode=Kamidori.Runtime.Sys4CanonicalRestoreModes837.Workshop871)
    {
        using var lease=EnterOwnerCapture();
        // Town reaches the same SAVE command through MENU54 (954, explicit opt-in).
        if(mode!=Kamidori.Runtime.Sys4CanonicalRestoreModes837.Workshop871&&
            (mode!=Kamidori.Runtime.Sys4CanonicalRestoreModes837.Town||!TryGetGlobalInteger(0,out int live)||live!=mode))
            throw new InvalidOperationException("Capture945 admits the Save menu only in a restored Workshop or Town.");
        if(saveCapturePhase945!=0||!nativeSaveCandidateIncomplete712||!nativeRestoreCallersStaged815||
            !source.TryGetInstruction(0x33F0,out var i)||i.Opcode!=0x19E||i.ArgumentCount!=2||
            i.Argument(0).Type!=9||i.Argument(0).RawValue!=4||i.Argument(1).Type!=9||i.Argument(1).RawValue!=0x13B)
            throw new InvalidOperationException("Capture945 requires fresh source-authenticated restored Workshop admission.");
        SaveMenuCaptureMode954=mode;saveCaptureSource945=source;saveCaptureWorkshop945=true;saveCapturePhase945=1;
    }
    internal bool OwnsWorkshopSaveCapture945(Sys4Script source)=>saveCaptureWorkshop945&&saveMenuSlots956==null&&saveCapturePhase945==1&&ReferenceEquals(source,saveCaptureSource945);
    private bool KnownSaveSlot945(out int slot)=>saveCaptureWorkshop945?TryGetLocalInteger(0x13B,out slot):TryGetGlobalInteger(0xFD42D,out slot);
    // Quarantine substitution only:195 is the authored fresh black target.
    // Without an attached picture owner955,source framebuffer2 is never read,
    // copied or exported;195 itself is never written. No native32 parity
    // or thumbnail persistence is claimed by this capture-only diagnostic.
    private bool TryQuarantinedSaveCopy945(Sys4Script source,Sys4Instruction i)
    {
        if(!(OwnsWorkshopSaveCapture945(source)||OwnsSaveMenu956(source)&&saveCapturePhase945==1)||i.ByteOffset!=0x2F14||i.Opcode!=0x32||i.ArgumentCount!=10)return false;
        uint[] args={2,195,0,0,1024,576,0,0,384,216};
        for(int n=0;n<args.Length;n++)if(i.Argument(n).Type!=0||i.Argument(n).RawValue!=args[n])return false;
        QuarantinedSaveCopies945++;saveThumbnail955?.CopyScene();return true;
    }
    private Sys4VmTrace? PollNativeSaveCapture945(int executed)
    {
        if(saveCapturePhase945==1&&ReferenceEquals(_activeScript,saveCaptureSource945)&&_instructionPointer==SaveCaptureByte945)
        {
            if(!nativeRestoreCallersStaged815||!TryGetGlobalInteger(0,out int mode)||
                (saveMenuSlots956!=null?!SaveMenuMode956(mode):mode!=(saveCaptureWorkshop945?SaveMenuCaptureMode954:Kamidori.Runtime.Sys4CanonicalRestoreModes837.Map))||
                !KnownSaveSlot945(out saveCaptureSlot945)||
                (saveCaptureWorkshop945?(_activeScriptId!=Kamidori.Runtime.Sys4CanonicalSaveListingGuard.Save||!(saveMenuSlots956?.Invoke(saveCaptureSlot945)??saveCaptureSlot945==0)||QuarantinedSaveCopies945!=1||
                    !TryGetGlobalInteger(0xFD40F,out int saveMode)||saveMode!=0):_activeNativeContextId!=_nativeInputSlot))
                throw new InvalidOperationException("Capture945 requires the authenticated restored19E owner and known slot.");
            saveCaptureCutoff945=NativeSaveBoundary709.RequireCutoff(_nativeInputSlot);
            if(!saveCaptureWorkshop945&&saveCaptureCutoff945!=_nativeInputSlot)
                throw new InvalidOperationException("Capture945 live child/cutoff projection is not yet admitted.");
            saveCaptureInputSlot945=_nativeInputSlot;
            saveCaptureFrame945=FrameCount;saveCaptureExecuted945=_cumulativeExecuted;saveCapturePhase945=2;
        }
        if(!NativeSaveCapturePending945)return null;
        var trace=Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,0x19E,_instructionPointer,NativeSaveCaptureLabel945);
        // Continue the same host pass after release, exactly as a bounded
        // interpreter chunk: no additional manager/input/audio/clock poll.
        _nativeInstructionBudgetContinuation=true;
        return trace;
    }
    private void RequireNativeSaveCaptureHeld945()
    {
        if(!NativeSaveCapturePending945||!ReferenceEquals(_activeScript,saveCaptureSource945)||_instructionPointer!=SaveCaptureByte945||
            _cumulativeExecuted!=saveCaptureExecuted945||_nativeInputSlot!=saveCaptureInputSlot945||FrameCount!=saveCaptureFrame945||
            NativeSaveBoundary709.RequireCutoff(_nativeInputSlot)!=saveCaptureCutoff945||
            !KnownSaveSlot945(out int slot)||slot!=saveCaptureSlot945||
            NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||RenderState.AtomicUpdateDepth!=0||NativeHostField635D8!=0)
            throw new InvalidOperationException("Capture945 requires the unchanged paused command and no pending host work.");
    }
    internal NativeSaveStage945 StageNativeSaveCapture945(Sys4ValueOwnerCheckpoint.Limits limits)
    {
        using var lease=EnterOwnerCapture();
        RequireNativeSaveCaptureHeld945();
        if(saveCapturePhase945!=2||limits==null||saveMenuSlots956!=null)throw new InvalidOperationException("Capture945 staging is one-shot.");
        var frames=CollectNativeFrames945(saveCaptureCutoff945,saveCaptureWorkshop945);
        var graph=Sys4ValueOwnerCutoff945.Project(CollectValueOwnerGraph945(limits),saveCaptureCutoff945,saveCaptureWorkshop945?frames[saveCaptureCutoff945].ReturnIndices.Length:(int?)null);
        using var packet=new MemoryStream();
        using(var writer=new BinaryWriter(packet,System.Text.Encoding.UTF8,true))Sys4ValueOwnerCheckpoint.Write(writer,graph,limits);
        RequireNativeSaveCaptureHeld945();
        var result=new NativeSaveStage945(packet.ToArray(),frames,saveCaptureCutoff945,saveCaptureSlot945,saveCaptureFrame945);
        LastNativeSaveStage945=result;saveCapturePhase945=3;return result;
    }
    internal void ReleaseNativeSaveCapture945(NativeSaveStage945 staged)
    {
        using var lease=EnterOwnerCapture();RequireNativeSaveCaptureHeld945();
        if(saveCaptureWorkshop945||saveMenuSlots956!=null||saveCapturePhase945!=3||!ReferenceEquals(staged,LastNativeSaveStage945))
            throw new InvalidOperationException("Capture945 release requires this owner's completed stage.");
        // Release grants only the pre-existing681 development refusal. It
        // never dispatches a writer or reports successful saving to the game.
        saveCapturePhase945=4;
    }
    internal sealed class NativeSaveStage945
    {
        private readonly byte[] values;
        internal readonly Sys4NativeSaveSlot710.Frame[] Frames;
        internal readonly int Cutoff,Slot,Frame;
        internal string ValuesSha256 {get;}
        internal int ValueBytes=>values.Length;
        internal NativeSaveStage945(byte[] valueBytes,Sys4NativeSaveSlot710.Frame[] frames,int cutoff,int slot,int frame)
        {values=valueBytes;Frames=frames;Cutoff=cutoff;Slot=slot;Frame=frame;
         using var hash=SHA256.Create();ValuesSha256=BitConverter.ToString(hash.ComputeHash(values)).Replace("-","").ToLowerInvariant();}
        internal byte[] CopyValuesForVerification()=>(byte[])values.Clone();
        internal void RequireCompletePacket()=>throw new InvalidOperationException("Capture945 is a value/frame subset;complete native packet and runtime reconstruction remain unverified. No writer permission.");
    }
}
}
