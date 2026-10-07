#nullable enable
using System;

namespace Kamidori.Scripting
{
// Recovered00476EF0/00476F30. Physical callbacks must belong to the device
// owner (and be recorded by the eventual session policy). No default host
// initialization or production graphics-manager activation is implied.
internal sealed class Sys4NativeDeviceSceneState
{
    internal int Active458 { get; private set; }
    internal int Nesting45C { get; private set; }
    internal int Ended460 { get; private set; }

    internal Sys4NativeDeviceSceneState(int active458,int nesting45C,int ended460)
    {Active458=active458;Nesting45C=nesting45C;Ended460=ended460;}

    internal bool Begin(Func<int> physicalBegin)
    {
        if(Active458!=0)
        {
            Nesting45C=unchecked(Nesting45C+1);
            return true;
        }
        var hresult=physicalBegin();
        Active458=hresult>=0?1:0;
        return Active458!=0;
    }

    internal bool End(Func<int> physicalEnd)
    {
        if(Nesting45C>0)
        {
            Nesting45C--;
            return true;
        }
        if(Active458==0)return false;
        Active458=0;
        // Native ignores physical EndScene HRESULT, then sets ended460=1.
        // Do not infer that output was presented or consume pending work here.
        physicalEnd();
        Ended460=1;
        return true;
    }
}
}
