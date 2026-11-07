# Queue initializer: normal body continuation and opaque callees

The verified prefix's `484EEC` edge now has a fresh 30-site graph without locally unresolved edges. Together with the retained 72-site prefix, it provides the ordinary constructor body through the compiler restoration boundary. The [strict collection identity](pending-queue-continuation-exact-export-codex-29238b2920e74098973e2a4711ee8d4a/result.json) verifies all 124 sites across this graph and the separate pending worker. The collection passed the independent source/profile gate, 21 mocked controls and the capped fresh Ghidra run; owned processes ended at zero, original hash stayed unchanged and existing research metadata did not change.

The continuation's added DWORD effects relative to the same receiver are:

| Value | Offsets, hexadecimal |
|---|---|
|FFFFFFFF|B548, B610|
|0|B54C, B558, B55C, B560, B564, B568, B574, B578, B57C, B588, B58C, B614, B630|

Do not assign clock, capacity, resource or UI meanings to these fields without their producer/consumer contracts. The earlier base, two buffer requests and paired 1000-DWORD spans remain separately pinned in the [prefix proof](QueueInitializerNormalPrefix-Codex-2026-10-14.md).

Two calls occur in order: `484F0C -> 47B110`, then `484F11 -> 478DD0`. Their native effects and argument/preservation contracts remain unknown. Under a bridge that clobbers ECX in the first call, the second call sees that clobber; the caller does not restore an owner receiver between them. Therefore the second ECX value must not be described as a verified this-pointer. No helpers were followed or executed.

The [R2 oracle](queue-normal-body-continuation-oracle-r2-codex-74904204283e42bd9f9d4b8028cd35f3/result.json) passes 216 fixtures: two receivers, two poison patterns, three register profiles, two buffer pairs and nine independent ordinary opaque-return pairs. It compares the complete C640-byte image starting at receiver-8, including both eight-byte guards, against the prefix-plus-15-field oracle; the two buffer images remain unchanged across the continuation. Earlier buffer self-link/byte-flag semantics reuse the unchanged pinned prefix evidence. Exact call sites and targets, EAX/ESI/local receiver, pre-restoration ESP and EBP are checked. Helper return words do not change the tested field image.

Independent source/result review by vm_owner_window_profile_review passed. R1 recorded targets but did not assert exact call-site IPs; R2 adds those assertions and the pre-FS stack/frame checks, preserving R1 and its review. This is not whole-function nonvolatile/return ABI proof. The model starts at ordinary body `484E18` and stops before FS restoration at `484F5D`; compiler entry/exit and the older outside roots `484F6C`/`484F98` remain excluded. Valid frame, buffers, ordinary helper return, memory/nonvolatile preservation and zero net stack effects are explicit bridge preconditions.

Remaining C-001/C-006/C-010 dependencies are the two actual callees, child allocation origin/extent/retirement, real queue consumer clocks and mutation, resource/device epochs, canonical owner startup and atomic Unity publication. This strengthens the normal constructor body without promoting opcode or runtime acceptance. Restricted operations and exhausted reviews remain parked; no native/API/host/game execution, runtime build or current user test occurred.

Reproduction: `C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_queue_normal_body_continuation_oracle_r2.py'`.
