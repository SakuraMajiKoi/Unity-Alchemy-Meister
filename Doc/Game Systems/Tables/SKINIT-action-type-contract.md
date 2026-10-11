# SKINIT numeric definition and CALCDMG action-type branch

Scope: effective patched SKINIT numeric writes, their numeric destination formulas, and the bounded CALCDMG lookup/branch at words `0x11F`–`0x178`. This establishes table structure and arithmetic-mode selection; it does not assign human names to categories or parameters. Run [SKINIT-action-type-audit.py](SKINIT-action-type-audit.py) from the repository root to reproduce the hash, effective-VFS, opcode-site, and raw-sample checks.

## Effective source and candidate indexes

SYS4 ID `0x450B` resolves through the existing read-only VFS probe to `Original Translated Game/patch/SKINIT.BIN`, with length 124,940 and SHA-256 `6EABA497F5F9A29967A12C422729D9204FE14DE27F394B2CE8CE21280F956989`. No output path is passed. Probe source and executable identities are pinned by the audit; its two-argument path only reads the system index and resolves/hashes bytes. The effective hash matches `Doc/Readable_BIN_Files/ENG_Patched/patch/SKINIT.bin` and the source hash declared in its `.TXT` disassembly.

The CALCDMG consumer is independently pinned too: SYS4 ID `0x3435` resolves to original loose `CALCDMG.BIN`, length 22,720, SHA-256 `D47F30B8AFA9DDF5382B73D0DC790A29E7379C8B632336C20C7880460A0F78A9`, matching the Readable ENG_Patched BIN and its disassembly source identity.

Readable indexes are useful discovery candidates, not semantics. The script-file index gives `0x450B`; the database-column index lists `type3:0x3A1C80+id` and `type3:0x3ACC48+id*10`, and the runtime table index lists `0x3A1C80` with `CALCDMG` among its consumers. CALCDMG's actual numeric accesses below independently verify the first base. The apparent 10-cell row formula at `0x3ACC48` is consistent with CALCDMG's `0x12C` width 10 access, but its runtime row key is local integer 11; the inspected code does not equate that key with the action ID used for the category lookup. Keep that linkage open.

## Verified numeric mapping

The patched SKINIT initializer writes category value `c` directly to `GInt[0x3A1C80 + id]`. It also writes definition cells directly to `GInt[0x3ACC48 + id*10 + column]`. The latter is a 10-cell stride in the initializer/index candidate and is read as a width-10 row at the cited CALCDMG sites. Sparse writes are retained as sparse: no absent cell is inferred to be zero.

Two samples were independently decoded from raw effective BIN instructions, cross-checked against indexed byte offsets and the JSONL numeric write records:

| Numeric ID | `0x3A1C80 + id` | Authored `0x3ACC48 + id*10 + column` cells |
|---:|---:|---|
| 421 | 6 | column 0 = −5; column 4 = 3; column 6 = −2 |
| 723 | 10 | column 0 = 20; column 4 = 10 |

The audit decodes `mov` literals and subtract-from-zero writers for negative values and fails on byte, destination, opcode, value, or hash mismatch. These values establish numeric authored rows, not field names or units.

## CALCDMG consumer link

In effective patched `CALCDMG.TXT`, word `0x11F` reads `GInt[0xF29CA + GInt[0x3B2BAD]]` into a local pointer; word `0x126` then reads `GInt[0x3A1C80 + that value]`. Thus `0x3A1C80` is a verified action-ID-to-category lookup in this path. The neighboring reads compare two such looked-up category values against exactly 6 and 10.

If either comparison matches, words `0x157`–`0x161` set local integers 6, 7, and 8 to `(4,5,1)`. Otherwise words `0x169`–`0x173` set them to `(2,3,0)`. The later inspected loop uses local integer 6 as column operand in a `0x12C` read from base `0x3ACC48`, row local integer 11, width 10 (word `0x7D6`). This proves a category-controlled arithmetic-mode/column-selection path. It does **not** prove labels such as magical/physical, any skill name, or that the accessed row 11 key is the same as the earlier action ID.

Native dispatch CSV pins opcode `0x61` to handler `004277a0`; `Doc/Sys4ScriptFormat.md` documents the evidence-backed pointer binding contract for `0x61`, while `0x12C` resolves row-major `row*width+column`. Those native contracts support reading the disassembly operands as address expressions. OpenMaid's cross-title semantic labels remain hypotheses and are not used to name these Kamidori numeric categories or columns.

## Confidence and unknowns

**Verified:** effective patched SKINIT provenance/hash; initializer destination formulas for the sampled cells; two raw numeric rows across category 6 and 10; CALCDMG's `GInt[0x3A1C80 + actionId]` lookup; exact category predicates and exact local mode tuples; width 10 and the concrete `0x3ACC48` access in the following loop.

**Unknown:** authored meaning of category values 6 and 10; names, units, sign conventions, scaling, and complete meaning of `0x3ACC48` columns; whether its local row key maps to action/skill IDs in other execution states; sparse/default behavior; and any relationship inferred only from UI or English names. No item or dialogue text was inspected for this audit, and no original program or script was executed.
