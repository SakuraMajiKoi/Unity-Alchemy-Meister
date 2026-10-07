#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;

internal static class PreparedCanonicalQueueTests
{
    internal static void Run(string root,string output)
    {
        int checks=0,pixels=0,frames=0;double maxMs=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Canonical queue305: "+label);}
        var identity=new uint[16];var outer=new uint[48];for(int n=0;n<48;n++){outer[n]=n%16%5==0?0x3f800000u:0;if(n<16)identity[n]=outer[n];}
        var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
        var state=new Sys4NativeConfiguredViewState(manager);state.SetRange(8,4);state.SetTranslation(2,3,0);
        var view=new Sys4PreparedConfiguredViewHost(state,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using(var raster=new Sys4PreparedTargetRaster())
        {
            const int width=64,height=32;const ulong seed=9000;
            raster.PrepareTarget(seed,width,height);raster.PrepareNativeDepth(width,height);
            var projection=new uint[16];Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,0,0,width,height);
            var sprite=new Sys4PreparedSpriteRasterHost(raster,seed,raster.PreparedTarget(seed),projection,16,10,identity,true);
            Sys4PreparedNativeRenderTargets? nativeTargets=null;
            Sys4NativeSpriteDrawFacts Capture(int id)=>new Sys4NativeSpriteDrawFacts(1,nativeTargets!.SelectedSourceId??throw new InvalidOperationException(),0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
            var draw=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,Capture);
            var writer=new Sys4PreparedNativeSurfaceWriter(registry.Surfaces,draw,raster);nativeTargets=new Sys4PreparedNativeRenderTargets(registry.Surfaces,draw,raster);
            var creator=new Sys4PreparedNativeSurfaceCreation(registry.Surfaces,draw,raster,writer,nativeTargets);
            var targetMap=new Dictionary<int,ulong>{{36,9036},{37,9037},{70,9070},{197,9197}};
            foreach(var item in targetMap){creator.PrepareTarget32(item.Key,width,height,1,item.Value,false);raster.SelectNativeTarget(item.Value,raster.PreparedTarget(item.Value));sprite.PrepareSelectedDestinationForSetup(item.Value,raster.PreparedTarget(item.Value));}
            creator.Prepare(80,8,8,9080);creator.Prepare(81,8,8,9081);
            raster.SelectTarget(seed); //Preparation must release selected candidate before its native initialization.
            registry.Surfaces.PrepareCreator(creator);registry.Surfaces.PrepareWriter(writer);
            foreach(var item in targetMap)Check(registry.Surfaces.CreateForCommand(item.Key,width,height,1),"canonical scratch/destination creation");
            foreach(int slot in new[]{80,81}){Check(registry.Surfaces.CreateForCommand(slot,8,8,0),"ordinary fixture source creation");Check(registry.Surfaces.FillForCommand(slot,new Sys4NativeSourceRectangle(0,0,8,8),slot==80?0xff31577bu:0xffc38529u,255),"ordinary fixture source definition");}
            // Includes inactive range record, suppressed underlay and signed keys.
            var declarations=new[]{(-3,1u,80,0,0),(5,0x10001u,81,8,0),(9,0u,80,0,8),(10,1u,80,2,3),(11,0u,81,12,3),(12,1u,81,30,10),(20,1u,81,20,3)};
            foreach(var item in declarations)
            {var record=registry.EnsureForCommand(item.Item1);record.SetDraw(item.Item3,0,0,8,8,item.Item4,item.Item5,0);if((item.Item2&1)==0){var words=new uint[185];record.CopyWordsTo(words);words[0]=item.Item2;record.RestoreRetainedWords(words);}else if((item.Item2&0x10000)!=0)record.SetQueueSuppression();}
            var resourceMap=new Dictionary<int,ulong>{{200,9200},{201,9201},{203,9203}};
            var effects=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");
            raster.PrepareFade(9200,1,File.ReadAllBytes(Path.Combine(effects,"rcdata-200-1041.bin")));raster.PrepareFade(9201,2,File.ReadAllBytes(Path.Combine(effects,"rcdata-201-1041.bin")));raster.PrepareAuxiliary(9203,File.ReadAllBytes(Path.Combine(effects,"rcdata-203-1041.bin")));
            var expected=new Dictionary<int,byte[]>();var actual=new Dictionary<int,byte[]>();foreach(var item in targetMap){expected.Add(item.Key,new byte[width*height*4]);actual.Add(item.Key,new byte[width*height*4]);}
            foreach(int level in new[]{0,1,2})foreach(int elapsed in new[]{0,1,50,99,100,101})
            {
                const uint origin=1000;var clock=origin+(uint)elapsed;
                foreach(var item in declarations){var record=registry.RequireExisting(item.Item1);record.ClearRangeSuppression();if((item.Item2&0x10000)!=0)record.SetQueueSuppression();}
                var queue=new Sys4NativeSurfaceTransitionQueue(manager);queue.Enqueue(7,70,10,2,20,1,0,100,_=>{});queue.Visit(7,origin);queue.PrepareKeyTraversal();
                var initialization=new Sys4NativeQueueInitialization(0,false);var matrix=new Sys4NativeOuterMatrixState(outer,new uint[48],0,0,0);
                var host=new Sys4PreparedType0QueueHost(raster,queue,initialization,matrix,targetMap,resourceMap,197,level,8,4,(id,configured)=>draw.DrawForQueue(id,configured),state,manager,registry,nativeTargets);
                host.ClearSelectedTarget();var device=new Sys4NativeDeviceSceneState(0,0,0);
                var worker=new Sys4NativeType0QueueWorker(vm.RenderState,registry,queue,device,manager,host);
                var rangeHost=new Sys4PreparedRangeRenderHost(host,worker,queue,initialization,manager,1,0,0,registry,draw,()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException(),view);
                var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,device,manager,rangeHost);
                manager.ObserveClock(clock);Check(range.ExecuteFrame(clock),"canonical queue plus full raw range completes");
                Check(host.SelectedTarget==197&&nativeTargets.SelectedSourceId==197&&!manager.ManagerPassActive&&device.Active458==0&&device.Nesting45C==0,"queue restores same target and scene/manager tail");
                foreach(var item in targetMap)raster.ReadSource(item.Value,raster.PreparedSource(item.Value),actual[item.Key]);
                foreach(var item in declarations)Check((registry.RequireExisting(item.Item1).Word(0)&0x10000)==0,"full raw range clears queue suppression for every key");
                // Independent accepted legacy worker/direct raster draws, using
                // explicit source position and identity+translation view facts.
                var reference=new Sys4RenderState();foreach(var item in declarations){reference.Draw(item.Item1,item.Item3,0,0,8,8,item.Item4,item.Item5);reference.TryGetLayer(item.Item1,out var record);record!.NativeFlags=item.Item2;}
                var refManager=new Sys4NativeGraphicsWaitState();var refQueue=new Sys4NativeSurfaceTransitionQueue(refManager);refQueue.Enqueue(7,70,10,2,20,1,0,100,_=>{});refQueue.Visit(7,origin);refQueue.PrepareKeyTraversal();
                var refInit=new Sys4NativeQueueInitialization(0,false);var refMatrix=new Sys4NativeOuterMatrixState(outer,new uint[48],0,0,0);var refDevice=new Sys4NativeDeviceSceneState(0,0,0);
                Sys4PreparedType0QueueHost? refHost=null;
                void RefDraw(int id,bool configured)
                {reference.TryGetLayer(id,out var record);if(record==null||(record.NativeFlags&1)==0)return;foreach(var item in declarations)if(item.Item1==id){var transformed=configured&&id>=8&&id<12;raster.Render(targetMap[refHost!.SelectedTarget],new[]{new Sys4PreparedTargetRaster.Draw{Source=item.Item3==80?9080u:9081u,Width=8,Height=8,M11=1,M22=1,Left=item.Item4+(transformed?2:0),Top=item.Item5+(transformed?3:0),Argb=uint.MaxValue}});break;}}
                refHost=new Sys4PreparedType0QueueHost(raster,refQueue,refInit,refMatrix,targetMap,resourceMap,197,level,8,4,RefDraw);refHost.ClearSelectedTarget();
                var refWorker=new Sys4NativeType0QueueWorker(reference,refQueue,refDevice,refManager,refHost);refWorker.PrepareRecordTraversal();
                var refRangeHost=new Sys4PreparedRangeRenderHost(refHost,refWorker,refQueue,refInit,refManager,1,0,0,()=>{},(id,t,m)=>RefDraw(id,true),()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException());
                var refRange=new Sys4NativeRangeRenderPass(reference,refDevice,refManager,refRangeHost);refRange.PrepareRecordTraversal();refManager.ObserveClock(clock);Check(refRange.ExecuteFrame(clock),"independent reference full range completes");
                foreach(var item in targetMap){raster.Read(item.Value,expected[item.Key]);for(int b=0;b<expected[item.Key].Length;b++)Check(actual[item.Key][b]==expected[item.Key][b],"canonical queue/full range pixels match independent accepted worker");pixels+=width*height;}
                frames++;
            }
            Check(vm.RandomModuloCount==0&&vm.RenderState.Layers.Count==0,"canonical queue never populates legacy records or draws RNG");
            var warmQueue=new Sys4NativeSurfaceTransitionQueue(manager);warmQueue.Enqueue(7,70,10,2,20,1,0,100,_=>{});warmQueue.Visit(7,1000);warmQueue.PrepareKeyTraversal();
            var warmInitialization=new Sys4NativeQueueInitialization(0,false);var warmMatrix=new Sys4NativeOuterMatrixState(outer,new uint[48],0,0,0);
            var warmHost=new Sys4PreparedType0QueueHost(raster,warmQueue,warmInitialization,warmMatrix,targetMap,resourceMap,197,2,8,4,(id,configured)=>draw.DrawForQueue(id,configured),state,manager,registry,nativeTargets);
            var warmDevice=new Sys4NativeDeviceSceneState(0,0,0);
            bool rejected=false;try{new Sys4NativeType0QueueWorker(vm.RenderState,new Sys4NativeRecordRegistry(manager),warmQueue,warmDevice,manager,warmHost);}catch(ArgumentException){rejected=true;}Check(rejected,"foreign raw queue registry rejected before device work");
            var wrongMap=new Dictionary<int,ulong>(targetMap);wrongMap[36]=targetMap[37];rejected=false;
            try{new Sys4PreparedType0QueueHost(raster,warmQueue,warmInitialization,warmMatrix,wrongMap,resourceMap,197,2,8,4,(id,configured)=>draw.DrawForQueue(id,configured),state,manager,registry,nativeTargets);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&warmHost.SelectedTarget==197,"same-size wrong canonical target rejected before selection");
            var warmWorker=new Sys4NativeType0QueueWorker(vm.RenderState,registry,warmQueue,warmDevice,manager,warmHost);
            var warmRangeHost=new Sys4PreparedRangeRenderHost(warmHost,warmWorker,warmQueue,warmInitialization,manager,1,0,0,registry,draw,()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException(),view);
            var warmRange=new Sys4NativeRangeRenderPass(vm.RenderState,registry,warmDevice,manager,warmRangeHost);manager.ObserveClock(1050);
            for(int n=0;n<32;n++)warmRange.ExecuteFrame(1050);
            var uploads=raster.SourcePreparationCount;var grids=draw.PreparedPayloadCount;var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
            for(int n=0;n<times.Length;n++){var start=Stopwatch.GetTimestamp();warmRange.ExecuteFrame(1050);times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            Check(GC.GetAllocatedBytesForCurrentThread()==allocation&&raster.SourcePreparationCount==uploads&&draw.PreparedPayloadCount==grids,"warm canonical queue/full-frame zero allocation/upload/grid creation");
            Array.Sort(times);maxMs=times[times.Length-1];Check(maxMs<=16.67,"scoped canonical queue/full-frame budget");
        }
        File.WriteAllText(Path.Combine(output,"prepared-canonical-queue305-tests.json"),"{\"status\":\"PASS\",\"frames\":"+frames+",\"checks\":"+checks+",\"pixels\":"+pixels+",\"warmFrames\":128,\"allocationBytes\":0,\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameMaxMs\":"+maxMs.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Canonical raw type0 queue and full range across three shader levels/six clocks, native shared target/source, suppression/view/scene/restore. Independent legacy worker/direct draw comparison. Authored bootstrap/window/backbuffer/save/live factory/native video/gameplay remain gates\"}");
    }
}
