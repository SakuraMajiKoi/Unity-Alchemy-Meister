using System;
using System.IO;
using System.Diagnostics;
using Kamidori.Scripting;
internal static class NativeSpriteVerticesTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"packets.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"native-rgba-0.bin"));
        if(!File.ReadAllBytes(Path.Combine(fixture,"native-rgba-1.bin")).AsSpan().SequenceEqual(oracle))throw new InvalidOperationException("Native sprite GPU oracle repeats differ.");
        int I(int at)=>BitConverter.ToInt32(input,at);
        var cases=I(4);var width=I(8);var height=I(12);var sw=I(16);var sh=I(20);var edge=I(24);var pixelLength=I(28);var checks=0;var pixelChecks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native sprite vertices: "+message);}
        Check(I(0)==0x3333324d&&cases==128&&input.Length==32+pixelLength+460*cases&&oracle.Length==12+cases*width*height*4,"complete independent physical fixture");
        var pixels=new byte[pixelLength];Buffer.BlockCopy(input,32,pixels,0,pixelLength);
        using(var raster=new Sys4PreparedTargetRaster())
        {
            raster.PrepareSource(1,sw,sh,edge,pixels);raster.PrepareTarget(2,width,height);raster.PrepareSpriteVertices();
            var source=raster.PreparedSource(1);var target=raster.PreparedTarget(2);
            for(var tile=0;tile<6;tile++)
            {
                var actual=raster.SourceChildDimensions(1,source,tile);
                Check(actual.Width==Math.Min(edge,sw-tile%3*edge)&&actual.Height==Math.Min(edge,sh-tile/3*edge),"actual owned child dimensions");
            }
            var vertices=new uint[120];var projection=new uint[16];var rgba=new byte[width*height*4];
            var legacy=new[]{new Sys4PreparedTargetRaster.Draw{Source=1,Tile=0,X=0,Y=0,Width=8,Height=8,Left=4,Top=5,M11=1,M22=1,Argb=0xffffffff,Blend=0}};
            raster.Clear(2);raster.Render(2,legacy);raster.Read(2,rgba);var legacyPixels=(byte[])rgba.Clone();
            for(var n=0;n<cases;n++)
            {
                var at=32+pixelLength+460*n;Buffer.BlockCopy(input,at+12,projection,0,64);Buffer.BlockCopy(input,at+76,vertices,96,384);
                for(var j=0;j<24;j++)vertices[j]=0xdeadbeef;
                raster.Clear(2);raster.RenderSpriteVertices(2,target,1,source,I(at),vertices,24,I(at+8),projection,I(at+4));raster.Read(2,rgba);
                var expected=12+n*rgba.Length;
                for(var pixel=0;pixel<rgba.Length;pixel+=4)
                {
                    pixelChecks++;
                    if(rgba[pixel]!=oracle[expected+pixel]||rgba[pixel+1]!=oracle[expected+pixel+1]||rgba[pixel+2]!=oracle[expected+pixel+2]||rgba[pixel+3]!=oracle[expected+pixel+3])throw new InvalidOperationException("Native sprite physical mismatch case "+n+" pixel "+pixel/4);
                }
                Check(vertices[0]==0xdeadbeef&&vertices[23]==0xdeadbeef,"borrowed packet input prefix retained");
            }
            raster.Clear(2);raster.Render(2,legacy);raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(legacyPixels),"old ABI2 pixels remain exact after full XYZ state restoration");
            // 669T: all packets back to back into one destination (separate native calls: tiles/blends/projections differ), then an old-ABI draw.
            // The deferred state restore must give exactly the pixels of the per-packet restore.
            byte[] Sequence(bool defer)
            {
                Sys4PreparedTargetRaster.DeferSpriteRestore=defer;
                try
                {
                    raster.Clear(2);raster.Render(2,legacy);
                    for(var n=0;n<cases;n++)
                    {
                        var at=32+pixelLength+460*n;Buffer.BlockCopy(input,at+12,projection,0,64);Buffer.BlockCopy(input,at+76,vertices,96,384);
                        raster.RenderSpriteVertices(2,target,1,source,I(at),vertices,24,I(at+8),projection,I(at+4));
                    }
                    raster.Render(2,legacy);raster.Read(2,rgba);return(byte[])rgba.Clone();
                }
                finally{Sys4PreparedTargetRaster.DeferSpriteRestore=true;}
            }
            var restoredSequence=Sequence(false);var deferredSequence=Sequence(true);
            Check(deferredSequence.AsSpan().SequenceEqual(restoredSequence),"669T deferred sprite state restore equals per-packet restore");
            // Test a prepared active path. GPU readback, fixture parsing and setup are outside it.
            var first=32+pixelLength;Buffer.BlockCopy(input,first+12,projection,0,64);Buffer.BlockCopy(input,first+76,vertices,96,384);
            for(var n=0;n<100;n++)raster.RenderSpriteVertices(2,target,1,source,I(first),vertices,24,I(first+8),projection,I(first+4));
            var tileIndex=I(first);var quadCount=I(first+8);var blend=I(first+4);var times=new double[128];
            var allocated=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<times.Length;n++)
            {
                var start=Stopwatch.GetTimestamp();raster.RenderSpriteVertices(2,target,1,source,tileIndex,vertices,24,quadCount,projection,blend);
                times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
            }
            allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Array.Sort(times);Check(allocated==0,"prepared full XYZ physical submission zero managed allocations");
            // Replaced source must reject before any physical output mutation.
            raster.Read(2,rgba);var retained=(byte[])rgba.Clone();raster.PrepareSource(1,sw,sh,edge,pixels);
            var rejected=false;try{raster.RenderSpriteVertices(2,target,1,source,0,vertices,24,1,projection,0);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"replaced source rejected before physical submission");raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(retained),"replaced source leaves retained pixels unchanged");
            File.WriteAllText(Path.Combine(output,"native-sprite-vertices-tests.json"),"{\"status\":\"PASS\",\"cases\":"+cases+",\"checks\":"+checks+",\"pixelChecks\":"+pixelChecks+",\"allocationBytes\":"+allocated+",\"submissionP95Ms\":"+times[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"submissionMaxMs\":"+times[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"scope\":\"Prepared full XYZ/UV GPU packets versus separate native-shaped D3D vertex/index-buffer oracle; synthetic physical readback, not native source/window/device policy/buffer error/native-video/gameplay60FPS acceptance\"}");
        }
    }
}
