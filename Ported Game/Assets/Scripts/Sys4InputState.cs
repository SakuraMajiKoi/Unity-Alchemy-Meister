#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct Sys4InputSnapshot
{
    public bool IsAvailable { get; }
    public bool PhysicalLeftButtonDown { get; }
    public bool PhysicalRightButtonDown { get; }
    public bool SwapMouseButtons { get; }
    public int CursorX { get; }
    public int CursorY { get; }
    public uint HeldActionMask { get; }
    public uint TriggeredActionMask { get; }
    public int WheelDelta { get; }

    public Sys4InputSnapshot(bool isAvailable, bool physicalLeftButtonDown, bool physicalRightButtonDown,
        bool swapMouseButtons, int cursorX, int cursorY, uint heldActionMask = 0, uint triggeredActionMask = 0,
        int wheelDelta = 0)
    {
        IsAvailable = isAvailable;
        PhysicalLeftButtonDown = physicalLeftButtonDown;
        PhysicalRightButtonDown = physicalRightButtonDown;
        SwapMouseButtons = swapMouseButtons;
        CursorX = cursorX;
        CursorY = cursorY;
        HeldActionMask = heldActionMask;
        TriggeredActionMask = triggeredActionMask;
        WheelDelta = wheelDelta;
    }

    public static Sys4InputSnapshot AvailableIdle { get; } = new(true, false, false, false, 0, 0);
}

public sealed partial class Sys4InputState
{
    private readonly Dictionary<int, int> _callbacks = new();
    private uint _dispatchMask;
    private int _nextDispatchIndex;
    private bool _mouseActivityPending;
    private bool _neutralCallbackPending;
    private uint _managerActionPendingMask;
    private readonly int[] _nativeBindings = new int[32];

    public const int UnavailableCoordinate = -100000;

    public bool IsAvailable { get; set; } = true;
    public bool PhysicalLeftButtonDown { get; set; }
    public bool PhysicalRightButtonDown { get; set; }
    public bool SwapMouseButtons { get; set; }
    public int CursorX { get; private set; }
    public int CursorY { get; private set; }
    public int ButtonQueryCount { get; private set; }
    public int PositionQueryCount { get; private set; }
    public int PositionSetCount { get; private set; }
    public int ConfiguredCursorApplyCount { get; private set; }
    // 666 0x086: active resource cursor mirror (native worker stores the loaded handle to R+0x40C and SetCursor's it); 0 = configured cursor (0x087).
    public int ActiveResourceCursor { get; private set; }
    public int ResourceCursorApplyCount { get; private set; }
    public void ApplyResourceCursor(int resource)
    {
        if (resource <= 0) throw new System.ArgumentOutOfRangeException(nameof(resource));
        ActiveResourceCursor = resource;
        ResourceCursorApplyCount++;
    }
    public uint HeldActionMask { get; set; }
    public uint TriggeredActionMask { get; set; }
    public int CallbackRegistrationCount { get; private set; }
    public int DispatchBeginCount { get; private set; }
    public int CallbackDispatchCount { get; private set; }
    public int InputFlushCount { get; private set; }
    public int MouseConfirmConsumeCount { get; private set; }
    public int PendingWheelDelta { get; private set; }
    public int WheelDeltaConsumeCount { get; private set; }
    public int ManagerCallbackDispatchCount { get; private set; }
    public bool ManagerInputDispatchEnabled { get; set; }
    public int NativeBindingWriteCount { get; private set; }
    public int NativeActionCount {get;private set;}
    public int NativeActionCountWriteCount {get;private set;}
    public bool TrySetNativeActionCount(int count)
    {
        if(unchecked((uint)count)>=32)return false; // FE0041F380 unsigned guard.
        NativeActionCount=count;NativeActionCountWriteCount++;return true;
    }
    public int PointerSurfaceId { get; private set; }
    public int PointerSurfaceWidth { get; private set; }
    public int PointerSurfaceHeight { get; private set; }
    public int PointerSurfaceConfigureCount { get; private set; }

    public void ConfigurePointerSurface(int id, int width, int height)
    {
        PointerSurfaceId = id;
        PointerSurfaceWidth = width;
        PointerSurfaceHeight = height;
        PointerSurfaceConfigureCount++;
    }

