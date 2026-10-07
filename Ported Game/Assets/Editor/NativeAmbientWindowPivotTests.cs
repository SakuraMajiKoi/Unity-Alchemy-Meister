using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeAmbientWindowPivotTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        var count=BitConverter.ToInt32(input,0);var checks=0;
        if(count<1||input.Length!=4+48*count||oracle.Length!=4+12*count||BitConverter.ToInt32(oracle,0)!=count)throw new InvalidOperationException("Incomplete window pivot oracle");
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native window pivot: "+message);}
        for(var n=0;n<count;n++)
        {
            var at=4+48*n;float F(int index)=>BitConverter.ToSingle(input,at+4*index);int I(int index)=>BitConverter.ToInt32(input,at+4*index);
            var window=new Sys4NativeWindowGeometry(I(6),I(7),I(8),I(9),F(10),F(11));
            var result=Sys4NativeWindowPivot.AdjustAmbient(F(0),F(1),F(2),I(3),I(4),I(5),window);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.X))==BitConverter.ToUInt32(oracle,4+12*n),"x row"+n);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.Y))==BitConverter.ToUInt32(oracle,8+12*n),"y row"+n);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.Z))==BitConverter.ToUInt32(oracle,12+12*n),"raw z row"+n);
        }
        var unsupported=new Sys4NativeWindowGeometry(0,2,1,1,float.NaN,0);
        var bypass=Sys4NativeWindowPivot.AdjustAmbient(1,2,3,0,1,-1,unsupported);Check(bypass.X==1&&bypass.Y==2,"outer bypass irrelevant factors");
        bypass=Sys4NativeWindowPivot.AdjustAmbient(1,2,3,0,0,37,unsupported);Check(bypass.X==1&&bypass.Y==2,"selected target bypass irrelevant factors");
        var rejected=false;try{Sys4NativeWindowPivot.AdjustAmbient(1,2,3,0,0,38,unsupported);}catch(NotSupportedException){rejected=true;}Check(!rejected,"selected38 mode2 bypass ignores irrelevant factors");
        var mode1=Sys4NativeWindowPivot.AdjustAmbient(10,20,-0f,20,0,38,new Sys4NativeWindowGeometry(0,1,17,-19,float.NaN,0));
        Check(mode1.X==27&&mode1.Y==1,"selected38 mode1 uses offsets without factors");
        TestOwner(Check);
        var windowOk=new Sys4NativeWindowGeometry(0,2,16777217,-2147483648,1.5f,.75f);
        for(var n=0;n<1000;n++)Sys4NativeWindowPivot.AdjustAmbient(560,30,0,0,0,-1,windowOk);
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++)Sys4NativeWindowPivot.AdjustAmbient(560,30,0,0,0,-1,windowOk);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed zero allocation");
        File.WriteAllText(Path.Combine(output,"native-ambient-window-pivot-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"allocationBytes\":"+allocated+",\"scope\":\"Shared native finite normal-domain numeric window pivot; ambient A400 branches; no live window producer/gameplay FPS acceptance\"}");
    }
    private static void TestOwner(Action<bool,string> Check)
    {
        var manager=new Sys4NativeGraphicsWaitState();var words=new uint[185];words[0]=5;
        var record=new Sys4NativeRecordMatrices(manager,words);record.SetAnchor(10,20,-0f);
        var order="";var tracing=true;var outer=0;var selected=38;
        var snapshot=new Sys4NativeWindowGeometry(0,2,17,-19,float.NaN,0);
        var host=new Sys4PreparedAmbientWindowPivotHost(record,manager,
            ()=>{if(tracing)order+="outer;";return outer;},
            ()=>{if(tracing)order+="selected;";return selected;},
            ()=>{if(tracing)order+="window;";return snapshot;});
        var rejected=false;try{host.AdjustRecord();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&order=="","inactive manager rejects before producers");
        manager.ObserveClock(100);manager.BeginManager(true);
        var value=host.AdjustRecord();Check(order=="outer;window;selected;"&&value.X==10,"ambient offsets queried before selected38 mode2 bypass");
        order="";outer=1;value=host.AdjustRecord();Check(order=="outer;"&&value.Y==20,"outer skips every physical producer");
        order="";outer=0;selected=37;value=host.AdjustRecord();Check(order=="outer;window;selected;"&&value.X==10,"non38 still acquires offsets before bypass");
        order="";selected=38;snapshot=new Sys4NativeWindowGeometry(0,1,17,-19,float.NaN,0);
        value=host.AdjustRecord();Check(value.X==27&&value.Y==1,"selected38 mode1 owner offsets");
        Check(record.Word(0x18)==0x41200000&&record.Word(0x1c)==0x41a00000,"adjustment leaves retained pivot unchanged");
        Check(host.IsOwnedBy(record,manager)&&!host.IsOwnedBy(record,new Sys4NativeGraphicsWaitState()),"exact owner identity");
        manager.EndManager();order="";
        rejected=false;try{new Sys4PreparedAmbientWindowPivotHost(record,new Sys4NativeGraphicsWaitState(),()=>0,()=>38,()=>snapshot);}catch(ArgumentException){rejected=true;}
        Check(rejected&&order=="","foreign manager rejects before producers");
        rejected=false;try{new Sys4PreparedAmbientWindowPivotHost(record,manager,()=>0,()=>38,null!);}catch(ArgumentNullException){rejected=true;}
        Check(rejected,"missing geometry rejects at attachment");
        tracing=false;manager.BeginManager(true);for(var n=0;n<1000;n++)host.AdjustRecord();
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)host.AdjustRecord();
        Check(GC.GetAllocatedBytesForCurrentThread()==allocated,"prewarmed complete ambient pivot owner zero allocations");manager.EndManager();
    }

}
