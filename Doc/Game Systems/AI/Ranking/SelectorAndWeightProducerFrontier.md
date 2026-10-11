# Numeric selector list and BTRTN weight producer frontier

This audit follows the adjacent runtime-index cells around `G[0x52C20]`, the numeric producer of the `G[0x52C27]` selector cell, BTRTN’s `G[0x52C3A]` weight writes, and direct FIELD/SELACT call contexts. It does not establish enemy ownership, turn ownership, or complete AI behavior.

## Effective sources and inventory scope

Readable Docs indexes were consulted first: `kamidori-runtime-table-index.md` lists `G[0x52C20]` and its consumers; `kamidori-script-file-index.md` resolves the numeric script IDs; `kamidori-script-calls.csv` supplies the call sites. Then the read-only `VfsEntryProbe` was inspected and invoked with only the game root and numeric resource ID (no output path). Its executable SHA-256 is `209AC833EE326FFF7F731A0B1C0C02F980637B2531ADC25F2E677BB7FD3C721B`; source SHA-256 is `7B7CDDBFCFFE4DED05AC31DAB900F0ABFD09114C7B853E00295597832480B411`.

| Resource | Effective provenance | SHA-256 |
|---|---|---|
| CALCSCOPE `0x3447` | OriginalLoose `CALCSCOPE.BIN`, 6,960 bytes | `0543EABB621A801EF8FC029A46BA5DBC5A933C5148EABBB9550189293A1ADAF2` |
| BTRTN `0x3448` | OriginalArchive DATA1.ALF `@ 0x2DD84DE8`, 3,264 bytes | `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D` |
| FIELD `0x4547` | OriginalLoose `patch/FIELD.BIN`, 214,932 bytes | `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4` |
| SELACT `0x447F` | OriginalLoose `SELACT.BIN`, 32,024 bytes | `BCCA9B6F118B961B7580861C1EC061CAE9B82B26EFD3ADC3B2D5F4B4B3CF8480` |

The same probe pinned SETMVWORK and RTN_M018/M051/M052/M053/M054, all OriginalArchive entries. Their hashes and bounded numeric reference inventory are retained in [selector_alias_frontier.json](selector_alias_frontier.json). The scanner verifies every Readable source hash against these effective hashes before decoding offsets. Its SELACT parse stops at word 7834 at an unindexed numeric opcode; FIELD stops at word 52691. No conclusion covers instructions after those stops.

## CALCSCOPE produces a bounded list and count

The relevant CALCSCOPE word offsets, expressed below in hex, prove a concrete list/count layout:

- `0x000` writes `G[0x52C27]=0`.
- `0x090` clears `G[0x52C20]=0`; `0x095` writes `G[0x52C27]=1`.
- `0x09A` initializes `local[3]=0`; `0x0A2` increments it, `0x0A9` tests `local[3] < 7`, and the false branch at `0x0B0` exits this bounded path. The path can process at most six iterations, values 1 through 6.
- On the append path, `0x327` binds pointer 0 to address `G[0x52C20] + G[0x52C27]`. `0x32E` writes `local[7]` through that pointer; `0x333` increments `G[0x52C27]`; `0x33A` returns to the bounded loop.

Thus this path treats `G[0x52C27]` numerically as a compact append position/count initialized at one. It appends at most six values to `G[0x52C21..0x52C26]`, then leaves the count at no more than seven in `G[0x52C27]`. The append pointer indices are 1–6, so this specific indexed write does not alias the count cell at offset seven. The no-append case leaves the count at one. `local[7]`’s meaning remains unnamed.

This does **not** close every alias writer. CALCSCOPE also has bit-set (`0x135`) writes through `G[0x52C16] + local[0]` at words `0x088` and `0x31F`, and through `G[0x52C28] + local[0]` at `0x2DD`. The first base reaches the selector cell if its index is 17; the second reaches it if its index is -1. Those loop bounds depend on `local[10]/local[11]` loaded from other globals, whose complete domain is not established here. The `G[0x52C16]` bit-set path before word `0x090` is followed by a direct reset of `G[0x52C27]=1`; it cannot supply the final count on the described path. The later indexed bit-set routes remain a possible alias until those dynamic bounds are resolved.

Other selected scripts read or inspect the list, but no additional in-range indexed writer was established among fully decoded sources. BTRTN reads `G[0x52C20]+local[0]`; RTN_M018/M051/M052/M053/M054 and SETMVWORK use indexed lookups from the same base; SELACT has a pre-stop read path. FIELD contains indexed bit operations over other bases and reads the selector scalar. The static scan also checks direct writes, 0x6C/0x2D8 spans and typed-pointer copy candidates. Because SELACT/FIELD parsing has an unindexed-opcode frontier and calls can share global state, this is an inventory frontier rather than a proof that no other writer exists.

## BTRTN weight construction and dynamic callee selector

