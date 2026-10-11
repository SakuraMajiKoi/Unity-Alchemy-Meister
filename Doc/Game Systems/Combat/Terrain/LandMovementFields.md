# Land-cell movement fields and combat join

The effective LAINIT initializer (`0x450E`, patch3828 bytes, SHA-256 `1BC2BB66F34A3CD7E6E21548DFC06F9C146922E960FC70282F298E51F1AEC019`) supplies sparse literal writes to four adjacent numeric tables. The Readable candidate is byte-identical to effective VFS input. This audit parses176 executable instructions without decoding strings and extracts89 selected authored cells, including26 movement-cost cells.

| Base / width | Observed role | Evidence limit |
|---|---|---|
| `G2A3561`, one cell per ID | Numeric classification tested by SETLAND/MVSEEK, including tests against0/3 | No displayed terrain or movement-mode enum name established |
| `G2A3589`, one cell per ID | Property used by CALCSUPPORT to choose potential bonus row40+property | Participant activation flag and row48 override still apply |
| `G2A35B1`, one cell per ID | MVSEEK cost source when participant flags1 and3 are both zero | Nonzero OR of those flags selects literal1; an independent three-condition gate can multiply the resulting cost by3 |
| `G2A35D9`, two cells per ID | Indices used for participant `G548C8` flag lookups in MVSEEK | Complete allow/block predicate and all initializer defaults remain unresolved |

Selected direct authored cells demonstrate that classification, combat property and cost are separate fields:

| Cell ID | Classification | Property | Cost | First flag index |
|---|---:|---:|---:|---:|
| 7 | 1 | 3 | 2 | 2 |
| 8 | 1 | 3 | 1 | unknown |
| 18 | 1 | 2 | 3 | 8 |
| 19 | 2 | 2 | 3 | 8 |
| 27 | 1 | 5 | 2 | 7 |
| 28 | 2 | 5 | 2 | 7 |
| 33 | 2 | 3 | 2 | 2 |
| 34 | 2 | 3 | 1 | unknown |

“Unknown” means this bounded scan found no direct literal write to that cell. It does not mean zero, absent field or unreachable. All source words/slots and89 extracted cells are retained in [movementfields-01/result.json](movementfields-01/result.json); the table above is a selected view, not the complete schema.

For example, SETLAND can publish18/19 into `G4FDE5`, the width53 doubled-coordinate grid. CALCSUPPORT then reads their property2 and may select bonus row42, while MVSEEK reads their authored cost3 unless its flags select literal1. The same numeric IDs7/8 have property3 but different costs2/1. No human terrain name is guessed from these patterns. See [LandPropertyLinkage](LandPropertyLinkage.md), [CoordinateBonus](CoordinateBonus.md) and the [movement projection](../../RNG/Routes/FieldConsumers/Movement/MVSEEK-Field8-and-StoredRollOrdinal.md).

Reproduce: `python -B "Doc/Game Systems/Combat/Terrain/audit_land_movement_fields.py" NEW_RUN_NAME`. Writes are confined to an exclusive new research output folder. This is literal-table extraction and authentic numeric consumer linkage; it does not execute the full initializer, movement queue, native process or game runtime. The existing land-property/MVSEEK reports supply native operator and scoped OpenMaid comparison evidence. Initialization reachability, later writes, valid ID extent and unnamed flags remain open.
