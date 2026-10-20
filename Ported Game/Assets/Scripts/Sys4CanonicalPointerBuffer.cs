#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Window-local presentation coordinates and wheel impulses. Native keyboard
// bindings/queued mouse messages stay with the borrowed native device owner.
internal sealed class Sys4CanonicalPointerBuffer
{
    private Sys4InputSnapshot latest=new(false,false,false,false,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate);
    private int wheel;
    internal void Observe(Sys4InputSnapshot pointer)
    {
        if(pointer.HeldActionMask!=0||pointer.TriggeredActionMask!=0)
            throw new InvalidOperationException("Canonical pointer capture must not inject legacy action masks.");
        wheel=checked(wheel+pointer.WheelDelta);latest=pointer;
    }
    internal Sys4InputSnapshot Capture()
    {
        var result=new Sys4InputSnapshot(latest.IsAvailable,latest.PhysicalLeftButtonDown,latest.PhysicalRightButtonDown,
            latest.SwapMouseButtons,latest.CursorX,latest.CursorY,wheelDelta:wheel);
        wheel=0;return result;
    }
}
}
