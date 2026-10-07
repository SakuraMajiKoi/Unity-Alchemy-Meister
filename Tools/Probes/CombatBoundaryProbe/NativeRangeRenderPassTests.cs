using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeRangeRenderPassTests
{
    private sealed class Host : ISys4NativeRangeRenderHost
    {
        internal readonly List<string> Events=new();
        internal readonly List<int> Drawn=new();
        internal readonly byte[] RetainedTarget=new byte[16];
        internal Action<uint,Sys4NativeGraphicsWaitState>? QueueAction;
        internal Action<int,uint,Sys4NativeGraphicsWaitState>? DrawAction;
        internal int BeginResult,EndResult=-1;
        internal bool PublishSelectsBackbuffer;
        public int SelectedTargetB548 {get;set;}=197;
        public int OuterCompositeB61C {get;set;}
        public int DeviceMode48C {get;set;}
        public int OverlayB634 {get;set;}
        public int PhysicalBeginScene(){Events.Add("begin");return BeginResult;}
        public int PhysicalEndScene(){Events.Add("end");return EndResult;}
        public void SelectTarget(int id){Events.Add("select:"+id);SelectedTargetB548=id;}
        public void SaveAndResetOuterMatrix()=>Events.Add("outer-save");
        public void UpdateConfiguredView()=>Events.Add("view");
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager)
        {Events.Add("queue");QueueAction?.Invoke(clock,manager);}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)
        {Events.Add("draw:"+id);Drawn.Add(id);RetainedTarget[unchecked((uint)id)%16]=(byte)id;
            DrawAction?.Invoke(id,clock,manager);}
        public void DrawOverlay()=>Events.Add("overlay");
        public void PublishTarget38(){Events.Add("publish38");if(PublishSelectsBackbuffer)SelectedTargetB548=-1;}
        public void PresentBackbuffer()=>Events.Add("present");
        public void RestoreOuterMatrix()=>Events.Add("outer-restore");
        public void ClearQueuedWork()=>Events.Add("queue-clear");
    }

    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native range pass: "+label);}
        Sys4RenderState Records(params (int Id,uint Flags)[] declarations)
        {
            var render=new Sys4RenderState();
            foreach(var (id,flags) in declarations)
            {render.Draw(id,192,0,0,1,1,0,0);render.TryGetLayer(id,out var record);record.NativeFlags=flags;}
            return render;
        }
        uint Flags(Sys4RenderState render,int id){render.TryGetLayer(id,out var record);return record.NativeFlags;}
        var records=Records((5,1),(4,0x10000),(3,1),(2,1),(-1,0x10000));
        var device=new Sys4NativeDeviceSceneState(0,0,7);
        var manager=new Sys4NativeGraphicsWaitState();manager.ObserveClock(123);manager.RequestForceCompletion();
        var host=new Host();host.RetainedTarget[15]=91;
        host.QueueAction=(clock,owner)=>
        {
            Check(owner.ManagerPassActive&&owner.ClockB56C==clock&&clock==123,"queue consumes captured manager clock");
            records.TryGetLayer(5,out var record);record.NativeFlags|=0x10000;
        };
        host.DrawAction=(id,clock,owner)=>
        {
            Check(Flags(records,-1)==0,"out-of-range earlier suppression cleared before first draw");
            if(id==2)
            {records.TryGetLayer(3,out var next);next.NativeFlags|=0x10000;
                records.TryGetLayer(2,out var current);current.NativeFlags|=0x10000;}
        };
        var pass=new Sys4NativeRangeRenderPass(records,device,manager,host);
        Check(pass.Execute(2,4,123),"successful device range");
        Check(host.Events.SequenceEqual(new[]{"begin","outer-save","view","queue","draw:2","end","outer-restore","queue-clear"}),"native selected-target call order");
        Check(host.Drawn.SequenceEqual(new[]{2}),"queued and earlier draw suppression checked live");
        Check(new[]{-1,2,3,4,5}.All(id=>(Flags(records,id)&0x10000)==0),"suppression cleared regardless of flags/range");
        Check(host.RetainedTarget[2]==2&&host.RetainedTarget[15]==91,"range pass never implicitly clears retained target");
        Check(device.Active458==0&&device.Ended460==1&&!manager.ManagerPassActive&&manager.ForceB578==0,
            "ignored End HRESULT and force consumed at native tail");

        // Failed Begin must not consume force, queue, suppression or pending state.
        var failedRecords=Records((7,0x10001));var failedManager=new Sys4NativeGraphicsWaitState();
        failedManager.ObserveClock(400);failedManager.BeginManager(true);failedManager.ReportOtherManagerPending(true);
        failedManager.EndManager();failedManager.RequestForceCompletion();
        var failedHost=new Host{BeginResult=-1};var failedDevice=new Sys4NativeDeviceSceneState(0,0,5);
        var revision=failedRecords.Revision;
        Check(!new Sys4NativeRangeRenderPass(failedRecords,failedDevice,failedManager,failedHost).Execute(0,10,400),"failed physical Begin returns");
        Check(failedHost.Events.SequenceEqual(new[]{"begin"})&&Flags(failedRecords,7)==0x10001&&
            failedRecords.Revision==revision&&failedManager.PendingB57C==1&&failedManager.DirtyB574==1&&
            failedManager.ForceB578==1&&failedDevice.Ended460==5,"failed Begin preserves all pending owners");

        foreach(var (selected,outer,mode,overlay,publishToBackbuffer) in new[]{
            (-1,0,0,1,false),(-1,0,1,1,true),(-1,1,1,0,false),(38,0,0,1,false),
            (197,0,1,1,false),(-2,0,0,1,false)})
        {
            var r=Records((8,1));var d=new Sys4NativeDeviceSceneState(0,0,0);
            var m=new Sys4NativeGraphicsWaitState();m.ObserveClock(100);
            var h=new Host{SelectedTargetB548=selected,OuterCompositeB61C=outer,DeviceMode48C=mode,
                OverlayB634=overlay,PublishSelectsBackbuffer=publishToBackbuffer};
            new Sys4NativeRangeRenderPass(r,d,m,h).Execute(8,1,100);
            var expected=new List<string>{"begin"};
            var finalTarget=selected;
            if(outer==0&&selected<0&&mode==1){expected.Add("select:38");finalTarget=38;}
            expected.AddRange(new[]{"outer-save","view","queue","draw:8"});
            if((finalTarget<0||finalTarget==38)&&overlay!=0)expected.Add("overlay");
            expected.Add("end");
            if(finalTarget==38){expected.Add("publish38");if(publishToBackbuffer)finalTarget=-1;}
            if(finalTarget==-1)expected.Add("present");
            expected.AddRange(new[]{"outer-restore","queue-clear"});
            Check(h.Events.SequenceEqual(expected),"special target/window/overlay/Present order "+selected+"/"+outer+"/"+mode);
        }

        var pendingRecords=Records((9,3));var pendingManager=new Sys4NativeGraphicsWaitState();pendingManager.ObserveClock(500);
        var pendingHost=new Host();pendingHost.DrawAction=(_,_,m)=>m.ReportOtherManagerPending(true);
        new Sys4NativeRangeRenderPass(pendingRecords,new Sys4NativeDeviceSceneState(0,0,0),pendingManager,pendingHost).Execute(9,1,500);
        Check(pendingManager.PendingB57C==1&&pendingManager.DirtyB574==1&&!pendingHost.Events.Contains("queue-clear"),"pending record preserves whole queued owner");
        var queuePendingHost=new Host();queuePendingHost.QueueAction=(_,m)=>m.ReportOtherManagerPending(true);
        var queueManager=new Sys4NativeGraphicsWaitState();queueManager.ObserveClock(600);
        new Sys4NativeRangeRenderPass(Records(),new Sys4NativeDeviceSceneState(0,0,0),queueManager,queuePendingHost).Execute(0,0,600);
        Check(queueManager.PendingB57C==1&&!queuePendingHost.Events.Contains("queue-clear"),"queued work runs and remains pending even for empty selected range");

        foreach(var (first,count) in new[]{(int.MaxValue,1),(0,0),(3,-1)})
        {
            var r=Records((int.MaxValue,0x10001),(0,1));var m=new Sys4NativeGraphicsWaitState();m.ObserveClock(10);
            var h=new Host();new Sys4NativeRangeRenderPass(r,new Sys4NativeDeviceSceneState(0,0,0),m,h).Execute(first,count,10);
            Check(!h.Drawn.Any()&&Flags(r,int.MaxValue)==1&&h.Events.Contains("queue-clear"),"signed wrapped/empty range still clears suppression "+first+"/"+count);
        }
        var nestedDevice=new Sys4NativeDeviceSceneState(1,2,3);var nestedHost=new Host{SelectedTargetB548=-1};
        var nestedManager=new Sys4NativeGraphicsWaitState();nestedManager.ObserveClock(20);
        new Sys4NativeRangeRenderPass(Records(),nestedDevice,nestedManager,nestedHost).Execute(0,0,20);
        Check(!nestedHost.Events.Contains("begin")&&!nestedHost.Events.Contains("end")&&
            nestedHost.Events.Contains("present")&&nestedDevice.Active458==1&&nestedDevice.Nesting45C==2&&
            nestedDevice.Ended460==3,"nested range restores nesting but retains native Present boundary");
        var mismatchHost=new Host();var mismatchManager=new Sys4NativeGraphicsWaitState();mismatchManager.ObserveClock(1);
        var mismatchPass=new Sys4NativeRangeRenderPass(Records(),new Sys4NativeDeviceSceneState(0,0,0),mismatchManager,mismatchHost);
        var rejected=false;try{mismatchPass.Execute(0,0,2);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&!mismatchHost.Events.Any(),"wrong captured clock rejected before physical work");
        var frameRecords=Records((int.MinValue,1),(-1,0x10001),(0,1),(int.MaxValue,3));
        var frameOwner=new Sys4NativeGraphicsWaitState();frameOwner.ObserveClock(123);
        var frameHost=new Host();var framePass=new Sys4NativeRangeRenderPass(frameRecords,new Sys4NativeDeviceSceneState(0,0,0),frameOwner,frameHost);
        framePass.PrepareRecordTraversal();
        Check(framePass.ExecuteFrame(123)&&frameHost.Drawn.SequenceEqual(new[]{int.MinValue,0,int.MaxValue}),"00489C40 visits all signed keys without artificial range limits");
        Check(frameHost.Events.SequenceEqual(new[]{"begin","outer-save","view","queue","draw:"+int.MinValue,"draw:0","draw:"+int.MaxValue,"end","outer-restore","queue-clear"}),"full frame setup/live record/tail sequence");
        Check(Flags(frameRecords,-1)==1&&!frameOwner.ManagerPassActive,"frame clears suppressed record and ends manager");
        frameHost.Events.Clear();frameRecords.CopyLayer(0,0);rejected=false;
        try{framePass.ExecuteFrame(123);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&frameHost.Events.Count==0,"prepared frame rejects replaced record identity before physical begin");
        File.WriteAllText(Path.Combine(output,"native-range-render-pass-tests.json"),JsonSerializer.Serialize(
            new{status="PASS",checks,scope="Actual native range coordinator ordering/flags/retained writes with explicit synthetic host; no production queued raster, native video, Unity/FPS or physical Present acceptance"},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
