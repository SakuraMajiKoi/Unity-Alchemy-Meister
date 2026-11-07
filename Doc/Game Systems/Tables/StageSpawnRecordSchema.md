# Stage-owned spawn record schema and sparse append overlays

[Full numerical stage audit](stage-records-04/result.json) passes **2,304 isolated states and3,408 composed states** across four complete STINIT bodies (55,737 instructions parsed;4,180 string192 instructions skipped without following payloads). It compares all modeled global integers and exact per-cell write order against an independent stage decision table. Base STINIT's fresh effective SHA-256 is `97e8e79d20e933cb271d94636d8b7fbf06b65e18ad6e2df20233e5ea32a4befd`; append identities are pinned in the [registered-child census](RegisteredStageStartupChildren.md).

Verified lifecycle: base STINIT performs40 zero fills totaling2,356 integer cells **before** its stage-ID comparisons. Ten literal multiplications compute some fill counts. Every stage path, including an unmatched ID, therefore starts by clearing these banks. The three append STINIT scripts have no corresponding clear; they apply sparse writes to the supplied state. Base→enabled append1→append2→append3 matches the independent composition for all209 keyed stage IDs plusfour outside IDs, all8 append-presence masks and initial0/−1 cells. This order is conditional on the known ascending callback registration/scan, not an observation that every mount/gate succeeds. Isolated cases additionally use INT_MAX initial cells.

The selected stage is G378B. Base has181 distinct equality clauses, all with numerical body writes;144 write the researched spawn-record fields. Append1 has192 equality clauses but only11 numerical bodies, all11 touching those fields. Append2 has183 clauses/5 bodies, all5 touching them. Append3 has196 clauses/20 bodies,18 touching them. Clause counts are not stage-ID ranges: keyed IDs are sparse and reach977. All selected per-stage destination/value/word records are retained as numeric-only `STINIT*.record-writes.json` in the run directory. These dictionaries are overlays, not already merged final-stage data.

The thirty-record storage spans G14095A..G140CBF:870 integer cells, equivalent to29 per record. Scalar banks have stride30. The following meanings are verified from [FIELD eligibility](../AI/FieldCandidateRecords.md), [weighted selection](../AI/FieldWeightedSelection.md) and [ADDEN](../AI/RecordSpawnSlot.md); unlabeled banks remain unknown.

| Bank | Cells | Record indexing / meaning | Confidence |
|---|---:|---|---|
| 14095A | 30 | Unresolved scalar bank | Unknown meaning |
| 140978 | 30 | Unresolved scalar bank | Unknown meaning |
| 140996 | 30 | Owner/list-row index; base+record | Verified consumer |
| 1409B4 | 30 | Comparison against G43655[stage,owner]; copied to participant G60CAE | Verified consumer |
| 1409D2 | 30 | Mask tested at bit G320B | Verified consumer |
| 1409F0 | 30 | Mode2 triggers additional stage gate | Verified consumer |
| 140A0E | 30 | Signed selection weight;0 skips before predicate | Verified consumer |
| 140A2C | 30 | Template mapping;0 rejects eligibility; ADDEN copies mapping for nonzero record | Verified consumer |
| 140A4A | 30 | Unresolved scalar bank | Unknown meaning |
| 140A68 | 30 | Unresolved scalar bank | Unknown meaning |
| 140A86 | 30 | Unresolved scalar bank | Unknown meaning |
| 140AA4 | 90 | Unresolved90-cell bank; three cells per record is a grouping inference | Unknown layout/meaning |
| 140AFE | 90 | Same | Unknown layout/meaning |
| 140B58 | 210 | Seven required flag indices, base+record*7+slot | Verified consumer |
| 140C2A | 150 | Five forbidden flag indices, base+record*5+slot | Verified consumer |

Every listed bank is explicitly cleared by base STINIT; these zeros no longer depend only on native cold allocation for this numerical script path. Unwritten weights/template mappings remain0 after base initialization and fail the known FIELD gates. Unwritten requirement/prohibition entries0 are skipped by signed>0 checks. Sparse append updates preserve all other state, so running an append script alone on stale records is observably different from base-plus-append. Record0 is special in ADDEN: it ignores this template mapping and forces participant49 with a G360D-dependent template; generic record mappings must not replace that branch.

The authored selected weight writes in base are1/2/3/4/5/6/8; append weight writes are1. These are source-write facts, not a bound on modded/dynamically changed weights. Exact template IDs and integer fields stay opaque; no species, faction, difficulty or status labels are guessed. A separate ten-entry region starts140CC0 and has four10-cell plus two50-cell cleared banks; its role is unresolved and is not folded into the thirty-record schema.

Scope: complete numerical control flow and cell order, with192 treated as an opaque excluded string effect. Native string-handler effects, live execution/mount/gate success, other registered scripts and dynamic mutation, arbitrary callback order/interleaving, actual RNG/thread stream, human field names and valid owner/flag domains remain open. The native encoded-zero/copy and VM integer/branch contracts are reused from pinned research dependencies; no managed/game runtime or protected content is exercised.

Retained investigations:01 failed because base STINIT includes6C clears and52 multiplications absent from the append-only opcode set. Fresh inspection located them entirely before the first stage guard;02 adds the exact prefix and passes2,304 states.03 adds composition only for numerical IDs0..196, which misses sparse IDs above196; its pass/source are retained with that limitation.04 composes the union of actual keyed IDs plusoutside values, producing3,408 states. No expectation was changed to hide a failure.

Reproduce with an unused name: `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_stage_record_overlays.py" stage-records-NEW`.

Next target: recover the remaining scalar/90-cell banks through ADDEN's post-SETEN path and FIELD consumers, then compose stage records through eligibility, weighted choice and complete participant setup to account for RNG in authored spawn order.
