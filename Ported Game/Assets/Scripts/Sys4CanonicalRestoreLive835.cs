#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// User profile is persistent. Guarded input-test uses the same real owned-window
// binding while its pointer snapshots still come from the in-player driver.
internal sealed class Sys4CanonicalRestoreLive835:IDisposable
{
    private readonly IntPtr window;
    private readonly ISys4CanonicalRestoreDriver932? test;
    private readonly bool useDriverInput;
    private readonly bool releaseAudioAfterRetirement969;
    private readonly bool verifyAudioReadback969;
    private readonly int audioProofOccurrence969;
    private Sys4CanonicalRestoreUnity834? candidate;
    private Sys4CanonicalUnityLiveInput? live;
    private bool ready;
    internal Sys4CanonicalRestoreLive835(IntPtr ownedWindow,ISys4CanonicalRestoreDriver932? testDriver,bool useDriverInput=true,
        bool releaseAudioAfterRetirement969=false,bool verifyAudioReadback969=false,int audioProofOccurrence969=0)
    {window=ownedWindow;test=testDriver;this.useDriverInput=useDriverInput;this.releaseAudioAfterRetirement969=releaseAudioAfterRetirement969;
        this.verifyAudioReadback969=verifyAudioReadback969;this.audioProofOccurrence969=audioProofOccurrence969;}
    internal void Bind(Sys4CanonicalRestoreUnity834 value){candidate=value;test?.Bind(value);}
    internal Sys4InputSnapshot Capture()=>test!=null&&useDriverInput?test.Capture():live?.Capture()??Sys4InputSnapshot.AvailableIdle;
    internal void Sample()=>live?.Sample();
    internal void AfterPreviousRetired()
    {
        var c=candidate?.Outcome.Client??throw new InvalidOperationException("Live restore candidate unavailable.");
        live=new Sys4CanonicalUnityLiveInput(window,c.Session.RestoreDeviceInput788??throw new InvalidOperationException("Restored native input owner unavailable."));
        c.Session.RestoreInputBridge834!.AttachLive(live.DeviceInput,c.Session.Core.Vm,c.Session.Closure[Sys4CanonicalSaveListingGuard.Field].Script);
        if(releaseAudioAfterRetirement969)
        {
            if(verifyAudioReadback969)
            {
                if(!Sys4CanonicalDiagnosticQuiet.ConfirmOwnSessionMuted969())
                    throw new InvalidOperationException("Audio release proof requires a confirmed process session mute.");
                var bank=c.Sound.Bank;var protocol=c.Sound.Protocol;
                var music=bank.ReadDevice(11);
                var expected=music?.LastSuccessfulAttenuation969;
                if(protocol.Disabled538!=0||protocol.ReadGainBypass(11)!=0||music==null||!music.BufferPresent||expected is not int attenuation||attenuation<=-10000)
                    throw new InvalidOperationException("Audio release proof requires an existing enabled BGM buffer with an accepted audible attenuation.");
                var result=music.DiagnosticVolume(out var before);
                if(result!=0||before!=-10000)
                    throw new InvalidOperationException("Audio release proof candidate was not physically muted before handoff: "+result.ToString("X8")+"/"+before);
                var restored=c.Sound.ReleaseDiagnosticMute969(true);
                var musicResult=restored.FirstOrDefault(x=>x.Channel==11);
                if(musicResult.Channel!=11||musicResult.Attenuation!=attenuation)
                    throw new InvalidOperationException("Audio release proof did not restore the accepted BGM attenuation.");
                UnityEngine.Debug.Log("CANONICAL_RESTORE_AUDIO969_HANDOFF occurrence="+audioProofOccurrence969+" channel=11 before="+before+
                    " expected="+attenuation+" after="+musicResult.Attenuation+" verifiedChannels="+restored.Count+" osSessionMuted=True verified=True guarded=True");
            }
            else c.Sound.ReleaseDiagnosticMute969(false);
        }
        UnityEngine.Debug.Log("CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False");
    }
    internal void Committed(Sys4CanonicalUnityActivation activation)=>test?.Committed(activation);
    internal void Stopped(GameTickResult tick)
    {
        if(test is Sys4CanonicalSaveDriver956 saves956){saves956.Stopped(tick);return;} // Its Title test expects 009.
        if(test is Sys4CanonicalDrive964 drive964){drive964.Stopped(tick);return;} // So does its lost map.
        if(test is Sys4CanonicalDrive972 drive972){drive972.Stopped(tick);return;} // And the Title entry of its story (973).
        // 009 returns to the Title, but only a session with development saves can hand its shared state over.
        if(candidate!=null&&test==null&&Sys4CanonicalFieldDevelopment.Restart956(tick,candidate.Outcome.Client.Session.Core.Vm,true))return;
        // The view shows the notice and closes the session (964). No way back to the Title from here: it is
        // proved only for 009, after a complete pass, and it would carry this state into the next session.
        throw new InvalidOperationException("Restored user session stopped: "+tick.Status+"/"+tick.Trace.StopLabel+" reason="+tick.Trace.StopReason+
            " script="+tick.Trace.ActiveScriptName+" offset="+tick.Trace.StopByteOffset.ToString("X")+" opcode="+tick.Trace.StopOpcode.ToString("X"));
    }
    internal void Updated(Sys4CanonicalUnityView view)
    {
        if(Sys4CanonicalFieldDevelopment.CommitMenuLoad970(view,candidate))return; // 970: this session is retired.
        if(test!=null){test.Updated(view);if(useDriverInput)return;}
        if(view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("Restored user Update failed.");
        var trace=view.LastTick.Value.Trace;
        if(!ready&&Sys4CanonicalRestoreModes837.Ready(candidate!.Outcome.Client.Preparation834,trace))
        {
            ready=true;
            // Existing explicit development-live journal policy. Saving stays
            // refused;this is not a persistence/versioning certificate.
            candidate!.Outcome.Client.Session.Clock!.StopRecordingForDevelopmentLive();
            UnityEngine.Debug.Log("CANONICAL_RESTORE835_USER_READY mode="+candidate.Outcome.Client.Preparation834.SavedMode834+" realWindowInput=True persistent=True shippingSave=False");
        }
    }
    public void Dispose(){live?.Dispose();test?.Dispose();}
}
}
#endif
