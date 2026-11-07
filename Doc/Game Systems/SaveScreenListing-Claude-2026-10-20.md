# SAVE.BIN screen and listing opcodes — Claude 663 (goal 6 inventory)

Author: Claude. Scope: what the FIELD Save/Load screen (SAVE 17529) needs for a **listing-only** development workflow, and which operations must stay blocked. Static evidence only; no native execution. Provisional where marked.

## Sources

- **Effective listing:** `Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.TXT` (header SAVE.BIN `95c355ac…`, 1422 instructions). The ALF_ORIGINAL copy differs only in string-pointer relocations.
- **FIELD caller:** the ENG_Patched FIELD (focus 13 at 0xA310 and focus 14 at 0xA3C8, see [CanonicalMission659](../CanonicalMission659.md)). ALF_ORIGINAL FIELD has no Save/Load focus.
- **Inventory:** a bounded read-only `native-reviewer` inventory (model `claude-haiku-5-5`). Its control flow is provisional. The primary verified all seven save-opcode byte sites against the listing.
- **Native handlers:** raw read-only disassembly of `age.exe` `977923a7…` bytes, with the PE import table resolved. This is not yet a trusted-Ghidra export.

## Save-touching sites in SAVE.BIN (verified byte offsets)

| Opcode | Handler | Sites | Role |
|---|---|---|---|
| 0x1A0 | `00428900` | 0x2C6C (Load path), 0x3D5C (210-slot scan), 0x517C (page refresh) | Slot metadata read, needed for the listing. |
| 0x1A1 | `00428A70` | 0x2D28 | Type-3 load (`0040FAA0`). Must stay blocked. |
| 0x19E | `00428610` | 0x33F0 | Save commit candidate writer. Must stay blocked. |
| 0x1AE | `00428E80` | 0x34C0 | After commit. Unclassified; blocked. |
| 0x1AB | `00428C50` | 0x41D0 | Slot clear. Unclassified; blocked. |
| 0x1AC | `00428D30` | 0x3DE4, 0x4B38 | Slot copy/move. Unclassified; blocked. |
| 0x1AF | `00428FB0` | 0x6C5C | Thumbnail load for non-empty slots. Quarantined; blocked. |

The Save commit also captures a 1024×576 frame downscaled to 384×216 (0x032 at 0x2F14) and calls CALCARR (0x36CC).

## Native file access of 0x1A0 / 0x1AF

Both handlers format a path from the save root (path helper `0040B680`) and then call `KERNEL32!CreateFileA` through IAT `0x574224`:
- 0x1A0 uses format `0x5770A8` `"%s\SAVE%2.2d.DAT"`.
- 0x1AF uses format `0x5770BC` `"%s\SAVE%2.2d.STH"`.

The pushed arguments at `0x42896E..0x428985` are `GENERIC_READ` (0x80000000), share 0, no security attributes, `OPEN_EXISTING` (3) and flags `0x08000020`. 0x1AF uses the same access and creation values. Both close through `CloseHandle` (`0x57408C`); 0x1AF also calls `GetFileSize` (`0x574230`). Reading is done by `004310C0` (0x1A0) and `0047B700` (0x1AF), and results are published through `00426750`.

**Conclusion (scoped):** neither listing opcode can create, truncate or write a save file. Exact outputs on the open-failure and success paths, and the `004310C0` header layout, still need a trusted-Ghidra export before 0x1A0 is implemented.

## Development listing consequences

- The only writable runtime save root, `Ported Game/Saves/`, holds no `SAVEnn.DAT` files, so a first listing-only screen lists all slots as empty. 0x1AF (thumbnails) is then never reached.
- Slots: 10 rows per page, 21 pages, IDs 0..209. IDs 200..209 form a ring keyed by `G[4F4]`; their meaning is not established, so they must not be called quick, auto or backup.
- **Admission plan (not implemented):**
  - A live input filter lets only page tabs (hit 10..30), cancel (35) and right click reach the script. Row (0..9) and mode (31..34) clicks are dropped.
  - A hard backup guard fails closed on 0x1A1, 0x19E, 0x1AB, 0x1AC, 0x1AE, 0x1AF and the commit calls at 0x27C8/0x27E0.
  - Replace the resolver refusal of 17529 and the 0xA348/0xA400 guard only after this admission is tested.

## 663 results

The trusted export (attempt `be380b3a304a4df687aa3a23bffebeb5`) resolved the outputs of `00428900`, the S4SD/S3SD header read in `004310C0`, and the directory creation in `0040B680`; see [CanonicalSave663](../CanonicalSave663.md).

Correction: the 0x12E operands are rectangles `L6F+4i`, X origins `L0B+i` and Y origins `L3D+i` (as `Sys4Vm.TryHitTestRectangles` reads them). The admission plan above is implemented as written.

## Unknowns

- The outputs of `00428900` on the failure and success paths, and the `004310C0` field layout. These are the seven display fields; `0x268` is treated as seconds.
- The `0040B680` root mapping onto `Ported Game/Saves/`.
- Whether `G[4F3]` gates the SBUNKI confirm.
- The 0x0CD get-input-type return values versus the joystick action table (conflict noted by the inventory).
- The callees MES, SBUNKI, CALCARR, DRAWSTUDIOCMD and DRAWSTUDIOLV are unaudited.
