# C2i3 — isolate movie activation cost

## Plan — 2026-10-03

Instrument the owned research worker's existing control path. Measure mute check, IMediaControl::Run, completed current/stop/rate queries and aggregate request duration separately. Keep KMB2 reply ABI and shipping source unchanged. Add an isolated numeric phase mode that uses the same queue/worker and approved muted MVB010 fixture; retain timestamps, HRESULTs, fresh reply IDs/pass, first delivered/rendered sample timing and graph-state observation. State observation follows completed reply and must not be folded into Run cost. No direct per-filter Run or altered graph clock in the baseline.

Use two owned x86 processes with three prepared activation epochs each. Renew via explicit research Stop/Seek/Pause, reject old passes, verify exact first-picture bytes and stop duration, mute, EOF and joined retirement. Re-run existing bridge readiness/cancellation against the instrumented binary; compare exact source/build identity. No original process, AppData, unknown content or audio audition. Compiler180s and each worker60s bounded; readiness/EOF polls bounded5s.

Review pinned native Run/initialization/loader contracts and public DirectShow timing contracts. Native code establishes call order, not measured original-process timing. Separate audio delivery metadata from audible onset. If Run itself remains slow, report the gate honestly; do not add a gameplay wait or deploy speculative audio/clock changes.

**Agent test:** phase accounting, fresh correlated replies, two-process exact pixels/clock/mute/EOF, zero preparatory Run, cancellation/pass/retirement and existing forecast/load/save/RNG proofs. **User test — optional:** launch `Ported Game/Build/KamidoriPort.exe` → Load Data → known leftward action; complete forecast immediately and right-click returns immediately. First playable battle entry/return still requires original comparison.

## Outcome

**Phase attribution complete; instant activation gate FAIL.** Six final x86 trials prove that `IMediaControl::Run` itself dominates completed request time. Follow-up metadata queries are not the cause. Reusing the graph does not remove this cost. No movie opcode, shipping source, platform clock or gain policy was changed.

Final evidence: `Tools/Artifacts/CombatC2i3/Verified/FinalVerifiedPhases/{summary.json,activation-gate.json,process-*/phases.json}`. Each process has three epochs, exact prepared first-picture hash `29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B`, stopped duration 0.9970056 seconds, confirmed mute -10000, fresh correlated request IDs/passes, running-state observation, EOF and joined retirement. Epoch0 is a fresh graph; epochs1/2 explicitly research Stop/Seek/Pause, not native reload. Fresh processes do not prove OS-cache coldness.

| Process / epoch | COM Run ms | Completed current+stop+rate ms | First rendered callback from Run ms |
|---|---:|---:|---:|
| 0 / 0 | 234.6485 | 0.0117 | 234.6546 |
| 0 / 1 | 91.2760 | 0.0127 | 91.2955 |
| 0 / 2 | 95.3593 | 0.0115 | 95.3800 |
| 1 / 0 | 98.6564 | 0.0118 | 98.6567 |
| 1 / 1 | 88.8720 | 0.0112 | 88.8992 |
| 1 / 2 | 93.6035 | 0.0110 | 93.6102 |

All six isolated Run calls exceed the existing16-ms injected display budget. First render callback occurs within0.028 ms of Run return in this final matrix; first sample timestamp remains -55 ticks. Mute queries cost0.006–0.599 ms, post-reply nonblocking GetState observations0.005–0.010 ms, phase-accounting remainder0.002–0.005 ms. Do not use these workstation measurements as native constants or mistake immediate cached-picture publication for timely activation/audio.

Audio metadata is cumulative across epochs, with an explicit `audioEpochStart` index delimiting each epoch. Each epoch delivers nine PCM samples; first delivery occurs5.638–11.470 ms before Run. Some epochs finish all delivery during preroll; `firstSubsequentAudioFromRunMs=null` records the absence of later delivery instead of inventing onset. Samples describe arrival before the audio renderer; they do not measure the device or sound heard. No audio bytes were exported or auditioned.

## Native and public contracts

