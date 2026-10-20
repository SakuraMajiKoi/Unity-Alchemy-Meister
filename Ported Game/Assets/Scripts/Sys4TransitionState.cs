#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{

public sealed class Sys4TransitionRequest
{
    public uint Opcode { get; }
    public int SourceId { get; }
    public int DestinationId { get; }
    public int NativeMode { get; }
    public int RawDuration { get; }
    public int DurationTicks { get; }
    public int PixelStep { get; }
    public bool Immediate { get; }
    public int ImmediateSourceId { get; }
    public uint ImmediateColor { get; }
    public int SegmentCount { get; }
    public bool SetupSucceeded { get; }

    public Sys4TransitionRequest(uint opcode, int sourceId, int destinationId, int nativeMode,
        int rawDuration, int durationTicks, int pixelStep, bool immediate,
        int immediateSourceId, uint immediateColor, int segmentCount = 0, bool setupSucceeded = true)
    {
        Opcode = opcode;
        SourceId = sourceId;
        DestinationId = destinationId;
        NativeMode = nativeMode;
        RawDuration = rawDuration;
        DurationTicks = durationTicks;
        PixelStep = pixelStep;
        Immediate = immediate;
        ImmediateSourceId = immediateSourceId;
        ImmediateColor = immediateColor;
        SegmentCount = segmentCount;
        SetupSucceeded = setupSucceeded;
    }
}

// Engine-neutral mirror of native full-screen transition commands. Unity presentation consumes it later.
public sealed partial class Sys4TransitionState
{
    public uint NativeControlFlags { get; private set; }
    public bool EffectsSuppressed { get; set; }
    public int TransitionCount { get; private set; }
    public int AnimatedTransitionCount { get; private set; }
    public int ImmediateTransitionCount { get; private set; }
    public int Opcode21Count { get; private set; }
    public int Opcode22Count { get; private set; }
    public int Opcode24Count { get; private set; }
    public int Opcode25Count { get; private set; }
    public int Opcode28Count { get; private set; }
    public int StripedTransitionSetupFailureCount { get; private set; }
    public int Opcode21CCount { get; private set; }
    public int Opcode238Count { get; private set; }
    public int Opcode24ECount { get; private set; }
    public int Opcode243Count { get; private set; }
    public int NativeField55DFC { get; internal set; }
    public int NativeField55E04 { get; internal set; }
    public int NativeField55E08 { get; internal set; }
    public int NativeField55E0C { get; internal set; }
    public int ElapsedTicks { get; private set; }
    public int CompletedTransitionCount { get; private set; }
    public bool IsBlocking
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Current is { Immediate: false } &&
               (NativeControlFlags & (Current.Opcode == 0x28 ? 0x10u : 8u)) != 0;
    }
    public Sys4TransitionRequest? Current { get; private set; }

    public void BeginStripedImmediate(int sourceId, int stripSize, int direction)
    {
        Opcode28Count++;
        Current = new Sys4TransitionRequest(0x28, sourceId, -1, direction + 8,
            0, 0, stripSize, true, sourceId, 0);
        TransitionCount++;
        ImmediateTransitionCount++;
    }

    public bool TryBeginStripedAnimated(int sourceId, int stripSize, int direction,
        int effectiveWidth = 1280, int effectiveHeight = 720)
    {
        Opcode28Count++;
        var extent = direction switch
        {
            0 or 1 => effectiveWidth,
            2 or 3 => effectiveHeight,
            _ => 0
        };
        if (stripSize <= 0 || extent <= 0 || extent % stripSize != 0)
        {
            StripedTransitionSetupFailureCount++;
            return false;
        }

        NativeControlFlags |= 0x10;
        ElapsedTicks = 0;
        Current = new Sys4TransitionRequest(0x28, sourceId, -1, direction + 8,
            0, 0, stripSize, false, -1, 0, extent / stripSize);
        TransitionCount++;
        AnimatedTransitionCount++;
        return true;
    }

    public void SetStripedDuration(int rawDuration)
    {
        if (Current == null || Current.Opcode != 0x28 || Current.Immediate)
            return;
        var durationTicks = rawDuration == 0 ? 1 : rawDuration;
        Current = new Sys4TransitionRequest(Current.Opcode, Current.SourceId, Current.DestinationId,
            Current.NativeMode, rawDuration, durationTicks, Current.PixelStep, false,
            Current.ImmediateSourceId, Current.ImmediateColor, Current.SegmentCount);
    }

    public void Begin(uint opcode, int sourceId, int destinationId, int rawDuration)
    {
        // Native opcode 0x21 handler 0x0041AA70 records context mode 5 and uses
        // the same <=64/raw, >64/16 duration conversion and control flag 8.
        var nativeMode = opcode switch { 0x21 => 5, 0x22 => 1, 0x24 => 3, _ => 4 };
        var durationTicks = rawDuration <= 64 ? rawDuration : rawDuration / 16;
        if (durationTicks == 0)
            durationTicks = 1;
        var pixelStep = rawDuration <= 64 ? 16 : 1;
        if (!EffectsSuppressed)
            NativeControlFlags |= 8;
        ElapsedTicks = 0;

        var immediateSource = opcode == 0x25 ? destinationId : -1;
        var immediateColor = opcode == 0x24 ? 0x00ffffffu : 0u;
        Current = new Sys4TransitionRequest(opcode, sourceId, destinationId, nativeMode,
            rawDuration, durationTicks, pixelStep, EffectsSuppressed, immediateSource, immediateColor);
        TransitionCount++;
        if (EffectsSuppressed)
            ImmediateTransitionCount++;
        else
            AnimatedTransitionCount++;
        switch (opcode)
        {
            case 0x21: Opcode21Count++; break;
            case 0x22: Opcode22Count++; break;
            case 0x24: Opcode24Count++; break;
            case 0x25: Opcode25Count++; break;
        }
    }

    public void SetNative238(int value)
    {
        NativeField55E04 = 0;
        NativeField55E08 = value;
        Opcode238Count++;
    }

    public void SetNative24E(int value)
    {
        NativeField55E0C = value;
        Opcode24ECount++;
    }

    public void SignalNative21C()
    {
        NativeControlFlags |= 0x400;
        Opcode21CCount++;
    }

    public void ApplyNative243()
    {
        Opcode243Count++;
        if ((NativeField55E0C & 2) != 0)
            return;
        NativeField55DFC = 1;
        NativeField55E04 = 0;
        NativeField55E08 = 0;
    }

    public void SetNativeControlFlag(uint mask) => NativeControlFlags |= mask;
    internal void SetNativeControlFlags(uint flags) => NativeControlFlags = flags;

    public bool ClearNativeControlFlag(uint mask)
    {
        var wasSet = (NativeControlFlags & mask) != 0;
        NativeControlFlags &= ~mask;
        return wasSet;
    }

    public bool AdvanceTick()
    {
        if (!IsBlocking || Current == null)
            return false;
        ElapsedTicks++;
        if (ElapsedTicks < Math.Max(1, Current.DurationTicks))
            return true;
        NativeControlFlags &= ~(Current.Opcode == 0x28 ? 0x10u : 8u);
        CompletedTransitionCount++;
        return false;
    }
}
}
