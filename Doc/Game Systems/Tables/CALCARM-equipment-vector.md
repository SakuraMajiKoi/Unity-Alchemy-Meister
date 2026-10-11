# CALCARM equipment vector audit

Scope: one numeric item/equipment table, limited to the CALCARM consumer and two ITINIT examples. This is a structural audit, not a complete item schema or a runtime calculation claim. The repeatable extractor is [equipment-modifier-audit.py](equipment-modifier-audit.py).

## Pinned evidence

The original SYS4 index maps numeric ID `0x4452` to `CALCARM.BIN`. The existing read-only `VfsEntryProbe` resolves that ID against `Original Translated Game/` to `DATA1.ALF @ 0x4F2FD7BC`, length 3948, SHA-256 `BCCB6660A0A604D8CF8506A10D76F549436508DF0321AA054053CE78A91DA072`. The hash exactly matches `Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALCARM.BIN`; its adjacent `CALCARM.TXT` declares the same source hash and 149 instructions. The probe reports archive provenance, establishing that no higher-priority loose/patch CALCARM override wins in the original tree.

The original SYS4 index maps numeric ID `0x450A` to `ITINIT.BIN`. The same probe resolves it to `Original Translated Game/patch/ITINIT.BIN`, length 297032, SHA-256 `745D2561EAF1F1BCE77B03CF3B210D999C1910BB16C0BE50016106CE78A344AF`, matching `Doc/Readable_BIN_Files/ENG_Patched/patch/ITINIT.bin`. This establishes the winning loose-patch override. The Readable file index identifies this patched source as selected; `kamidori-database-records.jsonl` retains direct authored writes. Runtime-table and database-column indexes list `0x3054C8`, width/stride 14, and CALCARM/CALCREVISE/INFO3 consumers. These indexes are discovery aids; labels below come from code use, not their candidate labels.

For the combat formula consumer, SYS4 ID `0x3431` resolves to original loose `CALCBTPARAM.BIN`, hash `74AAD214966F3F929E0F7AFE5A1FE88C8597F9221D0683F52A7FD43777582D70`, matching the pinned `ENG_Patched/CALCBTPARAM.TXT` source identity. It calls the following numeric formula path.

## Verified layout and access

CALCARM instruction word `0x17` (file byte `0x98`) performs opcode `0x12C` against `GInt[0x3054C8]`, keyed by item ID `GInt[0x2D2846]`, width 14, column 0. It copies the returned cell to `GInt[0x2A9B79]` through opcode `0x1B0` at word `0x27` (byte `0xD8`). Later the loop at words `0x28B`–`0x2B9` indexes the same table by a row ID held in local pointer `0x9`, iterates columns 0–13 and adds each looked-up cell to the corresponding cell in the vector rooted at `GInt[0x2A9B79]` (two `0x61` lookups then integer add). This verifies a 14-cell item vector and a componentwise additive use in this calculation path.

The opcode census maps SYS4433 `0x12C` to native handler `00429c80` (five operands), `0x1B0` to `00427de0` (three operands), and `0x61` to `004277a0` (three operands). The native export `Tools/Artifacts/CombatC0/Native/opcode-12C.txt` shows `00429c80` calling native integer readers with operand indices 4, then 3, multiplying those results, then reading operand 5 and adding it. This independently confirms the `row*width+column` address formula and guards against swapping row and width. `Doc/Sys4ScriptFormat.md` documents `0x12C` as row-major indexing and `0x1B0` as contiguous integer-cell copying; CALCARM's operands and strides fit those contracts. The census still marks full handler contracts unassessed, so native identity does not establish every edge case.

Two distinct consumers reinforce the raw-vector interpretation. Effective loose `CALCREVISE.BIN` (`0x343D`, hash `E8DDEE4B02EE021AB4D69813DD3AACC239A7472509B5B892511BBC9B2067F662`) at word `0x341` indexes `0x3054C8` by item ID, width 14, and a looped column; it adds that cell to the matching column of a participant runtime vector (`0x54062 + participant*14 + column`) to build a revised result. Effective patched `INFO3.BIN` (`0x44FA`, hash `3B5E1175ED376DA324D2A0E9080CD9831F549F6EC2CFE99A241E8043518D6BC5`) at words `0x17C9`–`0x18FD` reads selected columns (0–12, with gaps) from the same item row and passes values to a numeric UI renderer at fixed positions. That proves presentation reads, not field labels. These reads corroborate the stride and practical role; they do not establish meanings for the columns.

## Formula links and semantic limit

