# BTRTN indexed routine dispatch and RTN_B005 candidate ranking

## Bounded result

BTRTN contains an indexed local-call table. After the selected branch has set `local[2]`, words 748 and 755 bind a pointer from the address of local-int slot 10 plus that index, then call through it. Since BTRTN words 0, 5, 10, 15, and 20 store IDs `0x44B6`–`0x44BA` into local-int slots 11–15, indices 1–5 select `RTN_B001`–`RTN_B005`. The earlier claim that `local[10]` was an uninitialized target value was false: it is the pointer base address. BTRTN sets `local[2]=1` at word 145 on one branch; another branch copies `G[338983]` into it at word 153. This proves which numeric entry index 5 resolves to, not that any particular caller takes it.

RTN_B005 (`0x44BA`, file-index role `other / role unresolved`) contains a bounded numeric score-and-max-selection loop. Its initial jump bypasses the increment, so it tests indices **0 through 999**; index 1000 fails the signed `<1000` check. For eligible candidates it computes a clamped integer score, retains a running maximum, and replaces the selected index only when the new score is strictly greater. Equal scores therefore keep the first eligible index in ascending scan order. The winning index is written to `G[0x60C4A + G[0x2A9B89]]`; the loop also sets `G[17033]=1` when a winner exists.

This establishes a real candidate-ranking/tie-break procedure reachable through one BTRTN table entry when its indexed call path uses index 5. It does **not** establish that the candidates are enemy actions, targets, units, or any other named entity: the native script-file index leaves all five RTN_B entries role-unresolved, and the table/global semantics remain unidentified. It also does not prove that FIELD or any specific combat caller selects this entry.

## Effective source identities

Readable `Docs/kamidori-script-file-index.md` and `kamidori-script-calls.csv` were consulted before offsets. BTRTN’s indexed BIN is byte-identical to the effective `OriginalArchive` entry in `Ported Game/Original Game/DATA1.ALF`; every entry below was individually resolved with the inspected no-output `VfsEntryProbe` and its hash checked against the Readable BIN before parsing.

| Entry index | Numeric ID | Indexed name / indexed role | Effective VFS length | SHA-256 |
|---:|---:|---|---:|---|
| 1 | `0x44B6` | RTN_B001 / other, role unresolved | 808 | `F675772502424C66D41FD0502453C40848B1AE96950A15760BBA87D57CDB7A97` |
| 2 | `0x44B7` | RTN_B002 / other, role unresolved | 360 | `D5280B41DAC9F3C0705942ED120CEF35DE782521EF0C680C908BBBABFF763D84` |
| 3 | `0x44B8` | RTN_B003 / other, role unresolved | 188 | `90B1890361950DA7D30A3EA559F3626CC0CCCE01FB4611613F033BCDD048D36E` |
| 4 | `0x44B9` | RTN_B004 / other, role unresolved | 280 | `DD02B5DF7671E2E1BB33AF23B202A57ABEA509FEB0B09AA109D290889A7B8B83` |
| 5 | `0x44BA` | RTN_B005 / other, role unresolved | 1,244 | `54502DE9A2E54FF8F9276329A90CC5603C82A1CB7674B4930BE9C6C92472EBFF` |

BTRTN effective SHA-256 is `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D`. RTN_B005 resolves as an `OriginalArchive` DATA1.ALF entry; its hash exactly matches `Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/RTN_B005.BIN`, which the projection rechecks before decoding offsets. The `0x61` address contract is pinned in `Doc/NativeOpcodeEvidence.md` and the native `004277A0` audit: its pointer destination is based on operand 2’s resolved address plus operand 3’s signed index (integer-slot form is base+index). The `0x12C` row-width-column contract and signed division are independently documented in the CALCDMG native audit. Signed compare opcode `0x5D` in BTRTN’s separate predicate at word 679 is signed `<=`, per `Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-05D.txt`; it is not used in the RTN_B005 score loop.

## RTN_B005 numeric rule

Relevant source offsets in the pinned RTN_B005 body:

- Words 0–37 choose `local[1]` and `local[2]` from `G[342210]`/`G[342211]` according to whether `G[2792329] == G[342210]`. These operands are global-bank cells; the values are not immediate constants.
- Words 37–57 initialize `local[6]=0`, `local[0]=0`, then jump directly to the bound test at 57. Word 50 is the loop increment; the first bound check therefore tests index zero. Word 57 tests signed `local[0] < 1000` and exits to 283 when false.
- For each candidate `i`, words 71–106 require `G[0x52C3A+i] > 0` and `G[0x3A1C80+i] != 2`.
- Words 113–152 choose columns `(ca,cb)=(4,5)` when `G[0x3A1C80+i] == 6`, otherwise `(2,3)`.
- Words 157–225 compute, using 14-wide base `0x54062` and 10-wide base `0x3ACC48`:

```text
r0 = G[342210]
r1 = G[342211]
(ra, rb) = (r0, r1) if G[0x2A9B89] == r0 else (r1, r0)
quotient = trunc0(wrap32(wrap32(G[0x54062 + ra*14 + ca]
                              + G[0x3ACC48 + i*10 + ca])
                          * G[0x52C3A + i]) / 100)
raw = wrap32(quotient - G[0x54062 + rb*14 + cb])
score = max(1, raw)
```

The add/multiply/subtract are 32-bit integer operations; the signed division truncates toward zero. At words 230–244 a score below 1 becomes 1. Word 249 tests `score > local[6]`; only true reaches word 263 to replace the best score, and words 268–275 store the candidate index. The strict comparison leaves equal maxima unchanged, making the earliest eligible index the tie winner. Once the loop exits, words 283–295 set `G[17033]=1` if the best score is nonzero; otherwise they end without a new winner.

SKINIT links candidate IDs to the numeric action/skill-definition domain: it writes category to `G[0x3A1C80+id]` and ten definition columns to `G[0x3ACC48+id*10+col]` ([contract](../../Tables/SKINIT-action-type-contract.md)). This proves a numeric action-row linkage, not that this routine chooses an enemy's turn action. B005 branches on category 6 alone; it must remain distinct from CALCBTPARAM's category-6-or-10 special test ([combat parameter columns](../../Tables/FieldMeanings/CombatParameterColumns.md)). No faction, name, dialogue, or actor/turn owner is inferred from these numeric bases.

## Reproduction, corrections, and limits

`project_rtn_b005_selection.py` parses the hash-pinned numeric BIN, executes only the relevant decoded instruction subset, and compares raw execution with the separately coded equation over five synthetic banks. The fixtures cover no eligible candidate, candidate zero and score clamp, a later higher score plus equal-score preservation and a filtered candidate, the alternate row branch with category six at index 999 while index 1000 is excluded, and 32-bit overflow in quotient-minus-counterpart before the score clamp. The overflow fixture confirms the raw word operations wrap that subtraction to a signed 32-bit result. `rtn_b005_projection.json` retains the last generated results. Run `py -3 "Doc/Game Systems/AI/Ranking/project_rtn_b005_selection.py" --verify` for a no-write check; normal invocation writes the result JSON beside the script.

`audit_decision_frontier.py` also extracts the pinned BTRTN and RTN_B005 numeric windows; its updated output is `decision_frontier_numeric_v2.json`, preserving the earlier JSON snapshot. Run it with `--verify` to check hashes and decoded offsets without writing either JSON. The native 5D signed-`<=` evidence corrects the earlier unresolved-opcode note. The initial BTRTN pointer-base interpretation is explicitly retained above as falsified. No original executable, game/player/Unity process, protected content, text dump, or media was read or run for this audit.
