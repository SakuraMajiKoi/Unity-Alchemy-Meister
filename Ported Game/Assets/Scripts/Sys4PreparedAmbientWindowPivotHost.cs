#nullable enable
using System;
namespace Kamidori.Scripting
{
//A400 differs from79170: offset acquisition precedes selected-target read.
//Required snapshot belongs to same captured draw pass; no OS fallback.
internal sealed class Sys4PreparedAmbientWindowPivotHost
{
    private readonly Sys4NativeRecordMatrices record;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<int> outerComposite,selectedTarget;
    private readonly Func<Sys4NativeWindowGeometry> geometry;
    internal Sys4PreparedAmbientWindowPivotHost(Sys4NativeRecordMatrices record,Sys4NativeGraphicsWaitState manager,
        Func<int> outerComposite,Func<int> selectedTarget,Func<Sys4NativeWindowGeometry> geometry)
    {
        if(record==null||!record.IsOwnedBy(manager))throw new ArgumentException("Ambient pivot requires matching record/manager.");
        this.record=record;this.manager=manager;
        this.outerComposite=outerComposite??throw new ArgumentNullException(nameof(outerComposite));
        this.selectedTarget=selectedTarget??throw new ArgumentNullException(nameof(selectedTarget));
        this.geometry=geometry??throw new ArgumentNullException(nameof(geometry));
    }
    internal bool IsOwnedBy(Sys4NativeRecordMatrices state,Sys4NativeGraphicsWaitState owner)
        =>ReferenceEquals(record,state)&&ReferenceEquals(manager,owner);
    private static float Read(uint value)=>BitConverter.Int32BitsToSingle(unchecked((int)value));
    internal Sys4NativeAdjustedPivot AdjustRecord()
    {
        if(!manager.ManagerPassActive)throw new InvalidOperationException("Ambient pivot requires active graphics manager.");
        var x=Read(record.Word(0x18));var y=Read(record.Word(0x1c));var z=Read(record.Word(0x20));
        var outer=outerComposite();if(outer!=0)return new Sys4NativeAdjustedPivot(x,y,z);
        var snapshot=geometry();var selected=selectedTarget();
        return Sys4NativeWindowPivot.AdjustAmbient(x,y,z,unchecked((int)record.Word(4)),outer,selected,snapshot);
    }
}
}
