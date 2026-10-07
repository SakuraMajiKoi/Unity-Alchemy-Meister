#nullable enable
using System;
using System.Runtime.InteropServices;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
public interface ILegacyJoystickApi
{
    uint GetDeviceSlotCount();
    uint GetCapabilities(uint deviceId, ref LegacyJoystickCapabilities capabilities, uint capabilitiesSize);
    uint GetPosition(uint deviceId, ref LegacyJoystickPosition position);
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
public struct LegacyJoystickCapabilities
{
    public ushort ManufacturerId;
    public ushort ProductId;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string ProductName;
    public uint XMin, XMax, YMin, YMax, ZMin, ZMax;
    public uint ButtonCount, PeriodMin, PeriodMax;
    public uint RMin, RMax, UMin, UMax, VMin, VMax;
    public uint Capabilities, MaxAxes, AxisCount, MaxButtons;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string RegistryKey;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string OemVxd;
}

[StructLayout(LayoutKind.Sequential)]
public struct LegacyJoystickPosition
{
    public uint Size, Flags, X, Y, Z, R, U, V, Buttons, ButtonNumber, Pov, Reserved1, Reserved2;
}

public readonly struct LegacyGamepadSample
{
    public uint HeldActionMask { get; }
    public uint TriggeredActionMask { get; }
    public LegacyGamepadSample(uint heldActionMask, uint triggeredActionMask)
    {
        HeldActionMask = heldActionMask;
        TriggeredActionMask = triggeredActionMask;
    }
}

// AGE 4.33 uses WinMM, device ID zero, and a startup-only probe. Do not replace
// this with Unity joystick names, XInput, or hot-plug discovery.
public sealed class LegacyGamepadDevice
{
    private const uint InitialFlags = 0x8ff;
    private const uint PollFlags = 0xff;
    private const uint PollIntervalMilliseconds = 0x14;
    private const int NativeActionCount = 7;
    private readonly ILegacyJoystickApi _api;
    private readonly uint _leftThreshold, _rightThreshold, _upThreshold, _downThreshold;
    private LegacyJoystickPosition _position;
    private uint _lastPollTime, _previousActionMask;

    public bool IsRecognized { get; }
    public int NativeButtonCount { get; }
    public uint ReportedDeviceSlots { get; }
    public uint LastRawButtonMask => _position.Buttons;
    public LegacyGamepadSample LastSample { get; private set; }

    public LegacyGamepadDevice(ILegacyJoystickApi api)
    {
        _api = api ?? throw new ArgumentNullException(nameof(api));
        ReportedDeviceSlots = api.GetDeviceSlotCount();
        if (ReportedDeviceSlots < 1) return;
        var capabilities = new LegacyJoystickCapabilities();
        if (api.GetCapabilities(0, ref capabilities,
                unchecked((uint)Marshal.SizeOf<LegacyJoystickCapabilities>())) != 0) return;
        var initial = new LegacyJoystickPosition
        {
            Size = unchecked((uint)Marshal.SizeOf<LegacyJoystickPosition>()), Flags = InitialFlags
        };
        if (api.GetPosition(0, ref initial) != 0) return;
        IsRecognized = true;
        NativeButtonCount = unchecked((int)capabilities.ButtonCount);
        _leftThreshold = AverageSigned(capabilities.XMin, initial.X);
        _rightThreshold = AverageSigned(capabilities.XMax, initial.X);
        _upThreshold = AverageSigned(capabilities.YMin, initial.Y);
        _downThreshold = AverageSigned(capabilities.YMax, initial.Y);
        _position.Size = unchecked((uint)Marshal.SizeOf<LegacyJoystickPosition>());
        _position.Flags = PollFlags;
    }

    public static LegacyGamepadDevice CreateNative() => new(new WinMmJoystickApi());

    public LegacyGamepadSample Poll(Sys4InputState bindings, uint timeMilliseconds)
    {
        if (bindings == null) throw new ArgumentNullException(nameof(bindings));
        if (!IsRecognized)
        {
            LastSample = default;
            return LastSample;
        }
        if (unchecked(timeMilliseconds - _lastPollTime) > PollIntervalMilliseconds)
        {
            _api.GetPosition(0, ref _position); // AGE ignores later polling errors.
            _lastPollTime = timeMilliseconds;
        }
        var held = DirectionMask(_position.X, _position.Y);
        for (var action = 0; action < NativeActionCount; action++)
        {
            if (!bindings.TryGetNativeBinding(action, out var button) || unchecked((uint)button) >= 32u) continue;
            if ((_position.Buttons & (1u << button)) != 0) held |= 1u << (action + 4);
        }
        var triggered = held & ~_previousActionMask;
        _previousActionMask = held;
        LastSample = new LegacyGamepadSample(held, triggered);
        return LastSample;
    }

    private uint DirectionMask(uint x, uint y)
    {
        var mask = 0u;
        if (x < _leftThreshold) mask |= 1u << 3;
        else if (x > _rightThreshold) mask |= 1u << 1;
        if (y < _upThreshold) mask |= 1u << 0;
        else if (y > _downThreshold) mask |= 1u << 2;
        return mask;
    }

    private static uint AverageSigned(uint left, uint right) =>
        unchecked((uint)(unchecked((int)left + (int)right) / 2));

    private sealed class WinMmJoystickApi : ILegacyJoystickApi
    {
        public uint GetDeviceSlotCount() => joyGetNumDevs();
        public uint GetCapabilities(uint id, ref LegacyJoystickCapabilities caps, uint size) =>
            joyGetDevCapsA(id, ref caps, size);
        public uint GetPosition(uint id, ref LegacyJoystickPosition position) => joyGetPosEx(id, ref position);
        [DllImport("winmm.dll")] private static extern uint joyGetNumDevs();
        [DllImport("winmm.dll", CharSet = CharSet.Ansi)] private static extern uint joyGetDevCapsA(
            uint id, ref LegacyJoystickCapabilities caps, uint size);
        [DllImport("winmm.dll")] private static extern uint joyGetPosEx(
            uint id, ref LegacyJoystickPosition position);
    }
}
}
