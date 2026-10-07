# Native atomic, target and explicit frame commands

## Current scope — 2026-10-07

C3 remains open. Internal explicit native policy has actual command routing; production factory and corrected build remain absent. No presentation approximation or unknown content shown. Original files, save evidence and shipping179 unchanged.

### Proven native contracts

| Opcode | Native handler | Contract |
|---|---|---|
|1F4|00417C30|Progress1; if635D8 held increment signed635DC (DWORD wrapping); otherwise hold1 and sample timeGetTime once, shifting55DF0 to55DF4.|
|1F5|00417C80|Progress1; decrement positive635DC; otherwise release nonzero635D8 and dispatch0040F4D0 only when73D60 callback inactive. No frame draw or added wait.|
|20C|00417D40|Progress1; sample/shift clock only when635D8 zero; always call full-frame489C40.|
|20D|00420E40|Progress3 before READ1; call480020 with resolved signed operand.|
|20E|00417D90|Progress1; mode1 and selected-1: select38, clear, select-1; then clear current target.|

Graphics owner embedded at context4A884: +B56C equals55DF0 and +B570 equals55DF4. Raw native DWORD samples and rebased journal VM time differ; command handlers must retain raw samples. The internal implementation updates the same manager clock pair consumed by range/view/record draw. Complete manager/clock/bootstrap replay remains required.

00480020 disassembly00480037 CMP999 followed by JA proves unsigned slot test:0..999 uses source's texture GetSurfaceLevel(0), then SetRenderTarget(0,...); all other operand bit patterns obtain device backbuffer0 and publish B548=-1. Release temporary surface reference. B548 updates only on success; failures retain native diagnostic path. Canonical production must bind same current source718 texture and epoch, not independently prepared lookalike target.

00477AC0 issues D3D9 Clear with flags3 (TARGET|ZBUFFER), color0, depth1.0, stencil0, no rectangles. The existing prepared raster clears color only and owns no native default depth. It does not implement this contract. Explicit20E fails before mutation if its host lacks full color/depth ownership.

0040F4D0 is queued callback dispatch. Outer atomic end stores caller continuation before activation so StepFrame cannot overwrite callback entry PC. Zero queue item consumes exactly one entry without draining following callbacks. Positive resource uses37; negative retained contexts use existing native callback machinery. Native callback activity prevents nested dispatch.

### Source formats and initialization needed next

Reached numeric300 inventory, both fresh processes identical and all20 scripts effective/Readable hashes matched:

|Slot|Dimensions|Kind|First reached script/byte offset|Creates in prefix|
|---|---|---|---|---|
|1|1024x576|2|GAMESTART.BIN@096C|8|
|2|1024x576|2|GAMESTART.BIN@0A30|6|
|14|1024x576|1|AIM.BIN@0270|3|
|70|64x256|1|DRAWCHP.BIN@1220|56|

These are reached observations, not complete source initialization or native pixel acceptance. Slot197 is a later gauge target, absent from this prefix's listed creation witnesses.

Native ordinary creator0046B020:

- Kind0/other ordinary branch: usage0, managed pool1.32-bit A8R8G8B8;16-bit A4R4G4B4.
- Kind1: render-target usage1, default pool0, same alpha-bearing format choice.
- Kind2: render-target usage1, default pool0. Device464 capability selects X8R8G8B8 (32-bit) or X4R4G4B4 (16-bit); otherwise alpha-bearing fallback above. Do not replace kind2 with kind1 or hardcode capability.
- Actual level description supplies430/434; logical dimensions410/414 and full retained bounds41C..428 initialized separately;42C becomes0. Successful allocation does not define/clear fresh pixel bytes.

Native00477C20 zeroes 56-byte presentation parameters, enables automatic depth at438=1 and D16 format43C=80; multisample remains zero. Flags440=1 do not request discard-depth.00476E80 passes those parameters to CreateDevice. Source selection changes render target without allocating a per-target depth surface. Recover one shared default depth owner, device reset/lifetime, dimensions and capability before accepting physical clear.

### Implementation and tests301

Explicit coupled range/record/graphics policy routes1F4/1F5/20C/20D/20E. Legacy replay retains old handlers. New nested state is internal and not advertised as a completed producer-save schema. Target clear uses an explicit interface; prepared production color-only target host does not claim it.

Reproduce numeric command suite:

```powershell
Tools/Automation/Test-NativePresentationCommands301.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_NAME
```

