# Second debug field map and append support — 668

User request (2026-10-20), after confirming 667: check the other debug field map. The first one (`DEBUGMAP`, stage 451) is an ordinary story stage with everything unlocked. If no authored debug map covers the FIELD scripts, a new one may need to be built as a mod.

## Finding 1: "Dungeon (Shina)" needs the APPEND01 expansion

`DEBUGMAP2` (17745) differs from `DEBUGMAP` (listing diff, both `ALF_ORIGINAL/DATA1`):
- It does not set the availability flag `G[7E1A1][i]=6`.
- It adds only items whose count is greater than 1 and whose name is non-empty, 500 of each.
- It sets money to 10,000 and selects labyrinth 16, floor 11.

The stage catalog is `G[141134+id]` (labyrinth), `G[14151C+id]` (floor) and `GStr[24B3+id]` (name).
- **Base:** the effective `ENG_Patched/patch/STINIT2` has 181 stages. Labyrinth 16 has only floor 1 (stage 291).
- **APPEND01:** `$1$STINIT2` adds stage **301** (labyrinth 16, floor 11, `封印すべき闇根`), plus 361/362, 591–593 and 631–635.
- **APPEND02:** adds 174 and 452.
- **APPEND03:** adds 86, 651, 661, 671, 681 and 691.

No STINIT stage exists outside the catalog. The game has no dedicated test stage, only these two authored debug entries.

FIELD's head scans the catalog for the requested labyrinth and floor (FIELD 0x22–0x76). With no matching row it adopts the stale `G[140413]`, so stage 301 exists only if the APPEND01 autorun has run.

## Finding 2: the canonical port never ran the appends

Native INIT2 executes opcode `0x143` at 0x20C. The recovered handler (00417BA0, [AppendAutorunQueue](<Game Systems/Opcodes/AppendAutorunQueue.md>)) works like this:
- It queues `ns<<24` (`$n$AUTORUN.BIN`, local entry 0) for every mounted namespace 1..255, in ascending order.
- It dispatches the first one. Each `−10` return releases the next ([QueuedChildReturn](<Game Systems/Opcodes/QueuedChildReturn.md>)).

The autoruns call 28 data initializers each (`$n$SCINIT`, `$n$STINIT2`, `$n$SPINIT`…). They also fill the per-namespace script tables `G[3D40C0..3D42FF][ns]`, which FIELD walks for 0..31. For example, `3D42E0[ns]` is STINIT, so FIELD runs `$1$STINIT` after STINIT.

The port had three gaps:
- 0x143 was a provisional "flush" with no queue.
- Canonical sessions used the flat VFS with no mounts.
- `Sys4CanonicalRegisteredSources` refused every append ("This first-battle development profile does not support active Append layers").

So every canonical session so far has been base-game only, although the shipped installation mounts APPEND01–03 ([ModSystem](ModSystem.md)).

## Implementation (opt-in: `--canonical-appends`, implied by `--canonical-field-debug-map-shina`)

- **VFS:**
  - `LegacyGameVfs.ResolveNumeric` splits IDs like native resolver 0044EAB0: a top byte other than 0 means a mounted namespace.
  - `GetNumericLogicalId` names namespaced entries.
  - `IReadOnlyVfsAppendMounts` exposes the mount table.
  - `LegacyGameVfs.WithBuiltInAppends` builds the canonical layout: flat mods root, built-in patch and built-in APPEND01–03 mounts, independent of the user's `config.ini`.
- **Quarantine (`Sys4CanonicalRegisteredSources`):**
  - Appends are admitted only with a mount table.
  - Registered scene IDs from `SPINIT` and `$n$SPINIT` are refused by ID and by their exact `$n$` logical alias, the same rule as for base scenes.
  - Any unmounted namespace, by name or ID, is still refused.
- **VM 0x143 (canonical sessions only):**
  - Progress 58014 is set to 1, then every mounted slot is enqueued on the existing native host FIFO, with dispatch held during the scan.
  - Progress is then cleared to 0, the continuation is set to PC+4 and `TryDispatchNativeHostCallback` runs, subject to 635D8.
  - The existing −10 return releases each next item. Selectors ≥128 (negative records) are refused.
  - With nothing mounted, nothing is queued. The legacy path is unchanged.
- **Cold closure:**
  - INIT2's frontier seeds `ns<<24` for each mounted namespace.
  - Namespaced literal resources are accepted wherever base ordinals were (`LiteralResource`).
  - Image planners (map, battler, Party, Info) prepare namespaced images when that namespace's autorun is in the closure (`AppendUnmounted`), and otherwise keep reporting them as append-unprepared.
- **Scenario boundary:** the event-scenario admission set also includes the literal event-table entries of every mounted `$n$SCINIT`. Registered scenes stay refused.

