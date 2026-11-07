# Native1AD marker and current-frame publication

[Audit](publish-control-marker-01/result.json):PASS100 complete opcode-specific handler projections and one effective FIELD4547 authored site. Fresh handler4172F0 is eight straight-line instructions, no operand read, helper, branch or RNG call. It writes1 to VM+58014+120*current_frame, then copies current frame index from VM+57FA0 into VM+9D734, in that order. Neither prior marker nor prior published frame is checked.

Contexts0/1/7/39, five prior markers and five prior published-frame values are independently modeled. Every prepared cell/neighbor and ordered write matches the two-field equations. Valid mapped VM/frame storage is a precondition; caller scheduling, malformed addresses, dispatcher advancement and local runtime acceptance remain outside this handler review. Native published-frame lifecycle and consumers need their own investigation.

Effective FIELD bytes/hash are freshly matched to immutable Readable source; only numeric1AD sites are retained. Ghidra exports from native-field-1ad and native-sc0000-entry-control and OpenMaid metadata are pinned. No string/scene payload or live route is accessed.

Contradictory retained prose: NativeOpcodeEvidence.md's1A8 section says1A8 does not validate prior progress unlike1AD. Its later FIELD initialization section correctly says1AD has no prior-progress gate. The complete native handler and both exports support the latter. The older paragraph remains untouched as contradictory evidence; do not implement a prior-marker gate for1AD from it. This review adds V to1AD in the owned index without editing shared accepted metadata or any runtime/test.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_publish_control_marker.py" <new-run>`. No failed audit. Next dependency: recover consumers of VM+9D734 and native dispatcher/progress behavior separately; do not infer them from this publication.
