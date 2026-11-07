# C-007 input API identities and distinct joystick polling clocks

[Primary import audit](input-api-imports-codex-6dc55aae551d418dbc05d347f032949b/result.json) checks nine native indirect-call encodings and exact PE import cells. No API is invoked.

| Retained helper | Primary imported API |
|---|---|
| 0x00465A80 | USER32.GetAsyncKeyState |
| 0x00465B30 | USER32.GetSystemMetrics and two GetAsyncKeyState sites |
| 0x00465CC0 | WINMM.timeGetTime and joyGetPosEx |
| 0x00465DC0 | WINMM.timeGetTime and joyGetPosEx |
| 0x0048FF60 | USER32.wsprintfA; format/diagnostic strings not followed |

This establishes API identity, not complete arguments, success, driver state, frame timing or object purpose. No diagnostic literals or original assets were viewed.

[Primary clock gate audit](joystick-poll-clock-r2-codex-28dfddc01ce14d0895336e30a37257ba/result.json): the two joystick paths use **separate timestamp cells**, 0x005C935C and0x005C939C. Both sample timeGetTime, save the sampled DWORD, compute **unsigned32(now−last)** and reuse cached state when elapsed **≤20ms**; only elapsed **>20ms** reaches joyGetPosEx. After a returning call, sampled now is stored to that path's timestamp with no intervening return-code test. Thus21ms passes this gate;20ms does not. The configured helper's initial device-enable gate can prevent reaching this clock sequence; clocks/defaults/device admission are not fully proved.

Do not collapse these two caches/timestamps into one shared poll or a frame-based interval. The actual outer calls, device producer updates, initialization and live native clock observations are still required. The35 synthetic threshold/wrap cases establish the arithmetic/unsigned condition, not real elapsed times or API observations. The first audit assumed the elapsed register was EAX and failed; its [source/failure](joystick-poll-clock-codex-b290e66b88bd4ba392e02fb9f8dc8f4c/failure.txt) is retained. Corrected R2 independently checks ECX as elapsed and EBX as preserved sample.

Failure boundary: native code stamps the sampled clock after any normally returning joyGetPosEx call, even when a return value would represent failure. This is not evidence that returned buffer contents are valid, unchanged or neutral on failure. Do not manufacture neutral input, errors, retries or device defaults. No device failure injected. Callback/global-buffer/cache lifetimes and postfailure interpretation remain unresolved.

Public primary-source provenance, consulted2026-10-13; Microsoft attribution/URLs retained, no redistribution license asserted:

- [timeGetTime](https://learn.microsoft.com/en-us/windows/win32/api/timeapi/nf-timeapi-timegettime), updated2021-06-29: DWORD system milliseconds, wraps modulo2^32; precision is machine/timer-period dependent. This supports field units/type, not a native1ms sampling guarantee or a graphics-manager clock identity.
- [joyGetPosEx](https://learn.microsoft.com/en-us/windows/win32/api/joystickapi/nf-joystickapi-joygetposex), updated2021-04-02: joystick position/button query with size/flags initialization requirements and success/failure return. Native initialization/flags are not automatically established by the public contract.
- [GetAsyncKeyState](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getasynckeystate): SHORT high bit is held state; low pressed-since-last bit is unreliable; mouse button queries use physical buttons. This does not prove which result bits a native helper consumes.
- [GetSystemMetrics](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getsystemmetrics): system metrics API; exact native metric index still needs a primary argument check. Do not infer swapped-button semantics from name alone.

No native/Ghidra/game/Win32/Unity process executed. Existing C-007 caller/drain proof remains scoped; full wait/resource/dispatcher/failure/presentation behavior is still partial. API names/time gates alone do not close the opcode. Platform-restricted and divide-by-zero work remains parked.
