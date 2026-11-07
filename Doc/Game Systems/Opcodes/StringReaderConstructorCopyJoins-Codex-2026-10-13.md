# Supported string readers: first NUL versus declared length

The actual supported425750 branch bodies for tags5/11/14 now join actual short character/object constructors, assignment and generic byte-copy graphs on shared memory.180 valid prepared states pass:60 each for tags5,11 and14, varying frame0/1, index0/1/3, source capacity15/31 and five synthetic byte arrays of declared length0..15. There are144 projected generic-copy calls. Full output records, source objects/buffers, heap prefix guards, constructor receiver and source pointers are checked.

**Tags5/11 and tag14 have different byte contracts.** The global/frame28-byte record readers select inline record address for unsigned capacity<16 or the first DWORD heap pointer otherwise, then call40B5C0. That character constructor scans to the first NUL, initializes output size0/capacity15/first byte0 and assigns the scanned bytes through40AA90. The source record's declared length is not substituted for that scan in these branches. Tag14 selects its frame pointer-table object and calls40ACE0; that object constructor initializes the same inline output and calls40A940 with the source object and full slice. For the tested short objects it preserves the declared byte length, including an embedded NUL and later byte.

The synthetic declared three-byte source `[1,0,2]` yields size1 for tags5/11 and size3 for tag14. Across frame/index/capacity variants,24 cases truncate and12 preserve that embedded-NUL source. This is a native helper/branch distinction, not a character-encoding, C# implementation or real-data mismatch claim. No source asset/dialogue text is used.

A separate seven-case40B5C0→40AA90→generic-copy join checks first-NUL offsets0/1/2/3/7/15, physical bytes after the NUL, high-bit bytes, full32-byte output records and source guards. Six copy calls occur; two samples requiring growth are explicitly uncovered. Those samples are not allocator tests or passes. No codepoint conversion or locale behavior is inferred.

The branch projection starts at the independently audited seed roots42590A/4259CA/425A4E and stops at425C50 before the compiler epilogue. Upstream switch/prologue/frame calculation, literal-tag2 packet handling, numeric/FP/formatter/unsupported/error routes, destructor/lifetime, native CPU-feature initialization and full ABI remain separate. Input frames, valid record/buffer extents, feature word0, clear direction flag and call-frame/register/RET bridges are supplied. Outputs stay inline, so allocation/free/erase/growth/error callbacks are refused. The usage-limited independent erase/growth correction and float review are not retried or replaced.

[180 supported reader joins](string-reader-ctor-copy-join-codex-820ebdfd5221462dba47bf77d2f1c19b/result.json), [seven short character joins](char-constructor-assign-copy-join-codex-d776330564ea459eb3e9f3840c2476f3/result.json), [seeded primary collection](StringResolverSeededCollection-Codex-2026-10-13.md), [prior30 pointer cases](string-storage-branches-r2-codex-1594d5d6bcab44d08133e594caf83877/result.json). Independent [source/oracle review](../ToolingIsolation/Reviews/codex-string-reader-constructors-independent-202ddaea0ab04483923e89f68c3bb546/result.json) supports the bounded tag distinction and fixture counts without a counterexample. The reviewer did not execute the models; these remain root-run projections, not native/Unity acceptance.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_reader_constructor_copy_join.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_char_constructor_assignment_copy_join.py'
```

Fresh immutable artifacts with pinned sources/exports/dispatch tables. No original/native/API/Unity or unverified callback execution, actual text/assets, protected content, fault or restricted-operation retry. This strengthens C-013/C-019 normal operand semantics while their complete lifetime/failure/unsupported contracts remain partial.
