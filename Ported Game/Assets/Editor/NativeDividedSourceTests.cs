using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeDividedSourceTests
{
    private sealed class Sink:ISys4PreparedDividedSourceSink
    {
        internal readonly uint[] Words=new uint[513],Quad=new uint[24];
        internal bool Fail;
        public void Draw(Sys4PreparedDividedSource.Child child,Sys4NativeSourceRectangle rect,float x,float y,float z,uint argb)
        {
            if(Fail)throw new InvalidOperationException("Controlled source child failure");
            var at=1+32*(int)Words[0];Words[0]++;
            Words[at]=(uint)(int)child.Texture;Words[at+1]=(uint)rect.Left;Words[at+2]=(uint)rect.Top;Words[at+3]=(uint)rect.Right;Words[at+4]=(uint)rect.Bottom;
            Words[at+5]=(uint)BitConverter.SingleToInt32Bits(x);Words[at+6]=(uint)BitConverter.SingleToInt32Bits(y);Words[at+7]=(uint)BitConverter.SingleToInt32Bits(z);
            child.Geometry.FillQuadNoCenter(Quad,0,rect,x,y,z,argb);Array.Copy(Quad,0,Words,at+8,24);
        }
        internal void Reset(){Array.Clear(Words,0,Words.Length);}
    }
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-divided.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native divided source: "+message);}
        Check(cases==2048&&input.Length==4+172*cases&&oracle.Length==4+2052*cases,"complete independent source fixture");
        var sink=new Sink();
        for(var n=0;n<cases;n++)
        {
            var at=4+172*n;int I(int i)=>BitConverter.ToInt32(input,at+4*i);float F(int i)=>BitConverter.ToSingle(input,at+4*i);
            var columns=1+(I(0)-1)/I(2);var rows=1+(I(1)-1)/I(2);
            var children=new Sys4PreparedDividedSource.Child[columns*rows];
            for(var j=0;j<children.Length;j++)children[j]=new Sys4PreparedDividedSource.Child(j,I(11+j*2),I(12+j*2));
            var source=new Sys4PreparedDividedSource(I(0),I(1),I(2),children);sink.Reset();
            var count=source.Draw(new Sys4NativeSourceRectangle(I(3),I(4),I(5),I(6)),F(7),F(8),F(9),BitConverter.ToUInt32(input,at+40),sink);
            Check(count==sink.Words[0],"reported row-major child count");
            for(var j=0;j<513;j++)Check(sink.Words[j]==BitConverter.ToUInt32(oracle,4+2052*n+4*j),"fixture case "+n+" word "+j);
        }
        var preparedChildren=new[]{new Sys4PreparedDividedSource.Child(0,128,128),new Sys4PreparedDividedSource.Child(1,3,128)};
        var prepared=new Sys4PreparedDividedSource(131,128,128,preparedChildren);preparedChildren[0]=null;
        var rectangle=new Sys4NativeSourceRectangle(1,1,256,128);
        for(var n=0;n<1000;n++){sink.Reset();prepared.Draw(rectangle,1,2,float.NaN,0xffffffff,sink);}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){sink.Reset();prepared.Draw(rectangle,1,2,float.NaN,0xffffffff,sink);}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prepared source traversal/quad zero allocations");
        Check(sink.Words[8]==0&&sink.Words[40]==0,"native divided wrapper discards input Z");
        var rejected=false;try{prepared.Draw(new Sys4NativeSourceRectangle(0,0,257,1),0,0,0,0,sink);}catch(NotSupportedException){rejected=true;}Check(rejected,"out-of-grid child rejects");
        sink.Reset();Check(prepared.Draw(new Sys4NativeSourceRectangle(0,0,0,1),0,0,0,0,sink)==0&&sink.Words[0]==0,"upstream empty-success requires no child draw");
        sink.Fail=true;rejected=false;try{prepared.Draw(rectangle,0,0,0,0,sink);}catch(InvalidOperationException){rejected=true;}Check(rejected&&sink.Words[0]==0,"child failure stops traversal");
        File.WriteAllText(Path.Combine(output,"native-divided-source-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Owned native/rational24 supplied-child traversal/quad, no live source/device/physical/native-video/FPS acceptance\"}");
    }
}