Before the loop, BTRTN clears 1,000 cells beginning at `G[0x52C3A]` with `0x6C` at word offset `0x040`. It compares `G[0x2A9B89]` with `342210`; the opposite numeric mode (`342211` or `342210`) is stored in `local[5]`. The 1,000-wide table row at `G[0x548C8 + local[5]*1000 + column]` supplies column 22, which chooses the default cell that receives 100 (`G[0x52C50]`/`G[0x52C4F]`, decimal `339024`/`339023`). Column 29 chooses the dynamic callee index: nonzero sets `local[2]=1`; zero copies `G[0x52C27]` into `local[2]`. The loop tests `local[0] < local[2]` and starts with index zero.

When the loop body reaches its weight write, the numeric chain is:

1. `local[6] = G[0x52C20 + local[0]]` (words `0x0D0/0x0D7`). `0x13F` at `0x0C2` computes a gate from `G[0x52C16 + G[0x3B2BAC]]` and the loop index; the following branch skips this weight body when its result is zero. The native semantic contract for `0x13F` remains outside this audit.
2. If `G[0x3A5330 + local[6]]` is nonzero, `local[8]` is that value minus one. Otherwise, `local[9]` is read from `G[0x53C48 + G[0x2A9B89]*3]`, then `local[8] = G[0x2DEB98 + local[9]]`.
3. `local[7] = G[0x53D42 + local[5]*8 + local[8]]` uses the raw 8-wide numeric vector at base decimal `343362`. The final coefficient is `G[0x3B2A8C + local[7]]`.
4. That coefficient is written to `G[0x52C3A + local[6]]` through a typed pointer at words `0x127`, `0x12E`, and `0x135`.

This recovers the weight producer as a numeric table path indexed by an 8-wide vector value, with an alternate `present-cell-minus-one` index path. It does not prove an authored resistance name for the eight cells, the semantics of the `0x13F` gate, or that every cleared weight is later refilled. The [ILINIT status definition contract](../../Combat/Modifiers/Definitions/ILINIT-status-definition-contract.md) independently warns that `0x3B2A8C` has no established initializer/default provenance.

The selector table has only numeric IDs `0x44B6..0x44BA` seeded into BTRTN local slots 11–15. The `0x61` call target uses the **address** of local slot 10 plus `local[2]`; indices 1–5 therefore resolve to the five RTN_B scripts. Since CALCSCOPE’s count can reach seven, a BTRTN path that copies count values 6 or 7 into `local[2]` would index local slots 16 or 17, which are not initialized by BTRTN’s table setup. Which BTRTN branch/path combinations are reachable with those counts remains unresolved; do not claim all values in the CALCSCOPE count range select a valid family member.

The owner of the `G[0x3B2A8C]` coefficients also remains unknown. BTRTN writes calculated cells at `G[0x52C3A+candidateID]`, but neither this producer nor the family table proves the candidate owner is an enemy or that the values are action ranking weights used on an enemy turn.

## Caller control flow and ownership frontier

The Readable call index has direct BTRTN calls from patched FIELD words 36128 and 36185 and SELACT words 1857 and 1884. It also lists CALCSCOPE calls from MVRTN word 186, FIELD words 13969/36182, and SELACT words 1849/1904.

At FIELD words 36104–36131, a branch tests `G[17034] & 1`; the taken arm sets `G[3877804]=0`, sets `G[0x2A9B89]=342210`, and calls BTRTN. The alternate arm reads two cells indexed by 342211 (`G[0x60CE0+342211]` and `G[0x60D12+342211]`), uses them as row/column inputs to `G[0x5293D]` with width 27, writes that result to `G[3877804]`, sets mode 342211, then calls CALCSCOPE, BTRTN, CALCOCC. These are concrete caller-supplied numeric modes and a derived selector value, not proof of faction or turn owner.

SELACT’s first BTRTN path writes `G[3877804]=0`, sets `G[0x2A9B89]=993736`, calls CALCSCOPE, then BTRTN. Its alternate path sets `G[3877804]=local[1049]`, calls BTRTN, then writes mode `993737` and calls CALCSCOPE. Those selector writes establish a selection/UI call context numerically, but no actor type or enemy turn phase is exposed by this bounded block. The correct current claim is a concrete producer/weight path and multiple callers with numeric context; the actor/turn owner remains open.

## Reproduction

Run `python "Doc/Game Systems/AI/Ranking/audit_selector_aliases.py"` to regenerate the owned JSON snapshot, or use `--verify` for a no-write check. It verifies ten effective-source pins, inventories direct/indexed references and span candidates in numeric instructions, checks critical CALCSCOPE/BTRTN raw tuples, and projects three bounded CALCSCOPE append patterns plus four BTRTN weight/control patterns. It is static numeric analysis only: no game/runtime/native execution. The SELACT/FIELD parser stops, dynamic pointer bounds, `0x13F` semantics, arbitrary external writers, and branch reachability remain explicit unknowns.
