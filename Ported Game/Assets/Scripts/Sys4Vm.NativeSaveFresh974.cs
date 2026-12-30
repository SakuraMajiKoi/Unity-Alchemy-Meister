#nullable enable
using System;

namespace Kamidori.Scripting
{
// 974: numbered saves of a session that the player started with START on the Title. No save was loaded, so each value that a
// restored session has from its file has its native producer here:
// - Bank cells that no script wrote. 00409D50 (process start, 0040A382..0040A422) sets all of bank 0 to the encoded zero
//   (VM+593B0), clears banks 1, 3, 4 and 5 and constructs the strings of bank 2 empty; opcode 009 (00423B90, 00423BF0..00423CF4)
//   does the same before 0040E6B0 loads the root script. An unwritten cell of this VM is therefore a proved zero.
// - The context of the root script, slot 0: 0040E6B0 gets script id 0 (0048FD35, 00423EB0), and no slot is below it (parent -1).
// - Play time: the Data constructor (00431800, 0043185B) and opcode 009 (00423D80) call 004304C0: nothing accumulated, and the
//   epoch is the uptime at that moment. So the time runs from the program start or from the last return to the Title.
// - Sound identities (SE+4BC): zero from the constructor 00489FB0. Opcode 009 resets the sound words beside them (0040C2B0,
//   0048A350: +418..+43C, +4B8) but not these, so a session after 009 continues with those of the session before it.
// Only a session with the shared start profile of the development saves (952) is admitted.
public sealed partial class Sys4Vm
{
    private bool freshSaves974,freshRoot974;
    internal bool FreshSaves974=>freshSaves974;
    // The sessions whose contexts are complete records: continued from a save, or started here.
    private bool SaveContexts974=>nativeRestoreCallersStaged815||freshSaves974;
    private bool soundIdentitiesKnown974;private int[]? soundIdentities974;
    internal void AdmitFreshSaves974(Sys4NativeSharedProfile952 profile)
    {
        if(freshSaves974||_activeScript!=null||nativeSaveCandidateIncomplete712||NativeSharedOrigin952==null)
            throw new InvalidOperationException("New Game saves require a fresh VM with its shared start profile.");
        freshSaves974=true;soundIdentities974=profile.SoundIdentities974;soundIdentitiesKnown974=!profile.Restarted974||soundIdentities974!=null;
    }
    // With the canonical clock attached, before the first instruction.
    internal void StartFreshDataClock974()
    {
        if(!freshSaves974||TimerState.RecordedClock is not ISys4RecordedRawDataTransaction778{RawSource770:not Sys4RawClockSource770.Unavailable})return; // Then the play time stays unknown and a save is refused by name.
        if(_cumulativeExecuted!=0)throw new InvalidOperationException("The Data clock starts before the root script.");
        InitializeNativeDataClock773();
    }
    // At the first opcode 3 of the root. The owner bindings of the start require a root without a context identity, so its record
    // begins here; it takes over the locals, returns and control state that the root already has.
    private void AdoptFreshRoot974()
    {
        if(!freshSaves974||freshRoot974||_nativeInputCallbacks==null||_nativeInputSlot!=0||_externalFrames.Count!=0||_activeNativeContextId.HasValue||_activeScript==null||_nativeContexts.ContainsKey(0))return;
        freshRoot974=true;
        _nativeContexts.Add(0,new Sys4NativeContext(new Sys4ResolvedScript(0,_activeScriptName!,_activeScript)){NativeLoadParent57FEC=-1,NativeRestoreFlag59524=0,NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1,
            ReturnStack=_returnStack,LocalIntegers=_localIntegers,LocalFloats=_localFloats,LocalIntegerPointers=_localIntegerPointers,LocalStrings=_localStrings,LocalStringPointers=_localStringPointers,EntryControlState=EntryControlState});
        _activeNativeContextId=0;
    }
    // The root's frame has no script id of its own in a started session.
    private bool FreshRootFrame974(Sys4ExternalFrame caller,int slot)=>freshRoot974&&slot==0&&caller.ScriptId==null;
    // The ten saved channels of any session with a save owner. Null: not known.
    private int[]? SaveSoundIdentities974()
    {
        var known=AudioState.NativeSavedSeManager729;var se=known??(freshSaves974&&soundIdentitiesKnown974?AudioState.NativeSeManager974:null);if(se==null)return null;
        var result=new int[Sys4NativeSavePacket947.SoundEffectCount];
        for(int n=0;n<result.Length;n++)result[n]=known!=null||se.Written974(n)?se.ReadIdentity(n):soundIdentities974?[n]??0;
        return result;
    }
    // A cell of the save that is being made.
    private bool TryReadSaveCell974(uint cell,out int value)=>TryGetGlobalInteger(cell,out value)||freshSaves974;
    // The saved part of bank 0: unwritten cells are zero.
    private int[] FreshIntegers974(int count)
    {
        var result=new int[count];var values=_globalIntegers.NativeValues;var present=_globalIntegers.NativePresence;int live=Math.Min(count,values.Length);
        for(int n=0;n<live;n++)if(present[n]!=0)result[n]=values[n];
        return result;
    }
}
}