For each `c` from 0 through 13, CALCREVISE's exact numeric transfer is:

`runtime[global-int[0x2A9B89], c] := runtime[global-int[0x2A9B89], c] + item[global-int[0x2D2846], c]`

Both lookups use width 14. The loop performs integer addition directly; no multiplier, division, min/max, or clamp occurs in this table-to-runtime transfer.

CALCBTPARAM then consumes five cells of the runtime vector in separate additive parameter banks. In the two-lane loop (`local-int[0]` selects lane and `local-int[5]` supplies the runtime row), the observed mapping is:

| Item-vector column | CALCBTPARAM operation | Verified interpretation |
|---:|---|---|
| 1 | `F29CC[lane] += runtime[row,1]` | Adds this cell unchanged into intermediate bank `0xF29CC`. |
| 2 | `F29CE[lane] += runtime[row,2]` | Adds this cell unchanged into intermediate bank `0xF29CE`. |
| 6 | `F29D0[lane] += runtime[row,6]` | Adds this cell unchanged into intermediate bank `0xF29D0`. |
| 0 | `F29D2[lane] += runtime[row,0]` | Adds this cell unchanged into intermediate bank `0xF29D2`. |
| 7 | `F29D4[lane] += runtime[row,7]` | Adds this cell unchanged into intermediate bank `0xF29D4`. |

For columns 1 and 2, this is independently supported by both the all-column CALCREVISE transfer and their distinct CALCBTPARAM destinations. The same corroboration applies to columns 0, 6 and 7. The authored signed examples therefore remain signed through the equipment-to-runtime transfer; CALCBTPARAM's shown additions apply no scale before these intermediate-bank updates. Later operations consume those banks, so this local evidence cannot establish final damage/stat scaling or caps.

INFO3 is a presentation consumer. It reads selected values from the same row and sends them to a numeric UI renderer; the text labels are carried by other lookup paths. A displayed position or separate label lookup does not prove a gameplay formula role. No label text was inspected here. The five formula links above are exact numeric roles, not human stat names; the meaning of the remaining nine cells and semantic names of all fourteen remain unproved.

## Sample authored cells

Direct writes in the effective patched ITINIT source at `0x3054C8 + item_id*14 + column`. The extractor cross-checks each indexed byte offset against the raw instruction operands in the effective ITINIT BIN; it evaluates `mov` literals and signed `sub(0,n)` writes rather than trusting JSONL values alone.

| Numeric item ID | Written columns (zero-based) | What the path proves |
|---|---|---|
| 112 | 1=5, 3=−1, 5=−1, 6=1, 8=1, 10=5, 12=3 | Authored literal instructions at bytes `0x21A0`–`0x2228`; the negative values are encoded as subtract-from-zero operations. |
| 113 | 0=−5, 1=−10, 2=3, 6=−2, 11=3 | Authored literal instructions at bytes `0x24E8`–`0x2550`; same direct table and mixed signs. |

The table is sparse in authored writes. An absent write is not verified as zero or a default. The `Iron Hammer` name at IDs 1000 and 1952 is a deliberate identity warning: equal display names do not imply equal item IDs. Both have column 0=90 here; other authored columns differ. Keep numeric IDs as the key and do not merge by name.

## Boundaries and open fields

**Verified:** effective source identities for CALCARM, ITINIT, CALCREVISE and INFO3; base address, ID-keyed row formula, stride 14, CALCARM read/copy/add path, two raw sample instruction tuples, second consumer access, and native dispatch/evaluation ordering.

**Inference:** this is an equipment modifier vector, inferred from the CALCARM function name, the selection of item ID `0x2D2846`, related CALCREVISE/INFO3 use, and its addition to a participant-like 14-cell vector. The structural evidence alone does not establish which item categories are eligible on every route.

**Unknown:** human-readable meanings for columns 0–13, units/scaling, whether every column is consumed on all paths, category/slot eligibility rules, conditional initializer outcomes, and downstream caps/clamps. Do not label these columns attack/defense/etc. from their magnitudes. This audit does not run the original executable or execute scripts.

## CALCREVISE entry copy contract (numeric roles only)

The effective loose `CALCREVISE.BIN` identity above is also the `ENG_Patched/CALCREVISE.TXT` source hash (`E8DDEE4B02EE021AB4D69813DD3AACC239A7472509B5B892511BBC9B2067F662`). In words `0x00`–`0x15`, it reads `GInt[0x53C16 + GInt[0x2A9B89]]`, masks with `0x00800001`, compares the result for equality with exactly `1`, and branches to word `0x6D` on inequality. The proven branch predicate is therefore `(value & 0x00800001) == 1`; authored meanings of either bit are unknown.

