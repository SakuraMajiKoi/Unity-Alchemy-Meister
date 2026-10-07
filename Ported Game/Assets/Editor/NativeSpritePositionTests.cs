using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSpritePositionTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-position.bin"));var count=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Sprite position: "+message);}
        Check(count==4096&&input.Length==4+48*count&&oracle.Length==4+12*count,"complete independent fixture");
        Sys4NativeSpritePositionWords Row(int n)
        {
            var at=4+48*n;int I(int j)=>BitConverter.ToInt32(input,at+4*j);float F(int j)=>BitConverter.ToSingle(input,at+4*j);uint U(int j)=>BitConverter.ToUInt32(input,at+4*j);
            return Sys4NativeSpritePosition.AdjustNoCenter(U(0),U(1),U(2),I(3),I(4),I(5),new Sys4NativeWindowGeometry(I(6),I(7),I(8),I(9),F(10),F(11)));
        }
        for(var n=0;n<count;n++){var value=Row(n);Check(value.X==BitConverter.ToUInt32(oracle,4+12*n),"native X");Check(value.Y==BitConverter.ToUInt32(oracle,8+12*n),"native Y");Check(value.Z==BitConverter.ToUInt32(oracle,12+12*n),"untouched raw Z");}
        var window=new Sys4NativeWindowGeometry(0,0,0,0,1,1);uint invalid=0x7fc12345;
        Check(Sys4NativeSpritePosition.AdjustNoCenter(invalid,0,0,20,1,-1,window).X==invalid,"outer bypass preserves untouched nonfinite");
        Check(Sys4NativeSpritePosition.AdjustNoCenter(invalid,0,0,19,0,0,window).X==invalid,"ordinary selected target bypass");
        var rejected=false;try{Sys4NativeSpritePosition.AdjustNoCenter(invalid,0,0,20,0,-1,window);}catch(NotSupportedException){rejected=true;}Check(rejected,"touched arithmetic rejects nonfinite");
        for(var n=0;n<1000;n++)Row(n%count);var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)Row(n%count);allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"zero active allocations");
        File.WriteAllText(Path.Combine(output,"native-sprite-position-tests.json"),"{\"status\":\"PASS\",\"cases\":"+count+",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Required captured no-center window position; no native source/window/physical factory/video/FPS acceptance\"}");
    }
}
