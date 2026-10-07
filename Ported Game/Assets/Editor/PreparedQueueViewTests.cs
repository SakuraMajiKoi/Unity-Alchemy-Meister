using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedQueueViewTests
{
    internal static void Run(Sys4PreparedTargetRaster raster,IReadOnlyDictionary<int,ulong> targets,
        IReadOnlyDictionary<int,ulong> resources,int level,string output)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Prepared queue view: "+why);}
        var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var view=new Sys4NativeConfiguredViewState(manager);view.SetRange(10,1);
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);queue.Enqueue(7,70,10,1,20,1,0,1,_=>{});
        var setup=new Sys4NativeQueueInitialization(0,false);
        var raw=new uint[48];for(var n=0;n<48;n++)raw[n]=n%16%5==0?0x3f800000u:0u;
        var outer=new Sys4NativeOuterMatrixState(raw,new uint[48],0,0,0);
        var flags=new List<bool>();var ids=new List<int>();
        var host=new Sys4PreparedType0QueueHost(raster,queue,setup,outer,targets,resources,197,level,-777,123,
            (id,configured)=>{ids.Add(id);flags.Add(configured);},view,manager);
        Check(ReferenceEquals(host.ConfiguredViewState,view)&&host.ViewFirst428==10&&host.ViewCount42C==1,
            "live owner supersedes constructor fixture range");
        var render=vm.RenderState;render.Draw(10,1,0,0,1,1,0,0);render.Draw(20,2,0,0,1,1,0,0);
        var worker=new Sys4NativeType0QueueWorker(render,queue,new Sys4NativeDeviceSceneState(0,0,0),manager,host);
        worker.PrepareRecordTraversal();var clock=100u;
        void Visit(bool expected)
        {
            ids.Clear();flags.Clear();render.ClearNativeRangeSuppression(10);render.ClearNativeRangeSuppression(20);
            queue.Enqueue(7,70,10,1,20,1,0,1,_=>{});manager.ObserveClock(clock);manager.BeginManager(true);
            if(!worker.ExecutePreparedCommands(clock,setup,host.CommitPreparedResource))throw new InvalidOperationException("Prepared effects unavailable");
            Check(ids.Count==2&&ids[0]==10&&ids[1]==20&&flags[0]==expected&&flags[1]==expected,
                "current command FirstA mask applies to both scratch groups");
            manager.EndManager();clock++;
        }
        Visit(true);view.SetRange(0,0);
        Check(host.ViewFirst428==0&&host.ViewCount42C==0,"native reset immediately visible to queue host");Visit(false);
        view.SetRange(9,2);Visit(true);view.SetRange(20,1);Visit(false);
        view.SetRange(int.MaxValue,2);
        Check(host.ViewFirst428==int.MaxValue&&host.ViewCount42C==2,"signed raw range retained");Visit(false);
        var rejected=false;var foreign=new Sys4NativeGraphicsWaitState();
        try{new Sys4PreparedType0QueueHost(null!,queue,setup,outer,targets,resources,197,level,0,0,(_,__)=>{},view,foreign);}
        catch(ArgumentException){rejected=true;}Check(rejected,"foreign manager rejects before any raster/source query");
        rejected=false;
        try{new Sys4PreparedType0QueueHost(null!,queue,setup,outer,targets,resources,197,level,0,0,(_,__)=>{},view);}
        catch(ArgumentException){rejected=true;}Check(rejected,"missing manager rejects before raster query");
        rejected=false;
        try{new Sys4PreparedRangeRenderHost(host,worker,queue,setup,manager,0,0,0,()=>{},(_,__,___)=>{},()=>{},()=>{},()=>{});}
        catch(ArgumentException){rejected=true;}Check(rejected,"range cannot omit queue live-view owner");
        var second=new Sys4NativeConfiguredViewState(manager);var retained=new uint[16];
        var pivot=new Sys4PreparedWindowPivotHost(second,manager,()=>1,()=>throw new InvalidOperationException("Unused selected query"),
            ()=>throw new InvalidOperationException("Unused window query"));
        var prepared=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(second,manager,retained,pivot);rejected=false;
        try{new Sys4PreparedRangeRenderHost(host,worker,queue,setup,manager,0,0,0,null,(_,__,___)=>{},()=>{},()=>{},()=>{},prepared);}
        catch(ArgumentException){rejected=true;}Check(rejected,"same-manager foreign view identity rejects");
        Check(host.SelectedTarget==197,"owner failures preserve selected target");
        File.WriteAllText(Path.Combine(output,"prepared-queue-view-level-"+level+".json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"level\":"+level+",\"scope\":\"Owned physical worker reads live configured view range and rejects foreign graphs; record callbacks synthetic, no production/live transformed pixels/video/FPS claim\"}");
    }
}
