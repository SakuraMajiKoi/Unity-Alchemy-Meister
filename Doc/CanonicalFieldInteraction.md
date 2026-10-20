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

## 523 — native operand text, SELBOMB command menu and the FIELD drag frontier

Evidence: `Tools/Artifacts/CombatC3Animated/NativeSelect523Acceptance.json`. Request IDs: `claude-request-d8e310ce` (answered, integrated) and `claude-request-96a72473` (open).

**Operand text.** `Sys4NativeOperandText` implements the integer stages of the native generic string operand reader 418FF0 (tags 0/3/6/9/12), which the 425750 object resolver shares:
- 558502 emits signed32 radix-10 ASCII, wrapping the INT_MIN magnitude through NEG;
- 4181F0 expands it into two-byte CP932 text, so 29 becomes 8251 8258 (full-width digits), and the minus sign becomes 817C.

The VM uses this route only for the proven readers: 0xA2/0xA3/0x1A5 (418FF0) and 0x192 (425750). Float tags 1/4/10 (407AB0 "%lf"), the error tags 7/13/>14 and 425750's 0x8003/8005/8009/800B vector forms stay fail-closed. Other text consumers keep their earlier formatting until their own readers are proven. Synthetic: 4277 checks against the research byte table, an independent oracle and all 255 width bytes.

**SELBOMB.** FIELD calls SELBOMB (FIELD 0x79DC) when the actor's cell holds a map object.
- **Label lookup.** Its 0xA2 table maps object kinds to labels. On this route 0xA3@0x2174 reads key 1 through tag 12 and branches to label 2131 (byte 0x2188).
- **Menu.** The command menu waits at 0xC8@0x8C0. Its own 0x12E table has item rows 0..7 (none here) and command rows from entry 8, with types in local 0x414 and disable flags in local 0x418. On this route the rows are types {0,1}.
- **Command effects.** Type 0 sets G534D3=0, and FIELD 0x79E2 then returns to its selection wait. Type 6 and the authored right-click cancel set −1, which leads to FIELD's object path at 0x7A17. Other types set 1.
- **Choice.** The route clicks the type-0 row, a test input.

**View drag.** Back at the selection wait, FIELD has centred the view on the actor. Every enemy-adjacent cell in its table is clipped under the HUD (height ≤ 0). FIELD's own drag scroll (callback 0x149F) works as follows:
1. A left press records its point.
2. A held move of more than 2 px over a map entry or no entry starts the drag (0x332A).
3. Each later move adds `(previous − current)·100/G4299` to G4291/G4292, clamped (G4299 = 80 here).
4. A release while dragging ends it (0x3349).

`FieldDragDriver` performs this through `Sys4InputSnapshot`, waiting for the callback's own 0x108/0x109 reads.

**Frontier.** The drag start executes `0x086(17475)` at FIELD 0xCD44, which is unresolved in the opcode index, and stops honestly as UnsupportedOpcode. 0x087 (configured cursor apply) already has native evidence and follows at 0xCD74 when the drag ends.

## 526 — FIELD keyboard approach past the drag frontier

Evidence: `Tools/Artifacts/CombatC3Animated/NativeFieldKeys526Acceptance/` (`Tools/Automation/Test-NativeFieldKeys526.ps1`, probe mode `--native-field-keys526`). Exploratory runs `NativeFieldKeys526Explore1`–`20` are retained, including the failed ones; `Explore8` was stopped and `Explore15` used a stale binary, so neither is evidence. The 523 drag route is unchanged and still stops at `0x086`, which stays fail-closed: C-016's worker `0048D710` is unrecovered.

**Keyboard path.** FIELD's selection setup (0x1752) registers joy callbacks 0–10 with `0xFB`; 10 is the neutral slot (action count 10).
- **Polling.** Every second tick of its 50 ms mouse callback, FIELD runs `0xFF`, the held-level snapshot through the native input host, then `0x100`. `0x100` dispatches the held bits in ascending order, or the neutral slot when nothing is held (0x171B..0x1750).
- **Handler gate.** A handler acts only while local `0x2F5A` is 0:
  - actions 4, 5 and 7 then lock it, and the neutral callback (0x1B20) clears it;
  - directions 0–3 don't lock, so they repeat while held.
