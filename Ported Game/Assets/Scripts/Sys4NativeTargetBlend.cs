#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Transparent A8R8G8B8 target math, distinct from accepted opaque-screen math.
// Native004A7314: separate-alpha disabled, SRCALPHA/INVSRCALPHA.
// Native0047DAC0 mode1: SRCALPHA/ONE. Owned D3D9 byte samples verify nearest
// UNORM rounding, including alpha as a blended channel (not forced255).
internal static class Sys4NativeTargetBlend
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static uint Blend(uint destination,uint source,int mode)
    {
        if(mode is not (0 or 1))
            throw new InvalidOperationException("Native transparent target blend selector remains unrecovered.");
        var alpha=(int)(source>>24);
        var inverse=mode==1?255:255-alpha;
        uint result=0;
        for(var shift=0;shift<=24;shift+=8)
        {
            var value=(((int)(source>>shift)&255)*alpha+
                ((int)(destination>>shift)&255)*inverse+127)/255;
            result|=(uint)Math.Min(value,255)<<shift;
        }
        return result;
    }
}
}
