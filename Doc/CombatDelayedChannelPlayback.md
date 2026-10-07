# C2c: delayed restart of a loaded sound channel

2026-10-01. User authorized continuation after C2b. This batch recovers `0x2BF`, corrects native `0x0B4` load ownership, and advances numeric Engage to the next unsupported instruction. Full battle entry, damage and return remain open.

## Independent native evidence

Pinned SYS4433 SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Numeric exports: `Tools/Artifacts/CombatC2c/Native`; handler evidence retained with C2b. Reproduce with `Tools/Automation/Export-CombatServices.ps1`, supplying the addresses below and a separate artifact directory. No unknown text, image or voice inspection was needed.

- `00423380`: opcode progress 7, operands evaluated 3→2→1, setter `0048A2E0` on sound-effect manager `ctx+1401C`.
- `0048A2E0`: ten scheduler slots, active/start/delay/loop arrays at `+418/+440/+468/+490`, work flag `+4B8`. Scheduling replaces that channel's pending request and resets its zero start sentinel. Delay is raw uint32.
- Native signed upper-bound comparison rejects channels >=10; opcode ignores the setter's failure. Negative indices pass that native guard and address memory outside the bank. Their neighboring ownership is unproved; managed execution fails explicitly rather than inventing a clamp or memory effect.
- `0048A3A0`: channels 0..9 serviced in ascending order; capture clock when start is zero, wrapping uint32 elapsed comparison, rearm work while waiting, clear active before dispatch. Calls existing loaded-channel restart `0048A1A0` → `0048AAE0` → `0048BD20`.
- `0048A1D0` unloads/stops the channel but does **not** cancel its scheduled request. A replacement loaded before the deadline is the resource restarted then; a missing channel still consumes the due request without playback.
- `0048A0E0` → `0048AF80` → `0048BB00` loads the buffer only. Playback starts separately through `0048BD20`. Previous managed `0x0B4` started immediately; corrected to loaded/nonplaying.
- Native main-loop ordering recovered in C2b services delayed channels before delayed voice, before script/movie work, under the same host suspension/override gate.

## Implementation and limits

`Sys4DelayedChannelState` owns ten replaceable requests and immutable pending snapshots. `Sys4AudioState` retains the separate thirteen-channel buffer bank. `Sys4Vm` preserves evaluation order, progress and host ordering. Stop/unload deliberately leaves scheduled requests intact. Snapshots prove owner restoration, not a new native-compatible disk format; deferred native saves remain deferred.

`Sys4AudioPresenter` now prepares loaded SFX without starting them. Restart uses prepared/cached audio; synchronous PCM decoding remains available. Tokens prevent superseded preparation from owning a later restart. Compressed asynchronous decoder readiness remains an open backend timing dependency; no claim that every codec now starts instantly. Existing historical `PlayCount` counts load requests; actual Unity `PlaybackStartCount` distinguishes playback.

## Proof and reproduction

```powershell
dotnet build Tools/Probes/CombatBoundaryProbe --no-restore -v quiet
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2c
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -ArtifactDirectory Tools/Artifacts/CombatC2c -PlayerModes Audio,Forecast,Load
```

`DelayedChannelContractTests.cs`: **30 assertions PASS**, covering silent load, threshold/single dispatch, replacement, valid boundaries, rejected upper indices, explicit negative failure, ascending dispatch, wrapping clock, zero sentinel, unsigned negative delay, stop/replacement/missing buffer, disabled control, pending restore, host gate, operand order and instruction progress. Existing 33 media assertions and 46 absolute cases also PASS.

Two fresh Engage replays identical. Fixture `Tools/Artifacts/CombatC2c/TraceFinal/engage-boundary.json` SHA-256 **5A0B84B19DD0A2FBD05BE1FEF6C62BC86FBF8697969AD1B156F57D136B215FC0**. All 732 corpus hashes pass. Authentic BTL loads channel 3 with resource 13364 (`0x3434`) at `0x3F58`, schedules `(3,0,400)` at `0x3F6C`, and executes BTANINIT. Both operations occur at virtual clock 136186 ms. The next unsupported opcode arrives before the deadline: channel 3 is loaded, silent, and still pending. This proves authentic scheduling, not authentic delayed playback after movie entry.

New stop: **BTL `0x236 @ 0x10D24`**, operands pointer 0, local B=43, immediate 0, pointer 1. Pointer producers are recorded in the trace; resolved movie resource/delay and complete loader contract remain C2d work. No guessed movie ID, duration or prepared decoder was inserted. RNG stays **2888055511 / 5158 draws**; no new damage. Mounted callback initialization and exchange effects remain open.

Unity **6000.5.8f1** rebuilt-player Audio/Forecast/Load PASS. Assembly SHA-256 **90733422F69540E36209AD1697D3A5E3CCF3C84C7874E471FCD12AAC5F7B1858**. Identity, logs and results: `Tools/Artifacts/CombatC2c/Player`. Audio probe uses previously reviewed TITLE hover resource `0x3443`, muted sources, no unknown voices: one decode, zero starts after load, exact 400 ms threshold, one playback start, no repeat. This tests actual Unity preparation/start, with a controlled numeric clock; it does not audition battle audio.

Forecast first published frame 596, all 18 texts, zero published StepLimit frames; immediate VM work 4.165 ms excluding composition. Forecast SHA-256 **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E**; cancel **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902**. Both match accepted C1f captures, so prior observations reused. RMB returns in one injected 16 ms frame. Four cached/full FIELD comparisons match; warm composition samples 12.5–16.2 ms. Samples are not a whole-machine performance guarantee.

Load restores 142371 inputs/144 acknowledgments at FIELD `0xC8 @ 0x5284`; v2 roundtrip and 4591-input backup PASS. Separate cancel/save regression fixture remains `E002C2042EE9B0E1461EEBA34E82100F22F82D7CD426C00C1410DEB79C60372C`. QUICKSAVE and backup hashes still match `CombatEngageBoundary.md`; installed/native reference saves untouched.

## Next actionable step

**C2d:** recover `0x236` movie loader/start, pointer-derived resource/delay, retained owner replacement and decoder/host timing before implementation. Review related movie entry/wait/stop contracts as one family. Independently prove Kamidori behavior; OpenMaidEngine remains a primer. Preserve complete first-frame publication and authored waits. Do not substitute a timer for a movie backend.

**Agent test:** native contract and resource provenance, focused lifecycle/evaluation/timing cases, deterministic Engage, targeted backend player proof when available, forecast/cancel/load regressions.

**User test — optional:** rebuilt player → Load Data → known leftward action → complete forecast → RMB back to map. Full battle/return remains unready and keeps its separate mandatory comparison gate.
