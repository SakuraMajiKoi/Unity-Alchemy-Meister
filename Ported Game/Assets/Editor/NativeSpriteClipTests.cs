using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSpriteClipTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-clip.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native sprite clip: "+message);}
        Check(cases==8320&&input.Length==4+56*cases&&oracle.Length==4+32*cases,"complete independent clipping fixture");
        for(var n=0;n<cases;n++)
        {
            var a=4+56*n;var b=4+32*n;int I(int i)=>BitConverter.ToInt32(input,a+4*i);float F(int i)=>BitConverter.ToSingle(input,a+4*i);
            var value=Sys4NativeSpriteClip.Clip(new Sys4NativeSourceRectangle(I(0),I(1),I(2),I(3)),new Sys4NativeSourceRectangle(I(4),I(5),I(6),I(7)),F(8),F(9),F(10),I(11)!=0,I(12),I(13));
            Check(unchecked((uint)value.Rectangle.Left)==BitConverter.ToUInt32(oracle,b),"native left");
            Check(unchecked((uint)value.Rectangle.Top)==BitConverter.ToUInt32(oracle,b+4),"native top");
            Check(unchecked((uint)value.Rectangle.Right)==BitConverter.ToUInt32(oracle,b+8),"native right");
            Check(unchecked((uint)value.Rectangle.Bottom)==BitConverter.ToUInt32(oracle,b+12),"native bottom");
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(value.X))==BitConverter.ToUInt32(oracle,b+16),"native x");
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(value.Y))==BitConverter.ToUInt32(oracle,b+20),"native y");
            Check(unchecked((uint)BitConverter.SingleToInt32Bits(value.Z))==BitConverter.ToUInt32(oracle,b+24),"native z");
            Check(value.Drawable==(BitConverter.ToUInt32(oracle,b+28)!=0),"native empty-success decision");
        }
        var rect=new Sys4NativeSourceRectangle(-1,-2,16,20);var bounds=new Sys4NativeSourceRectangle(0,0,16,16);
        for(var n=0;n<1000;n++)Sys4NativeSpriteClip.Clip(rect,bounds,1,2,0,true,17,-19);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)Sys4NativeSpriteClip.Clip(rect,bounds,1,2,0,true,17,-19);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed numeric clipping zero allocations");
        var untouched=Sys4NativeSpriteClip.Clip(bounds,bounds,-0f,-0f,-0f,false,0,0);
        Check(unchecked((uint)BitConverter.SingleToInt32Bits(untouched.Z))==0x80000000,"no clipping preserves raw signed zero");
        var shifted=Sys4NativeSpriteClip.Clip(rect,bounds,-0f,-0f,-0f,false,0,0);
        Check(BitConverter.SingleToInt32Bits(shifted.Z)==0,"authored zero addition clears unused-axis negative zero");
        var rejected=false;try{Sys4NativeSpriteClip.Clip(rect,bounds,float.NaN,0,0,false,0,0);}catch(NotSupportedException){rejected=true;}
        Check(rejected,"unsupported clipping arithmetic rejects");
        File.WriteAllText(Path.Combine(output,"native-sprite-clip-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Independent integer/rational24 local source clipping/position/expansion before draw; supplied native bounds, not live source/physical renderer/production/native-video/FPS acceptance\"}");
    }
}
