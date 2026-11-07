# Selected 17475 cursor's opaque palette and plane extents

The selected base-archive cursor's 4bpp image has a 64-byte palette, 512-byte color range and 128-byte one-bit mask range. Its directory color-count byte is zero, but its DIB still has 16 palette entries. The declared DIB image size 640 equals the two plane ranges together. These are structural facts about the pinned resource, not decoded pixels or observed host cursor behavior.

The 766-byte selected resource retains SHA-256 `b80051790973837e3acd6be64221e4755091b079824a50bcdafd3cbe75ac15e3`, matching both prior identity and nine-header evidence. Current SYS4INI bytes match the prior catalog hash. The audit reuses that verified mapping and reads only the one archive range; no catalog re-extraction or other asset scan occurs. The preferred read-only research input root supplies the base archive. This does not establish enabled Mods/Remaster or a live effective VFS profile.

| Range, from start of whole CUR file | Bytes | Structural role |
|---|---:|---|
| 0..21 | 22 | Existing one-image CUR directory framing |
| 22..61 | 40 | BITMAPINFOHEADER40 |
| 62..125 | 64 | 16 four-byte table entries, from DIB `biClrUsed=0` and 4bpp |
| 126..637 | 512 | 32 color rows with stride16 |
| 638..765 | 128 | 32 one-bit mask rows with stride4 |

The visible directory dimensions remain32×32 and hotspot16,14; DIB height64 describes both ranges. Separate DWORD row strides are required because the planes have different bit depths. Applying the color stride to all64 rows would yield the wrong extent. The two ranges sum to `biSizeImage=640`; header and palette add104 bytes, matching directory image length744. No palette entry, nibble, mask bit, image or text is interpreted, displayed or exported. Only opaque range hashes are retained for reproducibility.

`audit_selected_cursor17475_plane_extents.py`, SHA-256 `9aa44d49eb32caea4322bfc78234bd7127099df4e6c0df8726830ac38428d901`, passes **27 synthetic checks** and the selected resource extent checks. Result `cursor17475-plane-extents-codex-21b78aea78824cb3b8fac60f9ce4425a/result.json`. Tests cover seven widths/two heights with independently listed strides, explicit/default table sizes, three declared-size forms, truncation and unsupported schema/dimension cases. The `other_declared_size` classification branch remains untested; the selected resource uses the tested combined-plane form. Test refusal of unsupported shapes is not a native rejection rule.

Independent source-only review passes the layout math, limits, effects and opaque handling, with that coverage gap. The reviewer executed nothing and inspected no asset/result/native data. [Public provenance](Cursor17475PlaneLayoutSources-Codex-2026-10-15.md) records Microsoft's [RGB DIB table/stride rules](https://learn.microsoft.com/en-us/windows/win32/api/wingdi/ns-wingdi-bitmapinfoheader), [four-byte entries](https://learn.microsoft.com/en-us/windows/win32/api/wingdi/ns-wingdi-rgbquad) and the [legacy color/mask layout](https://devblogs.microsoft.com/oldnewthing/20101019-00/?p=12503%2F). Two direct article retrieval errors were preserved without retry; successful primary search text and the existing pinned whole-CUR framing source supply their stated narrow concepts.

Still unknown: native loader's file-to-compiled-resource adaptation, real handle/cache production, image selection/scaling/hotspot transforms, transparency/composition, lifetime/retirement and canonical Unity presentation. Directory/file/DIB metadata must not be mistaken for those behaviors. Keep resolution through the game's VFS; the audit's archive path/offset is provenance, not a runtime lookup instruction. Historical restricted/parked operations were not repeated. No game/API/host/image execution, runtime or Claude file change, build, current user test or accepted-opcode promotion.
