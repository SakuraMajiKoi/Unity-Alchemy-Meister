using System.Text.Json;
using Kamidori.Scripting;

internal static class QueueCheckpoint608Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("QueueCheckpoint608: "+name);}
        byte[] Capture(Sys4NativeSurfaceTransitionQueue q,Sys4NativeGraphicsWaitState m)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))q.WriteWorkspaceState(w,m,8);return s.ToArray();}
        Sys4NativeSurfaceTransitionQueue Restore(byte[] b,Sys4NativeGraphicsWaitState m,int limit=2)
        {using var s=new MemoryStream(b);using var r=new BinaryReader(s);var q=Sys4NativeSurfaceTransitionQueue.ReadWorkspaceState(r,m,limit);Check(s.Position==s.Length,"packet exact extent");return q;}
        void Put(byte[] b,int at,int value)=>BitConverter.GetBytes(value).CopyTo(b,at);
        var control=new Sys4TransitionState();var manager=new Sys4NativeGraphicsWaitState(control);var queue=new Sys4NativeSurfaceTransitionQueue(manager);
        var empty=new byte[]{(byte)'K',(byte)'Q',(byte)'W',(byte)'1',1,0,0,0,0,0};
        Check(Capture(queue,manager).SequenceEqual(empty),"independent fixed empty packet");
        var fresh=Restore(empty,manager,0);Check(fresh.IsOwnedBy(manager)&&fresh.IsOwnedBy(control)&&fresh.Count==0,"fresh queue uses selected manager/transition");
        bool Unprepared(Sys4NativeSurfaceTransitionQueue q){try{_ =q.PreparedKeys.Length;return false;}catch(InvalidOperationException){return true;}}
        Check(Unprepared(fresh),"unprepared empty traversal stays unavailable");queue.PrepareKeyTraversal();var preparedEmpty=(byte[])empty.Clone();preparedEmpty[5]=1;
        Check(Capture(queue,manager).SequenceEqual(preparedEmpty)&&Restore(preparedEmpty,manager,0).PreparedKeys.Length==0,"prepared empty traversal survives");
        var packet=new byte[82];empty.CopyTo(packet,0);packet[5]=1;Put(packet,6,2);
        var row0=new[]{-7,0,10,20,500,31,41,51,61};var row1=new[]{int.MaxValue,int.MinValue,-1,-2,-3,-4,-5,-6,-7};
        for(var n=0;n<9;n++){Put(packet,10+n*4,row0[n]);Put(packet,46+n*4,row1[n]);}
        var loaded=Restore(packet,manager);var rows=loaded.OrderedCommands.ToArray();
        int[] Words(Sys4NativeSurfaceTransitionQueue.Command c)=>new[]{c.Key,c.Start4,c.Delay8,c.DurationC,c.Surface10,c.FirstA14,c.FirstB18,c.CountA1C,c.CountB20};
        Check(Words(rows[0]).SequenceEqual(row0)&&Words(rows[1]).SequenceEqual(row1),"all numeric command fields and signed key order");
        Check(loaded.PreparedKeys.SequenceEqual(new[]{-7,int.MaxValue})&&Capture(loaded,manager).SequenceEqual(packet),"prepared keys and explicit packet exact output");
        Check(loaded.Visit(-7,0).Start4==0&&loaded.Visit(-7,42).Start4==42&&loaded.Visit(-7,99).Start4==42,"zero-clock sentinel and retained lazy start");
        Check(loaded.PreparedKeys.SequenceEqual(new[]{-7,int.MaxValue}),"value visits retain prepared traversal");
        var callbacks=0;loaded.Enqueue(-7,8,1,2,3,4,5,7,_=>callbacks++);
        Check(callbacks==1&&loaded.PreparedKeys.Length==2&&loaded.OrderedCommands.First().Start4==0&&manager.DirtyB574==1,"existing-key replacement prepares first and retains traversal");
        loaded.Enqueue(9,8,1,2,3,4,5,7,_=>callbacks++);Check(Unprepared(loaded)&&loaded.Count==3,"new key invalidates traversal");
        loaded.PrepareKeyTraversal();loaded.Clear();Check(Unprepared(loaded)&&loaded.Count==0,"clear invalidates traversal");
        void Refused(Sys4NativeSurfaceTransitionQueue q,Sys4NativeGraphicsWaitState expected,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var rejected=false;try{q.WriteWorkspaceState(w,expected,8);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Length==0,name);}
        Refused(new Sys4NativeSurfaceTransitionQueue(),manager,"unowned queue rejected before bytes");Refused(queue,new Sys4NativeGraphicsWaitState(),"foreign manager rejected before bytes");
        manager.BeginManager(true);Refused(queue,manager,"active manager capture rejected before bytes");
        using(var s=new MemoryStream(empty))using(var r=new BinaryReader(s))
        {var rejected=false;try{Sys4NativeSurfaceTransitionQueue.ReadWorkspaceState(r,manager,0);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Position==0,"active manager restore refused before reading");}manager.EndManager();
        var partial=new Sys4NativeSurfaceTransitionQueue(manager);var failure=new IOException("Owned target preparation failure");
        var retained=false;try{partial.Enqueue(1,70,0,1,0,1,0,1,_=>{Refused(partial,manager,"target callback capture rejected before command commit");throw failure;});}catch(IOException ex){retained=ReferenceEquals(ex,failure);}
        Check(retained&&partial.Count==0&&Capture(partial,manager).SequenceEqual(empty),"target failure preserves exception and queue; transaction closes");
        var order=new List<int>();partial.Enqueue(1,70,0,1,0,1,0,1,_=>{
            order.Add(1);partial.Enqueue(2,71,0,1,0,1,0,1,__=>{order.Add(2);Refused(partial,manager,"nested target preparation refuses capture");});
            Refused(partial,manager,"outer transaction stays active after nested enqueue");order.Add(3);
        });
        Check(order.SequenceEqual(new[]{1,2,3})&&partial.Count==2,"nested callback ordering and command commits unchanged");
        Check(Restore(Capture(partial,manager),manager).Count==2,"completed nested transaction capture allowed");
        using(var s=new MemoryStream())using(var w=new BinaryWriter(s))
        {var rejected=false;try{partial.WriteWorkspaceState(w,manager,1);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Length==0,"capture command budget refused before bytes");}
        // Pair with607 without invoking a target callback or reconstructing any
        // physical resource. A fixed timeline checks the numeric continuation.
        var timeline=new Sys4NativeSurfaceTransitionQueue(manager);timeline.Enqueue(4,80,0,1,1,1,5,7,_=>{});timeline.PrepareKeyTraversal();timeline.Visit(4,100);
        manager.CaptureManagerClock(110);byte[] managerPacket;
        using(var s=new MemoryStream()){using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))manager.WriteWorkspaceState(w,control);managerPacket=s.ToArray();}
        Sys4NativeGraphicsWaitState restoredManager;Sys4TransitionState restoredControl;
        using(var s=new MemoryStream(managerPacket))using(var r=new BinaryReader(s))restoredManager=Sys4NativeGraphicsWaitState.ReadWorkspaceState(r,out restoredControl);
        var joined=Restore(Capture(timeline,manager),restoredManager);Check(joined.IsOwnedBy(restoredControl)&&!joined.IsOwnedBy(control),"queue restore joins fresh paired607manager");
        Check(joined.SamplePendingAfterTargetBegin(4,111,0)&&!joined.SamplePendingAfterTargetBegin(4,112,0)&&joined.OrderedCommands.Single().DurationC==0,"explicit signed queue deadline retains then completes");
        joined.Enqueue(5,80,0,1,1,1,0,8,_=>{});joined.Visit(5,200);
        restoredManager.RequestForceCompletion();
        Check(restoredControl.NativeField55DFC==1&&!joined.SamplePendingAfterTargetBegin(5,200,restoredManager.ForceB578)&&joined.OrderedCommands.Last().DurationC==0,"paired manager force completion after restore");
        Check(restoredManager.DirtyB574==1&&manager.ClockB56C==110&&restoredManager.ClockB56C==110,"new queue writes selected manager without aging either clock");
        foreach(var offset in new[]{0,4,5})
        {var b=(byte[])packet.Clone();b[offset]=2;var rejected=false;try{Restore(b,manager);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid header/version/strict traversal flag");}
        foreach(var count in new[]{-1,3,int.MaxValue})
        {var b=(byte[])packet.Clone();Put(b,6,count);var rejected=false;try{Restore(b,manager);}catch(InvalidDataException){rejected=true;}Check(rejected,"negative or over-budget count rejected");}
        foreach(var key in new[]{-7,int.MinValue})
        {var b=(byte[])packet.Clone();Put(b,46,key);var rejected=false;try{Restore(b,manager);}catch(InvalidDataException){rejected=true;}Check(rejected,"duplicate or descending key rejected");}
        for(var length=0;length<packet.Length;length++)
        {var rejected=false;try{Restore(packet.AsSpan(0,length).ToArray(),manager);}catch(EndOfStreamException){rejected=true;}Check(rejected,"every packet truncation rejected");}
        Check(Capture(queue,manager).SequenceEqual(preparedEmpty),"malformed restores leave existing queue unchanged");
        File.WriteAllText(Path.Combine(output,"queue-checkpoint608.json"),JsonSerializer.Serialize(new{status="PASS",checks,emptyBytes=10,rowBytes=36,
            scope="Pure numeric queue packet, explicit byte/field/lazy-time oracle, manager pairing with607, traversal state, nested target callback and failure refusal, malformed packet limits. No physical target/source restore, VM/save consumer or native/frame acceptance."}));
        Console.WriteLine($"PASS {checks} queue component checks");
    }
    internal static void ExistingRegressions(string output)
    {
        Directory.CreateDirectory(output);NativeQueueOwnershipTests.Run(output);NativeSurfaceTransitionQueueTests.Run(output);NativeType0QueueWorkerTests.Run(output);
        var bytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        NativeSurfaceCommandVmTests.Run(Sys4Header.Parse(bytes),output);
    }
}
