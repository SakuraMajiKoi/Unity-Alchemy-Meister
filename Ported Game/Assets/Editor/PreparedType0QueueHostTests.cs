using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Vfs;
using Kamidori.Scripting;

internal static class PreparedType0QueueHostTests
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;
        public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;
        public void ConsumeEdges(){}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 10000;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;}
        public void StoreBaseVolume(int volume){Calls++;}
        public void ApplyPhysicalVolume(int volume){Calls++;}
        public void Start(int soundId,int loopMode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}
        public void Stop(){Calls++;}
    }
    private sealed class Wait : ISys4NativeGraphicsOwnerHost
    {
        public Sys4NativeGraphicsWaitState GraphicsState {get;}
        internal Wait(Sys4NativeGraphicsWaitState state)=>GraphicsState=state;
        public bool QueryGraphicsPending()=>GraphicsState.QueryPending();
        public bool QueryMoviesPending()=>false;
        public int ReadEffectSkipOnClick()=>0;
        public void RequestForceCompletion()=>GraphicsState.RequestForceCompletion();
        public void UpdateForcedManagers()=>throw new InvalidOperationException("Unexpected forced fixture manager");
        public void CompleteMovieEffects()=>throw new InvalidOperationException("Unexpected movie completion");
    }
    internal static void Run(string root,string oracle,string output,bool rangePass=false,bool framePass=false)
    {
        PreparedCanonicalQueueTests.Run(root,output);
        PreparedRecordRasterTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/PreparedSpriteConnection234Physical/x64"),output);
        PreparedSpriteConnectionTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/PreparedSpriteConnection234Physical/x64"),output);
        NativeSpriteVerticesTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpriteVertices233PhysicalFinal/x64"),output);
        var packet=File.ReadAllBytes(Path.Combine(oracle,"selected-clocks.bin"));var count=packet.Length/20;
        var states=File.ReadAllBytes(Path.Combine(oracle,"x86/repeat-0/states.bin"));
        var expected=Enumerable.Range(0,3).Select(l=>File.ReadAllBytes(Path.Combine(oracle,$"x86/repeat-0/level-{l}.rgba"))).ToArray();
        if(packet.Length%20!=0||count!=1258||states.Length!=count*20||expected.Any(e=>e.Length!=count*1024))throw new InvalidOperationException("Incomplete worker oracle");
        using var raster=new Sys4PreparedTargetRaster();
        var a=new byte[1024];var b=new byte[1024];
        for(var x=0;x<256;x++){a[x*4]=(byte)x;a[x*4+1]=203;a[x*4+2]=71;a[x*4+3]=(byte)x;b[x*4]=59;b[x*4+1]=(byte)(255-x);b[x*4+2]=181;b[x*4+3]=(byte)(255-x);}
        raster.PrepareSource(1,256,1,0,a);raster.PrepareSource(2,256,1,0,b);
        PreparedSourceLifetimeTests.Run(raster,a,output);
        foreach(var id in new ulong[]{36,37,70,197})raster.PrepareTarget(id,256,1);
        var effects=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");
        raster.PrepareFade(200,1,File.ReadAllBytes(Path.Combine(effects,"rcdata-200-1041.bin")));
        raster.PrepareFade(201,2,File.ReadAllBytes(Path.Combine(effects,"rcdata-201-1041.bin")));
        raster.PrepareAuxiliary(203,File.ReadAllBytes(Path.Combine(effects,"rcdata-203-1041.bin")));
        var targets=new Dictionary<int,ulong>{{36,36},{37,37},{70,70},{197,197}};
        var resources=new Dictionary<int,ulong>{{200,200},{201,201},{203,203}};
        var draws=new Dictionary<int,Sys4PreparedTargetRaster.Draw[]>{
            {10,new[]{new Sys4PreparedTargetRaster.Draw{Source=1,Width=256,Height=1,M11=1,M22=1,Argb=uint.MaxValue}}},
            {20,new[]{new Sys4PreparedTargetRaster.Draw{Source=2,Width=256,Height=1,M11=1,M22=1,Argb=uint.MaxValue}}}};
        var checks=0;var vmPixels=0;long allocation=0;var times=new List<double>();var pixels=new byte[1024];
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Prepared queue: "+reason);}
        for(var level=0;level<=2;level++)
        {
            var vm=new Sys4Vm();var render=vm.RenderState;render.Draw(10,1,0,0,256,1,0,0);render.Draw(20,2,0,0,256,1,0,0);
            var control=vm.TransitionState;var manager=new Sys4NativeGraphicsWaitState(control);
            var queue=new Sys4NativeSurfaceTransitionQueue(manager);queue.Enqueue(7,70,10,1,20,1,0,1,_=>{});
            var setup=new Sys4NativeQueueInitialization(0,false);
            var raw=Enumerable.Range(0,48).Select(i=>unchecked(0x80000000u+(uint)i)).ToArray();
            var matrix=new Sys4NativeOuterMatrixState(raw,new uint[48],0,31,0);
            var device=new Sys4NativeDeviceSceneState(0,0,0);
            Sys4PreparedType0QueueHost? host=null;
            host=new Sys4PreparedType0QueueHost(raster,queue,setup,matrix,targets,resources,197,level,8,4,(id,view)=>{
                if(!view)throw new InvalidOperationException("Captured configured view changed");
                render.UpdateNativeFiniteRecord(id,manager.ClockB56C,vm.SceneEntityState,manager);
                if(render.TryGetLayer(id,out var record)&&(record.NativeFlags&0x10001)==1)raster.Render(targets[host!.SelectedTarget],draws[id]);
            });
            var worker=new Sys4NativeType0QueueWorker(render,queue,device,manager,host);worker.PrepareRecordTraversal();
            var commit=new Func<int,bool>(host.CommitPreparedResource);var begin=new Func<int>(host.PhysicalBeginScene);var end=new Func<int>(host.PhysicalEndScene);
            var configuredView=new Sys4NativeConfiguredViewState(manager);
            var retainedView=Enumerable.Range(0,16).Select(i=>i%5==0?0x3f800000u:0u).ToArray();
            var windowPivot=new Sys4PreparedWindowPivotHost(configuredView,manager,
                ()=>throw new InvalidOperationException("Disabled fixture view unexpectedly sampled outer composite"),
                ()=>throw new InvalidOperationException("Disabled fixture view unexpectedly sampled selected target"),
                ()=>throw new InvalidOperationException("Disabled fixture view unexpectedly sampled window geometry"));
            var preparedView=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(configuredView,manager,retainedView,windowPivot);
            var rangeHost=new Sys4PreparedRangeRenderHost(host,worker,queue,setup,manager,0,0,0,
                null,(id,now,owner)=>throw new InvalidOperationException("Empty fixture range unexpectedly drew record"),
                ()=>throw new InvalidOperationException("Unexpected overlay"),()=>throw new InvalidOperationException("Unexpected target38 publication"),
                ()=>throw new InvalidOperationException("Unexpected window Present"),preparedView);
            var range=new Sys4NativeRangeRenderPass(render,device,manager,rangeHost);range.PrepareRecordTraversal();
            var frameGate=new Sys4NativeFrameRenderGate(manager,render);
            var stageBytes=new long[8];
            void Submit(int row,bool reset=true)
            {
                var offset=row*20;var clock=BitConverter.ToUInt32(packet,offset);
                var before=GC.GetAllocatedBytesForCurrentThread();
                if(reset)queue.Enqueue(7,70,10,1,20,1,BitConverter.ToInt32(packet,offset+8),BitConverter.ToInt32(packet,offset+12),_=>{});
                var afterEnqueue=GC.GetAllocatedBytesForCurrentThread();stageBytes[3]+=afterEnqueue-before;
                if(reset){queue.Visit(7,unchecked((uint)BitConverter.ToInt32(packet,offset+4)));queue.PrepareKeyTraversal();}
                var afterVisit=GC.GetAllocatedBytesForCurrentThread();stageBytes[4]+=afterVisit-afterEnqueue;
                render.ClearNativeRangeSuppression(10);render.ClearNativeRangeSuppression(20);
                var afterClear=GC.GetAllocatedBytesForCurrentThread();stageBytes[5]+=afterClear-afterVisit;
                control.NativeField55DFC=BitConverter.ToInt32(packet,offset+16);manager.ObserveClock(clock);if(!rangePass)manager.BeginManager(true);
                var afterManager=GC.GetAllocatedBytesForCurrentThread();stageBytes[6]+=afterManager-afterClear;
                if(!rangePass){if(!device.Begin(begin))throw new InvalidOperationException("Outer Begin failed");matrix.SaveAndReset();}
                var prepared=GC.GetAllocatedBytesForCurrentThread();stageBytes[7]+=prepared-afterManager;stageBytes[0]+=prepared-before;
                if(rangePass){if(!(framePass?frameGate.ExecuteCapturedFrame(range,clock,1,0,1,0,0,false,true,out _,out _):range.Execute(0,0,clock)))throw new InvalidOperationException("Prepared range begin failed");}
                else if(!worker.ExecutePreparedCommands(clock,setup,commit))throw new InvalidOperationException("Prepared initialization failed");
                stageBytes[1]+=GC.GetAllocatedBytesForCurrentThread()-prepared;
            }
            void Finish(){var before=GC.GetAllocatedBytesForCurrentThread();if(!rangePass){device.End(end);matrix.Restore();manager.EndManager();}stageBytes[2]+=GC.GetAllocatedBytesForCurrentThread()-before;}
            for(var repeat=0;repeat<2;repeat++)for(var row=0;row<count;row++)
            {
                var watch=Stopwatch.StartNew();Submit(row);watch.Stop();times.Add(watch.Elapsed.TotalMilliseconds);
                var offset=row*20;var nativePending=BitConverter.ToInt32(states,offset+4);
                var live=queue.Count!=0?queue.OrderedCommands.Single():default;
                Check(rangePass&&nativePending==0?queue.Count==0:queue.Count==1&&unchecked((uint)live.Start4)==BitConverter.ToUInt32(states,offset)&&unchecked((uint)live.DurationC)==BitConverter.ToUInt32(states,offset+16),"native visited start/live duration row"+row);
                Check(manager.PendingB57C==BitConverter.ToInt32(states,offset+4)&&manager.DirtyB574==((manager.PendingB57C!=0||BitConverter.ToInt32(packet,offset+16)!=0)?1:0),"pending/dirty tail row"+row);
                Check(host.SelectedTarget==197&&device.Active458==(rangePass?0:1)&&device.Nesting45C==0&&matrix.NestingA5A0==(rangePass?0:1)&&
                    (!rangePass||!manager.ManagerPassActive&&control.NativeField55DFC==0&&render.Layers.All(r=>(r.NativeFlags&0x10000)==0)),"target/outer scene/matrix retained row"+row);
                Finish();raster.Read(70,pixels);
                Check(pixels.AsSpan().SequenceEqual(expected[level].AsSpan(row*1024,1024)),"full coordinator clock pixels level"+level+" row"+row);
            }
            File.WriteAllBytes(Path.Combine(output,"level-"+level+"-settled.rgba"),pixels);
            Check(setup.AlphaResource==(level==0?0:level==1?200:201)&&setup.BlurReady==(level==2),"native resource ownership per level");
            Check(control.NativeField55DFC==0&&matrix.NestingA5A0==0&&Enumerable.Range(0,48).All(i=>matrix.CurrentWord(i)==raw[i])&&matrix.CurrentModeA598==31,"outer cleanup restores raw matrix/mode and consumes force");
            var allocationRow=rangePass?Enumerable.Range(0,count).First(i=>BitConverter.ToInt32(states,i*20+4)==1&&BitConverter.ToInt32(packet,i*20+16)==0):0;
            Submit(allocationRow);Finish();Submit(allocationRow,false);Finish();var start=GC.GetAllocatedBytesForCurrentThread();
            Array.Clear(stageBytes,0,stageBytes.Length);
            // Native commands remain registered across manager passes. Fixture
            // re-registration/setup is outside active coordinator allocation gate.
            for(var n=0;n<100;n++){Submit(allocationRow,false);Finish();}
            var allocated=GC.GetAllocatedBytesForCurrentThread()-start;allocation+=allocated;
            if(allocated!=0)Console.WriteLine("Allocation attribution level"+level+" bytes="+allocated+" setup/worker/finish="+string.Join(",",stageBytes));
            Check(allocated==0,"prewarmed complete coordinator allocates zero level"+level);
            if(rangePass)
            {
                // Actual VM223 ->222 uses the same records, pending/dirty owner,
                // prepared target callbacks and physical range coordinator.
                var vmRow=Enumerable.Range(0,count).First(i=>BitConverter.ToInt32(states,i*20+4)==1&&
                    BitConverter.ToInt32(packet,i*20+4)==0&&BitConverter.ToInt32(packet,i*20+16)==0);
                var at=vmRow*20;var captured=BitConverter.ToUInt32(packet,at);
                render.Draw(30,1,0,0,1,1,0,0);vm.SceneEntityState.ApplyTransform220(30,0,1000,default);
                render.TryGetLayer(30,out var unreached);worker.PrepareRecordTraversal();range.PrepareRecordTraversal();
                var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
                var header=Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN"));
                static Sys4Argument L(int v)=>new Sys4Argument(0,unchecked((uint)v));
                var script=new Sys4Script(header,new[]{
                    new Sys4Instruction(60,0x223,"numeric-transition",new[]{L(7),L(70),L(10),L(1),L(20),L(1),L(BitConverter.ToInt32(packet,at+8)),L(BitConverter.ToInt32(packet,at+12))}),
                    new Sys4Instruction(128,0x222,"numeric-range",new[]{L(0),L(0)}),
                    new Sys4Instruction(148,2,"end",Array.Empty<Sys4Argument>())},152);
                vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"PREPARED_RANGE_VM.BIN");
                var sampleTick=1000u;
                var (_,clock)=WorkspaceHostClockJournal.Record(0,vm.TimerState.VirtualTimeMilliseconds,()=>{var value=sampleTick;sampleTick+=16;return value;},
                    _=>throw new InvalidOperationException("Unexpected native sleep"));
                var input=(ISys4NativeFlaggedInputHost)clock.BindInput(()=>0,new Input());
                var physicalBgm=new Bgm();var bgm=clock.BindBgm(()=>0,physicalBgm);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
                Func<bool> voice=()=>clock.VoiceEnded(0,()=>true);
                var foreignRange=new Sys4NativeRangeRenderPass(new Sys4RenderState(),device,manager,rangeHost);
                var beforeForeignClock=manager.ClockB56C;var foreignGateRejected=false;
                try{frameGate.ExecuteCapturedFrame(foreignRange,99,1,0,1,0,0,false,true,out _,out _);}
                catch(InvalidOperationException){foreignGateRejected=true;}
                Check(foreignGateRejected&&manager.ClockB56C==beforeForeignClock,"foreign frame pass rejects before captured clock publication");
                var rejectedPolicy=false;
                try{vm.AttachRecordedNativePresentation(clock.Bind(()=>0),input,bgm,voice,wait,queue,host.ValidatePreparedTransitionTarget,foreignRange);}
                catch(InvalidOperationException){rejectedPolicy=true;}
                Check(rejectedPolicy&&!vm.TimerState.NativeClockEnabled&&vm.CanPromoteNativeInputBank&&
                    vm.AudioState.NativeBgm==null&&physicalBgm.Calls==0,"foreign bundle rejects before clock/input/audio activation");
                vm.AttachRecordedNativePresentation(clock.Bind(()=>0),input,bgm,voice,wait,queue,host.ValidatePreparedTransitionTarget,range);
                Check(vm.TimerState.NativeClockEnabled&&vm.AudioState.NativeBgm!=null&&physicalBgm.Calls==0,"complete recorded presentation bundle attaches without physical audio calls");
                rejectedPolicy=false;
                try{vm.AttachRecordedNativePresentation(clock.Bind(()=>0),input,bgm,voice,wait,queue,host.ValidatePreparedTransitionTarget,range);}
                catch(InvalidOperationException){rejectedPolicy=true;}
                Check(rejectedPolicy&&physicalBgm.Calls==0,"duplicate bundle rejects before physical callbacks");
                control.NativeField55DFC=0;manager.ObserveClock(captured);
                var trace=vm.StepFrame(2);raster.Read(70,pixels);vmPixels+=256;
                Check(trace.FrameExecutedInstructionCount==2&&vm.EntryControlState.Progress==5,"actual VM223/222 execute within same immediate slice");
                Check(pixels.AsSpan().SequenceEqual(expected[level].AsSpan(vmRow*1024,1024)),"actual VM223/222 exact physical oracle pixels");
                Check(queue.Count==1&&manager.PendingB57C==1&&manager.ClockB56C==captured&&
                    vm.SceneEntityState.Composition223CallCount==0,"actual VM uses same native queue/manager without resampling clock or fake entities");
                Check(device.Active458==0&&matrix.NestingA5A0==0&&!manager.ManagerPassActive&&host.SelectedTarget==197,"actual VM222 restores owned physical range state");
                Check(render.Layers.All(r=>(r.NativeFlags&0x10000)==0),"actual VM222 clears native suppression");
                Check(vm.TimerState.VirtualTimeMilliseconds>0&&unreached.NativeField34==0&&vm.SceneEntityState.HasTransformChannels(30),"native VM does not age unreached entrance through legacy global clock");
            }
            render.CopyLayer(10,10);manager.ObserveClock(100);manager.BeginManager(true);var rejected=false;
            try{worker.ExecutePreparedCommands(100,setup,commit);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&host.SelectedTarget==197,"same-key record replacement rejects before target mutation");manager.EndManager();
            PreparedQueueViewTests.Run(raster,targets,resources,level,output);
        }
        var report=new Report{rangePass=rangePass,framePass=framePass,vmPixels=vmPixels,checks=checks,rows=count,pixels=count*256*6,allocationBytes=allocation,maxSubmissionMs=times.Max()};
#if UNITY_EDITOR
        var json=JsonUtility.ToJson(report,true);
#else
        var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true,IncludeFields=true});
#endif
        File.WriteAllText(Path.Combine(output,"prepared-type0-queue-host.json"),json);
    }
    [Serializable] private sealed class Report
    {
        public string status="PASS",scope="Prepared type0 coordinator/optional complete owned-target range pass/actual scratch draws/fallback/Fade/203 compile/native states and nested scene ownership; synthetic inputs, not full manager/video/FPS acceptance";
        public bool rangePass,framePass;public int vmPixels;
        public int checks,rows,levels=3,repeats=2,pixels;
        public long allocationBytes;
        public double maxSubmissionMs;
    }
}
