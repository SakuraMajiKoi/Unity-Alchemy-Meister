#nullable enable
using System;

namespace Kamidori.Scripting
{
// Recovered00489DF0. Host methods own the native device/window matrices,
// queued raster work and prepared target pixels; no default host is installed.
internal interface ISys4NativeRangeRenderHost
{
    int SelectedTargetB548 { get; }
    int OuterCompositeB61C { get; }
    int DeviceMode48C { get; }
    int OverlayB634 { get; }
    int PhysicalBeginScene();
    int PhysicalEndScene();
    void SelectTarget(int id);
    void SaveAndResetOuterMatrix();
    void UpdateConfiguredView();
    void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager);
    void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager);
    void DrawOverlay();
    void PublishTarget38();
    void PresentBackbuffer();
    void RestoreOuterMatrix();
    void ClearQueuedWork();
}

//00477AC0 clears color AND depth (flags3, black0, depth1, stencil0).
// A color-only prepared raster is not a compatible implementation.
internal interface ISys4NativeTargetClearHost
{
    void ClearSelectedTargetAndDepth();
}

internal interface ISys4NativeConfiguredViewOwner
{
    Sys4NativeConfiguredViewState? ConfiguredViewState {get;}
}

internal interface ISys4NativeRawRecordOwner
{
    Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
}

