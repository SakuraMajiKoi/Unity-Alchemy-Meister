# Movie audio policy and muted backend proof

2026-10-03 — C2g. Work plan: recover selectors and integer/FPU arithmetic before implementing prepared audio ownership. Then compare independent numeric arithmetic and stopped DirectShow volume results, followed by muted preparation/Run/sample timing. No audio audition, original process or save access; approved MVB010 bytes only.

## Native evidence reviewed

- SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Read-only exports: `Tools/Artifacts/CombatC2g/NativeContract`.
- `00405200`: flags priority 0x10000→0, 0x20000→1, 0x40000→2, 0x80000→3; otherwise `set.DependMovieSound` integer, without clamping. Category0 is disabled/zero volume; **1 Music, 2 SE, 3 Voice, 4 Movie**. Category4 requires fallback setting. Older generic prose associating category0 with Music is superseded here.
- `00405190`: Music enabled when `sound.Music >= 0`; SE/Voice/Movie when corresponding integer is nonzero. Other category values disable without reading configuration.
- `00407CE0`: category1 reads current BGM owner's virtual volume (`00469E50`); 2/3/4 read context+72080/+72084/+72088; otherwise zero. Category selection is performed again, not cached from enabled lookup.
- `00421D60` and `00422430`: set enabled+470, apply retained+46C or zero, then read master+4B68, read category volume, signed 32-bit wrapping multiply, divide by10000 truncating toward zero, then store requested volume+46C. Enabled owners apply new volume; disabled owners retain it without backend call.
- Constructor `00469536/00469540`: requested volume10000, enabled1. Reused owner preserves these fields until configuration changes them.
- `00468010`: zero→-10000; nonzero→truncate((ln(volume)×14.427−132.88)×100), no clamping, then IBasicAudio put_Volume +1C if present. HRESULT ignored. Exact constant bits in native constants export.
- CRT `00559C20` has CPU/FPU-selected logarithm branches; x87 `00559C78` uses FLDLN2/FYL2X. `00557C30` SSE branch truncates double with CVTTSD2SI; fallback handles x87 conversion. Negative logarithm/error callbacks and exceptional conversion parity remain gated; do not substitute a guessed silence value.
- Runtime config enable propagation `00406AC0` selects pending+430 flags while pending+424, otherwise retained+440; matching category stores nonzero enable and applies retained volume or zero. This propagation differs from initial Music sign test. Full VM configuration propagation remains separate integration work.

## Acceptance plan

1. Pure category, enabled, volume selection and wrap/truncate policy; lazy lookup order and signed edge cases checked independently.
2. Prepared owner audio service: retained requested volume/enabled defaults, enabled/disabled application order, source/owner retirement guards; no live opcode wiring.
3. Own x86 x87 expression oracle across volume1..10000 and positive extremes; C# integer results must match. This is independent expression evidence, not execution of proprietary CRT.
4. Stopped graph only: volume range/HRESULT/readback, restore and verify -10000 before every Pause/Run. Numeric callbacks only; no PCM buffer access or audition. Muted preroll/Run/first audio delivery/EOF measured separately; delivery does not prove audible onset.
5. Headless owner/lifecycle regressions and exact Unity build forecast/RMB/load. Keep checkpoint/RNG unchanged. Native original audio synchronization, negative CRT recovery and actual BTL placement remain open.

## Implementation and scope

`Sys4MovieAudioPolicy` implements category priority with lazy dependency lookup, category-specific enabled predicates, injected current owner-volume reads, wrapping signed 32-bit scale and nonnegative logarithmic attenuation without clamping. `Sys4MovieRecord` retains constructor-proved requested volume10000 and enabled1 through rebind. These fields are requested policy state, not successful backend readback or serialized native save fields.

