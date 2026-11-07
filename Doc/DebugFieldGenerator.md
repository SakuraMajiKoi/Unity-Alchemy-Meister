# Generated Debug Field Map — plan and foundation

User decision (2026-10-20, after 668B): the two authored debug maps are not enough. Stage 451 (`DEBUGMAP`) is an ordinary story stage with everything unlocked. Stage 301 (`DEBUGMAP2`) needs the APPEND01 expansion. Together they cover 21 of the 44 FIELD object kinds ([DebugFieldMapAppends668](DebugFieldMapAppends668.md)).

A new, entirely generated debug field map replaces them as the test bed. It will successively implement and test every FIELD feature, appends and expansions included. The map is described by a YAML file and built by a script, which can also randomize it when configured to. A new `.cmd` must use the YAML and the script to build the map, then load the game with it.

This document is the plan and the foundation. It lists:
- the decisions;
- the generator design;
- the milestones;
- an inventory of all code that can run on a FIELD map, with short natural descriptions.

The inventory is also meant to help build genuinely new field maps later. The editor built here is deliberately simple and primitive.

## Decisions and rules

| Rule | Source |
|---|---|
| The generated map is development/mod content. It is opt-in, never part of default startup, and saving stays disabled. | user 2026-10-20; workspace policy |
| A `.cmd` launcher runs the generator from a YAML file, then starts the game with the generated map. | user |
| The script refuses unknown parameters **and unknown values**. `random` picks only among the values the script knows. Example: if only `sand` and `grassland` backgrounds are known, `random` picks one of them and `sea` is refused. | user |
| First goal: an area of maximum size with just one spawn gate, loaded with all characters at maximum level, maximum stats and all items. | user |
| Every value written into the generated map has evidence: authored data, native evidence or a documented generator choice. Nothing is guessed. A generator choice is labelled as such. | workspace policy |
| Generated files are written to git-ignored local folders and are never committed or redistributed. They are derived at build time from the user's own installation: generated scripts plus authored stage data (map grid, texture IDs, objective texts, object rows) copied from one template stage. Copied strings stay opaque bytes and are never decoded for display. (Corrected 669B: the first version said no original bytes are copied; template stages need the authored grid, which no resource ID can reference.) | workspace policy (reference data stays out of tracked folders) |
| Protected-content quarantine applies unchanged. The map never schedules registered scenes. | workspace policy |

## Architecture

```
Play Debug Field Map (Generated).cmd
  -> Tools/DebugField/debugfield.py --config Tools/DebugField/debugfield.yaml [--set key=value ...] [--seed N]
       1. strictyaml.parse          (subset reader; refuses unsupported YAML)
       2. schema validation          (unknown keys/values refused; `random` resolved from known values with the seed)
       3. resolved spec + manifest   (every choice, the seed, input hashes)
       4. assemble scripts           (sys4codec; generated SYS4 bytecode)
       5. appendpack.pack            (generated append namespace N: $N$AUTORUN ... -> APPEND0N.AAI/.ALF)
       6. DEBUGMAP.BIN override      (generated debug entry script)
  -> development player --canonical-field-development --canonical-field-debug-map --canonical-debug-field-layer <dir>
       TITLE debug branch "Dungeon" (665 redirect) -> generated DEBUGMAP -> FIELD -> generated stage
```

**Why a generated append namespace.** Expansions add stages exactly this way:
- INIT2's native `0x143` runs `$N$AUTORUN` for every mounted namespace.
- The autorun registers catalog rows (`$N$STINIT2`).
- It also fills the per-namespace script tables, for example `3D42E0[N]` = `$N$STINIT` and `3D42C0[N]` = `$N$MPINIT`.
- FIELD walks those tables for namespaces 0..31.

The generated stage therefore runs through the same native paths as APPEND01–03. No authored file is patched, and expansion behaviour is exercised by construction.

- **Namespace:** the first free slot is 4 (1–3 are the shipped appends). FIELD's table walk limits it to 4..31; values outside that range are refused.
- **Debug entry:** the generated `DEBUGMAP.BIN` sits in a mod layer and overrides by name. Through the 665 redirect it becomes the "Dungeon" debug branch. It recruits the roster, sets levels, stats and items, and selects the generated labyrinth and floor.

## Foundation status

| Piece | Status | Proof |
|---|---|---|
| SYS4 codec (`Tools/DebugField/sys4codec.py`) | **done** | `roundtrip_test.py`: all **1,265** SYS4 `.BIN` copies in `Doc/Readable_BIN_Files` re-encode byte-identically (`Tools/Artifacts/DebugField669/roundtrip-F`). |
| Opcode arity table (`sys4-opcode-catalog.json`) | **done** | Exported from the port's `Sys4StartupOpcodeCatalog` (probe `--opcode-catalog669`, 281 opcodes) and proven by the same round-trip. |
| Append packer (`appendpack.py`) | **done** | `appendpack_test.py` reads the shipped APPEND01–03 (961/362/1,239 entries) and writes a synthetic layer. Probe `--appendpack669` mounts it beside the built-in appends and resolves every entry by namespaced ID and by name through the port's own `Sys4AppendMount`/`LegacyGameVfs` (`Tools/Artifacts/DebugField669/appendpack-B`). |
| Effective game files (`gamefiles.py`) | **done** (669B) | Port precedence below Mods: `patch/` → loose → archive (`SYS4INI`/`APPENDnn.AAI`). Archive reads equal the Readable reference copies (MPINIT, `$1$MPINIT`, DEBUGMAP SHA-256). |
| Strict YAML reader (`strictyaml.py`) | **done** | `strictyaml_test.py`: one accepted document and 17 refusal classes. |
| SYS4 assembler (`sys4asm.py`: labels, branches, data, footer tables) | **done** | `asm_test.py` (`Tools/Artifacts/DebugField669/asm-B`): every canonical-layout corpus script reassembles byte-identically from labels (**429**), including `DEBUGMAP.BIN`. The other 836 differ only by authored duplicate strings or larger string slots, which are layout freedoms. |
| Player option `--canonical-debug-field-layer <dir>` | **done** (669B) | Mounts `<dir>/Append/*.AAI` (exactly one namespace in 4..31) and `<dir>/Mods` above the 668 append VFS (`Sys4CanonicalDebugFieldEntry.GeneratedLayers`, shared by player and probe). |
| Generated debug entry variant | **done** (669B) | `Variant.Generated`: same TITLE checks as Dungeon; labyrinth/floor come from `<layer>/layer.txt`, whose `debugmapSha256` must match the mounted `Mods/DEBUGMAP.BIN` (unknown keys refused). |
| Generator `debugfield.py`, `build.py`, `templates.py`, `gamefiles.py` and `debugfield.yaml` | **milestone 1 done** (669B) | `debugfield_test.py` (16 checks, `Tools/Artifacts/DebugField669/gentest-A`): unknown keys, values, arguments and `--set` values refused; `random` draws only known backgrounds of the chosen size; two builds with seed 7 are byte-identical. Probe `--debugfield669` (17 checks, `layer-A`) runs the generated layer headless. |
| Launcher `Play Debug Field Map (Generated).cmd` | **done** (669B) | `Tools/Automation/Launch-DebugFieldGenerated669.py`: runs the generator into a fresh `Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-*` folder (any `--seed`/`--set` pass through; a refusal launches nothing), then the verified 669B player. `--check-only` validates without building or launching. |

**Format facts recorded while building the foundation:**
- **String slots:** a string is its bytes XOR 0xFF, followed by a 0xFF terminator and 0xFF padding to a word boundary. Authored slot sizes vary: 175,752 of 198,755 strings use the minimal slot, and the rest are larger. Readers stop at the terminator, so generated strings use the minimal slot.
- **AAI entry field 0x44:** not the table position (APPEND01 restarts it at entry 71). Its native meaning is unknown. The port ignores it, and the packer writes the table position.
- **AAI header:** `S4AC433 `, then a 0x100-byte title, the namespace at 0x108, and the (expanded, expanded, compressed) triple at 0x10C. The LZSS data follows (literals-only output is valid). The ALF is a raw concatenation with no header.

## Milestone 1: maximum area, one spawn gate, maximal roster and items

**Evidence so far:**
- **Map size.** MPINIT selects a block by labyrinth and floor. It writes width `G[4287]` and height `G[4288]` in map units, and terrain rows into the 53-stride grid `G[37C4 + row·53]` (`G[378E] = 53·53`); one unit is 2×2 cells, as in stage 2-1 (4×9 with 18 rows of 8 cells).
  - **Largest authored map:** 25×25, stage 35 (labyrinth 2, floor 35, "Guild Test Area"). Next come 23×25 (stage 38), 23×23 (stage 33) and 25×21 (stage 37).
  - **Appends:** at most 20×19 / 20×25 / 17×25.
  - **Plan:** `size: max` means 25×25, the authored maximum. The 53-cell grid would allow 26 units only if no border is required; that stays unproven, and 26 is not offered until proven.
