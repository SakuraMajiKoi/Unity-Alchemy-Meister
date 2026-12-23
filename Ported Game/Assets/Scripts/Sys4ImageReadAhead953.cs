#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// Reads and decodes one planned image list on worker threads while the owning
// thread uploads in the unchanged order. Resolution, admission, decoding and
// their errors are the ordinary ones; an error surfaces when its image is
// requested. Bounded, private to one plan, and complete when disposed.
internal sealed class Sys4ImageReadAhead953:IDisposable
{
    internal static bool DiagnosticOriginal953;
    internal static int Workers=>Math.Max(1,Math.Min(8,Environment.ProcessorCount-1));
    private readonly IReadOnlyVfs vfs;private readonly int nativeDisplayBits;private readonly Func<int,bool>? excluded;
    private readonly int[] ids;private readonly Task<Sys4NativeImageRgba>?[] work;private readonly int window;
    private readonly Action<Sys4ImageReadAhead953> closed;
    private int next,started;private volatile bool stopped;
    internal int Taken {get;private set;}
    internal Sys4ImageReadAhead953(IReadOnlyVfs vfs,int nativeDisplayBits,Func<int,bool>? excluded,int[] ids,Action<Sys4ImageReadAhead953> closed)
    {
        this.vfs=vfs;this.nativeDisplayBits=nativeDisplayBits;this.excluded=excluded;this.ids=ids;this.closed=closed;
        work=new Task<Sys4NativeImageRgba>?[ids.Length];window=Workers*2;Fill();
    }
    private void Fill()
    {
        for(;started<ids.Length&&started<next+window;started++)
        {
            int id=ids[started];
            // Never touch a quarantined source: the ordinary path refuses it.
            if(excluded?.Invoke(id)==true)continue;
            work[started]=Task.Run(()=>
            {
                if(stopped)throw new OperationCanceledException();
                return Sys4NativeImageRgba.DecodeKept963(vfs.ResolveNumeric(id),nativeDisplayBits);
            });
        }
    }
    // Null: not planned here; the caller reads the image itself.
    internal Sys4NativeImageRgba? Take(int id)
    {
        int at=Array.IndexOf(ids,id,next);if(at<0)return null;
        for(int n=next;n<at;n++){Observe(work[n]);work[n]=null;}
        next=at+1;Fill();
        var task=work[at];work[at]=null;if(task==null)return null;
        Taken++;return task.GetAwaiter().GetResult();
    }
    private static void Observe(Task? task){task?.ContinueWith(t=>_=t.Exception,CancellationToken.None,TaskContinuationOptions.OnlyOnFaulted|TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);}
    public void Dispose()
    {
        if(stopped)return;stopped=true;closed(this);
        for(int n=0;n<work.Length;n++)if(work[n] is {} task){try{task.Wait();}catch(AggregateException){}work[n]=null;}
    }
}
}
