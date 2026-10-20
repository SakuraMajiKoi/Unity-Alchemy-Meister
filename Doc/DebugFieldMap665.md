# Debug Field Map development entry — 665

User request (2026-10-20): search whether Kamidori has an accessible debug field map. If it has none, create one iteratively, and use it as the new development test state.

Scope:
- **In scope:** an opt-in profile of the FIELD development player.
- **Out of scope:** the default startup, the shipping build, saving and loading (still disabled), native pixel/timing, C3 and PP3.

## Finding: the game has an authored but unreachable debug start

All evidence below is effective VFS bytes, identity-checked against the Readable listings by `--debug-field665`.

**The TITLE debug menu**

The effective TITLE (`ENG_Patched/patch/TITLE.bin`, `d50d2a6b…`) still contains the developers' "Debug Menu" at word 0x3E7. ALF_ORIGINAL's TITLE has the same structure.

The menu is a two-level BUNKI choice:

| Value | Entry | Target |
|---|---|---|
| 0 | ADV Part | scenario selection |
| 1–4 | ADV Debug, (Sato), (Sono), (Matsu) | DEBUGADV..4 |
| 5 | Full Map | `DEBUGAM` 17741 → world map (`G[0]=2`) |
| 6 | Dungeon | `DEBUGMAP` 17742 → FIELD |
| 9 | Dungeon (Shina) | `DEBUGMAP2` 17745 → FIELD |
| 7 | Combat | `DEBUGBTL` + BTL |
| 8 | Combat Effect | `DEBUGBTL` + `DEBUGANIME` + BTL |
| −1 | Cancel | — |

**Why it is unreachable**

- TITLE's selection dispatch (0x0A3 over `L[33]` at byte 0xD68) maps entry 4, the bottom button (Exit), to 0x3DB. That path plays the SE, sleeps 1000 ms and runs opcode 0x001 at 0xFD4. 0x001 is the non-returning engine termination ([TitleOpcodeAudit](TitleOpcodeAudit.md)).
- The menu begins at the very next instruction, and no operand anywhere names it.
- Each debug branch is named only by the menu's own jump table.
- No other script reads the debug flags in a way that would open the menu. `G[1372DB]=1` is read only by INFO1–8, and `G[1372DA]` only by BTL and CALCSUPPORT.

So there is no accessible debug field map, but the authored recipe for one exists.

**What `DEBUGMAP` (`ad66d38e…`) does**

1. Sets `G[1372DB]=1`.
2. Recruits every unit with a unit-table entry: `UNITECH` for `i<100` where `G[2B10BC][i][17]≠0`, then `G[7E1A1][i]=6`.
3. Adds every item that has a name: 500 when `G[2DD428][i]>1`, or 1 when it is 1.
4. Sets money `G[7EA39]=100000`.
5. Makes the same screen capture/fade as other mode changes.
6. Selects FIELD (`G[0]=4`) with labyrinth `G[428E]=24`, floor `G[428F]=1`, stage `G[378B]=0` and `G[2A2DDF]=1`.

`DEBUGMAP2` does the same with labyrinth 16, floor 11 and money 10000.

**How the stage is chosen**

- SYSTEM4 dispatches `G[0]=4` straight to FIELD; TITLE returns exactly as it does after New Game (`L[36]=1`).
- FIELD's head (0x3C): when `G[378B]==0`, it scans its stage tables `G[141134]`/`G[14151C]` for the row whose labyrinth and floor match, then adopts that row as the stage.
- The run found **stage 451**.

A read-only inventory by the delegated `native-reviewer` (model `claude-haiku-5-5`, as reported) read that branch with the wrong polarity. In our VM, `jcc x,−1,L` jumps to L when x==0 (`Sys4Vm.TryConditionalJump`). The primary corrected this from the listing.

## Implementation

- **`Sys4Vm.ArmDevelopmentBranchRedirect(script, from, to)`:** a one-shot, development-only redirect.
  - Both offsets must be authored instructions, and `from` must not be a native integer-kernel opcode, so it cannot be skipped.
  - It is checked at the single instruction fetch.
  - Default sessions never arm it.
