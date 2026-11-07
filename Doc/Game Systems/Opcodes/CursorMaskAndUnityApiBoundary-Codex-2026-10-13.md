# Ordinary cursor masks and Unity API boundary

The selected resource ordinal17475 is conditionally representable as a fixed color image with binary alpha under Microsoft's documented legacy cursor raster operation:287 fixed-color pixels,737 transparent pixels and0 background-dependent pixels. All nine pinned base archive CUR resources satisfy this condition. This is a format/API inference, **not observed native or Unity pixel parity**.

The selected4bpp image has40 header bytes,64 palette bytes,512 XOR bytes and128 AND bytes, totaling744 image bytes. Its declared image size640 equals the two plane sizes. Dimensions remain32×32 and the authored hotspot remains16/14. Every masked pixel uses palette index0; direct numeric inspection confirms that entry's RGB channels are zero. No palette or image bytes are exported or viewed. Eight other cursors have canonical black/white palettes and zero monochrome inversion pixels. Thus an inversion requirement is not demonstrated for these nine resources. Other effective VFS resources may differ.

The numeric parser passes28 prepared format cases. Tests cover1/4bpp bit and nibble order, nonzero padding exclusion, bottom-up row addressing, malformed extents, unsupported profiles and dimension mismatches. An additional conditional classifier passes288 cases, including those28 reused parser cases,4 palette-sensitive fixtures and256 channel-color cases. The latter contain65,536 synthetic color/background combinations. Counts describe synthetic checks, not native executions. Only the strict positive-height BITMAPINFOHEADER40/BI_RGB1/4bpp subset is supported; parser rejection does not establish native rejection.

Under the documented nonalpha SRCAND/SRCINVERT model, AND0 produces the fixed XOR color; AND1 with black XOR preserves the background; AND1 with nonzero XOR depends on the background. Only the first two classes admit direct binary-alpha representation. The classifier checks all used palette entries without exporting their values. This identifies a candidate conversion contract while retaining OS palette/device/display validation as a separate dependency. Kamidori's verified loader uses LoadCursorFromFileA and SetCursor; this note does **not** claim it calls DrawIconEx.

Unity6000.5 documents top-left hotspot coordinates, right/down axes and a hotspot within texture bounds. For a texture created in code it requires RGBA32, alphaIsTransparency and no mip chain; imported textures require the documented read/write or cursor import settings. The selected16/14 hotspot fits32×32. Those documented preconditions do not prove row-upload orientation, texture disposal timing, OS cursor sharing, software/hardware mode parity, scaling, DPI or immediate publication in the actual canonical player. No Unity or cursor API is called by this workstream. Claude owns runtime conversion and player verification.

## Provenance and reproduction

Public primary documentation accessed2026-10-13; no redistribution license is asserted and no page/sample code is copied into shipping source:

- Microsoft [Resource File Formats](https://learn.microsoft.com/en-us/windows/win32/menurc/resource-file-formats): image structure, color XOR bytes followed by monochrome AND bytes; compiled cursor hotspot header differs from whole CUR framing.
- Microsoft [BITMAPINFOHEADER](https://learn.microsoft.com/en-us/windows/win32/api/wingdi/ns-wingdi-bitmapinfoheader) and [BITMAPINFO](https://learn.microsoft.com/en-us/windows/win32/api/wingdi/ns-wingdi-bitmapinfo): BI_RGB palette sizes, signed-height orientation and DWORD row stride.
- Microsoft [Using Cursors](https://learn.microsoft.com/en-us/windows/win32/menurc/using-cursors): monochrome mask truth table. No example is executed or adapted for global cursor control.
- Microsoft [DrawIconEx](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-drawiconex), updated2023-03-11: nonalpha mask/image raster operations;32-bit alpha path differs. This is an external API contract, not a recovered native call.
- Unity [Cursor.SetCursor6000.5](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Cursor.SetCursor.html), page build2026-09-15; workspace project6000.5.8f1: texture/hotspot prerequisites. Documentation does not establish implementation behavior.

Existing Readable SYS4INI/FIELD framing and manifest correlations remain pinned in [Cursor086ResourceIdentity](Cursor086ResourceIdentity-Codex-2026-10-13.md). [CursorResourceFormatProvenance](CursorResourceFormatProvenance-Codex-2026-10-13.md) includes independently checked whole-CUR framing and OpenMaid's secondary status; these findings do not promote another engine's interpretation to Kamidori native fact.

[28-case numeric mask audit](cursor-mask-counts-r2-codex-e36fb39617984925bfdc306d7ec7b1ed/result.json), [288-case conditional classifier](cursor-binary-alpha-r2-codex-549255c873ad4b0c8c2a9e7f75ce631d/result.json). Both allocate a fresh UUID artifact on reproduction:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_mask_counts_r2.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_binary_alpha_eligibility_r2.py'
```

No original/Unity/native/API execution, protected-content access, asset display, texture export, timing measurement or runtime acceptance. Cache buffer lifetime, acquisition edge, optimized host/interface/error outcomes, effective override identity, cursor epochs and actual rendered parity remain open. Previously restricted operations and usage-limited independent reviews are untouched.

Independent read-only source review verified extent/stride/ordering logic but did not recompute asset histograms. Its two identified fixture/declared-size gaps were strengthened in fresh R2 readers; initial artifacts are retained. Declared-size acceptance of zero or the observed plane sum is this audit profile, not a recovered native rejection policy.