- **Map textures.** SETMAPTEX loads `G[140414]`/`G[140415]` into slots 62/63 and literals 13360/17566 into slots 64/65. It loads layers `G[140432+i]` (i = 1..19) into slot 82+i; a negative value selects the alternate table `G[2A3629]`. Stage 35 sets 13339/13340 and layer 1 = 17320; stage 451 sets `SO011N`/`SO012N` plus `MP451A/D/N`.
  - **Plan:** `background` values are authored texture sets of maps with the same dimensions, so the 25×25 maps for `size: max`. How DRAWMAP and RENDERMAP compose SO and MP layers, and which terrain codes the MPINIT rows need, is research item R1.
- **Objects.** Kind is `G[1404AA+slot]` (CHECKOBJ), and names are `GStr[28C3+kind]` (OBINIT). "Deployment Gate" is kinds 2–4, and "Home Base" is kind 1. Whether a stage requires a Home Base (for example for control or defeat conditions) is research item R2.
- **Roster and items.** `DEBUGMAP` already recruits every unit with a unit-table entry (`UNITECH`), sets weapon skill level `G[7E1A1][i]=6` and adds every named item (500 when the stock column is > 1, otherwise 1). Level, experience and stat storage and their authored caps are research item R3; the inventory below records the subagent's findings.

### Research results (669B)

User reference (2026-10-20, from play experience): natural level cap 99; HP grows to 500 and the other stats to 100, but items can exceed those growth caps; displays cap at 999 for many values and 99 for some; a Home Base is probably required (its loss is a defeat condition). Each point below is checked against the effective scripts.

**R3, levels and stats: closed.**

| Fact | Evidence (effective bytes) |
|---|---|
| Roster index `i` maps to template `t = G[2B6A94][i]` when non-zero, otherwise `i`; `t ≥ 100` is refused | `UNITECH` words 0x2A–0x47 and 0x6D–0x82; `ADDEXP` words 0x0C–0x29 |
| Level `G[6432D][t]`, experience `G[64391][t]` (0..99; 100 levels up and resets to 0), weapon skill level `G[7E1A1][t]` with experience `G[7E205][t]` (up to level 6; thresholds `G[3B2B60]`) | `ADDEXP` (`patch/ADDEXP.BIN`, SHA-256 `23bb6ac1…`) words 0x1AE–0x209, 0x39C–0x3C4, 0x46B–0x525 |
| **Level cap** `G[2BDFC4][t]`: level-ups happen only while level < cap. `EBINIT` writes 311 literal caps: 307 × 99, plus 60 (template 6), 55 (73) and 50 (70, 72). Expansion `$n$EBINIT` scripts change some caps: the 669B run shows 45 for templates 10, 17 and 18 | `ADDEXP` 0xC0–0xE3 and 0x184–0x1A7; `patch/EBINIT.bin` |
| Stats `G[64715][t][14]`, growth accumulators `G[65205][t][14]`, growth rates `G[2C222C][t][14]` (each `ADDEXP` level adds `(accumulator + rate) / 100`, keeps the remainder, and may add 1 more when a draw from the 20-entry table `G[4F9DC]` falls below the scaled remainder) | `ADDEXP` 0x247–0x399 |
| **Growth cap** per stat: `G[64C8D][t][c]` when non-zero, otherwise the default row `G[2A2DA7][0][c]` = 100 for every stat and **500 for column 10 (HP)** — exactly the user's figures | `ADDEXP` 0x33B–0x399; `INIT2` (both `patch/INIT2.bin` and base) `copy-local-array 2A2DA7` |
| **Effective clamp** after equipment/revision: row `G[2A2DA7][1][c]` = 200, HP 500, columns 11–12 = 100; lower bound `G[2A2DC3][c]` (−99 for columns 0–1, 1 for columns 8 and 10) | `CALCREVISE` 0x744–0x7D2; `INIT2` arrays at `2A2DB5`/`2A2DC3` |
| **Recruit at a level:** `UNITECH` takes a target level `G[2D2832][k]`. When it is above the template's base level it adds `rate × 2 × Δlevel / 100` per stat (carry kept), clamps to the default growth cap and runs `CALCCC` (class-change check) | `UNITECH` 0x4C–0x5F and 0x2AF–0x3B1 |

So "maximum level" is each character's own authored cap, not a flat 99. The generator offers:
- `party.level: max`: the recruit target level is `G[2BDFC4][t]`, through the authored `UNITECH` path (stats grow natively and class changes are checked);
- `party.stats: max`: every stat is then set to its growth cap (`64C8D` override or the default row). This is a debug write; it is the value natural growth converges to, never above it. Item boosts beyond the cap are not applied.

**R2, the stage block: partly closed.**
- Every base STINIT block is straight-line data: `eq L0, G[378B], id` + `jcc` + writes (`mov`, `copy-local-array`, `set-string`, `sub`) + `jmp end`. All 181 base blocks parse this way, so a block can be copied whole.
- Object slot 1 holds the Home Base (kind 1) in 102 of 181 base stages; the others have no slot 1 or a different kind there. Stage 1's own defeat text names the Home Base, and the user remembers no stage without one, so the generated stage keeps one Home Base.
- **Header, verified in `FIELD`:** `140422` selects the Home Base **defeat** check (0xA888; modes 1–3 over kind-1 objects, their weight column `1404DC` and the occupancy table `43655[stage][slot]`; 0 skips it). `140423` names a story flag whose value 1 means defeat (0xA9AE). Victory: when `14041D`, `140420` and `140421` are all 0, FIELD returns before any victory test (0xA9E0); `140421` names a victory flag (0xACEC). `140417` is the stage BGM; `140414`/`140415` SETMAPTEX slots; `140416` a DRAWMAP operand; `140428`/`14042A`/`14042B` have no reader in any listing.
- **Generated stage policy:** copy the template's textures, layers, BGM, `140419`, `14041A`/`14041B` (turn figures), `14041C` and `140431`; write 0 to `14041D..140423` (no victory, no defeat: a sandbox); keep the Home Base row (slot 1) and the first Deployment Gate row (moved to slot 2); drop every other object and all enemy records; replace the objective texts with one generated description. Turning the Home Base defeat on waits for the occupancy table `43655` (objectives milestone).

**R1, background and map: closed by template stages.**
- `MPINIT` blocks are straight-line too: `eq 428E, labyrinth` + `eq 428F, floor` + `and` + `jcc` + width, height and one 2W-cell row per `copy-local-array` + `jmp end`. Every block in the base and APPEND01–03 parses.
- A `background` is therefore an authored template stage. The generator copies its grid, its texture IDs (`140414`/`140415`/`140433`…) and its objective texts unchanged, so the picture always matches the terrain. Synthesizing new terrain would need the terrain codes (later milestone).
- `size: max` = 25×25, and only stage 35 (labyrinth 2, floor 35) has that size, so `background: random` currently has one candidate (`stage-035`). Smaller authored sizes (23×25 stage 38, 23×23 stage 33, 25×21 stage 37) can be added as further sizes.

**Generated identity.**
- Stage ID **990**: unused by base and APPEND01–03 `STINIT`/`STINIT2` (ids 980–999 are all free).
- Labyrinth: the template's own labyrinth, because `FIELD` indexes the per-labyrinth visit table `G[F703B][labyrinth]`, which a new labyrinth number could overrun. Floor **99**: unused in labyrinth 2; the only floor-range tests (`FIELD`, `DRAWCHP`) cover floors 59–61.
- The catalog row writes labyrinth, floor and name. The three other columns every stage writes (`140D4C`, `147E94`, `14CCB4`) are read only by `SELSTAGE` (town stage select) and are copied from the template. Template columns that hold event or scenario IDs are not copied, so no story event is bound to stage 990.
- `$4$AUTORUN` calls `$4$STINIT2` and fills rows 18 and 19 only. `FIELD` skips a namespace whose row is 0 (`FIELD` 0x4F4–0x524), so the other rows stay empty. The installed-append mask `G[3D401F]` is not set: only `GAMESTART`, `GAMECLEAR`, `SAVE` and `ALLMAP` read it, and namespace 4 is not an official expansion.

**YAML schema v1 (milestone 1):**

```yaml
version: 1
seed: random            # or an integer; the resolved seed is written to the manifest
map:
  size: max             # max (= 25x25, authored maximum); explicit sizes are added only with evidence
  background: random    # an authored template stage of the chosen size (stage-035); unknown names are refused
  gate: template        # the template stage's first Deployment Gate row (a centre gate needs passability evidence)
party:
  units: all            # all units with a unit-table entry (DEBUGMAP recipe)
  level: max            # each unit's natural cap G[2BDFC4][t] via UNITECH | template
  stats: max            # growth caps (100, HP 500) | natural
items: all              # every named item (DEBUGMAP recipe)
enemies: template       # template | none (669E)
appends: all            # built-in APPEND01..03 mounted (668), generated namespace 4
```

