# Live numbered-save packet and reload cycle (948, 954)

At the held Save command (SAVE17529@33F0, opcode 19E) the port can build a complete numbered-save image in memory from its live owners. A second private session, restored from those bytes, continues with the same saved values. Nothing is written to disk and the shipping save stays closed.

## Parts

| Part | Behavior |
|---|---|
| `Sys4CanonicalSession.ProduceNativeSave948(localTime)` | Returns a capture only if every field is proved, and then commits the three native draws. Otherwise it refuses and names the field |
| `Sys4NativeEngineIdentity954` | The header's format tag, from the hash of the user's own reviewed `age.exe` ([evidence](<Game Systems/NativeSaveFormatTag951.md>)). Bound at session construction; never read from a save, INI or script. An unreviewed image refuses |
| `Sys4Vm.TakeNativeSharedDraws954(capture)` | The three further draws for the shared file. Needs the committed capture of the same held command, once only |
| History | Taken from the live owner ([950](<Game Systems/NativeSaveHistoryTrailer947.md>)); the caller cannot supply one |
| Town route | Opt-in capture mode for right click, Save tab, row 0. Workshop stays the default |
| Restored Town | Prepares the existing party, Info and Config image plans, so menu tabs 1 to 4 open |

A refused save draws nothing. It also leaves no Data clock observation, including for a malformed host time or a second save at the same command.

## Proved, headless

- **Workshop, SAVE32:** one synthesis by input before the save. Item, material, day, money and mode survive the cycle. All 1,037,327 saved integers and 802 strings load unchanged.
- **Workshop, second save image:** it differs from the first in 78 secondary rows and integer 12400. Native 40FAA0 does not reload rows without the reload flag. The Workshop's own scripts write 12400 on every entry.
- **Town, SAVE05:** no difference between the first and second save image.
- **Menu of a restored Town:** tabs 1 to 4 open and return on saves 5, 8, 31, 144, 146 and 147.

Results and source pins: `Tools/Artifacts/Save954/HeadlessA/` (`execution.json`, `intent.json`). Independent review: `Tools/Artifacts/Save954Review/`.

## Not proved

State of 954. Update 2026-12-23: file writing, exit, restart and load have since passed in the player with builds 960B and 963B (test raster library, private desktop, not user-accepted; `Tools/Artifacts/Save963Chain/result.md`). Field and Map saving stay open.

- Any Unity run, load time or frame time. The extra Town images cost about 1.3 to 1.8 s on .NET 8 on a busy computer; Unity is not measured.
- File writing, process exit and restart, the shared `SAVE.DAT` and `RT.DAT`, and the slot picture. The reload test hands the shared values over in memory.
- A second save in the same session, and continuation after 19E.
- A nonempty history through this cycle. Opening the Workshop or Town clears the history (opcode 85), so Field or story is needed.
- Field and Map saving. FIELD@A390 calls SAVE17529 directly; the capture mode check blocks it, and its image and frame coverage is not known.

## Menus of other restored modes (repaired later)

Update 2026-12-23: 957 prepares these images for all four modes (headless, milestone 960). Party actions also needed the movie runtime that 963 adds. The text below describes 954.

Fix F2 covers Town only. A headless probe read which image sheets a restored session holds before the first input:

| Restored save | Party 14175 | Info 17664 | Config 17643 |
|---|---|---|---|
| Town 5 | yes | yes | yes |
| Workshop 32 | yes | no | no |
| Map 2 | no | no | no |
| Field 1 | no | no | no |

ALLMAP opens the same MENU54. FIELD calls all three screens directly, and the Workshop System script STUDIO5 calls Config. These screens are therefore expected to stop with "Reached image source is not prepared" after a load, as Town did before the fix. That is inferred from the missing sheets; the clicks were not run.

## Lost graphics device

Three Town restores failed once with `Owned canonical Present failed` and passed on rerun (failure `b4c0a34fb89f443f68d77e15`, evidence `Tools/Artifacts/Save954/TownPresent/`). All three first frames that fell inside two Unity player starts on a private desktop failed; the other 80 passed. The cause is not proved, because the runtime discards the HRESULT.

Separately, the runtime has no recovery from a lost device. `Sys4CanonicalDeviceStack` throws on any negative Present result. `Sys4NativeDevicePresent` holds the native retry rule, but nothing calls it. Open; not changed in 954.