- **Input.** The driver (`FieldKeyDriver`) presses real virtual keys through `Sys4NativeDeviceInput` (`CaptureVirtualKeyLevels`). The native 00465F70 default bindings apply: Up/Right/Down/Left → actions 0/1/2/3, Enter → 4, Space → 5, Backspace → 6.
  - A key is held until FIELD's own `0x100` has run, then released, and the driver waits for the neutral dispatch.
  - A triggered edge or a raw action mask alone dispatches nothing, which was the failure in Explore1–3.
- **Cursor.** Arrows move a free map cursor (locals `0x2F77`/`0x2F78`). The focus entry `0x2F57` follows when the cursor lands on an entry. The geometric step (0x1B91, view update 0x1EEB..0x1FA3) scrolls `G4291`/`G4292` itself, so no drag is needed.
- **Learning.** Each direction's effect is learned from one press: here Right +x, Down +y, Left −x, and Up has no effect from the top row.

**Destination rule (0x483B).** Enter on a map entry calls 0x483B, which sets local `0x2F60`.
- **Movement mode 0** (`G428A & 0x1F00 == 0`, asserted): the cell's low nibble in the 27-wide map local `0x40CD` must be nonzero.
- **Cells.** Entry cells come from FIELD's own arrays: entry → `0x4B68[i]` → (`0x467F[k]`, `0x48F0[k]`). On-screen rectangles of rows clipped under the HUD are clamped, so the 523 rectangle geometry put the clipped entries one row off.
- **Range.** The enemy-adjacent entries are attack-range highlights, not reachable cells. The reachable cells were only (2,2) and (2,3).
- **Outcome.** The driver ranks reachable entries by distance to the nearest enemy and lets FIELD decide. Success means the actor's participant cell became the target. FIELD resets `0x2F60` after an accepted move, so that value alone doesn't signal a refusal; a refusal leaves the actor in place, as at (2,5) in Explore9–11.

**Result.** The actor moves from (2,1) to (2,3) (entry 24), with no `0x086` executed. Then, natively:
1. FIELD's SCJUMP raises the third scenario load at SYSTEM4 0x13E0: SC3000 (11685), prepared like SC2000/SC2500 with 0 refused, and runs it with LOOK.
2. CHECKCONTRACT, then the stage re-init MPINIT/STINIT/SETOBJ/SETSTAGEFLAG/CALCOCC.
3. The enemy phase: MVRTN, CALCSCOPE, ATSEEK, MVSEEK, SETMVWORK, SETROUTE and RTN_M001/M002/M005/M006.
4. STAGEROUND.
5. FIELD's controllable selection wait 0xC8@0x5284.

No battle has started yet: no enemy attacked in this phase. The route is bounded to 3,000 passes after the move.

**Harness change.** The route then exceeded the workspace host-clock journal bound of 100,000 observations. Manager, Edge, Held and WaitCompletion observations, which are per frame, dominate. `WorkspaceHostClockJournal.MaximumObservations` is now 4,000,000 (64 MiB in memory, about 36 MB serialized at most). It's a resource bound, not native timing. Save readers keep validating against the same constant, so existing format-5 journals still load. Run-length compression of repeated observations is the follow-up.

**Next.** Drive the next player turn the same way: select the actor, choose a reachable cell next to an enemy, then attack, until the first battle opens.

## 527 — keyboard player turns to the first battle (BTL.BIN entry)

Evidence: `Tools/Artifacts/CombatC3Animated/NativeFieldTurns527Manifest.json` (run `NativeFieldTurns527Acceptance2/`; the first attempt `NativeFieldTurns527Acceptance/` is retained as failed, its repeats differing only in the live host-clock journal size, 141,955 vs 141,960) (`Tools/Automation/Test-NativeFieldTurns527.ps1`, probe mode `--native-field-turns527`). Exploratory runs `NativeTurns527Explore1`–`29` are retained, including the failures; `Explore4` and `Explore20` were stopped (`STOPPED.txt`), and `Turn3Explore1` used a stale binary.

The 526 route continues, bounded to 60,000 passes after the last keyboard move. Every input goes through `Sys4NativeDeviceInput` virtual keys or `Sys4InputSnapshot` mouse state, and every choice is a test input that is recorded.

- **Turn start (actor selection).** A new turn is FIELD back at `0xC8@0x5284` after a STAGEROUND instruction ran since the last accepted move. With no unit selected, arrows move the focus between HUD entries.
  - **Space** (action 5, 0x1A8C) puts the focus on entry 0.
  - **Enter** (action 4, 0x24DF) selects unit `entry + 1`.
  - Each press waits until FIELD's handler lock `local 0x2F5A` is 0. A lock left by the previous Enter made the first Space a no-op in Explore2–3.
