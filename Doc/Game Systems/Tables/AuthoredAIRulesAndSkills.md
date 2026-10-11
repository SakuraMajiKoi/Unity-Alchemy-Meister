# Authored AI rule and skill fields

Verified **base-source numerical assignments**, not complete startup state. [Effective inventory](ai-init-03/result.json), [inventory collector](audit_ai_initializer_inventory.py), [field audit](audit_authored_ai_fields.py), [six incoming-state checks](authored-ai-01/result.json), [rule records](authored-ai-01/rule-entries.json), [skill records](authored-ai-01/skill-fields.json), [every numeric write/site](authored-ai-01/numeric-write-history.json).

| Source | Effective ID / SHA256 | Numerical scope |
|---|---|---|
|RTINIT|4510 / `6cf42d9aa1f05132184cb3fe63970a625e02337073f8dae67acef06b27658841`|3395 instructions:3368 MOV,26 literal SUB,1 RET; complete body|
|SKINIT|450B / `6eaba497f5f9a29967a12c422729d9204fe14de27f394b2ce8ce21280f956989`|5404 instructions:4179 MOV,473 literal SUB,751 string opcodes,1 RET;4653 numeric instructions retained|

Readable indexes identify effective patched counterparts before the two-argument, nonextracting VFS probe checks hashes. All numeric assignments have global-int destinations and literal inputs. There are no numeric branches or child calls. SUB materializes signed negative authored values. String opcode192 is counted and skipped; its referenced strings are never read, viewed or retained. This does not verify string-manager behavior or complete startup invocation.

Reproduce from workspace root with fresh suffixes:

```text
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_ai_initializer_inventory.py" ai-init-NN
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_authored_ai_fields.py" authored-ai-NN
```

The field audit pins retained inventory/source/artifact identities. Its sequential numeric projection agrees with a last-writer literal model under initial0,−1 and INT_MAX for both sources, including an untouched sentinel. **Unassigned cells stay unknown**: omitted JSON fields are not zero defaults. Declared schemas below use native consumer strides; the1000-row/ID extraction windows follow observed bank spacing, not proof of every valid index or every runtime allocation bound.

| Rule base | Native row/entry indexing | Authored distinct cells | Meaning |
|---|---|---:|---|
|14D09E|row*50+entry|840|Method code; zero terminates at runtime|
|1593EE|row*50+entry|840|Strict policy draw threshold; populated25..100|
|16573E /171A8E|row*50+entry|419 /294|Method-dependent arguments; preserve negative values and absence|
|17DDDE|row*50+entry|119|M011 cyclic ordinal|
|18A12E|row*50+entry|37|M011 step cutoff control, nonzero1..3|
|19647E|row*50+entry|0|No base-source writes; consumer meaning unresolved|
|1A27CE|row*50+entry|54|Positive usage cap; populated1/2/6|
|1AEB1E /1D350E|row*150+entry*3+slot|30 /28|Required/forbidden one-based flags|

There are840 distinct method entries across220 rows, with no auxiliary-only entries. All25 mapped codes except7 occur. Method counts:1=117,2=60,3=82,4=17,5=87,6=60,8=8,9=1,10=1,11=119,12=10,13=4,14=13,15=3,16=10,17=8,18=2,19=40,51=81,52=26,53=29,54=9,61=3,71=50. These are authored table entries, not native calls, reachable turns or content-completion statistics.

M009 is row227/entry0 at probability100. M010 is row273/entry0, probability100 and arg2=50; arg1 is **unassigned**, so this source alone does not prove which resource it tests. M018 occurs at row102/entry1 probability100 and row129/entry1 probability30. Phase/participant selectors and append overlays still determine reachability.

Preserve the source's repeated assignments: row239/entry15 is M011. Words1D97..1DB0 first write X11,Y1,ordinal16,step-control2; words1DB5..1DCE write the same entry again with X11,Y4,ordinal1,step-control2. The final ordinal is1, not16. The resulting row has ordinals1..15 followed by another1; do not repair this to an assumed16-step cycle. Row221 explicitly writes entry0=M012 and entry3=M001, with entries1/2 absent. If those missing method cells are zero after true startup, MVRTN stops before entry3; their actual initial state/other writers are unresolved.

| Skill base | ID stride | Explicit population | Verified consumer role |
|---|---:|---:|---|
|3A1C80|1|376 IDs|Type classification|
|3A3BC0 /3A3FA8|1|239 each|Encoded minimum/maximum; nonzero decoded by minus1|
|3A4390|1|42|Equipment-type compatibility mask|
|3A4778 /3A4B60|1|40 each|Area target mode / area template selector|
|3A4F48|1|40|FIELD result4 counter increment|
|3A5330|1|169|Encoded coefficient-column selector|
|3AF740|3|244 cells|Three signed resource effects used in eligibility|
|3B0AC8|2|70 cells/35 IDs|Paired normalized-character requirements|

The40 counter increments coincide with all26 type9 and14 type10 assignments:27 values5,9 values3,4 values4. Combined with [counter mutation/eligibility](../AI/ScopeStateOrigins.md), this strongly supports an area-action reuse delay. The displayed label and complete decrement cadence remain unknown. All40 also have area target/template fields. Area mode2 occurs at IDs762,763,797. Resource effects include negative costs and positive first-resource effects; missing resource columns remain unassigned.

Fourteen of35 paired IDs explicitly encode minimum1, hence minimum0:621,623,631..637,681,683,685,687,689. They provide authored data for [SELACT's paired zero-range filter](../AI/SelactPairedRangeFilter.md), although equipped-loadout/partner reachability is not proved. The ranges contradict applying OpenMaid's different-address94-active-skill/1..2-range annotation to this executable: this source has239 explicit range pairs and encoded minima1,2,4,5,6. OpenMaid names are hypotheses; the effective assignments and native consumers govern.

## Retained failures and remaining sources

[ai-init-01](ai-init-01/failure.txt) attempted full namespaced ID0100021C through the pinned base-only probe, which exited nonzero. Its [source snapshot](ai-init-01/audit_snapshot.py) and completed RTINIT numeric subset remain retained. Original child stderr was not captured in a separate file. A single repeat in02 captured the [complete child diagnostic](ai-init-02/prior-namespace-failure.stderr.txt): `FileNotFoundException`, numeric ID outside the archive table. The02 collector then failed its incorrect expectation of `ArgumentOutOfRangeException`; [failure](ai-init-02/failure.txt), [source](ai-init-02/audit_snapshot.py). Current03 uses the retained diagnostic and does not repeat that failing probe. No native/tool/runtime source was changed.

Six append initializer IDs are unresolved by this base-only probe:0100021C,02000100,0300023A and01000217,020000FB,03000235. A subsequent [append source/field audit](AppendAIRulesAndSkills.md) resolves their archive/loose identities and conditional numerical union through an existing metadata tool; native invocation remains open. Recover global allocation/default ownership, phase-row assignment, usage reset and loadout constraints before assigning missing values or treating sparse rows as reachable policies. Seven-attack CALCSCOPE bank collision reachability remains open.