Two fresh .NET runs:37 command assertions each, coupled configured view/raw records and10,563 cold-prefix commands pass. Checks include raw-versus-rebased clock, DWORD wrap, nested/unmatched atomic ends, immediate full-frame invocation, callback entry/caller PC, one-zero dispatch, unsigned target range, window clear ordering, progress-before-invalid-operand, device-begin failure and untouched legacy/RNG. Separate configured-view test verifies missing color/depth owner rejects before physical or legacy mutation.

Evidence301StrictFinal includes390 records/72,150 unchanged cold words; no elapsed-time settling or source pruning. Native movie wait/forced manager/journal regression passes twice in301WaitVerified after retained intermittent DirectSound topology failure and successful narrow verified-mute diagnostic. Current301Unity stopped before compilation: license exit198, missing entitlement/access token. Current301PhysicalRegression stopped at unchanged backend CreateDevice stage3 HRESULT8876086A. Both failures arise in sandbox session; authorized host-session reruns pass Unity and two fresh full physical regressions without graphics/timing changes. No license refresh required. Current new command tests use explicit synthetic targets; native source/target/depth physical integration remains open. No unchanged failure retry without new evidence/environment.

### References / confidence

- `Tools/Artifacts/CombatC3Animated/NativeCanonicalTargets301Dispatch`: authoritative native dispatch exports, original exe SHA977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4.
- `NativeCanonicalTargets301SelectClear`:00480020/00477AC0 exact dispatch callees.
- `NativeCallbackQueue143/function-0040F4D0.txt`: queue/context/flags contract.
- `NativeSurfaceCreate248Workers/function-0046B020.txt`: kinds/pools/format/metadata.
- `NativeRenderDepth302Evidence`:00477C20/00476E80 and hash-pinned numeric reached-created-targets.json; research only, no302 implementation.
- `Doc/Readable_BIN_Files/_bin_conversion_manifest.json` and Docs opcode index:1F4/1F5/20C/20D/20E catalog; actual offsets use300 per-script effective/Readable identity proof.
- OpenMaidEngine `vm-map/opcodes.toml`:1F4/1F5 described as markers/no-op headless. Kamidori native proof requires real nesting/clock/callback effects.20D surface/backbuffer split supports hypothesis;20E depth and initialization verified here against Kamidori.
- `NativeCanonicalTargets301Evidence` earlier guessed unrelated workers are not target opcode proof; use dispatch-named evidence above.

### Remaining acceptance

1. Canonical source1/2/14/70 (then197) share their actual texture with target binding, correct kind/capability and lifecycle/epoch; undefined content never fabricated.
2. Native shared depth/device/window/reset and actual clear outcomes. Preserve accepted color pixels and draw order.
3. Reached source/divided/font/glyph/bootstrap and manager-clock history, producer contents plus atomic/callback state save/replay, live factory/audio/input.
4. Corrected12-phase video including prehit, both battlers/status, entrances, swords, order/podests, intermediate HP and settled exchange; representative60FPS and save/RNG/replay/input/audio.
5. Corrected build plus mandatory user comparison. C4 remains gated.

## Physical primitive302 — 2026-10-07

32-bit kind1/2 texture and render target now share one actual GPU texture. Exact native usage/pool/level format verified. Explicit captured464 branch chooses kind2 opaque X8 versus alpha A8 fallback; current live native capability acquisition is not inferred. Fresh contents stay undefined; clear and target writes update shared logical content validity/version. One shared D16 context surface supports native flags3 clear without implicit select. Ordinary lock and independent target/source replacement reject. No canonical VM creator/epoch/current selection binding or producer save/factory installed yet.

Two fresh host .NET/fresh Unity9 profiles,23,003,221 assertions/5,750,784 pixels each;4,096 warm complete clear/draw/sample frames zero allocations/uploads and within16.67ms. Initial test's incorrect copy interpretation of blend1 corrected to native SRCALPHA/INVSRCALPHA using existing ordinary A8 draw reference and captured-byte sampler reference; no rendering change made to satisfy it. Final backend6,356,992 regression pixels identical. Artifacts:NativeCreatedTarget302Acceptance.json, NativeCreatedTarget302StrictFinal, NativeCreatedTarget302Unity and NativeCreatedTarget302FinalBackendRegression. CPP C593F2AACB71EF3B3F3D43E0EC2A39F052A0661C0F7CA5151E9EA9CBD7EE332B; development DLL29636662506AB4E340F69938E1995C5157760AB37CD9A444436DC9B52FE8F737. Shipping179 unchanged.

