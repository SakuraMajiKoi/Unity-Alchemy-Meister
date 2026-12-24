#nullable enable
using System;

namespace Kamidori.Scripting
{
// Native0048959C..00489B1D type0 branch; shader/raster callbacks require a
// separately proved physical implementation. No production host installed.
internal interface ISys4NativeType0QueueHost
{
    int SelectedTarget {get;}
    int ShaderLevelB614 {get;}
    bool HasAlphaShaderB55C {get;}
    int ViewFirst428 {get;}
    int ViewCount42C {get;}
    void SelectTarget(int id);
    void ClearSelectedTarget();
    int PhysicalBeginScene();
    int PhysicalEndScene();
    void UpdateRecordAndDraw(int id,bool configuredView);
    void SaveAndResetOuterMatrix();
    void RestoreOuterMatrix();
    void CompositeFallback(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending);
    void CompositeShader(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending);
}
internal interface ISys4NativeType3QueueHost
{
    bool CanRenderType3 {get;}
    void CompositeType3(Sys4NativeQueueType3.Command command,Sys4NativeQueueType3.Sample sample);
}

internal interface ISys4NativeType2QueueHost
{
    void CompositeType2(Sys4NativeSurfaceTransitionQueue.Command command,Sys4NativeQueueType2.Place place,uint clock);
}

internal sealed class Sys4NativeType0QueueWorker
{
    private readonly Sys4RenderState records;
    private readonly Sys4NativeRecordRegistry? rawRecords;
    internal Sys4NativeRecordRegistry? NativeRecordRegistry=>rawRecords;
    internal bool IsOwnedBy(Sys4NativeSurfaceTransitionQueue candidate,Sys4NativeGraphicsWaitState owner,ISys4NativeType0QueueHost physical)=>ReferenceEquals(queue,candidate)&&ReferenceEquals(manager,owner)&&ReferenceEquals(host,physical);
    private readonly Sys4NativeSurfaceTransitionQueue queue;
    private readonly Sys4NativeDeviceSceneState device;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly ISys4NativeType0QueueHost host;
    private readonly Func<int> physicalBegin,physicalEnd;
    private Sys4LayerRecord[]? preparedRecords;
    private int preparedRegistryRevision;
    internal void PrepareRecordTraversal()
    {
        if(rawRecords!=null)return;
        var layers=records.Layers;preparedRecords=new Sys4LayerRecord[layers.Count];
        for(var i=0;i<layers.Count;i++)preparedRecords[i]=layers[i];
        preparedRegistryRevision=records.NativeRegistryRevision;
    }
    private ReadOnlySpan<Sys4LayerRecord> OrderedRecords
    {
        get
        {
            if(preparedRecords!=null)
            {
                if(preparedRegistryRevision!=records.NativeRegistryRevision)throw new InvalidOperationException("Prepared record registry changed.");
                return preparedRecords;
            }
            var layers=records.Layers;var array=new Sys4LayerRecord[layers.Count];
            for(var i=0;i<layers.Count;i++)array[i]=layers[i];return array;
        }
    }
    internal Sys4NativeType0QueueWorker(Sys4RenderState records,Sys4NativeSurfaceTransitionQueue queue,
        Sys4NativeDeviceSceneState device,Sys4NativeGraphicsWaitState manager,ISys4NativeType0QueueHost host)
    {this.records=records;this.queue=queue;this.device=device;this.manager=manager;this.host=host;physicalBegin=host.PhysicalBeginScene;physicalEnd=host.PhysicalEndScene;}

    internal Sys4NativeType0QueueWorker(Sys4RenderState resources,Sys4NativeRecordRegistry registry,Sys4NativeSurfaceTransitionQueue queue,
        Sys4NativeDeviceSceneState device,Sys4NativeGraphicsWaitState manager,ISys4NativeType0QueueHost host):this(resources,queue,device,manager,host)
    {
        if(!registry.IsOwnedBy(manager)||!queue.IsOwnedBy(manager)||!ReferenceEquals((host as ISys4NativeRawRecordOwner)?.NativeRecordRegistry,registry))
            throw new ArgumentException("Canonical queue requires matching raw registry/queue/manager host.");
        rawRecords=registry;
    }
    private void TraverseRawSide(int first,int count,int other,int otherCount,bool view)
    {
        var registry=rawRecords!;var revision=registry.StructuralRevision;var length=registry.Count;
        if(host.ShaderLevelB614<2)
            for(int n=0;n<length;n++)
            {
                var id=registry.IdAt(n);if(id>=first)break;
                var record=registry.RequireExisting(id);
                if((id<other||id>=unchecked(other+otherCount))&&(record.Word(0)&0x10001)==1)
                    host.UpdateRecordAndDraw(id,view);
                if(registry.StructuralRevision!=revision)throw new InvalidOperationException("Raw queue registry changed during underlay draw.");
            }
        var end=unchecked(first+count);
        for(int n=0;n<length;n++)
        {
            var id=registry.IdAt(n);if(id<first||id>=end)continue;
            host.UpdateRecordAndDraw(id,view);
            if(registry.StructuralRevision!=revision)throw new InvalidOperationException("Raw queue registry changed during range draw.");
            registry.RequireExisting(id).SetQueueSuppression();
        }
    }

