# CONFIG5 Gamepad parity

Status: closed 2026-09-08. Binding page, native AGE-compatible startup detection/polling, CONFIG navigation, shared runtime routing, and physical TITLE/VN/CONFIG/Combat checks pass.

## Recovered native contract

- The AGE input object is embedded at engine `+0x408`. Detector field `input+0x490` is therefore exactly engine `+0x898`; opcode `0x106` exposes raw WinMM `JOYCAPSA.wNumButtons`, not a maximum zero-based index.
- Startup helper `0x004658E0` calls `joyGetNumDevs`. Values below one stop detection. It probes only joystick ID zero with `joyGetDevCapsA(0, ..., 0x194)` and then `joyGetPosEx(0, JOYINFOEX{size=0x34,flags=0x8FF})`. Either call failing leaves availability/button count zero; the initial position failure explicitly clears both.
- Detection occurs during engine input initialization. It does not enumerate another slot after ID-zero failure and does not hot-plug. Reconnect requires game restart.
- Initial axis position and capability minima/maxima produce four signed-average direction thresholds. Runtime polling is ID zero via `joyGetPosEx`, flags `0xFF`, only after unsigned elapsed time is strictly greater than `0x14` ms. Later polling errors are ignored.
- X below/above thresholds maps Left/Right to action bits `3/1`; Y below/above maps Up/Down to bits `0/2`. Seven native action bindings map `dwButtons` button bits into logical action bits `4..10`.
- Native evidence: `Tools/Artifacts/OpcodeBatch/native-gamepad-detection/`, especially `helper-4658e0.txt`, `helper-465cc0.txt`, `helper-465dc0.txt`, and `helper-406910.txt`.

## Authored CONFIG5 contract

- Zero `global[0xFD49B]` blocks Gamepad entry. A connected device is irrelevant unless the exact startup probe succeeds.
- Page owns six configurable actions and sixteen displayed buttons: 102 hit entries total including five tabs and Default.
- Storage permutation is `[0,3,2,1,4,5]`; patched defaults are `[0,3,2,1,6,7]`.
- Assigning an occupied button swaps bindings. Default authentically runs `INITCONFIG -> INITCONFIG2 -> CHECKCONFIG`; opcode `0x107` rewrites the native bank.
- Live-session bindings survive CONFIG exit/re-entry. PP3 still owns disk persistence.

## Implementation and proof

- `LegacyGamepadDevice` uses the recovered WinMM structs/calls, ID-zero policy, startup-only recognition, raw button count, axis thresholds, polling cadence, direction mapping, seven-button binding map, and rising edges.
- Deterministic fixtures cover no slots, multiple slots with unsupported ID zero, initial-position failure, no hot reconnect, restart recognition, 16-button capacity, strict 20 ms throttling, directions, bound buttons, rising edge, held state, and release.
- Exact Unity `6000.5.8f1` build/full hidden suite passes.
- Current machine without injection reports `slots=16 recognized=True buttons=10`. Foreground real-input replay opens CONFIG5, swaps `0,3 -> 3,0`, exits/reopens, and restores Default.
- Evidence: `Ported Game/TestArtifacts/visible-native-gamepad-detection/`. Entry SHA-256 `DF2175191597580F07A29CBF8B2D6AB6D2510A8D9E0D006B76607A5444024782`; remapped/reopened `1C861F482EAE79E8C8C7B129E2E329094338AE241113C2483C6F8A105EDB8E6A`.

## Remaining input parity

### CONFIG5 left-stick over-repeat (2026-09-07)

User oracle: with displayed button 8 in `Confirm / Advance Text` hovered, one left-thumbstick flick selects button 7. Original stays inside the row; prior Unity build traversed the row and reached the Basic tab. Added Unity screenshot confirms the bad terminal selection.

Effective `CONFIG5.BIN` already owns correct adjacency: hit index `13` (button 8) uses direction slot one to reach index `12` (button 7). It contains both manager edge dispatch (`0x0CD`) and authored held-input polling (`0x0FF/0x100`) from its 50 ms callback. Unity incorrectly offered `HeldActionMask` to `0x0CD` on every cooperative 1 ms slice, adding rapid navigation outside the script's own hold-repeat cadence.

`Sys4InputState` now queues only `TriggeredActionMask` for manager-selected callbacks. Held state remains available to `0x0FF/0x100`, preserving script-owned repeat. Deterministic regression proves one edge dispatch, held-only exclusion from `0x0CD`, and CONFIG5 `13 -> 12` under a 60 ms cooperative tick. Exact Unity `6000.5.8f1` build succeeds. Headless title suite reaches only its unrelated host-surface warning (`1422x693` versus fixed `1280x720`); no CONFIG5 contract failure remains. Foreground automation reaches CONFIG5 through real mouse input and logs exact hover `index=13 cursor=546,83`; synthetic keyboard delivery is rejected by Unity's legacy input backend, so hardware confirmation remains mandatory before closing this correction. Evidence: `Ported Game/TestArtifacts/configuration-gamepad-sample-consumption/`.