## Canonical producer epochs303 — 2026-10-07

Prepared creator accepts explicitly prepared32-bit kind1/2 profiles keyed by slot/dimensions/kind, sharing source and target tokens. Actual1F8 publishes geometry/kind/full bounds,42C0/7281 and undefined content. Same-owner target producer validates current canonical epoch and physical source/target identity. Direct clear initializes same source; actual1FA retires source draw binding while bound device texture remains clearable. External rebind invalidates reported canonical selection; stale geometry cannot select. Resetting recycled texture while still bound rejects: full separate retained texture lease remains required if reached. Future epoch may reuse already unbound prepared allocation with contents undefined until authored initialization.

Both .NET/fresh Unity3 profiles/6 cycles,393,280 assertions/98,304 pixels each; no active upload/grid/RNG changes, existing302 and full regressions pass. Source80 fixture collided with existing movie ownership; corrected to checked-empty880..882. Single-texture preparation guard now includes verified RT aliases, with identical division and physical-child checks. Dedicated wrapper:Test-NativeCreatedTargetOwners303.ps1; evidence:NativeCreatedTargetOwner303Acceptance.json. Actual20D/20E target-host binding, all selector/queue/backbuffer ownership, dynamic native projection, capability acquisition, source contents/native-clock bootstrap and save/factory/video/full gameplay remain open.

## Actual physical selected-target commands304 — 2026-10-07

Native selection now issues SetRenderTarget alone; actual GetViewport during inactive preparation confirms its reset to each destination. Existing230 exact single24/half-pixel projection is cached per physical target/token. Dynamic sprite begin/draw retains same selected destination and rejects target switch inside active batch. Fixed-destination path remains unchanged. Actual canonical1F8/20B/1FB/20D/20E/full20C sequence shares current source geometry, sampled GPU texture and selected destination; native clear defines contents, full present draws correct source rectangle/destination pixels, atomic present retains raw native clock and unheld present samples once. Explicit fixture has empty queue and disabled outer matrix; window/backbuffer/queued transitions are not substituted.

Agent test: PASS two fresh host .NET/fresh Unity3 selected destinations/6 actual full frames,3,194,919 checks/1,277,952 pixels each; dynamic versus accepted fixed sprite2,555,967 checks/638,976 pixels.4,096 warm select/clear/draw publications zero allocation/upload, within16.67ms; scoped cost only. Existing302/303 source-target/depth/epoch and full font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.5489ms. Fixture origin/Manager-clock failures retained and corrected without runtime timing change. Original/checkpoint/shipping hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeSelectedTarget304Acceptance.json.

Next: canonical raw-record queue traversal/suppression and shared selected-target ownership, then backbuffer/window, required source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Queue worker currently traverses legacy records; canonical raw range alone does not close queued draw ownership. Still-bound recreation/capability remain separate gates. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Canonical queued-target integration305 — 2026-10-07

Type0 queue worker now optionally traverses same canonical raw registry as full range. Signed underlay/range order, inactive range lookup and post-draw10000 suppression follow recovered48959C..489B1D; full range clears every stored suppression word. Queue physical targets validate current canonical source/target token and use same native selector/color-depth clear as actual20D/20E. Range/worker/queue/manager/physical target owners must match. Queued copied draw receives range-derived view flag; ordinary manager draw still forwards0. Legacy path remains accepted reference. Native source36/37/38 bootstrap/window/backbuffer/capability remain required; synthetic fixture does not establish authored initialization.

Agent test: PASS two fresh host .NET/fresh Unity18 full frames across3 shader levels/6 clocks,590,017 checks/147,456 pixels each against independent accepted legacy worker/direct physical draws. Signed keys, suppressed underlays, inactive range record, nonzero configured-view translation, queue target restoration and complete scene/manager/suppression tail verified. Foreign raw registry and same-size wrong canonical target reject before device mutation.128 warm complete queue/full-range frames zero allocation/upload/grid; Unity max1.0941ms, scoped workload only. Existing full302/303/304/source/font/movie/raw/save/frame suites PASS. Original/checkpoint/shipping/GPU hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeCanonicalQueue305Acceptance.json.

Next: recover native internal scratch36/37/window38 creation and backbuffer/window selected-target ownership, then required reached source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Retained bound recreation and capability remain separate gates. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Native scratch/window initialization306 — 2026-10-07

