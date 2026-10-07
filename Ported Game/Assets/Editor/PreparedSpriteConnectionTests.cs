using System;
using System.IO;
using System.Diagnostics;
using Kamidori.Scripting;
internal static class PreparedSpriteConnectionTests
{
    private sealed class Collector:ISys4PreparedDividedSourceSink
    {
        internal Sys4PreparedDividedSource.Child Child;
        public void Draw(Sys4PreparedDividedSource.Child child,Sys4NativeSourceRectangle rectangle,float x,float y,float z,uint argb){Child=child;}
    }
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"connection.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"native-rgba-0.bin"));
        if(!File.ReadAllBytes(Path.Combine(fixture,"native-rgba-1.bin")).AsSpan().SequenceEqual(oracle))throw new InvalidOperationException("Connection GPU oracle repeats differ.");
        int I(int at)=>BitConverter.ToInt32(input,at);float F(int at)=>BitConverter.ToSingle(input,at);
        var cases=I(4);var width=I(8);var height=I(12);var sw=I(16);var sh=I(20);var edge=I(24);var pixelLength=I(28);var checks=0;var pixels=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Prepared sprite connection: "+message);}
        Check(cases==64&&input.Length==32+pixelLength+168*cases&&oracle.Length==12+cases*width*height*4,"complete independent connection fixture");
        var sourcePixels=new byte[pixelLength];Buffer.BlockCopy(input,32,sourcePixels,0,pixelLength);
        using(var raster=new Sys4PreparedTargetRaster())
        {
            raster.PrepareSource(1,sw,sh,edge,sourcePixels);raster.PrepareTarget(2,width,height);
            var token=raster.PreparedSource(1);var target=raster.PreparedTarget(2);var projection=new uint[16];var matrix=new uint[16];var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
            var first=32+pixelLength;Buffer.BlockCopy(input,first+104,projection,0,64);
            var host10=new Sys4PreparedSpriteRasterHost(raster,2,target,projection,16,10,identity);
            var host12=new Sys4PreparedSpriteRasterHost(raster,2,target,projection,16,12,identity);
            var source10=host10.PrepareDividedSource(1,token,edge);var source12=host12.PrepareDividedSource(1,token,edge);var rgba=new byte[width*height*4];
            for(var n=0;n<cases;n++)
            {
                var at=first+n*168;Buffer.BlockCopy(input,at+40,matrix,0,64);
                var host=I(at+36)==10?host10:host12;var source=I(at+36)==10?source10:source12;
                raster.Clear(2);host.SetTransform(matrix);Check(raster.BeginScene()==0,"successful captured outer scene");host.Begin16(I(at+32));
                source.Draw(new Sys4NativeSourceRectangle(I(at),I(at+4),I(at+8),I(at+12)),F(at+16),F(at+20),F(at+24),BitConverter.ToUInt32(input,at+28),host);
                host.End();Check(raster.EndScene()==0,"owned outer scene ends");raster.Read(2,rgba);
                var expected=12+n*rgba.Length;
                for(var pixel=0;pixel<rgba.Length;pixel+=4)
                {
                    pixels++;
                    if(rgba[pixel]!=oracle[expected+pixel]||rgba[pixel+1]!=oracle[expected+pixel+1]||rgba[pixel+2]!=oracle[expected+pixel+2]||rgba[pixel+3]!=oracle[expected+pixel+3])throw new InvalidOperationException("Complete prepared sprite mismatch case "+n+" pixel "+pixel/4);
                }
            }
            var rejected=false;try{host10.Begin16(0);}catch(InvalidOperationException){rejected=true;}Check(rejected,"missing captured outer scene rejects before activation");
            var collector=new Collector();source10.Draw(new Sys4NativeSourceRectangle(0,0,1,1),0,0,0,0,collector);
            raster.BeginScene();host10.Begin16(0);
            rejected=false;try{source12.Draw(new Sys4NativeSourceRectangle(0,0,1,1),0,0,0,0,host10);}catch(InvalidOperationException){rejected=true;}Check(rejected,"foreign child owner rejects before queueing");
            rejected=false;try{host10.Draw(new Sys4PreparedDividedSource.Child(collector.Child.Texture,1,1),new Sys4NativeSourceRectangle(0,0,1,1),0,0,0,0);}catch(InvalidOperationException){rejected=true;}Check(rejected,"forged child geometry rejects");host10.End();raster.EndScene();
            rejected=false;try{host10.PrepareDividedSource(1,token,edge+1);}catch(InvalidOperationException){rejected=true;}Check(rejected,"unproved changed upload division rejects");
            var rect=new Sys4NativeSourceRectangle(0,0,17,13);host10.SetTransform(matrix);
            for(var n=0;n<100;n++){raster.BeginScene();host10.Begin16(0);source10.Draw(rect,3,4,float.NaN,0xffffffff,host10);host10.End();raster.EndScene();}
            var times=new double[128];var allocated=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<times.Length;n++)
            {
                var start=Stopwatch.GetTimestamp();raster.BeginScene();host10.Begin16(0);source10.Draw(rect,3,4,float.NaN,0xffffffff,host10);host10.End();raster.EndScene();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
            }
            allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Array.Sort(times);Check(allocated==0,"complete prepared source/quad/CPU/physical connection zero active allocations");
            raster.PrepareSource(1,sw,sh,edge,sourcePixels);raster.BeginScene();host10.Begin16(0);
            rejected=false;try{source10.Draw(rect,3,4,0,0,host10);}catch(InvalidOperationException){rejected=true;}Check(rejected,"replaced source rejects before queueing");host10.End();raster.EndScene();
            raster.PrepareTarget(2,width,height);rejected=false;try{host10.Begin16(0);}catch(InvalidOperationException){rejected=true;}Check(rejected,"replaced target rejects before activation");
            File.WriteAllText(Path.Combine(output,"prepared-sprite-connection-tests.json"),"{\"status\":\"PASS\",\"cases\":"+cases+",\"checks\":"+checks+",\"pixelChecks\":"+pixels+",\"allocationBytes\":"+allocated+",\"submissionP95Ms\":"+times[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"submissionMaxMs\":"+times[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"scope\":\"Complete supplied divided-source/quad/CPU-batch/physical pipeline versus independent rational packet/native-shaped D3D buffer oracle; synthetic, not live source/window/device/factory/native-video/gameplay60FPS acceptance\"}");
        }
    }
}
