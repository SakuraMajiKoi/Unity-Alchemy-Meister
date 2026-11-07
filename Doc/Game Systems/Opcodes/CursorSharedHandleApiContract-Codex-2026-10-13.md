# Cursor shared-handle API contract

This strengthens C-016 using official public API documentation, rather than another native failure or graphics investigation.

The verified native loader calls LoadCursorFromFileA through IAT57431C. Microsoft documents that this function returns a new cursor handle on success and NULL on failure. Its API does not participate in DPI virtualization. This supports a documented host contract; actual game/OS timing, scaling and failure behavior have not been executed or measured.

Microsoft's DestroyCursor documentation explicitly lists LoadCursorFromFile among the functions that obtain a shared cursor. It says shared cursors must not be destroyed with DestroyCursor. This is consistent with the verified cache-pop body having no cursor-destruction call and the pinned PE having no DestroyCursor orDestroyIcon import. It supplies positive API ownership evidence, stronger than an inference from absent imports.

For the port, do not add DestroyCursor merely because a cache record is evicted. The verified cache action removes the oldest record and attempts to delete its temporary filename. File wrapper CloseHandle retires a file handle. Those are distinct from destroying the shared cursor. Unity resources still need a separately documented representation and lifetime policy that preserves the active/configured handle aliases and visible native behavior.

This does not prove the native process's exact OS cache identity, lifetime after every file/module/device transition, final cleanup, historical Windows behavior, or null-error helper outcome. It does not authorize calling a global cursor API. Existing native cache, source/slot and timing unknowns remain explicit; this finding narrows the destruction question.

Sources accessed 2026-10-13, public documentation only:

- [LoadCursorFromFileA](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-loadcursorfromfilea), Microsoft Learn, updated2024-11-20: success/NULL return and DPI contract.
- [DestroyCursor](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-destroycursor), Microsoft Learn, updated2024-02-22: shared-cursor ownership and prohibition on destruction. Public API documentation; no executable/source redistribution. These are paraphrases, not full-page copies.

Native evidence remains pinned separately: loadercall auditcursor-loader-calls-codex-794d9faca34a42fbace66ff9afbe2c5a/result.json; cache removal contracts; PE import metadata87f2fa3dfaa04d87bb57e271c4c84bb3. Documented API ownership is separate from native instruction identity, synthetic proof and Unity/native acceptance.
