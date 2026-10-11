# Revised participant fields and condition modifier order

This specification covers effective CALCREVISE words `0x5C9..0x890` (stop exclusive), plus RECOVER's resource-copy loop. It recovers numeric field roles and operation order; human stat/condition names remain unproved. No runtime source, tests, reference inputs or shared progress files were changed.

## Identity and reproduction

Run `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_revision.py" NEW_RUN_NAME` from the workspace root. The run name must be unused. [audit-03/result.json](audit-03/result.json) records 144 passing formula-versus-raw-instruction cases across 101 decoded instructions, effective VFS provenance, executable and handler range hashes, script identity and synthetic write sequences. The projector interprets raw opcodes/typed operands using independently checked native arithmetic; it imports no game runtime. Its entry memory is explicitly specified and missing cells fail instead of becoming zero.

| Resource | Effective resolution | SHA-256 |
|---|---|---|
| `0x343D`, CALCREVISE | Original loose, 8,856 bytes | `E8DDEE4B02EE021AB4D69813DD3AACC239A7472509B5B892511BBC9B2067F662` |
| `0x448C`, RECOVER | DATA1.ALF at `0x4F50AFFE`, 1,000 bytes | `D35C9D3152E3E0EB2DC8A254B3B46E061B8043FFB5FA3DF2A4FAEB88881F54A5` |

The compiled VfsEntryProbe and reviewed source pins from the equipment audit are checked before two-argument, no-output-path invocation, each bounded to 30 seconds. Readable BIN identities match effective sources. Readable Docs runtime-table index supplied consumer/stride leads. Existing numeric CALCREVISE/RECOVER disassemblies supplied offsets; the projection decodes the raw bytes independently.

