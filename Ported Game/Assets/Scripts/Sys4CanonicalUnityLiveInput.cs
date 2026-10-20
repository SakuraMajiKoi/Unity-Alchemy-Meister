#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Runtime
{
// Explicitly supplied process-owned game window only. Keyboard/mouse message
// edges use the existing native binding owner, not legacy Unity action masks.
// Caller lends this owner to bootstrap and retires it after the native graph.
internal sealed class Sys4CanonicalUnityLiveInput:IDisposable
{
    private readonly Sys4NativeWindowInput window;
    private readonly Sys4CanonicalPointerBuffer pointer=new();
    private bool disposed;
    internal ISys4NativeDeviceInputHost DeviceInput {get{RequireLive();return window;}}
    internal Sys4CanonicalUnityLiveInput(IntPtr ownedWindow,Sys4NativeDeviceInput device)
    {window=Sys4NativeWindowInput.CreateNative(ownedWindow,device??throw new ArgumentNullException(nameof(device)));}
    private void RequireLive(){if(disposed)throw new ObjectDisposedException(nameof(Sys4CanonicalUnityLiveInput));}
    internal void Sample()
    {
        RequireLive();
        if(!Application.isFocused)
        {
            pointer.Observe(new Sys4InputSnapshot(false,false,false,false,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate));return;
        }
        var sample=UnitySys4InputAdapter.Capture(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,false);
        pointer.Observe(new Sys4InputSnapshot(sample.IsAvailable,sample.PhysicalLeftButtonDown,sample.PhysicalRightButtonDown,
            sample.SwapMouseButtons,sample.CursorX,sample.CursorY,wheelDelta:sample.WheelDelta));
    }
    internal Sys4InputSnapshot Capture(){RequireLive();return pointer.Capture();}
    public void Dispose(){if(disposed)return;window.Dispose();disposed=true;}
}
}
#endif