### Physical numbering oracle

User's Xbox 360 comparison records: supplied generic controller graphic is not authoritative because its face-button layout is rotated one step counter-clockwise for this device. Original and Unity agree for physical/displayed buttons `3..10`; `1` and `2` are reversed, producing inverted Confirm/Cancel behavior. This is accepted behavioral evidence, but no generic bit swap is installed yet: next investigation must distinguish WinMM raw-bit numbering, persisted binding state, and port normalization using simultaneous raw `dwButtons`, logical action, and displayed-number traces. Hard-coding a controller-brand rule would violate parity doctrine.

### Shared title/gameplay routing and CONFIG5 stripe defect (2026-09-07)

The reported yellow full-width stripes followed Audio/Text arrow changes and later CONFIG5 entry. `Player.log` captured one physical sample as simultaneous actions `4` and `10`. Native `0x0CD` exposes one manager-selected callback target; Unity previously retained the second bit after the first callback returned, allowing it to bind against a later page's callback table and copy an invalid hover layer. Manager dispatch now consumes exactly one registered target and discards the rest of that sampled event. Held input remains available to authored `0x0FF/0x100` repeat.

`StartConfiguration` now transfers the input bank produced by `INITCONFIG -> INITCONFIG2 -> CHECKCONFIG` into CONFIG's runtime VM. The exact patched defaults remain `[0,3,2,1,6,7]`; native seventh-slot zero behavior is preserved rather than guessed away. CONFIG exit copies all 32 current bindings into the title input state. New Game seeds the exact authored defaults, then overlays live CONFIG state when present, without running configuration scripts against gameplay globals.

TITLE now consumes Up/Right/Down/Left/Confirm from the same recovered action snapshot as CONFIG. The common gameplay capture forwards that same binding-driven snapshot to authentic VM scripts, so Menu, VN, Combat, and Management use their original callback tables instead of host screen-specific mappings. Mouse lifecycle stays separate; keyboard/controller Confirm is no longer stripped with mouse Confirm.

Automated proof: simultaneous `4|10` produces one callback with no stale second dispatch; CONFIG remap `0,3 -> 3,0` survives re-entry, reaches TITLE state, and reaches a new gameplay VM. Exact Unity `6000.5.8f1` full hidden suite passes. Background game-only CONFIG5 capture remains byte-identical to the accepted clean frame, SHA-256 `F5FDFA9287A179D02112448FA0DD942D445740C59914BA7B69D285EF430F45F0`; no desktop capture or global input was used.

User retest then proved TITLE/VN correct but rejected CONFIG and Combat. Latest log shows recognized device and exact bindings, but repeated physical Confirm samples are `0x410`. Two remaining routing defects were fixed: a queued neutral event could outrank a newer press, and FIELD/AIM/BUNKI routing stripped action four even though mouse-to-confirm synthesis was already disabled. Fresh actions now replace stale neutral targets; controller Confirm remains intact while only physical mouse buttons are removed outside native mouse owners. Full hidden suite plus focused CONFIG hash pass after correction. Await physical retest before closure.

Second physical retest still rejected both. Log then proved stale triggered generations accumulated as `0x41F` and `0x49F`; replacement cleared manager ownership but not older public edge bits. It also exposed cursor-based host-overlay suppression capable of zeroing controller input in Combat. Old manager-edge bits now retire on replacement/neutral, and overlays suppress pointer only. Added nonvisual telemetry logs raw WinMM, mapped/routed actions, overlay state, active script, plus CONFIG5 layer geometry. Exact suite and clean-frame assertion pass; physical result remains authoritative.

Third physical retest still rejected both, but supplied log closed each cause. CONFIG layers themselves had normal geometry; deterministic in-player reproduction of Text Speed down/up → Overall Volume down/up → Gamepad using exact `0x410` samples exposed stale entity affine state: reused layers `0x11621` and `0x11624` inherited `0x1FD` X scales `199` and `119`. `0x1F7` now retires layer-owned scale state while preserving independent scene vectors. Reproduction has zero transformed CONFIG5 layers and clean game-only SHA-256 `9E6FB9F8DD7860D6C54B54D8FBE77BD44F786C2E7D85A686B6C6D9B2125956C6`.

Combat telemetry proved recognized WinMM input reached `FIELD.BIN` unchanged, while manager dispatch stayed disabled. Effective FIELD registers actions `0..10` at `0x5DB8..0x5E80` and consumes them through `0x0CD @ 0x5248`. Manager input is now enabled for proven owners FIELD and BUNKI only; global enablement is invalid because scenario scripts also use `0x0CD` as timers. Authentic automated FIELD proof requires one Left edge to dispatch exactly one registered manager callback. Full hidden suite passes. User physically accepted TITLE, VN, CONFIG (including no yellow bars), and Combat on 2026-09-08; this gate is closed.
