#nullable enable
using System;
namespace Kamidori.Scripting
{
// One line for the player log from code that also runs without Unity. Technical facts only; no game text.
internal static class Sys4HostNotice964
{
    internal static Action<string>? Observer; // tests
    internal static void Write(string line)
    {
        Observer?.Invoke(line);
#if UNITY_5_3_OR_NEWER
        UnityEngine.Debug.Log(line);
#endif
    }
}
}
