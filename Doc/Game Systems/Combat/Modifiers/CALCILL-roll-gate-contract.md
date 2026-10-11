# CALCILL status-roll gate and CALCDMG caller contract

Research-only, one CALCILL block from entry through its exit/call at word `0xA9`. Numeric identities remain primary. No semantic labels are assigned to fields based on names, values, or genre conventions. Reproduce hashes, effective VFS source selection, native dispatch checks, raw instruction decoding, and synthetic boundary fixtures with [calcill-threshold-audit.py](calcill-threshold-audit.py).

## Effective bytes and discovery indexes

The Readable script-file index maps CALCILL to SYS4 ID `0x343B`; the original runtime-table and database-column indexes flag the numeric bases referenced below. Index sizes and field hypotheses are not treated as proof of allocation or meaning.

The pinned, no-output `VfsEntryProbe` invocation resolves `0x343B` to `Original Translated Game/DATA1.ALF @ 0x2DCF1360`, length 756, SHA-256 `AFB15B35CFFB37ECA84A4B494FEC6CBFFC13699E5985C26969D178A6EF7099A9`, matching the Readable ALF source and numeric disassembly. The CALCDMG caller, SYS4 ID `0x3435`, resolves to original loose `CALCDMG.BIN`, length 22,720, hash `D47F30B8AFA9DDF5382B73D0DC790A29E7379C8B632336C20C7880460A0F78A9`, matching its Readable effective candidate. The audit checks probe source/executable hashes before invoking either with a 30-second timeout and no output argument. It does not execute game content.

## Caller-owned inputs

At CALCDMG words `0x130F`–`0x1384`, the caller sets `G[0x2A9B89] = G[0xF29C8 + G[0x3B2BAE]]`, and derives a separate local selector `local9 = G[0xF29C8 + G[0x3B2BAD]]`. It then reads `local12 = G[0x53C48 + local9*3 + 0]` and `local11 = G[0x60C4A + local9]`. For slot `c`, global `0x3B2238` is initialized to 1, compared against 30, and incremented. It reads:

`G[0x2E7838 + local12*30 + c]`

and

`G[0x3A5718 + local11*30 + c]`

then adds them into `G[0x3B2239]` with native 32-bit integer addition. A nonzero wrapped sum reaches the CALCILL call (`0x343B`); a zero sum branches around it. This establishes the numeric caller inputs without assigning names to either row or cell. CALCDMG then calls CALCILL separately for each selected `c` in the loop. CALCILL also reads the current row from `G[0x2A9B89]`, the slot from `G[0x3B2238]`, and additional numeric controls shown below. Thus caller selection and CALCILL's status/roll state are explicit rather than inferred from a static skill or terrain label.

## Verified numeric gates and operation order

The following is the observed CALCILL order. All comparisons are signed 32-bit predicates; pointer/table addressing follows the native `0x12C` evaluation contract.

1. Read `count = G[0x618FC + G[0x2A9B89]*30 + G[0x3B2238]]`. If `count >= 5`, branch to exit `0xAC`; no stored roll is read or advanced.
2. Compute `gate0 = (G[0x3B2276 + G[0x3B2238]] == 0)` and `gate1 = (G[0x2B66AC + G[0x53BB2 + G[0x2A9B89]]] != 0)`. If both hold, branch to exit `0xAC`, again without consuming a stored roll.
3. If `G[0x3B2239] <= 0`, branch directly to the `ADDILL.BIN` call at `0x343C`. A positive value proceeds into the roll path. This is a sign gate on the caller's already-summed value, not an identified human stat.
4. Roll path: `selector = G[0x2B5EDC + G[0x53BB2 + G[0x2A9B89]]]`; read `roll = G[0x4F9DC + G[0x538C3]*20 + G[0x534D4]]`; save it to `G[0x2A3236]`; then set `G[0x534D4] = signed_remainder(wrap32(G[0x534D4]+1),20)`.
5. Read `column = G[0x3B223A + G[0x3B2238]]` and `threshold = G[0x3B2A98 + selector*10 + column]`. Native `0x5F` computes signed `roll >= threshold`. If true, `0xA0` takes the exit target `0xAC`; otherwise control reaches `ADDILL.BIN` at word `0xA9`. Therefore the random path dispatches to ADDILL exactly when `roll < threshold`; equality fails. Threshold lookup occurs after the roll is saved and the cursor is advanced.

