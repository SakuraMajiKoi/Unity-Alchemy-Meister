# Debug Field Map user-test fixes — 666

User test of 665D (2026-10-20): the user confirmed the Debug Field Map and reported three problems.
1. The mouse and the selected field do not match. The offset persists, and many actions return the cursor to the offset position.
2. The game gets stuck when selecting a moved unit.
3. The game gets stuck on the enemy turn ("Taking Action…").

All three were reproduced from the user's own session logs and then with an in-player driver. Out of scope: native pixels/timing, C3 and battle-outcome correctness.

## Causes (evidence)

| Report | Session evidence | Cause |
|---|---|---|
| 1 (offset) | screenshot; no exception | Canonical sessions built the configured view (B5D0) with a **constant zero pivot**. |
| 2 (stuck) | `UnsupportedOpcode 0x086 at FIELD 0xCD44` | FIELD's drag-scroll start runs **0x086** (resource cursor 17475), which was unimplemented. |
| 3 (enemy turn) | `Authored movie source not ready: resource=17518 … 120x120 … leases=0` | FIELD's map-effect movies were never prepared. |

**Report 1: why the zero pivot shifts the map**
- FIELD routine 0xC53D sets the view through 0x229 (pivot = camera `G[4291]/G[4292]`), 0x22A (zoom `G[4299]`%) and 0x22C (translation 512−cam, 288−cam).
- FIELD's own hit-test origins are 512 + cell·zoom − cam·zoom/100 (FIELD 0x4198–0x41F3).
- Scaling about the origin instead of the pivot draws the map displaced. On the debug map (zoom 80, camera 850/1450), cell (7,13) is drawn at x=222 instead of 392. That is exactly the drawn block in the user's screenshot.
- At zoom 100 both agree, which is why the tutorial map never showed it.

**Report 2: why selecting a moved unit hung**
- FIELD's mouse callback (0x149F) starts drag-scroll when a left press began on **no** table entry and then moved more than 2 px.
- With the map drawn off its hit origins, a press on a drawn unit is a press on nothing, so a small movement started a drag and reached 0x086.

**Report 3: the map-effect movies**
- FIELD loads `L[542A]` into a 120×120 surface 42 at 0x2F280 and 0x2F51C.
- The sources are FIELD literals, FIELD's local table `L[53F8+k]`, and CDINIT2's table `G[2A7970..2A79D7]`: 24 MPG resources.

## Fixes

- **View pivot (`Sys4CanonicalSessionCore`):** the configured view uses the native 79170 pivot host (`Sys4PreparedWindowPivotHost.AdjustConfiguredView`). The window geometry is the canonical device stack's (flag 1, mode 0, zero offsets, unit factors), so the adjusted pivot equals the record pivot.
- **0x086 (`Sys4Vm`, `Sys4InputState`):** from the Codex caller/worker evidence ([caller](<Game Systems/Opcodes/Cursor086CallerContract-Codex-2026-10-13.md>), [worker](<Game Systems/Opcodes/Cursor086NativeWorker-Codex-2026-10-13.md>), [resource](<Game Systems/Opcodes/Cursor086ResourceIdentity-Codex-2026-10-13.md>)).
  - It sets progress 3, reads the operand and publishes the active resource cursor (the R+0x40C mirror).
  - 0x087 restores the configured cursor.
  - A resource that does not resolve through the VFS to a decodable CUR fails closed, because the native null-load path (wsprintf + 004034E0) is unrecovered.
  - The conditional 0048C7D0 is unmodelled, as it already was for 0x087.
- **`Sys4CursorResource`:** a fail-closed CUR decoder. 17475 is 32×32 with hotspot (16,14).
- **Development player cursor presenter:** Unity's own window cursor shows the active resource cursor; no global cursor API.
- **`Sys4CanonicalFieldMovies`:** the audited plan of the two load sites and the 24 sources.
- **FIELD movie preparation (development profile):**
  - Preparation starts after the opening (TITLE reached).
  - The host pumps it on the main thread, one source and one lease at a time.
  - The development player hands control over only after all sources are ready (`CANONICAL_FIELD_MOVIES_READY`).
  - A used lease re-prepares its own bridge, and FIELD plays one effect at a time.

