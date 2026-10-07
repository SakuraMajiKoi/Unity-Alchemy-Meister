using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;

internal static class PreparedTargetSamplingTests
{
    private static Sys4PreparedTargetRaster.Draw Draw(ulong source,int row,uint argb,int blend=0)=>new()
    {Source=source,Width=256,Height=1,Top=row,M11=1,M22=1,Argb=argb,Blend=blend};
    internal static void Run(string output)
    {
        using var raster=new Sys4PreparedTargetRaster();
        var a=new byte[256*4];var b=new byte[a.Length];
        for(var i=0;i<256;i++)
        {a[i*4]=(byte)i;a[i*4+1]=203;a[i*4+2]=71;a[i*4+3]=(byte)i;
         b[i*4]=59;b[i*4+1]=(byte)(255-i);b[i*4+2]=181;b[i*4+3]=(byte)(255-i);}
        raster.PrepareSource(1,256,1,0,a);raster.PrepareSource(2,256,1,0,b);
        raster.PrepareTarget(36,256,1);raster.PrepareTarget(37,256,1);
        raster.PrepareTarget(70,256,256);raster.PrepareTarget(71,256,256);
        raster.Clear(36);raster.Render(36,new[]{Draw(1,0,uint.MaxValue)});
        raster.Clear(37);raster.Render(37,new[]{Draw(2,0,uint.MaxValue)});
        var scratchA=new byte[a.Length];var scratchB=new byte[a.Length];raster.Read(36,scratchA);raster.Read(37,scratchB);
        // Comparison inputs are exact owned GPU scratch results, uploaded only during setup.
        raster.PrepareSource(3,256,1,0,scratchA);raster.PrepareSource(4,256,1,0,scratchB);
        var physical=new byte[256*256*4];var reference=new byte[physical.Length];
        var results=new List<object>();var timings=new List<double>();var checks=0;var pixels=0;
        for(var repeat=0;repeat<2;repeat++)for(var blend=0;blend<2;blend++)
        {
            var physicalA=Enumerable.Range(0,256).Select(y=>Draw(36,y,uint.MaxValue)).ToArray();
            var physicalB=Enumerable.Range(0,256).Select(y=>Draw(37,y,((uint)y<<24)|0xffffffu,blend)).ToArray();
            var referenceA=Enumerable.Range(0,256).Select(y=>Draw(3,y,uint.MaxValue)).ToArray();
            var referenceB=Enumerable.Range(0,256).Select(y=>Draw(4,y,((uint)y<<24)|0xffffffu,blend)).ToArray();
            raster.Clear(70);var timer=Stopwatch.StartNew();
            if(raster.BeginScene()<0)throw new InvalidOperationException("Owned outer scene failed");
            raster.RenderTarget(70,36,physicalA);raster.RenderTarget(70,37,physicalB);raster.EndScene();
            raster.Read(70,physical);var elapsed=timer.Elapsed.TotalMilliseconds;timings.Add(elapsed);
            raster.Clear(71);raster.Render(71,referenceA);raster.Render(71,referenceB);raster.Read(71,reference);
            if(!physical.SequenceEqual(reference))throw new InvalidOperationException("Direct target sampling differs from exact scratch upload comparison");
            pixels+=256*256;checks++;results.Add(new{repeat,blend,pixels=256*256,backendMs=elapsed});
        }
        var retained=physical.ToArray();
        var rejected=false;try{raster.RenderTarget(70,70,new[]{Draw(70,0,uint.MaxValue)});}catch(InvalidOperationException){rejected=true;}
        raster.Read(70,physical);if(!rejected||!physical.SequenceEqual(retained))throw new InvalidOperationException("Target feedback rejected after mutation");checks++;
        rejected=false;try{raster.RenderTarget(70,36,new[]{Draw(37,0,uint.MaxValue)});}catch(InvalidOperationException){rejected=true;}
        raster.Read(70,physical);if(!rejected||!physical.SequenceEqual(retained))throw new InvalidOperationException("Wrong target input rejected after mutation");checks++;
        raster.RenderTarget(70,36,Array.Empty<Sys4PreparedTargetRaster.Draw>());raster.Read(70,physical);
        if(!physical.SequenceEqual(retained))throw new InvalidOperationException("Empty sampling clears output");checks++;
        // A sampled scratch may become a destination again without feedback binding.
        raster.Clear(36);raster.Read(36,scratchA);raster.Read(70,physical);
        if(scratchA.Any(v=>v!=0)||!physical.SequenceEqual(retained))throw new InvalidOperationException("Sampler-to-destination transition lost ownership");checks++;
        File.WriteAllText(Path.Combine(output,"prepared-target-sampling.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,pixels,maxBackendMs=timings.Max(),results,
            scope="Owned ABI2 direct scratch target texture sampling versus exact GPU result upload: all256 source alpha and256 tint alpha, normal/additive and nested scenes; not native queued shader, progress, video or gameplay FPS acceptance"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