    public bool TrySetNativeBinding(int index, int value)
    {
        if (unchecked((uint)index) >= _nativeBindings.Length)
            return false;
        _nativeBindings[index] = value;
        NativeBindingWriteCount++;
        return true;
    }

    public bool TryGetNativeBinding(int index, out int value)
    {
        if (unchecked((uint)index) >= _nativeBindings.Length)
        {
            value = 0;
            return false;
        }
        value = _nativeBindings[index];
        return true;
    }

    public void ApplyHostSnapshot(Sys4InputSnapshot snapshot)
    {
        var wasActive = PhysicalLeftButtonDown || PhysicalRightButtonDown || HeldActionMask != 0;
        _mouseActivityPending |= IsAvailable != snapshot.IsAvailable ||
                                 PhysicalLeftButtonDown != snapshot.PhysicalLeftButtonDown ||
                                 PhysicalRightButtonDown != snapshot.PhysicalRightButtonDown ||
                                 CursorX != snapshot.CursorX || CursorY != snapshot.CursorY;
        IsAvailable = snapshot.IsAvailable;
        PhysicalLeftButtonDown = snapshot.PhysicalLeftButtonDown;
        PhysicalRightButtonDown = snapshot.PhysicalRightButtonDown;
        SwapMouseButtons = snapshot.SwapMouseButtons;
        CursorX = snapshot.CursorX;
        CursorY = snapshot.CursorY;
        HeldActionMask = snapshot.HeldActionMask;
        // AGE's manager-selected callback consumes a fresh input edge once. Held
        // input belongs to opcodes 0xFF/0x100; CONFIG scripts poll that path on
        // their authored timer cadence to implement hold-repeat. Reusing held input
        // here would add one navigation step per cooperative VM slice.
        if (snapshot.TriggeredActionMask != 0)
        {
            // AGE manager retains one latest selected event. A new press replaces
            // an older neutral/release target that has not yet reached opcode 0xCD.
            DiscardPendingManagerActions();
            _managerActionPendingMask = snapshot.TriggeredActionMask;
            TriggeredActionMask |= snapshot.TriggeredActionMask;
            _neutralCallbackPending = false;
        }
        PendingWheelDelta = unchecked(PendingWheelDelta + snapshot.WheelDelta);
        var isActive = PhysicalLeftButtonDown || PhysicalRightButtonDown || HeldActionMask != 0;
        if (wasActive && !isActive)
        {
            DiscardPendingManagerActions();
            _neutralCallbackPending = true;
        }
    }

    // 966: 0048DD90 WM_MOUSEWHEEL. While the manager waits (A5198 & 0x90100000) a wheel message becomes an
    // action bit and never reaches 1C34. Removes and returns what arrived after the given level of 1C34.
    internal int TakeWheelDeltaAfter966(int level)
    {
        var value = unchecked(PendingWheelDelta - level);
        PendingWheelDelta = level;
        return value;
    }

    public int ConsumeWheelDelta()
    {
        var value = PendingWheelDelta;
        PendingWheelDelta = 0;
        WheelDeltaConsumeCount++;
        return value;
    }

    public int ReadButtonMask()
    {
        ButtonQueryCount++;
        if (!IsAvailable)
            return 0;

        var mask = 0;
        if (PhysicalLeftButtonDown)
            mask |= 1 << (SwapMouseButtons ? 1 : 0);
        if (PhysicalRightButtonDown)
            mask |= 1 << (SwapMouseButtons ? 0 : 1);
        return mask;
    }

    public void ReadPosition(out int x, out int y)
    {
        PositionQueryCount++;
        if (!IsAvailable)
        {
            x = UnavailableCoordinate;
            y = UnavailableCoordinate;
            return;
        }
        x = CursorX;
        y = CursorY;
    }

    public void SetPosition(int x, int y)
    {
        PositionSetCount++;
        CursorX = x;
        CursorY = y;
    }