Static481D70/481C60 prove scratch36/37 use logical device44C/450 dimensions and kind2 below shader level2, kind1 at level2. Mode1 creates window38 from independent470/474 dimensions, kind2, selects/clears it then selects backbuffer. Requested shader0..2 overrides caps; other signed requests select native unsigned PixelShaderVersion thresholdsFFFF0100/FFFF0200. Native477C20 computes464 by CheckDeviceFormat(adapter0,device454,adapterFormat41C,usage0,TEXTURE3,X8R8G8B8=22), accepting all nonnegative HRESULTs. Existing default kind/capability guesses are forbidden.

Owned setup API now captures actual device shader/type and exact supplied adapter-format capability result; no active-frame device query permitted. Display-format query is explicit owned-device fact, not inferred original configuration. Native bootstrap value plan retains requested policy and separate logical/window geometry. Nine physical scratch/window profiles follow this captured capability and clear sampling alpha correctly. This does not install full native initialization or window/backbuffer publication.

Agent test: PASS two fresh host .NET/fresh Unity87,762 assertions/21,888 clear pixels each; shader threshold/override/mode/geometry/SETNS boundaries, repeat actual query and active-frame rejection. Existing canonical queue18 frames/147,456 pixels/128 zero-allocation warm frames plus full302/303/304/font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.2397ms. Original/checkpoint/shipping hashes unchanged; development DLL111EA5389EFD03E66C9434687C85008560A9DE099BB2DDD1C1942B2EC9DD6219. Evidence:Tools/Artifacts/CombatC3Animated/NativeTargetBootstrap306Acceptance.json. No representative gameplay60FPS or native video acceptance claimed.

Next: actual backbuffer/window38 selected-target ownership and recovered483390 publication/477A00 Present, then complete native source/divided/font/clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Still-bound recreation/reset remains separate gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Backbuffer/Present ownership307 — 2026-10-07

Prepared backbuffer now retains actual GetBackBuffer0 COM surface/description/readback; it is not a source texture or replacement render target. Native selection re-queries current device backbuffer and rejects changed surface identity before binding. Canonical target owner reports-1 only while actual surface remains selected; alias targets still validate current source epoch. Actual20D unsigned backbuffer operands, mode1 actual20E window38 clear/restore/backbuffer clear and full20C render/Present share this owner. Texture sampling/replacement of backbuffer rejects before destination/selection mutation. Diagnostic pixels captured before discard Present.

Native478160/477A00 recovered: active458==1 or ended460==0 skips physical Present; only literal S_OK succeeds. Non-device-lost results use explicit failure callback, including positive nonzero HRESULT. Device-lost88760868 calls recovered reset owner, nonzero reset result aborts; zero retries at most10 times. Ended460 retained after success. Actual device-reset implementation remains unsupported and throws if reached; no guessed recovery or silent retry policy.

Agent test: PASS two fresh host .NET/fresh Unity10,267 checks/4,096 window-clear/before-discard pixels and2 actual Presents each. Native scene guards, success/positive failure/lost retry order/10-attempt bound/reset abort and unchanged RNG/legacy publication tested. Existing306 profiles/305 canonical queue/304 target routing/302-303 source epochs plus full font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.2812ms. Original/checkpoint/shipping hashes unchanged; development DLL977D78CF181AA2D430828A6CEE7BFED34545AC63718A2F6A75B9731516880A7A. Evidence:Tools/Artifacts/CombatC3Animated/NativeBackbuffer307Acceptance.json. No production native video/gameplay60FPS acceptance claimed.

Next: recovered483390 direct source38 window publication, native window ONE/ZERO override and matrix/geometry ownership, then complete source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current physical backbuffer belongs to explicit owned diagnostic context; original geometry not inferred from it. Still-bound recreate/reset remains gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Direct window publication308 — 2026-10-07

Recovered483390 selects actual backbuffer, clears color/depth, begins shared scene, directly draws current source38 rectangle(0,0,470,474) through481FD0/47DAC0 and ends. Native outer0/mode1/backbuffer overrides blend to ONE/ZERO; prepared selector2 represents that override only, not arbitrary native blend2/3. Current source epoch/geometry and same target/raster/record owner required. Native copied-record4864E0 clears B58C before return: window publication starts from identity/outer/window matrices, never inherits last record/view transform. No invented retained draw record.

