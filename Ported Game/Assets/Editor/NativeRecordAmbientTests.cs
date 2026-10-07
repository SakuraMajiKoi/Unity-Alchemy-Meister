using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeRecordAmbientTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-records.bin"));
        var count=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native record ambient: "+message);}
        Check(count==2048&&input.Length==4+752*count&&oracle.Length==4+984*count,"complete independent ambient fixture");
        Sys4NativeRotationMath.Prepare();var words=new uint[185];var actual=new uint[185];
        for(var n=0;n<count;n++)
        {
            var a=4+752*n;var b=4+984*n;
            for(var i=0;i<185;i++)words[i]=BitConverter.ToUInt32(input,a+4*i);
            var clock=BitConverter.ToUInt32(input,a+740);var force=BitConverter.ToUInt32(input,a+744);var previous=BitConverter.ToUInt32(input,a+748);
            var manager=new Sys4NativeGraphicsWaitState();var record=new Sys4NativeRecordMatrices(manager,words);
            manager.ObserveClock(previous);manager.CaptureManagerClock(clock);if(force==1)manager.RequestForceCompletion();manager.BeginManager(true);
            Check(record.PrepareFiniteMatrices(clock,false),"finite preparation first");
            var ambient=record.PrepareAmbientOutputs(clock,false);Check(ambient==((words[0]&4)!=0),"ambient flag owns preparation");record.CopyWordsTo(actual);
            for(var i=0;i<185;i++)Check(actual[i]==BitConverter.ToUInt32(oracle,b+4*i),"independent ambient raw word "+n+"/"+i);
            Check(record.PreparedArgb==BitConverter.ToUInt32(oracle,b+740),"finite-derived local color");
            for(var i=0;i<4;i++)Check(record.PreparedRectangleWord(i)==BitConverter.ToUInt32(oracle,b+744+4*i),"finite-derived local rectangle");
            Check(manager.DirtyB574==BitConverter.ToUInt32(oracle,b+760)&&manager.PendingB57C==BitConverter.ToUInt32(oracle,b+764),"ambient dirty/finite pending");
            if(ambient)for(var i=0;i<48;i++)Check(record.AmbientMatrixWord(i/16,i%16)==BitConverter.ToUInt32(oracle,b+768+4*i),"independent ambient matrix "+n+"/"+i);
            manager.EndManager();
        }
        Array.Clear(words,0,185);var owner=new Sys4NativeGraphicsWaitState();var state=new Sys4NativeRecordMatrices(owner,words);
        state.SetAmbientColor(5,0x11223344);state.SetAmbientAtlas(40,28,7);state.SetAmbientScale(100,2,3,1);
        state.SetAmbientRotation(300,0,0,1);state.SetAmbientTranslation(100,3,4,0);
        Check(state.Word(0)==4&&owner.PendingB57C==0,"ambient setters act on inactive record without activating/pending");
        Check(state.Word(0x264)==0x40400000&&state.Word(0x2c4)==0x40800000&&state.Word(0x244)==0&&state.Word(0x24c)==0x3f800000,"separate retained ambient targets");
        //Reset leaves four non-atlas start words intact; observe them from a
        //retained copy rather than setters which deliberately reset own start.
        var resetWords=new uint[185];state.CopyWordsTo(resetWords);
        resetWords[0x20c/4]=101;resetWords[0x210/4]=102;resetWords[0x214/4]=103;resetWords[0x218/4]=104;
        state=new Sys4NativeRecordMatrices(owner,resetWords);
        owner.BeginManager(true);state.ClearAmbient();
        Check(owner.DirtyB574==0&&state.Word(0)==0,"clear existing ambient record does not dirty or activate");
        for(var at=0x21c;at<=0x230;at+=4)Check(state.Word(at)==0,"clear atlas start/five periods");
        Check(state.Word(0x20c)==101&&state.Word(0x210)==102&&state.Word(0x214)==103&&state.Word(0x218)==104,"clear preserves four non-atlas starts");
        Check(state.Word(0x238)==28&&state.Word(0x240)==0x11223344&&state.Word(0x264)==0x40400000,"clear retains metadata/color/matrices");owner.EndManager();
        for(var at=0x6c;at<=0x1ac;at+=0x40)for(var i=0;i<16;i++)words[at/4+i]=i%5==0?0x3f800000u:0u;
        words[0]=1;state=new Sys4NativeRecordMatrices(owner,words);state.SetAnchor(10,20,0);
        state.SetAmbientScale(100,2,3,1);state.SetAmbientTranslation(100,3,4,0);
        var pivot=new Sys4PreparedAmbientWindowPivotHost(state,owner,()=>1,()=>throw new Exception("outer bypass"),()=>throw new Exception("outer bypass"));
        var host=new Sys4PreparedRecordMatrixHost(state,owner,()=>new Sys4NativeAdjustedPivot(10,20,0),()=>false,pivot,()=>false);
        void Pass(uint clock){owner.CaptureManagerClock(clock);owner.BeginManager(true);host.Update(clock);}
        Pass(100);Check(host.MatrixWord(12)==0&&host.MatrixWord(13)==0&&owner.PendingB57C==0,"ambient starts do not raise finite wait");owner.EndManager();
        Pass(150);Check(host.MatrixWord(0)==0x40000000&&host.MatrixWord(5)==0x40400000&&host.MatrixWord(12)==0xc0e00000&&host.MatrixWord(13)==0xc2100000,"finite then ambient pivot/scale/translation native composition");
        state.SetAmbientColor(5,0x11223344);state.SetAmbientRotation(300,0,0,1);state.SetAmbientAtlas(40,28,7);
        host.Update(150);
        for(var i=0;i<1000;i++)host.Update(150);var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var i=0;i<10000;i++)host.Update(150);allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
        Check(allocated==0,"prewarmed complete ambient composition zero allocations");owner.EndManager();
        var incomplete=new Sys4PreparedRecordMatrixHost(state,owner,()=>throw new Exception("must reject first"),()=>false);
        owner.BeginManager(true);var rejected=false;try{incomplete.Update(owner.ClockB56C);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&!incomplete.MatrixReady,"missing reached ambient owners reject before finite producer");owner.EndManager();
        state.SetAmbientAtlas(40,28,0);owner.BeginManager(true);rejected=false;
        try{host.Update(owner.ClockB56C);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&state.Word(0x21c)==0&&!host.MatrixReady,"invalid atlas rejects before starts/matrix publication");owner.EndManager();
        File.WriteAllText(Path.Combine(output,"native-record-ambient-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"allocationBytes\":"+allocated+",\"scope\":\"Independent integer/rational24 ambient raw/local/matrices and supplied-owner composition; hardware rotation witnesses; no physical draw/VM/production/native-video/FPS acceptance\"}");
    }
}
