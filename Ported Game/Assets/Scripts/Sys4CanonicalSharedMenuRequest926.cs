#nullable enable
using System;
namespace Kamidori.Runtime
{
// Agent-only original shared-data application observation. Stops in the
// unprotected GAMESTART menu; never selects Begin Game or enters a scene.
internal static class Sys4CanonicalSharedMenuRequest926
{
    internal const string Flag="--canonical-shared-title926-test";
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        foreach(string flag in new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-shared-startup767-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report"})
            if(Array.IndexOf(args,flag)<0)throw new ArgumentException("Shared926 requires its guarded original-shared Title/menu observation role.");
        if(Array.Exists(args,a=>a.StartsWith("--canonical-user-",StringComparison.Ordinal)||a.StartsWith("--canonical-original-story",StringComparison.Ordinal)||a is "--canonical-original-field855" or "--canonical-original-map837" or "--canonical-workshop919-effects" or "--canonical-restore-preferences922" or "--canonical-title-extra688-test" or "-batchmode" or "-nographics"))
            throw new ArgumentException("Shared926 cannot share another user/restore/renderer role.");
        return true;
    }
}
}
