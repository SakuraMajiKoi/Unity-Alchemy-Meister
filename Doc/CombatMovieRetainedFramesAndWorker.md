# C2f4c foundations: retained frames and owned clock worker — 2026-10-01

## Status

Retained preparation/frame-data foundation and owned COM-worker experiment **PASS**. Combined audio/clock/canonical-bank integration remains **OPEN**. No movie VM entry, combat damage, native-compatible save state or played battle added. Opcode `0x236` remains unsupported. The worker removes expensive COM calls from the test host thread; it does not remove the platform's media startup cost or establish audio onset parity.

## Retained frame data

`Sys4PreparedMovieFrames` is a pure C# preparation service with no Unity API, audio or fabricated clock. PrepareAsync snapshots source bytes before queuing, checks payload SHA-256, owns/disposes its decoder on the worker, decodes the complete bounded sequence and copies native-reviewed top-left opaque RGBA frames. Caller supplies explicit frame/memory budgets; the research fixture uses 32 frames and 16 MiB retained pixels. These are test limits, not authored limits. Destinations outside decoded bounds are rejected; masked/native alternate formats remain unsupported.

Identity includes opaque effective source identity, payload hash, resource ID, surface ID, surface generation and dimensions. Generation belongs to the caller's target lifetime, not an invented native save field. Publishing requires a matching current identity in CopyPixels; a stale owner cannot copy. Frames stay private; caller buffer mutation cannot change retained pixels. Cancellation is checked before launch, during decoding and before completion. Native decoder lifetime is disposed on success/failure/cancellation. This is retained data, not a global cache eviction policy or VM movie owner.

Independent exact-fixture proof passes:

- 22 frames, monotonic decoder timestamps, first canonical hash equals prior native-layout copy oracle.
- Caller source mutation after queueing does not alter decoder input; output-buffer mutation does not alter retained frames.
- Changed source identity, generation or dimensions fails matching; stale generation fails publication itself.
- Pre-cancelled request, frame-budget exhaustion and mismatched payload fail explicitly.

Evidence: `Final/DecoderRegression/prepared-frames.json`. Decoder timestamps retain their explicit name and are **not graph current/stop times**.

## Owned graph worker

`movie_worker_probe.h` creates the exact native-shaped graph and COM apartment on one owned worker. All graph construction, preroll, Run, current/stop queries, Stop, detach and COM destruction remain there. The host submits atomic commands and reads atomic snapshots. Input bytes outlive joined retirement. Volume verified -10000 before Pause and Run; no sample buffers, images, voice audition, desktop input/window or original process.

Two processes per architecture for playback and pre-start cancellation: eight runs total. Four playback runs reach the actual native current>=stop predicate, stop/detach and join. Four pre-start cancellations invoke Run zero times and retire at current zero. Real stop is always queried 0.9970056 seconds. Host submit maximum **0.000500 ms**, snapshot-read maximum **0.001200 ms**. Worker Run still takes **99.812–249.483 ms** in this cold experiment. Hundreds of host polls complete during each playback. These are workstation measurements, not native durations or guaranteed cross-machine latency.

The mailbox is deliberately a one-owner research seam, not a shipping multi-owner ABI. Rate, seek, loop, replacement, cancellation during active playback, generation-coherent snapshots and save/replay integration need further proof. The C2f4a lifecycle matrix remains separate evidence for stop/seek/restart.

**During phase Starting, Run blocks the only COM worker and current/stop snapshots are not refreshed.** They cannot drive synchronized changing frames in that interval. A cached immediate picture plus responsive host is insufficient: actual device/sample onset and a trustworthy running timeline must be measured before wiring entry. No timer extrapolation, guessed 100 ms hold or fictional audio readiness is introduced.

## Unity proof

New opt-in retained preparation probe queues complete frame preparation and yields while pending; one display frame proceeds during this fixture's job. Publication rechecks source/surface identity, copies the first three immutable frames and warms GPU resources outside activation. Final 6000.5.8f1 player:

| Frame | Activation → Blit | Activation → exact GPU readback |
|---|---:|---:|
| 0 | 0.450 ms | 1.125 ms |
| 1 | 0.429 ms | 1.072 ms |
| 2 | 0.210 ms | 0.962 ms |

All 304×304 pixels equal prepared bytes, including the independent first-frame oracle. PNG hashes match C2f4b exactly, so images were not reopened. GPU setup/caller preparation stage takes 22.065 ms after the background frame job; it remains outside activation. This is a game-owned target proof, not the VM canonical bank, full composed battle, playback cadence, audio or worker-to-Unity interop.

Final player assembly SHA-256 `EF513ACABB42235539614F33CC09D89DD2C350671EB19626D7FB5C6423B77B06`. Artifacts under `Tools/Artifacts/CombatC2f4c/Final/Player`; initial stage retained under `Player`. Forecast first publication and one injected 16 ms RMB release PASS; load/backup PASS. Forecast/cancel hashes remain `4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E` / `ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902`.

## Reproduction and regression

```powershell
dotnet build Tools/Probes/MovieDecoderProbe -v quiet
& Tools/Automation/Validate-MovieDecoder.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4c/Final/DecoderRegression
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4c/Native
& Tools/Automation/Validate-MovieWorkerProbe.ps1
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalMovieProbe -RetainedMovieProbe -PlayerModes Decoder,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4c/Final/DecoderRegression/canonical-copy.json -ArtifactDirectory Tools/Artifacts/CombatC2f4c/Final
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4c/Final/Regression
```

PASS: 24 stopped metadata graphs, decoder/surface/seek/audio and retained identity/failure tests, worker activation/cancellation/retirement, 33 media/30 delayed-channel/46 absolute cases, repeated Engage/cancel/save and 732 source hashes, final player retained target/forecast/cancel/load. Existing unrelated nullable warning in Sys4RenderState unchanged. Quicksave/backup hashes remain `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` / `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`; damage/RNG unchanged. No movie opcode coverage claim. Full C2f4 combined readiness remains open.

**Next actionable step:** C2f4d — measure device/sample onset and authoritative timeline during blocked Run, then prove synchronized canonical frame publication before movie entry. **Agent test:** onset/current freshness, frame/audio order, generation/retirement and replay, composed first frame plus forecast/cancel/save/RNG; game-owned player evidence. **User test — optional:** rebuilt player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first rendered battle/return retains mandatory original comparison.
