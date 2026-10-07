# C2e: byte-backed MPEG decoder foundation

2026-10-01. User authorized C2e during C2d completion. Decoder foundation now works with the exact first combat resource, including changing decoded frames and Unity render-target uploads. **Native movie lifecycle and combat entry remain open.** Readiness measurements are not a whole-machine or full-action latency guarantee.

## Implemented scope and provenance

- `Sys4MpegDecoder.cs`: synchronous byte-backed open/video/audio/seek/EOF/disposal wrapper. Backend ABI 3, safe owned handle, checked RGBA dimensions, explicit errors; no guessed game clock, pacing, duration, volume or VM transition. Native copies input bytes before return. Audio decoding is separate from output; no audio device is attached by the probe.
- `Tools/Native/MovieDecoder/age_movie.c/.h`: unchanged MIT-licensed decoder adapter from the user-supplied OpenMaidEngine reference. Source hashes and retained license in that directory. This is reusable codec glue; its timeline normalization is **not** adopted as a native VM contract.
- FFmpeg **n8.1.3-9-g29e619e767-20260930**, shared LGPL build, commit **29e619e767**. The reference project's older SDK mirror required package access and its old upstream archive returned 404. Public [BtbN upstream release metadata](https://api.github.com/repos/BtbN/FFmpeg-Builds/releases/latest) supplied an available 8.1 shared build. Snapshot retained under `CombatC2e/Dependencies/available-sdk.json`; archive pinned to size **80725304** / SHA-256 **8D551FA4B4C76058B2795E95B30ADE08C6631D3F2ECFF58B7D1B751D68A378F9**. Mutable latest URL must never silently upgrade this pin. Verified archive/build configuration retained locally.
- Reproducible owned compiler: `Build-MovieDecoder.ps1`, Visual C++ x64, 180-second limit. Adapter sources and SDK archive checked against pins. DLL identities and LGPL/MIT notices retained in `Tools/Artifacts/CombatC2e/Native`. No DLL installed in system directories or Unity Plugins. Unity probe explicitly loads that owned decoder directory; ordinary runtime does not call it yet. Distribution needs license/corresponding-source/build provenance; user game data is never part of this decoder package.

All resource reads use priority VFS plus the exact C2d fixture identity. First resource remains **0x346B / MVB010.MPG**, payload **426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11**. No content-name substitution or alternative extracted-data resolver.

## Headless decode proof

`Tools/Artifacts/CombatC2e/DecoderFinal`:

- Three opens produce identical **22-frame** sequences, distinct changing frame hashes, monotonic timestamps, explicit EOF and matching first frame after seek 0. Invalid output buffer rejected. No image export or playback.
- First decode readiness sample **11.727 ms**, later opens **2.617 / 2.566 ms**. Earlier independent sample 13.519 / 2.462 / 2.440 ms. These include decoder open and first decode; VFS construction/read is outside this measurement. No fixed readiness threshold or universal performance claim is inferred.
- Decoded dimensions **368×368**, rate **30/1**. First timestamps **0, 34, 67 ms**. First RGBA hash **5670ED73D3EDE93B74BDCE1648E6406FF2B574C337F14E5A380D22FA3B3C5F8B**, then **8ED40BCC6387C2F672E49774B390D1EB91743252A31F853EA31532D383E339C4**, **3491D7F7009CE287A0F7A7495DB93A5F832F28D35246A7547DF8DF1A26BF4D24**.
- Audio structural decode: **29 blocks / 33408 stereo frames / 44100 Hz**, final block timestamp 732 ms. No AudioSource, device output or audition. Synchronized playback and native attenuation remain open.

## Built-player frame upload proof

Unity **6000.5.8f1**, exact assembly **A649C4A4A6A37CF3FA6EF2E9254E264246F09B38416480DEB1EED5E5D5250855**; identity/log/results under `CombatC2e/Player`.

Decoder probe opens exact VFS bytes, decodes three frames, converts top-down RGBA rows to Unity texture ordering, uploads to a 368×368 owned render target with Graphics.Blit, then captures with ReadPixels. All three RGBA hashes match headless output; captures change. First decoded/uploaded frame occurs synchronously, **20.230 ms** from decoder open through blit in this sample. Native DLL load and VFS read are outside that stopwatch; later reported elapsed values include prior capture/PNG/hash work and are not per-frame latency. This is a decoder upload prototype, **not** the game's canonical 304×304 retained surface or an authored battle frame. No combat opcode is secretly bypassed.

