# C-016 resource position and lock exit

Retained numeric evidence for **0x0044E710** closes the normal-path helper dependency from [resource slot contracts](CursorResourceSlotContracts-Codex-2026-10-13.md). It does not close acquisition, cursor decoding or OS cursor lifetime.

With resource owner M and numeric slot s, B=M+40*s, the shown valid path calls **SetFilePointer(B+0x424, 0, null, 1)**, stores its returned DWORD to B+0x428, clears B+0x42C, calls **LeaveCriticalSection(B+0x434)**, and returns one. It does not test the position-query result. The stored offset is the returned word, including an opaque 0xFFFFFFFF result in the prepared adapter; actual API error/last-error behavior is unknown.

Public [SetFilePointer documentation](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfilepointer), reviewed 2026-10-13, updated 2022-07-27, identifies method one and distance zero as a current-position query. [LeaveCriticalSection documentation](https://learn.microsoft.com/en-us/windows/win32/api/synchapi/nf-synchapi-leavecriticalsection), reviewed 2026-10-13, provides API context. These APIs were not called; primary PE import identity and argument metadata establish the native associations. Native synchronization initialization, contention, recursion, thread ownership and failure/nonreturn are not proved by public API documentation.

Combined with 0x0044E650/0x0044ED50, the normal resource sequence is:

1. Enter this slot's critical section, mark lock state one, seek to its stored offset, return the file handle.
2. Execute the caller's cursor worker while that span remains active, provided calls return normally.
3. If the lock-state word is nonzero, record the handle's current position, clear the word and leave the critical section.
4. Close the file handle, replace it with the invalid sentinel and reset the offset to zero.

The read operations between entry and exit remain in the cursor loader, currently gated on X-005's independent source/control review. The sequence does not prove that every native caller has identical lock-span ownership, that any unexpected return/error releases it, or that OS cursor handles share the file-handle lifetime.

[Prepared proof](cursor-resource-lock-span-codex-179f0b7a711c443db5c6d509a54eca66/result.json): **36 retained normal-path rows**, primary memory addressing and direct/indirect call plus sentinel-branch identities, **48 helper cases and 48 open→release owner-state handoffs**. Slots 0/1/7, synthetic handle words, prior offsets and supplied position results are checked against separate effects/order assertions. The stored offset and zero lock-state word are asserted before the supplied LeaveCriticalSection callback; close follows the helper and wipes offset afterward. Native APIs, OS handles/locks, original game and Unity were not executed. Cookie callback, valid disjoint prepared memory and normal returning adapters are explicit assumptions; the interpreter stops at RET without proving ABI cleanup.

Source: read-only `Tools/Artifacts/CombatC3Animated/NativeSound374Resources/function-0044e710.txt`, SHA-256 `c6839f26b3965fb6fc474aa9bb2b2010de949334c51717fb0d92c08b8564fcbd`. Only the numeric DISASSEMBLY normal prefix was used; diagnostic tail/decompilation/pointed data, text, payloads and voices were excluded. Historical sound-folder naming does not establish sound-specific semantics. The input executable and earlier 53/59-row collection remain pinned; all prior records/failures are retained.

Remaining questions: acquire helper's unresolved bounded edge, slot allocation/reuse/capacity and initialization, loader's actual reads/decode/creation/cache behavior, cursor handle ownership/destruction, native error/unwind and actual VFS/hardware/Unity integration. The previous note's opaque-helper boundary is strengthened here; no existing evidence is rewritten. The Readable CUR/FIELD identity and OpenMaid negative address search remain separately scoped and unchanged. Restricted operations and divide-by-zero research stay parked.

Reproduce: `C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/project_cursor_resource_lock_span.py"`.
