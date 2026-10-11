# Land-cell identity and coordinate-bonus property mapping

The dependency from [CoordinateBonus.md](CoordinateBonus.md) is now linked to an authored cell initializer and a grid publisher. Effective LAINIT's `G[0x2A3589+cellID]` writes feed CALCSUPPORT's property lookup; SETLAND writes the selected cell ID into the same width53 grid CALCSUPPORT reads. The numeric chain is verified. Display names and terrain-category enum names remain unknown.

## Effective identity and verification

| Resource | Effective resolution | SHA-256 |
|---|---|---|
| `0x450E`, LAINIT | Original loose patch, 3,828 bytes | `1BC2BB66F34A3CD7E6E21548DFC06F9C146922E960FC70282F298E51F1AEC019` |
| `0x2DAE`, SETLAND | DATA1.ALF, 1,064 bytes | `695A256CAF5FEBAB7F83A326146D648351F00AF0BD6A71D6CD559AA843435488` |

Readable Docs database-column index first identified LAINIT's property base and associated CALCSUPPORT consumers. The extractor verifies VFS selection with the pinned no-output probe, matches Readable candidates, parses176 LAINIT instructions without strings, and checks selected raw SETLAND pointer/write instructions. Native MOV/indexing/signed comparison contracts and OpenMaid comparison are retained in the coordinate/stat reports. This audit is authored-byte extraction/static source linkage; it does not execute initialization, SETLAND or native code.

Reproduce: `python -B "Doc/Game Systems/Combat/Terrain/audit_land_properties.py" NEW_RUN_NAME`. [properties-01/result.json](properties-01/result.json) records16 literal property writers, exact offsets, publisher sites, tool/source provenance and script hash. No reference copies are made. The earlier attempt to locate these property writers in effective INIT2 found **no direct global destination in the requested0x2A3570..0x2A3600 range across its154 instructions**; that bounded negative result is retained here. It never established absence of indirect writes or initialization elsewhere.

## Authored numeric property groups

| Written property | Cell IDs with direct authored writes | Derived normal bonus row |
|---:|---|---:|
| 2 | 18,19 | 42 |
| 3 | 7,8,33,34,35,36 | 43 |
| 4 | 16,17 | 44 |
| 5 | 27,28 | 45 |
| 6 | 38,39 | 46 |
| 7 | 10,11 | 47 |

The bonus row is `40+property`, selected only when its participant flag is nonzero and overriding row48 is not enabled. For cell18/19, authored property2 connects directly to the verified row42 writes in [SelectedBonusRows.md](SelectedBonusRows.md): selected contributions10 to own intermediate hit,−10 to opposing intermediate hit,5 to own critical bank. Row48 overrides this normal choice. Nothing here establishes the other seven bonus-vector cells or absent properties as zero.

## Grid publisher and coordinate domain

SETLAND words `0x57` and `0x62` alias `G[0x4FDE5+localY*53+localX]` and store `G[0x2A3510]` through that alias. At word `0x91` it uses the same selected ID to index another LAINIT property base `0x2A3561`. This independently joins selected grid IDs with the initializer's ID-keyed records; the grid value is not an occupancy bit mask.

The surrounding source sets doubled endpoints from `G[0xFEC0C..0xFEC0F]` and uses signed inclusive endpoint loops. SETLAND additionally tests even X/Y positions and a property/route predicate before setting coarse-coordinate bits in `0x1EC65`. Those later effects are outside the three asserted raw publisher sites; no new full SETLAND or renderer parity claim is made. The source hash and numeric listing permit separately reproducing those static observations.

Verified chain: selected ID `0x2A3510` → grid `0x4FDE5` → CALCSUPPORT doubled-coordinate read → LAINIT `0x2A3589+ID` property → participant bonus flag/row → combat parameter additions. Human “terrain” labels are unnecessary to preserve this numeric behavior. Unknowns: initial map-grid source, bounds/invalid ID behavior, route-dependent later mutations, unnamed properties and defaults, full SETLAND coarse-bit policy, and bonus-flag activation/skill ownership.
