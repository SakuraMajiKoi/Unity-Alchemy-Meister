using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedSourceLifetimeTests
{
    internal static void Run(Sys4PreparedTargetRaster raster,byte[] rgba,string output)
    {
        var checks=0;void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Prepared source lifetime: "+message);}
        var initial=raster.PreparedSource(1);
        Check(initial.Width==256&&initial.Height==1&&initial.Edge==0,"token upload facts");
        var rejected=false;try{raster.RequireSource(2,initial);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"different source binding rejects");
        rejected=false;try{raster.RequireSource(1,new Sys4PreparedTargetRaster.SourceToken(256,1,0));}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"foreign owner with same dimensions rejects");
        rejected=false;try{raster.PreparedSource(999);}catch(InvalidOperationException){rejected=true;}Check(rejected,"absent source rejects");
        //Native invalid argument fails before replacing existing GPU source.
        rejected=false;try{raster.PrepareSource(1,256,1,0,new byte[4]);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&ReferenceEquals(initial,raster.PreparedSource(1)),"failed preparation preserves resource/token");
        raster.PrepareSource(1,256,1,0,rgba);
        rejected=false;try{raster.RequireSource(1,initial);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&!ReferenceEquals(initial,raster.PreparedSource(1)),"successful native upload replaces token before draw");
        var current=raster.PreparedSource(1);
        for(var n=0;n<1000;n++)raster.RequireSource(1,current);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)raster.RequireSource(1,current);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed active lifetime validation zero allocations");
        File.WriteAllText(Path.Combine(output,"prepared-source-lifetime-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Real prepared GPU source replacement/failure and resource identity; upload facts only, no native source registry/bounds/record/draw owner/production/native-video/FPS acceptance\"}");
    }
}
