# FIELD phase actor scan: descending IDs and helper-controlled exit

Verified caller contract: FIELD words52C3..5356 scan participant IDs49 down to1 when G4F9DB is nonzero. They invoke internal helper538B for active participants whose category equals G4FDCB and whose coordinate has a nonzero land classification. The loop stops only when that helper leaves local2F54 nonzero. This is actor iteration evidence, not a complete enemy/action priority rule.

Effective FIELD:214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8,563 indexed instructions. Readable/effective VFS identities agree. Offsets are body words, file byte=`0x3C+4*word`.

If G4F9DB==0, the block jumps directly to5356 and preserves the previous G538C2. For any nonzero gate (including negative values), it writes G538C2=49, then repeats:

1. Require G538C2>0.
2. Require bit0 of G53C16[currentID]. Unlike [participant tags](FieldCellMasks/ParticipantTags.md), bit18 is not an exclusion here.
3. Require G60CAE[currentID]==G4FDCB.
4. Read endpoint `G4FDE5[(2*Y)*53+2*X]` from the participant coordinates; require its `G2A3561` classification to be nonzero.
5. Call helper538B at5341. If local2F54 is nonzero afterward, return via534B; otherwise decrement G538C2 and continue.

If every helper result is zero, or no participant qualifies, the counter reaches0 and the caller continues at5356 with G538C2=0. The caller itself does not select the highest eligible actor unconditionally: a later lower ID can be the one whose helper requests return. All descending counter writes are observable. The helper's mutations and result meaning need independent recovery before labeling this an AI turn order.

Reproduce: `python -B "Doc/Game Systems/AI/audit_phase_actor_scan.py" NEW_RUN_NAME`. [phase-01/result.json](phase-01/result.json) retains24 raw instructions and135 raw/equation fixtures. Cases vary gate0/1/-1, current category0/1/4, active/high/negative flags, category mismatch, class0, multiple eligible IDs and explicit helper results at ID0/21/49. Tests compare exact global state, all counter writes and helper-call ordering. The helper is mocked to supply local2F54 and preserve globals; no actual538B policy is executed. Coordinates and classifications are supplied fixtures, not original map defaults.

Native pointer/branch/signed integer contracts reuse pinned preceding evidence; source indexes, effective VFS and the current OpenMaid lifecycle comparison are consulted. No original process, runtime/test/shared-planning edit or protected content occurs. The selected caller contains no opcode60, but helper538B and later owner paths have separate RNG obligations.

Unknown: G4F9DB's initialization/display meaning, the phase/category owner, helper538B's full eligibility/destination/action/result behavior, native actor mutations during that helper and complete route ordering. Next recover538B's numeric calculation/call boundaries and their relation to CALCSCOPE, FIELD cell flags and BTRTN; preserve presentation/content calls as opaque boundaries.