**669B result (milestone 1 delivered).**
- Build `ClaudeFieldDevelopment669B` (guarded Unity build, PASS). In-player diagnostic `ClaudeDebugFieldGen669B`: PARTY_READY in 60 s, `CANONICAL_VFS … mounted=1,2,3,4`, `field-idle stage=990 labyrinth=2 floor=99 money=100000`.
- **Recorded globals:** all 44 recruited units have level = own cap (99, or 45 for three expansion-capped templates), all 14 stats = growth cap (HP 500), weapon skill 6. Objects: Home Base (13,2) and Deployment Gate kind 4 (13,19) only; conditions `41D..423` = 0.
- **Frame** `debug-field-ready.png` (SHA-256 `2f28d415…`, inspected once): stage 35's room layout on the generated floor, Home Base tent in the top room, minimap of the whole 25×25 map, FIELD controls, turn counter 1/100.
- **Headless** `--debugfield669` (17 checks): the real 0x143 autorun queue runs namespaces 1–4; stage 990 is registered; FIELD-order base+generated MPINIT/STINIT reproduce stage 35's grid in all 2,650 cells; textures/BGM match; objects and conditions as above; ordinal 17742 resolves to the generated DEBUGMAP; the entry contract accepts it.
- **Regressions on the same binary:** authored Dungeon (stage 451) and Shina (stage 301) PARTY_READY; `--debug-field665` 14 checks; `--append668` 23 checks; assembler corpus unchanged (429 identical).
- **Limits:** the area is the authored stage-35 layout (rooms and corridors), not one open field; synthesizing terrain needs the terrain codes. The turn counter shows the template's figure (100); whether STAGEROUND enforces it with no conditions set is not yet observed. Items use the authored DEBUGMAP rule; the Info/Items list was not inspected in this run.
- **Delegation:** the stage-header consumer search went to `native-reviewer` (`claude-haiku-5-5`). Its win/lose reading was corrected by the primary: `FIELD` 0xA888 is the **defeat** check (developer comment "Home Base captured"), and victory is 0xA9E0/0xACEC. Its claim that 14041A/14041B are only record bounds is superseded: stage 1's own texts name them as turn figures (30/40), and the frame shows 100 for stage 35's value. The reviewer reported one incident: a search scoped to `Doc/` traversed `Doc/Darkshade` paths (killed, output unread).

**669C: room decorations (user report: the temple rooms should show stairs).**
- **Cause:** room pictures are not part of the stage block. `HAINIT` (INIT2 word 0x33, and `$n$HAINIT` from each autorun) fills a 1,000-record table: picture `2A4193+i`, labyrinth `2A457B+i`, floor `2A4963+i`, position `2A4D4B`/`2A5133`, and two 2-wide flag columns (`2A551B`: shown only if the flag is set; `2A5CEB`: hidden if it is set). `SETROOM` (called by `RENDERMAP`) binds each record whose labyrinth/floor match to the room containing its position; `SETHALLTEX` loads its picture into slot 72+k (`0x1F9`@0x2B0, key −1); `DRAWMAP` draws it. Floor 99 had no records, so the corner temples (grid code 10 around a cross of floor code 2) were drawn without their picture.
- **Generator:** `$4$HAINIT` (entry 4, called by `$4$AUTORUN`) copies every record of the template floor (stage 35: records 42–48 `TP042`, the temple with stairs; 83/84 `TP083`/`TP084` switched by flag 4852) to indices 900+ with floor 99. Base and APPEND01–03 use indices 2–177. The four Home Base placement banks (`140CC0`/`140CCA`/`140CD4`/`140CDE`, read by FIELD and ORGANIZE) are now copied too.
- **Port gap found (failure 669C, registry `9d28d278…`):** the first run with decorations stopped on `Reached image source is not prepared: resource=15673`. `Sys4CanonicalMapImages` never planned `SETHALLTEX` sources; stages 451 and 301 have no decorations on their floors. Fix: literal writes into `2A4193..+1000` are prepared like map textures, behind a structural check of the `SETHALLTEX` load site. Base setup: map facts 803 → 868 (+30.5 Mpx); strings and every other digest field unchanged (`Tools/Artifacts/Setup669C/base`).
- **Proof:** probe `--debugfield669` 20 checks on `gen-C` (nine records keep picture, position and flags; placement spots match). Build `ClaudeFieldDevelopment669C`; `ClaudeDebugFieldGen669D` PARTY_READY, `field-idle stage=990`; recorded globals show seven rooms bound (temples and side rooms → slot 72, centre → `TP083` slot 73; none were bound in 669B). Frame `a3f3918d…`: the neighbouring rooms at both edges now carry the picture; the temple rooms are outside the arrival view, so their full look is a user check. Regressions on 669C: Dungeon 451 and Shina 301 PARTY_READY; `--debug-field665`, `--append668`, generator tests pass.

