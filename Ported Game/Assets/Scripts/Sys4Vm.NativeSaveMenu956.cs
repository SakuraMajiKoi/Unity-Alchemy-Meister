#nullable enable
using System;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// The authored Save menu with a real writer. It uses the held 19E command and
// the scene copy of 945/955, but it returns a result to the script and arms
// itself again, so one session can save any number of times. An arm made by
// ArmNativeWorkshopSaveCapture945 or ArmNativeMapSaveCapture945 is unchanged.
public sealed partial class Sys4Vm
{
    private Func<int,bool>? saveMenuSlots956; // Not null: this save menu belongs to 956.
    private int saveMenuResult956,savedSlot956=-1,savedPicture956;
    internal int NativeSaveCompletions956 {get;private set;}
    internal int NativeSavePictureResults956 {get;private set;}
    internal bool OwnsSaveMenu956(Sys4Script source)=>saveMenuSlots956!=null&&ReferenceEquals(source,saveCaptureSource945);
    // SAVE writes the slot labels only after a successful 19E; until then the
    // effects behind SAVE@34C0 are refused.
    internal bool SavedSlot956(int slot)=>savedSlot956>=0&&savedSlot956==slot;
    internal static bool SaveMenuMode956(int mode)=>mode is Sys4CanonicalRestoreModes837.Town or Sys4CanonicalRestoreModes837.Workshop871;

    internal void ArmNativeSaveMenu956(Sys4Script source,Func<int,bool> admitsSlot)
    {
        if(source==null||admitsSlot==null)throw new ArgumentNullException();
        using var lease=EnterOwnerCapture();
        bool Is(Sys4Instruction i,int n,uint type,uint value)=>i.Argument(n).Type==type&&i.Argument(n).RawValue==value;
        // Only a restored session: a new game has no proved save boundary here.
        if(saveCapturePhase945!=0||!nativeSaveCandidateIncomplete712||!nativeRestoreCallersStaged815||
            !source.TryGetInstruction(0x33F0,out var save)||save.Opcode!=0x19E||save.ArgumentCount!=2||!Is(save,0,9,4)||!Is(save,1,9,0x13B)||
            !source.TryGetInstruction(0x34C0,out var picture)||picture.Opcode!=0x1AE||picture.ArgumentCount!=3||!Is(picture,0,9,4)||!Is(picture,1,9,0x13B)||!Is(picture,2,0,195))
            throw new InvalidOperationException("Save956 requires a restored session and its source-authenticated SAVE script.");
        saveMenuSlots956=admitsSlot;saveCaptureSource945=source;saveCaptureWorkshop945=true;saveCapturePhase945=1;
    }
    // Between two passes, while 19E is held. The next pass executes the held
    // command with this result; the script then continues as authored.
    // Native 40D1E0: 0 after the numbered file was written, otherwise 4.
    // picture is the later result of 1AE for the same slot.
    internal void CompleteNativeSaveMenu956(int result,int picture)
    {
        if(result is not(0 or 4)||picture is not(0 or 1 or 2))throw new ArgumentOutOfRangeException(nameof(result));
        using var lease=EnterOwnerCapture();RequireNativeSaveCaptureHeld945();
        if(saveMenuSlots956==null||saveCapturePhase945!=2)throw new InvalidOperationException("Save956 completes only its own held command.");
        saveMenuResult956=result;savedPicture956=picture;saveCapturePhase945=4;
        QuarantinedSaveCopies945=0;saveThumbnail955=null; // The next save gets its own picture owner.
    }
    private bool TryNativeSaveMenuResult956(Sys4Instruction i,out string? error)
    {
        error=null;
        if(i.Opcode==0x19E)
        {
            if(i.ByteOffset!=0x33F0||saveCapturePhase945!=5){error="Save956 command without its completed save";return false;}
            EntryControlState.SetProgress(5);
            int slot=Read(i.Argument(1),out error);if(error!=null)return false;
            if(!TryWrite(i.Argument(0),saveMenuResult956,ref error))return false;
            savedSlot956=saveMenuResult956==0?slot:-1;saveCapturePhase945=1;NativeSaveCompletions956++;return true;
        }
        // 1AE@34C0 is the picture command of the slot that 19E just wrote. The
        // store has already published that picture, so nothing is written again.
        if(i.ByteOffset!=0x34C0){error="Save956 picture command outside its authored site";return false;}
        EntryControlState.SetProgress(7);
        int saved=Read(i.Argument(1),out error);if(error!=null)return false;
        if(!SavedSlot956(saved)){error="Save956 picture command without its saved slot";return false;}
        if(!TryWrite(i.Argument(0),savedPicture956,ref error))return false;
        NativeSavePictureResults956++;return true;
    }
}
}
