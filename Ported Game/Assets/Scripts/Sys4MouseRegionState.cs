#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct Sys4MouseRegion
{
    public int X { get; }
    public int Y { get; }
    public int Right { get; }
    public int Bottom { get; }
    public int PrimaryTargetWordOffset { get; }
    public int SecondaryTargetWordOffset { get; }
    public int TertiaryTargetWordOffset { get; }
    public int MatchValue { get; }

    public Sys4MouseRegion(int x, int y, int right, int bottom, int primaryTargetWordOffset,
        int secondaryTargetWordOffset, int tertiaryTargetWordOffset, int matchValue = -1)
    {
        X = x;
        Y = y;
        Right = right;
        Bottom = bottom;
        PrimaryTargetWordOffset = primaryTargetWordOffset;
        SecondaryTargetWordOffset = secondaryTargetWordOffset;
        TertiaryTargetWordOffset = tertiaryTargetWordOffset;
        MatchValue = matchValue;
    }

    public Sys4MouseRegion WithMatchValue(int value) =>
        new(X, Y, Right, Bottom, PrimaryTargetWordOffset, SecondaryTargetWordOffset,
            TertiaryTargetWordOffset, value);
}

public sealed partial class Sys4MouseRegionState
{
    public const int Capacity = 100;
    private readonly List<Sys4MouseRegion> _regions = new(Capacity);
    private int _nativeRememberedRegion = -1; // EFC after00403EA0 reset.
    private bool _nativeEnterPending; //74A8; separate from live hit74B0.
    internal int NativeRememberedRegion => _nativeRememberedRegion;
    internal bool NativeEnterPending => _nativeEnterPending;

    public IReadOnlyList<Sys4MouseRegion> Regions => _regions;
    public int RegistrationCount { get; private set; }
    public int UpdateCount { get; private set; }
    public int UpdateMissCount { get; private set; }
    public int ResetCount { get; private set; }
    public int TrackingBeginCount { get; private set; }
    public int HitTestCount { get; private set; }
    public string OwnerScriptName { get; private set; } = "";
    public int Count => _regions.Count;
    public int ActiveRegionIndex { get; private set; } = -1;
    public int TrackingTimeoutMilliseconds { get; private set; }
    public bool TrackingInitialized { get; private set; }
    public bool TrackingPending { get; private set; }
    public bool LifecycleLatch { get; private set; }
    public bool DeferredReset { get; private set; }
    public int ControlValue { get; private set; }
    public int ControlReadCount { get; private set; }
    public bool ControlEnableRequested { get; private set; }
    public int ControlDisableCount { get; private set; }

    public bool TryRegister(Sys4MouseRegion region, string ownerScriptName, out string? error)
    {
        error = null;
        if (_regions.Count >= Capacity)
        {
            error = $"mouse-region capacity {Capacity} exceeded";
            return false;
        }

        _regions.Add(region);
        OwnerScriptName = ownerScriptName;
        ActiveRegionIndex = -1;
        _nativeEnterPending = false; //0041DD90 resets live hit/phase, not EFC.
        TrackingInitialized = false;
        RegistrationCount++;
        return true;
    }

    public void UpdateFirstExactRectangle(int x, int y, int right, int bottom, int value)
    {
        for (var index = 0; index < _regions.Count; index++)
        {
            var region = _regions[index];
            if (region.X != x || region.Y != y || region.Right != right || region.Bottom != bottom)
                continue;
            _regions[index] = region.WithMatchValue(value);
            UpdateCount++;
            return;
        }
        UpdateMissCount++;
    }

    public void BeginTracking(int timeoutMilliseconds, int cursorX, int cursorY)
    {
        LifecycleLatch = true;
        TrackingTimeoutMilliseconds = timeoutMilliseconds;
        TrackingPending = true;
        TrackingBeginCount++;
        if (TrackingInitialized)
            return;
        TrackingInitialized = true;
        HitTest(cursorX, cursorY);
    }

    public void Reset()
    {
        _regions.Clear();
        ActiveRegionIndex = -1;
        _nativeRememberedRegion = -1;
        _nativeEnterPending = false;
        TrackingPending = false;
        ResetCount++;
        if (LifecycleLatch)
            LifecycleLatch = false;
        else
            DeferredReset = true;
    }

    public void ResetForScriptHandoff()
    {
        Reset();
        OwnerScriptName = "";
    }

    public void SetControl(int value)
    {
        ControlValue = value;
        if (value != 0)
        {
            ControlEnableRequested = true;
            return;
        }
        ControlDisableCount++;
    }

    public int ReadControl()
    {
        ControlReadCount++;
        return ControlValue;
    }

    private void HitTest(int cursorX, int cursorY)
    {
        HitTestCount++;
        ActiveRegionIndex = -1;
        for (var index = 0; index < _regions.Count; index++)
        {
            var region = _regions[index];
            if (region.X > cursorX || cursorX > region.Right ||
                region.Y > cursorY || cursorY > region.Bottom)
                continue;
            ActiveRegionIndex = index;
            return;
        }
    }

    // Caller supplies already transformed logical coordinates. Physical cursor
    // queries and00403520 mapping remain the recorded input owner's job.
    internal void UpdateNativeLogicalHover(int x, int y) => HitTest(x,y);
    internal int PollNativeHoverTarget()
    {
        //00403E20: finish the previously selected enter even if the live hit
        // changed again. Leaving old region runs before entering remembered new.
        if(_nativeEnterPending)
        {
            _nativeEnterPending=false;
            return _nativeRememberedRegion==-1?-1:_regions[_nativeRememberedRegion].PrimaryTargetWordOffset;
        }
        if(ActiveRegionIndex==_nativeRememberedRegion)return -1;
        var old=_nativeRememberedRegion;_nativeRememberedRegion=ActiveRegionIndex;
        if(old!=-1)
        {
            _nativeEnterPending=true;
            return _regions[old].SecondaryTargetWordOffset;
        }
        return _nativeRememberedRegion==-1?-1:_regions[_nativeRememberedRegion].PrimaryTargetWordOffset;
    }
    internal int ReadNativeClickTarget() => ActiveRegionIndex>=0&&ActiveRegionIndex<_regions.Count
        ?_regions[ActiveRegionIndex].TertiaryTargetWordOffset:-1; //00404CC0, table72C.
    internal int SelectNativeKeyTarget(uint mask)
    {
        foreach(var region in _regions)
            if(region.MatchValue>=0&&(mask&(1u<<region.MatchValue))!=0)
                return region.TertiaryTargetWordOffset; //00403D20; x86 SHL wraps count.
        return -1;
    }
    internal void ClearNativeHoverSelection()
    {ActiveRegionIndex=-1;_nativeEnterPending=false;} //00411310; EFC retained.
}

}
