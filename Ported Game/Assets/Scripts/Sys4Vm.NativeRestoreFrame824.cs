#nullable enable
using System;
using System.Threading;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreFramePermitMinted824;
    // Private selected-route verification, not shipping activation/adoption.
    // No flag ever makes public StepFrame accept an incomplete candidate.
    internal Func<int,Sys4VmTrace> CreateNativeRestoreFrameStep824(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation)
    {
        RequireNativeRestoreMovieFrame817(session);
        if(nativeRestoreFramePermitMinted824||!ReferenceEquals(preparation.Candidate,this)||
            !session.RestoreMovieFrameLive817||!session.RestoreTextPrepared820||!session.RestoreModeImagesPrepared823||
            session.Direct==null||session.Adv==null||session.Fonts==null||session.PrepareImage==null||
            session.PrepareKeyedImage==null||ExternalScriptResolver==null||preparation.StoredSound738==null||
            preparation.StoredSound738.Sound.Retired729||AudioState.NativeBgm==null||!AudioState.NativeSoundPlayingRecorded||
            !VoiceTextPlaybackState.IsCanonicalSoundReceiver786(preparation.StoredSound738.Sound.PcmSound))
            throw new InvalidOperationException("Private frame verification requires the complete selected zero-resource canonical continuation owners.");
        nativeRestoreFramePermitMinted824=true;
        var thread=Thread.CurrentThread;
        return budget=>
        {
            if(budget<=0||!ReferenceEquals(thread,Thread.CurrentThread)||nativeRestoreSourceFaulted787||
                !session.RestoreMovieFrameLive817||preparation.StoredSound738.Sound.Retired729)
                throw new InvalidOperationException("Private restore frame permit is invalid or retired.");
            try
            {
                RequireNativeSharedStartupUsable767();
                var trace=StepFrameCore824(budget);
                if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed))
                    FaultNativeRestoreConstruction790();
                return trace;
            }
            catch{FaultNativeRestoreConstruction790();throw;}
        };
    }
}
}
