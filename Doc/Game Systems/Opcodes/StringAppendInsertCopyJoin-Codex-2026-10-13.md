# Normal string append/insertion with verified generic copying

C-019's normal byte/alias dependency is strengthened:1,306 unique prepared memory states execute the actual40A850 append or424220 insertion graph and the actual generic556EF0/557260 copy graph. There are298 distinct-source append,72 self-append,736 distinct-source insertion and200 self-insertion states. The helpers invoke910 projected copy calls across those states. No successful opaque memcpy/memmove adapter replaces the generic copy instructions.

The independent byte snapshot oracle checks the complete destination object and physical buffer, size/capacity, terminating NUL, untouched tail/guard bytes and distinct source preservation. Inline and heap-backed states, empty/clamped slices, start/position boundaries and self-aliasing are varied. Deduplication compares prepared memory rather than parameter labels. Each state has sufficient preexisting capacity; an allocator/free/erase/error callee is explicitly refused if reached.

The source fixture writes an embedded NUL inside nonempty source data while retaining the declared object size.382 executed slices contain that byte; their outputs match declared-length byte slicing and concatenation, including bytes after the embedded NUL. This closes a normal object-copy ambiguity: these tested helpers do not substitute a C-string scan, character count or Unicode conversion for their declared byte lengths. It does not establish later display/formatting semantics or the pointer-based character constructor's separate scan contract.

Generic copy uses the supplied CRT feature word0 and starts with a clear direction flag. A separate supplied callee frame and register bridge are used; complete interprocedure ABI/native CPU-feature initialization are not proved. Helpers preserve tested objects/bytes within the recorded prepared state; this does not establish allocation/free pairing, source temporary destruction or complete0x193/0x192 semantics.

[1,306-state R2 result](string-append-insert-copy-join-r2-codex-90fff5e40d8542eea5adc11ee773a69d/result.json), [normal helper primary contracts](StringObjectHelperContracts-Codex-2026-10-13.md), [generic copy and128 explicitly uncovered optimized states](StringBidirectionalCopyContracts-Codex-2026-10-13.md). The first retained join lacked embedded-NUL fixtures; R2 strengthens that question without overwriting its artifact. Independent source/oracle review has been requested; these are root-run projections, not independently rerun tests or native acceptance.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_append_insert_copy_join_r2.py'
```

Sources/exports/dispatch tables are pinned and a fresh immutable artifact is allocated. No native/API/Unity calls, assets or game text inspected, protected-content access or restricted operation retry. The exhausted independent erase/growth correction review is untouched and remains unfinished. Next normal composition is concat selection/hidden-output move/shared writer within already verified sufficient-capacity routes; other native lifetime/failure/tag dependencies stay explicit.
