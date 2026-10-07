#nullable enable
using System;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
//477C20 publishes these words after native window initialization. HWND is
//supplied exclusively by the owned physical host, never copied from a save.
[StructLayout(LayoutKind.Sequential,Pack=4)]
internal readonly struct Sys4NativeDeviceParameters
{
    internal readonly uint Width,Height,Format,Count,Multisample,Quality,SwapEffect,Windowed,AutoDepth,DepthFormat,Flags,Refresh,Interval;
    internal Sys4NativeDeviceParameters(Sys4NativeWindowState state,Sys4NativeWindowSize adapter,uint adapterFormat,int requestedInterval)
    {
        if(state==null)throw new ArgumentNullException(nameof(state));
        if(adapter.Width<=0||adapter.Height<=0)throw new ArgumentOutOfRangeException(nameof(adapter));
        var screen=state.Word(8);if(screen>1)throw new ArgumentException("Native initialized screen flag required.");
        Windowed=state.Word(4)!=0?1u:screen;
        Width=screen!=0?state.Word(0):state.Word(4)==0||state.Word(9)!=1?state.Word(2):checked((uint)adapter.Width);
        Height=screen!=0?state.Word(1):state.Word(4)==0||state.Word(9)!=1?state.Word(3):checked((uint)adapter.Height);
        if(Width==0||Height==0)throw new ArgumentException("Native positive backbuffer geometry required.");
        Format=adapterFormat;Count=1;Multisample=Quality=0;SwapEffect=Windowed!=0?3u:1u;
        AutoDepth=1;DepthFormat=80;Flags=1;Refresh=0;
        //477C20 only writes448 for0..4. Unknown values require retained448.
        Interval=requestedInterval switch {0=>0x80000000u,1=>1u,2=>2u,3=>4u,4=>8u,_=>throw new NotSupportedException("Native unknown interval requires retained448.")};
    }
}
}
