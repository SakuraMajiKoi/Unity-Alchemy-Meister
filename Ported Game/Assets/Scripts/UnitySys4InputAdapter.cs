#nullable enable
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Runtime
{

public static class UnitySys4InputAdapter
{
    public static Sys4InputSnapshot Capture(float referenceWidth, float referenceHeight,
        bool mapMouseButtonsToConfirm = true, LegacyGamepadDevice? gamepad = null,
        Sys4InputState? gamepadBindings = null)
    {
        var scale = Mathf.Min(Screen.width / referenceWidth, Screen.height / referenceHeight);
        if (scale <= 0f)
            return new Sys4InputSnapshot(false, false, false, false,
                Sys4InputState.UnavailableCoordinate, Sys4InputState.UnavailableCoordinate);

        var originX = (Screen.width - referenceWidth * scale) * 0.5f;
        var originY = (Screen.height - referenceHeight * scale) * 0.5f;
        var mouse = Input.mousePosition;
        var cursorX = Mathf.RoundToInt((mouse.x - originX) / scale);
        var cursorY = Mathf.RoundToInt((Screen.height - mouse.y - originY) / scale);
        var held = ActionMask(false, mapMouseButtonsToConfirm);
        var triggered = ActionMask(true, mapMouseButtonsToConfirm);
        if (gamepad != null && gamepadBindings != null)
        {
            var milliseconds = unchecked((uint)(Time.realtimeSinceStartupAsDouble * 1000.0));
            var sample = gamepad.Poll(gamepadBindings, milliseconds);
            held |= sample.HeldActionMask;
            triggered |= sample.TriggeredActionMask;
        }
        var wheelDelta = Mathf.RoundToInt(Input.mouseScrollDelta.y * 120f);
        return new Sys4InputSnapshot(true, Input.GetMouseButton(0), Input.GetMouseButton(1), false,
            cursorX, cursorY, held, triggered, wheelDelta);
    }

    private static uint ActionMask(bool edge, bool mapMouseButtonsToConfirm)
    {
        bool Key(KeyCode code) => edge ? Input.GetKeyDown(code) : Input.GetKey(code);
        // SYS4 menus track hover/press while held, then activate on release.
        bool Mouse(int button) => edge ? Input.GetMouseButtonUp(button) : Input.GetMouseButton(button);

        var mask = 0u;
        if (Key(KeyCode.UpArrow)) mask |= 1u << 0;
        if (Key(KeyCode.RightArrow)) mask |= 1u << 1;
        if (Key(KeyCode.DownArrow)) mask |= 1u << 2;
        if (Key(KeyCode.LeftArrow)) mask |= 1u << 3;
        if (Key(KeyCode.Return) || Key(KeyCode.KeypadEnter) ||
            (mapMouseButtonsToConfirm && (Mouse(0) || Mouse(1)))) mask |= 1u << 4;
        if (Key(KeyCode.Space)) mask |= 1u << 5;
        if (Key(KeyCode.Backspace)) mask |= 1u << 6;
        if (Key(KeyCode.Escape)) mask |= 1u << 7;
        return mask;
    }
}
}
