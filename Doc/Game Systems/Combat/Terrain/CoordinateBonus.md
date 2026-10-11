# Coordinate-dependent CALCSUPPORT bonus selection

This recovers a complete coordinate-based stat-bonus region, CALCSUPPORT words `0x16..0xF5`. It is the closest currently verified link between map-cell data and intermediate combat parameters. “Terrain bonus” remains a strong inference until the grid/property initializer chain is recovered; no terrain type names or percentages are guessed.

Effective SYS4 `0x343A` resolves through the pinned no-output VFS probe to original loose CALCSUPPORT.BIN, 3,364 bytes, SHA-256 `9839B450E70162D050995F4BEB900F5BEB1ADBA761F8BA8BFF4FCB3245C9ED81`, matching Readable ENG_Patched bytes. The archived version is3,308 bytes and is not interchangeable. Readable Docs script/runtime indexes identified the coordinate grid and consumers. The independent raw projector uses native arithmetic/pointer/branch evidence from pinned age.exe, not runtime imports. OpenMaid indexing shape and its evaluation-order limitation are reviewed in [RevisionFields.md](../../Tables/FieldMeanings/RevisionFields.md).

Run `python -B "Doc/Game Systems/Combat/Terrain/audit_coordinate_bonus.py" NEW_RUN_NAME`. [audit-01/result.json](audit-01/result.json) records effective provenance, native source/range hashes, 33 interpreted instructions, 36 passing equation-versus-raw cases and the audit script hash. The run directory must not already exist. No game/player runs, reference writes or string decoding occur.

## Exact selected-cell formula

Entry inputs are participant `p=G[0x2A9B89]`, column `x=G[0x2A2DE0]`, row `y=G[0x2A2DE1]`. Native operations wrap at32 bits; fixtures use valid small coordinates. The selected map value is:

`cell = G[0x4FDE5 + wrap(wrap(y*2)*53 + wrap(x*2))]`

`property = G[0x2A3589 + cell]`

These are a width53 doubled-coordinate grid and a property lookup by its stored numeric cell value. They are distinct from the width27 occupancy grid `0x50BB7`; no index/stride substitution is permitted. The native `0x12C` formula/evaluation order is retained.

If property<2, the region contributes no bonus. Otherwise choose bonus row b in this exact priority order:

1. If `G[0x548C8+p*1000+48] != 0`, set b=48.
2. Else, if `G[0x548C8+p*1000+wrap(40+property)] != 0`, set b=wrap(40+property).
3. Else b=0 and skip the bonus.

If b is nonzero, for columns c=0..9 ascending:

`G[0x2A2DD1+c] = wrap(G[0x2A2DD1+c] + G[0x3ACC48+b*10+c])`

Then add `G[0x3AF358+b]` to `G[0x2A2DDB]`, wrapping at32 bits. There are no multipliers or caps in this selected-cell region. Any nonzero flag, including−1, enables selection. Row48 takes precedence when both flags are set. Property0/1 skips even when row48's flag is nonzero.

## Caller and consumer link

CALCBTPARAM words `0x3D8..0x417` writes the participant argument, then chooses coordinates. When `G[0x2A2D98] != 0`, coordinates come from `G[0x60CE0+p]` and `G[0x60D12+p]`; otherwise they come from participant `G[0x538C3]` at the same bases. Occupancy research independently establishes these as column/row fields. It calls CALCSUPPORT at `0x417`.

Immediately after return, CALCBTPARAM adds selected bonus cells into its intermediate combat banks: column a into `0xF29CC+s`, column d into `0xF29CE+s`, column6 into `0xF29D0+s`, column0 into `0xF29D2+s`, column7 into `0xF29D4+s`, and `0x2A2DDB` into `0xF29D4+s`; it subtracts column1 from opposing `0xF29D2+1-s` and column7 from opposing `0xF29D4+1-s`. a/d are the same independently selected action-category columns documented in [CombatParameterColumns.md](../../Tables/FieldMeanings/CombatParameterColumns.md). The selected-cell block therefore reaches real pre-damage/hit/critical banks, rather than only presentation.

The preceding CALCSUPPORT instructions clear10 cells at `0x2A2DD1`, clear `0x2A2DDB` and `0x2A2DDC`, and exit when `G[0x1372DA]` is nonzero. This projector begins at `0x16` with explicit zero result banks and does not execute that engine-backed clear or early-exit branch. After `0xF5`, further adjacency/support loops can add contributions; the selected-cell contribution is not the complete CALCSUPPORT result.

## Counterexamples and unresolved fields

The 36 fixtures vary property0/1/2/7 and each special/normal flag0/1/−1. Property2 with both flags enabled selects48, not42. Property1 with special enabled still selects no row. Property7 with special0 and normal−1 selects47. Distinct synthetic row values detect priority/address mistakes; every supplied global is checked against an independent equation.

Verified: width53 addressing with doubled coordinates; property threshold2; flag row48 precedence; property-derived row40+property; ten-cell additive transfer and additional scalar; raw/native arithmetic order; effective source identity. Strong inference: this is a terrain/cell-dependent combat bonus. Unknown: property enum, map-cell writer and allocation bounds, enabled flag names/ownership, bonus-row authored values/defaults, full adjacency/support formula and later caps. A coordinate origin alone does not identify a displayed terrain label or establish that every property is a terrain enum.

Next dependency: recover SETLAND/RESETLAND writes into `0x4FDE5` and the initialization of `0x2A3589`, then match the selected bonus rows to direct numeric SKINIT writes. Keep the later adjacency additions separate so selected-cell and neighboring-participant contributions are not conflated.

[Complete support/caller composition](CompleteSupportComposition.md) now verifies all128 support instructions and44 real caller instructions in6,912 states, including clears/early exit, combined cell+adjacency bonuses and lane flag GFD40C publication.