There is no clamp or normalization in this range. No threshold cap, percentage conversion, or round-to-nearest step is present. Modulo uses signed native remainder, not a guaranteed nonnegative mathematical modulo for invalid negative cursor inputs. For valid cursor values 0–19, 19 advances to 0. If the selector or column creates an out-of-range table address, behavior is outside this contract; the audit does not invent a fallback.

## Raw and native corroboration

The audit reads and checks the encoded DWORD instructions at 24 source byte offsets in CALCILL.BIN, including the 30-wide count read, `>=5`, the two-field AND gate, positive-modifier comparison, nested selector reads, 20-wide roll read, cursor add/remainder, width-10 threshold access, signed comparison, branch, and `0x343C` call. This is a numeric projection from pinned raw instructions, not a script execution.

Native dispatch pins `0x12C -> 00429c80`, `0x61 -> 004277a0`, `0x50 -> 00427280`, `0x56 -> 004273f0`, `0x5A -> 00427510`, `0x5B -> 00427560`, `0x5E -> 00427650`, `0x5F -> 004276a0`, `0x53 -> 00427340`, and `0x54 -> 00427380`. The native `0x5F` export uses signed `SETGE`; `0x5E` uses signed `SETG`; `0x5A/0x5B` use `SETZ/SETNZ`; `0x50` performs a 32-bit add; `0x56` performs bitwise AND; and `0x53/0x54` use signed `CDQ; IDIV`, with quotient/remainder returned separately. The `0x12C` export resolves operand 4, then 3, multiplies, then adds operand 5. CALCILL's source syntax is retained as `(base,row,width,column)` for each `0x12C`; the native multiplication yields the same row-major product, while older `Doc/NativeOpcodeEvidence.md` prose labels positions 3/4 as `(width,row)`. That wording discrepancy remains open and is not silently normalized here. `Doc/Sys4ScriptFormat.md` supplies the recovered `0x61`, `0x12C`, and `0xA0` pointer/branch contracts.

## Counterexample fixtures and retained contradiction

The independent projection includes these synthetic boundary fixtures (inputs are explicit test values, not authored game records):

| Fixture | Numeric condition | Projected result |
|---|---|---|
| Below boundary | `count=4`, no earlier gate, incoming value `1`, `roll=6`, `threshold=7`, cursor `19` | ADDILL call; cursor becomes `0` |
| Equality counterexample | Same values except `incoming value=1` and `roll=7` | Exit; cursor still becomes `0` (equality is not a pass) |
| Nonpositive bypass | `count=4`, incoming value `0`, roll would fail, cursor `8` | ADDILL call without reading/advancing roll cursor |
| Count exit | `count=5`, incoming value `1`, roll would pass, cursor `8` | Exit without reading/advancing roll cursor |

Correction retained: the original table accidentally showed incoming value `0` in the first two rows even though step 3 bypasses the roll for nonpositive values. Those two fixtures use incoming value `1`; the audit already did.

These falsify both a guessed inclusive `roll <= threshold` success rule and an unconditional roll-consumption rule. They also retain the direction of the sign gate: nonpositive incoming values dispatch directly, positive values consume a roll. They test only the numeric source projection and pinned native operator contracts; they are not runtime/native execution.

One index contradiction remains: the runtime-table index describes `0x3B2A98` as type-0 width 10 with two observed rows, while CALCILL uses the selector from `0x2B5EDC + indexed ID` as a row value and the column index lists `0x2B5EDC` values 1–15. This code can request selector rows beyond the index's observed two-row extent. The evidence does not establish whether that index row count is complete, whether the selector is bounded by additional caller-owned state, or the behavior of an out-of-allocation read. Preserve this as unresolved rather than capping the selector to two. Also unresolved are semantic names for every table cell and the downstream effect of ADDILL beyond the verified numeric call target.

## Reproduction

From workspace root: `python "Doc/Game Systems/Combat/Modifiers/calcill-threshold-audit.py"`. It asserts pinned input hashes, resolves the two effective resources through the existing no-output VFS probe, verifies raw instruction words and required caller sites, checks native dispatch/handler artifacts, and runs four pure synthetic projections. It writes no result artifact, modifies no source/reference data, and starts no original game or player process.

