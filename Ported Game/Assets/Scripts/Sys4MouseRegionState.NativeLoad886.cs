#nullable enable
using System;
using System.Linq;
namespace Kamidori.Scripting
{
public sealed partial class Sys4MouseRegionState
{
    //Canonical caller values only. Native40FAA0 ->403EA0 clears the live
    //table/hover/timeout,not engineC6D0/C6D4 or receiver74A4.
    internal sealed class NativeLoadCaller886
    {
        internal readonly bool Initialized,Latch,Deferred,Enable;
        internal readonly int Control;
        internal readonly string Owner;
        private readonly Sys4MouseRegion[] regions;
        private readonly int active,remembered,timeout;
        private readonly bool enter,pending;
        internal NativeLoadCaller886(Sys4MouseRegionState s)
        {
            Initialized=s.TrackingInitialized;Latch=s.LifecycleLatch;Deferred=s.DeferredReset;Enable=s.ControlEnableRequested;
            Control=s.ControlValue;Owner=s.OwnerScriptName;regions=s._regions.ToArray();active=s.ActiveRegionIndex;
            remembered=s._nativeRememberedRegion;timeout=s.TrackingTimeoutMilliseconds;enter=s._nativeEnterPending;pending=s.TrackingPending;
        }
        internal bool Matches(Sys4MouseRegionState s)=>Initialized==s.TrackingInitialized&&Latch==s.LifecycleLatch&&Deferred==s.DeferredReset&&
            Enable==s.ControlEnableRequested&&Control==s.ControlValue&&Owner==s.OwnerScriptName&&regions.SequenceEqual(s._regions)&&
            active==s.ActiveRegionIndex&&remembered==s._nativeRememberedRegion&&timeout==s.TrackingTimeoutMilliseconds&&enter==s._nativeEnterPending&&pending==s.TrackingPending;
    }
    internal int NativeLoadResetCount886{get;private set;}
    internal NativeLoadCaller886 CaptureNativeLoadCaller886()=>new(this);
    internal void ApplyNativeLoadReset886(NativeLoadCaller886 caller)
    {
        if(caller==null||NativeLoadResetCount886!=0||_regions.Count!=0||RegistrationCount!=0||TrackingBeginCount!=0)
            throw new InvalidOperationException("Load mouse reset requires a fresh private canonical owner and observed caller.");
        //Preserve the existing canonical representations of fields not written
        //by403EA0. 0x90later explicitly resets74A4;0x94overwritesC6D4.
        TrackingInitialized=caller.Initialized;LifecycleLatch=caller.Latch;DeferredReset=caller.Deferred;
        ControlValue=caller.Control;ControlEnableRequested=caller.Enable;OwnerScriptName=caller.Owner;
        _regions.Clear();ActiveRegionIndex=-1;_nativeRememberedRegion=-1;_nativeEnterPending=false;
        TrackingTimeoutMilliseconds=0;TrackingPending=false;NativeLoadResetCount886++;
        //The old paired0x93latch/deferred-reset branch does not run here.
    }
}
internal readonly struct Sys4NativeRestorePointer886
{
    internal readonly bool Available;internal readonly int X,Y;
    internal Sys4NativeRestorePointer886(Sys4InputState input){Available=input.IsAvailable;X=input.CursorX;Y=input.CursorY;}
    internal bool Matches(Sys4InputState input)=>Available==input.IsAvailable&&X==input.CursorX&&Y==input.CursorY;
}
public sealed partial class Sys4InputState
{
    //Observed logical pointer only:no click/held/wheel stream or OS operation.
    internal void AdoptObservedPointer886(Sys4NativeRestorePointer886 pointer)
    {IsAvailable=pointer.Available;CursorX=pointer.X;CursorY=pointer.Y;}
}
}
