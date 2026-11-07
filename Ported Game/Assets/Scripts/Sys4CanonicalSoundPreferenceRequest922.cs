#nullable enable
using System;
namespace Kamidori.Runtime
{
// Agent-only changed-global-preference/older-save observation. Never a user
// presentation or writer capability;actual changes use the existing C6 owner.
internal static class Sys4CanonicalSoundPreferenceRequest922
{
    internal const string Flag="--canonical-restore-preferences922";
    internal const int MasterBank=0,MutePreset=0,LowPreset=2500; // CONFIG3 authored master presets;ConfigurationAudioParity.
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        foreach(string flag in new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report"})
            if(Array.IndexOf(args,flag)<0)throw new ArgumentException("Sound922requires its guarded original32 Title-load observation role.");
        if(Array.Exists(args,a=>a.StartsWith("--canonical-user-",StringComparison.Ordinal)||a.StartsWith("--canonical-original-story",StringComparison.Ordinal)||a is "--canonical-original-field855" or "--canonical-original-map837" or "--canonical-workshop919-effects" or "-batchmode" or "-nographics"))
            throw new ArgumentException("Sound922cannot share another restoration/user/renderer role.");
        return true;
    }
}
}