PNG hashes, checked before any possible viewing:

- Frame 0: **D0407A2AEC3A829816641671D48E699BDF68CABA067CD6230559E38009625494**.
- Frame 1: **7FEE3A3356D2EB216FAA5AE2B51815D69C2B7D675A6B3C491E74EFF907B50E73**.
- Frame 2: **CAC70E4ADEC836D6814230C0373DF81A42C6747881FAB9E1A743368A3CDFE7DB**.

No visual parity claimed from these captures; no additional image inspection needed for the numeric upload question. Prototype avoids asynchronous Unity VideoPlayer preparation on the action path; it does not yet prove full first-frame battle publication or instant cost across every movie.

## Concrete timing discrepancy: integration gate

The same MPEG has three different backend reports:

| Backend | Report | Proof scope |
| --- | --- | --- |
| Unity VideoPlayer, C2d | 21 frames, length ~700 ms | Preparation metadata only |
| FFmpeg adapter | 22 decoded frames, normalized reported stop 758 ms | Actual byte-backed decode; adapter subtracts timeline origin |
| Standalone x64 DirectShow | duration 997.0055 ms, stop 997.0056 ms, current 0 | Default platform graph metadata; **not original SYS4433 custom indexed source** |

`DirectShowMetadataProbe.cs` compares only metadata. It never calls Run or Pause; sets AutoShow false, verifies stopped state 0 and visible 0, releases owned COM interfaces. [Microsoft documents](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-ivideowindow-put_autoshow) that automatic showing occurs on Pause/Run; neither occurs here. No original executable/save folder is opened. Exact interface method slots come from the pinned SDK header in C2d.

**Do not choose 700, 758 or 997 ms as native stop time yet.** Recover original custom source/demux timeline origin and native graph stop semantics. Raw source timestamps, adapter normalization, video EOF and audio tail are distinct. Existing C2d native proof says the engine compares current position against stop time; substituting a convenient guessed duration would alter animation, cleanup, voice/SFX ordering and return. Current wrapper intentionally exposes `DecoderReportedStopTimeMilliseconds`, not native stop time. This discrepancy changed the next implementation order: preserve the working decoder prototype, review the original clock and surface conversion before enabling 0x236.

## Regression and reproduction

```powershell
& Tools/Automation/Get-MovieDecoderSdk.ps1
& Tools/Automation/Build-MovieDecoder.ps1
dotnet build Tools/Probes/MovieDecoderProbe -v quiet
& Tools/Automation/Validate-MovieDecoder.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2e/DecoderFinal
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -ArtifactDirectory Tools/Artifacts/CombatC2e -PlayerModes Decoder,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json
```

Headless decode/restart/buffer/audio cases PASS; native adapter compiles without errors. Targeted rebuilt-player decoder/forecast/cancel/load PASS. Forecast and cancel hashes stay accepted C1f values **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E** / **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902**. No repeated viewing. RMB one injected 16 ms frame; complete first forecast, zero published StepLimit frames. v2 load/replay/backup PASS. QUICKSAVE and backup remain byte-identical to C2a; installed/native saves untouched. Opcode registry still distinguishes reviewed contracts from unimplemented native movie lifecycle; decoder tests are not opcode coverage. Current Engage stop remains **0x236@0x10D24**, damage/RNG unchanged.

**Next actionable step — C2f:** recover original indexed movie-source timeline/stop metadata and 368→304 canonical-surface conversion, then define/test the native clock and frame-owner adapter against the working decoder. Prove native data origin, cleanup, timing and scaling before wiring 0x236. No fake duration or delayed partially populated battle frame.

**Agent test:** original source/graph and surface conversion evidence, numeric timestamp/lifecycle fixtures, targeted frame-owner proof, deterministic Engage and forecast/cancel/load regressions when integration changes.

**User test — optional:** rebuilt player → Load Data → known leftward action → complete forecast immediately → RMB returns immediately. Actual battle movie is not enabled yet. First rendered battle entry/return retains mandatory comparison with original.

Additional final headless artifact: Tools/Artifacts/CombatC2e/DecoderVerified; explicit monotonic video timestamp assertion PASS. DecoderFinal remains the recorded timing sample.
