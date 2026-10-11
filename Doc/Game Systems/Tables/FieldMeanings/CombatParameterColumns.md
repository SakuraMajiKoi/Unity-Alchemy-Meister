# CALCBTPARAM stat-column correction and mode selection

The raw effective CALCBTPARAM region `0x21C..0x3D8` establishes dynamic attack/defense columns and cross-side threshold contributions. [param-01/result.json](param-01/result.json) contains 64 passing cases over 62 interpreted raw instructions, with native evidence and script hashes. Reproduce with `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_parameter_fields.py" NEW_RUN_NAME`. The named directory must not exist.

Effective SYS4 ID `0x3431` resolves to original loose CALCBTPARAM.BIN, 10,564 bytes, SHA-256 `74AAD214966F3F929E0F7AFE5A1FE88C8597F9221D0683F52A7FD43777582D70`. The preceding equipment audit verified no-output VFS selection, and the new projector verifies original loose bytes, absence of higher-priority original overrides, exact equality with the Readable ENG_Patched BIN, and native operation contracts from pinned age.exe. Readable Docs indexes and numeric CALCBTPARAM disassembly were discovery sources. OpenMaid's typed indexing comparison is recorded in [RevisionFields.md](RevisionFields.md); no OpenMaid stat names are adopted.

## Exact lane-local transfer

Let `s` be the lane, restricted here to0 or1, `o=1-s`, `p=G[0xF29C8+s]`, and `R[c]=G[0x54062+p*14+c]`. Define `special(x) = (G[0x3A1C80+G[0xF29CA+x]] == 6 or == 10)`. These categories remain numeric enums with unknown human names.

Words `0x21C..0x261` choose `a=4` when `special(s)`, otherwise2. Words `0x261..0x2B4` independently choose `d=5` when `special(o)`, otherwise3. The same participant p supplies both values: the defense column selection depends on the **opposing action**, while the source row remains this lane's participant.

| Destination/update | Source | Source instruction words |
|---|---|---|
| `G[0xF29CC+s] += R[a]` | Revised column2 or4 | `0x2C0..0x2D9` |
| `G[0xF29CE+s] += R[d]` | Revised column3 or5 | `0x2E0..0x2F9` |
| `G[0xF29D0+s] += R[6]` | Revised column6 | `0x300..0x319` |
| `G[0xF29D2+s] += R[0]` | Revised column0 | `0x320..0x339` |
| `G[0xF29D4+s] += R[7]` | Revised column7 | `0x340..0x359` |
| `G[0xF29D4+s] += G[0x54670+p]` | Bounded condition accumulator | `0x360..0x375` |
| `G[0xF29D2+o] -= R[1]` | Revised column1 | `0x37C..0x3A3` |
| `G[0xF29D4+o] -= R[7]` | Revised column7 | `0x3AA..0x3D1` |

All updates wrap at32 bits. No scale or clamp occurs in this region. The projector stops before CALCSUPPORT; later action-vector additions and other modifiers are not covered here. Reading/alias rebinding uses raw operand types; it does not treat local/global pointer slots as scalar memory.

## Verified roles and withheld names

The following CALCDMG local transfer from [HitCriticalDamageContract.md](../../Combat/HitCriticalDamageContract.md) supplies an independent consumer: its local0 reads `0xF29CC[s]`, local1 reads `0xF29CE[o]`, local2 reads `0xF29D2[s]`, local3 reads `0xF29D4[s]`. Local2 and3 become the later hit/critical thresholds, while local0/1 participate in signed delta calculation after preceding scale operations.

Thus revised columns2/4 contribute to the acting quantity, columns3/5 to the opposing reduction quantity, column0 raises the acting hit bank, column1 lowers the opposing hit bank, and column7 both raises the acting critical bank and lowers the opposing critical bank. This supports numerical roles often associated with attack/defense/evasion, but does not establish the action categories' physical/magical names or displayed labels. Column6's role remains only a contribution to `0xF29D0`.

Counterexample: a synthetic row with distinct values in columns1,2,3,4,5 exposes mode selection. Action category6 selects column4 for its acting bank; an opposing category0 selects column3 for its reduction bank. Swapping the action categories selects2 and5. The 64 fixtures vary categories0/6/10/11 on both sides, both lanes and an overflowing initial bank value; all supplied globals are compared with independent equations.

## Retained earlier contradiction

[CALCARM-equipment-vector.md](../CALCARM-equipment-vector.md)'s earlier CALCBTPARAM table described fixed column1 adding to `0xF29CC` and fixed column2 adding to `0xF29CE`. That claim is contradicted by raw instructions `0x2C0` and `0x2E0`, whose final operands are **local column selectors**, and by the complete selector block above. The old report and its audit remain preserved as requested; their source pins, item stride, equipment addition and individual site-presence checks do not establish those mistaken field meanings.

The earlier simplified roles in [InitializerBounds.md](InitializerBounds.md) and the cross-link paragraph of [RevisionFields.md](RevisionFields.md) inherited that mapping and are superseded by this report. The raw INIT2 bounds and CALCREVISE formulas remain valid. The correct lower/upper bounds are column1 −99..200, columns2..7 0..200; those bounds alone cannot supply names.

Unknown: physical/magical category enum, labels/units, final bank caps/scales, `0xF29D0` downstream role, remaining columns8/9/13, and full forecast-versus-execution behavior. This is independent static research with synthetic raw-bytecode execution, not production runtime/native parity.
