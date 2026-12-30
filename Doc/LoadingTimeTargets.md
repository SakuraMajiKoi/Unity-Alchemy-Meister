# Loading time targets

User decision, 24 December 2026: "The specific load and start to title time targets can now be reconsidered and should be: Measure the disclaimer time (until it disappears) and the jingle that is sounded when loading and saving a game (for: all plus fade animation). Performance need not to be faster than them, it just must not be slower than them." This replaces the fixed maximum of 2 seconds. The frame rules (33 ms and 16.67 ms) are unchanged.

## State of build CodexLoad966A, 25 December 2026

Three focused players, test raster library, private desktop, one run each. Source: `Tools/Artifacts/Save966Chain/logs/times.txt`.

| Path | Target | Measured, 966A | 965A | Result |
|---|---|---|---|---|
| Process start to first disclaimer picture | 0.67-0.82 s warm, 1.21 s slowest; Unity's own start (about 1.7 s) not counted | 2.2-3.0 s, of it 1.3-1.5 s after engine start | not measured (964F: 6.2 s) | about 0.1-0.8 s over the original after deducting Unity's 1.7 s |
| After the disclaimer | nothing waited for | 0 ms in all three | - | met |
| Process start to Title, disclaimer in real time | - | 8.7 s | 9.0-9.9 s, disclaimer rushed | - |
| First load from the Title | 1.98 s | 2.76, 2.84, 3.01 s (the last one inside a story) | 4.0-4.6 s | missed by 0.8-1.0 s |
| Second load in one process | 1.98 s | 2.75 s | 3.0-3.3 s | missed by 0.8 s |
| Save | 1.98 s | 1.59, 1.60 s | 1.7-1.8 s | met |

## State of build CodexLoad967A, 25 December 2026

Two focused player routes, test raster library, private desktop; this is comparison evidence, not user acceptance or a new L5 restart pass. Complete markers: `Tools/Artifacts/Save967Chain/logs/times.txt` (SHA-256 `f885c718eda219df61c0a82f7e1ae8ab8cef427dcd23e67e276737d0b43c615d`). The real-time Title path is TownA, which uses `--canonical-start966-real-time`; SavedStoryA does not use that flag and is not the measured user startup route. `CANONICAL_TEST966_TITLE` is the actual start-to-Title marker; `heldMs` is a separate wait after Title.

| Path | Target | 967A measured | Scope |
|---|---|---|---|
| TownA process start to first picture | Original 0.67–0.82 s warm, 1.21 s slowest; engine start is separately marked | 1.847 s | Test raster/private desktop |
| TownA process start to Title | Compare to original disclaimer/jingle; no fixed faster-than-original requirement | engine 7.5937 s; process 9.4985 s; separate hold 5.0056 s | Real-time startup route |
| TownA first Title load, click to controllable | 1.98 s authored sound/fade target | 2.8518 s | Miss; same scoped route |
| TownA same-process reload | 1.98 s | 2.7911 s | Miss; same process |
| TownA save, click to controllable | 1.98 s | 1.5574 s; save marker total 486 ms | Meets measured target in this run |
| SavedStoryA process start to Title | Not the real-time startup route | engine 6.0433 s; process 7.4688 s; separate hold 5.0001 s | Automated route omits real-time startup flag |
| SavedStoryA slot 66 load, click to controllable | 1.98 s | 3.0286 s | Miss; message-log open 38.3 ms |

No 967A measurement changes the 965A user acceptance scope or closes startup/load targets. 966A and 967A remain NOT TRIED by the user.

## State of build CodexLoad968A, 25 December 2026

Eight focused player runs, one run per route, test raster library, private desktop: comparison evidence, not user acceptance. The user has not tried 968A. Source: `Tools/Artifacts/Save968Chain/logs/times-143136.txt` (SHA-256 `9ddf76604e470ea8cad92094164f26a3e055e2fb17b6d7abdaf84809424d4752`). Only TownA shows the disclaimer in real time (`--canonical-start966-real-time`); the other start times belong to automated starts.

