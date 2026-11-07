# C-016 actual cursor loader and cache contract — corrected helper addresses

Independent source/control review and root pin/diff checks fulfilled the loader profile's gate. Fresh owned collection **6c8ecedc1fdb4241b87c50cb0eccbad6** completed PASS. [Exact verifier](cursor-loader-exact-export-codex-2d288c2fdbba4655b2db57f8a0fb6d4e/result.json) checks the two reviewed window budgets, exact source/profile/input identities, process completion/no remaining descendants, unchanged existing research metadata, no seeds/decompiler, repeated export equality and **168 primary instruction sites**: loader 133 and worker 35, both with no unresolved edges. These are bounded numeric graph results, not complete helper or host behavior.

An independent gpt-6-luna reviewer also checked the loader's numeric contract and public import associations. It confirmed the cache/API observations below and rejected stronger claims of a front-pop, an evicted item's filename, a universal ten-entry capacity or cursor destruction. That review followed no helper calls or pointed strings and ran no native APIs. The prior exhausted reader-tag7 task was not repeated or reassigned.

## Cache hit

On cursor owner R=VM+0xA4748, the loader uses Q=R+0x410:

| Field | Observed role |
|---|---|
| Q+4 | Record array pointer |
| Q+8, Q+0xC | Signed range start/end |
| Q+0x18 | Scan iterator, reset to start on entry |
| Record stride | 264 bytes, copied as 66 DWORDs |
| Record+0 | Resource ID key |
| Record+4 | Returned cursor handle |
| Record+8 | Filename storage used on the shown miss path |

The scan covers the prepared range in order, copies each record and advances the iterator **before** comparing its key. The first match returns the copied handle. Zero is returned unchanged too; this is not a fresh-load fallback. A hit performs no imported host calls. The scan does not directly change configured R+0x408 or active R+0x40C; the outer worker separately publishes the loader return to active state and applies it when nonzero.

[Cache prefix R2](cursor-loader-cache-r2-codex-3b5deee6ca4a4aae906e5455b48759f2/result.json): **120 prepared cases, 80 hits/40 miss boundaries**, check empty/nonempty ranges, shifted starts, first/last/duplicate keys, stored handles including zero, exact iterator advancement and record copies. Misses stop before any temp/API/helper behavior. Forward copy direction, valid prepared memory and opaque synthetic record words are supplied; no actual path/pixel payload is read. The [first fixture failure](cursor-loader-cache-codex-ed4c154d36da4ad3b72f46a5987999ab/failure.txt) used an incorrect prepared frame base; R2 aligns it with the native argument frame, preserving the original source/failure.

## Miss and host creation boundary

[Primary call identities](cursor-loader-calls-codex-794d9faca34a42fbace66ff9afbe2c5a/result.json) independently verify fourteen E8/FF15 targets, including these five public imports:

| Call | Observed native contract |
|---|---|
| GetTempPathA | Buffer count256; zero return selects loader return zero |
| GetTempFileNameA | Returned directory, opaque prefix pointer, unique value0, output filename; zero return selects loader return zero |
| ReadFile | Supplied resource file handle (loader argument2), buffer from opaque helper0x0055768D(argument3), byte count argument3, local bytes-read destination, null overlapped pointer |
| LoadCursorFromFileA | The generated filename; returned handle stored at record+4, including zero |
| DeleteFileA | A filename in a local record supplied through opaque helper0x0048D1E0; return not checked |

After the checked temp-name stages, the shown normal path invokes helpers0x0044D8C0, 0x0044D930, 0x0044DA80, 0x0044D8D0 and0x0044DAE0 around resource-buffer/file handling. Their implementations remain unknown. **ReadFile's return and bytes-read word are not tested in this loader; subsequent wrapper and LoadCursorFromFileA returns have no explicit success branch here.** Do not infer complete reads, successful temp writes, allocation policy, buffer retirement or failure recovery. The buffer provider's allocation semantics remain opaque.

After loading, if signed start<end and signed(end−start)>=10, the loader invokes0x0048D1E0 once, then DeleteFileA once. It then invokes0x0048D260 with a copied new record and finally the local wrapper cleanup, returning the record handle. This also appends a zero handle in the shown returning path. Thus a subsequent matching cache hit can return the same zero without retrying host loading. The enclosing 0x0048D710 worker then follows its already documented null-result error boundary; an error is not a benign cursor default.

The two cache helpers are opaque: no front-pop, exact deleted-record identity, universal maximum capacity, old cursor-handle destruction, configured-cursor mutation or complete retirement can be claimed from this window. **No direct DestroyCursor call appears in this loader.** Missing helpers may own that behavior. The threshold checks are native branch evidence, not a proven initialized-cache invariant.

## Public API provenance and outstanding contracts

Reviewed 2026-10-13: [GetTempPathA](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettemppatha), updated2024-11-20; [GetTempFileNameA](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettempfilenamea), updated2025-09-26; [ReadFile](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile); [LoadCursorFromFileA](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-loadcursorfromfilea), updated2024-11-20. The cursor API creates a handle from CUR/ANI file data, returns null on failure and does not participate in DPI virtualization. These public contracts identify the host boundary; native dimensions/scaling/hotspot and environment/file/error behavior still need permitted compatibility evidence. The initial GetTempPath URL used the wrong header path and was inaccessible; the correct fileapi documentation supplies the context. No API was invoked or host temp file created by this investigation.

The selected authored resource17475 is independently identified as CUR32×32/hotspot16,14/4bpp, but actual native file bytes read by the loader depend on acquisition and the session VFS. Reuse [resource identity](Cursor086ResourceIdentity-Codex-2026-10-13.md) and [resource slot/lock span](CursorResourceLockSpan-Codex-2026-10-13.md) within their separate pins/scopes. The acquisition helper's bounded unresolved edge remains unknown. No pixels, palettes, masks, protected strings/voices, original game or Unity runtime were executed/viewed.

Next native dependencies are cache helpers0x0048D1E0/0x0048D260, the five file-wrapper helpers and acquisition/initialization/destruction owners. A fresh bounded profile and independent source/control review are required for any new Ghidra collection; ordinary source/API/synthetic work continues meanwhile. Ownership/error/lifetime/timing/native host and Unity integration remain partial. Restricted operations and divide-by-zero work remain parked; this permitted cursor research never overrides those boundaries.

Reproduce the exact verifier against the completed attempt and `project_cursor_loader_cache_r2.py` with `C:\Python314\python.exe -I -S -B`; cache fixtures always allocate fresh evidence. The trusted launcher requires the unchanged reviewed pins and a fresh attempt for any later collection, not reuse of this project/export.

Address-list correction: the first note and response5968e61d61144f5097341189aa037862 used five incorrectly converted decimal-to-hex file-helper targets. This fresh R2 uses the primary E8 audit targets directly. The failed follow-up profile/collection and verifier remain preserved; its first two cache windows are separate valid evidence, while the five unrelated windows are quarantined from semantic use. No loader/cache/API conclusions change, and no old evidence is overwritten.
