# Cursor null states and publication API boundary

Native active-field zero, Win32 null-cursor application and Unity default-texture application have different contracts. Do not collapse them into one fallback state.

The verified0x086 worker publishes its loader result into R+40C. Its nonzero branch calls SetCursor; its zero branch reaches the opaque error helper and has no direct SetCursor call. This establishes the shown local branch order, not complete error-helper or caller behavior. Active0 therefore does not independently prove that the OS cursor was hidden, reset to a default or left unchanged through all downstream effects. The verified0x087 helper calls SetCursor with configured R+408, then reloads configured R+408 after that API returns and stores it into active R+40C. Canonical reachability of configured0 and host reentrancy remain separate questions.

Microsoft documents that SetCursor(NULL) removes the cursor from the screen. Its return value is the previous handle; zero can mean no previous cursor and is not a documented new-cursor failure signal. Applying the same handle returns immediately. Class-cursor restoration on mouse movement and the separate display-count visibility mechanism mean that one SetCursor call does not, alone, prove persistent visible publication. Kamidori's class/window-message and visibility owners remain unknown in this scoped research.

Unity6000.5 documents Cursor.SetCursor(null,...) as selecting the default cursor. That differs from the documented Win32 null-handle operation. This observation does not prescribe runtime code or prove a mismatch in Claude's implementation: no implementation snapshot or player call is tested here. An explicit port policy must distinguish loaded/configured/active handle state, desired shape/default selection, visibility and publication owner, with native provenance for the actual reachable states. Resource-loaded shared handle ownership stays separate from any Unity-created texture ownership.

Public primary sources accessed2026-10-13, paraphrased; no redistribution license asserted:

- Microsoft [SetCursor](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setcursor), updated2023-02-02: null-handle behavior, previous-handle return, same-handle return and host visibility/class-cursor qualifications.
- Unity [Cursor.SetCursor6000.5](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Cursor.SetCursor.html), build2026-09-15: null texture/default-cursor and documented texture/hotspot contract; workspace project6000.5.8f1.

Native evidence remains individually pinned in [actual0x086 worker](Cursor086NativeWorker-Codex-2026-10-13.md), [corrected0x087 owner](CursorOwnerCorrection-Codex-2026-10-13.md), [shared loader ownership](CursorSharedHandleApiContract-Codex-2026-10-13.md) and [format/Unity boundary](CursorMaskAndUnityApiBoundary-Codex-2026-10-13.md). These source/API joins do not establish null-error outcome, HWND class/WndProc ownership, display count, hardware/software scaling, timing or actual player parity.

No API/native/Unity calls or user-input changes occur. No asset content is viewed/exported; protected-content and prior restriction boundaries remain intact. This documentation closes an API ambiguity useful for canonical implementation while the complete0x086/0x087 host contract remains partial.
