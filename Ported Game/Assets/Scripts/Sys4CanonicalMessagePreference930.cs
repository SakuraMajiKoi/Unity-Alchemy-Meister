#nullable enable
using System;
namespace Kamidori.Runtime
{
// Agent-only observation of a supplied nondefault live canonical preference.
// Does not claim CONFIG mouse input, INI writing or native global precedence.
internal static class Sys4CanonicalMessagePreference930
{
    internal const string Flag="--canonical-restore-message-preference930";
    internal const int Alpha=16; // Native882 admitted message-window upper bound.
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        foreach(string flag in new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-story897","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report"})
            if(Array.IndexOf(args,flag)<0)throw new ArgumentException("Message930 requires its guarded original66 Title-load observation role.");
        if(Array.Exists(args,a=>a.StartsWith("--canonical-user-",StringComparison.Ordinal)||a.StartsWith("--user-",StringComparison.Ordinal)||
            (a.StartsWith("--canonical-original-story",StringComparison.Ordinal)&&a!="--canonical-original-story897")||a is "--canonical-original-workshop873" or "--canonical-original-map837" or "--canonical-original-field855" or "--canonical-restore-preferences922" or "--canonical-shared-title926-test" or "-batchmode" or "-nographics"))
            throw new ArgumentException("Message930 cannot share another restoration/user/renderer role.");
        return true;
    }
}
}
