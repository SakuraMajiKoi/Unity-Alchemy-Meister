#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Native223/004862B0 writes these fields into a distinct command tree.
// Only reviewed fields are modeled: untouched native record tail is not guessed.
// Surface allocation, raster/shader execution and session activation stay separate.
internal sealed partial class Sys4NativeSurfaceTransitionQueue
{
    internal readonly struct Command
    {
        internal readonly int Key, Start4, Delay8, DurationC, Surface10;
        internal readonly int FirstA14, FirstB18, CountA1C, CountB20;
        internal readonly Sys4NativeQueueType3.Command? Type3;
        internal readonly Sys4NativeQueueType2.Payload? Type2;
        internal Command(int key,int start,int delay,int duration,int surface,
            int firstA,int countA,int firstB,int countB,Sys4NativeQueueType3.Command? type3=null,Sys4NativeQueueType2.Payload? type2=null)
        {Key=key;Start4=start;Delay8=delay;DurationC=duration;Surface10=surface;
            FirstA14=firstA;CountA1C=countA;FirstB18=firstB;CountB20=countB;Type3=type3;Type2=type2;}
        internal Command WithStart(int start)=>new Command(Key,start,Delay8,DurationC,Surface10,
            FirstA14,CountA1C,FirstB18,CountB20,Type3,Type2);
        internal Command Completed()=>new Command(Key,Start4,Delay8,0,Surface10,
            FirstA14,CountA1C,FirstB18,CountB20,null,Type2);
    }

    private readonly SortedDictionary<int,Command> commands=new SortedDictionary<int,Command>();
    private readonly Sys4NativeGraphicsWaitState? manager;
    private int enqueueDepth;
    internal Sys4NativeSurfaceTransitionQueue(Sys4NativeGraphicsWaitState? manager=null)=>this.manager=manager;
    internal bool IsOwnedBy(Sys4TransitionState control)=>manager!=null&&manager.IsOwnedBy(control);
    internal bool IsOwnedBy(Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(manager,owner);
    private int[]? preparedKeys;
    internal void PrepareKeyTraversal()
    {if(preparedKeys==null){preparedKeys=new int[commands.Count];commands.Keys.CopyTo(preparedKeys,0);}}
    internal ReadOnlySpan<int> PreparedKeys=>preparedKeys??throw new InvalidOperationException("Queue key traversal requires preparation.");
    internal int Count=>commands.Count;
    internal bool Type3Enabled {get;private set;}
    internal void EnableType3()=>Type3Enabled=true;
    // 964: the two effect files of a shader 2 device, for a session that a load builds from this one. Null at a lower level.
    internal (byte[] Alpha201,byte[] Blur203)? Effects964 {get;private set;}
    internal void EnableType3(byte[] alpha201,byte[] blur203){Type3Enabled=true;Effects964=(alpha201,blur203);}
    internal IEnumerable<Command> OrderedCommands=>commands.Values;

    // 486800 (0x24F): the same tree and target step; the operand checks come before both.
    internal void Enqueue24F(int[] n,Action<int> prepareTarget)
    {
        Sys4NativeQueueType2.Validate(n);
        enqueueDepth++;
        try
        {
            prepareTarget(n[1]);
            if(!commands.ContainsKey(n[0]))preparedKeys=null;
            commands[n[0]]=new Command(n[0],0,n[8],n[9],n[1],n[2],n[3],n[4],n[5],null,new Sys4NativeQueueType2.Payload(n[6],n[7],n[0]));
            manager?.MarkCommandCreated();
        }
        finally{enqueueDepth--;}
    }
    // 489BB8: a type2 command whose record is missing ends with duration 0.
    internal void Abandon24F(int key)=>commands[key]=commands[key].Completed();

    // 486B90: same signed-key tree as223; prepare target before any command writes.
    internal void Enqueue251(int[] n,Action<int> prepareTarget)
    {
        if(n==null||n.Length!=12)throw new ArgumentException("251 requires twelve operands.");
        enqueueDepth++;
        try
        {
            prepareTarget(n[1]);
            if(!commands.TryGetValue(n[0],out var old))preparedKeys=null;
            var payload=old.Type3??new Sys4NativeQueueType3.Command(n[0]);
            Sys4NativeQueueType3.Write251(payload,n);
            commands[n[0]]=new Command(n[0],0,n[10],n[11],n[1],n[2],n[3],old.FirstB18,old.CountB20,payload);
            manager?.MarkCommandCreated();
        }
        finally{enqueueDepth--;}
    }

    // 004869E0 (0x250): the same tree, target step and record type as 0x251; mode 0 with an angle instead of a center.
    internal void Enqueue250(int[] n,Action<int> prepareTarget)
    {
        if(n==null||n.Length!=10)throw new ArgumentException("250 requires ten operands.");
        enqueueDepth++;
        try
        {
            prepareTarget(n[1]);
            if(!commands.TryGetValue(n[0],out var old))preparedKeys=null;
            var payload=old.Type3??new Sys4NativeQueueType3.Command(n[0]);
            Sys4NativeQueueType3.Write250(payload,n);
            commands[n[0]]=new Command(n[0],0,n[8],n[9],n[1],n[2],n[3],old.FirstB18,old.CountB20,payload);
            manager?.MarkCommandCreated();
        }
        finally{enqueueDepth--;}
    }

    // 004862B0:the target step (004862BB..004862FA,see Sys4NativeQueueTargetPreparation) precedes the record
    // write even when replacing an existing key;004863C5 then sets B574=1 unconditionally (also on replacement).
    internal void Enqueue(int key,int surface,int firstA,int countA,int firstB,int countB,
        int delay,int duration,Action<int> prepareTarget)
    {
        // The target callback precedes command commit and may reenter. Track
        // only this lifetime for checkpoint refusal; preserve callback/order,
        // nested mutation and exception behavior.
        enqueueDepth++;
        try
        {
            prepareTarget(surface);
            if(!commands.TryGetValue(key,out _))preparedKeys=null;
            commands[key]=new Command(key,0,delay,duration,surface,firstA,countA,firstB,countB);
            manager?.MarkCommandCreated();
        }
        finally{enqueueDepth--;}
    }

    // Native worker initializes zero start before any nested target BeginScene.
    // Clock zero therefore leaves the sentinel zero for another manager visit.
    internal Command Visit(int key,uint clock)
    {
        var command=commands[key];
        if(command.Start4==0)
        {command=command.WithStart(unchecked((int)clock));commands[key]=command;}
        return command;
    }

    // Call only at native type0 branch after successful selected-target Begin.
    // This is timing control, not an alpha/raster approximation.
    internal bool SamplePendingAfterTargetBegin(int key,uint clock,int forceB578)
    {
        var command=commands[key];
        if(Sys4NativeQueueProgress.Pending(command,clock,forceB578))return true;
        commands[key]=command.Completed();
        return false;
    }

    // Native224 clears this entire tree; object retirement is not a queue API.
    // Native clear does not itself dirty presentation or consume manager flags.
    internal void Clear(){commands.Clear();preparedKeys=null;}
}
}
