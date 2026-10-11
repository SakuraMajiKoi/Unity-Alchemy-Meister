# ADDILL numeric effect application and revision order

This audit follows one complete numeric mutation path through ADDILL, ADDILLSUB, and the next CALCREVISE call. Numeric IDs and storage locations are primary; no effect enum or field receives a human label from genre or table magnitude. The reproducible audit is [ADDILL-status-effect-audit.py](ADDILL-status-effect-audit.py). It hashes effective candidates, invokes only the pinned no-output VFS probe with a 30-second timeout, decodes all bounded instruction tuples from BIN, and executes the ADDILLSUB instruction stream in a small interpreter over synthetic tables.

## Effective identity and call chain

The Readable script-file index maps ADDILL to SYS4 `0x343C`, ADDILLSUB to `0x4439`, and CALCREVISE to `0x343D`. Effective VFS evidence resolves the first two from `DATA1.ALF`: ADDILL at `0x2DCF1654`, length 104 bytes, SHA-256 `51980C9A88CBB9BF07E894F9C981517EC86D1ABD14FE27D7D8B9EC4648333F86`; ADDILLSUB at `0x4EF22360`, length 1,816 bytes, SHA-256 `767C0B1BC3629E089D22FF9CC5AACB0298A3D64A1497522C9AF4E9FEF5655446`. Both match the Readable ALF candidates. CALCREVISE resolves as the loose `CALCREVISE.BIN`, length 8,856 bytes, SHA-256 `E8DDEE4B02EE021AB4D69813DD3AACC239A7472509B5B892511BBC9B2067F662`, matching `ENG_Patched` Readable bytes.

ADDILL's five raw instructions are `0x1F4`, call `0x4439`, call `0x343D`, `0x1F5`, exit. Therefore every ordinary return from ADDILLSUB is followed by CALCREVISE for the same current unit selector in `G[0x2A9B89]`. The 55-instruction ADDILLSUB program has early numeric guards that may leave its body without applying the later cells; the wrapper still proceeds to CALCREVISE after the subroutine returns.

## ADDILLSUB effect-cell behavior

Let `u = G[0x2A9B89]`, `s = G[0x3B2238]`, `v = G[0x3B2239]`, `D = G[0x60D44 + 30*u + s]`, and `C = G[0x618FC + 30*u + s]`. ADDILLSUB first reads the selector at `G[0x53BB2+u]`, then a second selector through `G[0x2B5EDC+selector]`, and the slot column at `G[0x3B223A+s]`. If `G[0x3B2A98 + selector2*10 + column] == 0`, it exits without mutation. A second guard reads `G[0x3B2258+s]` and then `G[0x548C8 + 1000*u + thatValue]`; a nonzero result exits.

For inputs that pass those guards, the interpreter verifies the following ordered operations:

1. `D1 = wrap32(D + v)` is written to the `0x60D44` cell.
2. If signed `D1 < C`, write `D1 = C`.
3. If signed `D1 > 5`, write `D1 = 5`. There is no separate lower clamp; a negative `C` can preserve a negative result.
4. If `D1 == 0`, write zero to `G[0x61320 + 30*u + s]` and exit this subroutine.
5. Otherwise, if `D1 == C`, write `-1` to that `0x61320` cell and exit.
6. Otherwise, form `candidate = G[0x3B22D0 + 5*s + (D1-1)]`. For `v < 0`, compare the current `0x61320` cell with `candidate`; write the candidate only when current is signed-greater than candidate. For `v >= 0`, write the candidate unconditionally.

Thus the negative-input path uses a strict signed comparison and can only move the target cell downward or leave it unchanged; it does not subtract `v` from the target. Its table subscript is based on the post-floor/post-cap `D1-1`. If `D1` is nonzero but equal to `C`, the `-1` sentinel branch occurs before this table lookup. These are numeric behaviors only; the meaning of the `0x61320` cell, selectors, and five-column `0x3B22D0` values remains unknown.

The interpreter fixtures demonstrate: `v=-1, D=4, C=2` yields `D1=3`; with current cell 3 and candidate 8 it stays 3, while current 9 and candidate 2 yields 2. A positive input `v=3, D=4, C=0` yields `D1=5` by the cap and writes candidate 7. `v=1, D=0, C=1` yields the `-1` sentinel; `v=-1, D=0, C=0` clamps to zero and clears the target cell. These values are synthetic, not authored records.

## CALCREVISE consumer and its bounds

After ADDILLSUB returns, CALCREVISE loops `s=0..29` for the same `u` and reads `v = G[0x60D44 + 30*u + s]`. This proves that ADDILLSUB's `0x60D44` mutation is directly consumed by the following revision call; no direct CALCREVISE read of the ADDILLSUB `0x61320` cell appears in its bounded source. The wrapper establishes order, while that missing read leaves any more specific causal interpretation of `0x61320` open.

For each nonzero `v`, CALCREVISE computes `k = wrap32(v-1)` and clamps only its upper side: if signed `k>4`, set `k=4`. It then visits nine entries `j=0..8` at `G[0x3B2366 + 45*s + 9*k + j]`. Each nonzero entry is added, with 32-bit integer addition, to column `j` of `G[0x54062 + 14*u + j]`. No lower clamp is applied to `k`; negative `v` can therefore produce a negative column calculation, whose allocation behavior is not covered here.

For that slot, CALCREVISE also computes `inc = trunc_toward_zero(G[0x3B28AC+s] * (k+1) / 5)` in that operation order and adds it to `G[0x54670+u]`. The resulting `0x54670` cell is clamped to `[-99,200]`: values below `-99` become `-99`, values above `200` become `200`; equality is retained. This is a distinct accumulated cell from the nine `0x54062` additions. The task-local table and native opcode pins prove integer multiply/divide/add and signed comparison order; labels for the nine columns and the accumulator remain unknown.

## Verification and limits

The audit checks all 55 ADDILLSUB and 322 effective CALCREVISE instruction tuples against their BIN bytes, pins the source-file and index hashes, verifies native dispatch for pointer lookup, arithmetic, equality, signed comparisons, and conditional branches, and tests the five synthetic ADDILLSUB fixtures above. It starts no game/player process and writes no result file. Its secondary `Doc/Sys4ScriptFormat.md` pin was reviewed after the retained `supplement-01/status-application.stderr.txt` reported `pin mismatch: format`: the prior SHA-256 was `A29DD6A5BA3F4EDA80CBD806AE3F8DD369C6250F48D0C9761738161186C3670C`, and the current SHA-256 is `F4B48EB2EE382E7C998B45EFB686C3A208AFFC9AD555F2C9B14C943BBEA680B1`. The only diff is an additive, explicitly uninvestigated source/control-leads section at the document top; existing SYS4 format material, including “Pointer reads and writes now dereference either storage scope,” is unchanged. Therefore the secondary documentation pin is advanced, while all semantic expected tuples, fixtures, and reference values remain unchanged. The changed whole-document hash does not independently prove the unchanged passage; that scope conclusion comes from reviewing the exact diff. Reproduction from workspace root:

`python "Doc/Game Systems/Combat/Modifiers/ADDILL/ADDILL-status-effect-audit.py"`

Unknowns retained: the authored meaning of selector values and table columns; whether all numeric `0x3B22D0` cells represent one compatible scale; row bounds for negative `k`/`D1-1`; the semantics of the `0x1F4`/`0x1F5` wrapper hooks; and whether CALCREVISE's `0x54062` changes consume a particular `0x61320` change beyond the demonstrated ordering and shared `0x60D44` input.
