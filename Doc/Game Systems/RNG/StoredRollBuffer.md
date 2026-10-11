# Stored-roll table and cursor audit

## Result

The hash-verified effective FIELD script contains one conditional refill loop for the 50×20 table at `global-int[0x4F9DC]`. A second direct producer appears in the selected COMMITBTL ALF archive candidate listing and writes 20 cells in one row; its effective VFS identity has not been independently pinned here. Both inspected listings show opcode `0x0060` with bound 100 at the writer sites. The 13 recognized cursor-advancing sites in the selected numeric listings look up a table cell and advance `global-int[0x534D4]` modulo 20; those table reads do not themselves call opcode `0x0060`.

This is a static contract for these numeric VM instruction streams, not a claim about all runtime routes, native aliases, saves, or initialization behavior.

## Pinned evidence

The effective FIELD input is `Ported Game/Original Game/patch/FIELD.BIN`, SHA-256 `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4` (214,932 bytes). `Original Translated Game/patch/FIELD.BIN` has the same hash. The selected ENG_Patched source and converted numeric instruction listing are pinned to that hash in `_bin_conversion_manifest.json`; listing SHA-256 is `4528f9af3d7e37e8f4eecd7aab6005c8e1bbe9b4988212b408980f8c34f55bf3` (8,563 instructions). The audit also reads little-endian words at the corresponding offsets from the effective BIN and checks the opcode and operand fields against the typed listing.

COMMITBTL resolves through the indexed overlay to `Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/COMMITBTL.BIN`, SHA-256 `487a225012c8ce579b956025e579a2cfd43d15073fed29c01a9ec719c1abd8b3`; its numeric listing hash is `359b789b9a679bee0eadecf51f88384cfa97d0119567416ce306ff887f10babd`.

## FIELD conditional 50×20 refill

At FIELD byte `0x24F18`, opcode `0x5A` writes `local-int[0x542B] = (global-int[0x4FDCB] == 1)`. The local is the destination, not a comparison input. The following `jcc` at `0x24F34` selects operand 2 when this boolean is nonzero and operand 3 when zero. Operand 2 is target sentinel -1, meaning fallthrough; operand 3 is label `0x94A4`, meaning skip the refill block. Therefore global `0x4FDCB` exactly equal to 1 enters refill; other values skip it. No wider meaning is assigned to this gate global.

Within that block, `local-int[0x2F86]` is initialized to zero and bounded by 50 at byte `0x24F8C`. The inner `local-int[0x2F5D]` counter is bounded by 20 at `0x25000`. The outer counter advances around the inner loop, so the visit order is rows `0..49`, each with columns `0..19`.

At byte `0x25038`, opcode `0x12C` receives the typed operands `local-ptr[3], global-int[0x4F9DC], local-int[0x2F86], int(20), local-int[0x2F5D]`. At `0x25064`, opcode `0x60` receives `local-ptr[3], int(100)`. Thus one bound-100 gameplay CRT draw is made for each visited cell, then stored through the returned cell pointer. A taken refill executes 1,000 such calls. The order here is based on the observed script counter nesting and operand order; no additional physical table-layout formula is asserted.

## Other direct producer and static census

The selected COMMITBTL ALF archive candidate listing has instructions at `0x24B0` and `0x24DC` pairing a `0x12C` lookup into `global-int[0x4F9DC]` with an immediate opcode `0x60` call using bound 100. Its loop counter `local-int[0]` begins at zero, has a `<20` condition at `0x2478`, and advances at `0x245C`; the listing therefore visits 20 cells in row `global-int[0x538C3]`. This is a candidate 20-cell producer, separate from the verified FIELD refill. No effective VFS claim is made for this COMMITBTL candidate.

The nine selected gameplay numeric listings contain 24 direct `0x12C` references to `global-int[0x4F9DC]`: ADDEXP (2), BTL (7), BTRTN (1), CALCDMG (4), CALCILL (1), COMMITBTL (2), DIG (1), FIELD (5), and RTN_B001 (1). This is not a nine-resource effective-VFS census. In the selected listings, two sites feed opcode `0x60` as writers (the effective FIELD site and the COMMITBTL archive candidate); the other 22 pass/use the pointer as a value. The 13 recognized cursor-advancing sites occur in BTL (7), CALCDMG (4), CALCILL (1), and COMMITBTL (1). This static count does not assert exactly 13 draws on a gameplay route.

Across those same nine selected numeric listings, the audit finds 39 direct mentions of cursor global `0x534D4`, including 13 `ADD cursor, 1` and 13 `MOD ..., 20` operations. At each recognized site, the table lookup uses the current cursor first; then the incremented cursor is reduced modulo 20 and stored. Therefore cursor wrap is script-level modulo-20 wrap after consumption. No direct `MOV global-int[0x534D4], 0` occurs in these selected listings. Initialization/reset through another global alias, native code, or other unexamined resources remains unknown.

The two writer sites are gameplay CRT draws via opcode `0x60`. The cursor consumers use opcode `0x12C` to read stored values and the `ADD`/`MOD` operations to advance the index. Static proximity/counting does not establish that every consumer route follows a refill in the same battle or scene.

## Retained branch interpretation failures

The first note mistook the EQ destination for an input and described equality between a local and global. A later correction incorrectly treated target sentinel -1 as a true comparison value and inverted the branch. Primary review of all seven raw EQ words and all seven JCC words plus the native A0 contract falsified both interpretations. The explicit truth-table check in the audit distinguishes gate values 0, 1 and 2; only 1 falls through into refill. These are research interpretation defects, not game/runtime failures.

## Reproduction and scope

Run `python 'Doc/Game Systems/RNG/audit_field_stored_roll.py'` from the repository root. The read-only audit checks the FIELD BIN hashes and little-endian opcode/operand words at key offsets, manifest/listing hashes, the refill loop/gate, the nine selected listings' reference counts and pointer flow, cursor increment/modulo operations, and absence of a direct cursor zero-set in those listings. It prints only summary results and addresses.

A first-pass hypothesis treated FIELD as the only writer; the COMMITBTL archive-candidate listing at `0x24B0/0x24DC` falsified that count. A broader `Readable_BIN_Files/**/*.TXT` scan was also tried during exploration and discarded as out of scope; it is not in the audit and no whole-game census or reset claim is based on it. The conclusions above rely on actual effective FIELD BIN bytes and the nine explicitly selected gameplay resource listings, with COMMITBTL effectiveness unresolved. Protected Room, Gallery, and Replay content was not examined.