Agent test: PASS two fresh host .NET/fresh Unity16,400 assertions/4,096 exact pixels/four independent comparisons each. Full range redirects38, draws, publishes actual backbuffer and Presents; nonopaque alpha copy, scaling/translation, cropped/empty source bounds and nonzero preceding record matrix verified.128 complete warm frames zero allocation/upload/grid; Unity max0.3883ms, scoped synthetic workload only. Full prior physical/font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.1101ms. Original/checkpoint/shipping hashes unchanged; development DLL7AA324E7D410E58110A89BE0D064E08D0D41CA901B341DB08DDCEB20FE8B81EC. Evidence:Tools/Artifacts/CombatC3Animated/NativeWindowPublication308Acceptance.json. No native12-phase video or representative gameplay60FPS acceptance claimed.

Next: join recovered native window initialization and actual device/backbuffer parameters, then reached source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Geometry/capability in308 are explicit fixtures, not original settings. Still-bound recreate/reset remains gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Native device parameters309 — 2026-10-07

Recovered477C20 now produces explicit backbuffer parameters from existing canonical window initialization: logical versus window versus adapter branch order, adapter format, count1/no MSAA, windowed COPY3 versus fullscreen DISCARD1, automatic D16/Flags1, requested interval0..4→IMMEDIATE/ONE/TWO/THREE/FOUR. Unknown interval requires retained448. Native476E80 auto policy is HAL then REF, each hardware→software→mixed; explicit software2 mapping verified. Managed host additionally preserves caller FPU while recovered PC24 math remains explicit. Actual adapter0 snapshot and swap-chain parameter query stay inactive setup work. Physical host accepts owned hidden windowed contexts; fullscreen/reset remains separate, never alters desktop or installed preferences.

Agent test: PASS two fresh host .NET/fresh Unity9,437,473 assertions/2,359,296 color-clear/COPY-retention pixels each,90 numeric profiles/two actual HW/SW contexts. Actual swap-chain words, 1024×576 retained backbuffer, automatic-depth ownership and active-query rejection verified. Full-size range/source38/window publication with actual captured464 also PASS9,437,200 checks/2,359,296 exact pixels each;128 warm complete publications zero allocation/upload/grid,Unity max0.3139ms. Hidden diagnostic client window means this is scoped full-size raster work, not representative gameplay/scanout acceptance. Existing physical/font/movie/raw/save/frame suites PASS. Backend6,356,992 exact pixels PASS,max8.8636ms. Protected hashes unchanged; development DLLE4A494DEAE9173BB6EE8A544AC368CF9387FA225D482B81F305D6BF7908EA831. Evidence:Tools/Artifacts/CombatC3Animated/NativeDeviceParameters309Acceptance.json.

Next: actual shared scratch/window/source bootstrap and reached source/divided/font/native-clock history, versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Installed configuration remains untouched; settings require explicit owned snapshot. Still-bound recreate/reset remains gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.


## Shared native scratch/window resource branch310 — 2026-10-07

Native481D70 resource branch now shares exact source table, copied-record host, physical raster, target owner and creator. Cold preparation requires absent36/37/38 and rejects foreign owners. Initialization creates36 then37 with native shader-derived kind/logical dimensions, publishes B6C8/B6CC1, optionally creates38 with window dimensions/kind2, selects/clears38/restores actual backbuffer, then publishes B6D0=1. Canonical created/resource metadata and retained source epochs follow existing creator. Scratch textures remain undefined; only window38 gains defined clear contents. Cold stage cannot overwrite retained epochs. Sprite/material/light and reset remain separate owners; resource branch is not full startup acceptance.

Agent test: PASS two fresh host .NET/fresh Unity across all three shader levels,9,437,210 assertions/2,359,296 exact full-size publication pixels per level/run. Kind/geometry/created728/resource718/startup flags, undefined scratch versus cleared window, selected backbuffer and repeated cold-stage rejection verified.128 complete warm publications per level zero allocation/upload/grid and within16.67ms; explicit scoped workload. Existing309/308/307/306/305/304/full font/movie/raw/save/frame suites PASS. GPU unchanged from309; accepted6,356,992-pixel backend regression reused by pinned hash. Protected hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeScratchBootstrap310Acceptance.json. No native video or representative gameplay60FPS acceptance claimed.

Next: reached private source/divided/font/native-clock history, versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Static reset77890/lost-owner4789B0/restored-owner4832B0 recovered for later device lifecycle; reset stays unsupported, no guessed success. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

