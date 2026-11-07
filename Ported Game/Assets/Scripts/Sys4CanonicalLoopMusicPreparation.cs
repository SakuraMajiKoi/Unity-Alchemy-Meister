#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Eligible immutable first-buffer work at loading boundaries. Sound/Streams
// retain every task/worker. This coordinator owns only task metadata; it never
// executes a script, starts a live channel or invents a dynamic music operand.
internal sealed class Sys4CanonicalLoopMusicPreparation
{
    internal delegate bool Prepare(int id,int mode,out Task? completion);
    private readonly Prepare prepare;
    private readonly Func<Task,bool> available;
    private readonly int deadline;
    private readonly Dictionary<int,Task> tasks=new();
    internal int Started {get;private set;}
    internal int Reused {get;private set;}
    internal int Ineligible {get;private set;}
    internal Sys4CanonicalLoopMusicPreparation(Prepare prepare,Func<Task,bool> available,int deadlineMilliseconds)
    {
        this.prepare=prepare??throw new ArgumentNullException(nameof(prepare));
        this.available=available??throw new ArgumentNullException(nameof(available));
        if(deadlineMilliseconds<=0)throw new ArgumentOutOfRangeException(nameof(deadlineMilliseconds));
        deadline=deadlineMilliseconds;
    }
    internal static int[] Collect(Sys4Script script)
    {
        if(script==null)throw new ArgumentNullException(nameof(script));
        var seen=new HashSet<int>();var ids=new List<int>();
        foreach(var i in script.Instructions)
            if(i.Opcode is 0xb7 or 0xbf&&i.ArgumentCount==1&&i.Argument(0).Type==0)
            {
                var id=unchecked((int)i.Argument(0).RawValue);
                if(seen.Add(id))ids.Add(id);
            }
        return ids.ToArray();
    }
    internal void PrepareScript(Sys4Script script)
        =>PrepareIds(Collect(script));
    // Explicit authored IDs share the same task cache as literal B7/BF scans.
    // This joins candidate work without inventing a future dynamic operand.
    internal void PrepareIds(IEnumerable<int> ids){foreach(var completion in Start(ids))Join(completion);}
    // 667: start eligible tasks (same cache/eligibility rules) and return them in request order; JoinAll waits for them in that order.
    internal List<Task> Start(IEnumerable<int> ids)
    {
        if(ids==null)throw new ArgumentNullException(nameof(ids));
        // 667: start every eligible task first, then join them in the same order (identical tasks/results; the decodes overlap instead of running
        // strictly one after another).
        var joins=new List<Task>();
        foreach(var id in ids)
        {
            if(tasks.TryGetValue(id,out var known))
            {
                // A failed task is evidence, never permission for a silent retry.
                if(known.IsFaulted||known.IsCanceled)known.GetAwaiter().GetResult();
                if(available(known)){joins.Add(known);Reused++;continue;}
            }
            // Native PCM load fallback remains live for ineligible resources.
            // Distinct literal IDs are not assumed to be resource aliases.
            if(!prepare(id,1,out var completion)){Ineligible++;continue;}
            if(completion==null)throw new InvalidOperationException("Eligible loop music has no completion owner.");
            tasks[id]=completion;Started++;joins.Add(completion);
        }
        return joins;
    }
    internal void JoinAll(IEnumerable<Task> joins){foreach(var completion in joins)Join(completion);}
    private void Join(Task completion)
    {
        if(!completion.Wait(deadline))throw new TimeoutException("Owned literal music preparation deadline.");
        completion.GetAwaiter().GetResult();
    }
}
}
