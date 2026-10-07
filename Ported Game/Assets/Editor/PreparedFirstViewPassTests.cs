using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedFirstViewPassTests
{
    internal static void Run(Sys4NativeConfiguredViewState view,Sys4NativeGraphicsWaitState manager,string output)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("First view pass: "+why);}
        var words=new uint[185];for(var n=0;n<185;n++)words[n]=view.RecordWord(4*n);
        var geometryCalls=0;
        var numeric=Sys4NativeWindowInitialization.Initialize(1024,576,Sys4NativeWindowPreferences.Resolve(key=>null),
            Sys4NativeWindowPrecision.Double53,()=>new Sys4NativeWindowSize(1920,1080),size=>new Sys4NativeWindowSize(1280,720));
        var window=new Sys4PreparedWindowPivotHost(view,manager,()=>0,()=>-1,()=>{geometryCalls++;return numeric.Snapshot();});
        var host=Sys4PreparedConfiguredViewHost.CreateForFirstPass(view,manager,window);
        Check(!host.MatrixReady&&geometryCalls==0&&!manager.ManagerPassActive,"attachment neither samples geometry nor publishes a matrix");
        var rejected=false;try{host.MatrixWord(0);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"uninitialized B5D0 cannot enter queue/record composition");
        rejected=false;try{host.Update(manager.ClockB56C);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&geometryCalls==0&&!host.MatrixReady,"inactive update preserves unreadiness and source queries");
        manager.ObserveClock(12345);manager.BeginManager(true);
        Check(host.Update(12345)&&host.MatrixReady&&geometryCalls==1,"first captured owner pass publishes complete matrix");
        Check(host.MatrixWord(0)==view.RecordWord(0x6c)&&host.MatrixWord(5)==view.RecordWord(0x80),"recovered static scale present on first completed pass");
        manager.EndManager();
        for(var n=0;n<185;n++)Check(view.RecordWord(4*n)==words[n],"first pass preserves actual static prefix word"+n);
        var calls=geometryCalls;var previous=host.MatrixWord(12);view.SetRange(view.First428,0);
        manager.ObserveClock(12346);manager.BeginManager(true);
        Check(!host.Update(12346)&&host.MatrixWord(12)==previous&&geometryCalls==calls,"later disabled range preserves real completed B5D0");manager.EndManager();
        rejected=false;try{Sys4PreparedConfiguredViewHost.CreateForFirstPass(view,manager,window);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&geometryCalls==calls,"disabled prefix requires retained matrix recovery");
        view.SetRange(1,49999);view.SetTimedTranslation(0,300,1,2,0);
        rejected=false;try{Sys4PreparedConfiguredViewHost.CreateForFirstPass(view,manager,window);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&geometryCalls==calls,"timed prefix cannot silently acquire new start time");
        for(var n=0;n<185;n++)view.RestoreRecordWord(4*n,words[n]);
        var failingWindow=new Sys4PreparedWindowPivotHost(view,manager,()=>0,()=>-1,()=>throw new InvalidOperationException("Owned missing window source"));
        var failing=Sys4PreparedConfiguredViewHost.CreateForFirstPass(view,manager,failingWindow);
        manager.ObserveClock(12347);manager.BeginManager(true);rejected=false;
        try{failing.Update(12347);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&!failing.MatrixReady,"failed source cannot publish temporary identity");manager.EndManager();
        rejected=false;try{failing.MatrixWord(0);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"failed first pass remains unreadable");
        // Leave supplied prefix/manager reusable by the surrounding scoped fixture.
        view.SetRange(1,49999);
        File.WriteAllText(Path.Combine(output,"prepared-first-view-pass-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"wordChecks\":185,\"geometryQueries\":"+geometryCalls+",\"scope\":\"Actual recovered static prefix first-pass readiness, no invented retained matrix; window/selection synthetic, no production/pixel/video/FPS acceptance\"}");
    }
}
