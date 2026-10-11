# Authored coordinate-bonus rows42 and48

[CoordinateBonus.md](CoordinateBonus.md) recovers the map-coordinate selection rule: property2 with its participant flag selects row42, while the overriding flag selects row48. The new extractor follows those two rows into effective SKINIT without decoding its strings.

Effective SYS4 `0x450B` is original patch SKINIT.BIN, 124,940 bytes, SHA-256 `6EABA497F5F9A29967A12C422729D9204FE14DE27F394B2CE8CE21280F956989`. Read-only VFS resolution and exact Readable ENG_Patched match are checked. The script-file index supplies the5,404-instruction boundary; the extractor parses exactly that many numeric instructions, never parses the subsequent string pool as bytecode, and retains only direct literal writes to the selected numeric cells.

Reproduce: `python -B "Doc/Game Systems/Combat/Terrain/audit_bonus_rows.py" NEW_RUN_NAME`. [rows-01/result.json](rows-01/result.json) records six selected writes, word/file offsets, source provenance and script identity. This is extraction of authored instructions, not execution of initialization. An absent write remains unknown.

| Bonus row | Column0 at `0x3ACC48+row*10` | Column1 | Scalar at `0x3AF358+row` | Writer words |
|---:|---:|---:|---:|---|
| 42 | 10 | 10 | 5 | `0x5C3`, `0x5C8`, `0x5CD` |
| 48 | 10 | 10 | 5 | `0x70D`, `0x712`, `0x717` |

The native MOV/arithmetic/indexing evidence in the linked coordinate/parameter audits supports the consumers. When these particular written values are present and the respective bonus flag is enabled, the selected-cell contribution adds10 to this lane's hit bank, subtracts10 from the opposing hit bank, and adds5 to this lane's critical bank through the extra scalar. This is an additive contribution to intermediate banks; final hit/critical thresholds can receive further modifiers and caps. No final percentage or chance claim follows from this subset.

The seven other ten-vector columns and their defaults are not established by these six literal writers. Row42 and48 having identical selected fields does not merge their IDs, flags or priority. Unknowns: conditionally executed initialization, flag activation owner, map property2's authored name, later mutations, complete bonus vectors, and the grid/property initializer chain needed to promote “terrain” from inference to verified ownership.
