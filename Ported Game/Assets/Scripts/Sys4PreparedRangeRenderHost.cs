#nullable enable
using System;

namespace Kamidori.Scripting
{
// Prepared owned-target range coordinator. Window/overlay/view and actual
// record updates remain explicit caller contracts, never silent defaults.
internal sealed class Sys4PreparedRangeRenderHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner,ISys4NativeTargetClearHost
{
    private readonly Sys4PreparedType0QueueHost targets;
    private readonly Sys4NativeType0QueueWorker worker;
    private readonly Sys4NativeSurfaceTransitionQueue queue;
    private readonly Sys4NativeQueueInitialization initialization;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<int,bool> commit;
    private readonly Action updateView,overlay,publish38,present;
    private readonly Action<int,uint,Sys4NativeGraphicsWaitState> draw;
    public int SelectedTargetB548=>targets.SelectedTarget;
    public int OuterCompositeB61C {get;}
    public int DeviceMode48C {get;}
    public int OverlayB634 {get;}
    public Sys4NativeConfiguredViewState? ConfiguredViewState {get;}
    public Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
    internal Sys4PreparedRangeRenderHost(Sys4PreparedType0QueueHost targets,Sys4NativeType0QueueWorker worker,
        Sys4NativeSurfaceTransitionQueue queue,Sys4NativeQueueInitialization initialization,
        Sys4NativeGraphicsWaitState manager,int outer,int mode,int overlayFlag,
        Action? updateView,Action<int,uint,Sys4NativeGraphicsWaitState> draw,Action overlay,Action publish38,Action present,
        Sys4PreparedConfiguredViewHost? configuredView=null)
    {
        if(!worker.IsOwnedBy(queue,manager,targets))throw new ArgumentException("Prepared range/queue worker must share queue, manager and physical target host.");
        if(targets.ConfiguredViewState!=null&&(configuredView==null||
            !ReferenceEquals(targets.ConfiguredViewState,configuredView.State)))
            throw new ArgumentException("Prepared range and queue must share their live configured view.");
        this.targets=targets;this.worker=worker;this.queue=queue;this.initialization=initialization;this.manager=manager;
        commit=targets.CommitPreparedResource;OuterCompositeB61C=outer;DeviceMode48C=mode;OverlayB634=overlayFlag;
        if(configuredView!=null)
        {
            if(updateView!=null||!configuredView.IsOwnedBy(configuredView.State,manager))
                throw new ArgumentException("One prepared configured-view owner required; callback/foreign owner is ambiguous.");
            ConfiguredViewState=configuredView.State;
            this.updateView=()=>configuredView.Update(manager.ClockB56C);
        }
        else this.updateView=updateView??throw new ArgumentNullException(nameof(updateView));
        this.draw=draw??throw new ArgumentNullException(nameof(draw));
        this.overlay=overlay??throw new ArgumentNullException(nameof(overlay));
        this.publish38=publish38??throw new ArgumentNullException(nameof(publish38));
        this.present=present??throw new ArgumentNullException(nameof(present));
    }
    internal Sys4PreparedRangeRenderHost(Sys4PreparedType0QueueHost targets,Sys4NativeType0QueueWorker worker,
        Sys4NativeSurfaceTransitionQueue queue,Sys4NativeQueueInitialization initialization,
        Sys4NativeGraphicsWaitState manager,int outer,int mode,int overlayFlag,
        Sys4NativeRecordRegistry rawRegistry,Sys4PreparedRecordRasterHost rawDraw,Action overlay,Action publish38,Action present,
        Sys4PreparedConfiguredViewHost configuredView):this(targets,worker,queue,initialization,manager,outer,mode,overlayFlag,
            null,(id,clock,owner)=>rawDraw.DrawForManager(id),overlay,publish38,present,configuredView)
    {
        if(rawRegistry==null||!rawRegistry.IsOwnedBy(manager)||rawDraw==null||!rawDraw.IsOwnedBy(manager,rawRegistry.CopiedRecord))
            throw new ArgumentException("Prepared raw range requires coupled copied record/manager draw owners.");
        if(targets.NativeRecordRegistry!=null&&(!ReferenceEquals(targets.NativeRecordRegistry,rawRegistry)||!ReferenceEquals(worker.NativeRecordRegistry,rawRegistry)))throw new ArgumentException("Raw range/queue registry mismatch.");
        NativeRecordRegistry=rawRegistry;
    }
    public int PhysicalBeginScene()=>targets.PhysicalBeginScene();
    public int PhysicalEndScene()=>targets.PhysicalEndScene();
    public void SelectTarget(int id)=>targets.SelectTarget(id);
    public void ClearSelectedTargetAndDepth()=>targets.ClearSelectedTargetAndDepth();
    public void SaveAndResetOuterMatrix()=>targets.SaveAndResetOuterMatrix();
    public void RestoreOuterMatrix()=>targets.RestoreOuterMatrix();
    public void UpdateConfiguredView()=>updateView();
    public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState owner)
    {
        if(!ReferenceEquals(owner,manager))throw new InvalidOperationException("Prepared range requires captured graphics manager.");
        // Native compile failure returns from the queue worker; the surrounding
        // range pass still owns its remaining record/device/matrix tail.
        worker.ExecutePreparedCommands(clock,initialization,commit);
    }
    public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState owner)
    {
        if(!ReferenceEquals(owner,manager)||!owner.ManagerPassActive||owner.ClockB56C!=clock)
            throw new InvalidOperationException("Prepared range record requires active captured manager.");
        draw(id,clock,owner);
    }
    public void DrawOverlay()=>overlay();
    public void PublishTarget38()=>publish38();
    public void PresentBackbuffer()=>present();
    public void ClearQueuedWork()=>queue.Clear();
}
}
