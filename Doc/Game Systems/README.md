# Independent original game-system research

## Darkshade intake — not investigated yet (2026-10-11)

The [reconciliation summary](../DarkshadeReconciliation.md) compares all five incoming files with existing documentation: **31 New, 0 confirmed Conflicting, 12 Existing and 10 Less Detailed topic groups**. Existing local evidence remains the preferred authority. Zero confirmed conflicts does not verify the new claims; all 31 additions are **not investigated yet** and are recorded in [DarkshadeUninvestigated.md](DarkshadeUninvestigated.md).

New research leads added to this documentation are:

- N01–N06: trainer/stat names, initial live character state, canonical/roster/participant joins, effective default attacks, resistance display and natural-cap consumers.
- N07–N10: saved growth accumulators and strict remainder-threshold formula, Marwen multipliers/transition captures, composite title identity, stat/cap/skill effects and unlock writers.
- N11–N14: expanded enemy/drop/scaling claims, recipe Evaluation and capability gates, settlement/workshop/clothing/item progression and supplementary semantic table fields.
- N15–N17: append-opener qualification, feature-based handler availability, external handler-export coverage, bank swaps and observer side effects.
- N18–N25: scene candidate/body/callback metadata, catalog remaps, item/quest flag packets, spawn/roster/removal inputs, literal graph closure and provider candidates.
- N26–N30: selected/physical dynamic-call metadata, index writers, replay-grid candidates, description joins, AGERC linkage and direct reset/context effects.
- N31: attributed writer reconstruction and additive-append feasibility; external acceptance does not establish local compiler/package support.

The intake retains source pins, numeric evidence leads and limitations. It introduces no runtime contract, native acceptance, external user decision or permission to launch a live observer. Existing verified discoveries below are unchanged.

Owned research area, 2026-10-11. Investigation only: no runtime implementation, shared planning/progress updates, existing-evidence edits, game launches, rendered captures or save writes. Bounded agents wrote only their assigned subfolders; the primary reviewed conclusions against native bytes and corrected unsupported interpretations. No native-fidelity or gameplay acceptance is implied.

## Verified discoveries and evidence

| Contract | Recovered result | Primary evidence / reproducer |
|---|---|---|
| Dispatch registration | 1,024 fallback-initialized slots; 437 explicit registrations / 436 distinct explicit entries; fallback error prefix rather than no-op | [DispatchInitialization.md](Opcodes/DispatchInitialization.md), `Opcodes/audit_dispatch.py`, `Opcodes/dispatch-result.json` |
| Native RNG | Per-thread CRT state, wrapping LCG, output mask, setter, constructor seed/reseed, opcode60 evaluation/error order | [NativeRngContract.md](RNG/NativeRngContract.md), `RNG/audit_pe_rng.py --verify` |
| Stored combat rolls | Conditional FIELD 50×20 refill; stored consumption separate from CRT generation; second writer in pinned COMMITBTL archive candidate | [StoredRollBuffer.md](RNG/StoredRollBuffer.md), `RNG/audit_field_stored_roll.py` |
| Combat selection/delta | Strict hit/critical comparisons, exact-value second-chance eligibility, consumption count/order, signed HP-delta bounds | [HitCriticalDamageContract.md](Combat/HitCriticalDamageContract.md), `Combat/audit_hit_region.py`, `Combat/audit-result.json` |
| Occupancy and coordinates | 27-column mapping, flags/category bit accumulation, exact-mask footprint gate, ordered participant point replacement | [OccupancyCoordinateSchema.md](Combat/OccupancyCoordinateSchema.md), `Combat/audit_occupancy.py`, `Combat/occupancy-result.json` |
| FIELD co-occupant selection | Descending 49..1 scan; lowest qualifying active co-located different-category record; pairwise battle-parameter consumer | [EnemyDecisionFrontier.md](AI/EnemyDecisionFrontier.md), `AI/project_field_occupancy_loop.py`, `AI/field_occupancy_projection.json` |
| Equipment/revised vectors | 14-cell equipment vector; additive transfers into five intermediate combat banks; flag-dependent 8/14-cell copy direction | [CALCARM-equipment-vector.md](Tables/CALCARM-equipment-vector.md), `Tables/equipment-modifier-audit.py` |
| Skill/action definitions | Direct category lookup plus separate 10-wide authored rows; category6/10 mode-selection branch; two numeric rows pinned | [SKINIT-action-type-contract.md](Tables/SKINIT-action-type-contract.md), `Tables/SKINIT-action-type-audit.py` |
| Enemy/participant identity | Participant10 and definition761 are distinct ID domains; 14-cell definition-to-runtime copy; sparse authored rows1/761 | [ParticipantDefinitionLinkage.md](AI/ParticipantDefinitionLinkage.md), `AI/project_participant_definition.py`, `AI/participant_definition_rows.json` |