`Sys4PreparedMovieAudio` coordinates already prepared current owner/source only. Configure applies enabled/retained volume first, reads master next, repeats category lookup, then stores/applies scaled volume. Missing audio callback models absent **IBasicAudio +448**, independently of movie-position interface +414; it does not infer audio availability from `BackendInterfaceAvailable`. Backend submission callback must be asynchronous/nonblocking. Stale/foreign/retired owner submissions reject. Already queued backend work still needs separate worker generation guards; this service does not claim them implemented.

Disabled owners retain signed requested targets without applying them. Reenabling a negative target stores enabled state, then throws the explicit research/service boundary `NotSupportedException`; native negative-log/CRT error recovery remains unimplemented. No native opcode routes through this service yet. Original runtime enabled updates use nonzero predicates rather than initial Music sign test; full pending/retained flag/category and master/owner-volume propagation remains an integration gate.

Existing Unity ordinary-audio linear mixer is not used for movie policy. No linear Unity volume mapping or audible gain/cadence parity is claimed.

## Native numeric proof

`Tools/Native/MovieGraphProbe/movie_audio_probe.h` adds opt-in `--audio-policy`. Existing approved VFS-derived MPEG fixture/hash guard and owned hidden 60-second process remain. Numeric sample metadata only; no PCM/RGB buffer reads, windows, original process or AppData/save access.

Independent x86 expression uses own x87 logarithm under 53-bit nearest precision; x64 uses standard double logarithm. This evaluates recovered expression, **not proprietary CRT execution**, CPU feature selection or error callbacks. Each architecture/repeat covers raw0..10000 plus10001/100000/INT_MAX, and 64 independent signed product/division cases. Four traces PASS: **40,016 attenuation comparisons**, **256 wrapping product comparisons**, **144 selector combinations** and **40,697 total managed assertions** including owner/configuration/order/retirement guards. Relevant ordinary nonnegative volume domain matches exactly; exhaustive arbitrary positive-int CRT precision is not claimed.

Stopped graph volume writes cover -10000, -13288, -10001, -6644, -1000, -1, 0, 1, INT_MAX, INT_MIN. Valid range writes return S_OK and exact readback. Invalid writes return **E_INVALIDARG (-2147024809)**, preserving prior attenuation. Every experiment restores/readbacks -10000 before any Pause/Run. Formula raw1 produces -13288 and is rejected by backend; native ignores HRESULT, so do not clamp or assert backend accepted requested state. Microsoft documents attenuation in hundredths of decibels and allowed -10000..0: [IBasicAudio::put_Volume](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-ibasicaudio-put_volume).

Three muted epochs per trace, **12 total**, prepare video preroll, Run, collect audio/video metadata and reach fresh current=stop **0.9970056 s**. Every epoch delivers nine PCM blocks/133,632 bytes, numeric endpoint **7575394 ticks = 757.5394 ms**. Audio taps see 2..6 samples during preroll; first audio delivery is **1.696..3.910 ms before Run submission**. Tap delivery cannot prove device/audible onset. First rendered video aligns near Run return, consistent with prior bridge evidence.

- Preparation: **8.298..14.913 ms**, after graph construction.
- Warm Run: **30.837..41.955 ms**; graph remains worker-owned/off display.
- One first x86 Run: **559.292 ms**, EOF at1364.980 ms from submission. Retained as real outlier, no attribution to concurrent build/device initialization and no rerun to conceal it. Other first Run calls32.333..38.628 ms. Warmup cannot be assumed to guarantee a frame bound.
- EOF wall times otherwise **895.872..901.811 ms**; device/worker observations, not authored duration constants.
- All output muted; no audition. Full native audio synchronization/clock/start latency remains open.

Research binaries `Final/Native`: x86 **A386C908B4BD7CC852F06233FE56C7A4987D37E213842A0031202B26FF28848C**; x64 **C271AFDDE535F926D1B56B7EC846FEA7D9EEFEA1B978E6B18EB29F3C85EE41AC**. Header hash included in build identity; Microsoft MIT dependency commit434f6002bdf9cf9829406c3ff2b33387982d6168 and SDK10.0.26100.0 unchanged. Native module provenance in every trace.

