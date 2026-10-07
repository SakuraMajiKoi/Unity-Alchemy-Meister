using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSpriteGeometryTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-geometry.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native sprite geometry: "+message);}
        Check(cases==4096&&input.Length==4+56*cases&&oracle.Length==4+168*cases,"complete independent geometry fixture");
        var quad=new uint[24];var projection=new uint[16];
        for(var n=0;n<cases;n++)
        {
            var a=4+56*n;var b=4+168*n;
            int I(int i)=>BitConverter.ToInt32(input,a+4*i);float F(int i)=>BitConverter.ToSingle(input,a+4*i);
            var geometry=new Sys4NativeSpriteGeometry(I(4),I(5));
            geometry.FillQuadNoCenter(quad,0,new Sys4NativeSourceRectangle(I(0),I(1),I(2),I(3)),F(6),F(7),F(8),BitConverter.ToUInt32(input,a+36));
            Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,I(10),I(11),I(12),I(13));
            for(var j=0;j<24;j++)Check(quad[j]==BitConverter.ToUInt32(oracle,b+4*j),"quad case "+n+" word "+j);
            for(var j=0;j<16;j++)Check(projection[j]==BitConverter.ToUInt32(oracle,b+96+4*j),"projection case "+n+" word "+j);
            Check(geometry.InverseWidthWord==BitConverter.ToUInt32(oracle,b+160),"cached texture width inverse");
            Check(geometry.InverseHeightWord==BitConverter.ToUInt32(oracle,b+164),"cached texture height inverse");
        }
        var prepared=new Sys4NativeSpriteGeometry(304,368);var rect=new Sys4NativeSourceRectangle(1,3,129,131);
        for(var n=0;n<1000;n++){prepared.FillQuadNoCenter(quad,0,rect,1,2,0,0xffffffff);Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,0,0,1280,720);}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){prepared.FillQuadNoCenter(quad,0,rect,1,2,0,0xffffffff);Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,0,0,1280,720);}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed geometry zero allocations");
        var rejected=false;try{new Sys4NativeSpriteGeometry(0,1);}catch(NotSupportedException){rejected=true;}Check(rejected,"invalid texture dimension rejects");
        var guarded=new uint[32];for(var n=0;n<guarded.Length;n++)guarded[n]=0xdeadbeef;
        prepared.FillQuadNoCenter(guarded,4,rect,0,0,0,0xffffffff);
        Check(guarded[0]==0xdeadbeef&&guarded[3]==0xdeadbeef&&guarded[28]==0xdeadbeef&&guarded[31]==0xdeadbeef,"quad output boundaries preserved");
        rejected=false;try{prepared.FillQuadNoCenter(guarded,4,new Sys4NativeSourceRectangle(16777217,0,1,1),0,0,0,0);}catch(NotSupportedException){rejected=true;}
        Check(rejected,"unproved coordinate domain rejects before publication");
        rejected=false;try{Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,-1,0,1280,720);}catch(NotSupportedException){rejected=true;}Check(rejected,"negative unsigned viewport rejects");
        rejected=false;try{Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,0,0,0,720);}catch(NotSupportedException){rejected=true;}Check(rejected,"zero viewport rejects");
        File.WriteAllText(Path.Combine(output,"native-sprite-geometry-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Independent rational24 no-center quad/UV and Begin16 viewport projection; supplied texture/viewport facts, not live source/device/production/native-video/FPS acceptance\"}");
    }
}