Pinned SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`: `CombatC2d/NativeLifecycle/function-004689c0.txt` establishes a single control-interface vtable+0x1C Run call, followed by retained flags, playing/loop and destination-status assignments. It does not add current/stop/rate queries or a GetState wait. It does not branch on Run HRESULT; research HRESULT checks remain explicit diagnostics, not a recovered native failure policy. C2i2 constructor/initializer/loader evidence still establishes per-owner graph creation/source rendering. Original-process timing remains unmeasured.

[Microsoft IMediaControl::Run](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-imediacontrol-run) distinguishes completed transition (`S_OK`) from an incomplete successful transition (`S_FALSE`). [Microsoft clock model](https://learn.microsoft.com/en-us/windows/win32/directshow/clock-times) distinguishes reference time from stream time and describes graph-managed future start scheduling. Neither contract guarantees a16-ms Run bound. No timeout wait, direct per-filter Run or SetSyncSource change was introduced into the measured baseline.

Earlier [C2f4b activation attribution](CombatMovieActivationAndCanonicalFrame.md) already found a costly DirectSound filter Run through a deliberately perturbed per-filter diagnostic. C2i3 adds normal queued graph phase attribution and warm reuse evidence; it does not rediscover a new internal DirectSound cause. Its driver/buffer/clock implementation and original timing remain unknown. Earlier [C2f4d](CombatMovieRunTimeline.md) also demonstrated queries blocked during Run; the present fast post-return queries are consistent with that result.

## Implementation and retained failures

Research `MovieControlReply` gains phase timestamps without changing serialized KMB2 fields. Existing worker measures mute, Run and each completed post-query separately. Research command10 observes GetState(0) only after correlated Run completion. New `movie_phase_probe.h` drives the same queue and byte-backed graph; first pictures are written only from the approved retained fixture for hash verification. `Validate-MoviePhaseProbe.ps1` checks payload/executable identity, six replies, phase accounting, exact pictures, clock/state/mute and retirement. Compiler emits x86/x64; only x86 is the accepted phase baseline. No Unity bridge API or production codec was changed.

Initial phase proof incorrectly demanded a new audio delivery after every Run; short-clip preroll can deliver all samples, so final output distinguishes per-epoch first delivery from nullable subsequent delivery. Next proof exhausted the existing bounded reply queue by polling EOF with repeated requests. Final code polls the atomic worker phase only as a hint, then requires one fresh correlated current/stop reply for EOF. It does not enlarge queues or claim atomic diagnostics are fresh query replies. First audio timestamps are indexed per epoch rather than pointing at a previous playback. Failed outputs remain under `Verified/Phases` and `Verified/FinalPhases`; intermediate corrected evidence remains under `Verified/CompletedPhases`.

Final native executables: x86 SHA-256 `1E6C3BDDC746E61A8C33E495F08DF06B6F7E8D5436089014B894F5BB29B18BC2`, x64 `6AEAB23FED1AAC3CD009AA2F91CD81BADE055AE57CD0230C17AD3C276D47738C`. `FinalVerifiedNative/source-identity.json` pins all research headers, including the new phase header, compiler/SDK/Microsoft dependency and libraries.

## Regression and reproduction

Final instrumented KMB2 bridge readiness/cancellation49 checks PASS at `Verified/FinalVerifiedBridge`; its activation budget independently remains false. Existing Engage/cancel46 absolute cases,732 source hashes, repeated replay/checkpoint and pointer/timeline contracts PASS at `Verified/Regression`. Engage fixture remains `32BD6D013A3D219703DAF83293B6C6B540F686DC6432DE2EA9DC671A62A2E16A`; cancel `EAB92D98AEAE482A23BB17E49753FDD0E74E0A0CD44AE25CEE5EB833C24575B5`.

Exact accepted Unity6000.5.8f1 player reused, assembly `80E4F1E0BDC2FEAF784D3DB2E3FC359C6B86457149A27AE413DE8A7F9426C790`: `Verified/Unity/Player` forecast4.549 ms/18 populated text commands/zero StepLimit, unchanged forecast/cancel pixels, one16-ms RMB release, FIELD clock replay/load/v2 backup PASS. No new build claimed. QUICKSAVE `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C` unchanged; actor/target/RNG/draws unchanged. No original execution, AppData access, image reopening or unknown content/audio audition.

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2i3/RecheckNative
& Tools/Automation/Validate-MoviePhaseProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2i3/RecheckNative -ArtifactDirectory Tools/Artifacts/CombatC2i3/RecheckPhases
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -Readiness -NativeDirectory Tools/Artifacts/CombatC2i3/RecheckNative -EntryFixture Tools/Artifacts/CombatC2h3/Verified/Regression/TraceFinal/engage-boundary.json -ArtifactDirectory Tools/Artifacts/CombatC2i3/RecheckBridge
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2i3/RecheckRegression
```

Owned compiler180s/worker60s wrappers; phase readiness/reply/EOF checks5s; existing worker lifetime15s. Reference inputs immutable. Generic preparation/selector ownership, audio configuration/sync, native errors/reload/seek/loop/full timed interruptions, actual BTL/exchange/return remain gates;0x236/23F unsupported. No opcode/effect ledger regeneration. Native saves remain deferred; fullscreen/window fit/resolution backlog retained.

**Next actionable step:** C2i4 — document movie-audio sink/clock requirements before implementation, then build an isolated muted alternative-sink experiment to test whether DirectSound activation can be removed while preserving source PCM, native duration/query, sample timestamps and prepared-picture ownership. Compare reference-clock selection, gain semantics and activation/EOF traces; no production adoption until differences are explained. **Agent test:** exact approved fixture, bounded phase comparison, PCM metadata/clock/frame/EOF and stale-owner/cancellation proofs plus existing regressions. **User test — optional:** launch `Ported Game/Build/KamidoriPort.exe` → Load Data → known leftward action; complete instant forecast and instant right-click return. First audible/playable battle entry/return requires mandatory original comparison.