internal sealed class Sys4NativeRangeRenderPass
{
    private readonly Sys4RenderState records;
    private readonly Sys4NativeRecordRegistry? rawRecords;
    internal Sys4NativeRecordRegistry? NativeRecordRegistry=>rawRecords;
    private readonly Sys4NativeDeviceSceneState device;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly ISys4NativeRangeRenderHost host;
    private readonly Func<int> physicalBegin,physicalEnd;
    internal Sys4NativeConfiguredViewState? ConfiguredViewState=>(host as ISys4NativeConfiguredViewOwner)?.ConfiguredViewState;
    internal bool IsOwnedBy(Sys4RenderState render,Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(records,render)&&ReferenceEquals(manager,owner);
    internal bool SharesDeviceOwners(Sys4NativeDeviceSceneState scene,ISys4NativeRangeRenderHost physical)=>ReferenceEquals(device,scene)&&ReferenceEquals(host,physical);
    private Sys4LayerRecord[]? preparedRecords;
    private int preparedRegistryRevision;
    internal void PrepareRecordTraversal()
    {
        if(rawRecords!=null)return;
        var layers=records.Layers;preparedRecords=new Sys4LayerRecord[layers.Count];
        for(var i=0;i<layers.Count;i++)preparedRecords[i]=layers[i];
        preparedRegistryRevision=records.NativeRegistryRevision;
    }
    internal Sys4NativeRangeRenderPass(Sys4RenderState records,Sys4NativeDeviceSceneState device,
        Sys4NativeGraphicsWaitState manager,ISys4NativeRangeRenderHost host)
    {this.records=records;this.device=device;this.manager=manager;this.host=host;physicalBegin=host.PhysicalBeginScene;physicalEnd=host.PhysicalEndScene;}

    internal Sys4NativeRangeRenderPass(Sys4RenderState resources,Sys4NativeRecordRegistry rawRecords,Sys4NativeDeviceSceneState device,
        Sys4NativeGraphicsWaitState manager,ISys4NativeRangeRenderHost host):this(resources,device,manager,host)
    {
        if(rawRecords==null||!rawRecords.IsOwnedBy(manager)||!ReferenceEquals((host as ISys4NativeRawRecordOwner)?.NativeRecordRegistry,rawRecords))throw new ArgumentException("Native range requires matching canonical raw registry.");
        this.rawRecords=rawRecords;
    }
    private void TraverseRaw(int first,int end,bool wholeRegistry,uint clock)
    {
        var registry=rawRecords!;var revision=registry.StructuralRevision;var count=registry.Count;
        for(var n=0;n<count;n++)
        {
            if(registry.StructuralRevision!=revision)throw new InvalidOperationException("Native raw registry changed during manager traversal.");
            var id=registry.IdAt(n);var record=registry.RequireExisting(id);Sys4RasterTiming.RecordsVisited++;
            if((wholeRegistry||first<=id&&id<end)&&(record.Word(0)&0x10001)==1)
            {
                var t=System.Diagnostics.Stopwatch.GetTimestamp();host.UpdateRecordAndDraw(id,clock,manager);
                Sys4RasterTiming.PhaseTicks[2]+=System.Diagnostics.Stopwatch.GetTimestamp()-t;Sys4RasterTiming.RecordsDrawn++;
            }
            if(registry.StructuralRevision!=revision)throw new InvalidOperationException("Native raw registry changed during copied draw traversal.");
            record.ClearRangeSuppression();
        }
    }

    internal void SelectExplicitTarget(int operand)
    {
        if(manager.ManagerPassActive)throw new InvalidOperationException("Explicit target command requires inactive manager.");
        //00480037 CMP999/JA: unsigned, including negative operands.
        host.SelectTarget(unchecked((uint)operand)<1000u?operand:-1);
    }
    internal void ClearExplicitTarget()
    {
        if(manager.ManagerPassActive)throw new InvalidOperationException("Explicit clear requires inactive manager.");
        if(host is not ISys4NativeTargetClearHost clear)
            throw new InvalidOperationException("Native20E requires explicit color/depth target owner.");
        if(host.DeviceMode48C==1&&host.SelectedTargetB548==-1)
        {
            host.SelectTarget(38);clear.ClearSelectedTargetAndDepth();host.SelectTarget(-1);
        }
        clear.ClearSelectedTargetAndDepth();
    }

    internal bool Execute(int first,int count,uint capturedClock)
        =>ExecuteCore(first,count,capturedClock,false);

    //00489C40 shares the recovered range setup/tail; its record phase has
    // no numeric range predicate and therefore includes signed extreme keys.
    internal bool ExecuteFrame(uint capturedClock)=>ExecuteCore(0,0,capturedClock,true);

    private bool ExecuteCore(int first,int count,uint capturedClock,bool wholeRegistry)
    {
        // The native range worker consumes B56C; it does not sample/advance time.
        if(manager.ClockB56C!=capturedClock||manager.ManagerPassActive)
            throw new InvalidOperationException("Native range pass requires captured clock and inactive manager owner.");
        if(preparedRecords!=null&&preparedRegistryRevision!=records.NativeRegistryRevision)
            throw new InvalidOperationException("Prepared range record registry changed before device begin.");
        if(!device.Begin(physicalBegin))return false;
        if(host.OuterCompositeB61C==0&&host.SelectedTargetB548<0&&host.DeviceMode48C==1)
            host.SelectTarget(38);
        manager.BeginManager(true);
        host.SaveAndResetOuterMatrix();
        host.UpdateConfiguredView();
        var tq=System.Diagnostics.Stopwatch.GetTimestamp();
        host.UpdateQueuedWork(capturedClock,manager);
        var tw=System.Diagnostics.Stopwatch.GetTimestamp();Sys4RasterTiming.PhaseTicks[0]+=tw-tq;var drawBefore=Sys4RasterTiming.PhaseTicks[2];
        var end=unchecked(first+count);
        // Queue work runs before the live ordered registry is captured. Native
        // per-record draw updates the existing record, not tree structure.
        if(rawRecords!=null)TraverseRaw(first,end,wholeRegistry,capturedClock);
        else
        {
            var layers=preparedRecords;
            if(layers==null)
            {
                var live=records.Layers;layers=new Sys4LayerRecord[live.Count];
                for(var i=0;i<live.Count;i++)layers[i]=live[i];
            }
            else if(preparedRegistryRevision!=records.NativeRegistryRevision)
                throw new InvalidOperationException("Prepared range record registry changed during queued work.");
            foreach(var record in layers)
            {
                if(preparedRecords!=null&&preparedRegistryRevision!=records.NativeRegistryRevision)
                    throw new InvalidOperationException("Prepared range registry changed during record traversal.");
                if((wholeRegistry||first<=record.LayerId&&record.LayerId<end)&&(record.NativeFlags&0x10001)==1)
                    host.UpdateRecordAndDraw(record.LayerId,capturedClock,manager);
                // Native clears each record immediately after its possible draw,
                // including inactive/suppressed/out-of-range records.
                records.ClearNativeRangeSuppression(record.LayerId);
            }
            if(preparedRecords!=null&&preparedRegistryRevision!=records.NativeRegistryRevision)
                throw new InvalidOperationException("Prepared range registry changed after record traversal.");
        }
        var to=System.Diagnostics.Stopwatch.GetTimestamp();Sys4RasterTiming.PhaseTicks[1]+=to-tw-(Sys4RasterTiming.PhaseTicks[2]-drawBefore);
        if((host.SelectedTargetB548<0||host.SelectedTargetB548==38)&&host.OverlayB634!=0)
            host.DrawOverlay();
        var tp=System.Diagnostics.Stopwatch.GetTimestamp();Sys4RasterTiming.PhaseTicks[3]+=tp-to;
        device.End(physicalEnd);
        if(host.SelectedTargetB548==38)host.PublishTarget38();
        // Publication may change selected target; native re-reads B548 here.
        if(host.SelectedTargetB548==-1)host.PresentBackbuffer();
        Sys4RasterTiming.PhaseTicks[4]+=System.Diagnostics.Stopwatch.GetTimestamp()-tp;
        host.RestoreOuterMatrix();
        if(manager.PendingB57C==0)host.ClearQueuedWork();
        manager.EndManager();
        return true;
    }
}
}
