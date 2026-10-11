# FIELD post-action retry gate and stored-roll reuse

Verified: FIELD's actor helper538B dispatches an action path, then words53FB..54E1 can request another outer-loop iteration for the same participant. The post-action gate uses participant flag bit19 and capability slots33/34. This resolves one actor mutation excluded from the earlier [phase caller's mocked helper](PhaseActorOrder.md).

Effective FIELD:214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8,563 indexed instructions. Readable and pinned VFS identities agree. Offsets are body words; file byte=`0x3C+4*word`.

If local2F54 is nonzero, return before this state work. Otherwise require active bit0 of G53C16[p], where `p=G538C2`. Inactive participants return unchanged. For active participants:

1. If bit19 was already set, clear it and skip both capability/chance branches.
2. Otherwise, nonzero G548C8[p*1000+34] sets bit19 immediately.
3. Otherwise, nonzero capability33 reads **G4F9DC[p*20+0]** and sets bit19 only if this stored value is strictly less than `wrap32(G3B0319+GFD30F[p])`.
4. Reread bit19. If present, increment G538C2 by1 and return without the completion callback or counter decrement.
5. If absent, set participant bit16, assign local2F86=`p`, call internalBBEF, then subtract1 from the current G4F9DB and return.

The [outer phase loop](PhaseActorOrder.md) decrements G538C2 after helper return when local2F54 remains0. On the isolated retry arm, increment then decrement restore the same participant ID; no post-action instruction changes local2F54 on that arm. Participant49 transiently becomes50 before the caller's decrement. This is a concrete retry mechanism, not proof of the displayed skill name or an unconditional two-actions-per-turn rule: intervening action paths can change flags/state and remain separate owners.

Capability34 takes priority over33. Existing bit19 takes priority over both and suppresses the chance read. Unlike several ordinary capability predicates elsewhere, these two gates accept any nonzero signed value, not only1. The stored-roll chance path has no opcode60 and does not read or advance G534D4. It always reads column0 of the participant row; repeated invocations are not independent random draws unless another owner refreshes that row. This is an additional consumer for the [stored refill/order ledger](../RNG/Routes/Order/Refill-and-Exchange-Order.md).

Reproduce: `python -B "Doc/Game Systems/AI/audit_action_retry_gate.py" NEW_RUN_NAME`. [retry-01/result.json](retry-01/result.json) retains37 raw instructions and580 independently calculated cases. Fixtures cover participant7/49, response/nonactive exits, prior bit19, capability priority, stored rolls0/59/60/99, strict threshold60, negative/wrapped modifiers and work-counter underflow. Exact global state, chance reads and callback events are compared. BBEF is an identity mock; actual callback effects are excluded, and the decrement reads its returned current counter in a real execution. Global cursor13 in fixtures remains unchanged.

Native bit-clear/set, pointers, signed comparisons and wrap reuse pinned preceding audits, including [fresh opcode136](FieldCellMasks/TerrainMask.md). Readable indexes, effective VFS and previously recorded OpenMaid comparisons establish scope; no human skill labels are adopted. No native/game/player execution, runtime/test/shared-progress edit or protected content occurs.

Unknown: capability/status names and initialization, threshold and participant-modifier producers, BBEF effects, the action-dispatch paths' flag mutations, and route-wide refresh timing/thread identity. The caller model alone cannot close native retry/RNG fidelity.
