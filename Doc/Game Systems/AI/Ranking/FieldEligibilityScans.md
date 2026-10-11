# FIELD bounded participant eligibility scans

## Finding

The FIELD block at body words `0xABBE..0xACEC` (`43966..44268`) contains two alternate, ascending first-match participant scans. Each tests candidate indices 1 through 49 and performs its bound check at 50. A qualifying candidate reaches an immediate `RET`; multiple qualifying candidates therefore resolve by the lowest numeric participant index encountered. The two branches are selected by global `GInt[1311776]`:

- If `GInt[1311776] == -2`, loop A scans candidate records for an active low bit, a positive secondary lookup, category not equal to 1, and a category-indexed state condition.
- If `GInt[1311776]` is nonzero and is neither `-1` nor `-2`, loop B scans active candidates whose marker equals `GInt[1311776]`, category is not 1, and the same category-indexed state condition.
- Zero bypasses the scans; `-1` takes a separate short `local[12163]=0..4` loop at words 43831–43934, outside the requested block.

The accepted predicates, preserving all raw dependencies, are:

```text
loop A: active[i]&1 == 1
        && GInt[0x2B66AC + GInt[0x53BB2 + i]] > 0
        && GInt[0x60CAE + i] != 1
        && (GInt[0x14042C + GInt[0x60CAE + i]] == 0
            || GInt[0x14042C + GInt[0x60CAE + i]] != GInt[0x14042D])

loop B: active[i]&1 == 1
        && GInt[0x53BB2 + i] == GInt[0x140420]
        && GInt[0x60CAE + i] != 1
        && (GInt[0x14042C + GInt[0x60CAE + i]] == 0
            || GInt[0x14042C + GInt[0x60CAE + i]] != GInt[0x14042D])
```

Here `active[i]` is read through base `0x53C16`; parent CALCOCC audit independently identifies its low-bit active predicate and identifies `0x60CAE` as the category selector. The literal values and table addresses remain numeric. No authored enum meaning is assigned to category 1, marker `0x140420`, state cell `0x14042D`, or secondary lookup `0x2B66AC`. Each scan stores the current candidate index in local `12166` and copies the candidate's category into local `12163` before returning. No score accumulator, score comparison, random draw, or persistent selected-target write occurs in these two bounded paths. The immediate `RET` establishes a first-match tie rule for this filter; it does not prove that the filter is an enemy action or target chooser.

The independently reproducible synthetic projection [project_field_filter.py](project_field_filter.py) executes the decoded numeric instruction subset for both loops and compares their results with separately coded bank equations. It passed 18 cases across both branches, including no match, a lone index 49, multiple valid rows, active-bit failure, lookup/marker mismatch, category 1, each state alternative, equal/different global sentinel values, and candidate 50 excluded. [field_filter_projection.json](field_filter_projection.json) contains source identities, raw numeric instruction operands, equations, and case results. This is a static projection, not game execution or native dynamic parity.

## Source identity and native contracts

The file index classifies FIELD as stage/map/movement, logical ID `0x4547`. Read-only `VfsEntryProbe` resolved the effective source as `OriginalLoose: Ported Game/Original Game/patch/FIELD.BIN`, length 214,932, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`; this exactly matches `Doc/Readable_BIN_Files/ENG_Patched/patch/FIELD.BIN`. The probe ran without an output-file argument. The projection itself rechecks both byte streams before using offsets.

Relevant numeric providers were identity-checked before interpreting their indexed references:

| Logical ID / script | Effective VFS provenance | SHA-256 |
|---|---|---|
| `0x4490` CALCOCC | OriginalLoose | `411509DB71B5A8234FD6BDDE29A3E43FB13F37E53D4FB46D1C26C80174550CDC` |
| `0x3447` CALCSCOPE | OriginalLoose | `0543EABB621A801EF8FC029A46BA5DBC5A933C5148EABBB9550189293A1ADAF2` |
| `0x4461` CALCSETTLE | OriginalLoose | `D2614C96319AFC1A90CEF69728E26903D965561F9B527E2C26B0174E11BC7F90` |
| `0x3448` BTRTN | OriginalArchive, DATA1.ALF | `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D` |

The numerical predicates use the static handler audit in `Doc/Game Systems/Combat/audit-result.json` and the branch/pointer contracts in `Doc/NativeOpcodeEvidence.md`: `0x50` is 32-bit add; `0x56` AND; `0x57` OR; `0x5A` SETE; `0x5C` SETL; `0x5E` SETG; and `0xA0` selects operand 2 when condition is nonzero, operand 3 when zero, with selected `-1` falling through. Opcode `0x5B` is SETNE; its direct handler at VA `0x427560` is separately hash-pinned in the prior [frontier audit](../EnemyDecisionFrontier.md). Native executable SHA-256 is `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`; dispatch-table SHA-256 is `8E5436946900B21E6562091F2FE8434D23A3F6AF4D965EC216205D0031C8E68A`. No executable was launched.

## Caller and downstream frontier

Readable call index: FIELD's direct indexed caller is SYSTEM4 at body word 1779; FIELD calls CALCOCC at word 42081 before this scan block. The scan block has no direct script call. A qualifying first-match path returns at FIELD word 44111 (loop A) or 44264 (loop B), skipping the no-match continuation at 44268. That continuation reaches FIELD's map/presentation call sequence at words 44321 onward (`SETMAPTEX`, `SETHALLTEX`, `DRAWMAP`, `DRAWOBJ`, `DRAWMINIMAP`, `DRAWCHALL`). This is direct evidence of a FIELD control/filter role on this path and does not identify enemy-turn policy.

No CALCSCOPE, CALCSETTLE, or BTRTN call lies in this scan block or its no-match presentation continuation. FIELD's separate earlier CALCSCOPE/BTRTN sites are at words 36182/36185, and the BTRTN dynamic-call boundary remains unresolved. The file index labels AIM as role unresolved; its name is not evidence of AI. The direct-call index shows FIELD calling AIM at words 5014, 10381, and 37724, outside the current filter region; those sites alone do not prove enemy policy. OpenMaid labels are not used as behavior evidence.

**Unresolved AI boundary:** the dynamic script target selected by BTRTN's local pointer `(12,0)`, the semantic meanings of `GInt[0x140420]` / `GInt[0x14042D]`, and the owner of any enemy action scoring or target choice remain unknown. The candidate filter's first-index tie rule must not be promoted to a full action/target ranking rule.

## Correction log and reproduction

Two initial interpretations were rejected by the raw stream. First, opcode `0x5B` at words 44083 and 44236 is SETNE, not SETE. Second, operands typed `3` are global-bank reads, not literal numbers: `GInt[1311789]` is a live comparison input, not the integer 1,311,789. A further dataflow correction is central: words 44062/44076 and 44215/44229 index base `0x14042C` by the candidate's category value `GInt[0x60CAE+i]`, not by the participant index. Finally, `0x56` at word 44097 combines the `category!=1` predicate with the OR of the two state predicates (AND), so the condition is a conjunction. These corrections are preserved in the independent raw/equation projection.

Run `py -3 "Doc/Game Systems/AI/Ranking/project_field_filter.py"`. Inputs are the two hash-pinned FIELD BINs, the numeric opcode-arity JSON, and no text dumps. Outputs are written only beside this audit in the owned `Doc/Game Systems/AI/Ranking/` folder. No game/native process, Unity player, protected scene content, corpus-wide TXT scan, shared evidence, or runtime/test/progress file was touched.
