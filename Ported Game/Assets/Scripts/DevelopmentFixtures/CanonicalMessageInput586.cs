#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Established route fixture input choices, not native timing constants.
internal sealed class CanonicalMessageInput586
{
    private readonly Action<bool> queueLeftEdge;
    private int pendingPasses;
    private readonly int firstPendingPasses,laterPendingPasses;
    internal int Waits{get;private set;}internal int Clicks{get;private set;}
    internal CanonicalMessageInput586(Action<bool> queueLeftEdge,int firstPendingPasses=40,int laterPendingPasses=2)
    {
        this.queueLeftEdge=queueLeftEdge??throw new ArgumentNullException(nameof(queueLeftEdge));
        if(firstPendingPasses<=0||laterPendingPasses<=0)throw new ArgumentOutOfRangeException(nameof(firstPendingPasses));
        this.firstPendingPasses=firstPendingPasses;this.laterPendingPasses=laterPendingPasses;
    }
    internal void Observe(Sys4VmTrace trace)
    {
        if(trace.StopLabel=="native-message-wait-requested"){Waits++;pendingPasses=0;}
        else if(trace.StopLabel=="native-message-wait-pending")
        {if(++pendingPasses==(Clicks==0?firstPendingPasses:laterPendingPasses))queueLeftEdge(true);}
        else if(trace.StopLabel=="native-message-wait-completed"){Clicks++;queueLeftEdge(false);}
    }
}
}
