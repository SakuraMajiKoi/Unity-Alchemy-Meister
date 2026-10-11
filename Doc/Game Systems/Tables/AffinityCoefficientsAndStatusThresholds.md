# Authored action coefficients and status thresholds

Verified producer: effective patched AFINIT450D,273 indexed instructions,6,544 bytes, SHA-256 `2cb184f42dd1a9fed8fc185a05de541ddfeb3064c82cf5affa3e733a432a9cf0`. [Startup producer search](audit_coefficient_startup_origins.py), [29-source result](coefficient-origin-01/result.json); [field validation](audit_affinity_numeric_fields.py), [affinity-fields-01 result](affinity-fields-01/result.json). Reproduce with fresh directories:

```text
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_coefficient_startup_origins.py" coefficient-origin-02
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_affinity_numeric_fields.py" affinity-fields-02
```

The first audit resolves the28 unconditional base INIT2 initializer callees plus INIT2 through the pinned two-argument VFS probe, matches indexed byte identities, and decodes only numeric instruction operands. Strings are skipped. It searches direct references and statically resolvable scalar/fill/copy spans, including copies starting before the queried region. Explicit opcode64 integer payloads are read only where their destination span intersects the numerical target. All27 overlapping writes come from AFINIT. The second audit checks117 assigned cells against independent tables under three supplied prestates, preserving all unassigned sentinels, and rechecks native64 evidence. No full bootstrap or initializer runtime executes.

## Action coefficient lookup

G3B2A8C[index], indices0..11, has explicit authored values:

| Index | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Coefficient |150|140|130|120|110|100|90|75|50|25|0|−100|

AFINIT writes them in descending index order at words50..C0; index11 is literal subtraction0−100. [CALCREVISE](FieldMeanings/RevisionFields.md) separately clamps the eight-cell participant selector vector G53D42 to0..11. [BTRTN](../AI/BtrtnPolicyAndCoefficients.md) and other action methods use the selected vector element as the index into this lookup. This recovers the actual coefficients, including zero and negative values; no percent clamp or guessed immunity/absorption label is applied. B001/B005 and several movement/action scorers admit only positive coefficients in their separately verified bodies. BTRTN coefficient publication itself preserves the negative value.

## Status threshold lookup

CALCILL and ADDILLSUB use G3B2A98[selector*10+column]. AFINIT has15 explicit opcode64 copies at wordsCA..110, each writing **seven cells**, starting at row1..15 column1. The record payload offsets run59B..60B at increments8 (length word plus seven values). Row0 and columns0/8/9 are not assigned by these writes; they remain unknown.

| Selector row | Columns1..7 |
|---|---|
|1..5|25,25,25,25,100,25,100|
|6..9|10,10,10,10,100,10,100|
|10|25,25,25,25,100,25,100|
|11|0,10,10,10,100,10,100|
|12|0,0,25,0,0,0,100|
|13|0,0,0,0,0,25,100|
|14|25,0,0,0,0,0,100|
|15|0,0,0,0,0,0,100|

Each assigned threshold is0/10/25/100. Under explicitly supplied stored rolls0..99, strict roll<threshold admits exactly0/10/25/100 roll values, respectively;105 boundary enumerations verify that interpretation. The [complete numeric status gate/application](../Combat/StatusGateAndApplication.md) retains initial count/character gates, nonpositive-input roll bypass and later ADDILLSUB threshold/capability guards. In particular threshold0 also prevents mutation on the nonpositive bypass. Threshold100 does not bypass those other guards.

[ILINIT sampled definitions](../Combat/Modifiers/Definitions/ILINIT-status-definition-contract.md) give slot5 column1 and slot17 column7. Joining only these verified selectors: slot17 uses authored100 for every selector row1..15; slot5 uses25 in rows1..5/10,10 in6..9, and0 in11..15. This is a numeric lookup relation; human status/affinity names remain unknown.

## Contradictions and remaining boundaries

The runtime index's two observed threshold rows undercounts authored row1..15. The earlier [bounded INIT/IMINIT producer search](../Combat/Modifiers/ThresholdOrigin/initializer-threshold-origin.md) correctly found no direct writes in its two sources; it did not examine AFINIT and is retained. No native allocation extent is inferred from this larger authored population. The search window160 cells is a query region, not proof of a160-cell allocation.

AFINIT is the13th base initializer in INIT2's ascending4501..451C call list, after ILINIT450C and before later RTINIT4510. The list is separately pinned in [initializer call order](AppendAutorunCallOrder.md). Subsequent writes, append AFINIT behavior, conditional startup execution, source overrides, computed aliases and native owners remain open. Initializer fields missing from these writes are not filled with guessed zeros. “Affinity” is a naming inference from the script identifier, not a decoded enum or displayed label. OpenMaid analogies do not override the numeric producer/consumer chain.

Effective [append AFINIT source audit](audit_append_affinity_sources.py), [append-affinity-01](append-affinity-01/result.json), resolves all three namespaces through the unchanged metadata-only resolver. Each selected archive body consists solely of RET, with no coefficient/threshold writes or RNG. These specific append callees therefore preserve the base tables on ordinary return; other append initializers/native callbacks remain separate possible writers.
