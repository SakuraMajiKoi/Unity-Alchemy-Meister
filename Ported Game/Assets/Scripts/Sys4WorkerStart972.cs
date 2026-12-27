#nullable enable
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

// Task.Run for the game thread. The thread pool may start a thread inside the call and wait until that thread runs; beside a
// codec process that starts or ends this took 10 to 40 ms of a frame. Here the caller only leaves the task in a queue, and one
// waiting thread hands it to the pool. The work itself, its result and its failure are those of Task.Run.
internal static class Sys4WorkerStart972
{
    private static readonly BlockingCollection<Task> waiting=Start();
    private static BlockingCollection<Task> Start()
    {
        var queue=new BlockingCollection<Task>();
        new Thread(()=>{foreach(var task in queue.GetConsumingEnumerable())task.Start(TaskScheduler.Default);}){IsBackground=true,Name="Kamidori worker start"}.Start();
        return queue;
    }
    // Starts the waiting thread before the first frame needs it.
    internal static void Ready()=>_=waiting;
    internal static Task Run(Action work){var task=new Task(work,CancellationToken.None,TaskCreationOptions.DenyChildAttach);waiting.Add(task);return task;}
    internal static Task<T> Run<T>(Func<T> work){var task=new Task<T>(work,CancellationToken.None,TaskCreationOptions.DenyChildAttach);waiting.Add(task);return task;}
    internal static Task<T> Run<T>(Func<Task<T>> work){var task=new Task<Task<T>>(work,CancellationToken.None,TaskCreationOptions.DenyChildAttach);waiting.Add(task);return task.Unwrap();}
}
