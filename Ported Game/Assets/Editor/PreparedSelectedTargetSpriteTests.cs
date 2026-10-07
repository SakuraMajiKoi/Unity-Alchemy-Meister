#nullable enable
using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class PreparedSelectedTargetSpriteTests
{
    internal static void Run(string output)
    {
        PreparedNativeDeviceParametersTests.Run(output);
        PreparedWindowPublicationTests.Run(output);
        PreparedNativeBackbufferTests.Run(output);
        PreparedNativeTargetBootstrapTests.Run(output);
        PreparedSelectedTargetVmTests.Run(output);
        int checks=0,pixels=0;double maxMs=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Selected sprite304: "+message);}
        var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var bytes=new byte[8*8*4];for(int n=0;n<bytes.Length;n+=4){bytes[n]=(byte)(n/4*7+19);bytes[n+1]=(byte)(n/4*11+31);bytes[n+2]=(byte)(n/4*13+47);bytes[n+3]=255;}
        using(var raster=new Sys4PreparedTargetRaster())
        {
            raster.PrepareNativeDepth(1024,576);raster.PrepareSource(1,8,8,8,bytes);var source=raster.PreparedSource(1);
            var sizes=new[]{(64,256),(64,512),(1024,576)};var projections=new uint[3][];
            for(int n=0;n<3;n++)
            {
                var key=(ulong)(10+n);raster.PrepareCreatedRenderTargetSource32(key,sizes[n].Item1,sizes[n].Item2,n==0?1:2,n==2);
                projections[n]=new uint[16];raster.SelectNativeTarget(key,raster.PreparedTarget(key));raster.CaptureSelectedProjectionForSetup(key,raster.PreparedTarget(key),projections[n]);
                var expected=new uint[16];Sys4NativeSpriteGeometry.ProjectionForBegin16(expected,0,0,sizes[n].Item1,sizes[n].Item2);
                for(int w=0;w<16;w++)Check(projections[n][w]==expected[w],"SetRenderTarget alone publishes native viewport and proved projection");
            }
            var dynamic=new Sys4PreparedSpriteRasterHost(raster,10,raster.PreparedTarget(10),projections[0],16,10,identity,true);
            for(int n=0;n<3;n++){var key=(ulong)(10+n);raster.SelectNativeTarget(key,raster.PreparedTarget(key));dynamic.PrepareSelectedDestinationForSetup(key,raster.PreparedTarget(key));}
            var divided=dynamic.PrepareDividedSource(1,source,8);var rectangle=new Sys4NativeSourceRectangle(0,0,8,8);
            for(int n=0;n<3;n++)
            {
                var key=(ulong)(10+n);var target=raster.PreparedTarget(key);var actual=new byte[target.Width*target.Height*4];var expected=new byte[actual.Length];
                var fixedHost=new Sys4PreparedSpriteRasterHost(raster,key,target,projections[n],16,10,identity);var fixedSource=fixedHost.PrepareDividedSource(1,source,8);
                raster.SelectNativeTarget(key,target);raster.ClearNative(key,target);Check(raster.BeginScene()==0,"dynamic outer scene");dynamic.Begin16(0);divided.Draw(rectangle,2,3,0,uint.MaxValue,dynamic);dynamic.End();Check(raster.EndScene()==0,"dynamic scene end");raster.Read(key,actual);
                raster.SelectNativeTarget(key,target);raster.ClearNative(key,target);Check(raster.BeginScene()==0,"fixed outer scene");fixedHost.Begin16(0);fixedSource.Draw(rectangle,2,3,0,uint.MaxValue,fixedHost);fixedHost.End();Check(raster.EndScene()==0,"fixed scene end");raster.Read(key,expected);
                for(int b=0;b<actual.Length;b++)Check(actual[b]==expected[b],"selected destination pixels equal accepted fixed sprite reference");pixels+=target.Width*target.Height;
            }
            for(int n=0;n<64;n++){var key=(ulong)(10+n%2);var target=raster.PreparedTarget(key);raster.SelectNativeTarget(key,target);raster.ClearNative(key,target);raster.BeginScene();dynamic.Begin16(0);divided.Draw(rectangle,2,3,0,uint.MaxValue,dynamic);dynamic.End();raster.EndScene();}
            var times=new double[4096];var uploads=raster.SourcePreparationCount;var allocation=GC.GetAllocatedBytesForCurrentThread();
            for(int n=0;n<times.Length;n++)
            {
                var start=Stopwatch.GetTimestamp();var key=(ulong)(10+n%2);var target=raster.PreparedTarget(key);raster.SelectNativeTarget(key,target);raster.ClearNative(key,target);raster.BeginScene();dynamic.Begin16(0);divided.Draw(rectangle,2,3,0,uint.MaxValue,dynamic);dynamic.End();raster.EndScene();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
            }
            Check(GC.GetAllocatedBytesForCurrentThread()==allocation&&raster.SourcePreparationCount==uploads,"warm target select/clear/projection/batch allocates zero and uploads zero");Array.Sort(times);maxMs=times[times.Length-1];Check(maxMs<=16.67,"scoped complete selected-target publication fits budget");
            raster.SelectNativeTarget(10,raster.PreparedTarget(10));raster.BeginScene();dynamic.Begin16(0);raster.SelectNativeTarget(11,raster.PreparedTarget(11));
            bool rejected=false;try{divided.Draw(rectangle,0,0,0,uint.MaxValue,dynamic);}catch(InvalidOperationException){rejected=true;}Check(rejected,"target switch inside active sprite batch rejected before draw");dynamic.End();raster.EndScene();
        }
        File.WriteAllText(Path.Combine(output,"prepared-selected-target-sprite304-tests.json"),"{\"status\":\"PASS\",\"targets\":3,\"checks\":"+checks+",\"pixels\":"+pixels+",\"warmFrames\":4096,\"allocationBytes\":0,\"activeUploadDelta\":0,\"frameMaxMs\":"+maxMs.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native SetRenderTarget viewport, prepared projection and selected-target sprite routing; fixed reference pixels and warm publication. Actual VM target host/queue/window/backbuffer/save/factory/video/gameplay remain gates\"}");
    }
}
