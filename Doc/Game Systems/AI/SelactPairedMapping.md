# SELACT paired-action mapping

Verified numeric producer: effective SELACT447F word offsets6F8..8DD,80 instructions. SHA-256 `bcca9b6f118b961b7580861c1ec061cae9b82b26efd3adc3b2d5f4b4b3cf8480`; immutable readable counterpart `Doc/Readable_BIN_Files/ENG_Patched/SELACT.BIN`. The audit independently checks the effective VFS identity before projection. [Publication contract](SelactPairedPublication.md) establishes C8/C9 participant roles and consumers.

Reproduce from workspace root: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_selact_mapping.py" mapping-03` (use a new directory). [Source](audit_selact_mapping.py), [3,072-case result](mapping-02/result.json). Earlier [1,536-case run](mapping-01/result.json) remains retained with its original source hash; it predates duplicate-ID cases and explicit BEC/BED fixture initialization. These are script projections using controlled CALCSCOPE/BTRTN replacements, not native gameplay or UI tests. Fresh local zero is supported separately by [native initialization evidence](../Tables/FieldMeanings/SetenTemplateGrowth.md).

## Fields and equations

| Field | Verified role in this window |
|---|---|
| G538C2 | Original actor |
| F29C8 / F29C9 | Paired participant / participant whose actions are offered |
| L419 | Supplied distance |
| L417 / L418 | Supplied target coordinates X/Y |
| LBEC / LBED | Zero-distance / nonzero-distance paired-action defaults |
| L41B | Ordinal eligibility mask |
| L41C[1000] | Eligibility indexed by action ID |
| L804[1000] | Paired action indexed by offered action ID |
| G52C16[d] | Supplied action-ordinal mask for distance d |
| G52C20[j] / G52C27 | Action ID at ordinal j / action count |
| G60C4A[p] | Published participant action |
| G548C8[p*1000+29/+39] | Numeric capabilities; displayed labels unknown |
| G520AF[Y*27+X] | Route-cell value; nonzero activates additional mask |

If C8 equals the original actor and distance is positive, set selector G3B2BAC to distance and copy the actor's current action into **both** defaults. This path skips paired CALCSCOPE and BTRTN. Otherwise alias C8, call CALCSCOPE3447, set selector0, call BTRTN3448 and copy its published action into BEC. At nonzero distance, call BTRTN again with selector=distance and copy its action into BED. At zero distance BED remains its fresh0; it is not copied from BEC. Then always alias C9 and call CALCSCOPE.

Start mask=G52C16[distance]. If the route cell is nonzero, OR G52C16[0]. Nonzero paired capability29 restricts mask with AND1. If paired capability39 **equals1** and distance>0, clear each ordinal absent from the zero-distance mask. Capability39=2 does not trigger that filter. Preserve these different truth predicates; other AI methods use different capability39 tests.

If C9 differs from the original actor, or G428A bit0 is set, mark the special action L40C eligible and map it to BEC at distance0, otherwise BED. If that predicate fails this window leaves its cells alone. For each enabled ordinal, in ascending order, mark its action ID eligible and map it to BEC when the zero-distance mask contains that ordinal, otherwise BED. **Duplicate action IDs are processed repeatedly; the last enabled ordinal wins.** Do not deduplicate them before assigning mappings.

## Scope and unresolved behavior

All1,000 eligibility and mapping cells, defaults, final mask, globals and helper-call order agree over3,072 fixtures: both participant-role arrangements, distances0/1, route0/1, capability29=0/2, capability39=0/1/2, masks0..3, mode bit0 and distinct/duplicate IDs. Arithmetic overflow, negative distances, invalid indices and authored duplicate-ID reachability remain outside this fixture range.

The positive-distance original-actor path conditionally preserves its prior action in every mapping this producer writes. This refines the earlier publication warning: preservation depends on this path, opaque CALCSCOPE effects and later mapping/UI behavior. Other paths regenerate paired actions via BTRTN. Helpers are replaced by explicit deterministic publishers in this audit; their real ranking/RNG and mutations require composition.

There is no direct opcode60 in this window. [Composed BTRTN](ComposedBtrtnSelection.md) consumes stored rolls without fresh draws; CALCSCOPE and callbacks remain separate dependencies. The following8DE..9AC filter is now separately verified in [paired range filtering](SelactPairedRangeFilter.md): it can clear eligibility and overwrite coordinate locals, while preserving mappings. This mapping proof does not compose that tail. Full selection/confirmation reachability and route-wide RNG order remain open.

[Real-helper composition](ComposedSelactSelection.md) now joins mapping, full scope/battle ranking, this range filter and controlled final publication in3,072 states. Selector UI and native route reachability remain outside that proof.