| Path | Target | 968A | 967A | Result |
|---|---|---|---|---|
| First disclaimer picture, after engine start | Original 0.67-0.82 s warm, 1.21 s slowest, from process start; Unity's own start (about 1.7 s) not counted | 1.34-1.51 s in eight runs | 1.26, 1.85 s | missed; about 0.5-0.8 s over the warm original |
| TownA start to Title, real time | no fixed value | 7.2 s from engine start, 9.0 s from process start | 7.6, 9.5 s | - |
| SavedStoryA start to Title, automated | - | 6.9 s engine, 8.6 s process | 6.0, 7.5 s | later than 967A; cause not examined |
| TownA first load, click to controllable | 1.98 s | 2.4565 s | 2.8518 s | missed by 0.48 s |
| TownA second load, same process | 1.98 s | 2.3460 s | 2.7911 s | missed by 0.37 s |
| SavedStoryA, save 66 inside a story | 1.98 s | 3.0201 s | 3.0286 s | missed by 1.04 s |
| VoiceA, save 61 inside a story | 1.98 s | 3.1436 s | not run | missed by 1.16 s; slowest load of this build |
| StoryA, first load of save 5 | 1.98 s | 2.5421 s | not run | missed by 0.56 s |
| Load of a Map or Field save made by the port | 1.98 s | about 2.2-2.6 s, ESTIMATE from the frame journals; no click time was measured | not possible | not proved, probably missed |
| TownA save, click to controllable | 1.98 s | 1.5732 s | 1.5574 s | met |
| StoryA save | 1.98 s | 1.5533 s | not run | met |
| Message log, wheel to open | - | 36.4 ms | 38.3 ms | longest update 32.3 ms |

The load is one long update (SAVE.BIN@2D28, 1.14 to 1.61 s); see `Doc/FrameBudgetLedger.md`, FB-615. No load meets the target and no target is closed.

## State of build CodexLoad970A, 26 December 2026

Three focused player runs (TownA, StoryA, MenuLoadA), one run each, test raster library, private desktop, quiet OS session, processor load before the players 17 to 20 %: comparison evidence, not user acceptance. The user tested 970A on 26 December and gave no times. Source: `Tools/Artifacts/Save970Chain/logs/times-final.txt` (SHA-256 `f8431899a293e52c1e672b865337572875293d68c9e780e065d8ccbcf184816d`) and `Tools/Artifacts/Save970Chain/milestone970A.json`.

| Path (TownA) | Target | 970A | 969B | Result |
|---|---|---|---|---|
| Process start to Title | about 5 s (decision of 24 December) | 8.71 s | 10.03 s | missed |
| First load, click to controllable | 1.98 s | 2.63 s | 2.56 s | missed |
| Save, click to controllable | none set | 1.62 s | 1.58 s | measured |
| Reload of the own save | 1.98 s | 2.56 s | 2.45 s | missed |

- Load from the System menu out of Town (MenuLoadA): 2.67 and 2.70 s (load update 1.44 and 1.46 s); the first load of that run from the Title 2.72 s. All miss 1.98 s. Saves of that run 1.62, 1.51 and 1.54 s.
- StoryA: start to Title 8.16 s, load into the story 2.80 s (misses 1.98 s), save 1.61 s.
- Workshop, Map and Field loads from the System menu ran headless only; no time.
- Every measured load misses the 1.98 s target. Test raster and private desktop: not the shipped raster library, not a visible window, not user timings.

## State of build CodexLoad971A, 26 December 2026

Four focused player runs (TownA, MenuLoadA, StoryWrapA, StoryA), one run each, test raster library, private desktop, quiet OS session: comparison evidence, not user acceptance. The user has not tested 971A. Source: `Tools/Artifacts/Save971Chain/logs/times-final.txt` (SHA-256 `3a07748663e4821db815d11bf913715a7e5ee161d2c11fb74f8faee2b8db014a`) and `Tools/Artifacts/Save971Chain/milestone971A.json`.