- **Moves.** The planner reads FIELD's live state: map entries `0x5338..`, cells through `0x4B68 → 0x467F/0x48F0`, mode-0 destination nibbles, and the participants. It ranks reachable entries by distance to the nearest enemy.
  - A move is accepted when the actor's participant cell becomes the target, after the move animation has settled. The settle check is bounded and runs before the lock guard.
  - An Enter on an attackable enemy cell instead calls SELACT (FIELD 0x3205: `40CD & 0xE` and `& 0x20100 == 0x20100`, target `G538C3`). That counts as an attack. In the accepted run the turn-4 confirm on enemy entry 31 is still recorded as an accepted move: once SELACT has selected the target, `G538C2` names it, so the settle check matched before the SELACT check. The attack evidence is SELACT and BTL in the script sequence.
- **Messages and menus:**
  - **MES.BIN** (`0xC8@0x1548`): Enter sets its dismiss flag `local 8` while its lock `local 7` is 0.
  - **SELBOMB** later menus (`0xC8@0x8C0`): the focus `local 0x3F9` is moved to command row 8 (type 0, as in turn 1), then Enter confirms while the lock `local 0x3FB` is 0. Taking type 1 instead ran REMOVECH and SC3500 and left no valid actor (Explore7–11). The mouse click stalled, because SELBOMB samples `0x12E` only after cursor movement.
- **Attack forecast (SELACT, `0xC8@0x58C`).**
  - SELACT polls its keyboard only while `local 0x3F3` is 0, which kept the keyboard Engage from working. So Engage is clicked on SELACT's own `0x12E` option 0: result `0x3F6`, count = last argument `local 1`, rectangles `local 6+4k`, offsets `0x196+k`/`0x1FA+k`.
  - The left release sets `0x3F8 = 0x3F6` and runs `0x4D3`. Option 0 sets bit 4 of `G428A` and the exit flag `local 0x3F5`.
- **BUNKI choices** (SC4000). The handler is re-armed for each new BUNKI wait once the previous one has been left.
  - BUNKI warps the cursor (`0x10A`) and runs `0x12E` only once the cursor leaves that point, so the driver nudges the cursor after its stage-0 mark.
  - The answer is row 0, except row 1 when the same `call-script 53` site asks again right after its previous round. SC4000 `0xCC3` loops on result 0 and continues to `0x1868` on result 1; 37 rounds looped before this rule.

**Result.** The actor moves (2,1) → (2,3) → (1,3) → (3,4), capturing the object at (1,3) on the way. Scenario loads SC2000, SC2500, SC3000, SC3500 and SC4000 are all prepared with 0 refused. Then SELACT with BTRTN/RTN_B003/CALCBTPARAM/CALCSUPPORT, the Engage, SC4000 with BUNKI/BUNKIMOVE, and **BTL.BIN**. `0x086` is never executed.

**Honest frontier.** The run stops at the BTL `0x1F9` image load at byte `0x3E0C` (literal resource 13363, slot 43, key `local 0xFEB`) with "Reached image source is not prepared". Battle-entry image preparation is the next milestone. BTL has 10 `0x1F9` and 6 `0x249` sites, most with table-derived sources.

**Supporting changes:**
- native `0x193` (see [NativeOpcodeEvidence](NativeOpcodeEvidence.md), C-019);
- the probe text planner now prepares `0x193` combinations and bank pointer assignments. FIELD → MES "… captured!" was unprepared before; there is a self-reference guard and a combination cap of 4096; 13,228 prepared strings;
- `0x087` cursor-owner correction in comments and evidence;
- SC4000 and BUNKI on-demand allocations: one per BUNKI opening (3 here). The route checks accept at least 1 in 527 mode only.

## 528 — the first battle to the FIELD return

Evidence: `Tools/Artifacts/CombatC3Animated/NativeBattle528Manifest.json` (run `NativeBattle528Acceptance2/` with `Tools/Automation/Test-NativeBattle528.ps1`). The first attempt, `NativeBattle528Acceptance/`, is retained as failed: its repeats differed only in clock-derived battle values (see *Live timing* below). Development runs are `NativeBattle528Explore2`–`Explore11`, and each is recorded in `Tools/Artifacts/Workflow/route-runs.jsonl`.

