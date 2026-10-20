#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// Host ownership policy, not native timing. Pending work retains dependencies;
// once every task settles, clean up successful siblings even if another failed.
internal static class Sys4OwnedTaskRetirement
{
    internal static void JoinAndRetire<T>(Task<T>[] owned,int deadlineMilliseconds,Action<T> retire)
    {
        if(owned==null)throw new ArgumentNullException(nameof(owned));
        if(retire==null)throw new ArgumentNullException(nameof(retire));
        if(deadlineMilliseconds<0)throw new ArgumentOutOfRangeException(nameof(deadlineMilliseconds));
        var failures=new List<Exception>();
        try
        {
            if(!Task.WaitAll(owned,deadlineMilliseconds))throw new TimeoutException("Owned preparation retirement deadline.");
        }
        catch(AggregateException failure)
        {
            if(owned.Any(task=>!task.IsCompleted))throw;
            failures.Add(failure);
        }
        foreach(var task in owned)
            if(task.Status==TaskStatus.RanToCompletion)
                try{retire(task.Result);}catch(Exception failure){failures.Add(failure);}
        if(failures.Count!=0)throw new AggregateException("Owned preparation retirement encountered failures after settled task cleanup.",failures);
    }
}
}
