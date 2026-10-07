#nullable enable
using System;

namespace Kamidori.Scripting
{
//79170 window reads belong to reached graphics pass. Geometry producer must
// return one retained snapshot; it must not invent or resample manager time.
internal sealed class Sys4PreparedWindowPivotHost
{
    private readonly Sys4NativeConfiguredViewState view;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<int> outerComposite,selectedTarget;
    private readonly Func<Sys4NativeWindowGeometry> geometry;
    internal Sys4PreparedWindowPivotHost(Sys4NativeConfiguredViewState view,Sys4NativeGraphicsWaitState manager,
        Func<int> outerComposite,Func<int> selectedTarget,Func<Sys4NativeWindowGeometry> geometry)
    {
        if(!view.IsOwnedBy(manager))throw new ArgumentException("Window pivot requires matching configured view and manager.");
        this.view=view;this.manager=manager;
        this.outerComposite=outerComposite??throw new ArgumentNullException(nameof(outerComposite));
        this.selectedTarget=selectedTarget??throw new ArgumentNullException(nameof(selectedTarget));
        this.geometry=geometry??throw new ArgumentNullException(nameof(geometry));
    }
    internal bool IsOwnedBy(Sys4NativeConfiguredViewState state,Sys4NativeGraphicsWaitState owner)
        =>ReferenceEquals(view,state)&&ReferenceEquals(manager,owner);
    private static float Read(uint value)=>BitConverter.Int32BitsToSingle(unchecked((int)value));
    internal Sys4NativeAdjustedPivot AdjustConfiguredView()
    {
        if(!manager.ManagerPassActive)throw new InvalidOperationException("Window pivot requires active graphics owner.");
        var x=Read(view.RecordWord(0x18));var y=Read(view.RecordWord(0x1c));var z=Read(view.RecordWord(0x20));
        // Native skips selected-target read on outer composite, and skips all
        // window reads when selected target excludes the physical backbuffer.
        var outer=outerComposite();if(outer!=0)return new Sys4NativeAdjustedPivot(x,y,z);
        var selected=selectedTarget();if(selected>=0&&selected!=38)return new Sys4NativeAdjustedPivot(x,y,z);
        var snapshot=geometry();
        return Sys4NativeWindowPivot.Adjust(x,y,z,unchecked((int)view.RecordWord(4)),outer,selected,snapshot);
    }
}
}
