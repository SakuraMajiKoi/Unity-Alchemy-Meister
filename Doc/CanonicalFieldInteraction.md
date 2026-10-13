# Canonical FIELD interaction, tutorial and type3 queue (milestones 519–522)

Continuation of [NativeAdvText](NativeAdvText.md) Progress517/518. Scope: managed canonical startup VM (probe `--native-startup-title364`), synthetic 16 ms manager clock. No GameSession/Unity production integration, pixel comparison, persistence or user acceptance is claimed. Coordination record IDs are in each manifest's `coordinationRequests`.

## Input driver rule (all milestones)

Every click goes through `Sys4InputSnapshot` (no desktop input) and is chosen from **live authored state**:
- the script's own `0x12E` rectangle table (rectangles, x/y offsets, count, hit origin);
- the participant arrays — `G53C16` bit0 active, `G60CE0` column, `G60D12` row, `G60CAE` category, from the research workstream's AI notes.

The driver (`Tools/Probes/CombatBoundaryProbe/TableClickDriver.cs`):
1. Moves the cursor.
2. Waits until the script's own `0x12E` sampled exactly that point **and** reported the expected entry.
3. Presses, and releases only after a `0x108` button read executed. The next press waits for a read that sampled the release.

All steps are bounded and fail closed. Test-scenario choices — the cell below the unit for the tutorial, BUNKI row 0, selecting the actor — follow the legacy tutorial route. They are input choices, not engine constants.

## 519 — first map interaction to the next player turn

Evidence: `Tools/Artifacts/CombatC3Animated/NativeField519Acceptance.json`.

**First move.** At `FIELD 0xC8@0x5284`, FIELD's table has HUD entries 0–21, the unit cell 22 at (472,248) 80×80 and the cell below it, 23 at (472,328). These match the legacy runtime evidence, now read from canonical state. Two clicks on entry 23 follow: the first gives `Standby`, the second accepts.

**SC2500 load.** FIELD exits with event 2500, and SYSTEM4 prepares SC2500 at the scenario-load boundary. The boundary extension now also absorbs strings assigned *through bank-bound string pointers*: SC2500 writes its choice rows into BUNKI's bank 0x2263 via `0x61` then `0x192 strptr`.

**Appended glyph packets.** Existing direct-text profiles reselect packets appended to the shared pool (`Sys4PreparedNativeDirectText.SelectAppendedPackets`, append-only). Effect-3 direct profiles get ellipses for the authored CHECKCONFIG edge radii {0,1}.

**BUNKI choice.** BUNKI sizes its choice slot from measured text, 332×160 kind 0. `Sys4PreparedNativeSurfaceCreation.EnableOnDemandKind0` allocates exactly that occurrence at the native `0x1F8`, mirroring 0047D980's synchronous allocation:
- the physical host must be idle;
- the texture is fresh, never reused bytes;
- kind 1/2 stay fail-closed.

BUNKI's hit point is the cursor minus its window origin locals 0/1 (its own `0x51@0xFC4/0xFE0`). Row 0 is chosen.

**Rest of the turn.**
- FIELD reloads unit slot 142 from `0x538C4[unit][8]` with key −1. Column 8 comes only from the SETCH/SETEN row copies, so its vocabulary is the master column-8 literal writes (208 variants).
- MVRTN dispatches `call-script` through a **local** table (`0x61 ptr0 = local7[local2]`). Local call tables now join the cold closure: literal `.BIN` writes into the same script's local range, which adds 30 RTN_M00x routines.
- The automatic enemy phase runs (MVRTN, RTN_M00x, STAGEROUND), and the route returns to the controllable FIELD wait. Twice byte-identical.

## 520 — turn-2 actor selection to the SELBOMB frontier

Evidence: `NativeBattle520Acceptance.json`.

**State at turn 2.** Actor 1 is at cell (2,2). Enemies (category ≠ actor's) are at (1,5), (1,9), (3,6) and (4,7). Only table entries with positive height are hittable; the rest are clipped by the HUD.

**Approach attempt.** Two clicks on a reachable cell next to an enemy (entry 25, cell (2,5)) produced no reaction, so the actor must be selected first.

**Frontier.** One click on the actor cell (entry 22) opens SELBOMB.BIN. It stops honestly at `0xA3@0x2174`: the branch label is read through operand tag 12 (local integer pointer), which the managed string reader does not support. The native reader contract is requested in `claude-request-d8e310ce` and not guessed.

**Parser.** The parser decodes `0x0FA` (0 pairs), `0x147` (6) and `0x137` (1). The whole-corpus check is in `ScenarioInventory520/framing520.json`.

## 521 — complete corpus framing and the type3 queue model

**Framing.** `0x241` (5 pairs) completes the base corpus: all 542 scripts parse, `framing521.json`. All ten coordination-framed opcodes execute `UnsupportedOpcode`.

**Type3 model.** `Sys4NativeQueueType3` is a pure model of manager tree M+418 type-3 commands:
- **Producers:** 0x251 (486B90, mode 1) and 0x250 (4869E0, mode 0), with field maps and in-place duplicate edits.
- **Timing:** lazy start from `B56C`, signed wrapped end, and completion/force selecting the end words with duration cleared.
- **Interpolation:** the native component order 3,0,1,2.

The `557C30` conversion is a fail-closed seam. It accepts only exactly representable x87 intermediates (dyadic, |num| < 2²⁴) until the conversion is proven (`claude-request-c06bce5d`).

**Tests.** 342 synthetic checks pass, including all 84 research exact-binary instruction projections. The model is an independent equation implementation, not a port of the projection.

**AIM correction.** The command target is slot 14 (N2). Raw 20 is local-int[0x14], the ordinary range base.

## 522 — type3 draw path

The target raster exposes `sys4_target_zoom_blur` / `sys4_target_slide_blur` (blur ABI 1). The managed wrappers are `Sys4PreparedTargetRaster.ZoomBlur/SlideBlur`.

**Draw sequence:**
1. Select technique ZoomBlur (CenterU/CenterV/Length) or SlideBlur (Angle/Width/Height/Length) from the identity-pinned, user-supplied RCDATA 203 effect, compiled by the installed D3DX24 runtime.
2. Bind Tex0 = source.
3. Begin(0), then loop over every returned pass.
4. Draw a destination-sized FVF 0x244 quad with −0.5 offsets.
5. Leave ambient blend state untouched, apart from the native Z false→true toggles.

**Checks.** The functional GPU checks pass: Length 0 reproduces the source exactly for both techniques, and Length > 0 blurs deterministically. There is no native pixel oracle, so this is **not parity**.

**Still open:**
- the canonical consumer: slot-36 range capture, `557C30`, and the ambient draw state;
- the 481200 CPU fallback;
- AIM panel presentation.