## Verification

- **Headless `--append668` (23 checks, `Tools/Artifacts/Append668/B`):**
  - Synthetic 0x143: ascending `ns<<24` order, FIFO release, INIT2 resumes afterwards, nothing queued without mounts, the 635D8 gate defers dispatch, selector 128 is refused.
  - **Real autoruns from the mounted VFS (87 scripts):** stage 301 is labyrinth 16, floor 11; rows 452 and 651 are set; `3D42E1/2/3 = $1$/$2$/$3$STINIT`; `3D401F = 14` (bits 1–3).
  - Namespaced resolution works, and base FIELD bytes are identical with and without appends.
  - Registered append scenes (6) are refused by ID and alias, and without mounts every append name and ID is refused.
- **Headless `--setup667` (base) and `--setup668-appends` (`Tools/Artifacts/Setup668`):**
  - The base digest is unchanged: strings SHA `891e4fc0…`, as in 667.
  - With appends:
    - closure: 363 scripts, 150 of them namespaced (51/49/50);
    - strings: 16,402;
    - map facts: 946 (base 803); battle facts: 646 (base 562);
    - no append image left unprepared;
    - headless setup: 20.1 s (base 18.4 s).
- **Unchanged and passing:** `--debug-field665`, `--debug-map-input666`, `--save663`, `--party-smoke652`.
- **Unity `ClaudeFieldDevelopment668B` / `ClaudeDebugMapShina668B`: PARTY_READY in 65 s.**
  - `CANONICAL_VFS … mounted=1,2,3`.
  - TITLE → redirect `0x1E64` → DEBUGMAP2 → stage-start event (14 message acknowledgements, scenario `0x0100012A` from `$1$SCINIT`, never captured) → one AIM release → `field-idle stage=301 labyrinth=16 floor=11 money=10000`.
  - Live input was handed over at 51.8 s.
  - **Frame inspected:** `debug-field-ready.png` (`873479f7…`) shows stage 301 with the FIELD controls, minimap, a three-unit sortie (Wilfred LV 1, two LV 50 allies) and Wilfred's panel.

## Finding 3: neither debug map covers the FIELD gimmicks

Object kind is `G[0x1404AA+slot]` (CHECKOBJ 0x05). It indexes the OBINIT property tables (`G[0x2A38FA+kind]`, CHECKOBJ 0x11) and names (`GStr[0x28C3+kind]`).

STINIT places 44 distinct kinds over all stages (inventory by the delegated `native-reviewer`, model `claude-haiku-5-5`; column and consumer re-checked by the primary). The two debug stages cover only part of them:

| | Kinds |
|---|---|
| Stage 451 (`DEBUGMAP`) | 15 |
| Stage 301 (`DEBUGMAP2`) | 12 |
| Both | 21 of 44 |

**Missing from both**, with the number of stages that use each:

| Kind | Stages |
|---|---:|
| Monster Portal | 96 |
| Treasure | 69 |
| Treasure Chest | 59 |
| Dimensional Gate | 50 |
| Deployment Gate (kind 4) | 30 |
| Retreat Point | 18 |
| Door | 16 |
| Spikes | 15 |
| Bronze Door | 9 |
| Silver Door | 8 |
| Swamp | 8 |
| Gold Door | 5 |

The single-use event kinds 51–61 are also missing.

Covering all kinds needs at least 12 authored stages (greedy cover with appends, starting with stage 132 at 19 kinds); 13 base-only. On the stage-script side, FIELD dispatches only STAGEREADY per namespace (row `3D4100`), alongside SCJUMP, CDINIT, MPINIT and STINIT. STAGEROUND, STAGECLOSE and SETSTAGEFLAG have no FIELD reader (correction 669, [DebugFieldGenerator](DebugFieldGenerator.md)). Per-stage behaviour is keyed by stage-indexed data, not by per-stage code branches. The subagent found none of those branches; its claim that tables `0x37305`/`0x43655` have no static writer is unverified.

**Conclusion:** no authored debug map exercises the FIELD gimmick set. A complete test stage would have to be a mod. Its design (an assembled stage block that reuses authored map data versus a stage selector over authored stages) is the next milestone.

## Development differences and limits

- Appends are opt-in for the FIELD development player. The ordinary fast-start, its reference and the launchers stay base-only. The native installation mounts all three appends, so making appends the default needs a new FIELD reference, and that switch is recorded as open.
- Native queue internals are modelled only as far as the recovered contract goes. Queue cursor extremes and native callbacks other than the autoruns are not exercised.

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 668A | `e7e46fc6b5f8306219f7287b` | The scenario-load boundary admitted only base `SCINIT` entries; the APPEND01 stage-start event `0x0100012A` stopped the session |
