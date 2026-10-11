using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;

internal static class NativeAdvTextureClearTests
{
    internal static void Run(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,
        Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,
        Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,Func<bool> render,
        byte[] frame,byte[] expectedFrame,int restoreWidth,int restoreHeight)
    {
        NativeDisplayBackgroundTests.Run(output,vm,sources,host,raster);
        var checks=0;var pixels=0;var comparisons=0;var times=new double[384];var at=0;long allocatedBytes=0;
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native ADV texture clear: "+why);}
        var rng=vm.RandomState;
        foreach(var dimensions in new[]{(17,13),(833,108),(400,720)})
        {
            var width=dimensions.Item1;var height=dimensions.Item2;var bytes=new byte[width*height*4];
            for(var n=0;n<bytes.Length;n++)bytes[n]=unchecked((byte)(n*17+33));
            var key=336000ul+(ulong)comparisons;raster.PrepareMutableSource(key,width,height,bytes);
            var token=raster.PreparedSource(key);var payload=host.PrepareSourcePayload(key,token,Math.Max(width,height));
            var geometry=sources.CaptureForSetup(84,width,height,new Sys4NativeSourceRectangle(2,1,width-2,height-1));
            geometry.InitializeCreated(width,height,0);geometry.SetBounds(new Sys4NativeSourceRectangle(2,1,width-2,height-1));
            host.BindSourcePayload(84,payload,geometry);writer.BindForSetup(84,geometry,payload);
            var known=sources.TryReadCreatedFlag728(84,out var created);
            var resourceKnown=sources.TryReadResourceIdentity(84,out var resource);
            var version=token.ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
            void Clear()
            {
                if(!sources.BeginTextureWriteForCommand(84,out var pitch)||pitch<width*4)
                    throw new InvalidOperationException("Native ADV clear failed owned texture lock");
                try{if(!sources.ZeroTextureRowsForCommand(84,height))throw new InvalidOperationException("Native ADV clear failed owned zero rows");}
                finally{if(!sources.EndTextureWriteForCommand(84))throw new InvalidOperationException("Native ADV clear failed owned unlock");}
            }
            var rejected=false;try{writer.ZeroRows(84,geometry,height);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&token.ContentVersion==version,"unlocked clear rejects without mutation");
            Clear();raster.ReadSource(key,token,bytes);
            for(var n=0;n<bytes.Length;n+=4){pixels++;Check(bytes[n]==0&&bytes[n+1]==0&&bytes[n+2]==0&&bytes[n+3]==0,"complete zero RGBA including outside prior glyph clip");}
            Check(token.ContentVersion==version+1&&token.PixelsDefined&&!token.WriteLocked,"exact one content publication at unlock");
            Check(sources.TryReadCreatedFlag728(84,out var afterCreated)==known&&(!known||afterCreated==created)&&
                sources.TryReadResourceIdentity(84,out var afterResource)==resourceKnown&&(!resourceKnown||afterResource==resource),"native memset does not mutate inline descriptor metadata");
            var foreign=new Sys4NativeSurfaceGeometry(width,height,geometry.Bounds);rejected=false;
            try{writer.ZeroRows(84,foreign,height);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"foreign/stale geometry rejects");
            record.SetDraw(84,0,0,width,height,0,0,0);raster.Clear(2);Check(render(),"zero texture canonical render");raster.Read(2,frame);
            raster.Clear(2);raster.Read(2,expectedFrame);Check(frame.AsSpan().SequenceEqual(expectedFrame),"rendered zero texture equals independent empty target");comparisons++;
            void Warm(){Clear();if(!render())throw new InvalidOperationException("Native ADV clear/render failed");}
            for(var n=0;n<100;n++)Warm();
            var before=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<128;n++){var started=Stopwatch.GetTimestamp();Warm();times[at++]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            allocatedBytes+=GC.GetAllocatedBytesForCurrentThread()-before;
            Check(raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"warm clear/render has no upload/grid preparation");
            Check(sources.TryReadLockedSourceB610(out var locked)&&locked==-1,"native B610 unlocked sentinel retained");
        }
        Array.Sort(times);Check(times[times.Length-1]<=16.67&&allocatedBytes==0,"representative clear/render within strict frame budget and zero warm allocation (maxMs="+times[times.Length-1].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",p50Ms="+times[times.Length/2].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",allocatedBytes="+allocatedBytes+",samples="+times.Length+")");
        Check(vm.RandomState==rng,"no RNG change");record.SetDraw(64,0,0,restoreWidth,restoreHeight,0,0,0);
        File.WriteAllText(Path.Combine(output,"native-adv-texture-clear336.json"),
            "{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"renderedComparisons\":"+comparisons+",\"samples\":"+times.Length+
            ",\"allocationBytes\":"+allocatedBytes+",\"frameMaxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+
            ",\"scope\":\"Native locked pitch/height memset, complete source/rendered pixels, metadata/epoch/lock guards and representative warm clear/render; synthetic state, not full ADV/factory/gameplay acceptance\"}");
    }
}
