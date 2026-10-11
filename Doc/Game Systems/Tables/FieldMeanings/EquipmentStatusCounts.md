# Equipment-derived thirty-slot status count bank

Verified: EQUIP resource `0x449D` rebuilds `G618FC[p*30+s]` from three equipment IDs, clamps the wrapped sum to0..5, and calls ADDILLSUB once for each slot in ascending order. These are the counts used by [CALCILL's saturation gate](../../Combat/StatusProbabilityRaw.md) and [ADDILLSUB's intensity floor](../../Combat/Modifiers/ADDILL/ADDILL-status-effect-contract.md). This establishes an equipment contribution to status mechanics without guessing names for the thirty slots.

Effective archive EQUIP is1,616 bytes, SHA-256 `5320F75E16A7642B7C8D2209F18A831C74F6B4D573894CC704B697FEE3C2608A`. The Readable index gives56 instructions; all56 are decoded from the pinned numeric body. SETEN calls this script at word561 after copying three template entries into the participant's equipment row; see [template transfers](SetenTemplateGrowth.md). Inputs: `p=G2A9B89`, equipment row `G53C48[p*3+i]` for `i=0..2`.

If entry0 is zero, EQUIP reads participant template `t=G53BB2[p]`. A nonzero `G2B6A94[t]` substitutes that value as the template; zero retains `t`. It then writes `G2B91A4[selectedTemplate]` into equipment entry0. Entries1/2 have no analogous fallback. A nonzero supplied entry0 bypasses the lookup. No human weapon/subtype alias names are established by this branch.

It copies the complete prior thirty-slot count row into locals3..32 (word66), then clears the global row (word6D) before processing any slot. For each `s=0..29`, it visits equipment entries0..2 in ascending order. Zero IDs contribute nothing; each nonzero item ID `id` contributes signed `G2F6298[id*30+s]`. Each addition wraps32 bits. After all three additions, it replaces a negative sum with0; otherwise a sum greater than5 becomes5. The clamp occurs after summation, so negative entries and overflow cannot be clamped individually.

| Field | Meaning supported by this script |
|---|---|
| `G2F6298[id*30+s]` | equipment item's signed contribution to status slot `s` |
| `G618FC[p*30+s]` | newly recomputed, clamped equipment count for participant/slot |
| locals3..32 | snapshot of old counts, captured before clear |
| `G3B2294[s]` | nonzero guard suppresses forwarding the numerical difference |
| `G3B2238` | current slot,0..29 at calls; becomes30 on return |
| `G3B2239` | forwarded incoming adjustment to ADDILLSUB |

At word14E, a nonzero guard writes incoming adjustment0. Otherwise incoming is `wrap32(newCount-oldCount)`. In both arms, word17D calls ADDILLSUB (`0x4439`) **even if the adjustment is0**. The new count has already been published before the call. Therefore an unchanged equipment row does not imply that EQUIP skips status side effects. ADDILLSUB's independently recovered timer/intensity branches must be applied to assess the result; in particular, zero adjustment is an active input, not an absent call. EQUIP itself has no opcode60 and does not call CALCREVISE: SETEN later calls CALCREVISE at word66C.

Reproduce: `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_equipment_status_counts.py" NEW_RUN_NAME`. [equipmentcounts-02/result.json](equipmentcounts-02/result.json) retains128 raw/equation fixtures, exact full global state, ordered writes and thirty call-input pairs per fixture. Cases vary absent/one/three/repeated items, template substitution, old counts-1/0/4/7, alternating slot guards, negative contributions and signed overflow. Inputs outside the normal0..5 old-count range test arithmetic rather than claim reachability. Mocked ADDILLSUB returns have no effects; this is a caller-contract proof and excludes downstream timer/intensity mutations. Its independently documented callee does not rewrite this equipment count row or advance the slot selector.

[equipmentcounts-01/result.json](equipmentcounts-01/result.json) is preserved. The later run normalizes all synthetic contribution cells to signed32 at fixture construction; earlier addition/clamp results passed, but one supplied cell exceeded the signed domain before being wrapped by addition. This correction strengthens fixture fidelity and is not a change to an authored expectation.

Native pointer, copy, fill, comparison and wrap contracts reuse the pinned executable evidence in earlier system audits and NativeOpcodeEvidence. In particular, opcode1B0 is source/destination/count and opcode6C writes encoded zero into the contiguous integer row. Readable file/database indexes were consulted before effective VFS probing. OpenMaid's current lifecycle/array-fill comparison is recorded in the SETEN audit; it supplies no accepted human status names. No gameplay/native/managed runtime execution, protected content access, production edits or shared progress changes occur.

Unknown: authored item-vector initialization and mutations, each slot's display name, complete template-alias/default-item schema and native end-to-end EQUIP→ADDILLSUB→CALCREVISE outcome. Equipment IDs/table widths are established; a generic resistance/immunity interpretation for every slot is not.

[Real ADDILLSUB composition](ComposedEquipmentStatus.md) now closes this numerical caller/callee boundary in3,072 states,92,160 ordered calls. It preserves the earlier mock proof and excludes later CALCREVISE/native routes.
