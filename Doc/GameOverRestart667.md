# Game over → title (native 0x009 engine reset) — 667

User request (2026-10-20): implement game over. On the 666J debug map, the first lost battle reached scenario SC5300 (11911), whose final opcode 0x009 stopped the session (failure 666J, still open in the registry).

## Native contract (age.exe `977923a7…`)

Sources:
- the handler 00423B90 export already retained in `Tools/Artifacts/OpcodeBatch/native-context-006-00B/opcode-009.txt`;
- the configuration key strings, read now (read-only) from the executable.

What the handler does, in order:
1. It calls the engine teardown callback `[VM+0x9F9E0]`.
2. It sets **VM+0x5927C = 0**. This is the value that SYSTEM4's opcode 0x130 reads.
3. It frees the 40 retained script contexts (`0040E380(i)` for i < 0x28).
4. It resets every global variable bank, once per variable memory: one memory, or two when `set:EnableMemFlip` is set.
   - Integer cells are filled with the engine default `[VM+0x593B0]`.
   - Four further banks are zeroed (memset).
   - String cells are emptied.
5. It clears its own fields and posts a host message when `[VM+0xA51C0] < 0`.
6. It resets cursor state (`004661C0` on VM+0x408) and several containers.
7. Depending on `set:CreateObject` bits and `set:AutoFreeTex`, it frees the 1,000-object table.
8. It reloads the root script (`0040E6B0([VM+0x59274], 0)`).

What the scripts do with that:
- SC5300 is the game-over sequence: BGM 39 (0x0B9), fades, a 5 s hold, then 0x009.
- SYSTEM4 then reruns its setup from the top: LOADCONFIG or INITCONFIG, CHECKCONFIG, the INIT2 tables.
- `0x130` now reads 0, so SYSTEM4 **skips LOGO and OP** and runs INIT, then TITLE.

So the observable native result is a fresh boot to the title screen without the opening.

## Port implementation

**`Sys4Vm`**
- In a canonical session, 0x009 records `EngineResetRequested` and completes with stop label `native-engine-reset`. No following instruction runs.
- The legacy ROOM path keeps its managed request-and-continue contract.
- `InitializeNativeInitialRootRun(value)` accepts 0 for a post-reset session.

**Restart plumbing**
- `Sys4CanonicalDevelopmentProfile.EngineResetRestart` passes through `Sys4CanonicalSession.Options.InitialRootRunValue` to `Sys4CanonicalSessionCore.Create`.
- `WorkspaceMovieJournal.RecordFreshNative` accepts a fresh root with value 0 or 1.

**FIELD development player**
- An engine-reset stop schedules a restart instead of failing.
- **`Sys4CanonicalDevelopmentRestarter`:**
  - Frame 1 retires the whole activation in its established order (view and session, client, borrowed devices).
  - Frame 2 attaches a fresh activation.
- The new session:
  - reuses the window handle validated at first start;
  - carries no state, matching the native bank reset;
  - has no debug entry or diagnostics;
  - hands live input over at TITLE's authored idle loop (`CANONICAL_ENGINE_RESET_TITLE_READY`).
- A LOGO or OP pass after the restart fails closed.
- Diagnostic: `--canonical-field-debug-map-gameover` (harness mode `debugmapgameover`) keeps the debug-map driver acknowledging messages through battle until the reset.

## Development differences (recorded)

- **Rebuild time:** the port rebuilds all preparation for the new session, about 28 s, so the title appears about 29 s after 0x009. Natively the restart is near-instant.
- **Native internals not modelled:** heap and container internals and the integer default `[VM+0x593B0]` are not modelled. The fresh session's globals equal process-start globals, which is the same state the native reset produces for a first boot.
- **Config persistence:** config persistence across the restart follows the port's in-memory config (saving and loading are still disabled).

## Verification

**Unity `ClaudeFieldDevelopment667G` / `ClaudeGameOver667G`: PASS (134 s)**
1. Debug map.
2. Enemy turn, SELACT Engage, battle 1.
3. SC5300 game over.
4. `CANONICAL_ENGINE_RESET_REQUESTED` (11911 at 0x2C50).
5. Old activation retired.
6. New session prepared (28.4 s, no LOGO/OP).
7. TITLE handed over with real input at 29.1 s after the restart began.

**Frame inspected:** `Reference-reset1/engine-reset-title.png` shows the complete title screen (Extra Stories, New Game, Load Data, Eushully's Room, Configuration, Quit).

**Regressions on 667G:**
- `ClaudeField667G` (ordinary route): PARTY_READY, and FIELD state equals the reference.
- `ClaudeDebugMap667G`: debug-map handoff passes.
- `ClaudeDebugMapInput667G`: drag, hover and enemy turn through battle entry pass.

Both launchers are pinned to 667G.

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 666J | `bef004934b8937b4631cf34b` | Original stop. The registry entry stays unchanged; this document records its resolution. |
| 667A | `711ac182026d99df0fbfd1de` | Restart could not rediscover the hidden window |
| 667B | `fda40e224c05c069dd44fa21` | Movie journal accepted only the process-start root value |

## Remaining

- **Restart time:** rebuilding takes about 28 s. Reusing immutable preparation across sessions would cut it.
- **After the restart:**
  - New Game from this title is ordinary canonical play with real input, not yet exercised automatically.
  - Eushully's Room (protected collection) is outside the prepared closure and fails closed. Extra Stories has not been exercised.
  - Quit (0x001) ends the engine.
