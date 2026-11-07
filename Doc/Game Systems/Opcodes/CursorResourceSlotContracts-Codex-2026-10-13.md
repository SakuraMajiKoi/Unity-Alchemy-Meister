# C-016 resource slot consumption, seek and release

The reviewed collection establishes that **0x0044E650 and 0x0044ED50 consume the saved acquire result as a numeric slot index, not an entry pointer**. Both form a 40-byte slot stride relative to resource owner M=VM+0xA0700. Earlier caller notes and response 3031e227e10649d09deaa473d5fcb1bc used unsupported pointer wording; the new exchange correction withdraws that response. Caller order and the embedded cursor owner correction remain valid within their original scope.

The [exact collection identity](reviewed-fixed-export-identity-codex-45d93c277b7a4ca0aa5d60ed6e39357a/result.json) verifies 53 rows for the open helper and 59 for release, no locally unresolved edges, and all primary bytes. For slot s, B=M+40*s:

| Field | Directly observed use |
|---|---|
| B+0x424 | File handle, tested against 0xFFFFFFFF |
| B+0x428 | Seek offset word; reset to zero on returning release |
| B+0x42C | Set to one before seek; nonzero selects extra release helper |
| B+0x434 | Address passed to EnterCriticalSection |

## Open helper

The shown valid path checks s against 0xFFFFFFFF and checks the slot handle against the same sentinel. It then calls KERNEL32.EnterCriticalSection(B+0x434), reads the slot offset/handle, sets B+0x42C=1, and calls KERNEL32.SetFilePointer(handle, offsetWord, null, 0). It reloads B+0x424 and returns that handle. The seek return is not checked. The helper does not allocate or create a new stream object on this path. There is no shown LeaveCriticalSection call in this helper; the lock span and matching release still need the missing native helper and actual read path.

## Release helper

After the same sentinel checks, if B+0x42C is nonzero it invokes **0x0044E710 on M with slot s**. That helper is not collected here; it must remain opaque. On normal return, release calls KERNEL32.CloseHandle(B+0x424), sets B+0x424=0xFFFFFFFF and B+0x428=0, then returns one. It does not check CloseHandle's return. No direct write to B+0x42C appears in this returning release path; its changes depend on the opaque helper. This is file-handle cleanup, not proof of cursor-handle destruction or complete cursor resource lifetime.

## Prepared verification and limitations

[R2 result](cursor-resource-slots-r2-codex-de444a4594c546cd889e68d1e489d46f/result.json): **324 open and 324 release cases** check call arguments/order, field stores, ignored opaque return patterns and both supplied behaviors of the unknown helper (clear/preserve lock word). Slots 0/1/7, synthetic handle words, offsets, lock states and return words are prepared, valid disjoint memory. Some open fixtures differ only in the unused release adapter; these are execution counts, not distinct native workloads. No host APIs, OS handles, locks, file seeks/closes, original game or Unity were executed. The cookie callback is supplied as returning and preserving EAX; cookie failure behavior and RET cleanup remain outside the model.

The [original model failure](cursor-resource-slots-codex-47703eba9012476690d52f103675a0ba/failure.txt) is retained: the shared CPU lacked SUB needed for stack-local allocation. A fresh R2 adds a bounded normal-path interpreter, leaving the original and shared sources unchanged. Diagnostic/error paths are not tested, strings are not followed and no exception behavior is inferred.

The acquire helper 0x0044EAB0 still has a bounded unresolved jump at **0x00630000**. Its direct route cannot be treated as complete, including acquisition/defaults/return semantics. No attempt was made to follow that edge. The two consumers prove how the saved value is used, but do not establish all producer routes, slot capacity, allocation/reuse, high-byte resource domains or error recovery. Next native dependencies are the cursor loader 0x0048D530 (X-005 review pending), resource helper 0x0044E710 and the bounded acquisition edge. No arbitrary pointer/index conversion should be guessed in the port.

Public API provenance, reviewed 2026-10-13: [SetFilePointer](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfilepointer), updated 2022-07-27, identifies null high-word pointer as a signed 32-bit distance and method zero as FILE_BEGIN; [EnterCriticalSection](https://learn.microsoft.com/en-us/windows/win32/api/synchapi/nf-synchapi-entercriticalsection) documents critical-section entry; [CloseHandle](https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-closehandle) documents OS handle release. Their documented failures do not prove how native later reads or recovers. The primary PE import identities and native argument sequences establish the associations, not historical helper labels.

Authored CUR metadata and effective FIELD identities remain separately pinned in [resource identity](Cursor086ResourceIdentity-Codex-2026-10-13.md); they do not prove this owner lifecycle. The scoped OpenMaid address search produced no relevant native contract. No protected text/assets were viewed, restricted operations revisited or runtime ownership changed.

Reproduce: `C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/project_cursor_resource_slots_r2.py"`.
