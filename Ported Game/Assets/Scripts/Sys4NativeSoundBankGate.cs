#nullable enable
using System.Threading;

namespace Kamidori.Scripting
{
// Shared Sound+5D8 critical section /+710 counter, passed into buffer2474/2478.
//0048B500/BD20 do not restore the decrement when its result is nonnegative.
// This retained behavior is not an ordinary balanced lock-depth counter.
internal sealed class Sys4NativeSoundBankGate
{
    internal readonly object Sync = new object();
    private int counter;
    internal int Counter => Volatile.Read(ref counter);
    internal int Increment() => Interlocked.Increment(ref counter);
    internal int Decrement() => Interlocked.Decrement(ref counter);
    internal bool EnterBuffer()
    {
        if (Decrement() >= 0) return false;
        Monitor.Enter(Sync);
        return true;
    }
    internal void LeaveBuffer(bool entered)
    {
        if (!entered) return;
        Increment();
        Monitor.Exit(Sync);
    }
}
}
