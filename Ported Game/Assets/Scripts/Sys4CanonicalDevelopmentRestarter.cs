#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using UnityEngine;

namespace Kamidori.Runtime
{
// 667 FIELD development player only: replaces the whole canonical activation after a native 0x009 engine reset (game over). Frame 1 retires the
// current activation in its established order (view/session, client, borrowed devices); frame 2 attaches a fresh activation whose session starts
// with VM+5927C=0, so SYSTEM4 reruns its setup, skips LOGO/OP and reaches TITLE (Doc/GameOverRestart667.md). No legacy fallback, no state carried.
internal sealed class Sys4CanonicalDevelopmentRestarter : MonoBehaviour
{
    internal static Func<bool>? Pending;
    internal static Func<Sys4CanonicalUnityActivation.Prepared>? PrepareRestart;
    internal static Action? Retired;
    private GameObject? host;
    private int stage;
    private void Update()
    {
        if(stage==0)
        {
            if(Pending==null||!Pending())return;
            var activation=FindObjectOfType<Sys4CanonicalUnityActivation>()??throw new InvalidOperationException("Engine reset restart requires the canonical activation.");
            host=activation.gameObject;var view=activation.View;
            activation.Dispose();Retired?.Invoke();
            if(view!=null)Destroy(view);Destroy(activation);
            stage=1;return;
        }
        if(stage==1)
        {
            // Destroyed components are gone after the previous frame; Initialize refuses an object that still holds a canonical view.
            if(host==null)throw new InvalidOperationException("Canonical activation host was destroyed.");
            stage=0;
            host.AddComponent<Sys4CanonicalUnityActivation>().Initialize(()=>{},PrepareRestart??throw new InvalidOperationException("Restart preparation missing."),()=>{});
        }
    }
}
}
#endif
