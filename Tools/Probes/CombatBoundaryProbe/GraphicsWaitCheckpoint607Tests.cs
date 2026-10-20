using System.Text.Json;
using Kamidori.Scripting;

internal static class GraphicsWaitCheckpoint607Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GraphicsCheckpoint607: "+name);}
        byte[] Capture(Sys4NativeGraphicsWaitState wait,Sys4TransitionState control)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))wait.WriteWorkspaceState(w,control);return s.ToArray();}
        Sys4NativeGraphicsWaitState Restore(byte[] packet,out Sys4TransitionState control)
        {using var s=new MemoryStream(packet);using var r=new BinaryReader(s);var wait=Sys4NativeGraphicsWaitState.ReadWorkspaceState(r,out control);Check(s.Position==s.Length,"component exact extent");return wait;}
        void Put(byte[] packet,int offset,int value)=>BitConverter.GetBytes(value).CopyTo(packet,offset);
        // Independent explicit byte-offset oracle. The 4 aliased words appear
        // only at26/30/34/38; there is no redundant manager copy to reconcile.
        var empty=new byte[103];empty[0]=(byte)'K';empty[1]=(byte)'W';empty[2]=(byte)'G';empty[3]=(byte)'1';empty[4]=1;
        var c=new Sys4TransitionState();var m=new Sys4NativeGraphicsWaitState(c);
        Check(Capture(m,c).SequenceEqual(empty),"empty packet equals fixed 103-byte layout oracle");
        var e=Restore(empty,out var ec);Check(e.IsOwnedBy(ec)&&!e.IsOwnedBy(c)&&!e.ManagerPassActive&&ec.Current==null&&!ec.IsBlocking,"fresh pair and empty derived state");
        var bytes=new byte[145];empty.CopyTo(bytes,0);
        Put(bytes,5,-1);Put(bytes,9,-16);Put(bytes,13,1);Put(bytes,17,1);Put(bytes,21,unchecked((int)0x80000410));bytes[25]=1;
        Put(bytes,26,1);Put(bytes,30,int.MinValue);Put(bytes,34,-7);Put(bytes,38,unchecked((int)0x80010002));Put(bytes,42,2);
        for(var n=0;n<14;n++)Put(bytes,46+n*4,n+1);bytes[102]=1;
        Put(bytes,103,0x28);Put(bytes,107,int.MinValue);Put(bytes,111,int.MaxValue);Put(bytes,115,-8);
        Put(bytes,119,-17);Put(bytes,123,4);Put(bytes,127,-2);bytes[131]=0;
        Put(bytes,132,-13);Put(bytes,136,unchecked((int)0xfedcba98));Put(bytes,140,-99);bytes[144]=0;
        var restored=Restore(bytes,out var control);var request=control.Current!;
        Check(restored.ClockB56C==uint.MaxValue&&restored.PreviousClockB570==0xfffffff0&&restored.DirtyB574==1&&restored.PendingB57C==1,"independent wait fields");
        Check(control.NativeControlFlags==0x80000410&&control.EffectsSuppressed&&control.ElapsedTicks==2&&control.IsBlocking,"flags suppression elapsed and derived blocking");
        Check(restored.ForceB578==1&&restored.OriginB580==0x80000000&&restored.DelayB584==-7&&restored.FlagsB588==0x80010002,"signed alias payloads retain unsigned views");
        Check(new[]{control.TransitionCount,control.AnimatedTransitionCount,control.ImmediateTransitionCount,control.Opcode21Count,control.Opcode22Count,control.Opcode24Count,control.Opcode25Count,control.Opcode28Count,control.StripedTransitionSetupFailureCount,control.Opcode21CCount,control.Opcode238Count,control.Opcode24ECount,control.Opcode243Count,control.CompletedTransitionCount}.SequenceEqual(Enumerable.Range(1,14)),"all14 producer counters plus separately stored elapsed");
        Check(request.Opcode==0x28&&request.SourceId==int.MinValue&&request.DestinationId==int.MaxValue&&request.NativeMode==-8&&request.RawDuration==-17&&request.DurationTicks==4&&request.PixelStep==-2&&!request.Immediate&&request.ImmediateSourceId==-13&&request.ImmediateColor==0xfedcba98&&request.SegmentCount==-99&&!request.SetupSucceeded,"all12 request properties preserved without guessed ranges");
        Check(Capture(restored,control).SequenceEqual(bytes),"explicit packet survives byte-exact output");
        control.SetNative238(77);Check(restored.DelayB584==77&&restored.OriginB580==0,"transition writes same manager alias storage");
        restored.SetDelay(-19);restored.SetFlags(0xf0ffffff);Check(control.NativeField55E08==-19&&control.NativeField55E0C==unchecked((int)0xf0ffffff),"manager writes same transition aliases");
        control.SetNative24E(0);control.NativeField55DFC=0;restored.RequestForceCompletion();
        Check(control.NativeField55DFC==1&&control.NativeField55E08==0,"manager force request mutates same control words");
        control.NativeField55DFC=-7;Check(restored.ForceB578==-7,"transition raw force word visible through manager");
        restored.BeginManager(true);restored.EndManager();Check(control.NativeField55DFC==0,"completed manager clears same force alias");
        control.ApplyNative243();Check(restored.ForceB578==1,"transition force command mutates same manager word");
        var before=Capture(restored,control);using(var stream=new MemoryStream())using(var w=new BinaryWriter(stream))
        {var rejected=false;try{restored.WriteWorkspaceState(w,new Sys4TransitionState());}catch(InvalidOperationException){rejected=true;}Check(rejected&&stream.Length==0&&Capture(restored,control).SequenceEqual(before),"foreign owner rejected before bytes or mutation");}
        Check(restored.BeginManager(true),"active pass fixture begins");using(var stream=new MemoryStream())using(var w=new BinaryWriter(stream))
        {var rejected=false;try{restored.WriteWorkspaceState(w,control);}catch(InvalidOperationException){rejected=true;}Check(rejected&&stream.Length==0&&restored.ManagerPassActive,"active pass refused without ending it");}restored.EndManager();
        var delayed=new Sys4TransitionState();var dm=new Sys4NativeGraphicsWaitState(delayed);dm.CaptureManagerClock(99);dm.CaptureManagerClock(100);dm.SetDelay(5);
        Check(dm.QueryPending()&&delayed.NativeField55E04==100,"literal initial deadline origin");var copy=Restore(Capture(dm,delayed),out var dc);
        foreach(var sample in new[]{(Clock:105u,Pending:true),(Clock:106u,Pending:false)})
        {dm.ObserveClock(sample.Clock);copy.ObserveClock(sample.Clock);Check(dm.QueryPending()==sample.Pending&&copy.QueryPending()==sample.Pending,"native inclusive deadline continuation");}
        Check(dc.NativeField55E08==0&&dc.NativeField55E04==0&&!copy.ManagerPassActive,"expired deadline aliases cleared");
        var finite=new Sys4TransitionState();var fm=new Sys4NativeGraphicsWaitState(finite);fm.BeginManager(true);fm.ReportFiniteRecord(3,0,true);fm.EndManager();
        var fc=Restore(Capture(fm,finite),out _);Check(fc.PendingB57C==1&&fc.DirtyB574==1&&fc.QueryPending(),"finite pending survives inactive boundary");
        Check(!fc.BeginManager(false)&&fc.PendingB57C==1,"failed device begin retains pending");fc.BeginManager(true);fc.EndManager();Check(!fc.QueryPending(),"successful new empty pass clears pending");
        var t=new Sys4TransitionState();var tm=new Sys4NativeGraphicsWaitState(t);t.Begin(0x21,7,9,4);t.AdvanceTick();
        var tc=Restore(Capture(tm,t),out var tr);Check(tr.ElapsedTicks==1&&tr.IsBlocking&&tr.TransitionCount==1&&tr.Opcode21Count==1,"animated producer state captured at tick1");
        Check(tr.AdvanceTick()&&tr.AdvanceTick()&&!tr.AdvanceTick()&&tr.ElapsedTicks==4&&tr.CompletedTransitionCount==1&&!tr.IsBlocking,"explicit remaining transition ticks and completion");
        t.EffectsSuppressed=true;t.Begin(0x25,-3,-4,-99);Restore(Capture(tm,t),out var immediate);
        Check(immediate.Current!.Immediate&&!immediate.IsBlocking&&immediate.Current.ImmediateSourceId==-4&&immediate.ImmediateTransitionCount==1,"suppressed immediate request remains nonblocking");
        var stripe=new Sys4TransitionState();var sm=new Sys4NativeGraphicsWaitState(stripe);Check(!stripe.TryBeginStripedAnimated(5,3,0,8,8)&&stripe.TryBeginStripedAnimated(5,2,0,8,8),"striped setup failure then valid request");
        stripe.SetStripedDuration(3);stripe.AdvanceTick();Restore(Capture(sm,stripe),out var sr);
        Check(sr.Current!.SegmentCount==4&&sr.StripedTransitionSetupFailureCount==1&&sr.Opcode28Count==2&&sr.AdvanceTick()&&!sr.AdvanceTick(),"striped request count and exact remaining completion");
        var stable=Capture(m,c);
        foreach(var offset in new[]{0,4,13,17,25,102,131,144})
        {
            var corrupt=(byte[])bytes.Clone();corrupt[offset]=2;var rejected=false;
            try{Restore(corrupt,out _);}catch(InvalidDataException){rejected=true;}
            Check(rejected&&Capture(m,c).SequenceEqual(stable),"bad format/latch/flag rejected without live-owner mutation");
        }
        for(var length=0;length<bytes.Length;length++)
        {var rejected=false;try{Restore(bytes.AsSpan(0,length).ToArray(),out _);}catch(EndOfStreamException){rejected=true;}Check(rejected,"every truncated packet rejected");}
        using(var envelope=new MemoryStream())
        {envelope.Write(bytes);envelope.WriteByte(0x7a);envelope.Position=0;using var reader=new BinaryReader(envelope);Sys4NativeGraphicsWaitState.ReadWorkspaceState(reader,out _);Check(envelope.Position==145&&reader.ReadByte()==0x7a,"enclosing checkpoint owns extent and trailing data");}
        File.WriteAllText(Path.Combine(output,"graphics-wait-checkpoint607.json"),JsonSerializer.Serialize(new{status="PASS",checks,emptyBytes=103,requestBytes=145,
            scope="Pure quiescent transition/graphics-wait workspace component; fixed independent byte layout, field and next-tick/deadline expectations, alias lifetime, malformed input and capture refusal. No full VM/queue/raster/timer/journal/save integration or native save/gameplay acceptance."}));
        Console.WriteLine($"PASS {checks} graphics-wait component checks");
    }
}
