# C2f4a: retained movie clock selection and readiness failure — 2026-10-01

## Decision and status

Use the recovered native-shaped DirectShow graph as the **candidate clock/EOF backend** for the Windows port. Obtain current and stop through its real `IMediaPosition` interface; do not manufacture 997 ms from a fixture or replace it with the FFmpeg adapter's 758 ms. Native `00411A40` finishes when `current >= stop`; EC_COMPLETE remains diagnostic. Original process timing/pixels are still not proven by this reconstruction.

**Clock/lifecycle experiment PASS. Instant readiness FAIL. C2f4 remains open.** No shipping movie integration, VM opcode, combat effect or player build changes. `0x236` stays unsupported. This milestone identifies why simply connecting a prepared graph would reintroduce delay.

## Reproduction

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4/Native
& Tools/Automation/Validate-MovieLifecycleProbe.ps1
& Tools/Automation/Validate-MovieLifecycleProbe.ps1 -ImmediateActivation -ArtifactDirectory Tools/Artifacts/CombatC2f4/Immediate
& Tools/Automation/Validate-MovieGraphProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4/GraphRegression -NativeDirectory Tools/Artifacts/CombatC2f4/Native
& Tools/Automation/Validate-MovieSampleProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4/SampleRegression -NativeDirectory Tools/Artifacts/CombatC2f4/Native -Repeats 1
& Tools/Automation/Validate-MovieDecoder.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4/DecoderRegression
```

Exact VFS-derived fixture and pinned Microsoft dependencies remain those in [C2f3](CombatMovieDeliveredTiming.md). New own source: `movie_lifecycle_probe.h`; source identities include CPP and both headers, binaries and payload hash. The instrumented sink/taps time their own base Run calls without changing formats or timestamps. No sample-buffer access, image export, window, original process or installed-save access. Verify DirectSound volume **-10000 before Run/Pause**; preparation/playback remains silent.

Two processes per architecture per matrix, four retained epochs per process: **32 retained playback epochs**, plus eight silent preparation warmups. Each process hidden and limited to 60 seconds; each preparation/playback stage limited to five seconds. Numeric traces remain bounded. `Lifecycle/` holds the 100 ms paused-stability matrix; `Immediate/` removes that hold. `Initial/` preserves the first incorrect render-callback readiness predicate's timeout; `Initial2/` preserves the corrected decoded-delivery experiment without warmup.

`result.txt` reports numeric lifecycle validation. **`readiness-result.txt` and `readiness.json` report the distinct, failed activation gate.** A zero validator exit means its lifecycle assertions passed, not that integration readiness passed. Canonical first-frame and Unity readiness are explicitly false in that JSON.

## Observed owners and costs

| Check | Result |
|---|---|
| Graph metadata | Stop 0.9970056 seconds, queried from real graph |
| Paused readiness | One decoded sample delivered before Run; no DoRenderSample callback yet |
| Paused current | Stays at exact requested 0 or 0.25 seconds, including 100 ms hold |
| Completion owner | Native `current >= stop` predicate succeeds for every epoch |
| Retained restart | Same graph: Stop → seek zero → Run produces a fresh segment |
| Near-end seek | Actual queried stop minus native 0.001 seconds completes without guessed timer |
| Stop | Current remains at graph stop for this fixture; state becomes Stopped |
| Graph construction | Final matrix 47.11–84.53 ms |
| Preroll | Final matrix about 8.73–14.54 ms |
| Prepared zero-start Run | Final matrix 30.27–36.41 ms, with or without paused hold |
| Own sink/tap Run calls | About 0.01 ms or less in slow zero-start epochs |

The initial no-warmup x86 paused zero-start Run took **556.80 ms**. A silent Run/Stop immediately before preparation did not establish readiness. A full silent playback through queried stop, followed by rewind and preroll, still did not remove the first zero-start stall. Later 250 ms seek Run calls were fast; unprepared restarts were roughly 7–13 ms in the final matrices. These are workstation measurements, not source constants or universal deadlines.

Removing the deliberate 100 ms paused hold did not remove the stall. Own observers/base video sink do not account for its duration. Remaining platform filters, graph manager or clock/device path need focused attribution; the evidence **does not prove DirectSound alone is responsible**. Adding warmup or moving Run to another thread without validating onset/order would not establish native audiovisual parity.

Paused decoded delivery proves a sample exists upstream. It does **not** prove its pixels have reached the canonical texture: this numeric-only probe deliberately never reads sample buffers, and the renderer callback has not fired before Run. Do not label graph state Paused or a successful Prepare call as complete first-frame readiness. Microsoft also distinguishes completed and intermediate graph state transitions; the probe requires `GetState(0) == S_OK` and Paused plus delivery. [IMediaControl GetState](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-imediacontrol-getstate).

Sample regression now includes runs delivering all 22 video frames and 15 after seek, whereas C2f3 often delivered 20/14. Cadence, PCM totals, endpoints and graph metadata remain unchanged. This reinforces that delivered frame counts depend on scheduling and must not become fixed omissions. Twenty-four stopped graph constructions, six sample epochs and deterministic decoder/surface/seek/audio regressions PASS. Gameplay source unchanged; accepted C2f3 Engage/cancel/save traces remain the baseline. Quicksave and backup hashes rechecked unchanged.

## Required C2f4b work before entry

1. **Attribute and isolate activation work.** Measure remaining graph/filter/clock initialization on the owned fixture. Keep slow COM calls away from Unity's display thread. A worker can be considered only with measured ready-to-publish frame and audio onset/order; queuing alone must not disguise an added playback delay. No full-playback warmup enters shipping code on this evidence.
2. **Prove canonical readiness.** Prepare the exact first decoded frame and native top-left copy before action publication, including destination lifetime and dynamic invalidation. Prepared bytes/graph state alone are insufficient. Use existing game-owned Unity capture paths when this becomes integration work.
3. **Define preparation identity and cancellation.** VFS priority/source identity plus payload hash, destination dimensions/format and owner generation determine validity. A resource ID alone cannot survive overrides or a recreated surface. Cancel stale jobs before backend attachment; immutable source bytes outlive graph readers. Do not publish an old owner's delayed callback.
4. **Preserve native ownership.** `0x236` reuses retained movie owner; current synthetic `BindPreparedMovie` retires/replaces it and cannot simply become the entry implementation. Preserve native operand evaluation/error order, delayed start gate, loop/replacement/retirement, flag-dependent surface retention, volume and seek semantics. Distinguish prepared, pending, playing and retired states without fabricating waits.
5. **Save/replay and player gate.** Restore exact source/seek/scheduling owners, with no added RNG draws. Prove complete first display, changing frames, audio order, forecast/cancel/load and next honest Engage frontier before requesting the first battle comparison. Complete combat damage/rewards/return remain separate requirements.

**Next actionable step:** C2f4b — attribute blocking activation and prove a backend path with complete canonical first-frame readiness before movie-entry integration. **Agent test:** activation/onset bounds, canonical frame/lifetime, invalidation/cancellation, native clock/EOF and unchanged forecast/cancel/save/RNG; game-owned player evidence when integrated. **User test — optional:** current player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first rendered battle/return retains mandatory original comparison.

Subsequent [C2f4b](CombatMovieActivationAndCanonicalFrame.md) attributes candidate cost to DirectSound Run and proves cached 304×304 Unity target publication in 2.112 ms with exact prepared pixels. Combined audio/clock/canonical-bank integration remains gated; the readiness failure above is not erased by cached-picture success.
