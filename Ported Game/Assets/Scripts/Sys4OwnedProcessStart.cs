#nullable enable
using System.Diagnostics;

namespace Kamidori.Scripting
{
// Serializes every owned helper process start (codec workers, movie bridge), milestone 535. Process.Start with redirected streams creates inheritable pipe handles; a second
// start running concurrently on another thread can make its child inherit them, so a pipe keeps a foreign holder and never reaches end-of-file (observed: an adopted codec
// worker's stderr never completed after a background worker start, UnityCanonicalSessionTitle535B). One lock around pipe creation and CreateProcess removes the overlap.
internal static class Sys4OwnedProcessStart
{
    private static readonly object gate = new object();
    private static readonly System.Collections.Generic.HashSet<int> started = new System.Collections.Generic.HashSet<int>();
    internal static Process? Start(ProcessStartInfo info) { lock (gate) { var p = Process.Start(info); if (p != null) started.Add(p.Id); return p; } }
    // Identity only (diagnostic quiet mode mutes these helpers' own OS audio sessions); never used to control a process.
    internal static bool WasStarted(int processId) { lock (gate) return started.Contains(processId); }
}
}
