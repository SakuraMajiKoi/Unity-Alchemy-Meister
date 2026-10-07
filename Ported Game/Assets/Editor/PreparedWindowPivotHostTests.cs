using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedWindowPivotHostTests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Prepared window pivot: "+message);}
        uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
        var manager=new Sys4NativeGraphicsWaitState();var view=new Sys4NativeConfiguredViewState(manager);
        view.SetPivot(100,200,-0f);view.SetScale(2,3,1);
        var outer=0;var selected=38;var order="";var validateOrder=true;
        var snapshot=new Sys4NativeWindowGeometry(0,2,15,30,1.5f,1.5f);
        Sys4PreparedConfiguredViewHost host=null!;
        var window=new Sys4PreparedWindowPivotHost(view,manager,()=>{if(validateOrder)order+="outer;";return outer;},
            ()=>{if(validateOrder)order+="selected;";return selected;},()=>{
                if(validateOrder){order+="window;";Check(host.MatrixWord(12)==0,"identity precedes physical geometry query");}
                return snapshot;});
        var retained=new uint[16];for(var n=0;n<16;n++)retained[n]=n%5==0?Raw(1):0;
        retained[12]=Raw(99);host=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(view,manager,retained,window);
        var rejected=false;try{window.AdjustConfiguredView();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&order=="","inactive owner rejects before producers");
        manager.ObserveClock(100);manager.BeginManager(true);
        Check(!host.Update(100)&&order==""&&host.MatrixWord(12)==Raw(99),"disabled range queries no window or target");
        view.SetRange(0,1);host.Update(100);
        Check(order=="outer;selected;window;","reached native producer order");
        Check(host.MatrixWord(12)==Raw(-110)&&host.MatrixWord(13)==Raw(-440),"native integer offsets/factors drive actual B5D0 composition");
        Check(view.RecordWord(0x18)==Raw(100)&&view.RecordWord(0x1c)==Raw(200),"raw pivot unchanged");
        order="";outer=1;host.Update(100);
        Check(order=="outer;"&&host.MatrixWord(12)==Raw(-100)&&host.MatrixWord(13)==Raw(-400),"outer bypass skips selected and window reads");
        order="";outer=0;selected=37;host.Update(100);
        Check(order=="outer;selected;"&&host.MatrixWord(12)==Raw(-100),"non38 target bypass skips window reads");
        order="";selected=-1;snapshot=new Sys4NativeWindowGeometry(1,2,int.MaxValue,int.MinValue,float.NaN,0);host.Update(100);
        Check(order=="outer;selected;window;"&&host.MatrixWord(12)==Raw(-100),"flag488 overrides retained offsets and factors");
        order="";view.SetRange(0,0);Check(!host.Update(100)&&order=="","later disabled range preserves view without resampling");
        manager.EndManager();
        rejected=false;try{new Sys4PreparedWindowPivotHost(view,new Sys4NativeGraphicsWaitState(),()=>0,()=>38,()=>snapshot);}catch(ArgumentException){rejected=true;}
        Check(rejected&&order=="","foreign owner rejects before geometry sampling");
        rejected=false;try{new Sys4PreparedWindowPivotHost(view,manager,()=>0,()=>38,null!);}catch(ArgumentNullException){rejected=true;}Check(rejected,"missing actual geometry producer rejects");
        var foreignView=new Sys4NativeConfiguredViewState(manager);
        rejected=false;try{Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(foreignView,manager,retained,window);}catch(ArgumentException){rejected=true;}Check(rejected,"foreign view cannot bind window-pivot host");
        validateOrder=false;view.SetRange(0,1);manager.ObserveClock(200);manager.BeginManager(true);
        for(var n=0;n<1000;n++)host.Update(200);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)host.Update(200);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed complete window-pivot/view composition allocation");manager.EndManager();
        File.WriteAllText(Path.Combine(output,"prepared-window-pivot-host-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Native window-pivot/view producer order with supplied numeric snapshot; no live window/video/gameplay FPS acceptance\"}");
    }
}
