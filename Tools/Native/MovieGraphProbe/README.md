# DirectShow movie graph research probe

Runtime KMB3 now uses a dedicated blocking input thread and notifications for rendered frames, control replies and completed position observations. Its output owner has no polling sleep. Graph COM remains on its own worker; playback clocks and media timestamps are unchanged. Shutdown cancels and joins only owned input/graph threads, with a ten-second operational cleanup guard. Existing KMB1/KMB2 research modes keep their earlier polling contracts. The generic transport probe also exercises invalid-source graph failure while stdin remains open.

Own DirectShow helper and research executable. Unity packages the x86 build for `--bridge-runtime`: persistent immutable MPEG sources, actual preroll/render callback buffers, correlated native controls/queries, persistent audio gain and joined retirement. Runtime preparation is muted; production gain follows recovered movie policy. `--bridge-runtime-system` is diagnostic only; production retains default graph clock. No original executable/code or assets are packaged. See `Doc/CombatAnimatedRuntime.md` for first-battle scope and remaining parity gates.

Other modes retain their research contracts below. Uses public Microsoft DirectShow Async Reader sample interfaces plus Windows SDK base classes. Default mode keeps graphs stopped and rejects samples. Optional `--samples` runs one exact fixture, observing only sample times, sizes, flags, segments and clock/events; PCM passes unchanged to DirectSound muted at -10000. Numeric taps preserve connected formats and graph clock; reconstruction does not prove original process timing or pixels.

Dependency: Microsoft Windows-classic-samples, MIT license, commit `434f6002bdf9cf9829406c3ff2b33387982d6168`. Downloaded headers/async sources remain under ignored `Tools/Artifacts/CombatC2f2/Dependencies/Microsoft`; each verified against pinned Git blob identity and recorded SHA-256. License retained there and beside compiled probes. Source is Microsoft sample code, not proprietary game code. No COM registration or system component installation.

Build with installed Visual C++ x86/x64 and Windows SDK **10.0.26100.0**. `/Zc:wchar_t-` matches the SDK strmbase ABI; legacy_stdio_definitions supplies its old CRT imports. Compiler process hidden and bounded to 180 seconds; probe process hidden and bounded to 60 seconds. Run from workspace root:

```powershell
& Tools/Automation/Get-MovieGraphProbeSources.ps1
& Tools/Automation/Build-MovieGraphProbe.ps1
& Tools/Automation/Validate-MovieGraphProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f2/GraphFinal
```

Validation accepts only exact current VFS-derived private MPEG fixture hash. Synthetic variants change pack mux-rate fields in owned memory only. No changed payload is written or played. Repeated topology, dimensions, source equivalence, stopped seeks, zero samples, rate-sensitive duration and encoded-span floor are checked. See `Doc/CombatMovieGraphMetadata.md` for results and limits; this is a reconstructed platform graph, not original SYS4433 execution.

Silent delivered-sample validation:

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f3/Native
& Tools/Automation/Validate-MovieSampleProbe.ps1
```

Three owned processes per architecture, each with start/seek-250-ms/restart runs. Bounds: 4096 numeric records per stream, 64 segments, five seconds per run, 60 seconds per process. Tests preserve observed frame dropping rather than requiring all FFmpeg frames to reach the platform decoder output. Source identity records both probe CPP and sample header. See `Doc/CombatMovieDeliveredTiming.md`.

Retained readiness experiment: `Validate-MovieLifecycleProbe.ps1`, built to `Tools/Artifacts/CombatC2f4/Native`. `--lifecycle` uses muted warmup, rewind, preroll and paused stability; `--lifecycle-immediate` removes the paused hold. Both exercise current/stop completion, retained restart, native stop-minus-0.001 seek and stop/detach. All modes remain numeric-only. Source identity also records lifecycle header. **Read `readiness-result.txt` separately from lifecycle `result.txt`: readiness fails even when lifecycle assertions pass.** No shipping backend or first-frame parity claim. See `Doc/CombatMovieRetainedReadiness.md`.

Activation diagnostic: `--activation` calls individual filters' Run methods after muted preroll, using the actual reference clock, and verifies all filters stopped. This is a deliberate graph-order perturbation, not native timing parity. `Validate-MovieActivationProbe.ps1` records x86/x64 results and source identity; activation header is also hashed. No hooking or sample-buffer access. See `Doc/CombatMovieActivationAndCanonicalFrame.md` for attribution and separate Unity cached-target evidence.

Owned-worker experiment: `--worker` / `--worker-cancel`, validated by `Validate-MovieWorkerProbe.ps1`. Graph COM lifetime remains on its worker; host uses atomic commands/snapshots. Run stays muted and can block the worker while the host stays responsive. Starting-phase snapshots are stale until Run returns; this is not synchronized Unity integration or audio-onset proof. Worker header identity retained. See `Doc/CombatMovieRetainedFramesAndWorker.md`.

`--worker-onset` adds a retained MTA position observer plus first-render metadata wall time/sample timestamp. Current queries can block behind Run despite a second thread. This remains numeric-only and does not measure physical audible onset. Use `Validate-MovieWorkerProbe.ps1 -ObserveOnset`; see `Doc/CombatMovieRunTimeline.md`.

Explicit `--frames <owned-output-directory> <authored-width> <authored-height>` enables actual RGB24 buffer copies for the known ordinary combat fixture only. Invoke through `Validate-MovieFrameCapture.ps1`, which verifies exact MVB010 payload hash and numeric entry fixture before launching. Existing modes remain buffer-free; all modes stay muted. Captured samples are copied into private opaque top-down RGBA, capped at 64 pictures per stream; no COM sample pointer survives a callback. Preroll is exported before Run; delivered/rendered copies are exported after Stop. Private payload artifacts remain ignored, never redistributed. See `Doc/CombatMovieNativePixels.md`: first pixels repeat per architecture but x86/x64 differ; FFmpeg does not match either. This is research capture, not a shipping backend or live Unity callback bridge.

`--yuv-frames` / harness `-Format YUY2` forces a diagnostic packed YUV decoder output. Copies transport rows without RGB conversion; this changes output negotiation and is not the original renderer contract. Topology includes subtype/BITMAPINFO dimensions; loaded quartz/MPEG module paths are recorded. `Read-MovieDecoderProvenance.ps1` resolves x86 System32 redirection to SysWOW64 and verifies PE machine before hashing/version inspection. Separate luma/chroma comparisons identify discrepancies before RGB; no pixel correction guessed. RGB capture emits a three-callback upload manifest for opt-in Unity replay, preserving native 100-ns timestamps. See `Doc/CombatMovieDecoderStageAndUpload.md`.

`--bridge <width> <height> <positive-generation>` is an x86-only owned binary-pipe research mode. Source length and immutable bytes arrive over stdin; subsequent one-byte commands request Start/Retire. The managed client verifies the known ordinary payload hash before launching. An owned MTA worker builds/prerolls/runs/queries/stops the graph; a separate transport thread sends retained preroll, actual rendered callback copies and numeric snapshots. Decoder callbacks never write a pipe. Protocol KMB1 has explicit little-endian field widths, length/generation/sequence checks and joined retirement; it is our research ABI, not native game semantics. All playback remains muted. Use `Validate-MovieBridgeProbe.ps1` and the opt-in Unity `Bridge` driver; see `Doc/CombatMovieLiveBridge.md`. No shipping service, generic movie coverage, canonical-bank ownership or movie opcode parity claimed.
