using System;
using System.IO;
using Kamidori.Scripting;

internal static class NativeRecordColorAtlasTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-records.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native record local output: "+message);}
        Check(cases==2048&&input.Length==4+748*cases&&oracle.Length==4+768*cases,"complete independent integer fixture");
        var source=new uint[185];var result=new uint[185];
        for(var n=0;n<cases;n++)
        {
            var a=4+748*n;var b=4+768*n;
            for(var p=0;p<185;p++)source[p]=BitConverter.ToUInt32(input,a+4*p);
            var clock=BitConverter.ToUInt32(input,a+740);var force=BitConverter.ToUInt32(input,a+744);
            var manager=new Sys4NativeGraphicsWaitState();var record=new Sys4NativeRecordMatrices(manager,source);
            manager.ObserveClock(clock);if(force==1)manager.RequestForceCompletion();manager.BeginManager(true);
            Check(record.PrepareFiniteMatrices(clock,false),"active copied record preparation");
            record.CopyWordsTo(result);
            for(var p=0;p<185;p++)Check(result[p]==BitConverter.ToUInt32(oracle,b+4*p),"independent retained raw word");
            Check(record.PreparedArgb==BitConverter.ToUInt32(oracle,b+740),"independent local color");
            for(var p=0;p<4;p++)Check(record.PreparedRectangleWord(p)==BitConverter.ToUInt32(oracle,b+744+4*p),"independent local rectangle");
            Check(manager.DirtyB574==BitConverter.ToUInt32(oracle,b+760)&&manager.PendingB57C==BitConverter.ToUInt32(oracle,b+764),"native dirty/pending owner");
            manager.EndManager();
        }
        // Actual authored Crossed Swords239 numeric values; no resource pixels decoded.
        var owner=new Sys4NativeGraphicsWaitState();source[0]=1;source[0x34/4]=0;
        source[0x4c/4]=source[0x54/4]=source[0x50/4]=source[0x58/4]=source[0x5c/4]=0;
        source[0x2d0/4]=0;source[2]=source[3]=0;source[4]=source[5]=128;
        var crossed=new Sys4NativeRecordMatrices(owner,source);crossed.SetTimedAtlas(0,1000,28,7,0);
        void Pass(uint clock){owner.ObserveClock(clock);owner.BeginManager(true);crossed.PrepareFiniteMatrices(clock,false);}
        Pass(100);Check(crossed.PreparedRectangleWord(2)==0&&crossed.Word(0x10)==128&&owner.PendingB57C==1,"strict start hides local only and keeps native wait");owner.EndManager();
        Pass(600);Check(crossed.PreparedRectangleWord(1)==256&&crossed.PreparedRectangleWord(3)==384&&crossed.Word(0xc)==0,"authored half-time frame14 local rectangle");owner.EndManager();
        Pass(1100);Check(crossed.Word(0x10)==0&&crossed.Word(0x14)==0&&crossed.Word(0)==1&&owner.PendingB57C==0,"authored final collapse/raw writeback/wait completion");owner.EndManager();
        crossed.SetDraw(90000,0,0,128,128,0,0,0);crossed.SetTimedColor(0,1000,0x00102030);crossed.SetTimedAtlas(0,1000,28,7,1);
        Pass(2000);owner.EndManager();Pass(2500);
        for(var n=0;n<1000;n++)crossed.PrepareFiniteMatrices(2500,false);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)crossed.PrepareFiniteMatrices(2500,false);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"active color/atlas/matrix ownership allocations");owner.EndManager();
        var invalid=new Sys4NativeRecordMatrices(owner,source);invalid.SetTimedAtlas(0,1000,28,0,0);
        owner.ObserveClock(3000);owner.BeginManager(true);var rejected=false;
        try{invalid.PrepareFiniteMatrices(3000,false);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&invalid.Word(0x34)==0&&invalid.Word(0x5c)==1000,"invalid positive atlas rejects before mutation");owner.EndManager();
        File.WriteAllText(Path.Combine(output,"native-record-color-atlas-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Independent raw185-word/local color/rectangle and finite clock/dirty/pending proof; authored239 values; no physical draw/VM/prefix/production/native-video/FPS acceptance\"}");
    }
}
