#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private int[]? nativeSavedSeIdentities729; //Immutable admission snapshot, not a second live SE table.
    internal static Sys4Vm CreateNativeSaveCandidate724(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,int maximumOtherCells,
        int maximumStringBytes,int maximumLocalNativeWords,int maximumSavedPresentationBytes,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve)
    {
        var vm=CreateNativeSaveCandidate723(slot,admission,maximumIntegerCells,maximumOtherCells,maximumStringBytes,maximumLocalNativeWords,maximumSavedPresentationBytes,resolve);
        vm.AudioState.RestoreNativeSavedMusicTrack724(slot.MusicTrack724);
        return vm;
    }
    internal void BindNativeSaveSoundInput724(Sys4NativeSoundPreferenceSnapshot923? preferences923=null)
    {
        RunNativeSaveInitialization718(0);
        using var execution=EnterIntegerCaptureExecution();TextState.Configuration720.PrepareSoundInput724(preferences923);
    }
    internal static Sys4Vm CreateNativeSaveCandidate729(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,int maximumOtherCells,
        int maximumStringBytes,int maximumLocalNativeWords,int maximumSavedPresentationBytes,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve)
    {
        var vm=CreateNativeSaveCandidate724(slot,admission,maximumIntegerCells,maximumOtherCells,
            maximumStringBytes,maximumLocalNativeWords,maximumSavedPresentationBytes,resolve);
        vm.AudioState.RestoreNativeSavedSeIdentities729(slot.SavedSeIdentities728);
        vm.nativeSavedSeIdentities729=slot.SavedSeIdentities728.ToArray();
        return vm;
    }
    internal bool NativeSavedSeReloadAttempted729 {get;private set;}
    //An isolated candidate Sound must bind the exact existing canonical SE
    //owner before callback work. This does not prove retained caller buffers,
    //audio/config completeness or authorize normal frames/adoption/B7.
    internal void ReloadNativeSavedSeResources729(Sys4CanonicalSoundHost sound)
    {
        if(sound==null)throw new ArgumentNullException(nameof(sound));
        if(!nativeSaveCandidateIncomplete712||!ReferenceEquals(System.Threading.Thread.CurrentThread,integerCaptureThread)||
            NativeInitializationInstructions718!=0||
            NativeSavedSeReloadAttempted729||nativeSavedSeIdentities729==null||!AudioState.NativeSavedSeIdentitiesKnown729||
            sound.Retired729||!sound.StoredBootInput726||
            !ReferenceEquals(sound.Se,AudioState.NativeSavedSeManager729))
            throw new InvalidOperationException("Saved SE reload requires its live isolated Sound/SE owner before callback execution.");
        for(int channel=0;channel<nativeSavedSeIdentities729.Length;channel++)
            if(sound.Se.ReadIdentity(channel)!=nativeSavedSeIdentities729[channel])
                throw new InvalidOperationException("Saved SE identities changed before resource admission.");
        NativeSavedSeReloadAttempted729=true; //Partial resource failure cannot retry as a fresh candidate.
        AttachNativeSoundOpens952(sound.Se,sound.Music);
        sound.Se.RestoreSavedIdentities728(nativeSavedSeIdentities729);
    }
    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization724(int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        var previous=RunNativeSaveInitialization723(instructionLimit,maximumEraseSpan,admitted);
        //A known saved40C/input projection is insufficient to dispatch native
        //B7: backend/settings/host200/fade/clock reconstruction is still open.
        //Never silently substitute a default, null backend or generic mirror.
        return previous.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&previous.Opcode==0xb7
            ?new(Sys4NativeInitializationStop718.UnadmittedAudio,previous.Executed,previous.ByteOffset,previous.Opcode):previous;
    }
}
}
