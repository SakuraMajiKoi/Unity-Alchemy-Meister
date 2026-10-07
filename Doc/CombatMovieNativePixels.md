# C2f4e1 — native preroll and callback pixels

Date: 2026-10-03. **Capture contract PASS; complete C2f4 readiness remains OPEN.** New pixel evidence blocks accepting the current decoder as a visual parity backend.

## Scope and provenance

Read only the already approved ordinary combat movie, effective VFS resource `0x346B` / `MVB010.MPG`, SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`. The private source comes from the existing C2e fixture, not a new extraction or reference-directory mutation. Harness verifies the hash before any decoding. Surface dimensions come from `CombatC2d/Final/TraceFinal/engage-boundary.json`: canonical surface 43, 304×304; native source transport 368×368 RGB24.

The explicit research `--frames` mode reads `IMediaSample::GetPointer` only in video capture callbacks. Previous numeric modes attach no capture object and retain zero buffer reads. Audio remains metadata-only and passes unchanged to DirectSound at verified volume -10000. No audition, unknown resource, original process, window, desktop input/capture, installed save access, codec installation or shipping Unity change.

`MovieFrameCapture` validates RGB24/VideoInfo, positive-height uncompressed 24-bit DIB and source bounds. It copies the native 00468230 contract: aligned source stride, bottom-up BGR to opaque top-down RGBA, top-left clipping, no scaling. Copies own their storage; no source sample pointer survives a callback. Research bounds are explicit: 64 samples per capture stream, dimensions ≤4096, five-second preparation/completion and 60-second owned-process cap. These are probe bounds, never game constants.

## Measured results

Four final processes, two each x86/x64, under `Tools/Artifacts/CombatC2f4e/FinalProof/Frames`; compiled identity under `CombatC2f4e/Verified/Native`. Earlier passing matrix under `Verified/Frames` retained separately.

- All graphs provide one complete decoded frame while Paused, before Run. Renderer has zero completed render callbacks at that point. Thus actual first decoded pixels can be retained before activation without inventing a rendered event.
- First preroll and first rendered sample both start at -55 × 100 ns. Their copied pixels are byte-identical within every process. Architecture-specific first hashes repeat in both runs.
- Every rendered sample has exactly one delivered sample with matching timestamp and pixel hash. Rendered callback timestamps are nondecreasing; pictures change. Counts vary with platform scheduling (17/22/20/22 in the final matrix) and are not constants or a requirement to display all FFmpeg frames.
- Native current reaches or exceeds native stop 0.9970056 seconds before Stop. Capture does not substitute normalized FFmpeg duration or reset the clock.
- Eight worker/start/cancel regressions using the new executable PASS, including zero Run calls on cancellation and joined retirement. This covers the existing numeric worker; a live pixel-worker cancellation/publication bridge is still unimplemented.

First canonical RGBA SHA-256:

| Backend | Hash |
|---|---|
| Native-shaped x86 DirectShow | `29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B` |
| Native-shaped x64 DirectShow | `C16D392ECCB6FD30DC9874DFDBAA8154F4DAD207142DC203188DBEFED241D6FA` |
| Existing FFmpeg preparation | `AB785BD3F44379F4F7FD832C4B2F9874271FCD70A0E67DF46255B3D93B8E0202` |

x86 versus x64: **9,719 differing pixels**, 16,813 differing RGB channels, maximum absolute channel delta **48**, total channel delta 61,343. Alpha is opaque. This is not merely a timestamp or padding-hash difference. Exact cause remains unknown: distinguish MPEG reconstruction, color conversion and decoder configuration before choosing a fix. Original engine is x86; its reconstructed graph is the closer candidate, but neither architecture has yet been pixel-compared with an original-process movie render. Do not call reconstructed x86 output final original-engine parity.

Initial matrix intentionally failed an architecture-equality assertion; preserved under `Final/Frames`. Revised proof separates repeatability from cross-architecture parity and records divergence explicitly. First failed compiler log under `Native` records missing `<string>`; fixed before the identified final build. No test failures silently discarded.

## Integration gates

Existing FFmpeg-frame GPU proofs establish exact upload of their prepared input, **not exact native MPEG pixels**. Current 64-bit platform decoder also cannot be accepted as matching the x86 candidate. No hard-coded frame assets, pixel corrections inferred from one image, or silent architecture substitution.

Next recover decoder-stage provenance and the first native pixel discrepancy; then choose and validate a transport that can retain the correct preroll and publish changing frames from actual renderer callbacks. Separately retain source/surface generation checks, cancellation, retirement, graph current/stop and audio onset. The canonical VM bank, full live Unity publication and movie lifecycle remain open. `0x236@0x10D24` stays honestly unsupported; no damage/RNG or opcode coverage change.

No new Unity source or build. Last validated player remains C2f4c assembly `EF513ACABB42235539614F33CC09D89DD2C350671EB19626D7FB5C6423B77B06`. QUICKSAVE and backup hashes unchanged; original save research remains deferred.

## Reproduction

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4e/Verified/Native
& Tools/Automation/Validate-MovieFrameCapture.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e/Verified/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e/FinalProof/Frames
& Tools/Automation/Validate-MovieWorkerProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e/Verified/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e/FinalProof/WorkerRegression
```

**Next actionable step:** C2f4e2 — isolate decoder-stage x86/x64/FFmpeg pixel differences and prove the selected native first picture uploads exactly to Unity. **Agent test:** pinned decoder/type provenance, repeated first/changing pixel comparisons, byte-exact owned GPU readback, source/surface generation and retirement; live callback bridge remains a separate gate. **User test — optional:** launch current port → Load Data → known leftward action → forecast appears fully and immediately → right-click returns immediately. Avoid Engage; first playable battle/return still requires original comparison.
