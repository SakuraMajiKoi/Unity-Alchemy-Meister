#nullable enable
using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;

internal static class PreparedCreatedRenderTargetTests
{
    internal static void Run(string output)
    {
        int checks=0,pixels=0,cases=0;double maxMs=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Created render target302: "+message);}
        void Reject(Action action,string message){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}catch(NotSupportedException){rejected=true;}Check(rejected,message);}
        using(var raster=new Sys4PreparedTargetRaster())
        {
            //Authored1024x576 native target profile; shared D16, not per-target.
            raster.PrepareNativeDepth(1024,576);
            Reject(()=>raster.PrepareNativeDepth(1024,576),"one shared depth owner");
            foreach(var dimensions in new[]{(64,256),(64,512),(1024,576)})
            foreach(var profile in new[]{(1,false),(2,false),(2,true)})
            {
                cases++;int width=dimensions.Item1,height=dimensions.Item2;ulong input=(ulong)(100+cases*3),alias=input+1,outputKey=input+2;
                var bytes=new byte[width*height*4];for(int n=0;n<bytes.Length;n+=4){bytes[n]=(byte)(n/4*7+19);bytes[n+1]=(byte)(n/4*11+31);bytes[n+2]=(byte)(n/4*13+47);bytes[n+3]=128;}
                raster.PrepareSource(input,width,height,0,bytes);raster.PrepareCreatedRenderTargetSource32(alias,width,height,profile.Item1,profile.Item2);raster.PrepareTarget(outputKey,width,height);
                var source=raster.PreparedSource(alias);var target=raster.PreparedTarget(alias);var read=new byte[bytes.Length];var sampled=new byte[bytes.Length];var reference=new byte[bytes.Length];
                var write=new[]{new Sys4PreparedTargetRaster.Draw{Source=input,Width=width,Height=height,M11=1,M22=1,Argb=uint.MaxValue,Blend=0}};
                var sample=new[]{new Sys4PreparedTargetRaster.Draw{Source=alias,Width=width,Height=height,M11=1,M22=1,Argb=uint.MaxValue,Blend=0}};
                var opaque=profile.Item1==2&&profile.Item2;
                Check(ReferenceEquals(target.AliasSource,source)&&source.RenderTargetAlias&&source.NativeRenderTargetKind==profile.Item1&&source.OpaqueRenderTarget==opaque&&!source.Mutable&&!source.PixelsDefined,"shared logical token, kind/format and undefined fresh contents");
                Reject(()=>raster.ReadSource(alias,source,read),"fresh pixels cannot be read or adopted");
                Reject(()=>raster.Render(outputKey,sample),"fresh source cannot be sampled");
                Reject(()=>raster.BeginSourceWrite(alias,source),"render target cannot use ordinary managed LockRect");
                Reject(()=>raster.PrepareSource(alias,width,height,0,bytes),"ordinary preparation cannot replace half of alias");
                Reject(()=>raster.PrepareTarget(alias,width,height),"target preparation cannot replace half of alias");
                Reject(()=>raster.ClearNative(alias,target),"clear requires selected target without implicit rebind");
                var version=source.ContentVersion;var uploads=raster.SourcePreparationCount;
                raster.SelectTarget(alias);raster.ClearNative(alias,target);
                Check(source.PixelsDefined&&source.ContentVersion==version+1,"successful native clear initializes full source and increments epoch");
                raster.ReadSource(alias,source,read);
                for(int n=0;n<read.Length;n++){Check(read[n]==(n%4==3&&opaque?255:0),"native transparent/opaque clear normalized bytes");}
                pixels+=width*height;
                raster.Render(alias,write);Check(source.ContentVersion==version+2&&raster.SourcePreparationCount==uploads,"target write changes same source without upload");
                raster.ReadSource(alias,source,read);
                //Existing accepted ordinary A8 pipeline supplies independent
                //draw result; native blend0 is SRCALPHA/INVSRCALPHA, not copy.
                raster.Clear(outputKey);raster.Render(outputKey,write);raster.Read(outputKey,reference);
                for(int n=0;n<read.Length;n++){var expected=n%4==3&&opaque?255:reference[n];Check(read[n]==expected,"kind/format target bytes equal independent ordinary draw");}
                var referenceKey=input+10000;var referenceTarget=input+20000;
                raster.PrepareSource(referenceKey,width,height,0,read);raster.PrepareTarget(referenceTarget,width,height);
                var referenceSample=new[]{new Sys4PreparedTargetRaster.Draw{Source=referenceKey,Width=width,Height=height,M11=1,M22=1,Argb=uint.MaxValue,Blend=0}};
                raster.Clear(outputKey);raster.Render(outputKey,sample);raster.Read(outputKey,sampled);
                raster.Clear(referenceTarget);raster.Render(referenceTarget,referenceSample);raster.Read(referenceTarget,reference);
                for(int n=0;n<read.Length;n++)Check(sampled[n]==reference[n],"same render-target texture samples exactly like captured ordinary bytes");
                uploads=raster.SourcePreparationCount;
                pixels+=width*height*2;
                if(cases==3)
                {
                    //Warm active publication: clear, authored input draw, alias
                    //sampling to next target. All buffers prepared before loop.
                    for(int n=0;n<64;n++){raster.SelectTarget(alias);raster.ClearNative(alias,target);raster.Render(alias,write);raster.Clear(outputKey);raster.Render(outputKey,sample);}
                    var allocated=GC.GetAllocatedBytesForCurrentThread();var timings=new double[4096];allocated=GC.GetAllocatedBytesForCurrentThread();
                    for(int n=0;n<timings.Length;n++)
                    {
                        var start=Stopwatch.GetTimestamp();raster.SelectTarget(alias);raster.ClearNative(alias,target);raster.Render(alias,write);raster.Clear(outputKey);raster.Render(outputKey,sample);
                        timings[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
                    }
                    Check(GC.GetAllocatedBytesForCurrentThread()==allocated,"warm complete target publication allocates zero managed bytes");
                    Array.Sort(timings);maxMs=timings[timings.Length-1];Check(maxMs<=16.67,"scoped target clear/write/sample fits frame budget");
                    Check(raster.SourcePreparationCount==uploads,"warm publication has zero source uploads");
                }
            }
        }
        File.WriteAllText(Path.Combine(output,"prepared-created-render-target302-tests.json"),"{\"status\":\"PASS\",\"cases\":"+cases+",\"checks\":"+checks+",\"pixels\":"+pixels+",\"warmFrames\":4096,\"allocationBytes\":0,\"activeUploadDelta\":0,\"frameMaxMs\":"+maxMs.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Explicit32-bit kind1/2 capability branches, shared D16 color-depth clear and single GPU source-target texture. Physical primitive only; native source epoch/bindings/capability acquisition/save/factory/gameplay remain unaccepted\"}");
    }
}
