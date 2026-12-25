# Where and how much the outside review helped (25 December 2026)

An outside reader looked at the start and load times and gave eight pieces of advice. This page says for each one what we already had, what we changed, and what it gave in our own program. The reader's own test numbers are from another computer and are not repeated as results.

"Our program" here means the port's code running in the Mono runtime of the Unity player, without a window. It leaves out the start of Unity itself, sending pictures to the graphics card and the first visible frames. Times from the finished player stand below the table; all others are from this host. Ranges are the lowest and highest of 3 runs, old and new run in turn.

| # | Advice | What we already had | What we changed | Before and after | Verdict |
|---|---|---|---|---|---|
| 1 | Warm up before the click | Nothing in the build of 24 December. A patch not yet built started part of the work when the load is confirmed. | When the Title is ready, one low-priority helper prepares the program code, scripts, text plans, fonts and pictures of a load. After the choice, the chosen file is prepared once on trial. | First load of save 5 after 5 s at the Title: 2.63-2.72 s -> 1.43-1.49 s (1.68-1.83 s with the older patch alone). Later loads: no clear change. | **Helped most.** The first load is now about as fast as a later one. No extra gain when the load is chosen the moment the Title appears. About 250 MB stay in memory from the Title on. |
| 2 | Keep the archives open | Every read opened the archive file again: about 330 times in a start, 2,270 in the first load of save 5, 240 in a later one. | Archives of the game installation stay open between reads, at most 8 waiting handles per archive. `ReadOnlyVfs.cs` | See "Archives" below. Files not in the Windows file cache: first load 3.03-3.60 s -> 2.59-3.10 s. Files in the cache: no difference visible in the total. | **Helped.** Clear gain when Windows has to fetch the files, small otherwise. |
| 3 | Do not hash on every load | The large checks already used the fast Windows function, about 20 times faster than Unity's own. | The remaining slow checks in ten files use it too. No check was removed. | See "Checks" below. Start: 19-20 ms -> under 1 ms. A 1 MB save file: 11 ms -> 0.6 ms each time it is checked. | **Helped a little.** Dropping checks is not worth it: what is left is about 45-50 ms of a first load and 33-39 ms of a later one. |
| 4 | Reuse the session between loads | Pictures, scripts, text plans and font stages are kept between loads; the session itself is built again. | Nothing yet; read and assessed only. | A later load takes about 1.37 s; 1.05 s is an estimate for three safer steps. | **Half right.** Sharing finished results that never change pays. Swapping the state inside the running session does not fit: a refused save could no longer return to the old session. |
| 5 | Show the disclaimer first, work behind it | Our own design from 24 December had the same idea, and helpers for fonts and text. All of the work still came before the first picture. | The start is now a list of steps. Device, sound, 44 scripts and the first fonts come first; the rest runs behind the disclaimer while its picture stands still. | Our code's start to the first disclaimer picture, 5 runs each: 2.68-3.11 s -> 1.45-1.90 s. Nothing is waited for after the disclaimer. | **Helped.** The first picture comes about 1.3 s earlier. The disclaimer now lasts its authored 5.0 s instead of running fast, and the Title still comes a little earlier than before (8.7 s). |
| 6 | Unpack pictures on all cores | Pictures are already unpacked by up to 8 helpers side by side, and most only when they are first shown. | Nothing. | Everything a stored copy of unpacked data could save was at most about 0.2 s, of it 0.10-0.15 s for the pictures of a first load (24 December). | **Already done.** Unpacking no longer holds up a start or a load. |
| 7 | Script parser with a flat table | Parsed scripts are kept for the whole run. On 24 December, before the review, the parser was also made faster. | Nothing. | Reading and parsing all scripts at the start: 0.58 s -> 0.29 s on 24 December; in a load 0.08-0.14 s. These times include more than parsing. | **No quick gain left here.** The larger step would be to parse a script only when it is called; that is still open. |
| 8 | Native build (IL2CPP) | The build uses Mono. | Nothing. | Not measured. | **Open.** Not tried in this round. |

**In the finished player (build 966A, one run each, all changes together):** first load 4.0-4.6 s -> 2.8-3.0 s, repeated load 3.0-3.3 s -> 2.75 s, save 1.7-1.8 s -> 1.6 s. The disclaimer appears 2.2-3.0 s after the start of the program (6.2 s in the build of 24 December, 964F) and now stays for its full 5 seconds; even so the Title comes after 8.7 s instead of 9.0-9.9 s. Nothing is waited for after the disclaimer. The target for loads, 1.98 s, is still missed by about 0.8-1.0 s.

## Archives (advice 2)

Time spent in opening and reading archive files, save 5, files in the Windows file cache:

| | Opening, all threads | Opening, main thread only | Reading, all threads |
|---|---|---|---|
| Start to Title | 105-121 -> 4-22 ms | 39-59 -> 3-4 ms | 139-202 -> 164-212 ms (no gain) |
| First load | 1,049-1,177 -> 10-15 ms | 24-32 -> 0-1 ms | 219-318 -> 74-140 ms |
| Later load | 20-35 -> under 1 ms | 19-34 -> under 1 ms | 4-7 -> 3-4 ms |

- **Why the total hardly moves with cached files:** most of these reads are done by helpers beside the main work. Only the main thread's 24-32 ms count directly, about 1% of a first load. Totals then: save 5 first load 2.06-2.94 s before, 2.22-2.29 s after; later load 1.09-1.60 s and 1.08-1.23 s; save 1 first load 2.34-2.43 s and 2.14-2.51 s; start 2.79-3.36 s and 2.93-3.20 s. These ranges overlap, so no gain is claimed.
- **Why it helps when files are not cached:** the load then waits for its helpers. That wait fell from 941-967 ms to 581-703 ms. This is closest to the first load after switching on the computer, but a real restart was not tested.
- **The advice in a direct test:** 1,500 small reads took 290-359 ms before and 28-61 ms with open archives, on one thread.
- **What stays the same:** a file that ends too early is refused with the same message, and a replaced archive is noticed by its size and date. Mod files, patch files and external append archives are not kept open, so they can be edited while the game runs.
- **New side effect:** while the game runs, another program cannot write into an archive of the installation. Replacing or deleting it still works.

## Checks (advice 3)

What remains on the main thread after the change, all with the fast function:

| Check | First load | Later load |
|---|---|---|
| Script bytes still belong to their instruction list | 30-34 ms, 1,045 times | 20-23 ms, 273 times |
| Script bytes, for reuse of parsed scripts | 6-7 ms | 6-7 ms |
| Script bytes, for the list of loaded sources | 5-7 ms | 5-7 ms |
| Program files | 2 ms | 2 ms |

- **Comparing path, size and date instead** would save the second and third row, about 12-14 ms or 1% of a later load. In return, a file changed without a new date would no longer be noticed. Not done.
- **Open, for a decision:** the first row checks the same unchanged bytes again and again. Checking each script once per load would save an estimated 15-30 ms. It lies in `Sys4NativeInstructionBoundaries711.cs`, which was not part of this work.
- **Open, small:** each music helper checks its own program files with the slow function, 8 times per load and up to 40 times per start, about 5-15 ms each. This runs beside the main work, so it uses processor time but holds nothing up directly. File: `Sys4NativeOggCodecWorker.cs`.

## Evidence

Patches, raw outputs and scripts: `Tools/Artifacts/Review966/io/`, `warm/` and `start/` (`state.txt` first). The loaded game is the same as before the change: font and text digests of saves 5 and 1 are equal. Rows 6 and 7: `Tools/Artifacts/Save964Load/first-load.md` and `Sys4ImageReadAhead953.cs`.