- **`Sys4CanonicalDebugFieldEntry`:** the source contract.
  - It checks the dispatch, the New Game target and the Exit 0x001 in front of the menu.
  - It checks that nothing names the menu, and that only the menu's jump table names the branch.
  - It checks that the branch calls the debug script and leaves TITLE like New Game.
  - It checks that the debug script's final FIELD selection and its money are the authored literals, and that it calls only `UNITECH`/`ADDITEM`.
- **`Sys4CanonicalScriptClosure.Options.DebugFieldScript`** (opt-in, through `Sys4CanonicalDevelopmentProfile.DebugFieldScript`): seeds `DEBUGMAP`'s literal closure. TITLE's own literal calls stay unfollowed.
- **`CanonicalFieldInitialization642` (debug path):**
  - It uses the same LOGO/OP cancellation and the same verified New Game hover.
  - It presses, then at the authored press latch arms the redirect `0xD68 → 0x1D54` (the "Dungeon" branch) and enables surface creation, as GAMESTART does.
  - It then releases.
  - The stage-start scenario and AIM use the ordinary route's injected input choices: `CanonicalMessageInput586`, and AIM press, latch (0x135 at 0x488/0x538) and release, never re-pressing before AIM exits.
  - It completes at FIELD's first authored idle (C8 at 0x5284). Handoff then follows the ordinary readiness boundary.
- **Player flags:** `--canonical-field-debug-map` ("Dungeon") and `--canonical-field-debug-map-shina` ("Dungeon (Shina)", not yet run).
- **Harness:** `Test-CodexPartyActionsPlayer654.py` mode `debugmap`.
- **Launcher:** `Launch-DebugFieldMap665.py`, started by the root `Play Debug Field Map.cmd`.

## Development-only differences (recorded)

- The redirect enters authored code that shipping cannot reach. The BUNKI debug menu itself is skipped; its ADV entries can reach protected scenes, so the menu is never shown.
- GAMESTART and the opening scenario do not run, exactly as in the developers' debug path. Globals that only GAMESTART writes keep their post-INIT values.
- Message and AIM acknowledgements are injected route input, not native timing.

## Verification

- **Headless `--debug-field665` (14 checks):**
  - identity of TITLE, `DEBUGMAP` and `DEBUGMAP2` against the Readable listings;
  - both source contracts, plus refusal of a mismatched variant or identity;
  - redirect semantics: unarmed, armed once, kernel-opcode source refused, misaligned target refused, second arm refused, another script unaffected.
- **Unchanged and passing:** `--save663` and `--party-smoke652`.
- **Unity `ClaudeFieldDevelopment665D` / `ClaudeDebugMap665D`: PARTY_READY in 86 s** (ready at 72.5 s, setup 63.2 s).
  - Event chain: title press → release with redirect armed → debug branch → 8 messages from the stage-start event (scenario 11624; not in the SPINIT replay registry; never captured) → one AIM release → FIELD idle.
  - FIELD state: stage 451, labyrinth 24, floor 1, money 100000.
  - Live input was handed over.
- **Frame inspected:** `debug-field-ready.png` (`307f8d82…`). It shows the FIELD map at turn 1/60 with the minimap, five sortie units with Wilfred's status panel, and the menu bar.
- **Ordinary route regression on the same binary:** `ClaudeField665D` (Party, Mission, Info, Config including both font dropdowns, Save/Load, controls): PARTY_READY in 168 s. `Compare-ClaudeField664.py ClaudeField665D` reports that FIELD globals, RNG, script and input state match the reference exactly. The ordinary launcher stays on 664H.

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 665A | `859be7bf894ba42a5dbd85af` | No message input on the debug path (stalled on the stage-start event) |
| 665B | `98e7ec36422ac8045abed0b6` | AIM never latched; a held left button hid the press |
| 665C | `e70892b6085bc8b1838d69ae` | Driver re-pressed AIM before AIM's 50 ms callback saw the release |

## Remaining

- **Coverage:** the Party/Mission/Info/Config/Save diagnostics are written for the tutorial state and have not been run on the debug map. The roster and inventory contents after `DEBUGMAP` are not yet itemized. The FIELD globals report shows 24 units marked `G[7E1A1][i]=6`; item stock was not counted.
- **`DEBUGMAP2`:** "Dungeon (Shina)" has not been run.
- **Startup cost:** the debug state is reached through the same cold setup (about 63 s), so it is not faster than the ordinary fast-start.
- **Persistence:** none. Saving stays disabled, and each launch rebuilds the debug state from authored code.
