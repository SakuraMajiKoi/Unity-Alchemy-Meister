# Normal string prefix and computed dispatch joins

The supported projections now execute the actual common reader prefix before constructor branches. They begin at425778 with ECX=VM, an explicit EBP frame anchor and ESP=EBP−40 decimal. The body copies the receiver, zerosEBX, reads frame indexVM+57FA0, computes120*frame, obtains the frame packet pointer at+57FB8, loads the tag four bytes before the selector's eight-byte payload slot, then dispatches through the pinned15-cell DWORD table425C70. Branch selection/frame/payload are computed rather than manually forced.

| Projection | Prepared states | Recorded scope |
|---|---:|---|
| Four ordinary storage readers | 720 |180 per tag5/8/11/14;576 copy calls;72 first-NUL truncations and72 declared-length NUL preservations. |
| Ordinary literal reader |198|Three selectors, two frames, three word offsets and11 synthetic inputs;162 copy calls;whole output/source/scratch guards and metadata. |
|192/193 caller with reader prefix and inline cleanup|936|312 base memory fixtures across three register/flag profiles;180/756 by handler;3,492 copy calls and2,448 local resets. |

The caller join preserves progress5/7-before-operands,192 reader2/writer1 and193 reader3/reader2/concat/writer1 order. Its child reader uses the real prefix and dispatch, then actual selected constructor/assignment/copy graphs. Whole source/output/heap-prefix guards and28-byte inline temporary resets remain checked. The936 states are profile-expanded prepared states, not936 unique memory fixtures; excluded overlength/growth labels are not passes or unique case evidence. These independent projection scopes must not be added as complete opcode/native coverage.

All stop before425C50's compiler epilogue. That common block includes local unwind state, output-register transfer and RET8, verified statically; the models supply caller/child compiler frames and return/nonvolatile/RET bridges. Compiler prologue/epilogue/SEH/cookie and full ABI remain unexecuted. Valid source object/table/frame/scratch extents, output capacity15, CRTfeature0 and clearDF are supplied. Unsupported tags, special32771, numeric/formatter/FP/error/failure/growth/free/ownership/runtime/player paths remain outside this contract.

Independent source/oracle review supports the common-prefix and caller delta. It corrected its own field/hex misreads: the packet field is57FB8 (SIBscale is not displacement), and decimal4349008 is425C50. One historical source header still says no switch; actual source/result includes the computed switch, as audited here. The immutable source/result is preserved; that header is not evidence of exclusion. No models were independently rerun by the reviewer.

[720 storage states](string-reader-prefix-four-storage-copy-join-codex-6722e4d9b70840b394d97e4be64b81b2/result.json), [198 literal states](string-reader-prefix-literal-copy-join-codex-2a60ba61cb8f41eea5819054918ac7f6/result.json), [936 caller states](string-handler-reader-prefix-cleanup-codex-dc1f41d833e14710ab90acc35512869f/result.json), [corrected independent review](../ToolingIsolation/Reviews/codex-string-prefix-dispatch-independent-f478e10facd14f7faeec5ce7d18d4c00/result.json), [primary switch metadata](string-resolver-switch-codex-f8ad627a6e0742248ced8c228e82fb04/result.json), [prior inline cleanup and retained failures](StringHandlerInlineCleanupJoins-Codex-2026-10-13.md).

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_reader_prefix_four_storage_copy_join.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_reader_prefix_literal_copy_join.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_handler_reader_prefix_cleanup_join.py'
```

Fresh own artifacts and pinned primary/module/table identities. Prior Readable/effective FIELD/manifest/OpenMaid provenance remains scoped separately; no new source script or actual literal text was decoded. No original/native/API/Unity/allocator/fault/restricted-operation execution, protected content, Claude-owned changes or shared acceptance promotion. C-013/C-019 are strengthened at normal prefix/order/inline lifetime; their complete contracts remain partial.
