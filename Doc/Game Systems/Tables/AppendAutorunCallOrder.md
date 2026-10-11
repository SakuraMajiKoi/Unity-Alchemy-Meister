# Append record0 initializer call order

[audit_ai_autorun_calls.py](audit_ai_autorun_calls.py) verifies three selected record0 sources using the existing metadata resolver without extraction. [autorun-ai-01](autorun-ai-01/result.json) pins current archive/index/loose identities, indexed numeric bodies and caller sites. Readable indexes are matched before interpretation. Namespace3's one string opcode is skipped without inspecting its payload. Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_ai_autorun_calls.py" autorun-ai-NN`, fresh suffix.

| Namespace | Effective SHA256 | Instructions/source |
|---|---|---|
|1|`93ec240379198e873695b712357d24b323d9b54201a143e2aa3e9a55f3ee28a9`|48/archive|
|2|`ab2aa2d88d10f2677629d1f0f3754ab32fce9d95aa3fe9e4c86729d95be20f5a`|50/archive|
|3|`27330ccb328253ffee428f72b18341a6d0d59b6c7601516dacc264ada8ab4cc5`|59/root loose|

Each source begins with28 literal opcode03 calls, words0,3,..51, before its later registrations. Call IDs are consecutive ranges0100020D..01000228,020000F1..0200010C and0300022B..03000246. There is no branch in these numeric bodies. **SKINIT is call ordinal10 at word1E; RTINIT is ordinal15 at word2D**, in every namespace. Thus their order within an invoked autorun is verified, independently of assuming alphabetical filename order. Other child initializers are not interpreted by this audit and may mutate global state or consume RNG.

Later, the three autoruns write G3D42E1/E2/E3 to **different scripts**01000234/02000118/03000252 at words8B/95/9A respectively. These registrations are not the record0 initializer calls. INIT2's later gated32-slot G3D42E0 scan must not be mistaken for the native143 append-record0 dispatch. This audit inventories the direct registrations, not all computed aliases or those registered children.

[Native143 queue evidence](../Opcodes/AppendAutorunQueue.md) freshly proves ascending nonzero selector scanning, queueing packed record0 and gated first dispatch. The conditional [merged numerical initializer tables](AppendAIRulesAndSkills.md) have no append-order conflicts. Together these strengthen the startup dependency graph, but do not prove all mounted selectors are present, that queued dispatch finishes, or that every child initialization succeeds before gameplay. G428C gate, queue restoration/return, native namespace registration and global default allocation remain separate unknowns.

The earlier failed shell exploration of `$AUTORUN` is recorded in the append-field document. This successful collector uses owned Python source with literal names, avoiding that interpolation. The collector reuses the pinned source resolver with a hashed transform and records its identity; no original script bytes or text are written into the research area.
