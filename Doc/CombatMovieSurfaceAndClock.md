# C2f1: native movie surface copy and source provenance — 2026-10-01

## Scope

C2f's surface dependency is now recovered and tested. Its native graph clock dependency remains open. Opcode **0x236 stays unsupported**; no guessed stop time, battle damage, RNG draw or movie presentation was introduced.

Pinned SYS4433 SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Numeric native exports under `Tools/Artifacts/CombatC2f/Native*`; no original process, installed save access, unknown content inspection or reference mutation.

## Surface contract: clipping, not scaling

Independent native evidence establishes:

- `0046B020` creates an ordinary texture with logical dimensions at `+410/+414` and retained rectangle **(0,0,width,height)** at `+41C..+428`. Physical texture allocation dimensions at `+430/+434` are distinct; allocation padding must not enlarge the copied logical rectangle.
- `004695B0` binds that existing texture to movie renderer `+56C` and copies its retained rectangle to `+574..+580`. It does not resize the destination to the MPEG dimensions.
- `00468EF0` reads video width and absolute height, chooses RGB24 padded stride `(width*3+3)&~3` or RGB32 stride `width*4`, and accepts destination formats `0x15/0x1A` (A8R8G8B8/A4R4G4B4).
- `00468230` intersects retained bounds with sample dimensions: left/top clamped to zero; right/bottom capped by source width/height. Each destination `(x,y)` receives source `(x,y)`, with source row address `(height-y-1)*stride`. Pixels outside that intersection remain untouched. No filtering, proportional coordinates, centering or resize.
- Unmasked RGB24 output receives opaque alpha. RGB32, color-key comparison, mask multiplication and 16-bit packing are separate paths. Current newly constructed movie renderer initializes its key/mask state to zero; opaque RGB24 pixels cannot equal that zero key. No claim that all movie formats or masked transitions are closed.

For first Engage, canonical surface **43 = 304×304**, decoded source **368×368**. The copy therefore takes the **top-left 304×304** at unchanged pixel size. Subsequent layer transforms remain authored renderer work.

`Sys4MovieSurfaceCopy.CopyRgb24` implements that bounded opaque RGB24 copy using normalized top-down RGBA input/output. It is currently a pure, unused runtime foundation; it is not connected to VM movie entry or Unity presentation. Destination bounds/buffer dimensions checked; distinct buffers required; empty intersections return without mutation. No proprietary decompiled code pasted into shipping source.

## Source bytes and clock evidence

`00466570/004033D0` construct the original CAsyncReader source over CStreamWapper; media-type initialization `005432E0 → 005432C0 → 00543220` copies media metadata. The wrapper's recovered operations are:

- `00466B10`: delegate absolute byte seek to IStream, verify returned position.
- `00466B50`: locked IStream read, forward actual byte count/status.
- `00466BE0`: report supplied byte length (`+20/+24`).
- `00466C00/00466C10`: enter/leave stream lock.

Loader `004695B0` passes **MEDIATYPE_Stream / MEDIASUBTYPE_MPEG1System** for this non-RIFF payload, adds the source filter and renders its output pin. Branch helper `00556970` is a substring search returning a pointer, not a strcmp-style comparator: absence selects GUID at `0059EA34` (`e436eb84`, MPEG1System); presence selects `0059EA24` (`e436eb88`, Avi). GUID names independently checked against Windows SDK 10.0.26100.0 `shared/uuids.h`. These byte-source methods perform **no timestamp normalization**. Native current/stop values come from the resulting graph's IMediaPosition, established in C2d. This identifies where timing must be measured; it does not prove equivalence to a standalone RenderFile graph or FFmpeg's normalized timeline.

