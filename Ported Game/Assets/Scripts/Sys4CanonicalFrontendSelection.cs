#if UNITY_5_3_OR_NEWER
#nullable enable
using System;

namespace Kamidori.Runtime
{
// Explicit process-lifetime frontend selection, before TitleScreen legacy
// construction. No provider is installed by default. All callers are on Unity's
// main thread. Selection remains canonical after failure or retirement; returning
// to a host legacy title would be a different startup/session, not a fallback.
internal static class Sys4CanonicalFrontendSelection
{
    private static Func<Sys4CanonicalUnityActivation.Prepared>? provider;
    private static bool legacyStarted;
    internal static bool CanonicalSelected {get;private set;}
    internal static void Configure(Func<Sys4CanonicalUnityActivation.Prepared> prepare)
    {
        if(prepare==null)throw new ArgumentNullException(nameof(prepare));
        if(provider!=null||legacyStarted||CanonicalSelected)throw new InvalidOperationException("Frontend selection is already configured or committed.");
        provider=prepare;
    }
    internal static bool TrySelect(out Func<Sys4CanonicalUnityActivation.Prepared>? prepare,bool required=false)
    {
        if(CanonicalSelected)throw new InvalidOperationException("Canonical frontend already has an authority owner.");
        prepare=provider;
        if(prepare==null&&!required){legacyStarted=true;return false;}
        if(prepare==null)prepare=()=>throw new InvalidOperationException("Required canonical frontend provider is unavailable.");
        CanonicalSelected=true;provider=null;return true;
    }
}
}
#endif
