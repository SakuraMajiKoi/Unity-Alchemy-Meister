using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Editor
{
// Existing Editor fixture client: one shared runtime Sound graph, explicitly
// muted and owning its hidden non-activating window. Production supplies its
// borrowed game window and explicit mute/precision instead.
internal sealed class CanonicalSessionSound : Sys4CanonicalSoundHost
{
    internal CanonicalSessionSound(IReadOnlyVfs vfs,byte[] settings,string worker,string workerSha,string codecDll)
        :base(vfs,settings,worker,workerSha,codecDll,System.IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24) { }
}
}