## Verification

- **Headless `--debug-map-input666` (30 checks):**
  - With the pivot, the view maps five cells exactly onto FIELD's hit origins; the former zero pivot misses each by more than 100 px.
  - 0x086/0x087 state checks, fail-closed without a host or with an unloadable CUR.
  - Effective 17475 decodes as authored.
  - The FIELD movie plan is exactly the 24 expected sources.
- **Headless `--field-movies666`:** all 24 sources reach their first frame through the development helper in about 0.1 s each.
- **Headless `--field-movies666-alive`:** with 48 bridges kept alive, each one after about the 11th needs about 1 s. This is the evidence for one lease and one start at a time.
- **Unchanged and passing:** `--debug-field665`, `--save663` and `--party-smoke652`.
- **Unity `ClaudeDebugMapInput666H`** (driver `CanonicalDebugMap666`, staged input through the production guard):
  - The press on an empty map point and the move started drag-scroll. 0x086 applied cursor 17475, the camera moved 850→813, and the release restored the configured cursor.
  - Hovering entry 83 made FIELD's 0x12E report entry 83.
  - **Frame `debugmap-hover.png` inspected:** the cyan cell bracket sits under the hovered point, and the units are drawn at the predicted cells.
- **Unity `ClaudeDebugMapInput666I`:**
  - Turn end, enemy movement and the "Taking Action…" icon movie all ran (frame `debugmap-selact.png` inspected).
  - SELACT was answered with Engage, and battle 1 started.
- **Build 666J (one binary for all three runs):**
  - **`ClaudeDebugMapInput666J`: PASS** (137 s). Drag, hover, turn end, SELACT Engage and battle entry pass. The driver ends at the first battle.
    The FIELD movie-load counter stayed at 2 through this enemy phase, so the specific effect load that failed for the user (17518) was **not reached** automatically; only its preparation is verified.
  - **`ClaudeDebugMap666J`: PARTY_READY.** FIELD movies were ready after 54.5 s, and the live handoff came at 124.6 s.
  - **`ClaudeField666J` (ordinary New Game route, Party/Mission/Info/Config/Save/controls): PARTY_READY.** `Compare-ClaudeField664` reports FIELD state equal to the reference.
- **Launcher:** `Launch-DebugFieldMap666.py` (root `Play Debug Field Map.cmd`).

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 666A | `c4be07b63b7300534c9a6161` | User report: 0x086 unimplemented |
| 666B | `5da3193c0be025b988d7b4fa` | User report: FIELD movie 17518 unprepared |
| 666C | `cd1971f987f81afd46ed05c0` | User report: zero view pivot |
| 666D | `0df06d7fb2463695f0bb88ea` | Unity compile error (missing `System` qualifier) |
| 666E | `1f31ea4e3221b24e24f63069` | FIELD movies exceeded the opening deadline |
| 666F | `e63f15e24f1a6920859445b7` | All sources at once timed out bridge first frames |
| 666G | `5f1a01b99d5b4959086bcff2` | Preparation overlapped the LOGO modal Run |
| 666H | `6cc1366183084e885aac4554` | Live-helper contention (batches of three) |
| 666I | `247cbfa3dde11565e56822f9` | Driver did not answer SELACT |
| 666J | `bef004934b8937b4631cf34b` | Game over (SC5300) → 0x009 engine reset unimplemented (**open**) |

## Remaining

- **Game over:** the first enemy attack on this debug state can end in game over (SC5300). Its 0x009 engine reset, which natively returns to the title, is not implemented, so the session stops. Battle outcome correctness is unverified.
- **Startup cost:** FIELD movie preparation adds about 54 s, with some sources at 6–7 s under helper contention. The debug map is ready at about 120 s. This is an optimization target.
- **Cursor:** the cursor image itself is a subjective visual (user check). Native scaling of the cursor is not modelled.
