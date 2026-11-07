#nullable enable
using System;
namespace Kamidori.Runtime
{
// Explicit normal-user counterpart of the guarded932 bounded32->05 route.
// This is not general slot admission or a shipping load/write capability.
internal static class Sys4CanonicalRepeatedLoadRequest933
{
    internal const string Flag="--canonical-original-reload933-user";
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        foreach(string required in new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual","--canonical-original-workshop873"})
            if(Array.IndexOf(args,required)<0)throw new ArgumentException("Reload933 requires its explicit persistent Workshop user profile.");
        if(Array.Exists(args,a=>a.EndsWith("-test",StringComparison.Ordinal)||a.EndsWith("-repro",StringComparison.Ordinal)||
            a.StartsWith("--canonical-original-story",StringComparison.Ordinal)||a.StartsWith("--user-",StringComparison.Ordinal)||
            a is "--canonical-original-map837" or "--canonical-original-field855" or "--canonical-diagnostic-quiet" or "--registered-scene-safety" or
                "--canonical-restore-second-load932" or "--canonical-restore-preferences922" or "--canonical-restore-message-preference930" or "--canonical-workshop919-effects" or "--canonical-field-report" or "-batchmode" or "-nographics"))
            throw new ArgumentException("Reload933 user input/presentation must stay separate from diagnostic or other mode profiles.");
        return true;
    }
}
}
