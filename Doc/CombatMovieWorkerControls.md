# Owned movie worker query, seek, rate and loop controls

2026-10-03 — C2f4e8. Numeric worker command foundation. Live frame bridge/VM controls remain separate integration gate.

## Native contracts reviewed first

Pinned SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`.

- New read-only `CombatC2f4e8/NativeContract/function-004228a0.txt`: rate opcode 0x246 evaluates slot then signed percent only if owner exists, converts percent / **100.0**, calls IMediaPosition put_Rate at +38 and **ignores HRESULT**.
- Existing `CombatC2d/NativeQueries/function-00422830.txt`: seek opcode 0x245 likewise short-circuits absent owner; signed milliseconds / **1000.0**, put_CurrentPosition +20, **ignores HRESULT**. It does not Stop/Run implicitly.
- New current/stop handlers `0042B3E0`, `0042B460`: native get_CurrentPosition/get_StopTime, multiply seconds by **1000.0** then CRT integer conversion; -1 for absent movie. Disassembly multiply remains decisive. This milestone returns precise backend seconds; it does not implement exceptional query/CRT overflow semantics or wire these opcodes.
- Native 00468A10 captures current before Stop and clears playing/status. Helper 00407BC0 seeks seconds directly. Main loop **00411DD3–00411DF5** performs EOF loop **Stop → seek 0 → Run(flags 1)**. Restart resets retained flags to **1**, rather than preserving all earlier bits. Nonloop deletion remains separate.

## Implementation and scope

New `movie_control_queue.h` defines bounded request/reply transport inside owned research process. `MovieWorkerProbe.controls` opts into `controlledWorkerLifetime`; existing bridge/worker path stays unchanged when absent. New `movie_controls_probe.h` / `--controls` is a numeric host driver.

All graph construction, preparation, Query/Seek/Rate/Run/Stop and retirement execute on one owned MTA worker. Host submits requests quickly, polls results and joins only its child. Replies carry request ID, source generation, worker thread, completed HRESULTs, current/stop/rate values and operation order. Atomic Starting snapshots are not presented as fresh query replies. Stale generation returns E_INVALIDARG before any COM operation. Queue bounds and polling intervals are research limits, never VM waits/cache policy.

Seek uses signed milliseconds /1000; rate signed percent /100. Requests preserve backend HRESULT; rejected requests do not become accepted backend state. Stop captures current first. Dedicated EOF restart command validates current>=stop before Stop/Seek0/Run(flags1). It is a host-issued replay of the native loop branch, **not automatic loop scheduling in Unity**. Research command fails explicitly if an operation fails; original loop helper ignores several HRESULTs, so exceptional restart parity remains gated.

Every Run re-verifies -10000 audio attenuation. Numeric sample metadata only; no frame buffers, images, audio audition, unknown assets, game process or original saves. Worker owns the graph for all commands; no graph replacement.

## Results

`Tools/Artifacts/CombatC2f4e8/Controls`: x86/x64 × two repeats, **68 ordered replies** (17 per run; 16 fresh replies plus one stale-generation rejection), PASS.

- Worker thread differs from host and remains identical across all commands.
- Paused seek **250 ms → 0.25 s**; fresh stop **0.9970056 s**. Seeking performs no implicit Stop/Run.
- Rates **200/50/100 → 2.0/0.5/1.0**, S_OK. **0 and -100 return E_INVALIDARG (-2147024809), preserving prior backend rate 2.0**, in all four traces. Native ignores HRESULT, so these failures are not script errors. Existing managed `Sys4MovieRecord.PlaybackRate` records requested target, not a verified backend get_Rate result; future integration must keep those meanings separate.
- Early loop request returns research E_PENDING, without Stop/Seek/Run. Stale seek has empty COM order and E_INVALIDARG.
- Live Stop captures nonzero current before Stop. Fresh completed queries detect both first playback and restarted EOF.
- Loop order trace: current, stop, captured current, Stop, seek0, Run, fresh current, stop, get-rate. Retained flags **3 → 1**. Three Run calls total; retirement joins in phase5.
- Host submission maxima: x86 **0.0016 / 0.0011 ms**; x64 **0.0017 / 0.0009 ms**. Worker operation maxima **16.629 / 16.486 / 15.986 / 13.779 ms**. Some rate operations exceed one frame. Submission speed does **not** prove complete next-frame seek/rate pixels or synchronous VM query parity; never await worker on display thread or hide delayed picture publication.

This is command/metadata proof, not seek/loop pixel, audio timing or original-process comparison. Existing frame protocol assumes monotonic timestamps; seek/loop resets require new playback epochs before integration. Source generation alone cannot distinguish two playback passes of same source.

## Build/regressions

Research binaries under `CombatC2f4e8/Native`, SDK 10.0.26100.0 and pinned Microsoft MIT source commit `434f6002bdf9cf9829406c3ff2b33387982d6168`; queue/controls headers added to build identity.

- x86 SHA-256 **6F7529ABD57810A1F733640180E037C5026CC6F6E280BE3A78C6A6DA53B5DCBB**.
- x64 SHA-256 **202D3C17D675B0774317B16B22FA4D2C0FA37520B5AF40C206D421DB371DCF61**.
- New x86 binary passes live bridge first/changing bytes, fresh native EOF, generation rejection, prepared/blocked-Run cancellation and joined retirement. Existing **40 lifecycle + 28 owner/pixel assertions PASS**, under `Headless`.
- Decoder path/PE machine/version/hash provenance verified. Actual x86 SysWOW64 quartz 10.0.26100.8972 and x64 System32 quartz 10.0.26100.8875 are unchanged from C2f4e7. These are workstation-specific backend observations.
- Unity source/player unchanged: assembly **62FC6C90B8945ED382EF8AF71A023F8E5614D366A84BD738AAA3935D1E1C655B**; no new Unity runtime test claimed. Prior first-picture 4.436 ms, forecast 5.348 ms and one-frame RMB/load evidence belongs to that same binary.
- QUICKSAVE `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C` unchanged. No VM/RNG/damage/opcode coverage changes. No failed control build or runtime retry.

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Native
& Tools/Automation/Validate-MovieControlsProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Controls
& Tools/Automation/Read-MovieDecoderProvenance.ps1 -CaptureDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Controls
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e8/Reproduction/Headless
```

## Next gate

C2f4e9: integrate worker replies and commands into opt-in live bridge with distinct playback epochs for seek/restart. Reject old-pass frames/results, re-establish complete first-picture readiness, preserve native graph ownership and verify canonical seek/loop frames in isolated Unity player. Fresh native query ordering cannot be replaced by cached snapshots merely for speed. Active reload/resource failures, audio/generic readiness and actual BTL remain further gates; 0x236 still unsupported and prepared Unity coordinator still rejects loop scheduling until integration closes.

**Next actionable step:** C2f4e9 bridge controls and playback epochs. **Agent test:** fresh correlated replies, stale source/pass rejection, seek/restart pictures and canonical first-frame timing, cancel/retire and exact-player forecast/load/save/RNG regressions. **User test — optional:** unchanged port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. First playable battle/return retains mandatory original comparison.