These results combine static native instructions, effective original patch/root or separately reported VFS provenance, raw BIN operands and numeric projections. Each report identifies its specific source pin and method limits. OpenMaid and Readable index labels remain leads until supported independently. Archived/native versus translated copies are not interchangeable.

## Verification performed

Primary run: [Verification/2026-10-11-audit-01/result.json](Verification/2026-10-11-audit-01/result.json). All ten bounded audit commands returned success with stable audit-script hashes. Complete stdout/stderr and source identities are retained in that directory.

- Hit/damage: 3,514 equation-versus-raw projection cases across 54 instruction frames.
- Occupancy: 50 initial cases across 51 frames; 72 extended footprint cases across 118 frames. The extended range includes the initial range; these frame counts are not additive coverage.
- FIELD selector: 11 explicit bank fixtures, including both endpoint candidates, multiple matches and gate retention.
- Definition extraction: 21 selected literal writes across two definition rows; sparse absences are preserved as unknowns, not defaults.
- Remaining commands enforce executable/source/consumer pins and native arithmetic or raw source-site contracts; command count is not a gameplay test count.

Reproduce with `python -B "Doc/Game Systems/verify_research.py" NEW_RUN_NAME`. It refuses to overwrite prior verification evidence, bounds subprocesses, writes only here and never builds or launches the game. Existing VFS probes used by table audits are hash-pinned, inspected for read-only invocation and called without an output argument. A changed concurrent probe/source pin deliberately fails the audit rather than update expectations.

This work has no current gameplay user test or new player build. Optional user review consists of inspecting these specifications and evidence. Runtime, rendering, persistence and native dynamic-route acceptance belong to the implementation workstream.

## Confidence and unresolved semantics

**Verified** means the stated scoped arithmetic, typed storage access, assignment, authored constant, source identity or fixture output has directly reproducible evidence. Static projection is separately identified from executing the original machine code.

**Strong inference:** the FIELD co-location selector provides a battle receiver, based on the following argument copies and pairwise parameter calls. Category1 denotes the player in the established first-battle fixture, but a full faction enum is not recovered.

**Hypotheses:** equipment-modifier interpretation of the 14-cell vector; routine-registry entries as enemy-policy selectors. These are not implementation contracts. Human stat labels and category6/10 names remain unknown.

**Unknown:** complete action ranking, targeting distance/cost, movement path tie-breaking, effect/status eligibility, terrain multipliers, all initializer defaults, conditionally executed table writes, exact spawn arguments, native RNG thread scheduling and route-wide call order, cursor-reset aliases, dispatch bounds/error ABI, and every unassessed opcode.

## Contradictions and discarded investigations

Retained in [Combat/FailedInvestigations.md](Combat/FailedInvestigations.md) and the respective reports: guessed instruction count; signed-mask equation defect; encoded-zero provenance clarification; row/width wording discrepancy; RNG remainder sign correction; EQ/JCC refill-gate misinterpretations; FIELD-only RNG-writer hypothesis contradicted by COMMITBTL; pointer-rebind and initial-jump errors in FIELD selection; AIM/BTRTN filename interpretations rejected; unavailable Unicorn method; and the superseded broad TXT search, discarded because it exceeded the intended numeric research scope. No whole-game claim relies on that discarded search.

## Most valuable next research targets

1. Pin/project the FIELD non-category1 eligibility scans near words `0xABBE..0xACEC`, then trace their callers to the real enemy action-selection owner. The current co-location tie-break is not a general enemy decision policy.
2. Recover CALCDMG threshold/effect/terrain producers before word `0x1197`, then CALCILL and downstream resource/status application. Keep initialization, forecast and execution paths separate.
3. Resolve COMMITBTL's effective bytes and recover its row-refill lifecycle plus all proven cursor reset owners. Compare executed call order with native thread-owned RNG state.
4. Recover the exact first-battle SETEN spawn call linking participant10 to definition761; extend numeric field meanings through independent consumers, retaining sparse defaults as unknown.

Next actionable milestone: establish the FIELD enemy-eligibility scan's exact candidate order, predicate and caller/state effect from effective bytes, with an independent numeric projection and a named unresolved boundary for action ranking.