On the equality branch, `0x63` binds local pointer 0 to row `GInt[0x2A9B89]`, width-8 table `GInt[0x53ED2]`, and pointer 1 to width-8 table `GInt[0x53D42]`; `0x1B0` copies 8 integer cells from pointer 0 to pointer 1. It then binds pointer 0 to width-14 table `GInt[0x5431E]` and pointer 1 to width-14 table `GInt[0x54062]`, copying 14 cells in the same direction. On the inequality branch, those source/destination pairs reverse: `0x53D42 -> 0x53ED2` (8 cells) and `0x54062 -> 0x5431E` (14 cells). These are copy directions, not additions.

The pointer/value distinction is verified by native evidence: opcode `0x63` dispatches to `00427840`, which resolves operand 2 through `004261A0` and passes the resulting address to `00416810` to set pointer operand 1. Native `00416810` only accepts pointer-typed VM slots in this route; the separately executed `0x1B0` handler copies cell contents. Thus `0x63` transfers an alias/address, not the pointed-to integer value. The script disassembly and native artifacts are [CALCREVISE.TXT](../../Readable_BIN_Files/ENG_Patched/CALCREVISE.TXT), [opcode-063.txt](../../../Tools/Artifacts/OpcodeBatch/native-060-06C/opcode-063.txt), [function-004261a0.txt](../../../Tools/Artifacts/CombatC2h2/NativePointerClock/function-004261a0.txt), and [array-copy-core.txt](../../../Tools/Artifacts/OpcodeBatch/array-copy-core.txt). The `0x12C` width/row evaluation contract remains independently pinned above.

## Following modifier-loop sources

After the copy branch, the entry block zeros the row cells at numeric bases `0x54670` and `0xFD30F`. For each lane `c=0..2`, the next loop checks `GInt[0x2A9B6E+c]`: a negative value selects literal zero; otherwise it reads `GInt[0x53C48 + row*3 + c]` into a local candidate. For `c=2`, the candidate is conditionally replaced through numeric links `0x53BB2[row] -> 0x2B6A94[...] -> 0x642C9[...] -> 0x2DF368[...]`, with guards from `0x60CAE[row]`, row equality to zero, and `-1` checks. Where the selected candidate is not `-1`, CALCREVISE temporarily places it in `GInt[0x2D2846]` and calls CALCARM (`0x4452`), then adds `GInt[0x2A9B71+c]` to the corresponding width-8 `0x53D42` cell and `GInt[0x2A9B79+c]` to the width-14 `0x54062` cell. This establishes the nearest concrete field sources for those additive updates; the arrays' semantic names and the authored meaning of the entry predicate remain unknown.

The next bounded numeric loops show additional sources without implying semantic labels: a 30-cell loop reads `0x60D44[row, i]`, bounds a derived index by 4, uses `0x3B2366`/`0x3A2838`/`0x548C8`, and conditionally adds a value into `0x54062[row, i]`; an 8-cell loop clamps values read from `0x53D42[row,i]` to the interval `[0,11]`; a 14-cell loop compares `0x54062[row,i]` with `0x2A2DC3[i]` and, on the alternate path, with row 1 of `0x2A2DA7`, potentially assigning between the values. The following 3-cell loop compares cells 10–12 of `0x54062` with `0x545DA[row,*]` and conditionally copies the smaller value. These are exact numeric bounds/branches only; they do not identify the arrays as terrain, status, or UI fields absent independent provenance. `CALCREVISE.TXT` offsets are the primary reproducible source; raw effective bytes hash is checked by the audit script.

## Reproduction

From the workspace root, run `python "Doc/Game Systems/Tables/equipment-modifier-audit.py"`. It calls the hash-pinned compiled `VfsEntryProbe.exe` with the original root and IDs `0x4452`, `0x450A`, `0x343D`, `0x44FA`, and `0x3431`, with no output-file argument. The pinned probe source only writes bytes when its argument count is three; this invocation supplies two application arguments. It reads indexed ranges in memory and reports provenance, length, and hash. The script fails on source/hash/site/dispatch/value mismatches, compares effective consumer hashes with their Readable candidates, and decodes sample numeric writers directly from effective ITINIT bytes using indexed instruction offsets. It also pins CALCBTPARAM accesses and each of the five specified read/add pairs. The `Original Translated Game/` files remain read-only.
