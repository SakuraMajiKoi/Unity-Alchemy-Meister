# Canonical FIELD map controls (goal 4) — 661

Scope: FIELD menu goal 4 from [CanonicalFieldMenus623](CanonicalFieldMenus623.md). Development fast-start profile only; not native pixel/timing, RNG-trace, C3 or save/load acceptance.

In the development player, every control below runs authored FIELD bytecode on the canonical VM. There is no legacy controller in this build. The user observed these controls working before this agent proof (2026-10-19).

## Source contract (effective FIELD `0c93c681…`, SBUNKI `ALF DATA1`)

Left-click dispatch on hover focus `L[2F57]`. Entries 0–8 are unit slots and 10–15 are the menus (goals 1–3, Save/Load guarded, Config). The remaining entries:

| Focus | Control | Compare | Authored effect |
|---|---|---|---|
| 16 | Control | 0xA4D4 | `G[4F9A6]` bit1 set / bit2 reset → display mode `(G&6)=2`; DRAWMINIMAP 17523 if bit8 clear |
| 17 | Element | 0xA614 | bit1 reset / bit2 set → mode 4 |
| 18 | None | 0xA754 | both reset → mode 0 |
| 19 | minus | 0xA894 | toggles `G[4F9A6]` bit8 (`0x100`, minimap hidden); DRAWMINIMAP, AD45, AE52, C050 |
| 20 | minimap | 0xA994 | cell `((x−20)/10, (y−85)/10)` clamped to `G[4287]`/`G[4288]`; view scroll via A465, then 0x101/0x21C, C53D, 3FC8 |
| 21 | quit | 0xABD0 | `G[1372D8]=7`; SBUNKI 17466 "Quit the game?" (`G[537F8]`) or "End this search?". Yes sets `G[2A2DDF]`; right release chooses the last option (No) |
| 9 | Turn/Limit | 0x9A60 | per-unit reset (`53C16` bit17, command values `FEC0C`/`545DA`), then B501 and 8F9D (turn advance) |

**Quit on the first map.** FIELD 0x10318 and 0x103F0 write `L[FF8]` (the left edge of entry 21) `=2000` when `G[4A6D][378B]==0 && G[14C4E4][378B]==0 && G[537F8]==0`, or when `G[428E]==-1 && 59<=G[428F]<=61`. The button is therefore authored-disabled here; the run observed `G537F8=0`.

**Turn 2.** The turn advance enters scenario SC2500 (11684, `1f689b65…`). It shows dialogue, then offers the tutorial through BUNKI 53 at SC2500 0x30D8 with two rows: "Please teach me." and "No, that's okay.".

## Verification

- **Headless** `CombatBoundaryProbe --controls661`: PASS. Identities, all seven focus compares, the display-mode and minimap bit writes, the quit disable writes, the quit dialog mode, the SBUNKI calls, the SBUNKI wait and its right-release gate, and fail-closed swapped identities.
- **Unity build** `ClaudeFieldDevelopment661D` (assembly `1c9b5ac4385adf6e087c3fa08cf2884171171978288a1749fbd9ab0f577f6236`), run `ClaudeControls661D`: **PARTY_READY**. It ran Party, Mission and Info unchanged, then the controls:

  | Step | Result | Global changes | RNG unchanged |
  |---|---|---|---|
  | Element | mode 4 | `4F9A6` only | yes |
  | None | mode 0 | `4F9A6` only | yes |
  | Control | mode 2 | `4F9A6` only | yes |
  | minus | bit8 256, then restored 0 (repeat click moved 1 px) | `4F9A6` only | yes |
  | minimap | cell (4,9); view origin `G[4291]/G[4292]` 250/150 → 350/550 | — | yes |
  | quit | authored-disabled, asserted | — | — |
  | turn | SC2500 dialogue (6 reveal and 6 message clicks), tutorial declined (BUNKI row 1), controllable FIELD at turn 2 | `G[429B]` 1→2, `G[4F6]` 11543→11684, regenerated `4F9DC…` block, view restored | no — the turn consumes RNG, as authored |

  The turn step's RNG trace is not compared against native yet.
- **Inspected frames:** Element highlight, hidden minimap, scrolled map with the slime room, the tutorial-offer choice, and FIELD showing "2/30".
- FIELD readiness matches the 652 reference (`reference-comparison.json`).

## Failures preserved

All three were diagnostic-driver issues, now resolved:

- 661A `3610d547045fb945f9016b45`: the driver required a nonempty quit rectangle.
- 661B `abaa09544fabc3730ae7d9d4`: the turn event's dialogue was not advanced.
- 661C `a5f7726ca4cb343bd79e4197`: the tutorial-offer choice was not answered.

## Open

- Quit/End-search interaction is reachable only where authored (later maps or town). The SBUNKI cancel contract is verified statically only.
- The visual differences between the Control/Element/None overlays need revealed map cells or native comparison.
- Accepting the tutorial ("Please teach me.") follows the established first-battle route (`CanonicalFieldBattleRoute`). It is not part of this goal's diagnostic.
- Not covered: keyboard and gamepad equivalents, map drag/scroll by other inputs, zoom, unit-slot (0–8) selection beyond Party, enemy phase and later turns, native RNG/timing comparison.
- User confirmed the controls and turn advance with real input on 661D (2026-10-19). C3 stays OPEN.