    public void ApplyConfiguredCursor()
    {
        // Native opcode 0x87 calls helper 0048D110 on cursor owner R=VM+0xA4748:
        // SetCursor(R+0x408), reload R+0x408, mirror it to R+0x40C (VM+0xA4B50/
        // A4B54; codex-response-3031e227 corrects the earlier "engine+0x408").
        // Unity owns OS cursor presentation; retain exact VM request identity for
        // its presenter without invoking global desktop APIs.
        ConfiguredCursorApplyCount++;
        ActiveResourceCursor = 0;
    }

    public bool RegisterCallback(int actionIndex, int targetWordOffset)
    {
        if (unchecked((uint)actionIndex) >= 32)
            return false;
        _callbacks[actionIndex] = targetWordOffset;
        // AGE action 10 is the neutral/release callback. Menus initialize their
        // debounce guard to locked, register this callback, then expect the manager
        // to deliver it immediately when no physical input remains held.
        if (actionIndex == 10 && targetWordOffset != -1 &&
            !PhysicalLeftButtonDown && !PhysicalRightButtonDown && HeldActionMask == 0)
            _neutralCallbackPending = true;
        CallbackRegistrationCount++;
        return true;
    }

    public bool TryGetCallback(int actionIndex, out int targetWordOffset) =>
        _callbacks.TryGetValue(actionIndex, out targetWordOffset);

    public void BeginDispatch()
    {
        _dispatchMask = HeldActionMask;
        _nextDispatchIndex = 0;
        DispatchBeginCount++;
    }

    public bool TryTakeNextCallback(out int targetWordOffset)
    {
        while (_nextDispatchIndex < 32)
        {
            var index = _nextDispatchIndex++;
            if ((_dispatchMask & (1u << index)) == 0)
                continue;
            if (!_callbacks.TryGetValue(index, out targetWordOffset) || targetWordOffset == -1)
                return false;
            CallbackDispatchCount++;
            return true;
        }
        targetWordOffset = -1;
        return false;
    }

    // Native manager opcode 0xCD dispatches its currently selected registered
    // callback. BUNKI.BIN relies on this path directly: index 10 owns mouse
    // motion/button events, while action callbacks own keyboard/controller input.
    public bool TryTakeManagerCallback(out int targetWordOffset)
    {
        if (!ManagerInputDispatchEnabled)
        {
            targetWordOffset = -1;
            return false;
        }
        if (_mouseActivityPending)
        {
            _mouseActivityPending = false;
            if (_callbacks.TryGetValue(10, out targetWordOffset) && targetWordOffset != -1)
            {
                DiscardPendingManagerActions();
                CallbackDispatchCount++;
                ManagerCallbackDispatchCount++;
                return true;
            }
        }

        if (_neutralCallbackPending)
        {
            _neutralCallbackPending = false;
            if (_callbacks.TryGetValue(10, out targetWordOffset) && targetWordOffset != -1)
            {
                DiscardPendingManagerActions();
                CallbackDispatchCount++;
                ManagerCallbackDispatchCount++;
                return true;
            }
        }

        var actionMask = _managerActionPendingMask;
        for (var index = 0; index < 32; index++)
        {
            if ((actionMask & (1u << index)) == 0 ||
                !_callbacks.TryGetValue(index, out targetWordOffset) || targetWordOffset == -1)
                continue;
            // Native 0xCD consumes one manager-selected target for the sampled
            // event. Other simultaneous bits do not survive and bind against a
            // later script's callback table after an external return/page change.
            DiscardPendingManagerActions();
            CallbackDispatchCount++;
            ManagerCallbackDispatchCount++;
            return true;
        }
        DiscardPendingManagerActions();
        targetWordOffset = -1;
        return false;
    }

    private void DiscardPendingManagerActions()
    {
        TriggeredActionMask &= ~_managerActionPendingMask;
        _managerActionPendingMask = 0;
    }

    public void FlushTriggeredInput()
    {
        TriggeredActionMask = 0;
        _dispatchMask = 0;
        _nextDispatchIndex = 0;
        _mouseActivityPending = false;
        _managerActionPendingMask = 0;
        InputFlushCount++;
    }

    public void ConsumeMouseConfirm()
    {
        PhysicalLeftButtonDown = false;
        PhysicalRightButtonDown = false;
        HeldActionMask &= ~(1u << 4);
        TriggeredActionMask &= ~(1u << 4);
        MouseConfirmConsumeCount++;
    }
}
}
