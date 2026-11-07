# Stage movement/battle policy triplets and rule connectivity

The two90-cell record banks now have independently verified layouts and roles. SETEN's [180-state policy publisher](FieldMeanings/PolicyRowsAndRemovalUsage.md) proves G140AA4[r*3+j]→G61ED8[p*3+j] for movement policy rows, andG140AFE[r*3+j]→G61F6E[p*3+j] for battle policy rows, j=0..2. [Stage audit06](stage-records-06/result.json) retains their authored per-stage writes and the unchanged5,712 full numerical/overlay projections. This supersedes earlier unknown90-cell layout labels without deleting those records.

MVRTN reads movementG61ED8[G538C2*3+G320B]; BTRTN reads battleG61F6E[G2A9B89*3+G320B]. G320B is the raw phase-slot selector; its human enum and behavior outside0..2 are not inferred or normalized. Record0 is a separate SETEN branch and does not use its authored triplets: template802 supplies movement223/battle21 in all three slots; other templates supply247/32. Nonzero records copy their actual values, including zero and negative supplied values, without a template fallback.

[Policy-reference join](stage-policy-01/result.json) links14,754 authored stage-write references to the conditional all-append RTINIT method programs. This is a reference census, not14,754 executed rules or distinct actors. The numeric graph retains source/stage/record/phase-slot/word/destination/row and ordered selected rule entries; record0 fallback is explicitly marked.

| Source | Policy references | Distinct movement rows | Distinct battle rows |
|---|---:|---:|---:|
| Base STINIT | 12318 | 199 | 122 |
| Append1 | 972 | 36 | 2 |
| Append2 | 330 | 17 | 8 |
| Append3 | 1134 | 44 | 2 |

Every explicit battle row resolves to selected authored entries. Every explicit movement row does too **except350**. Base stage213, record15 writes350 into all three movement slots at word22306 and template507 at222F2. No selected base/append RTINIT source assigns a method entry to row350. Retain this as a concrete unresolved reference, not a failed extraction or an invented replacement policy.

Conditional behavior: cold allocation gives its method0 cell logical0; absent another writer, MVRTN immediately terminates that row's entry scan without a policy-entry draw and applies its existing result1 fallback. Scope/ATSEEK/clock/context work preceding the scan remains separate. In the recovered literal stage profile, record15 has no weight assignment and retains base-cleared weight0; the known FIELD weighted builder skips it. That does **not** prove the record can never be initially placed or introduced by another script. Initial placement and later row/weight mutation are unresolved, and no passive/immobile/gameplay label is guessed.

[Schema version3](stage-spawn-record-schema-v3.json) preserves earlier versions, adds the verified policy triplets and retains unknown G14095A/G140978 meanings. Their setters and initial spawn lifecycle are valuable remaining dependencies. Rule-row resolution alone does not prove flag/cap gates, probability success, action eligibility, method results, usage/RNG order or live phase reachability. All-source unions also remain conditional on initializer invocation; omitted rule auxiliary fields are not synthesized.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_stage_policy_references.py" stage-policy-NEW`, fresh directory. The join reuses unchanged pinned authored/native consumer proofs rather than rerunning unrelated runtime tests. No original process, assets, protected strings, shared planning or implementation edits occur.

Next target: recover G14095A/G140978 initial spawn placement consumers and row350's writer/lifecycle, then select an authored nonzero-record policy profile for complete enemy-turn composition.
