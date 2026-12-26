using System;
using System.IO;
using System.Globalization;
#if !UNITY_EDITOR
using System.Text.Json;
#endif
using Kamidori.Scripting;

internal static class NativeConfiguredViewTests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Configured view: "+message);}
        uint Raw(float x)=>(uint)BitConverter.SingleToInt32Bits(x);
        var manager=new Sys4NativeGraphicsWaitState();var view=new Sys4NativeConfiguredViewState(manager);
        Check(view.Count42C==0&&view.First428==0&&view.RecordWord(0)==0&&manager.DirtyB574==1,"native reset and raw flags0");
        foreach(var offset in new[]{0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290})
            for(var n=0;n<16;n++)Check(view.RecordWord(offset+4*n)==(n%5==0?Raw(1):0),"constructor identity matrix");
        Check(view.RecordWord(0x60)==uint.MaxValue&&view.RecordWord(0x64)==uint.MaxValue&&view.RecordWord(0x240)==uint.MaxValue,"constructor retained white/sentinel");
        void Pass(uint clock){manager.ObserveClock(clock);Check(manager.BeginManager(true),"owned successful begin");}
        view.SetTimedTranslation(40,300,560,30,0);
        Check(view.RecordWord(0)==2&&manager.PendingB57C==1&&view.RecordWord(0x34)==0,"embedded finite scheduling does not require active layer bit");
        Pass(100);Check(!view.PrepareFiniteMatrices(100)&&view.RecordWord(0x34)==0&&manager.PendingB57C==0,"zero count skips finite owner entirely");manager.EndManager();
        view.SetRange(int.MaxValue,-1);view.SetPivot(-0f,12.5f,0);
        Check(view.First428==int.MaxValue&&view.Count42C==-1&&view.RecordWord(0x18)==0x80000000,"raw signed range and signed-zero pivot");
        Pass(100);Check(view.PrepareFiniteMatrices(100)&&view.RecordWord(0x34)==100&&manager.PendingB57C==1,"negative nonzero count still prepares embedded view");manager.EndManager();
        Pass(140);view.PrepareFiniteMatrices(140);Check(view.PreparedWord(2,12)==0&&view.RecordWord(0x58)==300,"strict delayed-start boundary");manager.EndManager();
        Pass(277);view.PrepareFiniteMatrices(277);
        Check(view.PreparedWord(2,12)==Raw(Sys4NativeMatrixBlend.Coefficient24(0,560,137,163,300))&&view.RecordWord(0x19c)==0,"intermediate output differs from retained current matrix");manager.EndManager();
        // Scheduling another channel resets shared start but keeps first channel's target/duration.
        view.SetTimedScale(0,100,0.5f,0.75f,1);Check(view.RecordWord(0x34)==0&&view.RecordWord(0x58)==300,"shared channel start reset preserves existing translation");
        Pass(1000);view.PrepareFiniteMatrices(1000);manager.EndManager();
        Pass(1100);view.PrepareFiniteMatrices(1100);
        Check(view.RecordWord(0x50)==0&&view.RecordWord(0x6c)==Raw(0.5f)&&view.RecordWord(0xac)==Raw(1)&&view.RecordWord(0)==2&&manager.PendingB57C==1,"scale endpoint copies current and resets target identity while translation remains pending");manager.EndManager();
        Pass(1340);view.PrepareFiniteMatrices(1340);
        Check(view.RecordWord(0x58)==0&&view.RecordWord(0x19c)==Raw(560)&&view.RecordWord(0x1dc)==0&&view.RecordWord(0)==0&&view.RecordWord(0x34)==0&&manager.PendingB57C==0&&manager.DirtyB574==1,"last endpoint clears finite/start while completion remains dirty");manager.EndManager();
        view.SetTimedTranslation(-10,100,30,40,0);Pass(uint.MaxValue-5);view.PrepareFiniteMatrices(uint.MaxValue-5);
        Check(view.RecordWord(0x58)==0&&view.RecordWord(0x19c)==Raw(30),"unsigned wrapped deadline completes even at first pass");manager.EndManager();
        view.SetTimedScale(0,-1,3,4,5);Pass(10);view.PrepareFiniteMatrices(10);
        Check(view.RecordWord(0x50)==uint.MaxValue&&view.RecordWord(0x6c)==Raw(0.5f)&&view.RecordWord(0)==0,"nonpositive duration clears finite bit without copying target or zeroing raw duration");manager.EndManager();
        view.SetTimedTranslation(60000,100,1,2,3);view.RestoreRecordWord(0x2d0,1);manager.RequestForceCompletion();Pass(20);view.PrepareFiniteMatrices(20);
        Check(view.RecordWord(0x58)==100&&view.RecordWord(0)==2&&manager.PendingB57C==0&&manager.DirtyB574==1,"detached channel excludes force and pending but still dirties");manager.EndManager();
        view.RestoreRecordWord(0x2d0,0);manager.RequestForceCompletion();Pass(21);view.PrepareFiniteMatrices(21);
        Check(view.RecordWord(0x58)==0&&view.RecordWord(0x19c)==Raw(1)&&view.RecordWord(0)==0,"force completes ordinary embedded channel immediately");manager.EndManager();
        view.SetTimedTranslation(0,100,100,200,0);view.RestoreRecordWord(0,6);Pass(50);view.PrepareFiniteMatrices(50);
        Check(manager.PendingB57C==1,"ambient bit4 does not suppress finite pending inside79170");manager.EndManager();
        view.Reset();view.SetRange(0,1);view.SetTimedScale(0,300,0.5f,0.5f,1);
        Pass(0);view.PrepareFiniteMatrices(0);Check(view.RecordWord(0x34)==0,"zero clock sentinel remains zero");manager.EndManager();
        Pass(1);view.PrepareFiniteMatrices(1);Check(view.RecordWord(0x34)==1,"next pass starts zero sentinel at captured nonzero clock");manager.EndManager();
        var rejected=false;try{view.PrepareFiniteMatrices(1);}catch(InvalidOperationException){rejected=true;}Check(rejected,"inactive manager rejects");
        Pass(2);rejected=false;try{view.PrepareFiniteMatrices(3);}catch(InvalidOperationException){rejected=true;}Check(rejected,"foreign clock rejects");
        // 970: the rotation channel (+54) is recovered (Opcodes970Tests); color (+4C) and atlas (+5C) stay refused.
        foreach(var channel in new[]{0x4c,0x5c})
        {
            view.RestoreRecordWord(channel,100);var retained=view.RecordWord(0x34);rejected=false;
            try{view.PrepareFiniteMatrices(2);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&view.RecordWord(0x34)==retained,"unsupported finite color/atlas rejects before mutation");view.RestoreRecordWord(channel,0);
        }
        for(var n=0;n<1000;n++)view.PrepareFiniteMatrices(2);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)view.PrepareFiniteMatrices(2);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prepared finite view allocation");manager.EndManager();
#if UNITY_EDITOR
        File.WriteAllText(Path.Combine(output,"native-configured-view-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Shared Unity64 Mono embedded reached finite channels; no pivot-window/composition/VM/render/FPS proof\"}");
#else
        File.WriteAllText(Path.Combine(output,"native-configured-view-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,allocationBytes=allocated,scope="Embedded raw record/reached scale-translation channel ownership, native branch fixtures; no pivot-window/composition/VM/production/render/FPS proof"},new JsonSerializerOptions{WriteIndented=true}));
#endif
    }
}
