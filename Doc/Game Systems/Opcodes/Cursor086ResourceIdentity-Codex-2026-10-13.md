# C-016 resource identity refinement

This supplements [the verified caller](Cursor086CallerContract-Codex-2026-10-13.md); that prior document/response remains immutable. The former resource-kind and physical call-site uncertainties now have separate evidence. Worker semantics remain unresolved.

Catalog `Ported Game/Original Game/SYS4INI.BIN`, SHA-256 `0f061f10505631b10da734b090f6f424247fd95c96c4121ad823c837b7cbc652`, contains ordinal **17475** naming a **CUR** entry. The selected decompressed 80-byte record's name/archive/file number/offset/length exactly match the selected Readable row whose catalog source hash also matches. No catalog settings or unrelated names were exposed. Source decompression/record parsing was reviewed against current managed source, with separate known-output/malformed fixtures; source agreement alone does not prove the complete native resolver.

The selected cursor directory contains **one image**, **32×32**, hotspot **(16,14)**, image offset **22**, image length **744**. Only file framing/header metadata and hashes were recorded. No pixels were decoded, exported, viewed or installed as a host cursor. The public directory interpretation is supported by [version-pinned LLVM source](https://raw.githubusercontent.com/llvm/llvm-project/llvmorg-21.1.0/llvm/tools/llvm-rc/ResourceFileWriter.cpp); its local [provenance note](CursorResourceFormatProvenance-Codex-2026-10-13.md) distinguishes full CUR files from compiled cursor-resource buffers. Neither that source nor the header proves Kamidori's API adaptation, scaling, transparency or ownership.

Both fresh physical FIELD reads match their corresponding Readable manifest identities and contain:

- `0xCD44`: opcode `0x086`, operand tag **0**, value **17475**; instruction size is **12 bytes** for one tag/value pair.
- `0xCD74`: opcode `0x087`, no catalog operands.

The ordinary and patch variants differ elsewhere. Under the declared English translation profile with no enabled mod/remaster roots, the patch FIELD candidate has higher precedence. This audit checks translation-layer candidates for the cursor, but does not establish Claude's live enabled VFS profile. Changes in enabled mods/remaster can change selected bytes without changing the catalog ordinal. Use the existing single VFS; do not hard-code the cursor filename or archive location into runtime.

[Result](cursor086-resource-codex-961d2bccaf304511a862823989e770cc/result.json): **18 synthetic checks PASS**, selected catalog/Readable correlation, fresh identities for both FIELD variants and bounded cursor directory. Reproduce with `C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/audit_cursor086_resource_identity.py"`; every run creates a new owned artifact. Original input is read-only; no original game/API/GPU/Unity process runs.

Remaining C-016 work: independent source/control review X-004, then approved collection of `0x0048D710`/resource owners and primary row identity; complete loader/host/cache/handle replacement/failure contracts; independent state/lifetime oracle and managed/GameSession/Unity evidence. Header dimensions/hotspot are authored metadata, not proof of native on-screen size or active hotspot after worker transforms. Complete opcode remains partial.
