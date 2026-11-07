# Native sound-setting dispatch (0xC6 / 0x1BA) — Claude 662

Author: Claude (Codex unavailable; research per the workspace availability procedure). Scope: what the native
`age.exe` (`977923a7…`) does when CONFIG3 or INITCONFIG2 changes a volume or enable bank, so the canonical Sound owner
can apply it. Implementation: `Ported Game/Assets/Scripts/Sys4NativeSoundSettings.cs` (canonical session only).

## Evidence

| Function | Source | What it shows |
|---|---|---|
| 0xC6 `0041E760` | `Tools/Artifacts/OpcodeBatch/native-sc0000-next-c2/opcode-0C6.txt` | Per-bank dispatch; each bank first writes `sound_VolumeN` through the stored-configuration interface (`+A4B78` vtable `+0xC`). |
| `004087E0` (bank 0) | `native-config3-audio/master.txt` | Dependent movie sound (A5198 bit 0x2000), movie bank loop `+56E60`, then Sound(`+4638`) `0048B2B0(master)`. |
| `004087B0` (bank 1) | `native-config3-audio/music.txt` | `00406F80(v,1)` movies, then music `00469DF0(v)`. |
| `00407C40` (bank 2) | `native-config3-audio/sfx.txt` | `00406F80(v,2)`, `+72080=v`, `0048B2F0(i,v)` for i=0..9. |
| bank 3 (inline) | opcode-0C6.txt | `00406F80(v,3)`, `+72084=v`, `0048B2F0(12,v)`. |
| bank 4 (inline) | opcode-0C6.txt | `00406F80(v,4)`, `+72088=v`. |
| `0048B2B0` | **New:** trusted Ghidra attempt `Doc/Game Systems/ToolingIsolation/Attempts/9e47140528d24828a70c3cd34f002493` (operation `native-sound-master-setter`, profile `ToolingIsolation/TrustedGhidra/ClaudeSoundMasterSetter662`, repeat-equal numeric CFG, no decompiler) | `Sound+530 = master`; then `0048ACD0(i, Sound+4FC[i])` for i=0..12 ascending; returns 1. No precheck of its own. |
| `0048B2F0` (cross-check window, same attempt) | same | `index<13` else diagnostic and return 0; store `+4FC[i]`; `Sound+538!=0` returns 1; else `0048ACD0(i,v)`. Matches the existing port `SetBaseAndPhysicalVolume`. |
| 0x1BA `0041E910` | `native-sc0000-next-1bc/opcode-1BA.txt` | Bank 1..4 → `004083C0/00408460/004084F0/00408570`; other banks report an error. |
| `004083C0` (music enable) | `CombatC2g2/NativeCallers/function-004083c0.txt` | Stored `sound_Music` selector: enable returns 1 if already ≥0; disable returns 1 if already <0, else selector−3, stored, `00469DC0`, `+A5034`, `0046A1F0(0,+A5040)`, movies. |
| `00408460` (SE enable) | `function-00408460.txt` | No change → 0. Enable sets SE `+414` (engine `+14430`). Disable stops channels 0..9 through `0048AB80` when SE `+408` (engine `+14424`) is bound, clears `+414`; stored `sound_SE`; movies. |
| `004084F0` (voice enable) | `function-004084f0.txt` | Same shape on voice `+14914`; disable stops channel 12 when `+14908` is bound. |
| `00408570` (movie enable) | `function-00408570.txt` | Compares and writes the stored `sound_Movie`; movies. |
| `00469BE0` music base constructor | `CombatC3Animated/AudioInitialization/function-00469c00.txt` | `+408=-1`; `+428/+42C/+430` all point to **one** shared 0x53C object (`0046AC10`, vtable `0057E35C`, `+538=0`); `+434/+438/+43C` = backends 0 (`00404100`), 1 (`004663A0`), PCM (`0046DD50`). |
| `00469DC0` / `0046A1F0` | `NativeAcknowledgement145/function-00469DC0.txt`, `native-title-audit/helper-46a1f0.txt` | Stop clears `+40C/+410`, then `[+434+4*sel]` slot `+4`. Forced play stores `+414`; track 0 with `+40C==0` stops, else factors 10000, `+410=0`, slot `+8(+40C,loop)`. |
| `00469DF0` music volume | `BgmConfiguredVolume/function-00469df0.txt` | Paired slot first (`[+440+4*sel]` when sel<0, else `[+428+4*sel]`), then current slot `+14`. |
| null backend vtable `0057E35C` (663) | read from `age.exe` `977923a7…` bytes, raw disassembly | `+4` `0046DE40` return 1; `+8` `00469B30` return 1 (`ret 8`); `+14` `00469B40` `+538=v`; `+18` `00469B60` return `+538`; `+1C` `00404170` return 1; `+24` `00469B70` `+538=v`; `+28` `00403200` return 0. Slot meanings from the fade exports `00469F80`/`0046A0C0`/`00469E70` and the PCM vtable `0057EA34` (same layout). |

## Findings

- 0xC5 `004291D0` and 0xC7 `00429300` (`native-sc0000-next-c2/opcode-0C5.txt`, `native-active-census-gap/opcode-0C7.txt`) read the stored configuration: volume = `sound_VolumeN`; enable = `sound_Music>=0` for bank 1, `sound_SE/Voice/Movie != 0` for 2..4, other banks report an error. The canonical bank-1 enable query now maps the selector this way (662E showed Music Off).

- Authored callers (all effective scripts): only CONFIG3 and INITCONFIG2 issue 0xC6/0x1BA. They use volume banks 0..3 and enable banks 1..3; bank 4 is never reached. SYSTEM4 startup calls LOADCONFIG/INITCONFIG, which issue neither.
- The master writer reapplies every channel's stored base volume under the new master, so a master change is audible on loaded SE/voice/music channels immediately.

- **Music Off/On (663).** Selector `sel-3` (PCM 2 → −1) addresses the shared null backend, which stores volume in its own `+538` and plays nothing. `004083C0` disable therefore stops PCM channel 11 (through `00469DC0` on the old selector), keeps the desired track, and `0046A1F0` "restarts" it silently. While off, music plays and volume writes still update the desired track and both backends. Re-enable stops the null backend and restarts the retained track on PCM. Implemented as `Sys4NativeMusicBackends` (selector dispatch) plus the `004083C0` sequence in `Sys4NativeSoundSettings`. The paired `00469DF0` write is a separate journaled operation (`ISys4NativePairedMusicVolume`, journal purpose `BgmSetPaired`), because canonical sessions bind the music base through `WorkspaceHostClockJournal.BoundBgm` (663B). 0xC5 bank 1 answers from the stored `sound_Volume1` once it is known. Backends 0/1 and selectors other than 2/−1..−3 still fail closed. The vtable entries were read from raw bytes rather than a trusted-Ghidra export; each is a 1–7-instruction leaf.

## Unknowns (fail closed in the implementation)

- Stored `sound_Movie` first-run value (not registered by `00471270`).
- Pre-write values of `+72080/+72084/+72088`; movie-bank propagation in the canonical session (not attached; the implementation refuses while a movie is current or A5198 bit 0x2000 is set).
- Canonical voice owner: `+14908` (manager) is unbound, so voice auditions play nothing. Its `+14914` enable is now set at Sound attach from the normalized `sound:Voice`, as native `00415A20` does (662F; FIELD reference unchanged).
- Stored-configuration persistence (registry/INI) is PP3; writes are recorded in memory only.
