# Participant policy rows and removal usage clearing

Verified SETEN4434 SHA256 `95d63c449231fdf7d40ce8cb7b1825a8270196eec5310e42eaf87c7bb64ed3ac`, word3E..102; [audit](audit_seten_policy_rows.py), [27 instructions/180 fixtures](policyrows-01/result.json). The window begins after character/record/name publication, so no name/string copy is read or projected. Both effective VFS and immutable numeric BIN hashes are checked.

| Field | Native role |
|---|---|
|G2A9B89|Incoming participant slot p|
|G2A9B8A|Incoming stage/spawn record r|
|G2A9B8B|Incoming character/template t|
|G140AA4[r*3+j]|Three authored movement-policy rows|
|G140AFE[r*3+j]|Three authored battle-policy rows|
|G61ED8[p*3+j]|Published participant movement-policy rows|
|G61F6E[p*3+j]|Published participant battle-policy rows|

When r is nonzero, SETEN copies exactly three values from each record bank to its participant bank. It preserves zero, negative and large supplied values without template fallback. When r is exactly0, template802 fills all three movement slots with223 and battle slots with21; every other template fills movement247 and battle32. Native2D8 positive-count repeated-value filling and63/1B0 pointer/forward-copy contracts are reused from pinned evidence. No RNG or child script occurs in this window.

[MVRTN](../../AI/MvrtnRulePolicy.md) selects movement row using `G61ED8[G538C2*3+G320B]`. The indexed BTRTN numeric caller likewise uses G61F6E with aliased G2A9B89 and G320B; the runtime-table index identifies both consumers. Phase enum/display labels, out-of-range indexing, when G320B changes and authored record population remain unresolved. Do not normalize this selector or derive phase names from genre conventions.

The [conditional authored union](../AppendAIRulesAndSkills.md) supplies row223 methods17,3,19,4 at entries0..3, and row247 methods52,17,8 at entries0..2, all probability100. Several auxiliary fields are unassigned, so complete policy execution still requires real startup defaults. This verifies data connectivity, not that a particular native enemy reaches those rules.

The independent model compares all incoming/global state under participants0/7/49, records0/1/7/29/−1, templates0/93/802 and four vectors including signed extrema. Adjacent bank sentinels survive. Negative record fixtures use explicitly supplied addresses and do not establish valid authored records or general native error behavior.

## REMOVECH's exact clearing window

Verified REMOVECH4435 SHA256 `e6797e1da6ef8ea81647077140cf4637a61d86f3a0976aaaded1ad74750a53e8`, word196..1BF; [audit](audit_removech_usage_clear.py), [six instructions/12 fixtures](usage-clear-01/result.json).

1. Bind pointer2 to `G62004[p*50]`, then pointer0 to that address.
2. Clear **20** integers through pointer0.
3. Bind pointer2 to `G629C8[p*50]`, then pointer1 to that address.
4. Clear **20** integers through **pointer0 again**.

Consequently entries0..19 of movement usage are zeroed twice, entries20..49 survive, and this window does **not** clear G629C8 at all. The runtime-table index associates the latter bank with BTRTN. There is no native/source basis for silently changing the count to50 or the second pointer to1. Other removal paths/writers could still affect these banks and are outside this proof.

Nonzero incoming sentinels1/−1/INT_MAX, participant slots0/7/49 and an explicitly supplied negative-index fixture compare all globals, both resolved pointers and40 individual writes. Boundary cells and the full second row remain untouched. In the conditional1202-entry RTINIT union the largest authored entry is15; no assigned rule entry20+ occurs. Thus tail preservation alone does not establish a bug affecting authored movement rules. Native storage behavior still matters for exact reconstruction and optional data modifications.

Reproduce with fresh suffixes:

```text
C:\Python314\python.exe -B "Doc/Game Systems/Tables/FieldMeanings/audit_seten_policy_rows.py" policyrows-NN
C:\Python314\python.exe -B "Doc/Game Systems/Tables/FieldMeanings/audit_removech_usage_clear.py" usage-clear-NN
```

Both audits passed first attempt. They establish bounded numeric publication/clearing, not full spawn/removal, persistence, usage cadence, live native parity or route-wide RNG. Next recover stage-record row initialization, BTRTN's usage mutations and other G62004/G629C8 writers through indirect/bulk paths before declaring lifecycle closure.