Evidence: `Final/Audio/{x86,x64}-{0,1}/trace.json`; final policy/ownership proof `Final/Audio/ManagedFinal/movie-audio.json`. Initial managed proof retained under `Managed`; final adds separate audio-interface availability and repeated configuration selector/order checks. Forty lifecycle +28 owner/pixel regressions PASS. New native binary also passes KMB2 three-pass controls, first-frame oracles, pending-control cancellation and legacy KMB1 bridge under `Final/BridgeRegression`.

## Exact Unity and replay proof

Unity **6000.5.8f1**, exact final assembly **2756348B592009355FCAB1372E56FD525257E03568946221BEFCA30E4498117C**. `Final/UnityVerified/Player`:

- `MovieAudioPolicy`: actual Unity Math.Log matches **10,004 x86 oracle values**, sweep0.687 ms. Prepared Configure application/order **0.404 ms**; retired owner rejects further submission. Numeric private oracle TSV has original trace/transformed hash identity; no audio device involved.
- Forecast complete first publication **4.931 ms**, zero StepLimit frames. Forecast hash **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E** unchanged.
- RMB one injected16-ms frame, accepted cancel hash **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902** unchanged. Load/v2 backup PASS.
- Headless `Final/Regression`: 46 absolute cases/732 source hashes, exact Engage/cancel fixtures unchanged; honest stop **0x236 @0x10D24**. Damage/RNG untouched.
- QUICKSAVE **00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2** and backup **D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C** unchanged.
- Captures retained with game-owned provenance; known hashes reused without reopening. No image or audio inspection this milestone.

Build history retained: first native compile rejected assembler-reserved operand name `offset`; renamed own constant, final native build PASS. First Unity build with initial service passed existing regressions under `Final/Unity`; final oracle harness initially failed because project does not expose JsonUtility. Replaced probe-only interchange with fixed TSV, no dependency changes; final exact build/tests PASS under `UnityVerified`. Failed build evidence under `UnityFinal` remains. Existing unrelated Sys4RenderState nullable warning unchanged.

```powershell
& Tools/Automation/Export-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g/Reproduction/NativeContract -Addresses @('00405200','00405190','00407ce0','00468010','00468b40','00469e50','00469350','00406ac0','00559c20','00559c78','00557c30')
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2g/Reproduction/Native
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieAudioProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2g/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2g/Reproduction/Audio
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -Controls -NativeDirectory Tools/Artifacts/CombatC2g/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2g/Reproduction/Bridge
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -PlayerModes MovieAudioPolicy,Forecast,Load -MovieAudioOracle Tools/Artifacts/CombatC2g/Reproduction/Audio/x86-0/trace.json -ArtifactDirectory Tools/Artifacts/CombatC2g/Reproduction/Unity
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g/Reproduction/Regression
```

## Next gate

C2g proves prepared policy arithmetic and stopped/muted backend behavior. It does not close movie opcode entry or synchronization. Preserve all existing raw-seek/flush, active reload/resource/error callback, generic VFS preparation, fresh VM query conversion and actual BTL owner/layer/save gates. No opcode/effect coverage added.

**Next actionable step:** C2g2 — recover native runtime movie enable/master/category-volume propagation, then connect guarded attenuation requests/readback to owned worker and prepared service. Keep numeric tests muted and backend waits off display. **Agent test:** pending/retained flags and category matching, native update order, requested-versus-accepted attenuation, stale queued source/cancellation, instant submission and exact-player forecast/load/save/RNG. **User test — optional:** rebuilt port → Load Data → known leftward action → complete forecast appears immediately → right-click returns immediately. No combat playback or new sound expected; first playable battle/return still requires original comparison.

Native fallback default recovered (2026-10-03): constructor00471270 initializes known key set:DependMovieSound to1; evidence Tools/Artifacts/EushullyRoom/native-settings-object-471270.txt lines914ff. Default category is Music, not Movie4. This proves constructor default only; override/read/write configuration and actual movie integration remain open. No installed AppData configuration inspected.