**669E: enemies (`enemies: none | template`, default `template`).**
- **Evidence:** stage records 1–30 (`14095A..140CBF`, [StageSpawnRecordSchema](<Game Systems/Tables/StageSpawnRecordSchema.md>)). Stage 35 writes 25: records 1–13 carry positions (`14095A`/`140978`) and templates (555, 996, 957…, levels 90–99) — placed enemies; records 14–25 name owner slots 12–23 (`140996`, the twelve Monster Portals) with weight 1 — portal spawns.
- **Generator:** `template` copies all 263 record writes verbatim and keeps the objects they own. Kept objects now stay at their **authored slots** (Home Base 1, gate 3, portals 12–23), because records and the occupancy table address slots; the gate is no longer moved to slot 2.
- **Proof:** `--debugfield669` 21 checks on `gen-D` (record storage equals stage 35's in every cell; kept rows equal the template at the same slots). In-player `ClaudeDebugFieldGen669E` on build 669C (player code unchanged): PARTY_READY, 26 active participants (Wilfred, 25 enemies on side 2 with the record templates); frame: the six outer rooms red (enemy-held), control bar split.
- **Retention slip:** the output folder of one failed headless attempt (`layer-D`, stale test expectations after the slot change) was deleted instead of kept; its rerun is `layer-D2`.

**669F: user-found battle stops on the generated map.**
- **Long-range enemy attack (failure 669F1, `06acf181…`; corrects 668D's attribution):** battle-entry preparation sent a `BTANINIT` frame-sheet family to the MPEG movie bridge (`Unexpected bounded MPEG fixture`). Column `3B6E31` is the animation kind: 0 = MPG movie (227 base families, BTL `0x236`), 1/2 = AGF frame sheet (10 base families, all kind 2: grid `3B6E49`×`3B6E4F`, frames `3B6E55`, duration ms `3B6E5B`), loaded by `0x249` (kind 1 key `0xFF00`, kind 2 key −1, effective BTL `8687a3d9…` bytes 0x10B44/0x10BA4) and played by `0x239`; BTL's own preparation loop (0xF3B4) prepares kind 0 only. Fix: `Sys4BattleMovieCatalog` keeps kind 0 as movie sources and lists the others as image sources; the planner prepares kind-2 sheets divided with key −1 behind a structural check (kind 1 fails closed: none authored).
- **Area attack (failure 669F2, `4d5acf86…`):** FIELD `0x1F9`@0x18ED8 loads the skill's area pattern `G[3B1680+skill]` (skill 774 → `MA774`) into slot 42; the planner had no source. Fix: literal writes into `3B1680..+1000` (SKINIT/`$n$SKINIT`, 20 images) are prepared behind a structural check.
- **Preparation:** base map facts 868 → 883, battle facts 562 → 572; with appends 1,041/656, nothing append-unprepared; strings digest unchanged (`Tools/Artifacts/Setup669F`). A first attempt used the base BTL's offsets and failed closed (the effective BTL is the ENG_Patched version, shifted by 0xAC).
- **Proof scope:** build `ClaudeFieldDevelopment669F`; generated map, Dungeon and Shina reach FIELD; `--debugfield669`, `--debug-field665`, `--append668` pass. No in-player driver has yet reached a long-range attack or an area attack, so both fixes await the user check.
- **Movement-square overlay (668E), narrowed (669G/H, diagnostic builds only):**
  - **Native draws (effective FIELD):** per reachable cell, the blue fill on layer 37000+cell from texture 64 (`SO009`, English patch BMP) at (858,501) 100×100 (byte 0x2D118), and the "Move" label on layer 42000+cell at (939,365) 100×25, 75 px lower (0x2D178). The hover bracket is drawn at 0x30CC4 from (964,392) 100×100. Ranges are allocated at 0x2D440–0x2D48C (`0x1F7`: 37000/1000, 42000/2000). The world view covers layers 1–49999 (`0x229`@0x3154C).
  - **Port evidence (`ClaudeDebugMapInput669H`):** native record dump at the dragging capture shows 7 fill records (37126…) and 7 label records (42126…), identical except the source rectangle and the destination Y (+75). Same texture, flags and colour; both active (`word0 & 0x10001 == 1`); the whole registry is drawn each frame. In the frame, the label strips are absent.
  - **Eliminated:** layer-ID gates, view range, record shape, source alpha (label region opaque), divided-source splitting at x=1024, depth test (sprites draw with Z disabled), and source clipping (only trims).
  - **Open:** the final per-record draw in `Sys4PreparedRecordRasterHost` (prepared rectangle/ARGB from composition, position adjustment, sink child draws). Next: instrument that path for the label records in one diagnostic run.
  - The reviewer (`native-reviewer`, `claude-haiku-5-5`) located the plumbing; its leading hypothesis (submit-only `0x230`/`0x231`) does not apply to these draws, which are plain `0x1FB` records.
- **Resolved (670A, failure registry 427):**
  - The label records drew correctly, but from an empty region. The port resolved `patch/SO009.AGF.aroduc` (2011), whose label region (939,365)–(1039,390) is blank (21 of 2,500 pixels have alpha) and whose fill is flat. Native draws from `patch/SO009.AGF` (2012), which holds 移動 and the gradient fill, as the user's screenshot shows.
  - Native `age.exe`/`agerc.dll` contain no `aroduc` name, so the engine never opens `*.aroduc` files. The VFS tier was removed (user decision; [VfsAndPrologue §670](VfsAndPrologue.md)).
  - The hover bracket (record 47000, from (964,392)) already draws: the `ClaudeDebugMapInput669W` hover capture shows it.
  - Proof: build `ClaudeFieldDevelopment670A`; the `ClaudeDebugMapInput670A` dragging capture (`abf5272e…`) shows 移動 on every movement square and the gradient fills; `--mod-system` passes (48 checks).

**669I: second round of user-found battle stops (user confirmed the area attack works; with animations off the long-range attack completes).** Effective BTL `8687a3d9…` offsets.
- **Melee, suspected critical cut-in (failure 669I1, registry 422):** BTL `0x236`@0x1115C/0x12354 loads `V[FDB/FE3 + G[53D10 + G[F29C8 + G[3B2BAD]]]]` into slot 44 (512×200, `0x1F8`@0x110E4) / slot 45 (512×288, `0x1F8`@0x122DC). The tables are BTL prologue literals (FDB.. = 13346..13353, FE3.. = 13353..13359), outside BTANINIT. `Sys4BattleMovieCatalog` now finds both sites structurally and plans both participants' entries at BTL entry; unwritten globals read 0 as in the VM.
- **After the first long-range hit (669I2, registry 423):** the battler-image change routine (0xC318, side loop D < 2) composites through `0x223`@0xCC8C into slot 0x2D + D; 004862B0 re-creates an empty slot from reference slot 36 (1024×576 kind 2). The map-image planner now prepares one kind-2 occurrence per slot 45/46 with its queued composite destination (released at 0xCEF8/0xCF04 and recycled).
- **Before the first hit, movie started (669I3, registry 424):** BTANINIT fills its six slots from row `G[3B3B61]`, which BTL chooses at run time (`3B06E0`+skill from F29D6/F29D7/FC5/V16, literal row 0x21). The entry planner only covered appearance rows and F29CA/B skill rows. BTANINIT's own entry instruction is now observed (same managed-path mechanism as BTL's entry): its live row's sources are admitted and awaited under the battle deadline before the slot columns are written. Families also include the mounted `$n$BTANINIT` scripts (BTL calls every `3D41A0` dispatch entry), closing the earlier append gap.
- **Proof scope:** build `ClaudeFieldDevelopment669I` (assembly `5393bca6…`); generated map (`ClaudeDebugFieldGen669I`) and Dungeon 451 (`ClaudeDebugMap669I`) PARTY_READY, so the new planner checks hold at setup; probe `--debugfield669` 24 checks (`layer-I`: two cut-in sites, both participants' table entries, row 25 column 5 → family 901 → 13627 280×352). No in-player battle driver exists, so the three battle paths are a user check. A row wait can still pause the battle while a source prepares (bounded by the battle deadline, recorded in `RowPreparations`); a slot 45/46 that holds a family surface at the crossfade would need that surface's size and still fails closed.

**669J: user confirmed long-range combat and critical-hit animations (669I).** New stall at or just before enemy defeat (failure 669J, registry 425): `Reached image source is not prepared: resource=14785`. BTL `0x12C`@0x11820 reads unit-row column 10 and `0x249`@0x11868 loads it divided into slot 43 with key −1 (0x51@0x1184C), only when column 10 is non-zero (0x116C4/0x116F0); the planner comment had attributed 0x11868 to column 9. EBINIT writes 14785 into enemy master row 60 column 10. The planner now prepares master columns 9 and 10. Proof: build `ClaudeFieldDevelopment669J` (assembly `c13aac4b…`); generated map and Dungeon PARTY_READY; `--setup668-appends` battle facts 656 → 711, nothing append-unprepared (`setup-appends-J`). Later defeat steps (experience, drops) were not reached in any log yet; they remain a user check.
- **Combat speed (user request, 2026-10-21):** combat must reach at least 30 FPS soon. The development player has no per-frame journal, and the ledger holds no in-battle frame rows for this profile. The next step is measurement before any change.

**669K: user confirmed defeat, rewards and item drops (669J); frame journal for combat speed.**
- **Edge case to check later (user, 2026-10-21):** an item drop that would exceed the 999 cap is converted into money in the original. The debug roster holds 500 of each item, so a drop only went to 501. Check it with a generator option that starts items near 999 (for example `items.count: 999`), then compare the result against the original.
- **Frame journal (development only, opt-in `--canonical-frame-journal <file>`, `Sys4CanonicalFrameJournal`):** one TSV row per host Update.
  - Columns: time; interval since the previous Update's end (the full Unity frame including render, GUI blit and present); Update/VM/presentation ms; presentation gate; tick status; active script id/name; stop offset/label; executed instructions; user period.
  - `frame-journal.summary.txt` is rewritten every 10 s and at quit. It holds per-script update counts, p50/p95/max interval, counts over 16.67 ms and 33 ms, and mean VM/presentation ms for the user period only. Rows flush every second, so a killed process keeps them.
  - The generated-map launcher and the `debugfieldgen` diagnostic pass it. Measurement only: no VM, input, clock or presentation effect, and not native timing acceptance.
  - The `presented` column counts presentation-gate passes, not distinct game frames.
- **Proof:** build `ClaudeFieldDevelopment669K` (assembly `36435e42…`); `ClaudeDebugFieldGen669K` PARTY_READY with 3,911 journal rows (1,900 setup, 2,011 user period). The hidden diagnostic does not render, so its intervals (~0.06 ms) are not frame rates; combat figures need a windowed session.

**669L-O: combat speed and battle entry (user session on 669K; user rule: no visible delays like the original, optimize only the VM or the VM-to-native boundary).**
- **Measured (journal, windowed user session `DebugFieldGeneratedUser669-20261021-065308`):**
  - FIELD typical frame 33 ms, BTL 16.7 ms, but drawn frames of both present in 29-36 ms.
  - The first battle entry was one 30.2 s Update inside BTL's first instruction (a later one 8.8 s).
  - Ledger FB-036..038.
- **Presentation split (669L-N, hidden diagnostic, ENTERMAP map frame):**
  - 1,892 active records, 1,890 sprites, 177 native flushes.
  - Managed per-record draw 24 ms: composition 6.9, matrix/position 5.1, sprite transform 6.7, fill 0.7, flush 1.7.
  - Native draws 1.6 ms, readback+upload 3.9-4.7 ms, native Present 0.09 ms.
  - The cost is the port's exact-float managed path under Mono (~12.5 us per record), not refresh waits. The journal now also records raster operations, range-pass phases, record counts and per-record stages.
- **Battle entry (669O):**
  - BTL entry used to wait for every map unit's BTANINIT families: 24 sources with two helper-bridge leases each on the generated map, competing with the FIELD map-effect sources.
  - Native BTL loads only its BTANINIT row and its two cut-ins. Entry now only moves those candidates to the front of the background queue; the exact waits happen where native loads (BTANINIT row since 669I, each cut-in at its `0x1F8` create, `CutInSourceAt` with the live `G[3B2BAD]`).
  - The development log prints `CANONICAL_BATTLE_ENTRY` (music versus queue time, sources prepared ahead) and `CANONICAL_BATTLE_LOAD_WAIT` (site, ms, sources).
- **Proof:** build `ClaudeFieldDevelopment669O`; generated map and Dungeon PARTY_READY; probe `--debugfield669` 25 checks (`layer-O`, adds the exact cut-in source per load point). The entry time itself needs a windowed battle (user check).

**669P: exact presentation memos (user confirmed battle entry ~1-2 s on 669O).**
- `Sys4ExactWordMemo` reuses the result of a pure host-side float routine only for a bit-identical input word sequence (full key comparison). It is used for the sprite coordinate transform (`Sys4NativeSpriteBatchState`: count, bulk threshold, 16 matrix words and each vertex's x/y/z) and for the record draw matrix (`Sys4PreparedRecordRasterHost.BuildDrawMatrix`: appended-factor flags and words). Misses and the verify mode run the original routines unchanged. `--canonical-verify-exact-caches` recomputes every hit (and the existing composition cache) and fails closed on a difference.
- **Proof:**
  - Probe `--native-sprite-batch-memo669` (`memo-P`): the native-oracle fixture `NativeSpriteTransform229Native/x86` passed three times in one process; memo-served passes matched the native vertices, 13,235 hits verified.
  - Build `ClaudeFieldDevelopment669P`: the generated-map verify run PARTY_READY with every hit recomputed; generated map and Dungeon PARTY_READY.
  - ENTERMAP map frames: present 29.4 → 18.5 ms (matrix 5.16 → 0.31 ms, transform 6.76 → 0.42 ms). Composition (7.0 ms), readback/upload (~4 ms) and fill/flush (~2.4 ms) remain. Battle frames need a windowed session.

**669Q-S: battle entry and in-battle stalls (user: map smooth on 669P, battle entry and battles still lag).**
- **User session log:**
  - Battle entry waited on music preparation (5.9 s, 2.8 s, later 1 ms).
  - Mid-battle BTANINIT rows waited for families the background queue had not predicted: rows 28/29/261 (skills 98-100, 113-115 via `SKINIT` `3B06E0`), 2.3-6.2 s each.
  - Ordinary battle frames are p50 16.7 ms.
- **Measured cause (669Q):**
  - The helper prepares a source in 45-110 ms in isolation (probe `--movie-bridge-timing669`, `bridge-Q`).
  - In the player each live helper holds one Mono thread-pool thread, and with the default minimum 12 later preparations (movies and battle music candidates) queued for slow thread injection: 0.6-1.6 s per FIELD source, 87.6 s for 24.
- **Fix (669S, development host scheduling only):** pool minimum workers 256 / IO 200, clamped to the runtime maxima. 669R's unclamped request was refused silently by Mono; the setting now fails closed if refused. The development log adds `CANONICAL_FIELD_MOVIE_BATCH` lines with pool occupancy.
- **Proof:** build `ClaudeFieldDevelopment669S`; 22-24 FIELD sources ready 3.2 s after preparation starts; generated map and Dungeon PARTY_READY. Battle timing is a user check.

**669T-U: in-battle frame cost (user on 669S: battle entry smooth, battle choppy throughout).**
- **User session log (669S):**
  - Entry waits are gone: `CANONICAL_BATTLE_ENTRY` 1-111 ms. All `CANONICAL_BATTLE_LOAD_WAIT` rows 0-2 ms, except one unpredicted row at 58 ms.
  - BTL frames: interval p50 16.7 ms, p95 27.5 ms, 2,607 of 4,155 over 16.67 ms. Each frame that changes redraws ~2,090 records in ~23 ms (composition 7.9, sprite 6.8 of which flush 3.7, present 5.6); the VM takes 1.8 ms. Frames without a change hold 16.7 ms, so redraw frames alternate with vsync frames. FIELD full redraws have the same split.
- **669T (managed, exact):** the in-view product channel×view (`MultiplySse`, uncached) was most of the composition stage. Exact memo `ViewProductMemo` (32 input words, verify mode recomputes). Journal stages `rec_view`, `rec_finite`, `rec_cachehit` split the stage.
- **669U (native, `sys4_target_raster` ABI 2):** each sprite packet captured and applied a full D3D9 state block. Consecutive packets to the same destination now keep the captured pre-sprite block pending; each packet still sets its full fixed state, and every other native call restores first (managed `Native` getter → `sys4_target_sprite_restore`). `DeferSpriteRestore=false` restores the per-packet sequence. `sys4_target_read_timing` splits the backbuffer read into GetRenderTargetData / lock+convert (`read_gpu`, `read_copy`).
- **Proof:**
  - GPU oracle `Test-NativeSpriteVertices.ps1` passes: 128 cases, 393,216 exact pixel checks. A new check draws all packets back to back plus an old-ABI draw, and deferred restore gives the same pixels as per-packet restore (`ClaudeTargetRaster669T/sprite-vertices`). The previous DLL and source are retained beside it.
  - Builds `ClaudeFieldDevelopment669T` and `669U`; generated map, verify run (every memo hit recomputed) and Dungeon reach PARTY_READY with 0 exceptions.
  - Full map redraw (agent run, 88 frames): Update 20.3 ms (669S) → 15.3 (669T) → 14.7 (669U). Composition 7.4 → 2.2 ms, flush 1.85 → 0.49 ms.
  - The readback wait is inside LockRect (3.1 ms); GetRenderTargetData itself takes 0.01 ms.
  - Battle smoothness is a user check.
- **Remaining (FB-036):**
  - per-record managed dispatch ~8.3 ms;
  - readback GPU wait and per-pixel convert ~3.1 ms;
  - Unity row flip and upload ~2 ms.

**669V-W: battle animations skipped (user on 669U: battles very choppy, many animations never shown).**
- **User log (669U):**
  - Battle movie frames were copied while the screen did not redraw. At the cut-in timed-branch site `1121C`, 816 passes drew 16 times; at the cut-in exit `11908`, 808 passes drew 8 times; at the main animation `F288`, 1,941 passes drew 570 times.
- **Cause:**
  - The battle animations are timed-branch schedules. Example: `D4(2,100,4516,4593)` before `D5@1121C` creates 100 records 2 ms apart. An on-time record draws and presents with `0x20C`; a record whose successor is already due jumps to `4593` and only counts.
  - Natively, the timed-branch manager (004085D0) ends a host pass with `Sleep(0)` after each dispatch, and 00411A40 starts the next pass immediately. Only a Present waits for the refresh.
  - The Unity host ran exactly one host pass per Unity frame. A 200 ms slide therefore took ~1.7 s, almost every record was overdue, and its draw was skipped.
  - The automatic frame gate is correct: FIELD/BTL have view `9D73C=0`, so frames come only from graphics waits (`0x400`) or explicit `0x20C`, as the native gate requires.
- **Diagnostics (669V):**
  - The frame journal adds a `frameGate` column: movie new-picture and copy-interlock signals, gate prepared/requested/drew/dirty, `A5198`, `635D8`, `9D73C`, host passes, and movie manager passes with a new picture.
  - The `debugmapinput` and `debugmapgameover` modes write the journal. The automated game-over route fights enemy-phase battles (`ClaudeDebugMapGameOver669V`).
- **Fix (669W, Unity host scheduling):**
  - `Sys4Vm.LastPassEndedTimedBranchDispatch` marks a pass that ended at the post-dispatch `Sleep(0)`.
  - `Sys4CanonicalUnityView` runs the next complete host pass (VM pass + frame procedure) in the same Update while that flag is set and nothing was presented, bounded by 12 ms of host time. The remaining passes continue next Update, unchanged. A presenting pass ends the Update, as a native Present blocks.
- **Proof:**
  - Build `ClaudeFieldDevelopment669W`. The battle game-over route, generated map, Dungeon and Debug Map input route reach their markers with 0 exceptions.
  - The automated enemy-phase battles only reach `F288` with on-time records (239/242 draw on 669V and 669W; 3 Updates used a second pass). The cut-in path (`1121C`/`11908`) is not reached by automation, so it is a user check.

**670B-O: automatic Debug Map play (user: automatic headless testing with minimal commands; the party controlled by a script).**
- **Command:** `python -I -S -B Tools/Automation/Run-DebugAutoPlay670.py [build]` (default `ClaudeFieldDevelopment670O`). It runs the build hidden on `gen-D` with `--canonical-field-debug-autoplay 3 all` and the frame journal, and prints a summary: outcome, turns, battles, deployments, message boxes, exceptions and battle frame statistics. The raw mode is `Test-CodexPartyActionsPlayer654.py <artifact> <build> debugautoplay`.
- **Mechanism (`CanonicalDebugAutoPlay670`, development fixture, opt-in only):**
  - **Control:** FIELD's own AI plays the party.
    - A participant acts in the phase `G4FDCB` equal to its category `G60CAE[id]` (FIELD phase scan @0x91E5). Runtime values: party 1, opponents 2, `G14042C` all 0.
    - Category 1 is the only one gated out of the automatic battle-routine sequence (FIELD @0x8CAD..0x8CD0). Research was delegated to `native-reviewer` (`claude-haiku-5-5`) and verified against runtime globals.
    - Each human phase the party moves to category 3. It also receives the rule rows `G61ED8[p*3+k]` of the first opponent whose MVRTN method list contains movement method 6, which MVRTN 0x4482 reads.
    - Without rule rows the AI only ends the party's action (670F).
  - **Deployment, through the game's own UI:**
    1. Click the empty Select Unit slot (FIELD entry = deployed count). FELLOW opens.
    2. Click a unit card (FELLOW entries 9..14), then Deploy (entry 51).
    3. Click a placement square beside the gate: the screen centre after Deploy, cells at one 80 px pitch.
    - A refused deployment (Deploy inactive, Command over the limit) is backed out with FELLOW's own cancel.
  - **Turn handling:**
    - Turn end is FIELD entry 9. A repeated cursor point moves 1 px, because FIELD hit-tests only after the cursor moves; a resting cursor opens the hover help (670H-J).
    - `MES.BIN` boxes close with a left press and release.
    - SELACT defence prompts are engaged.
  - **Termination:** turn limit 10, game over, or 20,000 passes without progress (fail closed).
- **Findings:**
  - With no category-1 participant left the session does not end (670E).
  - The Dungeon map's level-1 party loses at once (670C/D), so the generated map is the test map.
- **Proof:**
  - Builds `ClaudeFieldDevelopment670B..O`. `ClaudeDebugAutoPlayGen670O` and the wrapper run `DebugAutoPlay670-20261021-114924` give identical results: 10 turns, 32 battles (25 opponent, 7 party), 1 deployment, 3 refused, 24 message boxes, 0 exceptions, about 9 minutes each.
  - Battle frames: p50 18.6 ms, p95 24.2 ms, 60 over 33 ms.
  - The one remaining hitch is the battle-entry Update (130–190 ms, `BTL 0x3F8C`, battle music preparation; FB-037).
  - The generated map regression `ClaudeDebugFieldGen670O` reaches PARTY_READY.
- **Limits:**
  - The AI party uses opponent rule rows, so player-only commands (FIELD menus, items, skills chosen by a player) are not exercised.
  - The deployment card queue is fixed for `gen-D`'s first FELLOW page.

**Acceptance:**
- The generator refuses unknown keys, unknown values and out-of-range values, and the same seed yields byte-identical output.
- The player reaches FIELD on the generated stage through the debug branch (the event log shows the generated labyrinth, floor and stage).
- The frame is inspected: a 25×25 area with one gate.
- The Party screen lists every unit at maximum level, and Info/Items lists all items.
- The ordinary-route and both authored debug-map regressions still pass.
- **User test:** the new launcher.

## Later milestones (one feature batch each, all through YAML switches)

1. **Open user-reported gates first:**
   - 668C: enemy-death battle movie lease exhaustion (MVB909);
   - 668D: area-of-effect commit / battle-entry movie preparation;
   - 668E: movement-square bracket and "Move" overlay;
   - 668F: SC0000 wait-for-input region key callback.
   
   Each one is reproduced on the generated map with an in-player driver before it is fixed.
2. Enemies and spawning: placed enemies, Monster Portal reinforcements, enemy AI routines (RTN_M/RTN_B), enemy death, drops and rewards.
3. Object kinds in groups:
   - gates, teleport and dimensional gates;
   - treasure and treasure chests, doors and keys (lockpick);
   - Feather of Elyun, traps and fields (spikes, flame pit, electricity, swamp/marsh/mire, depletion/dampening/exhaustion);
   - harvest and excavation points, cards, rally and retreat points, flight barriers, event points.
4. Terrain properties and effects, rooms/halls, occupancy and control percentage, hidden rooms.
5. Objectives, turn limits, victory and defeat, stage clear and close, per-turn effects (STAGEROUND), triggers and events.
6. Skills: area of effect, support, cards; the battle phases needed for C3 gate 5.
7. Randomized layouts (rooms, objects and enemies within evidence-backed rules).

Each batch needs:
- the YAML switches;
- the generated stage data;
- headless script tests;
- an in-player driver run that uses production input guards;
- a frame or log check;
- a user test where the behaviour is subjective.

## 671: battle music hitch, map objects, missions, withdraw and per-turn scripts

User request (2026-10-21): fix the battle-start music hitch (agent test only), then implement and test without the user: game over conditions (no test required), missions, a custom withdraw to the title, a 2.0 per-turn map script, and the object nodes (harvest/excavation with drops on withdraw, cards, traps and the monster spawner, both feathers, an invisible trigger with a hidden room, any other testable object).

### Battle music (FB-037)

- `G4FDC4` (FIELD 0x8D5E..0x8DE6) = 32 + max |`G2B66AC`[definition]| over both battlers (4 maps to 8). `Sys4CanonicalBootstrapClient.PrepareUnitBattleMusic` reads the table read-only at FIELD entry and prepares every id the map's units can select; `Sys4CanonicalSoundHost` reuses any pending or unclaimed copy of the same resource and refills the consumed copy on a later FIELD pass (`ServiceBattleMusicReplenish`).
- Evidence: 671D autoplay, all 32 battle entries 0-6 ms (670O: 130-190 ms); 671K autoplay, 32/32 entries 0-5 ms reused, BTL p95 23.6 ms, 17 updates over 33 ms (13 of them gaps outside Update). Ledger FB-037 keeps the remainder open.

### Generator options (Tools/DebugField, YAML switches)

| Switch | Values | Mechanism (authored) |
|---|---|---|
| `objects` | `base`, `tour` | `tour` adds slots 39-44 on the y=6 corridor: white feather (15) at (12,6), red feather (16) at (14,6), harvest point (32, table 2, 5 attempts) at (10,6), excavation point (33, table 190, 7 attempts) at (16,6), Eu card (38, profile 38) at (9,6), spikes (17, coalition 2) at (17,6); every template row kept (portals 12-23, magic cards 24-30, chests, teleports) |
| `withdraw` | `native`, `title` | `G537F8=1` (the flag the APPEND scenario stages write) enables quit entry 21 with its authored "Quit the game?" prompt (yes = result 2). `$4$STAGECLOSE` (row 5; FIELD 0xC77D calls it for every namespace after the result is set, before the exit routing) composes the authored exit scripts: on victory STAGECLEAR (17560) then DIG (17561), on any other result DIG, then the native engine reset 0x009 to the title. No global separates a quit from a defeat there (SBUNKI clears its dialog id `G1372D8`), so on a `title` layer every stage end returns to the title; the native game over (SC5300) stays on layers without it. Superseded: 671E (ALLMAP/TOWN arrival hook; TOWN is outside the development closure, 671K3) and 671L (SCJUMP context 14/16; the base SCJUMP consumes 14 first, 671L1). |
| `mission` | `none`, `hidden-base` | event object (kind 9) at (3,17) and an unowned Home Base (kind 1) at (1,18) in the template's hidden west room; victory target `G14041D`=46; objective text in both six-line blocks; `$4$SCJUMP` context 5 on the first use of the trigger: RESETLAND (1,17)-(2,18), ADDEN record 1 at (1,17), RENDERMAP (the `$1$SC2630` order) |
| `stageround` | `none`, `earth-erosion`, `class-erosion` | `$4$STAGEROUND` (row 6, FIELD 0x9316 after turn 1) lifts an authored block behind the generated floor guard: `earth-erosion` = `$3$STAGEROUND` 0xADC..0xE3E (Earth rank < 8: -70 HP/-30 SP/-30 FS); `class-erosion` = the 2.0 `$2$STAGEROUND` 0x1D..0x474 (rows y < 10: -40 HP/-40 SP, -50 at party mean `G4F9A7` >= 90, unless resistance column 6 rank >= 9, definition class `G2B5EDC` = 8 or unit 44) |
| `defeat` | `turn-limit`, `none`, `home-base`, `all` | template turn figures; `14041A/B`=0; Home Base mode `140422`=1; both (headless only, as agreed) |
| `enemies` | adds `dormant` | template records copied with `G1409D2[r]=0` (FIELD 0x4ACB admits none) |

Notes:
- The user described the 2.0 rule as "earth resistance and flying". The authored scripts split it: APPEND03 (labyrinth 36) checks Earth only; APPEND02 (2.0, labyrinth 24 floor 2) checks resistance column 6 and the unit definition class value 8, which the user's description identifies as flying (the value's name is not proven). Both are available.
- `G4F9A7` is FIELD's mean of `G6432D` over the top five flagged party members (FIELD 0x8EC..0xA18); likely the level mean, name unproven.

### Runtime fix: runtime-composed message text (671J2)

FIELD 0x8957 (kinds 32/33) composes "Materials x" + c5 + " collected!" with 0x193 and an integer operand. The direct-text planner now records integer operands of 0x193 as numeric template slots; `Sys4PreparedNativeDirectText` admits a runtime string only when it is exactly the template's fixed parts joined by canonical `Sys4NativeOperandText` integer text (no leading zeros), then runs the same glyph preflight. Probe checks cover admission and refusal.

### Tests

- Headless (`CombatBoundaryProbe --debugfield669 <layer>`): gen-E6 38, gen-G4 48, gen-F7 43, gen-F8 45, gen-D/H1/H2 29 checks, all PASS (STAGECLOSE order and guards with STAGECLEAR/DIG stubs, mission reveal stubs, both per-turn rules with spared cases, numeric template matcher).
- In-player (`Test-CodexPartyActionsPlayer654.py <name> <build> debugobjects|debugmission|debugrounds|debugrounds2`, fixture `CanonicalDebugObjects671`): build ClaudeFieldDevelopment671M, all four PASS, each ending at `CANONICAL_ENGINE_RESET_TITLE_READY` with real local input:
  - `debugobjects` (gen-E6): 11/11 visits — harvest +5 `G5340B[2]`, Eu card, portal seal (flags 7->1: DRAWOBJ draws only bit-1 objects, the spawner is gone), white feather heals twice (no use limit), spikes -2 HP twice, excavation +7 `[190]` with its "Materials x7" message, red feather heals once then is gone (flags 7->1, revisit gives nothing), magic card; withdraw: REWARD (12 attempts; items 581x1, 911x5, 931x1, 961x5), then the title.
  - `debugmission` (gen-G4): invisible trigger (use 0->1, guard spawned: participants 1->2, room revealed), base captured, victory: STAGECLEAR banner, DIG, title.
  - `debugrounds` (gen-F7, Earth): HP 500->430->363->296 (-70 each phase plus a +3 regeneration of unrecovered source), withdraw, title.
  - `debugrounds2` (gen-F8, 2.0 rule): party mean 99 so -50: 500->450->403->356, withdraw, title.
- Driver notes: destinations by breadth-first steps over `G4FDE5`/`G2A3561` (driver only); cells whose click point is covered by an earlier FIELD control or held by another participant are skipped; STAGECLEAR banner Enter (lock L8); every move costs FS, so a feather "at full" visit is not reachable in-player.

Failures: 671A, 671F, 671G, 671G2, 671H, 671J1-4, 671K1-3, 671L1-2 (Doc/WorkflowFailures.json); their causes are resolved by the 671M runs above.

Not covered in-player: the defeat options (headless only, as agreed); a feather refusal at full gauges (unreachable, moves spend FS); the meaning of definition class 8 and `G4F9A7` (names unproven).

## 672: lightning map script and battle-frame attribution

**Lightning (`stageround: lightning`).** The user recalled a map where lightning sets HP/SP/FS to 1/0/0: it is the APPEND03 block of labyrinth 34 floor 1 (`$3$STAGEROUND` words 0x119..0x52F). Each player phase: weather flags `G27A0..27A4` (random 100: < 20 sets 27A0/27A4, > 50 sets 27A2; every second turn toggles 27A1/27A3), RENDERMAP, then three strikes at a random cell x < 15, y < 20 (`G2A2DE0/1`), LOOK (11547) to it, SE 1123 with a white flash; every active participant 0..49 on the cell (enemies included) gets -999 HP/SP/FS, clamped to the floors 1/0/0. (The APPEND02 flags `G2782`/`G2783` set by `$2$STAGEROUND` have no reader in the installed scripts.)
- Headless (gen-F9, 46 checks): two passes with seed 12345: a LOOK stub records the three strike cells; with units placed on two struck cells and one elsewhere, the struck units end at 1/0/0 (also from gauges below the floors), the other stays 500/100/100; no strikes on other floors.
- In-player (`debugrounds3`, build 672C): three LOOK targets per round, all in range (e.g. 7,8 6,16 5,9), the unstruck leader unchanged, withdraw to the title.

**Battle-frame attribution (FB-037).** Opt-in `--canonical-slow-instructions <ms>` (Sys4Vm.SlowInstruction hook, measurement only; the present opcode 0x20C is not logged) and journal GC/heap/VFS/Ogg columns. Findings: the slow BTL pass at 0x49E8 is the battle BGM start (play-bgm 0x3FB0, p50 6 ms); FIELD restarts the stage BGM after every battle (play-bgm 0x23ADC) with a synchronous decode of 118-172 ms. Fix 672B: a spare prepared copy of `G140417` (and a pending `G0FD3A7`) is kept while FIELD runs (`Sys4CanonicalSoundHost.EnsureMusicSpare`), giving 4-29 ms (p50 6). Remaining frames over 33 ms: managed collections and heap jumps (about 9 MB/s allocation; VFS reads and Ogg preparations ruled out; per-thread allocation counters are unavailable on this Mono), and frames whose per-frame cost (record draw ~9.5 ms, backbuffer readback ~4-6 ms) leaves no slack. Next lever: an allocation capture with a development-build profiler.

Runs: autoplay 672A (instrumented), 672B (fix: BTL p95 21.3 ms), 672C, 672D (attribution); tour 11/11 on 672B. Launcher pinned to 672B.

## Research items

- **R1** (closed 669B by template stages; terrain synthesis stays open): map composition, from MPINIT terrain codes and texture layers to DRAWMAP and RENDERMAP. Which authored sets can serve as `background` for a size.
- **R2** (header and objects closed 669B; occupancy table `43655` open): the minimal stage block. Which STINIT columns are required, and whether a Home Base, objectives, deploy count and turn limit are mandatory. Sources are the STINIT column families and their consumers.
- **R3** (closed 669B): unit level, experience and stats: storage, caps, and how `DEBUGMAP`-style recruits reach maximum without guessing.
- **R4** (669B: rows 18/19 suffice for a stage; FIELD skips 0 rows): the per-namespace rows a stage-adding append must fill. FIELD reads rows 4 (STAGEREADY), 8 (SCJUMP), 17 (CDINIT), 18 (MPINIT) and 19 (STINIT); BTL reads row 9 (BTANINIT); CALCCC and CALCARM read rows 15 and 16. Open: which ones may stay empty (0), and the minimal `$N$AUTORUN` contents compared with APPEND01's.
- **R5:** the meaning of AAI entry field 0x44, if the native engine ever needs it. The port does not.
- **R6:** the meaning of header fields F00–F05. The port does not read them. The corpus has no simple "locals used" rule; the most common set is (7,1,1,6,1,2) on 546 scripts. Generated scripts copy the fields of the authored script they mirror.

## Inventory of code that can run on a FIELD map

**Source.** A read-only inventory by the delegated `native-reviewer` (model `claude-haiku-5-5`, as reported), 2026-10-20. Findings are provisional; the primary verified the dispatch rows and the object-kind column.
- **Machine-readable form:** [DebugFieldGenerator.inventory.json](DebugFieldGenerator.inventory.json), with 132 closure rows plus callers, evidence and per-category counts. Scenario IDs and text are deliberately absent.
- **Closure:** FIELD's literal calls plus table-dispatched targets give 132 scripts (108 base, 24 per-namespace variants).
- **Evidence tags:** `[doc]` an existing document states it, `[code]` derived from the listing, `[name-only]` only the file name suggests it (unverified; 35 base scripts).

**Per-namespace dispatch rows** (`G[3D4080 + 0x20·row][ns]`; INIT2 writes ns 0, `$n$AUTORUN` writes ns n). These are the hooks a stage-adding append fills.

| Row | Base table | Script | Read by |
|---|---|---|---|
| 4 | `3D4100` | STAGEREADY: per-stage ready/setup | FIELD 0x338D, 0xA812 |
| 8 | `3D4180` | SCJUMP: scenario/event dispatcher | FIELD 0x2EB, 0xA7A8, 0xCA74, 0xCACF |
| 9 | `3D41A0` | BTANINIT: battle animation sources | BTL |
| 15 / 16 | `3D4260` / `3D4280` | CCINIT / COINIT callback banks | CALCCC / CALCARM |
| 17 | `3D42A0` | CDINIT: cards | FIELD 0x82DB |
| 18 | `3D42C0` | MPINIT: map size and grid | FIELD 0x509 |
| 19 | `3D42E0` | STINIT: stage data | FIELD 0x521, INFO3 |

FIELD reads exactly rows 4, 8, 17, 18 and 19 (primary check: FIELD's only `3D4xxx` operands are `3D4100`, `3D4180`, `3D42A0`, `3D42C0` and `3D42E0`). Rows 5–7 (STAGECLOSE, STAGEROUND, SETSTAGEFLAG) have no FIELD reader and no literal caller in the effective listings. Their entry path is unknown (U1). The 668 note that FIELD dispatches them was too broad.

### By feature (natural description, scripts, evidence)

**Map setup and drawing**
- **Map size and terrain grid:** MPINIT, selected by labyrinth and floor; it writes width/height `G[4287]`/`G[4288]` and the 53-stride grid `[code]`. SETLAND publishes land cells from LAINIT properties `[doc: Combat/Terrain/LandPropertyLinkage.md]`. DELLAND clears land cells `[name-only]`.
- **Stage data:** STINIT holds, per stage, objectives, turn limits, textures, the object table, spawn records and caps `[doc: Tables/StageSpawnRecordSchema.md]`. The stage catalog is STINIT2.
- **Textures:**
  - SETMAPTEX: map/material textures 62–65 and layers 82+i `[code]`;
  - SETHALLTEX: hall textures `[name-only]`;
  - READICON: unit/object icons `[doc]`.
- **Drawing:**
  - FIELD order: SETMAPTEX → READICON → DRAWMAP → DRAWOBJ → DRAWMINIMAP `[doc]`; RENDERMAP is the render path `[name-only]`.
  - DRAWMINIMAP window: 32+10·W by 32+10·H `[code]`.
  - DRAWVOL: overlay layer `[name-only]`.
  - DRAWCH / DRAWCHP / DRAWCHSTATE / DRAWCHALL: units, portraits, status overlays and full redraw.
  - ENTERMAP: map entry `[name-only]`.
- **Map effect movies:** 24 MPG sources at FIELD 0x2F280/0x2F51C (120×120, surface 42) `[code, 666]`.

**Tile and terrain properties**
- LAINIT (from INIT2) names terrain kinds and their properties.
- CALCSUPPORT: terrain support bonus `[doc: Combat/Terrain/CompleteSupportComposition.md]`.
- CALCBTPARAM: coordinate and terrain battle bonuses `[doc: Combat/Terrain/CoordinateBonus.md]`.

**Map objects** (44 OBINIT kinds; kind = `G[1404AA+slot]`, verified)
- Placement and checks:
  - SETOBJ places object records; it tests kind 29 specially `[code]`.
  - CHECKOBJ tests the kind at a cell (door, lock and treasure checks) `[doc: CanonicalPartyActions654.md]`.
  - DRAWOBJ draws them.
- STINIT object columns (stride 50 rows): x `G[140446+k]`, y `G[140478+k]`, kind `G[1404AA+k]`, plus per-kind extra columns, for example `G[14057C+k]`/`G[1405AE+k]` on Monster Portals `[code, stage 35]`.

| Group | Kinds |
|---|---|
| Base and deployment | Home Base 1, Deployment Gate 2/3/4, Rally Point 26, Retreat Point 30 |
| Spawning | Monster Portal 5 |
| Movement | Teleport Gate 6, Dimensional Gate 27; floor warps WARPD/WARPU `[name-only]` |
| Treasure | Treasure Chest 7, Treasure 8 (REWARD) |
| Doors and keys | Blockaded Door 10, Door 11, Bronze/Silver/Gold Door 12–14 (keys and Lockpick through CHECKOBJ/USEITEM) |
| Recovery | Feather of Elyun 15/16 |
| Traps and fields (per-turn effects) | Spikes 17, Flame Pit 18, Electricity 19, Swamp 20, Marsh 21, Mire 22, Depletion 23, Dampening 24, Exhaustion 25; per-turn owner is the FIELD resource tick `[doc: Combat/FieldResourceTick.md]` |
| Barrier | Flight Barrier 31 |
| Gathering and mining | Harvest Point 32, Excavation Point 33 (DIG rolls a reward from table `4F9DC` `[code]`) |
| Cards | Magic Card 28, Eu Card 38 (CDINIT, row 17) |
| Events and escapes | Event 9, Event Point 54/55/59/60/61, Pollution 51, Purified Area 52, Green Box 53, Mare/Merchant/Alchemist escape points 56–58 |

Per-kind behaviour scripts beyond CHECKOBJ, SETOBJ and DIG are not traced yet (U2).

**Enemies: spawning, levels and AI**
- **Spawning and levels:**
  - ADDEN places enemies into participant slots 10–48 `[doc: AI/RecordSpawnSlot.md]`.
  - SETEN copies templates and derives the level-like scalar with floor and cap `[doc: Tables/FieldMeanings/SetenTemplateGrowth.md]`.
  - DELEN removes enemies `[name-only]`.
  - Monster Portal reinforcements use the kind-5 columns.
- **Movement AI:**
  - MVRTN dispatches through a local routine table to the RTN_M### routines registered by RTINIT `[doc: CanonicalFieldInteraction.md]`.
  - The context-activated searches are ATSEEK (context 29), SETROUTE (30) and MVSEEK (31) `[doc: AI/*]`.
- **Battle AI:**
  - BTRTN: paired battle routine `[doc: AI/FieldBattleRoutineCallOrder.md]`.
  - SELACT: action/response choice `[doc: AI/SelactPairedMapping.md]`.
  - CALCSCOPE: range and eligibility `[doc: AI/CalcscopeComplete.md]`.

**Area effects and targeting**
- SELBOMB: bomb target selection `[doc: AI/BombTargetPublication.md]`.
- BOMBSEEK: propagation geometry `[doc: AI/BombseekGeometry.md]`.
- SETBOMBTARGET: publication.
- AIM: aim/target selection `[name-only]`.
- **Open user gate 668D:** committing an area-of-effect attack freezes.

**Battle**
- BTL: entry and resolution.
- BTANINIT (row 9): battle movies; **open user gate 668C**, battle movie lease exhaustion.
- CALCDMG; CALCBTPARAM; CALCREVISE (revised stats).
- Status effects: CALCILL/ADDILL/ADDILLSUB `[doc: Combat/StatusGateAndApplication.md]`.
- COMMITBTL → ADDEXP → SHOWGROW/SHOWCC.
- CALCCC/CCINIT (row 15) and CALCARM/COINIT (row 16): growth/CC and equipment-vector callback banks.

**Rooms, halls, occupancy and control**
- SETROOM: room tables `[name-only]`.
- SETHALLTEX.
- CALCOCC/SETOCC: occupancy and the control percentage `[doc: Combat/OccupancyCoordinateSchema.md]`.
- No dedicated hidden-room script is identified. Hidden rooms are expected to be room-table/occupancy state (U3).

**Triggers, events and timed devices**
- SCJUMP (row 8): stage/scenario events.
- STAGEREADY (row 4): stage setup hook.
- Event kinds 9 and 54–61.
- SETADVFLAG: flags `[name-only]`.
- MES: in-field message window `[doc]`.
- STAGECLEAR: completion `[name-only]`.
- CHECKCONTRACT: contract check, then stage re-init in the order MPINIT, STINIT, SETOBJ, SETSTAGEFLAG, CALCOCC `[doc]`.
- Turn limits and objectives are STINIT columns, for example `G[14041A]`/`G[14041B]` (60/40 turns on stage 451); their semantics are R2.
- Timed devices beyond per-turn trap effects are not identified (U4).

**Units, items and equipment** (FIELD actions and Party)
- Units: UNITECH (recruit), SETCH, REMOVECH, RECOVER `[name-only]`.
- Items: USEITEM `[doc]`, ADDITEM, CHECKIMPROVE `[name-only]`.
- Equipment: EQUIP/SETEQUIP/SETARMSTATE.
- STATUS.

**Menus**
- Party: FELLOW, FELLOWSTATUS, SETUNITLIST/BOX, SETTOOLLIST/BOX, SETUSABLE, DRAWTOOLTIP.
- Mission (AIM), Info (INFO, INFO1–8), Save (SAVE; listing only), Config (CONFIG, CONFIG1–5, CHECKCONFIG, INITCONFIG/2, SELFONT).
- Studio and furniture on the SAVE path: SBUNKI, SBUNKIMOVE, CALCARR, DRAWSTUDIO*. DRAWBUILD's reachability conflicts with an earlier document (U5).

### Unknowns carried into the milestones

| ID | Unknown |
|---|---|
| U1 | Entry path of STAGEROUND, STAGECLOSE and SETSTAGEFLAG (no FIELD reader, no literal caller) |
| U2 | Per-kind object behaviour scripts (traps, doors, portals, warps) |
| U3 | How hidden rooms are represented |
| U4 | Timed devices |
| U5 | DRAWBUILD reachability |
| U6 | Unit level, experience and stat semantics: experience counter and threshold, maximum level, stat caps. Known: the level-like scalar `G[53CDE][p]` set by SETEN; template cap `G[2BDFC4][t]`; stage cap override `G[140A68][r]` (authored 1..99); flag `G[321E]` bit 1 forces 99 `[doc: Tables/StageRecordLevelOverrides.md]`. |

U6 is what research item R3 must close before `party.level: max` and `party.stats: max` get values.
