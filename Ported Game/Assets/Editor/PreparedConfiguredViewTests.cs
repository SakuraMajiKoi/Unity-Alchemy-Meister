using System;
using System.IO;
using Kamidori.Scripting;

internal static class PreparedConfiguredViewTests
{
    internal static void Run(string output)
    {
        int checks=0,calls=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Prepared view: "+label);}
        uint Raw(float value)=>(uint)BitConverter.SingleToInt32Bits(value);
        var manager=new Sys4NativeGraphicsWaitState();var view=new Sys4NativeConfiguredViewState(manager);
        var retained=new uint[16];for(var n=0;n<16;n++)retained[n]=n%5==0?Raw(1):0;
        retained[12]=Raw(99);Sys4PreparedConfiguredViewHost host=null!;
        var checkOrder=true;
        Func<Sys4NativeAdjustedPivot> adjusted=()=>
        {
            calls++;
            if(checkOrder)Check(host.MatrixWord(0)==Raw(1)&&host.MatrixWord(12)==0&&view.RecordWord(0x34)==0,"identity publication and window-pivot callback precede finite clock start");
            // Explicit synthetic physical-window result, different from raw pivot.
            return new Sys4NativeAdjustedPivot(10,20,0);
        };
        host=new Sys4PreparedConfiguredViewHost(view,manager,retained,adjusted);retained[12]=Raw(-1);
        Check(host.MatrixWord(12)==Raw(99),"retained B5D0 captured without attach reset or external mutation");
        manager.ObserveClock(100);manager.BeginManager(true);
        Check(!host.Update(100)&&calls==0&&host.MatrixWord(12)==Raw(99),"zero-count skips pivot/identity/matrix publication");manager.EndManager();
        view.SetRange(0,1);view.SetPivot(100,200,0);view.SetScale(2,3,1);view.SetTranslation(5,7,0);
        manager.ObserveClock(200);manager.BeginManager(true);Check(host.Update(200),"prepared view draw");
        Check(host.MatrixWord(0)==Raw(2)&&host.MatrixWord(5)==Raw(3)&&host.MatrixWord(12)==Raw(-5)&&host.MatrixWord(13)==Raw(-33),"native row-vector pivot/scale/translation composition using required adjusted pivot");
        Check(view.RecordWord(0x18)==Raw(100)&&view.RecordWord(0x1c)==Raw(200),"window adjustment never overwrites retained raw pivot");manager.EndManager();
        view.Reset();view.SetRange(0,1);view.SetTimedScale(0,300,2,3,1);view.SetTimedTranslation(0,300,60,40,0);
        manager.ObserveClock(1000);manager.BeginManager(true);host.Update(1000);manager.EndManager();checkOrder=false;
        manager.ObserveClock(1150);manager.BeginManager(true);host.Update(1150);
        Check(host.MatrixWord(0)==Raw(1.5f)&&host.MatrixWord(5)==Raw(2)&&host.MatrixWord(12)==Raw(25)&&host.MatrixWord(13)==0&&manager.PendingB57C==1,"intermediate weighted matrices composed about adjusted pivot");
        Check(view.RecordWord(0x6c)==Raw(1)&&view.RecordWord(0x19c)==0,"intermediate composition preserves native current bases");manager.EndManager();
        manager.ObserveClock(1300);manager.BeginManager(true);host.Update(1300);
        Check(host.MatrixWord(0)==Raw(2)&&host.MatrixWord(5)==Raw(3)&&host.MatrixWord(12)==Raw(50)&&host.MatrixWord(13)==0&&manager.PendingB57C==0,"settled endpoint presentation and wait owner");manager.EndManager();
        view.SetRange(0,0);manager.ObserveClock(1400);manager.BeginManager(true);var previous=calls;
        Check(!host.Update(1400)&&calls==previous&&host.MatrixWord(12)==Raw(50),"later disabled configured view retains B5D0 without window resample");manager.EndManager();
        var rejected=false;try{new Sys4PreparedConfiguredViewHost(view,new Sys4NativeGraphicsWaitState(),retained,adjusted);}catch(ArgumentException){rejected=true;}Check(rejected&&calls==previous,"foreign manager rejects before callbacks");
        rejected=false;try{new Sys4PreparedConfiguredViewHost(view,manager,new uint[15],adjusted);}catch(ArgumentException){rejected=true;}Check(rejected,"incomplete retained matrix rejects");
        rejected=false;try{new Sys4PreparedConfiguredViewHost(view,manager,retained,null!);}catch(ArgumentNullException){rejected=true;}Check(rejected,"missing actual pivot producer rejects");
        rejected=false;try{host.Update(1400);}catch(InvalidOperationException){rejected=true;}Check(rejected&&calls==previous,"inactive owner rejects before resample");
        view.SetRange(0,1);manager.ObserveClock(1500);manager.BeginManager(true);
        rejected=false;try{host.Update(1501);}catch(InvalidOperationException){rejected=true;}Check(rejected&&calls==previous,"foreign captured clock rejects before resample");
        for(var n=0;n<1000;n++)host.Update(1500);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)host.Update(1500);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed configured view composition allocation");manager.EndManager();
        File.WriteAllText(Path.Combine(output,"prepared-configured-view-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Prepared SSE B5D0 composition and required synthetic pivot ownership; no native window/VM/production/render/video/FPS proof\"}");
    }
}

