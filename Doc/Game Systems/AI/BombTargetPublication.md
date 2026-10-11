# SETBOMBTARGET eligibility and ordering

Verified65-instruction archived SETBOMBTARGET447D,1688 bytes, effective VFS identity SHA-256 `e2a1f8d98b7a96a07f3ac76fabbc8a8ddd374c729543a37d14bcc580866c044e`. Source `Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SETBOMBTARGET.BIN`; script/runtime/database indexes establish identity and field cross-references. Exact OpenMaid method/field searches found no matching independent evidence.

[Audit](audit_bomb_targets.py), [7,680-case result](bombtargets-01/result.json). Reproduce from workspace root: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_bomb_targets.py" bombtargets-02`, choosing a new directory. Full numerical body, no helper mocks; stable signed wrapped-key sorting and fresh zero locals reuse pinned native operator evidence. This is an independent script/equation comparison, not native gameplay execution.

Reset G537F4 to0. Scan participant IDs1..49 ascending. Require G53C16[p] bit0 and **nonzero** G534E9[y*27+x]. Negative grid values also pass. Action mode is G3A4778[G3A10C7]: mode1 admits every eligible category; mode2 admits clear G5340A category bits; every other mode admits set bits. Exact displayed mode labels remain unknown.

Append each admitted participant once. Its sort key is:

- Original actor:0 for action IDs791..796 inclusive, otherwise signed INT_MAX.
- Other participant: `wrap32((gridValue<<16)+(y<<8)+x)`.

Sort ascending signed key with fresh-zero second-key vector; ties retain ascending participant scan order. Copy sorted participant IDs into G537C2[0..count-1]. Entries beyond count are left unchanged. Negative/overflowed keys can precede actor key0; the special actor rule is not an unconditional first-place guarantee. The ordinary INT_MAX actor key sorts last, subject to equal-key stable ties.

G534E9 is a supplied area grid; its exact BOMBSEEK producer and distance semantics remain a separate dependency. This helper neither draws RNG nor calls another script. Every participant is scanned once, so distinct IDs at overlapping coordinates remain separate entries while the same ID cannot be emitted twice on normal bounded execution. This refines [M071](ActionMethod071.md): its consumer can count duplicate mock entries, but the verified native publisher does not generate them. M071's ranking contract and retained duplicate fixtures remain valid consumer evidence.

7,680 cases compare all global cells, count, sorted index order and zero draw count: action modes0..3, masks0..3, actor absent/present, special-range endpoints/outside IDs, inactive participants, overlapping coordinates, zero/negative/wrapped grid keys and tie order. Actual grid construction, invalid coordinates/categories and full BOMBSEEK→publisher→M071 composition remain unresolved.
