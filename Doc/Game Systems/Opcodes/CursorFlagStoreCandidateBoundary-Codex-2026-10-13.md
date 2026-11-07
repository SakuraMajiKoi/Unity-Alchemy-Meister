# Cursor flag-store candidates and fixed window vtable

The read-only executable-section candidate census finds three store-shaped encodings for the two literal offsets window29F4/VM462C. They occur at48C7F8 (immediate0),48C87C (register source index0) and48CFA1 (register source index0). The first two agree with the separately verified refresh/constructor zeroing contracts. The third is a new research candidate. **This raw census does not establish its instruction boundary, operand width, W receiver, source value or reachability; it is not a proven positive setter.** No matching immediate nonzero candidate exists within these selected raw forms, which does not prove global absence.

The detector has41 synthetic framing checks for displacement, ModRM/SIB shape, truncation and immediate/register forms. It scans executable-section raw bytes only; no strings/assets are decoded. Prefixes, other store encodings, indirect/alias writes and nonmatching displacement forms remain outside the scan. The first validation incorrectly expected an immediate constructor store; that failure is preserved. Fresh R2 checks the known register-source encoding. Constructor EAX=0 is established by the earlier primary graph, not inferred from a raw register-store candidate.

A separate fixed64-byte numeric table read checks16 cells from the constructor-installed vtable582A64. Known slot20 remains48CE90. Slot14 at cell582A78 is48C750; this supplies a concrete independently pinned root for a new bounded window investigation. The16-cell extent is an audit budget, not a recovered vtable length. Neither nearby code ordering nor the closest preceding vtable target proves which method owns48CFA1. The missing positive-writer and canonical post-startup state questions remain open.

[41-check candidate census](cursor-flag-store-candidates-r2-codex-9882b761bacb4030badc19f28238c290/result.json), [fixed16 numeric cells](cursor-window-vtable-metadata-codex-72274dfe45a34ee0b6fc63d5c6a088ee/result.json), [19 exact primary constructor/dispatcher checks](CursorFlagAndHostCommands-Codex-2026-10-13.md).

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_flag_store_candidates_r2.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_window_vtable_metadata.py'
```

Both use the immutable original by pinned identity and write only fresh owned artifacts. No original/native/API/Unity or external disassembler execution, asset viewing/export, protected content or restricted-operation retry. A new fixed slot14 profile has been prepared and mocked; independent source/control review is mandatory before collection. Raw candidates are not opcode/host/lifetime acceptance.
