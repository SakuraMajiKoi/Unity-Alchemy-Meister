#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private Sys4CanonicalSoundHost? nativeRestoreSound784;
    private bool nativeRestoreMusicFaulted784;
    // Explicit development continuation of a witnessed canonical caller, not
    // promotion of diagnostic750 to universal native knownness or adoption.
    internal void BindNativeRestoreMusic784(Sys4NativeBgmFadeManager.Snapshot730 expected,Sys4CanonicalSoundHost sound)
    {
        RunNativeSaveInitialization718(0);
        if(expected==null||sound==null||nativeRestoreSound784!=null||nativeRestoreMusicFaulted784||
            NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729||
            !AudioState.ObservedLoadCallerBound750||AudioState.NativeBgm==null||sound.Retired729||
            !ReferenceEquals(AudioState.NativeSavedSeManager729,sound.Se))
            throw new InvalidOperationException("Restore B7 requires fresh witnessed private Sound ownership.");
        using var execution=EnterIntegerCaptureExecution();
        var actual=AudioState.CaptureNativeLoadCaller737();
        var f=actual.Fade;var e=expected.Fade;var t=actual.Timer;var u=expected.Timer;
        if(f.DesiredTrack!=AudioState.NativeSavedMusicIdentity785||AudioState.BgmSoundId!=AudioState.NativeSavedMusicIdentity785||
            !ReferenceEquals(f.SourceBackend,sound.Music)||ReferenceEquals(f.SourceBackend,e.SourceBackend)||
            actual.ControlFlags!=expected.ControlFlags||f.SourceFactor!=e.SourceFactor||f.TargetFactor!=e.TargetFactor||
            f.Progress!=e.Progress||f.Step!=e.Step||f.LoopMode!=e.LoopMode||f.Control410!=e.Control410||
            f.LastAppliedPhysicalVolume!=e.LastAppliedPhysicalVolume||
            t.Origin!=u.Origin||t.Duration!=u.Duration||t.NextTick!=u.NextTick||t.Elapsed!=u.Elapsed||t.Lateness!=u.Lateness||t.Disabled!=u.Disabled)
            throw new InvalidOperationException("Restore B7 observed caller packet differs from bound private owners.");
        nativeRestoreSound784=sound;
    }
    internal Sys4NativeInitializationResult718 RunNativeRestoreMusic784(int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted||maximumEraseSpan<0||nativeRestoreMusicFaulted784)RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(maximumEraseSpan<0)throw new ArgumentOutOfRangeException(nameof(maximumEraseSpan));
        if(nativeRestoreMusicFaulted784)throw new InvalidOperationException("Faulted restore music cannot retry.");
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeSaveInitialization724(instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(!(prior.Stop==Sys4NativeInitializationStop718.UnadmittedAudio&&prior.Opcode==0xb7)&&
                !(prior.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&prior.Opcode==0xbf))return Stop(prior.Stop,prior.Opcode);
            var sound=nativeRestoreSound784;
            if(sound==null||sound.Retired729||!NativeSavedSeReloadAttempted729||!ReferenceEquals(sound.Se,AudioState.NativeSavedSeManager729))
                return Stop(Sys4NativeInitializationStop718.UnadmittedAudio,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];
            if(at.ArgumentCount!=1||!KnownScalarRead718(at.Argument(0),out int track))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            int next=checked(at.ByteOffset+12);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            // 41E300/46A1F0: no clock or manager pump belongs to B7 itself.
            // Clear/complete prior fade before forced loop play; zero restarts
            // the saved identity through the existing canonical audio owner.
            try
            {
                if(at.Opcode==0xbf)
                {
                    //41E410 uses nonforced469E90, then configured voice-volume
                    //policy against the same private BGM/settings/state graph.
                    if(!TryAudioInstruction(at,out var error))throw new InvalidOperationException(error);
                }
                else
                {
                    EntryControlState.SetProgress(3);
                    if(TransitionState.ClearNativeControlFlag(0x200))AudioState.AdvanceBgmFade(100);
                    AudioState.PlayNativeBgmLoop724(track);
                }
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{nativeRestoreMusicFaulted784=true;throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