The 527 route continues from BTL.BIN entry into the battle and stops on purpose at the first FIELD selection wait (`0xC8@0x5284`) after the reward. The bound is 30,000 passes after BTL entry.

**Battle images (cold preparation).** Four sources are prepared ahead, all with key −1:
- the four literal BTL sites;
- the battlers, BTL `0x1F9@0x6AF8/0x6BA0` loading `0x538C4[unit][11..14]`. The SETCH/SETEN identity copies make master columns 11–14 of `0x2D3018`/`0x2B10BC` (stride 17) the only sources;
- column 9 (divided), from BTL `0x249@0x110C8`;
- column 15 (plain), from BTL `0x1F9@0x11E40`.

Each site's authored operands are checked before preparation.

**Battle movies.** BTL `0x1F8@0x10CB8` creates `local 0xB`, and `0x236@0x10D24` loads `0x3B6E2B[...]` into it.
- **Destination check.** The VM's 0x236 destination check now goes through `ISys4NativeDirectMovieRuntime.OwnsCanonicalDestination`, which is the same rule the modal path uses. Before, it accepted only the raw `Sys4PreparedBattleMovieRuntime`, and the route installs the `WorkspaceMovieJournal` wrapper, which gave "Movie destination surface is absent".
- **Sources.** The movie sources are the BTANINIT current-unit families (`Sys4BattleMovieCatalog.CurrentUnitSources`, the legacy Load-Data preparation). They are prepared once when BTL's first instruction is about to run, one source at a time: 13412/13419 at 304², and 13421/13422/13441/13442/13445/13446 at 368². This is the same list as the legacy checkpoint route.
  - Preparing all sources at once (16 helper bridges) failed the bridges' 10 s first-frame deadline (Explore4).

**Movie host work.** A Run that is waiting for the helper's acknowledgment makes the VM yield `movie-host-work` with no instruction executed.
- Native Run blocks the host before its next script or frame pass. So the probe waits in wall time, bounded at 10 s per streak: no frame is presented, the owned clock does not advance, and the pass does not count as a route pass.
- Spinning frames instead (Explore5–7) ran the owned clock 184 s ahead in 31 ms of wall time, and the first movie never started.

**Result.** With the wait in place, the battle runs:
- 9 battle `0x236` movies, all reaching EOF (11 loads and EOFs including the 2 opening movies), matching the legacy oracle's nine;
- BTL, then REWARD.BIN. Its result wait `0xC8@0x344` (until `local 0x264`) is dismissed by Enter (action 4, callback `0x2D6`) while its lock `local 0x269` is 0, with no option hovered (`0x267 < 0`);
- ADDEXP/ADDITEM, SC4500 (the sixth scenario load, 0 refused), and FIELD back at its selection wait.

The scripts executed after BTL entry are recorded in `fieldReturn.scripts`.

**Live timing.** The battle movies run on the live movie backend, so the number of battle passes varies between repeats (2022 vs 2030 in the failed attempt). The owned clock also enters the battle 2 ms apart, inherited from the opening's real-time movie clock.
- The acceptance comparison excludes exactly these clock-derived fields and reports them in `live-timing-repeats.json`: the battle samples, `fieldReturn.n`/`afterBattle`, the REWARD event pass numbers, and the live clock journal size. Everything else must be byte-identical.
- This is the open "Default-vs-SystemClock cadence" item for the movie runtime ([LegacyCanonicalReuseAudit](LegacyCanonicalReuseAudit.md)). It is not native timing evidence, and C3 gates 2 and 6 stay open.

**Limits.**
- This is a headless probe: there are no Unity or player frames for the battle, and no pixel, timing or audio parity.
- Battle visual phases (pre-hit battlers, Crossed Swords, entrances, the Attack Order, HP-bar animation) have not been compared with the native video.
- The post-route ADV synthetic fixtures are skipped in this mode, because the VM ends inside the route state; the 523 regression runs them on the same binary.

**Supporting changes:**
- 0x192 stores progress 5 before resolving its operands (C-019, `codex-response-32c37472`), with two synthetic checks (the 12 checks of `--native-concat193`);
- text preparation is sped up without changing what it prepares (see [DevelopmentTestWorkflow](DevelopmentTestWorkflow.md)).
