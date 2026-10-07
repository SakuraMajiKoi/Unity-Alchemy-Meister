using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;

internal static class PreparedQueueFallbackTests
{
    internal static void Run(string oracle,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(oracle,"selected-clocks.bin"));
        var expected=File.ReadAllBytes(Path.Combine(oracle,"x86/repeat-0/native.rgba"));
        if(input.Length%20!=0||expected.Length!=input.Length/20*1024)throw new InvalidOperationException("Incomplete fallback oracle");
        var count=input.Length/20;var commands=new Sys4NativeSurfaceTransitionQueue.Command[count];var clocks=new uint[count];var pending=new bool[count];
        for(var row=0;row<count;row++){
            var offset=row*20;clocks[row]=BitConverter.ToUInt32(input,offset);
            commands[row]=new Sys4NativeSurfaceTransitionQueue.Command(0,BitConverter.ToInt32(input,offset+4),BitConverter.ToInt32(input,offset+8),BitConverter.ToInt32(input,offset+12),70,0,0,0,0);
            pending[row]=Sys4NativeQueueProgress.Pending(commands[row],clocks[row],BitConverter.ToInt32(input,offset+16));
        }
        using var raster=new Sys4PreparedTargetRaster();
        var a=new byte[1024];var b=new byte[1024];var sentinel=new byte[1024];
        for(var x=0;x<256;x++){
            a[x*4]=(byte)x;a[x*4+1]=203;a[x*4+2]=71;a[x*4+3]=(byte)x;
            b[x*4]=59;b[x*4+1]=(byte)(255-x);b[x*4+2]=181;b[x*4+3]=(byte)(255-x);
            sentinel[x*4]=17;sentinel[x*4+1]=31;sentinel[x*4+2]=47;sentinel[x*4+3]=255;
        }
        raster.PrepareSource(1,256,1,0,a);raster.PrepareSource(2,256,1,0,b);raster.PrepareSource(3,256,1,0,sentinel);
        raster.PrepareTarget(36,256,1);raster.PrepareTarget(37,256,1);raster.PrepareTarget(70,512,1);
        var drawA=new[]{new Sys4PreparedTargetRaster.Draw{Source=1,Width=256,Height=1,M11=1,M22=1,Argb=uint.MaxValue}};
        var drawB=new[]{new Sys4PreparedTargetRaster.Draw{Source=2,Width=256,Height=1,M11=1,M22=1,Argb=uint.MaxValue}};
        raster.Clear(36);raster.Render(36,drawA);raster.Clear(37);raster.Render(37,drawB);
        var callback=new Sys4PreparedQueueFallback(raster,70,70,36,37);
        var pixels=new byte[2048];var checks=0;var times=new List<double>();var tintValues=new HashSet<uint>();
        void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException("Prepared fallback: "+reason);}
        for(var repeat=0;repeat<2;repeat++)for(var row=0;row<count;row++){
            raster.Clear(70);if(raster.BeginScene()<0)throw new InvalidOperationException("Outer destination Begin failed");
            var watch=Stopwatch.StartNew();callback.Composite(commands[row],clocks[row],pending[row]);watch.Stop();times.Add(watch.Elapsed.TotalMilliseconds);
            raster.EndScene();raster.Read(70,pixels);
            Check(pixels.AsSpan(0,1024).SequenceEqual(expected.AsSpan(row*1024,1024)),"native-shaped clock-derived pixels row"+row);
            tintValues.Add(Sys4NativeQueueProgress.FallbackArgb24(Sys4NativeQueueProgress.Progress24(commands[row],clocks[row],pending[row])));
        }
        Check(tintValues.Count==256,"all256 quantized alpha values reached");
        raster.Clear(70);raster.Render(70,new[]{new Sys4PreparedTargetRaster.Draw{Source=3,Width=256,Height=1,Left=256,M11=1,M22=1,Argb=uint.MaxValue}});
        raster.BeginScene();callback.Composite(commands[0],clocks[0],pending[0]);raster.EndScene();raster.Read(70,pixels);
        Check(pixels.AsSpan(1024).SequenceEqual(sentinel),"callback retains outside full scratch rectangle without implicit clear");
        var retained=pixels.ToArray();
        void Reject(Action action,string reason){var rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}raster.Read(70,pixels);Check(rejected&&pixels.SequenceEqual(retained),reason);}
        Reject(()=>callback.Composite(commands[0],clocks[0],pending[0]),"missing successful outer Begin rejects before draw");
        Reject(()=>new Sys4PreparedQueueFallback(raster,70,70,70,37),"destination feedback rejects without mutation");
        Reject(()=>new Sys4PreparedQueueFallback(raster,70,70,36,999),"missing second scratch rejects without mutation");
        var wrong=new Sys4NativeSurfaceTransitionQueue.Command(0,1,0,1,71,0,0,0,0);
        Reject(()=>callback.Composite(wrong,1,true),"authored destination mismatch rejects before draw");
        // Replace second scratch under same key: old callback must reject before first draw.
        raster.PrepareTarget(37,256,1);raster.BeginScene();
        var staleRejected=false;try{callback.Composite(commands[0],clocks[0],pending[0]);}catch(InvalidOperationException){staleRejected=true;}
        raster.EndScene();raster.Read(70,pixels);Check(staleRejected&&pixels.SequenceEqual(retained),"same-key second scratch lifetime replacement rejects before first write");
        callback=new Sys4PreparedQueueFallback(raster,70,70,36,37);raster.Clear(37);raster.Render(37,drawB);
        raster.BeginScene();callback.Composite(commands[0],clocks[0],pending[0]);
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<100;n++)callback.Composite(commands[0],clocks[0],pending[0]);
        var allocation=GC.GetAllocatedBytesForCurrentThread()-allocated;raster.EndScene();Check(allocation==0,"prewarmed100 callback submissions allocate zero managed bytes");
        var crossThread=false;var thread=new Thread(()=>{try{callback.Composite(commands[0],clocks[0],pending[0]);}catch(InvalidOperationException){crossThread=true;}});thread.Start();thread.Join();Check(crossThread,"owning thread required");
        File.WriteAllText(Path.Combine(output,"prepared-queue-fallback.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,rows=count,pixels=count*256*2,repeats=2,alphaValues=tintValues.Count,allocationBytes=allocation,maxSubmissionMs=times.Max(),creationFlags=raster.CreationFlags,
            scope="Prepared24 clock-derived callback against owned x86 VB pixels; explicit outer clear/Begin, immutable prepared lifetimes; not full native queue/Unity/video/gameplay FPS acceptance"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
