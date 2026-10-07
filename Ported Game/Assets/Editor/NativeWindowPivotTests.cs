using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeWindowPivotTests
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
            var result=Sys4NativeWindowPivot.Adjust(F(0),F(1),F(2),I(3),I(4),I(5),window);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.X))==BitConverter.ToUInt32(oracle,4+12*n),"x row"+n);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.Y))==BitConverter.ToUInt32(oracle,8+12*n),"y row"+n);
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(result.Z))==BitConverter.ToUInt32(oracle,12+12*n),"raw z row"+n);
        }
        var unsupported=new Sys4NativeWindowGeometry(0,2,1,1,float.NaN,0);
        var bypass=Sys4NativeWindowPivot.Adjust(1,2,3,0,1,-1,unsupported);Check(bypass.X==1&&bypass.Y==2,"outer bypass irrelevant factors");
        bypass=Sys4NativeWindowPivot.Adjust(1,2,3,0,0,37,unsupported);Check(bypass.X==1&&bypass.Y==2,"selected target bypass irrelevant factors");
        var rejected=false;try{Sys4NativeWindowPivot.Adjust(1,2,3,0,0,38,unsupported);}catch(NotSupportedException){rejected=true;}Check(rejected,"unsupported selected38 factors reject");
        var windowOk=new Sys4NativeWindowGeometry(0,2,16777217,-2147483648,1.5f,.75f);
        for(var n=0;n<1000;n++)Sys4NativeWindowPivot.Adjust(560,30,0,0,0,-1,windowOk);
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++)Sys4NativeWindowPivot.Adjust(560,30,0,0,0,-1,windowOk);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed zero allocation");
        File.WriteAllText(Path.Combine(output,"native-window-pivot-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"allocationBytes\":"+allocated+",\"scope\":\"Shared native finite normal-domain numeric window pivot; no live window producer/gameplay FPS acceptance\"}");
    }
}