Native evidence is age.exe hash `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. The audit checks the existing dispatch census and independently disassembles operator handlers with Capstone. Relevant handlers are `0x50` add `00427280`, `0x51` subtract `004272C0`, `0x52` multiply `00427300`, `0x53` signed quotient `00427340`, `0x5C` signed less `004275B0`, `0x5E` signed greater `00427650`, `0x61` indexing `004277A0`, `0x12C` two-dimensional indexing `00429C80`, `0x8C` jump and `0xA0` conditional jump. Verification scope is static machine instructions and script projection, not native execution or Unity parity.

OpenMaid's `engine/Age.Engine/Vm/VirtualMachine.MemoryCollections.cs`, inspected hash `884328F0D8D943DCE9F4970140DFFD78B378033D5E232C0EC81BBABEEE404F05`, has `lookup-array-2d` implemented as base plus operands 3×4+5. This corroborates the address shape but evaluates operands in another order than the native handler's 4,3,5,2,1. It is a comparison source, not an authority for Kamidori evaluation order or these field names.

## Numeric schemas

All bases are global integer-cell indices, not byte addresses. `p = G[0x2A9B89]` selects the participant row.

| Base | Width/key | Recovered role in this range |
|---|---|---|
| `0x54062` | participant ×14 +column | Revised stat/result vector, modified then bounded. |
| `0x53D42` | participant ×8 +column | Separately bounded vector; each cell clamps to 0..11. |
| `0x545DA` | participant ×3 +column | Mutable current resource bank corresponding to revised columns 10,11,12. |
| `0x60D44` | participant ×30 +condition slot | Nonzero signed values activate the modifier step. |
| `0x3B2366` | condition slot ×45 +step×9+column | Five 9-cell modifier vectors per condition slot. |
| `0x3B28AC` | condition slot | Accumulator coefficient multiplied by step+1, then divided by 5. |
| `0x54670` | participant | Condition accumulator; final bounds −99..200. |
| `0x2A2DC3` | stat column | Lower-bound source, applied first. |
| `0x2A2DA7` | row1 ×14 +stat column | Upper-bound source, considered only when lower bound did not apply. |

“Condition” is a strong inference from the same 30-wide bank used by CALCILL and recovery handling; the numeric activation semantics are verified. The five-step table dimension is exact address usage, not proof of its allocation extent. No table enum or default values are inferred.

## Exact formula and ordering

Use signed 32-bit values. `wrap` keeps the low 32 bits; `quot` truncates toward zero. Region entry is after earlier equipment/modifier work, so `R[c]` and accumulator `A` are entry values, not assumed initial zeros.

For condition slots `s=0..29` ascending (words `0x5C9..0x6C7`):

1. Read `v = G[0x60D44+p*30+s]`. Zero skips the complete slot.
2. Compute `k = wrap(v-1)`; if `k > 4`, replace it with 4. There is no lower bound on `k` in this block.
3. For columns `c=0..8` ascending, read `m = G[0x3B2366+s*45+wrap(k*9+c)]`. If nonzero, set `R[c] = wrap(R[c]+m)`. Columns 9..13 receive no direct update from this loop.
4. Set `A = wrap(A + quot(wrap(G[0x3B28AC+s]*wrap(k+1)),5))`.

Then, in this order:

1. Words `0x6C7..0x73C`: clamp the eight-cell `0x53D42` vector to `[0,11]`.
2. Words `0x73C..0x7D5`: for each revised column 0..13, if `R[c] < lower[c]`, assign the lower value and skip the upper check; otherwise if `R[c] > upper[c]`, assign the upper value. With lower≤upper this is an ordinary clamp. With reversed bounds it is **not** equivalent to nested min/max: lower takes precedence for values below lower.
3. Words `0x7D5..0x842`: for current resource columns `c=0..2`, if `current[c] > R[10+c]`, assign `R[10+c]`; otherwise preserve current. There is no floor at zero in this loop; negative current remains negative when below the revised maximum.
4. Words `0x842..0x890`: clamp `A` to `[−99,200]`. The audit stops before opcode `0x6C` clears three separate argument cells at `0x2A9B6E`.

For positive v, v=1 picks step0, v=2 step1, v=5 step4, and v≥6 stays at step4. At coefficient7, v=2 contributes `14/5 -> 2`, while v=6 contributes `35/5 -> 7`. A negative product truncates toward zero: `−14/5 -> −2`. Multiplication wraps **before** quotient, so arbitrarily large coefficients cannot use unbounded arithmetic followed by a clamp. Nonzero negative v can select preceding cells outside the nominal five-step row. No fallback is invented; the synthetic audit deliberately leaves that adjacent-memory domain unspecified.

## Resource linkage and field meanings

RECOVER words `0x00..0x42` iterate c=0..2 and copy `G[0x54062+p*14+10+c]` directly into `G[0x545DA+p*3+c]`. Raw sites `0x1D`, `0x24`, `0x2F`, `0x3A` are asserted by the audit. Together with CALCREVISE's downward cap, this independently establishes columns10..12 as resource maximum sources, and the three-cell bank as their current values. RECOVER performs the copy **before** its remaining condition loop and CALCREVISE call; final post-recovery values can therefore change again. The exact resource names HP/SP/FS require their independent consumers; this document does not assign names from the routine filename or UI positions.

Other established links remain in [CALCARM-equipment-vector.md](../CALCARM-equipment-vector.md) and [HitCriticalDamageContract.md](../../Combat/HitCriticalDamageContract.md): column0 contributes to the pre-modifier hit bank, column7 to the critical bank, columns1/2 to opposing calculation quantities, column6 to `0xF29D0`. Columns3/4/5/8/9/13 and the eight-cell vector's names remain unknown here. Column0 and7 are additions to intermediate thresholds, not necessarily direct final percentage values.

## Counterexamples, failures and limits

The 144 fixtures vary activation0/1/2/5/6/99, six positive/negative/overflowing coefficients, below/within/above bounds, reversed bounds, negative current resources, and both extremes of the eight-cell bank. Two slots are active in nonzero cases to check additive accumulation and order. Explicit fixtures compare every supplied global cell, not just returned totals.

- At revised value5, lower10, upper2, the result is10; a conventional `min(upper,max(lower,value))` would incorrectly yield2.
- A current resource−9 with revised maximum7 remains−9; an invented zero floor would change it.
- A nonzero level99 selects step4, rather than increasing beyond the five-step row.

[audit-01/failure.txt](audit-01/failure.txt) retains the first failure: the research script's expected CALCREVISE hash accidentally contained an extra `b`. Effective VFS returned the existing authoritative hash. The typo was corrected; no source pin or source data changed. Audit02 passed before the extra RECOVER raw-site corroboration; audit03 passes the expanded contract. Neither success erases the failed attempt.

Unknowns: initializer contents of lower/upper banks, full condition enum, negative-level intended domain, condition ownership/lifetime, current-resource names, preceding equipment/skill modifications, and native allocation/error behavior. These findings recover one complete ordered numeric region, not a complete participant schema or terrain/status system.
