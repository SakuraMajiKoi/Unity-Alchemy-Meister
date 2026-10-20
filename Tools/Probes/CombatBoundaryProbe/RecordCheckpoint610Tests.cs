using System.Text.Json;
using Kamidori.Scripting;

internal static class RecordCheckpoint610Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("RecordCheckpoint610: "+name);}
        uint Raw(float v)=>unchecked((uint)BitConverter.SingleToInt32Bits(v));
        byte[] Capture(Sys4NativeRecordMatrices record,Sys4NativeGraphicsWaitState m)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))record.WriteWorkspaceState(w,m);return s.ToArray();}
        Sys4NativeRecordMatrices Restore(byte[] b,Sys4NativeGraphicsWaitState m)
        {using var s=new MemoryStream(b);using var r=new BinaryReader(s);var record=Sys4NativeRecordMatrices.ReadWorkspaceState(r,m);Check(s.Position==s.Length,"component exact extent");return record;}
        Sys4NativeGraphicsWaitState CopyManager(Sys4NativeGraphicsWaitState m,Sys4TransitionState c)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))m.WriteWorkspaceState(w,c);s.Position=0;using var r=new BinaryReader(s);return Sys4NativeGraphicsWaitState.ReadWorkspaceState(r,out _);}
        var bytes=new byte[1235];bytes[0]=(byte)'K';bytes[1]=(byte)'R';bytes[2]=(byte)'M';bytes[3]=(byte)'1';bytes[4]=1;bytes[5]=bytes[6]=1;
        BitConverter.GetBytes(0x12345678u).CopyTo(bytes,7);
        // Explicit offsets, independent of serializer loops, include signaling
        // and quiet NaNs/signed zeros in opaque cache and scratch storage.
        for(var n=0;n<306;n++)BitConverter.GetBytes(unchecked(0x80000000u+(uint)n*0x1020304u)).CopyTo(bytes,11+n*4);
        BitConverter.GetBytes(0x7f800001u).CopyTo(bytes,1215);BitConverter.GetBytes(0x80000000u).CopyTo(bytes,1219);
        var c=new Sys4TransitionState();var m=new Sys4NativeGraphicsWaitState(c);var record=Restore(bytes,m);
        Check(record.IsOwnedBy(m)&&record.PreparedArgb==0x12345678&&m.DirtyB574==0&&m.PendingB57C==0,"fresh manager-linked record with no latch side effects");
        for(var n=0;n<185;n++)Check(record.Word(n*4)==BitConverter.ToUInt32(bytes,11+n*4),"all185 raw words");
        for(var n=0;n<48;n++){Check(record.PreparedWord(n/16,n%16)==BitConverter.ToUInt32(bytes,751+n*4),"all finite matrix words");Check(record.AmbientMatrixWord(n/16,n%16)==BitConverter.ToUInt32(bytes,943+n*4),"all ambient matrix words");}
        for(var n=0;n<4;n++)Check(record.PreparedRectangleWord(n)==BitConverter.ToUInt32(bytes,1135+n*4),"all prepared rectangle words");
        Check(Capture(record,m).SequenceEqual(bytes),"bit-exact packet includes rotation scratch/primitive IEEE payloads");
        var unavailable=(byte[])bytes.Clone();unavailable[5]=unavailable[6]=0;var stale=Restore(unavailable,m);var deniedFinite=false;var deniedAmbient=false;
        try{_ =stale.PreparedArgb;}catch(InvalidOperationException){deniedFinite=true;}try{_ =stale.AmbientMatrixWord(0,0);}catch(InvalidOperationException){deniedAmbient=true;}
        Check(deniedFinite&&deniedAmbient&&Capture(stale,m).SequenceEqual(unavailable),"unready stale cache remains stored but inaccessible");
        void Refused(Sys4NativeGraphicsWaitState expected,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var denied=false;try{record.WriteWorkspaceState(w,expected);}catch(InvalidOperationException){denied=true;}Check(denied&&s.Length==0,name);}
        Refused(new Sys4NativeGraphicsWaitState(),"foreign manager capture refused before bytes");m.BeginManager(true);Refused(m,"active capture refused before bytes");
        using(var s=new MemoryStream(bytes))using(var r=new BinaryReader(s)){var denied=false;try{Sys4NativeRecordMatrices.ReadWorkspaceState(r,m);}catch(InvalidOperationException){denied=true;}Check(denied&&s.Position==0,"active restore refused before read");}m.EndManager();
        void Pass(Sys4NativeRecordMatrices value,Sys4NativeGraphicsWaitState manager,uint clock,bool ambient)
        {manager.CaptureManagerClock(clock);Check(manager.BeginManager(true),"matching manager pass");try{Check(value.PrepareFiniteMatrices(clock,false),"active finite record prepares");if(ambient)Check(value.PrepareAmbientOutputs(clock,false),"ambient output prepares");}finally{manager.EndManager();}}
        var liveControl=new Sys4TransitionState();var lm=new Sys4NativeGraphicsWaitState(liveControl);var raw=new uint[185];Sys4NativeRecordInitializer.ResetWords(raw);var live=new Sys4NativeRecordMatrices(lm,raw);
        live.SetDraw(7,1,2,11,22,0,0,0);live.SetTimedTranslation(0,20,20,40,60);Pass(live,lm,100,false);Pass(live,lm,110,false);
        Check(live.Word(0x34)==100&&live.Word(0x19c)==0&&live.PreparedWord(2,12)==Raw(10)&&live.PreparedRectangleWord(0)==1,"explicit finite midpoint cache and retained base differ");
        var cm=CopyManager(lm,liveControl);var copy=Restore(Capture(live,lm),cm);Pass(live,lm,120,false);Pass(copy,cm,120,false);
        Check(Capture(live,lm).SequenceEqual(Capture(copy,cm))&&copy.PreparedWord(2,12)==Raw(20)&&copy.Word(0x58)==0&&copy.Word(0x34)==0&&cm.PendingB57C==0,"literal finite endpoint and exact continued record/cache");
        live.SetColor(0,0xff010203);live.SetAmbientColor(4,0xff050607);live.SetAmbientTranslation(4,2,4,6);Pass(live,lm,200,true);Pass(live,lm,201,true);
        Check(live.PreparedArgb==0xff030405&&live.AmbientMatrixWord(2,12)==Raw(1)&&live.Word(0x218)==200,"literal ambient midpoint and lazy origin");
        var am=CopyManager(lm,liveControl);var ac=Restore(Capture(live,lm),am);Pass(live,lm,202,true);Pass(ac,am,202,true);
        Check(Capture(live,lm).SequenceEqual(Capture(ac,am))&&ac.PreparedArgb==0xff050607&&ac.AmbientMatrixWord(2,12)==Raw(2),"literal ambient peak and exact continued caches");
        var stable=Capture(record,m);
        foreach(var offset in new[]{0,4,5,6})
        {var bad=(byte[])bytes.Clone();bad[offset]=2;var denied=false;try{Restore(bad,m);}catch(InvalidDataException){denied=true;}Check(denied,"invalid header/version/readiness rejected");}
        var inconsistent=(byte[])bytes.Clone();inconsistent[5]=0;var invalid=false;try{Restore(inconsistent,m);}catch(InvalidDataException){invalid=true;}Check(invalid,"impossible ambient-ready finite-unready state rejected");
        for(var length=0;length<bytes.Length;length++)
        {var denied=false;try{Restore(bytes.AsSpan(0,length).ToArray(),m);}catch(EndOfStreamException){denied=true;}Check(denied,"every packet truncation rejected");}
        Check(Capture(record,m).SequenceEqual(stable),"failed parsing cannot mutate existing owner");
        File.WriteAllText(Path.Combine(output,"record-checkpoint610.json"),JsonSerializer.Serialize(new{status="PASS",checks,packetBytes=1235,
            scope="Pure complete per-record managed storage/readiness packet; fixed offsets/IEEE payloads, literal finite/ambient continuation, manager pairing/refusal/truncation. Parent registry draw/fault barrier, order/revision/source/static math/physical hosts and full VM/save acceptance remain outside."}));
        Console.WriteLine($"PASS {checks} per-record component checks");
    }
    internal static void ExistingRegressions(string output){Directory.CreateDirectory(output);NativeRecordMatrixTests.Run(output);}
}
