# FIELD's overlapping-coordinate target selector

Verified numeric path: FIELD words8B9D..8C44 select G538C3 from active participants at the exact X/Y of G538C2 with a different category. The scan runs49 down to1, overwriting on every match; the final target is therefore the **lowest qualifying ID**. This selection precedes the internal8C45 setup path that reaches the [paired BTRTN caller](FieldBattleRoutineCallOrder.md), subject to further route gates. The entry's whole-route reachability remains unproved.

Effective FIELD `0x4547`:214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8,563 indexed instructions. The Readable candidate and pinned effective VFS agree. Offsets are body words, file byte=`0x3C+4*word`.

When G428D is nonzero,8B9D falls through to8BA4 and jumps directly to8C45. It neither clears nor recomputes G538C3. The retained target can therefore survive this arm; validity must be established elsewhere.

When G428D==0,8BA7 clears G538C3, then starts the local participant ID at49. For each ID down to1:

1. Require bit0 of G53C16[id]. Other flag bits do not suppress this scan.
2. Require G60CE0/G60D12 to equal the first participant's coordinates exactly.
3. Require G60CAE[id] to differ from G60CAE[G538C2].
4. Write the matching ID to G538C3, then continue scanning rather than break.

ID0 is never scanned. There is no explicit self-ID exclusion; self fails the different-category condition. No distance, category-group compatibility, movement cost, action weight or RNG is read by this selection. Different categories qualify even if their separate group table could link them; this code tests category inequality directly. A participant flag0x40001 qualifies here despite failing the [participant-tag scan](FieldCellMasks/ParticipantTags.md), whose mask excludes bit18.

At completion, a zero target returns via opcode5 at8C44. A nonzero target performs internal call8C45 at8C41 and then returns; the audit stops before that callee. Earlier matched IDs remain observable intermediate global writes. Replacing the loop with an ascending first-match shortcut preserves only the final ID, not those mutations/order.

Reproduce: `python -B "Doc/Game Systems/AI/audit_contact_target.py" NEW_RUN_NAME`. [contact-01/result.json](contact-01/result.json) retains28 raw instructions and126 independently checked fixtures. Cases vary bypass0/1/-1, initial target, actor category0/1/4, no/one/multiple contacts, inactive/negative/high flags, mismatched coordinates/categories and self. Exact global state, reverse-ordered target overwrites, and call/return boundary are checked against an independent ascending minimum-ID oracle. Supplied coordinates and flags are tests, not observed native play state.

A scoped numeric inspection found a direct8C45 call at FIELD57E7 and this call at8C41, but no direct opcode8F literal call to8B9D in the indexed body. This does not prove the selector is dead: computed targets, callback registration, another context or entry table may reach it. Do not use its existence to claim it executes on the normal enemy route. Its input owner and reachability are recorded unknown.

Readable file/call indexes, effective VFS and previously pinned native pointer/MOV/branch contracts establish source semantics. OpenMaid's current lifecycle comparison does not establish the entry owner or faction labels. No original process, runtime/test/shared-progress edit or protected-content access occurs. This is a verified bounded selector, not full enemy AI reconstruction.

Next dependencies: recover G428D's owner and how8B9D is entered; trace57E7 and8C45 into battle/action publication; distinguish this contact criterion from multi-target list G537C2 and general enemy movement/target ranking.
