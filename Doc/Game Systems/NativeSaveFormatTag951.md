# Save format tag — Claude 951

Author: Claude (`claude-opus-5-6`), 2026-12-22. Scope: the DWORD at +4 of the S4SD and S3RT headers. Static evidence only: no native execution, no Ghidra run, no save text decoded. Image `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.

## Answer

The tag is the **engine version**, not a save-format number. At startup the engine reads the `FileVersion` string `4.33F` from its own executable's version resource and stores characters 0, 2, 3 and 4 at VM+57E00. That gives the bytes `34 33 33 46` (`433F`), or `0x46333334` little-endian. It is constant for this engine build. No admitted loader checks it.

**Evidence limit:** the setter `0048EC40` and its helper `0048D8C0` have no admitted listing. They were decoded by hand from the bytes of the pinned image. Imports, strings, the version resource and the call site agree with that decoding.

## Writers

| Address | Effect | Status |
|---|---|---|
| `004143AA..004143D7` in constructor `00413E50` | Copies the literal `000 ` (`00576418`) | proved, admitted listing |
| `0048EC73` | Calls `0048D8C0` with a 256-byte stack buffer | proved, image bytes |
| `0048EC84..0048ECB1` | Stores buffer characters 0, 2, 3, 4 at 57E00..57E03, then zero at 57E04 | proved, image bytes |

`0048D8C0` calls `GetModuleFileNameA(NULL)`, `GetFileVersionInfoSizeA`, `GlobalAlloc`, `GetFileVersionInfoA` and `VerQueryValueA`. The query is `\StringFileInfo\041103a4\FileVersion` (`0057EA84`). The resource value is `4.33F`; `ProductVersion` is `4.33.6.0`.

- `0048EC40` has one direct caller, `0048F8F9` in startup `0048F110`. A zero result ends startup. It runs before the script loader call at `0048FD43`.
- The displacement 57E00 occurs 16 times in the image. All 16 sites are identified; only the constructor and `0048EC40` write. A bulk or computed write cannot be excluded by this search (inferred absent).
- `0048EC40` does not check whether the version query succeeded. On failure the characters would come from an uninitialized stack buffer.

## Readers

| Address | Use |
|---|---|
| `0040DF3C` → `00430500` (`004307BA..004307CD`) | Numbered-save header +4 |
| `0040C94B` → `004312B0` → `00430500` | Shared `SAVE.DAT` header +4 |
| `0040CA7B` → `0046E700` (`0046E737..0046E74F`) | `RT.DAT` header +4 |
| `00409E70..00409E91` | Refuses SYS4INI if one of its first three version characters is below the engine's. At that point the field still holds `000 ` |
| `0040E8E0..0040E910`, `0040EA7C` | Refuses a script whose version string sorts above the engine's |
| `00415A4A..00415A7F` | Version text `ARCGameEngine Ver %c.%c%c%c` |

The load functions receive the pointer but never use it: `004309C0`, `004310C0`, `00431880` and `0046F880` contain no read of that argument or of header +4, apart from `00431880` passing the pointer on. Their callers `0040FAA0`, `00428610` and `00428900` do not read +4 of the copied header either. **A different tag is ignored: no refusal, no conversion, no message.** The loaders refuse on magic, game identity and the separate type/subtype pair 3/20.

A third caller of `004310C0`, at `0042842B`, has no listing; its later use of the header copy is unknown.

## Not the source

- Scripts, SYS4INI and AAI indexes carry `433 ` with a space. Authored data cannot supply the `F`.
- The game identity is a different field (VM+A5074, header +8).
- The pair 3/20 is configuration and sits at +11C/+120.

Corpus: every S4SD and S3RT file of both sets carries `433F`, which matches the value derived from the executable. The derivation is the proof; the corpus only corroborates it.

## Smallest implementation

1. One immutable engine-identity owner holds `FileVersion = "4.33F"`, bound to the image hash above. The tag is characters 0, 2, 3, 4 as bytes, `0x46333334`.
2. It is known from session construction and never changes. Native's earlier `000 ` precedes every script, so it needs no saved state.
3. The capture takes the tag only from this owner. It never copies it from a loaded save, SYS4INI or a script.
4. Refuse to write if the active engine profile is not the reviewed one, or if the string does not have the form digit, dot, two digits, one character.
5. Loading keeps ignoring the tag, as `Sys4NativeSaveContainer710` and admission 711 do now. Do not add a check.
6. The same value belongs in the shared-save and RT headers when those writers are built.

Tests: header bytes 4..7 are `34 33 33 46`; a save with a foreign tag loads, and a resave writes `433F`; `433 ` is never produced; an unreviewed profile refuses.

The 948 capture always refuses `HeaderFormatTag`, and three of its checks assert that. They must change together with the owner.

## Open

- An admitted listing of `0048EC40`. A candidate operation is prepared in `Tools/Artifacts/Save951/GhidraCandidate/`, unreviewed and never run. It does not cover `0048D8C0`.

## Evidence

Reproduce: `python -I Tools/Artifacts/Save951/image_probe951.py "Ported Game/Original Game/age.exe"` (output retained beside it).

| Function | Attempt under `ToolingIsolation/Attempts` |
|---|---|
| `00413E50` | `c5f0ca02516f42d2a45fdfe68e5947d2` |
| `0048F110` | `a91d4fa8d45f408c8cab925ddd1f49a6` |
| `00409D50` | `f429d0a91c5044bd9507c2f5367b6489` |
| `0040E6B0` | `7798b1f1c6d54f8b80d765d546be5b1f` |
| `0040D1E0`, `00428610` | `f8fda8e12885408a8b16a5150ef2a573` |
| `00430500` | `6e7c7b85d3fa47709fba471b426e1902` |
| `004309C0` | `b76e75dc1e584854ac30ff86c4b22173` |
| `004310C0` | `8b3a5cb93ef34e64b8477a11c0c14c81` |
| `0040FAA0` | `51743a01242f49a98732f8a40be7b996` |
| `00428900` | `4ef336233f254d8a88a7ff4200eeb948` |
| `004312B0`, `00431880`, `0046E700`, `0046F880` | `4fa248904a0f4eb6bb4f6e68bac4a5e2` |
| `0040C7C0`, `0040CBB0` | `4a3107e8147c4037b0dcf62f93d0bac2` |

`00415A20` is an older export: `Tools/Artifacts/CombatC3Animated/NativeVoiceBinding153`.
