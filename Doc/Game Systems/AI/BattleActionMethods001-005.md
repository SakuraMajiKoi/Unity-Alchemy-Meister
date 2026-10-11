# RTN_B001..005 battle-action ranking

[Effective-source census](battle-methods-src-01/result.json), [collector](audit_battle_method_inventory.py), [numeric audit](audit_battle_methods.py), [469-case result](battle-methods-01/result.json) recover all105 instructions across five bodies. No direct RNG, child script or native-context call occurs in any body. Source identities are checked through the timed nonextracting VFS probe before indexed numeric reading; no strings occur. The numerical projection compares every global and ordered action publication to separate equations, reusing pinned native fresh-local, signed arithmetic and stable-sort contracts.

| Method / ID | SHA256 | Instructions / cases |
|---|---|---|
|B001 /44B6|`f675772502424c66d41fd0502453c40848b1ae96950a15760bba87d57cdb7a97`|29 /181|
|B002 /44B7|`d5280b41dac9f3c0705942ed120cef35de782521ef0c680c908bbbabff763d84`|13 /64|
|B003 /44B8|`90b1890361950da7d30a3ea559f3626cc0ccce01fb4611613f033bcdd048d36e`|6 /16|
|B004 /44B9|`dd02b5df7671e2e1bb33af23b202a57abea509feb0b09aa109d290889a7b8b83`|9 /64|
|B005 /44BA|`54502de9a2e54ff8f9276329a90cc5603c82a1cb7674b4930be9c6c92472ebff`|48 /144|

All write G60C4A[G2A9B89] and result G4289=1 on success. When no action qualifies, they leave both incoming values untouched. None modifies either movement or battle usage counters. Their names here identify resources, not displayed skill/behavior labels.

B001 scans action IDs0..999 ascending. Admit coefficient G52C3A[id]>0 and type G3A1C80[id]!=2; the type read is eager even when coefficient is nonpositive. Candidate ordinal n begins at fresh0 and advances **only for admitted actions**. Key is `-wrap((coefficient<<16) + G4F9DC[aliasedParticipant*20 + signedRem(n,20)])`, with wrapping at each integer operation. Stable ascending signed sorting chooses the first key, preserving ascending action ID on ties. This reuses stored rolls0..19 cyclically, rather than drawing or indexing the roll by action ID/rule entry. A41-candidate fixture proves repeated reuse. Shift/NEG overflow governs order; mathematical coefficient dominance is invalid across wrapping.

B002 selects action22 when coefficient22 is strictly positive, otherwise action21 if its coefficient is positive. It does not compare the two magnitudes. B003 selects action0 only when coefficient0 is positive. B004 reads the current battle rule's arg1 G21059E[row*50+entry] and selects that ID when its coefficient is positive, without an independent type/range gate.

B005 scans IDs0..999 with the same positive-coefficient/type!=2 eligibility as B001. If the aliased participant equals original G538C2, attacker=original and defender=G538C3; otherwise attacker=G538C3 and defender=original. Thus arbitrary third-participant aliases do not automatically become attacker. Type6 uses stat columns4/5; all other admitted types use2/3. For attack column a and defense column d:

```text
adjusted = wrap(G54062[attacker*14+a] + G3ACC48[action*10+a])
scaled   = truncTowardZero(wrap(adjusted * G52C3A[action]) / 100)
score    = max(1, wrap(scaled - G54062[defender*14+d]))
```

Best starts0. Strictly greater score publishes a new action immediately; equality leaves the earlier, lower action ID. Once any candidate exists, its clamped score is at least1 and final result becomes1. This is the selector's estimate, **not** full CALCDMG/combat damage: terrain, hit/critical/status and other modifiers cannot be added by convention. Fixtures exercise physical/type6 columns, skill stat offsets, negative values, wrapped multiplications and ordered intermediate publications.

Reproduce with fresh suffixes:

```text
C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_battle_method_inventory.py" battle-methods-src-NN
C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_battle_methods.py" battle-methods-NN
```

Both audits passed first attempt. Fixtures cover empty lists, type2 exclusion, positive/zero/negative coefficients, signed extrema, stable/cyclic ties, opposite roles, preset result0/9, preference IDs including an explicitly supplied negative index and repeated publications. No valid-loadout/native-error/seed/gameplay claim follows. OpenMaid's four-provider metadata reflects base RTINIT population; conditional append data includes B005 at row131. [BTRTN caller](BtrtnPolicyAndCoefficients.md) still has a separate mocked-child audit; jointly compose it before declaring that boundary closed.

Supplementary [real-child composition](ComposedBtrtnSelection.md) now closes the numerical caller/selector boundary in4,418 fixtures. The historical mocked-child audit remains unchanged; CALCSCOPE/SELACT and native refresh/lifecycle joins remain open.

[AFINIT-authored coefficient fixtures](AuthoredCoefficientRanking.md) now independently recheck ranking/publication in1,009 cases; this supplements the earlier synthetic extrema proof.
