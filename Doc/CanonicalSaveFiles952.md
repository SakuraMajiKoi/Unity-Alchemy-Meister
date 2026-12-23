# Complete numbered save on disk (949, 952, 955)

At the held Save command (`SAVE.BIN`@33F0, opcode 19E) the port can write one new slot together with the shared files: `SAVEnn.DAT`, `SAVEnn.STH`, `SAVE.DAT` and `RT.DAT`. A new process can load the result. At 952 only tests called this. Since 958 the development player also calls it from the ordinary Save menu (opt-in); the shipping save stays closed.

## Parts

| Part | Role |
|---|---|
| `Sys4CanonicalSession.NativeSave952` | `BeginNativeSave952`, then `PollNativeSave952` in every pass until it returns the outcome. The command stays held until then |
| `Sys4NativeSaveStore949` and `.Shared952` | The writer: worker thread, publication, recovery. Slots 0 to 199, new slots only |
| `Sys4NativeSharedProfile952` | Import of the shared files at session start. `Recover()` must run before it |
| `Sys4NativeSharedCapture952`, `Sys4NativeSharedPacket952` | Live owners and encoders of `SAVE.DAT` and `RT.DAT` |
| [`Sys4NativeSaveThumbnail955`](<Game Systems/NativeSaveThumbnail955.md>) | The slot picture |

The packet itself is described in [CanonicalSavePacket954](CanonicalSavePacket954.md).

## File order

1. The worker writes the numbered file under a temporary name and reads it back.
2. Only then does the game thread take the three shared draws and the second time (native 40DF61, 43155C) and hand over the shared files.
3. The worker writes and checks all other temporary files. The picture is made last, because SAVE runs 1AE only after 19E returned 0.
4. The intent file is renamed to a commit marker. Immediately before that, the store checks again that the main files are the ones the session read, that no target is read-only or a folder, and that the slot is still free.
5. Files are renamed into place in this order: `SAVE.BAK`, `SAVE.DAT`, `RT.BAK`, `RT.DAT`, `SAVEnn.STH`, `SAVEnn.DAT`.

If the process ends before the marker, `Recover()` undoes the save. After the marker it completes it. Each main file is complete at every moment.

Random draws: 0 if the save is refused at the start, 3 once it is accepted, 6 once the numbered file is written.

## Differences from the original

| Original | Port | Reason |
|---|---|---|
| Writes the slot first and in place | Writes the slot last, by rename | A stopped save never lists a slot without its shared data |
| Ignores the result of the shared write (40DF66) | A disk error on `STH` or a shared file fails the whole save | The files belong together. A picture that cannot be *made* does not fail the save; the slot then has no `STH` |
| Falls back to `SAVE.BAK` by itself | A save refuses a missing or damaged main file; `Recover()` must repair it first | The last good backup is not overwritten |
| Replaces whatever is there | Refuses if a shared file is not the one the session was built from | Data written by another program is not lost |
| Catalogue key from its own random source | Own choice of key primes and exponent | The native rule has no listing. No reader can see the difference |
| Order of shared entries from its hash table | Sorted by the same hash | Table size and insertion history are unknown |

If a new shared file is lost after the marker, recovery keeps the slot with the old shared file, as the original does, and reports `SharedNotUpdated`.

## Proved in the player

Update 2026-12-23: builds 960B and 963B save through the ordinary menu, exit, restart and load the slot. 963B compared day, money, item count, stock hash and the gear of one member; other values are not compared. Test raster library, private desktop, not user-accepted. In 963B a save takes 2.0 s from click to controllable. Evidence: `Tools/Artifacts/Save963Chain/result.md`.

## Proved, headless

- Genuine shared files read and encode again without a content change.
- Save, end of the process, load in a new process, with an installed set and with an empty folder.
- I/O error, code fault, cancellation and process end at every labelled step, and process end at random times. No existing slot was lost, and never both copies of a shared file.
- The independent review's cases for foreign writers, lost files, interrupted recovery, guard rules and repeated saves are permanent tests.

Runs, results and source pins: `Tools/Artifacts/Save952/` (plans `Tools/Automation/Plans/Save952A.json` to `Save952E.json`). Review: `Tools/Artifacts/Save952Review/`. Previous versions of the changed files: `Tools/Artifacts/Save952/Before/`.

## Not proved

- Any Unity or Mono run, frame time, or a save by a player. All times are from .NET 8.
- The original game reading these files.
- Power loss and a really full disk. Both were only simulated, by process end and injected errors.
- Interference by another program between the last check and the renames. A small window remains.
- What the script does with the results of 19E and 1AE after the save, and the restart at opcode 009.
- Damage in an `RT.DAT` with one record, or in one from the original game. The format has no checksum, so it cannot be detected.
- Overwriting an existing slot, automatic-save slots 200 to 209, and saving from Field and Map.

## Open failures

- Picture comparison of slots 74 and 145, and of slots 200 and 201: no whole file matches. The cause is unknown ([955](<Game Systems/NativeSaveThumbnail955.md>)).
- `--save-capture945` (Field, slot 02) failed before this integration. The cause is unknown.
