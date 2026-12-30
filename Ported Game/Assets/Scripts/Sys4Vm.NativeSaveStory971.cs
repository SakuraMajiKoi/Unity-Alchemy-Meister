#nullable enable
using System;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// 971: a numbered save inside a story. The native writer 40D1E0 stores the same
// packet as elsewhere: contexts 0..cutoff, and for the story its block word, the
// last 0x71 that it executed (41C620 writes 5800C), with the matching bottom-first
// return prefix (40DB30..40DB68). Nothing of the message itself is stored apart from
// its records and the log: a load runs that 0x71 again and shows the message anew.
// Two moments are admitted, the two that the user's 28 original story saves show:
// the right-click menu over a waiting message, and over an authored choice (BUNKI).
// SAVE@3390..343C has its own branch for the second one. Every other moment is
// refused before a draw or a file, and the player is told.
public sealed partial class Sys4Vm
{
    private const int MenuScript971=54,ChoiceScript971=53;
    private Func<int,bool>? saveStoryEvents971; // The scenarios of the event table; null: no story owner.
    // Where the Save side is open: the main screens, and a story, whose moment is checked at the held 19E.
    internal static bool SaveModeOpen971(int mode)=>SaveMenuMode956(mode)||mode==Sys4CanonicalStoryRestoreProfile891.Mode;
    // 973: where the Load side is open. A numbered load replaces every context (40FAA0), so a story needs no moment of its
    // own for it: the running session retires as a whole, after the loaded one has been built and checked beside it.
    internal static bool LoadModeOpen973(int mode)=>SaveModeOpen971(mode);
    internal enum StoryMoment971{None,Message,Choice}
    // Read from the live contexts of the held 19E: SYSTEM4, the scenario, BUNKI at a choice, MENU, SAVE.
    internal StoryMoment971 SaveStoryMoment971()
    {
        if(!_nativeContexts.TryGetValue(1,out var story)||!_nativeContexts.TryGetValue(0,out var root)||root.Resolved.NumericId!=0||
            saveStoryEvents971==null||!saveStoryEvents971(story.Resolved.NumericId))return StoryMoment971.None;
        bool At(int slot,int script)=>_nativeContexts.TryGetValue(slot,out var x)&&x.Resolved.NumericId==script&&x.NativeLoadParent57FEC==slot-1;
        if(_nativeInputSlot==4)return At(2,ChoiceScript971)&&At(3,MenuScript971)&&At(4,Sys4CanonicalSaveListingGuard.Save)?StoryMoment971.Choice:StoryMoment971.None;
        if(_nativeInputSlot!=3||!At(2,MenuScript971)||!At(3,Sys4CanonicalSaveListingGuard.Save))return StoryMoment971.None;
        // The routine of the message window that called MENU returns to the wait that it interrupted (00411390).
        var returns=story.ReturnStack.NativeItems;
        for(int n=story.ReturnStack.Count-1;n>=0;n--)if(story.Resolved.Script.TryGetInstruction(returns[n],out var wait)&&wait.Opcode==0x72)return StoryMoment971.Message;
        return StoryMoment971.None;
    }
    private void RefuseUnprovedStorySave971(Sys4NativeSavePacket947.Frame[] frames,Sys4NativeSaveResources764.Primary[] primary,Sys4NativeSaveResources764.Secondary[] secondary,Action<Sys4NativeSaveField948,string> unproved)
    {
        if(saveMenuSlots956==null||!TryGetGlobalInteger(0,out int mode))return;
        if(mode!=Sys4CanonicalStoryRestoreProfile891.Mode)
        {
            // The load admission (946) loads pictures again for a story only. A story marks its rows with 258
            // and clears them with 259 at its end; Map and Field check the same in 968.
            int left=mode is Sys4CanonicalRestoreModes837.Town or Sys4CanonicalRestoreModes837.Workshop871?Array.FindIndex(secondary,r=>r.Reload):-1;
            if(left>=0)unproved(Sys4NativeSaveField948.SecondaryRows,"picture row "+left+" must be loaded again; loading such a save is not supported yet");
            return;
        }
        const Sys4NativeSaveField948 F=Sys4NativeSaveField948.Frames;
        if(saveCaptureCutoff945!=1)unproved(F,"this story runs above another screen; saving there is not supported yet");
        else if(SaveStoryMoment971()==StoryMoment971.None)unproved(F,"saving in a story is supported at a waiting message and at a choice only");
        else if(frames.Length!=0&&(frames.Length!=2||frames[1].BlockIndex<0||frames[1].ReturnIndices.Length==0))
            unproved(F,"the story has not shown a message yet");
        if(!TryReadSaveCell974(Sys4CanonicalRestoreAction829.ElapsedDays,out int day)||day<0||day>Sys4CanonicalLoadAdmission946.MaximumDay)
            unproved(Sys4NativeSaveField948.Integers,"loading a save from day "+day+" is not supported yet");
        // No original save shows what a running movie leaves in its picture row.
        if(_nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces is {} surfaces)
            for(int n=0;n<Sys4NativeSurfaceGeometryRegistry.SourceCount;n++)
                if(surfaces.TryReadTextSource(n,out var picture)&&picture!=null&&picture.TryReadMovieStatus(out int movie)&&movie!=0)
                {unproved(Sys4NativeSaveField948.SecondaryRows,"a movie is running; saving there is not supported yet");break;}
        int row=Array.FindIndex(primary,r=>r.Reload);
        if(row>=0)unproved(Sys4NativeSaveField948.PrimaryRows,"picture row "+row+" must be loaded again; loading such a save is not supported yet");
    }
}
}
