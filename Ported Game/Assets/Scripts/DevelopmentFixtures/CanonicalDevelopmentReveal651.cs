#nullable enable
using System;
namespace Kamidori.Runtime.Fixtures
{
// Ordinary native reveal click (004070A0), never direct text/state mutation.
// The authored0x72 wait and its separate acknowledgment remain unchanged.
internal sealed class CanonicalDevelopmentReveal651
{
    private readonly Action<bool> queueLeft;
    private int queuedShow=-1;
    internal bool AwaitingCompletion{get;private set;}
    internal int Clicks{get;private set;}internal int Completions{get;private set;}
    internal CanonicalDevelopmentReveal651(Action<bool> queueLeft){this.queueLeft=queueLeft??throw new ArgumentNullException(nameof(queueLeft));}
    internal void Observe(string label,uint opcode,int show,int latch,uint flags,int leftBinding)
    {
        if(label=="native-timed-text-click-completed"&&AwaitingCompletion)
        {
            if(show!=queuedShow||latch!=1||(flags&0x20000000)!=0)throw new InvalidOperationException("Development reveal click completion contract changed.");
            queueLeft(false);AwaitingCompletion=false;Completions++;return;
        }
        if(label=="native-message-wait-requested"&&AwaitingCompletion)
            throw new InvalidOperationException("Development reveal edge was not acknowledged before the separate message wait.");
        if(label!="native-timed-text-pending")return;
        if(opcode is not (0x6E or 0x196)||show<=0||latch!=0||(flags&0x20000000)==0||leftBinding!=0)
            throw new InvalidOperationException("Development reveal requires the verified native timed-text/left-edge contract.");
        if(AwaitingCompletion)
        {if(show!=queuedShow)throw new InvalidOperationException("Development reveal owner changed before completion.");return;}
        if(show==queuedShow)throw new InvalidOperationException("Development reveal cannot repeat a completed text edge.");
        queuedShow=show;AwaitingCompletion=true;Clicks++;queueLeft(true);
    }
}
}
