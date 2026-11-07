# Normal cursor initialization: buffer, cache header and configured handle

The source-rooted initializer `48D370` has a locally complete 48-site graph. The companion resource initializer `44DBE0` yields61 sites and retains budget successor `44DCDC`. [Strict identity](cursor-resource-initializers-exact-export-codex-42138f90cb104b81b418804dd4f23e3c/result.json) verifies all109 sites against the immutable original, source/profile/process/repeat and unchanged metadata; [source gate](../ToolingIsolation/Reviews/codex-cursor-resource-initializers-independent-afc90119fff34f18a2d03ddabdcda2b4/result.json) and [21 mocked controls](../ToolingIsolation/Attempts/e3dbe5a3e2b444efac34b057537a04a1/result.json) precede collection.

The ordinary cursor body first calls the separately verified base `4034C0`. At receiver R it then makes these writes, with successful normal helper returns supplied where stated:

| R-relative DWORD | Written value |
|---|---|
|0|582B08|
|4|5C7BC0 from the shared base|
|408,40C|LoadCursorA return, without normalization or a local nonnull check|
|410|582B00|
|414|55768D buffer return|
|418,41C,428,42C|0|
|420,424|256|

The request to `55768D` is exactly `10800` hex, or67,584 bytes. This equals264-byte records ×256. For the previously verified cache header C=R+410, +418/+41C are its start/end words, +420 capacity, +424 growth and +428 iterator. Consequently the initial normal header has zero start/end/iterator, capacity256 and growth256. The earlier supplied growth1/4/8 prefix tests remain valid generic fixtures; they never established constructor values. Allocation extent/success and spare-storage safety still require the provider's return contract and actual lifetime.

The import call at `48D3F4`, IAT `57432C`, receives stack words `[0,7F00]`. [Primary import metadata](cursor-resource-initializer-imports-codex-3f256d00d7d1459f9ecc945d04cd1e97/result.json) identifies USER32.LoadCursorA. Its return is copied into both configured408 and active40C; no SetCursor call occurs in this initializer body. Storing an active-field value therefore does not establish display publication.

Microsoft documents a null instance as selecting a predefined system cursor, identifies32512 (`7F00`) as IDC_ARROW, and notes that users can replace standard cursor images through mouse settings. Thus the requested identity is the system normal-select cursor, rather than a fixed image/hotspot derived here. [LoadCursorA](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-loadcursora), [About Cursors](https://learn.microsoft.com/en-us/windows/win32/menurc/about-cursors). A LoadCursor handle is shared and must not be passed to DestroyCursor. [DestroyCursor](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-destroycursor). These public API contracts do not prove the actual game session's API outcomes, settings, pixels or timing.

[72 guarded joins](cursor-normal-initializer-base-join-codex-f57df232d99e4f4992805045e14907c2/result.json) execute actual body `48D395..48D414` and the shared base: two receivers ×two patterns ×three register profiles ×two supplied positive buffer returns ×three supplied cursor returns, including null. The entire supplied450-hex-byte extent is checked; unrelated bytes remain unchanged. [Independent source/oracle review](../ToolingIsolation/Reviews/codex-cursor-initializer-normal-independent-e179e3fd5b5f42929a096cb267b71902/result.json) confirms the numeric contract. Buffer cdecl outcome/preservation and LoadCursorA stdcall outcome/preservation remain bridges. The actual caller ADD ESP,4 is executed; CALL/RET return-address slots are abstracted net-zero. Compiler/FS/cookie/prologue/epilogue and error/exception execution are excluded.

Resource initialization remains partial: the61-site window contains the import InitializeCriticalSection at IAT574144 and other opaque calls, then reaches the retained budget boundary. This does not establish full resource initialization, critical-section lifetime or release ordering.

[Three explicit first-cell reads](initializer-first-cell-roots-codex-29f0d6ff5f844ebf9ad17d5f808fa4e6/result.json) establish numeric targets from the installed pointers:582B08→48D770,582B00→48D330,57CEBC→44EA80. Only one cell of each is read. Table extent, callable purpose, destructor behavior and reachability remain unknown until separately reviewed collection; targets were not followed in this audit.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_cursor_initializer_normal_join.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_initializer_vtable_roots.py'
```

C-016 now has normal initial header/configured-handle writes as well as the caller, loader and cache contracts. Complete provider return/lifetime, canonical startup/instance/device epochs, destruction and actual Unity publication still remain. No original/native/host/API/Unity execution, protected exposure, restricted-operation retry, runtime change or accepted ledger promotion occurred. Public sources accessed2026-10-14; notes are paraphrases of the cited specific API clauses.
