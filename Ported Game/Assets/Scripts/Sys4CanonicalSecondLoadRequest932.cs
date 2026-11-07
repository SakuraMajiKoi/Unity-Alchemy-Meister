#nullable enable
using System;
namespace Kamidori.Runtime
{
// Agent-only bounded original32 -> live Workshop -> original05 observation.
// No user role, shipping writer or general caller/slot admission.
internal static class Sys4CanonicalSecondLoadRequest932
{
    internal const string Flag="--canonical-restore-second-load932";
    internal const int FirstSlot=Sys4CanonicalLoadCaller736.SafeWorkshopSlot873;
    internal const int SecondSlot=Sys4CanonicalLoadCaller736.SafeTownSlot;
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        foreach(string required in new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report"})
            if(Array.IndexOf(args,required)<0)throw new ArgumentException("Second932 requires its guarded original32-to05 observation role.");
        if(Array.Exists(args,a=>a==Sys4CanonicalRepeatedLoadRequest933.Flag||a.StartsWith("--canonical-user-",StringComparison.Ordinal)||a.StartsWith("--user-",StringComparison.Ordinal)||
            a.StartsWith("--canonical-original-story",StringComparison.Ordinal)||a is "--canonical-original-map837" or "--canonical-original-field855" or "--canonical-restore-preferences922" or "--canonical-restore-message-preference930" or "--canonical-workshop919-effects" or "--canonical-shared-title926-test" or "-batchmode" or "-nographics"))
            throw new ArgumentException("Second932 cannot share another observation/user/renderer role.");
        return true;
    }
}
}