| Path (TownA) | Target | 971A | 970A | Result |
|---|---|---|---|---|
| Process start to Title | about 5 s (decision of 24 December) | 8.50 s | 8.71 s | missed |
| First load, click to controllable | 1.98 s | 2.15 s | 2.63 s | missed |
| Save, click to controllable | none set | 1.61 s | 1.62 s | measured |
| Reload of the own save | 1.98 s | 2.07 s | 2.56 s | missed |

- Loads from the System menu out of Town (MenuLoadA): 2.10 and 2.07 s (load update 0.89 and 0.90 s; 970A 1.44 and 1.46 s).
- First loads of the other runs: MenuLoadA 2.12 s, StoryWrapA 2.11 s, StoryA (into a story) 2.19 s. Over the four runs 2.11 to 2.19 s.
- Every measured load misses 1.98 s, by 88 to 213 ms.
- Time account of a load: about 972 ms are authored, namely the closing of the question (about 330 ms) and SAVE.BIN@8138 (628 to 642 ms). The load update SAVE.BIN@2D28 now takes 916 to 1048 ms from the Title (970A: 1347 to 1597 ms). The tail (old session retires, first pictures) takes about 200 to 250 ms. Source: `Tools/Artifacts/Save971Load/state.txt` and the journals of the four runs.
- Workshop, Map and Field loads from the System menu have no player time. Test raster and private desktop: not the shipped raster library, not a visible window, not user timings.

## State of build CodexLoad972A, 27 December 2026

Six focused player runs, one run each, test raster library, private desktop, quiet OS session: comparison evidence, not user acceptance. Added on 27 December with the 973A records. The user tested 972A and gave no times. StoryLoadA is FAIL as a run (test driver at the return to the Title). Source: `Tools/Artifacts/Save972Chain/logs/times-final.txt` (SHA-256 `35d1a8667bca6365f8383e2824d3d0fe2e89f56c387a933e689824af9dc5cc0e`) and `Tools/Artifacts/Save972Chain/milestone972A.json`.

| Path (TownA) | Target | 972A | 971A | Result |
|---|---|---|---|---|
| Process start to Title | about 5 s (decision of 24 December) | 8.78 s | 8.50 s | missed |
| First load, click to controllable | 1.98 s | 1.82 s | 2.15 s | met in this run |
| Save, click to controllable | none set | 1.59 s | 1.61 s | measured |
| Reload of the own save | 1.98 s | 1.78 s | 2.07 s | met in this run |

