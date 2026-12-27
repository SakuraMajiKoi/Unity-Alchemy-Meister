#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// One pre-started owned codec worker (milestone 535). Native loads its codec library once at boot (00415A20 Sound binding), while the port starts one worker process per
// Ogg decoder: starting it inside the first PCM start cost about 64 ms of a single VM pass (process start plus the library load answered by the first handshake). The pool
// keeps exactly one freshly started worker ready, hands it to the next decoder, and starts the following one in the background. Every decoder still gets its own new worker,
// so codec state, call order and results are unchanged; only where the start cost is paid moves.
internal sealed class Sys4NativeOggWorkerPool : IDisposable
{
    private const int StartDeadlineMs = 30000;
    private readonly Func<Sys4NativeOggCodecWorker> start;
    private readonly object gate = new object();
    private Task<Sys4NativeOggCodecWorker>? next;
    private bool disposed;
    private bool retired;
    private Exception? retirementFailure;
    private readonly int deadlineMilliseconds;
    private readonly HashSet<Task<Sys4NativeOggCodecWorker>> unclaimed=new HashSet<Task<Sys4NativeOggCodecWorker>>();
    private static readonly List<Sys4NativeOggWorkerPool> failedRetirements=new List<Sys4NativeOggWorkerPool>();
    internal bool RetirementCompleted {get{lock(gate)return retired;}}
    internal (int Unclaimed,int Pending,int Failed) Readiness()
    {lock(gate)return(unclaimed.Count,unclaimed.Count(t=>!t.IsCompleted),unclaimed.Count(t=>t.IsFaulted||t.IsCanceled));}
    internal int Taken { get; private set; }
    internal double LastWaitMilliseconds { get; private set; }

    internal Sys4NativeOggWorkerPool(Func<Sys4NativeOggCodecWorker> start,int deadlineMilliseconds=StartDeadlineMs)
    {
        this.start = start ?? throw new ArgumentNullException(nameof(start));
        if(deadlineMilliseconds<0)throw new ArgumentOutOfRangeException(nameof(deadlineMilliseconds));
        this.deadlineMilliseconds=deadlineMilliseconds;
        next = Task.Run(start);
        unclaimed.Add(next);
    }

    // The ready worker; waits (bounded) only if the previous take emptied the pool and its successor is still starting.
    internal Sys4NativeOggCodecWorker Take()
    {
        Task<Sys4NativeOggCodecWorker> ready;
        lock (gate)
        {
            if (disposed) throw new ObjectDisposedException(nameof(Sys4NativeOggWorkerPool));
            ready = next!; next = Sys4WorkerStart972.Run(start);unclaimed.Add(next);Taken++;
        }
        var began = System.Diagnostics.Stopwatch.GetTimestamp();
        if (!ready.Wait(deadlineMilliseconds)) throw new TimeoutException("Owned codec worker start deadline.");
        LastWaitMilliseconds = (System.Diagnostics.Stopwatch.GetTimestamp() - began) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        lock(gate)
        {
            if(disposed)throw new ObjectDisposedException(nameof(Sys4NativeOggWorkerPool));
            unclaimed.Remove(ready);return ready.Result;
        }
    }

    // Retires the unused spare; workers already taken belong to their decoders.
    public void Dispose()
    {
        lock(gate)
        {
            if(disposed){if(retirementFailure!=null)throw new InvalidOperationException("Codec pool retirement previously failed.",retirementFailure);return;}
            disposed=true;var owned=unclaimed.ToArray();
            try
            {
                // Includes an in-flight/failed Take until it actually handed a
                // worker to its decoder. No task loses its retirement owner.
                Sys4OwnedTaskRetirement.JoinAndRetire(owned,deadlineMilliseconds,worker=>worker.Dispose());
                unclaimed.Clear();next=null;retired=true;
            }
            catch(Exception failure)
            {retirementFailure=failure;lock(failedRetirements)failedRetirements.Add(this);throw;}
        }
    }
}
}
