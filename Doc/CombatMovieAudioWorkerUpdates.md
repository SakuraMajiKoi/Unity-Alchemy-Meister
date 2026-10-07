# Runtime movie audio updates and worker readback

2026-10-03 — C2g2 plan. Implement recovered prepared-owner bank updates, then route attenuation requests through owned research worker with correlated backend readback. Numeric tests remain muted; no VM opcode or original audio audition.

## Reviewed native contracts

Read-only SYS4433 exports: `Tools/Artifacts/CombatC2g2/NativeContract` and `NativeCallers`; executable SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`.

- `00406AC0`: iterate movie slots0..999 ascending; use +430 flags while +424 pending, else +440 retained flags. Match selected category, store raw enable!=0, apply retained volume or zero. Initial Music sign predicate is not this runtime predicate. Music wrapper `004083C0` passes enable input separately from encoded signed INI value.
- `00406F80`: same category match and pending/retained flags; read current master+4B68 for each matched owner, wrap signed product of supplied new category volume, truncate /10000, retain/apply via00468B40.
- `004087E0`: all present movie owners, flags choose category, read current BGM owner or SE/Voice/Movie volume, multiply supplied new master, retain/apply. Master update also touches older singleton video and ordinary sound mixer; these are outside prepared movie-bank service.
- Caller004087B0 updates movie category1 before BGM owner setter;00407C40 updates category2 before ctx+72080/SFX writes;0041E760 dispatches0=master,1=Music,2=SE,3=Voice,4=Movie and propagates3/4 before corresponding native owner-volume fields change. Do not reread old category bank for category-volume updates.
- Native attenuation helper submits IBasicAudio put_Volume and ignores HRESULT; requested state remains distinct from accepted backend state.

## Implementation/proof plan

1. Prepared bank adapter with explicit flag snapshots, ascending bounded slots, lazy dependency/current-volume reads, exact enable/category/master update order and existing source guards. No invented retained flags before native evidence provides them.
2. Extend opt-in control reply transport for audio query and stopped attenuation experiment. Every COM on worker; source generation checked before any audio call. Correlated results include put/query HRESULT, before/accepted/restored attenuation and measured worker time.
3. Research nonzero attenuation experiment requires actually Stopped graph, restores/readbacks -10000 before further Pause/Run. Reject active nonzero experiments with explicit research safety result; this is not native put_Volume failure. Silence/query remains allowed. No production mute override or guessed opcode behavior.
4. Headless update/order/bounds/source/retirement tests; native x86/x64 and live x86 pipe tests including invalid attenuation preserving backend, cancellation and zero unintended Run.
5. Unity current-source prepared service→worker proof, instant command submission, completed replies awaited asynchronously; exact-player forecast/RMB/load/save/RNG regressions. Remaining synchronization, generic preparation, raw seek/reload/error and actual BTL gates remain explicit.

## Implementation

`Sys4MovieAudioPropagation` implements prepared **movie-bank** updates only. Registered unique slots must be0..999; traversal sorts by slot. Explicit flags reader supplies pending/scheduled/retained fields. No retained flag default invented. Current owner/source checked before flag/dependency reads; stale entries skip. Enabled updates match category and use raw!=0. Category-volume update scales supplied new volume with freshly read master per matching owner, without rereading old category bank. Master updates visit every current owner and read current selected owner volume, preserving wrapping/truncation and enabled/disabled application semantics from C2g.

Singleton legacy video, ordinary mixer, global INI setter routing and live VM configuration dispatch remain outside this adapter. In particular flags are explicit snapshots in current proofs; they are not yet automatically supplied by actual prepared lifecycle. Native Music wrapper enable input and signed INI encoding must remain separate.

Worker command8 is **stopped/muted attenuation experiment**, command9 fresh attenuation query. Every COM call stays on graph worker. Source generation rejects before any state/audio query. Nonzero experiment while Paused/Running returns **research E_ACCESSDENIED (-2147024891)**, no put/get audio or implicit Stop. This guard is not a native setter result. Silence(-10000) and query can operate in active graph. Stopped experiment records before, put HRESULT, accepted readback, then restores and verifies -10000 before any subsequent Pause/Run. Even readback failure attempts mute restoration. Queries report restore HRESULT S_FALSE (no restore operation). Unperformed audio fields use E_PENDING/nullable metadata rather than invented successful readback.

KMB2 extension **record6** carries ordinary correlated reply fields plus audio query/restore HRESULTs, before/accepted/restored signed attenuation and attempted boolean. Existing record5/non-audio commands and KMB1 frames/ABI remain unchanged. Source generation/playback pass guards remain independent. Updated native/client must pair when requesting new commands; old clients never request them.

`Sys4PreparedMovieAudioWorkerProbe` connects prepared audio submission to ControlAsync8, retains pending tasks and exposes asynchronous DrainAsync. Completed HRESULT is evidence, not a script exception or overwrite of requested volume. LastCompletedReply publication validates current owner/source/pass on host thread. Background completion touches only private reply storage, never the host-owned movie dictionary. Monotonic submission serial prevents reordered Task continuations from replacing a newer observation. No display-thread waits. This is an opt-in research adapter, **not production normal gain application**: accepted experiment attenuation is immediately restored to silence.

Already executing commands may complete on their own old graph during retirement; publication disables immediately, queued replies cancel, owned process joins. Stale-source test rebinds managed owner while graph/source bytes stay immutable: it proves reply/publication guards, not native in-place physical reload parity.

## Native/headless results

`Tools/Artifacts/CombatC2g2/Verified`:

- `Headless/movie-audio-updates.json`: **1,587 assertions**, including **1,568 routing combinations** across pending/retained masks, fallback categories and requested category. Sorted boundary slots0/2/43/999, lazy dependency, Music runtime-vs-entry predicate, per-owner master sampling, supplied new category volume, disabled signed overflow, master recomputation, rebind/retirement and duplicate/out-of-range registration PASS.
- `Controls`: x86/x64×two traces, **64 ordered worker replies**. All COM uses one worker distinct from host. Stopped accepted/rejected writes, actual mute restoration, active experiment guard, stale queued generation(no COM) and joined retirement PASS. Exactly one deliberately muted Run per numeric driver to check Running guard; no unexpected Run.
- Host Submit maximum **0.0012 ms**; command/worker maximum **41.409 ms**, including Run. Fast submit is not evidence that physical Run fits a display frame.
- `Headless/audio-control-bridge.json`: actual x86 pipe→prepared service→worker Configure submit **1.080 ms**. Six correlated requests: raw10000→attenuation0;5000→-1000;0→-10000;1→-13288 rejected and prior -10000 retained;3500→-1514;10000→0. Every experiment restored/readback -10000. Requested state stays independent. Rebound-source LastCompletedReply rejects; **zero Run**.
- `audio-control-cancellation.json`:32 silence requests queued, pending replies cancel immediately after retirement, publication disabled, **zero Run**, cleanup joined.
- Existing **40 lifecycle +28 owner/pixel assertions**, legacy KMB1 first/changing pixels, native EOF, source rejection, prepared/blocked-Run cancellation and joined retirement PASS using updated binary.
- `ControlRegression`: unchanged KMB2 three-pass seek/restart/first-rendered oracles and pending-pass cancellation PASS with updated record6-capable binary/client. New audio records do not disturb prior record5 controls.
- Research binaries: x86 **CAA1FEEA31A5E5BEBD6BFC59E7119F6DCB13C03538E383E36983CFA102C5120B**;x64 **738937270C1F17101042F51345A19E9EA263FC89F088D534B1F0B13287AFAC81**. New header/source hashes in build identity; pinned Microsoft MIT commit434f6002bdf9cf9829406c3ff2b33387982d6168/SDK10.0.26100.0 unchanged. Earlier successful compile under Final/Native retained; Verified adds explicit unperformed-field and query-only restoration semantics before tests.

## Exact Unity proof

Unity **6000.5.8f1**, assembly **7A936F45D7C9C7BF3F190C7529B038B62478AF8B5C07F5974411332280EFFF9B**, `Verified/Unity/Player`:

- BridgeAudio uses actual canonical render state/current owner and exact approved native worker. Source/executable hashes checked; preroll picture remains exact approved oracle and publishes to canonical pixels. No new GPU-picture claim; previous canonical proof remains separate.
- Configure submission **1.716 ms**, complete enable/category/master update submission batch **0.674 ms**. Six completed replies verify accepted/rejected attenuation, unchanged requested owner state and restored silence. Rebind rejects stale observation/submission; zero Run; joined cleanup.
- MovieAudioPolicy: **10,004 native x86 arithmetic oracle matches**, sweep0.594 ms; pure Configure0.403 ms, retirement PASS.
- Forecast **5.365 ms**, zero StepLimit frames, all18 texts complete; hash **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E** unchanged.
- RMB one injected16-ms display frame; cancel hash **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902** unchanged. Load/v2 backup PASS.
- `Verified/Regression`:46 absolute cases/732 source hashes, original Engage/cancel fixture hashes unchanged. Honest stop **0x236 @0x10D24**, damage/RNG unchanged.
- QUICKSAVE **00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2** and backup **D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C** unchanged.
- No image reopened, no audio audition or original process/save access. Existing unrelated Sys4RenderState nullable warning unchanged. All launched tests PASS; no failure concealed.

```powershell
& Tools/Automation/Export-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/NativeContract -Addresses @('00406ac0','00406f80','004087e0','00468010','00468b40')
& Tools/Automation/Export-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/NativeCallers -Addresses @('004083c0','00408460','004084f0','00408570','004087b0','00407c40','0041e760','00464e10')
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2g2/Reproduction/Native
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieAudioControlsProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2g2/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/Controls
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -AudioControls -NativeDirectory Tools/Artifacts/CombatC2g2/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/Headless
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -PlayerModes BridgeAudio,MovieAudioPolicy,Forecast,Load -NativeBridgeDirectory Tools/Artifacts/CombatC2g2/Reproduction/Native -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/Unity
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g2/Reproduction/Regression
```

## Next gate

Prepared bank propagation and stopped/muted worker readback are foundation-proved. Full VM bank dispatch/ordinary mixer, production gain/synchronization, unknown retained flags before first start, generic preparation, raw-seek flushing, active reload/native error callbacks, query conversion and actual BTL placement remain gated. No movie opcode or battle effect coverage added.

Next review must distinguish Run **submission** from completed native Run. Existing prepared lifecycle Action callback is immediate; a real asynchronous callback must not publish native playing/status/retained flags prematurely. Audio bank flags must come from actual lifecycle, without introducing an invented retained value during Starting. Preserve immediate prepared picture publication and native pending-clear/Run/retained-state order.

**Next actionable step:** C2g3 — review and coordinate actual pending/retained audio flags with completed worker Run acknowledgment, preserving immediate prepared first picture and source/cancellation guards. **Agent test:** native start/update order, starting-state flag validity, no premature playing/status, cancellation while Run blocked, instant ready picture and exact-player forecast/load/save/RNG. **User test — optional:** rebuilt port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. First playable battle/return still requires original comparison; no new combat playback/sound expected yet.