    // One command. Caller retains signed queue traversal and restores the
    // queue-entry selected target once, after all commands have executed.
    // False: the native routine returned at once (489BB8), without that restore.
    internal bool ExecuteCommand(int key,uint capturedClock)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Queued worker requires active manager and captured clock.");
        if(preparedRecords!=null&&preparedRegistryRevision!=records.NativeRegistryRevision)
            throw new InvalidOperationException("Prepared record registry changed before queue visit.");
        var command=queue.Visit(key,capturedClock);
        if(command.Type3!=null){ExecuteType3(command.Type3,capturedClock);return true;}
        Sys4NativeQueueType2.Place place=default;
        if(command.Type2!=null)
        {
            // 4872F4: the record is looked up and copied before any target is selected.
            if(rawRecords==null||!(host is ISys4NativeType2QueueHost))throw new NotSupportedException("Native type2 wipe requires the canonical record registry and its prepared host.");
            if(!rawRecords.TryGetExisting(command.Type2.Record3C,out var record)){queue.Abandon24F(key);return false;}
            place=Sys4NativeQueueType2.ReadPlace(record.Word);
        }
        var view=host.ViewFirst428<=command.FirstA14&&command.FirstA14<unchecked(host.ViewFirst428+host.ViewCount42C);
        for(var side=0;side<2;side++)
        {
            var first=side==0?command.FirstA14:command.FirstB18;
            var count=side==0?command.CountA1C:command.CountB20;
            var other=side==0?command.FirstB18:command.FirstA14;
            var otherCount=side==0?command.CountB20:command.CountA1C;
            host.SelectTarget(36+side);host.ClearSelectedTarget();
            if(!device.Begin(physicalBegin))continue;
            if(rawRecords!=null)TraverseRawSide(first,count,other,otherCount,view);
            else
            {
            if(host.ShaderLevelB614<2)
                foreach(var record in OrderedRecords)
                {
                    if(record.LayerId>=first)break;
                    if((record.LayerId<other||record.LayerId>=unchecked(other+otherCount))&&(record.NativeFlags&0x10001)==1)
                        host.UpdateRecordAndDraw(record.LayerId,view);
                }
            var end=unchecked(first+count);
            // Native lookup calls draw for every existing range record, even
            // inactive/suppressed records; the draw helper owns those gates.
            foreach(var record in OrderedRecords)
                if(first<=record.LayerId&&record.LayerId<end)
                {host.UpdateRecordAndDraw(record.LayerId,view);records.SetNativeQueueSuppression(record.LayerId);}
            }
            device.End(physicalEnd);
        }
        host.SelectTarget(command.Surface10);host.ClearSelectedTarget();
        if(!device.Begin(physicalBegin))return true;
        var pending=queue.SamplePendingAfterTargetBegin(key,capturedClock,manager.ForceB578);
        manager.ReportQueuedPending(pending);
        if(command.Type2!=null)
        {
            host.SaveAndResetOuterMatrix();
            ((ISys4NativeType2QueueHost)host).CompositeType2(command,place,capturedClock);
            host.RestoreOuterMatrix();
        }
        else if(!host.HasAlphaShaderB55C||host.ShaderLevelB614<1)
        {
            host.SaveAndResetOuterMatrix();
            host.CompositeFallback(command,capturedClock,pending);
            host.RestoreOuterMatrix();
        }
        else host.CompositeShader(command,capturedClock,pending);
        device.End(physicalEnd);return true;
    }
    private void ExecuteType3(Sys4NativeQueueType3.Command command,uint clock)
    {
        if(rawRecords==null||!(host is ISys4NativeType3QueueHost blur)||!blur.CanRenderType3)
            throw new NotSupportedException("Canonical type3 requires prepared shader203 and captured PC24 first-run profile; CPU fallback unsupported.");
        if(command.Start4==0)command.Start4=unchecked((int)clock);
        var view=host.ViewFirst428<=command.RangeStart14&&command.RangeStart14<unchecked(host.ViewFirst428+host.ViewCount42C);
        host.SelectTarget(36);host.ClearSelectedTarget();
        if(device.Begin(physicalBegin))
        {
            TraverseRawSide(command.RangeStart14,command.Count1C,command.RangeStart14,command.Count1C,view);
            device.End(physicalEnd);
        }
        host.SelectTarget(command.Target10);host.ClearSelectedTarget();
        if(!device.Begin(physicalBegin))return;
        var sample=Sys4NativeQueueType3.TickSingle24(command,clock,manager.ForceB578==1);
        manager.ReportQueuedPending(!sample.Complete);blur.CompositeType3(command,sample);
        device.End(physicalEnd);
    }
    internal void FinishQueue(int selectedAtEntry)
    {
        if(queue.Count==0)return; // Native420==0 bypasses restore/dirty tail.
        if(host.SelectedTarget!=selectedAtEntry)host.SelectTarget(selectedAtEntry);
        manager.FinishQueuedWork();
    }
    // Prepared type0-only tree; other command variants need their own recovered
    // state/ownership contract before joining this worker.
    internal bool ExecutePreparedCommands(uint capturedClock,Sys4NativeQueueInitialization initialization,Func<int,bool> createResource)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Queued traversal requires active manager and captured clock.");
        if(queue.Count==0)return true;
        var keys=queue.PreparedKeys;
        var selected=host.SelectedTarget;
        if(!initialization.Prepare(queue.Count,host.ShaderLevelB614,createResource))return false;
        foreach(var key in keys)
        {
            if(keys!=queue.PreparedKeys)throw new InvalidOperationException("Prepared queue tree changed during traversal.");
            if(!ExecuteCommand(key,capturedClock))return true;
        }
        if(keys!=queue.PreparedKeys)throw new InvalidOperationException("Prepared queue tree changed during traversal.");
        FinishQueue(selected);
        return true;
    }
}
}
