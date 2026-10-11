# SELACT publishes both participants' actions

Effective SELACT447F is the patched32024-byte/1154-instruction body, SHA `bcca9b6f118b961b7580861c1ec061cae9b82b26efd3adc3b2d5f4b4b3cf8480`. The archived1145-instruction counterpart is not the offset oracle. [Audit](audit_selact_publication.py), [selact-01](selact-01/result.json):162 explicit role/publication fixtures. This recovers selected data-flow blocks, not the complete interactive selector.

At573..59E, if first participant G538C2 has category1, assign F29C9=first and F29C8=second; otherwise F29C9=second and F29C8=first. In FIELD's previously recovered caller, SELACT is reached only when at least one category is1, so F29C9 selects a category1 participant under that predicate. When both have category1, the first is selected.

Three five-instruction blocks atF6..110,544..55E andB45..B5F have identical typed operands and publish in this order:

1. G60C4A[F29C9] = local408.
2. G60C4A[F29C8] = local804[local408].

Thus the selected action index also selects a **paired action** for the other participant. The blocks use addresses, not the local804 base cell's contents. Fixtures include category0/1/4, action indices0/21/999, different paired IDs, all three blocks and same-participant aliasing. Aliasing causes the second write to overwrite the first; its authored reachability remains unknown.

For an AI actor whose target is category1, F29C8 is the AI actor. These blocks can write its action bank after51..54's publication; a claim that the original selected action necessarily survives SELACT is unsupported. This proves the write dependency, not that the value changes on a particular native route. The source of local804 mapping, selected local408, confirmation/cancel reachability and BTRTN callbacks inside SELACT still require recovery.

A bounded numeric reference scan also observes direct reads of the actor's current action around719/725 and BTRTN calls at741/75C. Those observations identify preparation dependencies; they do not close the mapping-generation equation or route-wide RNG. No strings, UI pixels or protected assets are inspected, and no actual interaction executes.

Reproduce with a new directory: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_selact_publication.py" selact-02`. Native pointer/MOV/branch evidence and prior FIELD role contracts are reused; OpenMaid source comparison is not promoted to Kamidori proof. Priority: recover local804's writers and caller status initialization, then compose policy/callback/selection order.

[Real-helper composition](ComposedSelactSelection.md) now joins mapping, full scope/battle ranking, this range filter and controlled final publication in3,072 states. Selector UI and native route reachability remain outside that proof.
