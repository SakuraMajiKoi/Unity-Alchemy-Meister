# Resource critical-section retirement ordering

The resource first-slot caller's helper `44E490` now has a 41-site primary-verified local graph, with no unresolved static edges. The [strict identity result](resource-cleanup-string-normalization-exact-export-codex-0bbbcd1daf40454984b84e4f9a24bce9/result.json) verifies the original instruction bytes and approved input/profile/source/process/repeat metadata. The [exact import audit](resource-cleanup-import-codex-8f62bb680fa847059f7460358c605797/result.json) identifies the pointer loaded from IAT `574074` as KERNEL32.DeleteCriticalSection. No API was called.

On ordinary continuation, the helper makes 256 successive DeleteCriticalSection requests at receiver offsets `434 + 28*i`, hexadecimal stride `28` (40 bytes), for indices zero through 255. It then calls `44DE10` with the receiver and finally the shared base `4034D0`. Under the same supplied receiver, those 256 addresses match the critical-section requests in the [initializer prefix](ResourceInitializationPrefixJoin-Codex-2026-10-14.md). This establishes local ordering and address correspondence, not a canonical instance or epoch lifetime.

Microsoft documents DeleteCriticalSection as releasing an initialized, unowned critical-section object's resources. The caller must ensure other threads do not access it; the API has no return value. Actual ownership and quiescence at this native route remain unknown. [DeleteCriticalSection](https://learn.microsoft.com/en-us/windows/win32/api/synchapi/nf-synchapi-deletecriticalsection), accessed 2026-10-14. Do not infer a success Boolean from incidental EAX values.

[36 guarded prefix fixtures](resource-cleanup-normal-prefix-codex-7f1fd8c0db614e3f982c788c25e08b27/result.json) verify 9,216 pointer requests, then the opaque helper and actual shared base. They vary two receivers, two patterns, three arbitrary volatile API profiles and three supplied helper return values. The base writes `574848` at receiver offset zero and preserves the incoming EAX; thus the tested prefix leaves EAX equal to the opaque helper's supplied value, without assigning a status meaning. The whole supplied `4000`-hex-byte receiver extent is compared under no-effect API/helper bridges. Native critical-section contents are not modeled as unchanged or zero.

The synthetic body begins at `44E4B6` and stops at `44E4F8`, before compiler restoration. Valid frame and storage, ordinary return, stack cleanup and callee preservation remain preconditions. FS/SEH, compiler prologue/epilogue, final RET, real synchronization effects and `44DE10`'s cleanup effects remain outside the proof. An earlier reviewer broad search exceeded its output scope; the failure is retained at a high level and no unrelated output is reproduced or used here. Subsequent independent review read only the owned model/result/import artifacts.

C-016's resource retirement ordering is stronger, but actual resource acquisition/release, helper cleanup, partial-construction rollback, allocation origin/extent, concurrency and instance/device/source epochs remain open. A newly reviewed fixed window at `44DE10` is the next dependency. No original/native/API/host/Unity execution, runtime changes or opcode acceptance occurred; the ledger remains 68/437.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_resource_cleanup_normal_prefix.py'
```
