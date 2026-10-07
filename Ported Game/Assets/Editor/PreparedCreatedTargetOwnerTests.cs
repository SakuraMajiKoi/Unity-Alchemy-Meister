#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedCreatedTargetOwnerTests
{
    internal static void Run(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedNativeSurfaceCreation previous,Action<int,Sys4Argument[]> execute)
    {
        int checks=0,pixels=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Created target owner303: "+label);}
        void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}catch(NotSupportedException){rejected=true;}Check(rejected,label);}
        Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
        var targets=new Sys4PreparedNativeRenderTargets(sources,host,raster);var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer,targets);
        raster.PrepareNativeDepth(1024,576);var rng=vm.RandomState;var uploads=raster.SourcePreparationCount;
        for(int n=0;n<3;n++)creator.PrepareTarget32(880+n,64,256,n==0?1:2,(ulong)(8000+n),n==2);
        sources.PrepareCreator(creator);var prepared=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
        try
        {
            for(int n=0;n<3;n++)
            {
                int slot=880+n,kind=n==0?1:2;ulong key=(ulong)(8000+n);var bytes=new byte[64*256*4];var token=raster.PreparedSource(key);
                Check(!sources.TryReadTextSource(slot,out var prior)||prior==null,"fixture target source slot initially absent");
                sources.CaptureReleaseFactsForSetup(slot,-1,0,null,null);
                for(int cycle=0;cycle<2;cycle++)
                {
                    execute(0x1f8,new[]{L(slot),L(64),L(256),L(kind)});
                    Check(sources.TryReadTextSource(slot,out var geometry)&&geometry!=null&&geometry.NativeKind418==kind&&geometry.Width==64&&geometry.Height==256,"actual1F8 publishes matching source geometry/kind");
                    Check(!token.PixelsDefined&&geometry!.TryReadMovieStatus(out var status)&&status==0&&sources.TryReadCreatedFlag728(slot,out var flag)&&flag==1,"fresh owner undefined,42C0,7281");
                    Reject(()=>targets.Select(slot,new Sys4NativeSurfaceGeometry()),"foreign geometry rejects before selection");
                    targets.Select(slot,geometry!);Check(targets.SelectedSourceId==slot,"selected source id reflects actual retained device target");targets.ClearSelected();raster.ReadSource(key,token,bytes);
                    for(int b=0;b<bytes.Length;b++)Check(bytes[b]==(b%4==3&&n==2?255:0),"canonical target clear initializes same sampled source");pixels+=64*256;
                    execute(0x1fa,new[]{L(slot)});
                    Check(!sources.TryReadTextSource(slot,out var retired)||retired==null,"actual1FA retires source epoch");
                    Reject(()=>targets.Select(slot,geometry!),"retired source epoch cannot select target");
                    //Device retains its bound surface after source destructor.
                    targets.ClearSelected();Check(token.PixelsDefined,"retired bound target remains clearable");
                    if(cycle==0)
                    {
                        Reject(()=>execute(0x1f8,new[]{L(slot),L(64),L(256),L(kind)}),"bound native texture replacement requires separate retained lease");
                        Check(token.PixelsDefined,"unsupported bound replacement does not reset preceding texture contents");
                    }
                    raster.SelectTarget(2); //Existing independently prepared fixture output.
                    Check(targets.SelectedSourceId==null,"external target rebind cannot expose stale native selection");
                    Reject(()=>targets.ClearSelected(),"retained alias clear rejects after external target rebind");
                }
            }
            Check(raster.SourcePreparationCount==prepared&&host.PreparedPayloadCount==grids&&vm.RandomState==rng&&vm.RandomModuloCount==0,"actual source cycles do not upload/prepare grids/change RNG");
        }
        finally{sources.PrepareCreator(previous);}
        File.WriteAllText(Path.Combine(output,"prepared-created-target-owner303-tests.json"),"{\"status\":\"PASS\",\"profiles\":3,\"cycles\":6,\"checks\":"+checks+",\"pixels\":"+pixels+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual canonical1F8/1FA, same source-target GPU owner/epoch, initialization and retained bound target clear; unsupported bound replacement rejects. Direct target methods; actual20D/20E host binding/backbuffer/window/capability/save/factory/video/gameplay still gates\"}");
    }
}
