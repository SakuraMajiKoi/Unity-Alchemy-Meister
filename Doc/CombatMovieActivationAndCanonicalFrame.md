# C2f4b: activation attribution and cached canonical frame — 2026-10-01

## Outcome

**Activation attribution and cached canonical target proof complete. Full retained movie integration remains open.** Diagnostic per-filter calls isolate DirectSound activation cost; cached authored 304×304 pixels publish to a Unity-owned target within the measured display budget. No movie VM opcode or combat damage is enabled.

This closes two concrete C2f4a questions: which platform filter can account for the stall, and whether a prepared native-sized frame can reach a GPU target without cold decoding/upload work on activation. It does not close synchronized audio, graph/decoder clock bridging, the actual canonical texture bank, save/replay ownership or first battle entry/return.

## Activation attribution

`Tools/Native/MovieGraphProbe/movie_activation_probe.h` constructs the same exact-fixture graph, verifies -10000 volume, seeks zero and pauses until graph state completes and one decoded sample is delivered. It queries the graph's reference clock and calls each filter's `Run` individually, timing each call, then stops and verifies all eight filters stopped. No COM hooking, executable patching, system registration, sample-buffer read, image export, window or original process.

**This deliberately perturbs graph activation order/state and is diagnostic, not native graph timing parity.** It supplements the prior normal IMediaControl::Run measurements; it does not replace them. Two processes per architecture:

| Filter | x86 repeat 0 / 1 | x64 repeat 0 / 1 |
|---|---:|---:|
| DirectSound renderer `79376820-07D0-11CF-A24D-0020AFD79767` | 51.36 / 40.21 ms | 47.63 / 37.22 ms |
| Other filters | ≤0.03 ms | ≤0.03 ms |

Thus DirectSound's Run path independently exhibits the large cost while other filters do not. This attributes the candidate activation bottleneck to that renderer path; its internal driver/clock/buffer cause and original SYS4433 timing are not recovered. Prior actual graph Run still fails the 16 ms readiness budget. Keep graph construction, synchronous audio activation and cold preparation off Unity's display thread. Queuing to a worker alone is not proof of timely audio onset or correct ordering.

Evidence: `Tools/Artifacts/CombatC2f4b/Activation/`; exact payload, dependency and source/header hashes retained through C2f4 tooling. Owned processes hidden, 60-second limit; preparation polling five-second limit. Only known ordinary combat fixture used, audio verified silent.

## Canonical target readiness

The opt-in `--combat-movie-decoder-probe` now accepts canonical dimensions and first-frame oracle hash. The harness obtains dimensions from authentic entry fixture `movieEntry.texture`, not a hard-coded player size: surface 43, **304×304**. VFS supplies the exact resource/hash. The unchanged FFmpeg decoder produces top-down 368×368 RGBA; the native-reviewed `Sys4MovieSurfaceCopy.CopyRgb24` clips top-left without scaling and writes opaque alpha.

Preparation decodes/copies three frames and initializes GPU resources before simulated activation. Activation uses cached pixels only: flip for Unity upload, LoadRawTextureData/Apply, Graphics.Blit, then GPU readback. Readback is flipped back to canonical top-down RGBA and compared byte-for-byte by SHA-256 against each prepared frame. First prepared frame also matches the independent headless native-layout copy oracle.

| Frame | Decoder PTS | Activation → Blit | Activation → completed readback |
|---|---:|---:|---:|
| 0 | 0 ms | 0.666 ms | 2.112 ms |
| 1 | 34 ms | 0.861 ms | 1.857 ms |
| 2 | 67 ms | 0.344 ms | 1.280 ms |

All GPU pixel comparisons exact; all three frames distinct. First canonical RGBA SHA-256: `AB785BD3F44379F4F7FD832C4B2F9874271FCD70A0E67DF46255B3D93B8E0202`. First PNG: `FD5447627C9D6B3598E295C79A76C2E0C207310B96708C7E11F420C4CC0006FC`. Hash checked before viewing; observed ordinary orange particles on black. Subsequent frame differences proved numerically. Accepted forecast/cancel image hashes unchanged and not reopened.

Preparation took **66.945 ms** in this run. This cost remains outside activation and must be scheduled before a real action becomes publishable. The probe does not establish preparation coverage for all movie resources or cold Engage behavior. No hidden authored wait, real-time movie scheduling or audio added. The 16 ms threshold is the existing injected display-frame acceptance budget, not a native movie duration constant.

**Scope is a Unity-owned RenderTexture of the correct retained dimensions, not yet the VM canonical surface bank or composed battle layer.** All three updates run within the research coroutine; PTS values are recorded but are not used to claim playback cadence. Do not mistake these target captures for a playable battle or native pixel/color parity: decoder color output itself remains a separate comparison gate.

## Defect repaired

First Unity build exposed the existing surface-copy helper's malformed `.meta`: its GUID had 33 hexadecimal characters, so Unity ignored the source despite headless tests passing. Corrected to valid 32-character GUID; the helper now imports and the player builds. Failed build log retained under `CombatC2f4b/InitialBuild`. Production gameplay behavior unchanged; test-only canonical probe and valid helper import are included in the rebuilt assembly.

## Reproduction and regression

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4b/Native
& Tools/Automation/Validate-MovieActivationProbe.ps1
& Tools/Automation/Validate-MovieDecoder.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4b/DecoderRegression
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalMovieProbe -PlayerModes Decoder,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4b/DecoderRegression/canonical-copy.json -ArtifactDirectory Tools/Artifacts/CombatC2f4b
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4b/Regression
```

Unity version verified **6000.5.8f1**. Final Assembly-CSharp SHA-256 `CF0A5FE766708A511CC968F5336A1E7867EFD49C34331ADFD0EB55E51457B807`. Player results/captures/provenance under `CombatC2f4b/Player`; numeric profile and source identity under `Activation`; metadata and decoder regressions under their named directories.

PASS: four activation profiles, all 24 stopped graph constructions, deterministic decode/surface-copy/seek/audio, media/delayed-channel/absolute cases, repeated authentic Engage/cancel/save and 732 source hashes. Built-player cached canonical target, atomic forecast, one injected 16 ms RMB release and load/backup PASS. Forecast hash `4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E`, cancel `ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902`. Quicksave `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C` unchanged. Engage remains unsupported `0x236@0x10D24`; damage and RNG unchanged. No new opcode coverage claimed.

## Next integration gate

C2f4c must deliver retained backend ownership with pre-action preparation and nonblocking display-thread publication, preserving actual graph current/stop, audio onset/order, canonical texture lifetime/invalidation, native reused movie owners, pending start/loop/retirement and replay. Measure activation acknowledgement and audio/clock readiness explicitly; never conceal an added onset delay behind an immediate cached picture. Keep `0x236` unsupported until that combined readiness passes.

**Next actionable step:** C2f4c — implement/test retained backend preparation and canonical frame ownership with native clock/audio synchronization before movie opcode wiring. **Agent test:** source/generation invalidation, cancellation/retirement, real activation/onset/current/stop, complete composed first frame and forecast/cancel/load/RNG; owned player evidence. **User test — optional:** rebuilt player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first rendered battle/return retains mandatory original comparison.
