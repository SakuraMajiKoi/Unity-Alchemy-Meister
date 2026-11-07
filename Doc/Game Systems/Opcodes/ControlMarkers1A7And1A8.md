# Native1A7 and1A8 current-frame markers

[Audit](control-markers-01/result.json):PASS40 states. Fresh pinned native handlers416DB0/416DD0 are each six straight-line instructions: read current frame indexGNative[VM+57FA0], compute120-byte stride, write VM+58014+120*index, return.1A7 writes3;1A8 writes1. Neither reads its authored operands, calls a helper, draws RNG, checks prior marker or performs presentation work.1A7 is therefore not a state-free no-op.

All modeled memory, single-write order and ECX preservation match independent equations for contexts0/1/7/39 and prior markers−1/0/1/3/INT_MAX. Valid mapped VM/frame storage is a precondition; neither handler validates that address here. Native dispatcher advancement, scheduling meaning, malformed-pointer faults and caller lifecycle remain separate dependencies.

Effective UNITECH122 is freshly resolved through the pinned two-argument VFS probe and matched to immutable Readable bytes. Indexed decoding retains only1A7/1A8 numeric sites; the comment/string operand's contents are never accessed. Catalog arity1/0 and authentic adjacent sites corroborate syntax; no live authored route is executed. Existing Ghidra exports and OpenMaid opcodes.toml are pinned as reference metadata. OpenMaid claims do not replace native evidence.

This establishes the complete opcode-specific handler contract and qualifies both rows for V in the new index. V does not claim complete dispatcher/dependency/production/end-to-end parity. Current runtime implementation remains unassessed by this research-only audit. No failed audit; the script-creation shell emitted an escape-sequence warning before the valid generated source ran, with no changed behavior.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_control_markers.py" <new-run>`.