- Loads from the System menu out of Town (MenuLoadA): 1.78 and 1.77 s (load update 0.57 and 0.59 s); first load of that run from the Title 1.84 s; saves 1.60, 1.52 and 1.51 s.
- Story saves from the Title: 2.17 s (original save 67, StoryLoadA) and 2.31 s (the user's slot 3, StoryUserA). Both miss 1.98 s.
- Town loads of other runs: StoryA 1.81 s, MapPartyA 1.80 s. A save inside a story (StoryLoadA) 1.91 s. Party page on the combat map 200 and 158 ms.

## State of build CodexLoad973A, 27 December 2026

Three passing focused player runs (TownA, InsideUserA, InsideTownC), one run each, test raster library, private desktop, average processor load before them 7 to 16 %: comparison evidence, not user acceptance. InsideTownA and InsideTownB failed at start (seed folder of the run) and give no time. No user result and no user times. Source: `Tools/Artifacts/Save973Chain/logs/times-final.txt` (SHA-256 `249086ad9c2b9047841a32e5b1156b17912a566e3d7e960d6f08b6cee84a394c`) and `Tools/Artifacts/Save973Chain/composed-base.json`.

| Path (TownA) | Target | 973A | 972A | Result |
|---|---|---|---|---|
| Process start to Title | about 5 s (decision of 24 December) | 8.53 s | 8.78 s | missed |
| First load (original save 5), click to controllable | 1.98 s | 1.85 s | 1.82 s | met in this run |
| Save, click to controllable | none set | 1.60 s | 1.59 s | measured |
| Reload of the own save | 1.98 s | 1.76 s | 1.78 s | met in this run |

- Story save of the user's slot 3 from the Title: 2.32 s (InsideUserA; 972A 2.31 s): missed.
- Load chosen inside a story (new): to a Town save 1.73 s (InsideUserA) and 1.73 s (InsideTownC), met; to a story save 2.06 s (InsideTownC), missed. The load update inside a story takes 604, 566 and 594 ms.
- First load of InsideTownC, from the Title: 1.86 s.
- Test raster and private desktop: not the shipped raster library, not a visible window, not user timings.

## Targets and state of build CodexLoad964F

Times are from the seven focused players of 24 December 2026 (test raster library, private desktop).

| Path | Target | Measured, 964F | Result |
|---|---|---|---|
| Start, process start to first disclaimer picture | **no later than the original: 0.67-0.82 s warm, 1.21 s in its slowest run** | 6.2 s (`Save966Start/design.md`, section 4) | missed by about 5 s |
| Start, after the disclaimer has disappeared | **nothing waited for** | not measured separately; process start to Title ready 9.1-10.6 s | open |
| Load from the Title, first load after a start | **1.98 s** from the confirming click | 3.65-4.22 s | missed by 1.67-2.24 s |
| Load from the Title, second load in one process (Field save 24) | **1.98 s** | 2.96 s | missed by 0.98 s |
| Load from the System menu | **1.98 s** | not measured in a player | unknown |
| Save, click to controllable | **1.98 s** | 1.59-1.64 s | met, 0.34-0.39 s to spare |

- **Start.** The disclaimer is visible for 5000 ms: fade in 500, hold 4000, fade out 500. See "Original start, measured" for the target. The measured 9.1-10.6 s of the port end the opening early, so they are almost all our own loading, not authored waiting.
- **Load and save.** The same sound plays for both and lasts 1980.5 ms. The authored animation (642 ms) runs at the same time, not after it, and no authored fade follows a load of the checked save. So the sum "sound plus fade" is the length of the sound.
- **Room for our own work in a load:** the script waits 642 ms before the load command, so about 1.34 s remain. A save waits the 642 ms after writing, with the same room.
- The port measures from the button press; the test driver holds the button for 120 ms. If the dialog acts on the release, the comparable load time is up to 0.12 s shorter. No result changes.

Not in a player yet: patch load-3. On the Mono host it gives 2.16-2.42 s for the Title start, 2.23-2.48 s for a first load and 1.10-1.28 s for later loads. These exclude engine start, texture upload and the first visible frames. A first load is therefore still over the 1.34 s that remain after the animation.

## Evidence

Strength: **proved** = read from the effective file, or from recovered native code already in `Doc/`; **recorded** = stated in an earlier project document.

| Value | Strength | Source |
|---|---|---|
| Fade in 0-500 ms, fade out 4500-5000 ms | proved | `LOGO.BIN`: opcode 0x202 (layer, delay, duration, alpha, colour) at 0x66 `(90001, 0, 500, 0, 0)` and at 0x88 `(90002, 4500, 500, 255, 0)`, then the wait 0x21C at 0x94 |
| Unit is milliseconds | proved | the canonical run finished this wait after about 5040 ms (`CanonicalGameSessionHost.md`, line 90) |
| No authored wait before the disclaimer | proved | `SYSTEM4.BIN` before its call of LOGO at 0x27A, with LOADCONFIG, INITCONFIG, CHECKCONFIG, INIT2 and the scripts that INIT2 calls directly: no wait, fade or movie opcode |
| After the disclaimer: `LOGO.MPG` 8.68 s, `OP.MPG` 127.53 s, then INIT and TITLE | proved | video time stamps, 29.97 frames per second |
| Title: background 0-500 ms, menu 500-800 ms | proved | `TITLE.BIN` 0x86F-0x8C7 |
| A click during the disclaimer skips the logo film and goes to the opening; a click ends the opening | recorded | `PreTitleParity.md` |
| That click does not shorten the disclaimer: it stays queued and ends `LOGO.MPG` at its first pass | derived from code, not observed | `EffectSkipOnClick` is 0 (default 00471270, no key in SYS4INI, 0 in the player's file), so the wait at 0x94 of `LOGO.BIN` reads no input; the last input flush is at 0x93, the film starts at 0xB7. Details: `Tools/Artifacts/Web966/proposals.md`, C |
| Sound of load and save: resource 0x44F0 = `SE015.WAV`, channel 1 | proved | `SAVE.BIN`: load branch 0xB2D, save branch 0xB41, each followed by 0xB5 (start). Name: `TitleScreen.md` |
| Length 1980.5 ms: 87,338 samples at 44,100 per second, stereo, 16 bit | proved | decoded from the effective file, SHA-256 daf507bf... |
| Audible end 1963 ms (60 dB below the peak); 1840 ms at 40 dB | proved | same; trailing silence is only about 17 ms, so the full length is used |
| Animation 642 ms: 40 steps of 16 ms, 2 of 1 ms | proved | `SAVE.BIN` 0x202C: opcodes 0xD3, 0xD4 `(16, 40)`, 0xD4 `(1, 2)`, 0xD5; rows add up (`NativeTimedInput744.md`: 42 rows) |
| Load order: sound, animation, load command 0x1A1 | proved | `SAVE.BIN` 0xB2D-0xB3B; the only 0x1A1 in all scripts, so the Title and the System menu share it |
| Save order: sound, small picture, write 0x19E, redraw, animation | proved | `SAVE.BIN` 0xB41-0xDF2 |
| No script waits for the end of the sound | proved | `SAVE.BIN` has only the timed wait above |
| No fade in the load callback | proved | `CALLBACK_LOAD.BIN` has no 0x202, 0x21C, 0x22, 0x24 or 0x25 |
| No entry fade after a load | proved for save 5 only | Town, Workshop and Field call `ENTERMAP.BIN` (600 ms) only when global 0x4290 is 0; the restored save 5 reached its input loop in 121 ms (`CanonicalRestoreFirstFrame828.md`) |

The load callback releases channel 1 (0xB6 at 0x82). The original therefore cuts the rest of the sound when its load finishes earlier. The target stays the full length, as the user defined it.

`SAVE.BIN` is the patched file 95c355ac...; the other listings match the effective files too (`Tools/Artifacts/Timing965/sources.txt`).

## Start target: user decision of 24 December 2026

The user confirmed this reading: nothing more is waited for once the disclaimer has disappeared, and the port's first picture comes no later than the original's. This replaces the earlier strict value of 5.0 s from the process start. Second decision of the same day: Unity's own start time, about 1.7 s before the port's code runs, is accepted as unavoidable and is not counted as a miss of this target.

## Original start, measured on 24 December 2026

Milliseconds after process creation, no click. The game was started four times on the visible desktop with the user's permission.

| Run | Main window | First non-black picture | Full brightness | Fade out begins | Disclaimer gone | Film player created | First non-black film picture |
|---|---|---|---|---|---|---|---|
| 1, slowest | 205 | 1208 | 1709 | 5707 | 6208 | 6224 | 7124 |
| 2 | 204 | 816 | 1316 | 5316 | 5816 | 5838 | 6731 |
| 3 | 205 | 674 | 1145 | 5162 | 5656 | 5705 | 6555 |
| 4 | 157 | 675 | 1138 | 5162 | 5640 | 5656 | 6556 |

- **Accuracy:** one picture about every 17 ms, so picture times are good to about 20 ms; windows were checked about every 50 ms. An own Direct3D 9 window that changed at known times was recorded within that limit.
- **Conditions:** game window 1024x576, 60 Hz, low integrity rights, files already in the file cache. A start after a reboot is not measured and may be slower.
- **Run 1 is uncertain at the start:** the first recording call waited 968 ms for the busy game and may have delayed it. Runs 2-4 recorded only from 600 ms on.
- **Opening film:** the player is created 16-49 ms after the disclaimer has gone. The first visible film picture follows 0.85-0.9 s later; whether the film itself begins black was not checked.
- **Nothing changed:** the 1167 files of the save folder (SHA-256) and the game folder (name, size, time) were identical before and after each run, the display mode too. No user input occurred during the runs.

**Comparison with the port** (`Tools/Artifacts/Save966Start/design.md`, section 4):

| | Original | Port 964F, measured | Port with the planned cut, estimate |
|---|---|---|---|
| First disclaimer picture | 0.67-1.21 s | 6.2 s | 2.4-2.7 s |
| Disclaimer gone | 5.64-6.21 s | 11.2 s (estimate) | 7.4-7.7 s |

**The planned cut alone does not meet the target:** it would still be about 1.2-2.0 s late. The port's own code starts only at 1.7 s, later than the original's first picture in every run.

An earlier start on an invisible desktop failed, because Direct3D 9 gives no device there. Tool, logs and inventories: `Tools/Artifacts/Timing965/original/`.

## Unknown

- **Original: start with a cold file cache**, for example after a reboot.
- **Original: how long its load takes after the animation, and whether the engine itself fades.** No recording. Smallest recording, with sound: the Title, load one save, wait until the game reacts, then save once from the System menu.
- Whether global 0x4290 is 1 in every save. If it is 0, 600 ms are added to that load.
- Shipped raster library, visible window and real mouse: not measured.

## Reproduction

In Git Bash from the workspace root; `S` is any folder outside the workspace (never commit extracted files):

```bash
P=Tools/Probes/VfsEntryProbe/bin/Release/net8.0/VfsEntryProbe.exe
"$P" "Ported Game/Original Game" 0x44F0 "$S/se44F0.bin"
"$P" "Ported Game/Original Game" 0x4432 "$S/LOGOMPG.bin"
"$P" "Ported Game/Original Game" 0x4533 "$S/OPMPG.bin"
python -I -B Tools/Artifacts/Timing965/wave965.py "$S/se44F0.bin"
python -I -B Tools/Artifacts/Timing965/mpeg965.py "$S/LOGOMPG.bin" "$S/OPMPG.bin"
```

Script listings: `Doc/Readable_BIN_Files/`. Measured times: `Tools/Artifacts/Save964Chain/logs/times.txt`; Mono host: `Tools/Artifacts/Save964Load/first-load.md`.

## Save 967A candidate review: no player timing

`Tools/Artifacts/Save967Review/run-967A/result.json` records six focused headless stages passing on base version 9 with the candidate `lines-1.patch` in an isolated candidate build. The patch was not applied to the workspace; no Unity player ran. This review supplies no new start, load, or save timing and does not change the 965A/966A measurements or the 1.98 s authored sound/fade target.

The `play61` and `text5` stdout logs contain six `SLOW` diagnostics above 16.67 ms (18.7, 676.2, 545.1, 53.0, 32.7, and 21.5 ms). They are headless script/diagnostic intervals, not player timings or representative rendered frames. The 676.2 and 545.1 ms font/config transitions are isolated setup costs. Details and limits: `Doc/FrameBudgetLedger.md`, “Save 967A candidate patch: six headless diagnostics”; exact run pins: `Tools/Artifacts/Save967Status/run-967A-headless-evidence.json`.
