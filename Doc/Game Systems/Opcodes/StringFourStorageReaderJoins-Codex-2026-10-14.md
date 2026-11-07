# Four ordinary string-storage readers

The normal tag8 global object-pointer branch now joins the actual object constructor, declared-length assignment and generic byte-copy graphs alongside tags5/11/14.240 prepared states pass:60 per tag,192 projected copy calls,24 first-NUL truncation cases for tags5/11 and24 embedded-NUL declared-length preservation cases for tags8/14. This extends the earlier180-state subset; that evidence is unchanged and remains valid within its prior scope.

Tag8 loads its index through the incoming payload pointer, obtains the global pointer table at VM+57F48, selects a DWORD at four-byte stride, loads the output receiver from [EBP+8] at425A3B, then calls40ACE0. The constructor copies the selected object's declared byte length through40A940. Tag14 uses its frame-local pointer table. In contrast,5/11 select an inline/heap character pointer and use40B5C0's first-NUL scan. The synthetic three-byte source [1,0,2] therefore yields one output byte for5/11 but three for8/14. No actual text, encoding or managed implementation mismatch is inferred.

Full32-byte output/source records, source buffer spans, heap-prefix guards, source preservation, constructor source pointer and output receiver are checked. Valid source capacities15/31 and lengths0..15, two frames and three indices are supplied. Outputs remain inline capacity15; larger/growth/allocation/free/error paths and canonical table initialization/ownership/lifetime are unknown. The model starts at verified branch roots; common prefix/switch/prologue/epilogue and full ABI remain separate.

[240-state result](string-reader-four-storage-copy-join-codex-68b95fa08ff94492a49d948edc80a959/result.json), [independent source/oracle review](../ToolingIsolation/Reviews/codex-string-four-storage-independent-d27e112f7c6348a3abefe89fd7c94a2a/result.json), [prior180-state subset](StringReaderConstructorCopyJoins-Codex-2026-10-13.md), [literal and normal storage composition](LiteralStringAndConcatStorageJoins-Codex-2026-10-13.md). Independent reviewer inspected source/numeric metadata and did not execute the models. Its brief receiver-load omission is recorded and corrected.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_reader_four_storage_copy_join.py'
```

Pinned own modules/primary exports and fresh immutable UUID artifacts. Readable/manifest/effective FIELD call-site and OpenMaid source comparisons remain separately pinned in prior notes; no new script/data file is decoded here. No original/native/API/Unity, actual/protected text/assets, allocator/failure/fault/restricted-operation execution, Claude-owned edits or acceptance-ledger changes. C-013/C-019 remain partial at their explicit remaining contracts.
