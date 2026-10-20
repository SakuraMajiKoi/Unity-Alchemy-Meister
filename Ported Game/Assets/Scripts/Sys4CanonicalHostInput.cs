#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Native keyboard/mouse/controller actions come from the bound device host and
// its journal at the actual native polls. The host snapshot supplies pointer
// position, raw button state and wheel only; legacy action masks must not create
// a second callback/confirmation stream or bypass authored virtual-key bindings.
internal sealed class Sys4CanonicalHostInput
{
    private readonly Sys4Vm vm;
    internal Sys4CanonicalHostInput(Sys4Vm vm)=>this.vm=vm??throw new ArgumentNullException(nameof(vm));
    internal void ApplySnapshot(Sys4InputSnapshot input)
    {
        vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(input.IsAvailable,
            input.PhysicalLeftButtonDown,input.PhysicalRightButtonDown,input.SwapMouseButtons,
            input.CursorX,input.CursorY,wheelDelta:input.WheelDelta));
    }
}
}
