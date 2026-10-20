#nullable enable
using System;
namespace Kamidori.Scripting
{
// Existing startup-only capability moved from Editor composition. It must be
// replaced by CanonicalDeviceStack before any target/draw/present operation.
// These setup values are not a native production range/presentation contract.
internal sealed class Sys4CanonicalSetupRange:ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
{
    private readonly Sys4PreparedConfiguredViewHost view;private readonly Sys4NativeGraphicsWaitState manager;
    public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
    public Sys4NativeRecordRegistry NativeRecordRegistry {get;}
    internal Sys4CanonicalSetupRange(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry records)
    {this.view=view;this.manager=manager;ConfiguredViewState=state;NativeRecordRegistry=records;}
    internal static ISys4NativeRangeRenderHost Create(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry records)
        =>new Sys4CanonicalSetupRange(view,manager,state,records);
    public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
    public int PhysicalBeginScene()=>0;public int PhysicalEndScene()=>0;
    public void SelectTarget(int id)=>throw new InvalidOperationException("Unexpected setup target");
    public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
    public void UpdateConfiguredView()=>view.Update(manager.ClockB56C);
    public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState state){}
    public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState state)=>throw new InvalidOperationException("Unexpected setup draw");
    public void DrawOverlay()=>throw new InvalidOperationException("Unexpected setup overlay");
    public void PublishTarget38()=>throw new InvalidOperationException("Unexpected setup publication");
    public void PresentBackbuffer()=>throw new InvalidOperationException("Unexpected setup Present");
    public void ClearQueuedWork(){}
}
}
