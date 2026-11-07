#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Input/observation adapter only. GameSession/activation retain sole ownership.
internal interface ISys4CanonicalRestoreDriver932:IDisposable
{
    Sys4InputSnapshot Capture();
    void Bind(Sys4CanonicalRestoreUnity834 value);
    void Committed(Sys4CanonicalUnityActivation owner);
    void Stopped(GameTickResult tick);
    void Updated(Sys4CanonicalUnityView view);
}
}
#endif