Exact VFS resource remains **0x346B / MVB010.MPG**, payload **466948 bytes**, SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`.

Two independent numeric readings now establish its nonzero encoded timestamps:

- Raw MPEG-1 PES audit, without a codec: video E0 has 22 timestamp headers, first/min **37240 ticks**, max **100240**. Audio C0 has nine timestamp-bearing PES headers, first/min **37240**, max **98366**. PES packets can contain multiple audio frames; nine headers are not nine decoded audio frames.
- Pinned FFmpeg ffprobe packet metadata: time base **1/90000**, initial PTS **0.413778 seconds** for both streams. 22 video packets, 29 audio packets; greatest packet ends **1.147111 / 1.171322 seconds**. Stream metadata durations **0.716667 / 0.705300 seconds** differ from those packet endpoints.

MIT decoder adapter floors the origin to **413 ms**, then reports greatest packet end minus that origin: **1171−413 = 758 ms**. That explains its own reported stop; it does **not** explain or validate native DirectShow's stop. Earlier standalone x64 stopped/invisible graph still reports **0.9970056 seconds**, and Unity preparation reports ~700 ms. Raw PTS must not be adopted directly as host time either. Original x86 custom-source graph topology, stop/current metadata and delivered sample timestamps remain the concrete next dependency.

## Proof and limits

`Tools/Artifacts/CombatC2f/DecoderFinal`:

- Fifteen independent bottom-up BGR24 oracle cases cover row orientation, padded stride, channel order, opaque alpha, nonzero/negative/empty retained bounds, smaller/larger source and authentic 368→304 dimensions. Destination overflow rejected.
- Exact first clipped RGBA frame: **AB785BD3F44379F4F7FD832C4B2F9874271FCD70A0E67DF46255B3D93B8E0202**. This is managed-copy evidence, not an original-renderer image comparison. No image exported/viewed and no audio played.
- Three deterministic 22-frame decoder sequences, monotonic timestamps, seek-zero identity, buffer guard, EOF and audio timeline PASS. Decoder open/first-frame samples recorded; do not treat these as full action latency.
- `PacketHeaderProof` raw header audit PASS. `Inspect-MoviePacketTimeline.ps1` records numeric-only ffprobe metadata and executable/payload identities under `CombatC2f/PacketsFinal`; owned hidden process bounded to 60 seconds.

`CombatC2f/Regression`: repeated authentic Engage fixture unchanged **5C795E1BF0450AF7BC8302E5DEF128E98B4B9CC8549B384EC6BD10E6B4D56248**, cancel fixture unchanged **E002C2042EE9B0E1461EEBA34E82100F22F82D7CD426C00C1410DEB79C60372C**. Existing 33 media / 30 delayed-channel / 46 absolute contracts, atomic forecast, preferences/surfaces/cache, save roundtrip and 732 source hashes PASS. Quicksave and backup hashes remain unchanged.

No Unity integration changed; accepted C2e player remains installed. Pure helper/probes compile through the headless project. New canonical Unity movie upload/invalidation and complete first-frame publication will need a targeted built-player proof when connected. Mask/RGB32/16-bit copy, graph clock, synchronized movie audio, retained lifecycle and complete battle/return remain open.

**Next actionable step:** C2f2 — build a bounded, stopped, invisible x86 MPEG1System byte-source graph metadata probe matching recovered source interfaces; record topology, current/stop/seek values and isolate the 997-versus-758 ms discrepancy before native clock integration. **Agent test:** exact payload/source identities, no Run/Pause/device output, reproducible numeric metadata and existing decoder/Engage/cancel/save contracts. **User test — optional:** current player → Load Data → known leftward action → complete forecast immediately → RMB returns immediately. Battle entry remains unready; its first rendered entry/return retains mandatory original comparison.

### Scoped C3 canonical movie picture291 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Captured same-VM movie bank/source epoch now binds ordinary private canonical texture. Native68230 unmasked RGB24 copies identical sample coordinates inside retained bounds, writes opaque alpha, preserves outside pixels and publishes content once after complete unlock. Independent padded bottom-up BGR oracle covers negative/partial/empty bounds and368-to304 dimensions. Stale/foreign/new-source/new-movie epoch callbacks reject before mutation. No legacy texture snapshots, RNG changes, fontB610 or invented movie ready flag. Actual decoder callbacks,5B4/lifecycle/manager timing, other movie formats/masks, audio/config/save and production factory remain gates.

Agent test: PASS two .NET/fresh Unity128 cases/765,848 source pixels plus128 complete frames/766,621 checks.4,096 warm304 picture/range frames zero allocation/upload/grid, Unity p950.2325ms/max0.9547ms. Full backend6,356,992 pixels PASS/max8.2784ms; existing source-copy/font/text/rawVM/save/finite/queue/composition regressions PASS. Initial reference upload division mismatch corrected before adoption; failed evidence retained. Protected originals/checkpoints/shipping unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMoviePicture291Acceptance.json.

Next: real muted native decoder callbacks into same canonical picture owner, then authentic prefix/settings/source/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.


### Scoped C3 real movie callbacks292 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Owned x86 KMB4 controls/runtime transport now delivers real effectiveVFS13419 preroll, first rendered callback and three changing callbacks per mode into same canonical private RGB24 source. Both modes retain default graph clock and verified mute before Run/after Stop; GPU/VM mutation stays on calling raster thread, pipe reader carries bytes only. Complete source pixels and frame compositions equal independent opaque-alpha reference. Retirement invalidates owner before late publication. No cadence,5B4/interlock/native manager, audio production, save/factory/video/full gameplay acceptance claimed.

Agent test: PASS two .NET/fresh Unity2 modes/10 real callback comparisons/924,160 exact source pixels/924,229 checks;6 changing frames and8,192 warm copy/range frames, zero allocation/upload/grid, Unity p950.2336ms/max5.0684ms. Existing291/290/font/text/raw/save/finite/queue/composition regressions PASS; protected files unchanged. Initial owned worker stream exit retained; retirement diagnostics now preserve native stderr. Subsequent passes do not establish transport robustness or explain initial exit. Evidence:Tools/Artifacts/CombatC3Animated/NativeMovieCallback292Acceptance.json.

Next: recover renderer5B4 new-picture consumption and5B8 copy interlock in same canonical owner, then native movie lifecycle/manager/authentic prefix/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.


### Scoped C3 movie renderer ready/interlock293 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Same canonical picture now owns native468DC0 renderer5B4/5B8 zeros.68230 valid copy increments interlock, skips reentrant copy with success, unlocks/publishes then sets ready before decrement; explicit lock/write failure unwinds without new readiness.404E90 consumes ready once;404EF0 increments/tests/decrements without consuming it. Empty clipped valid sample still signals ready. Foreign/stale ownership rejects before flag/content mutation. State remains distinct from movie43C/flags440 and manager dirtyB574. Null/media/pointer errors and full manager/lifecycle/save remain separate gates.

Agent test: PASS independent4,096 operation traces/12,296 checks, real separate-thread interlock/reentry and4,096 warm state cycles zero allocation; two .NET/fresh Unity max0.0027ms. Existing128 synthetic picture and10 real muted callback/source/full-frame comparisons now verify one consumed ready event after complete write;8,192 real-frame warm samples Unity max0.9561ms. Font/source/raw/save/finite/queue/composition regressions PASS, protected files unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMoviePictureState293Acceptance.json.

Next: canonical movie lifecycle and native ascending manager capture, preserving ready-before-pending-before-interlock-before-position order, then authentic prefix/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Initial292 worker exit remains unexplained transport robustness concern. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.


### Scoped C3 canonical movie lifecycle/manager294 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Existing prepared lifecycle accepts same canonical picture/source/epoch without legacy pixel snapshots. Native EOF keeps flags&3==2; otherwise47F960(null,0,0) fills retained bounds and sets728, preserving outside pixels. Stale/retired owner cannot write and backend retirement remains idempotent. Ascending native manager now consumes ready, samples pending, samples copy interlock, then fresh position/EOF, preserving captured clock and sampled aggregates across asynchronous continuations. Completed frame-signal query rejects partial passes; EOF does not clear earlier sampled flags, next retired-bank pass does.

Agent test: PASS two .NET/fresh Unity4 flag cases/884 source pixels plus4 complete settled frames/981 checks;4,096 whole publication/manager/render samples zero allocation/upload/grid, Unity p950.044ms/max0.2403ms. Initial interface-enumerator allocation caught and corrected with same indexed ascending validation. Existing real/synthetic movie picture and font/source/raw/save/finite/queue/composition PASS. Actual legacy muted native wait/effect regression twice .NET plus Unity109 checks PASS; protected files unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMovieLifecycle294Acceptance.json.

Next: optional explicit canonical source mode for actual prepared movie runtime, joining real first-rendered callbacks/lifecycle/manager without assuming decoded preroll delivery is native texture readiness. Then authentic prefix/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Initial292 worker exit remains unexplained transport robustness concern. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.


### Scoped C3 real canonical movie runtime295 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Explicit internal canonical mode joins same prepared source/writer/movie owner, lifecycle, real KMB4 rendered callbacks and native ascending manager. Load retains existing texture: paused decoded preroll is not DoRenderSample readiness. Rendered callbacks copy before native ready/pending/interlock sampling, then fresh position/EOF. First/last picture, native EOF bounds retain/clear,728, following retired-bank pass and joined cleanup proven. Default native clock and muted research policy retained. Actual VM236 source validation/source-first cleanup, production audio/config/save/factory/cadence/video/full gameplay remain separate gates.

Agent test: PASS two .NET/fresh Unity2 real movie policies,42 Unity callbacks/rendered frames,462,257 checks, zero active source upload/grid. First callback diagnostic formatting caused repeatable19.091ms stall; numeric onset fields now captured only, chronological formatting deferred to explicit evidence retrieval, exact values/order tested. Final .NET peaks2.6552/2.6485ms; Unity peak3.3441ms. Unity cleanup originally waited on blocked main-context continuation; backend-only retirement now awaits without context after host-owned retirement. Failed evidence retained. Existing physical/font/raw/save/frame regressions and twice .NET/Unity109 actual legacy movie wait/effect checks PASS; protected originals/checkpoints/shipping unchanged. Scoped runtime cost is not representative full gameplay60FPS acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeMovieRuntime295Acceptance.json.

Next: actual VM236 canonical destination validation and movie-first source release/recreate/reload ownership without invented EOF fill on destruction, then authentic prefix/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Initial292 worker exit remains unexplained transport robustness concern. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.



### Scoped C3 actual canonical movie VM ownership296 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Actual236 accepts only explicitly prepared same-VM canonical ordinary destination; native allocation precedes destination check/resource evaluation and progress9 is retained.23A progress5 reads source42C as boolean, null returns0. Successful creation initializes42C0; completed Run sets1;69330 detachment sets0. Actual1FA stops movie before repeated source read, even whileB638 holds allocation, without manager EOF fill. Callback retirement preserves source718/71C/728/B638 ownership and joins backend cleanup; unlocked destruction occurs once. Unknown source status remains gated.

Agent test: PASS two .NET/fresh Unity92,434 VM checks/process, real muted first callback, held/unlocked destruction and absent-destination allocation order. Full physical/font/raw/save/frame regressions PASS. Fresh Unity real runtime42 frames/max4.2465ms; ordered callback10 full source/frame comparisons/924,160 pixels/8,192 warm samples zero allocation/upload/grid, max0.9765ms. Actual legacy wait/forced effects/journal replay twice .NET/fresh Unity PASS; check count varies with Run barrier polling (Unity104 this run), all semantic assertions retained. Protected files unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMovieVm296Acceptance.json.

Earlier292-style worker timeout now explained: diagnostic test required three changing frames through latest-frame polling, which may coalesce intermediate callbacks. Optional bounded32 ordered diagnostic capture retains existing immutable packet references; normal production transport remains latest-only, graph clock unchanged. Test consumes captured indices. Failed compile and observer-timeout evidence retained. This does not establish all transport robustness or authored cadence.

Next: actual source recreate/load/reload ownership and stale callback rejection, then authentic prefix/versioned source-font-cache save/live factory and corrected12-phase native video/60FPS/state/RNG/replay/save/input/audio. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.



### Scoped C3 native created-source movie replacement297 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Actual1F8/236 now proven together: prepared ordinary creation leaves native contents undefined and42C0;236 retains undefined contents until a real complete RGB24 callback defines them and Run sets42C1. Repeating1F8 detaches active movie before source destruction/replacement, resets logical content validity without invented EOF clear, publishes fresh geometry/status and rejects old movie/source epochs against recycled GPU allocation. Two preprepared movie leases and existing prepared GPU allocation reused; no active upload/grid. Native695B0 does not call stop/cleanup before live236 reload, so that distinct case remains gated.

Agent test: PASS two .NET/fresh Unity2 replacement cycles/184,832 opaque callback source pixels/184,851 ownership/content checks per process;2 actual loads/2 native starts/0 EOF. Full physical/font/raw/save/frame regressions PASS; protected files unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMovieRecreate297Acceptance.json. Test integration changed only;296 runtime remains accepted. These cycles prove prepared lifecycle ownership, not full authored prefix, save contents, native cadence/video or gameplay60FPS acceptance.

Next: native global movie-presence9F6EC and complete manager bank ownership, then authentic prefix/versioned source-font-cache save/live factory and corrected12-phase native video/60FPS/state/RNG/replay/save/input/audio. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.



### Scoped C3 native movie-bank presence298 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Native9F6EC now belongs to retained same-VM movie bank. Successful prepared schedule sets1 at native236 tail; zero skips scan with zero local aggregates without consuming renderer readiness. Nonzero scan clears first, then marks each current slot before eligibility/Run/readiness/pending/interlock/EOF. EOF/source retirement does not retroactively clear presence; following empty scan clears it. Explicit complete same-owner bank validation rejects missing/foreign prepared lifecycles before mutation. Validation is linear and allocation-free; no inferred bank from IsPlaying or decoder readiness.

Agent test: PASS two .NET/fresh Unity4 lifecycle cases/998 checks including17 presence assertions,4,096 warm complete publication/manager/render samples zero allocation/upload/grid, Unity max0.2153ms. Actual canonical VM/recreate and all physical/font/raw/save/frame regressions PASS. Fresh Unity real runtime42 frames/max1.8401ms. Actual legacy wait/forced effects/journal replay twice .NET/fresh Unity PASS (Unity106 polling-dependent checks). Protected files unchanged. Boxed dictionary enumeration and misplaced test assertion failures retained and fixed. Evidence:Tools/Artifacts/CombatC3Animated/NativeMoviePresence298Acceptance.json.

Next: authentic saved-prefix record/source/font ownership inventory and versioned producer save/live factory, then corrected12-phase native video/60FPS/state/RNG/replay/save/input/audio. Other movie formats/masks/live236 reload remain separate reached-contract gates. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.

