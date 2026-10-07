# Native movie manager and graphics wait — 205–216

C3 OPEN; C4 gated. Shipping179 unchanged. Internal opt-in policy only; no production native presentation factory installed.

## Recovered contract

- Native `00411A40` samples one movie-manager clock at `00411C4A`, then visits slots0–999 in ascending order. Scheduled Run acknowledgment precedes `00404EC0` effect-pending sampling; fresh position/EOF handling follows. EOF does not retroactively clear that pass's sampled pending bit. Next completed bank pass clears it.
- `00469350` tests scheduled flags430 while pending424, otherwise retained440. Predicate `(flags & 5) == 4` stores requested volume46C=0 without disabling470; fresh backend Stop query then native IEEE-double seek to Stop−0.001 follows. Pending Run bypasses delay. Finish each slot before beginning next slot.
- Prepared native mode requires KMB4 controls12/13/14. Shipping KMB3 remains unchanged. Experimental x86 helper SHA256 `4D27ADB8E7997B882CB673FCB8E35455E50442C2DCFD63F4131EB8017DAEC9A3`; approved ordinary source13419 SHA256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`. All tests muted, hidden, owned; no audio audition or original-process execution.

## Implementation and proof

`Sys4PreparedBattleMovieRuntime` captures one clock across asynchronous Run continuation; cached wait query rejects outstanding Run/seek/effect work. Entire ascending force bank retains mutation barrier. Load rejects bank mutation before publication. Actual Run completions counted once, including forced pending starts. Required effect callbacks prepared with each lease. Retirement clears canonical ownership immediately, joins submitted native work, submits no later seek/Run, and reuses one retirement task per bridge.

Movie journal retains distinct native policy, cached wait, force-command and requested-volume observations. Volume changes replay at actual command/update ordinal; later slots remain untouched while earlier slot awaits its worker. Native schedule/Run fields replay only under typed native policy; old v1–v4 behavior stays unchanged. Physical movie factory restoration for native savev5 now occurs after saved outcome validation. This does not prove message/mouse/skip or audible input/audio host readiness.

Evidence: `Tools/Artifacts/CombatC3Animated/NativeMovieEffects206Joined` (two fresh .NET processes), `NativeMovieEffects206UnityJoined` (same test body, actual Unity64 Mono PASS108 checks), `NativeMovieEffects206JoinedRegression` (historical families and two217 exchange assertions, preceding final reentry correction). Physical test covers normal native Run/pre-EOF/next-pass pending, two delayed slots forced through fresh Stop/seek/Run in order, volume/enable ownership, serialized backend-free replay, bank mutation rejection and cancellation during submitted worker operation. Unity pending retirement joined in15.59ms in this isolated run; not gameplay FPS acceptance. Poll-dependent check/frame counts are diagnostic, not native-video timing acceptance.

Retained failures:205 x64 helper runtime preparation/retirement EOF (cause unproved);206 initial physical replay consumed future-ordinal volume too soon (fixed ordinal guard);206 pending-work retirement requested bridge retirement twice (fixed per-bridge task ownership). A reused regression artifact/save name rejected fresh save evidence; exchange wrapper now rejects existing evidence directories before launching. No failed evidence promotion.

Retirement correction proved: lifetime owner retires canonical records first, requests each owned bridge shutdown once, then joins submitted work and cleanup. Shared retirement task is published BEFORE bridge cancellation: Unity Mono can execute canceled control continuations synchronously and reenter the lifetime owner. First Unity pending-retirement run stalled and was terminated as an owned process; changed shutdown order then exposed duplicate cache insertion with exact Unity stack. Publishing first repaired it. Failed artifacts retained. Existing immediate owner retirement/generation rejection preserved; canceled native operations submit no continuation seek/Run.

## Next: native full-frame ownership

Native `00411A40` at `00411E7C–00411F3F` requires device word9D738 exactly1. Copy/device suppression9F6E8 bypasses clock/render preparation. View9D73C nonzero or A5198 mask0x2400 permits manager clock update; old B56C goes to B570, then captured movie-pass clock becomes B56C. Rendering additionally requires A5198 bit0x1000000 clear, local copy interlock clear, host635D8==0 or graphics-wait bit0x400 set, and `0040A660()==1` or consumed new movie picture.

`0040A660` returns dirtyB574!=0 or **any** record with ambient flag4, including inactive/suppressed records. `00404E90` consumes renderer5B4 new-picture flag; `00404EF0` tests renderer5B8 copy interlock. Do not substitute unconditional global animation updates or decoder activity for these owners.

207 frame gate implemented and tested:3723 predicate/clock checks in each fresh regression process; prepared gated GPU207Physical and actual Unity207Unity PASS30,234 checks/1,932,288 oracle pixels,768 actual VM pixels,3 compositions/768 pixels and zero active coordinator allocations. Foreign frame pass rejects before clock publication. Actual device/copy/new-picture/window producers remain unjoined; no production policy activation.

## 208 force-tail contract — recovered before implementation

`NativeForcedManagers208` exports0048A350/004900F0. `NativeForcedOwners208` bounded native caller instructions004126C0–00412790 establish exact owners/order: graphics force request and full-frame draw on host+4A884; then0048A350 on host+1401C (sound-effect scheduler),004900F0 on host+14500 (delayed voice), then ascending movie slots00469350.

0048A350 clears only ten active words418..43C plus aggregate pending4B8; start/delay/loop metadata and loaded/playing sound buffers stay intact.004900F0 clears only delayed-voice active41C; retained resource/delay/start/loop remain. Existing `Sys4DelayedVoiceState.Cancel` already matches. Add scheduler cancellation preserving every other field, and prepared graphics-wait host using exact VM transition/record/manager identities, retained frame clock, caller-owned skip setting and recorded native movie runtime. No default device/view/window or legacy movie substitution. Prove draw→SFX cancel→voice cancel→movie completion even when device Begin fails, plus replay/current save/RNG regressions.

Next: complete configured view, live transformed record/source/target/window ownership, recorded movie picture/copy producers and atomic session input/message/mouse/skip/PCM/voice/BGM policy before corrected player/native-video and same-build60FPS acceptance.

208 force host implemented.208EmptyBankVerified and208ImmediateReplay repeat all prior families/two217 exchange assertions, PASS20 host checks and13 movie-journal checks/process. Empty recorded movie cache is valid before first Load; force on empty bank issues no invented movie command. Immediate completed force Run is journaled/replayed at command boundary without an extra Update.208Unity prepared graphics host/actual VM GPU proof PASS;208UnityMovie same physical shared movie/replay/retirement body PASS104 checks. First host fixture loaded SFX but omitted Restart before checking retained playback; corrected fixture, failed evidence retained. No production activation.

## 209 configured-view review / 210 arithmetic requirement

Read-only209Sites scans effective BTL/FIELD only, emitting numeric operands/hashes and no strings. BTL SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404 has no229/22A/22C/22D/22F calls. FIELD SHA0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4 has seven: translation targets@32868/169272, scale target@33448, setup@202060, translation@202160, scale@202188, reset range@210768. These are script sites, not a claim every branch is reached.

NativeConfiguredView209 exports:478DD0 initializes embedded740-byte record430, resets range428/42C and dirtiesB574;478E00 writes raw range,478E30 writes pivot vector18..20; immediate scale478E60 updates current matrix6C and matrix-enabled68; timed scale478FB0 sets flag2/shared start34=0/delay3C/duration50/targetAC and pendingB57C=1. Constructor flags0 are valid for embedded view: finite helper79170 runs bit2 independently of ordinary layer active bit1. Thus ordinary per-record outer-filter gate cannot be reused unchanged.

Native79170@4794C3 onward stores signed elapsed/remaining integer weights as float, multiplies target/current matrix coefficients with stored products, stores sum, then multiplies by stored24-bit reciprocal of exact integer duration. Legacy SceneEntityState uses start+(target-start)*progress, which is not accepted as native intermediate-matrix arithmetic.210 deliverable: isolated explicit24 weighted-matrix helper against owned x86 arithmetic oracle before native view/live-matrix adoption. Preserve legacy/replay pixels; no silent replacement or interpolation approximation. Full embedded matrix/pivot/window offsets and callbacks remain open.

Current user test — optional: shipping `Ported Game/Build/KamidoriPort.exe` → Load Data → known leftward action → instant forecast → RMB, instant FIELD return. This is an available regression check, not a pause or request to test internal work. Mandatory corrected-build comparison remains pending agent-ready presentation.

## 210 corrected arithmetic / 211 embedded view

Native4797EC FILD duration / FDIVR ST0,ST2 / FSTP reciprocal then479810 FMULP proves stored reciprocal multiplication, not direct division of weighted sum. Initial210 and210MonoVerified were common-transcription agreement only; superseded. NativeMatrixBlend210Rational:24,180 independent exact-rational staged-rounding comparisons plus two identical owned x86 outputs; two .NET bodies PASS24,185 checks/zero allocations. NativeMatrixBlend210ReciprocalMono repeats corrected arithmetic on bundled32-bit Mono. NativeConfiguredView211Unity runs exact SAME shared bodies actual64-bit Mono:24,185 arithmetic and165 embedded-view checks/zero allocations. Finite normal-result domain only; unsupported nonfinite/subnormal arithmetic explicitly rejects. Helper cost is not gameplay FPS acceptance.

Sys4NativeConfiguredViewState remains unbound. Separate raw185-word embedded record constructor, signed range/pivot, current/target scale and translation matrices, and prepared local matrices follow native reset/setter/79170 state. Intermediate local matrices never overwrite retained base. Shared start resets when scheduling another channel. Nonpositive duration retains its raw word and never copies target; last completion resets shared finite/start and target matrices. Detached bit1 excludes force and pending; ambient bit4 does not exclude finite pending inside79170. Count0 skips entire helper, including start/pending. NativeConfiguredView211Regression repeats historical families/two217 exchange assertions PASS165 checks/process.

Finite color/rotation/atlas channels, adjusted pivot/window values, native matrix dispatch/order, B5D0 publication and VM attachment remain separate gates. No identity-view approximation installed. NativeMatrixComposition212 exports identify indirect matrix helper thunks, dispatch implementation still under review. Ghidra range export210Tail/210TailVerified incomplete/out-of-body files are invalid evidence;210TailBounded and211Immediate complete. Export-CombatServices now validates required DECOMPILATION output, because headless script error can retain process exit0.

## 212–215 configured-view composition, VM routing and window pivot

Native dispatch exports212Initialization/Tables/Base/Intel show current SSE policy004F91CE (not AMD3DNow004FBC99). Rows0/3 sum `(p0+p1)+(p2+p3)`; rows1/2 sum `((p0+p1)+p2)+p3`. NativeMatrixMath212 exact-rational32,800 coefficients/two identical owned x86 outputs/two .NET runs PASS98,404 shared checks; actual212Unity same body PASS, zero allocations. Current CPU supports SSE/SSE2, but original registry override/active dispatch not observed. Explicit prepared policy only.

PreparedConfiguredView213 performs retained B5D0 ownership, disabled Count0 skip, identity reset before required adjusted-pivot callback, T(-pivot), captured finite channel preparation, ordered scale/rotation/translation matrix multiplication, T(pivot). Same .NET/Unity test body PASS17 prepared checks plus165 raw state checks, zero allocations. Callback fixtures explicitly synthetic, not a window producer.

NativeConfiguredView214Vm PASS14 actual-VM checks:229/22A/22C/22D/22F/222 use owned embedded view under recorded owner graph; foreign owner rejects before clock/input/audio publication;229 reset/range writes precede invalid pivot failure; no unreached legacy view aging; numeric float operands supported and scale percentage retained.214Regression all historical families/two217 exchange assertions PASS. Effective FIELD209 global17041/17042/17049 and local21547/21550/21549/21556 cells are **integer** stores, not float stores; raw numeric decoder accepts both when native handler allows. Production saved boundary142,371 occurs after earlier FIELD view commands: must reconstruct native prefix/snapshot state before attaching. Reset/default view cannot stand in for retained state.

Current214Unity exits198 before compile with “No valid Unity Editor license found”; Hub refresh question pending. Do not promote prior213 Unity pass to current214/215 project acceptance. Earlier214Physical/214PhysicalVerified fail D3D9 creation stage3 HRESULT0x8876086A before drawing.215PhysicalDiagnostic instrumented fresh two-process shared GPU fixture PASS1,932,288 oracle pixels/process,768 actual VM pixels and3 compositions/768 pixels; zero coordinator allocations, same C2FE4988FE4B6468D8C2092D142B587BE4914BCF2A139E56D851B922C85B5E8C backend. Isolated native, managed/apphost/SDK/nested launcher and VFS/oracle-prefix creation pass. Failure cause remains unproved; no backend change.

NativeConfiguredPivot215 exports00477310/00416210/00416230 and79170 instructions recover branch order: outerB61C!=0 or selectedB548>=0 except38 bypasses window offsets; flag488!=0 supplies offsets0/factors1; mode48C==2/kind20..29 multiplies stored pivot/factor then FIADD exact integer offset; other mode2 FDIV exact FILD integer offset by stored factor then FADD pivot; other modes FILD integer plus pivot. Z retained. FILD conversion itself is exact, not prematurely float-rounded. NativeWindowPivot215Verified independently compares9,452 numeric cases/28,356 coefficients with rational arithmetic and two owned x86 instruction outputs; .NET shared body PASS28,360 checks/process, zero allocations. Explicit normal/finite domain guards retain unsupported cases as gates. Actual window geometry producer remains missing; helper does not invent OS/default geometry or prove live rendering.

Next: recover window state writers/retained geometry, prove native view prefix restoration, then live transformed record/source/target and movie picture/copy owners. Join complete input/message/mouse/skip/prepared PCM/voice/BGM session before corrected player,12 native-video phase and same-build60FPS/state/RNG/replay/save/input/audio acceptance. No optional user handoff.

215MonoVerified same28,360 shared checks twice PASS/zero allocations; initial bundled compiler rejected relational patterns, equivalent comparisons repair compile.215Regression all prior families and both217-assertion exchanges PASS. Failed compiler artifact retained. This bundled harness is not current full Unity Editor compilation.

## 216 required prepared window-pivot owner / current combined Unity proof

`Sys4PreparedWindowPivotHost` requires matching raw view/manager plus explicit outer composite, selected target and one retained numeric window snapshot producer. Native79170 short-circuit order enforced: outer bypass never reads selected/window, selected non38 never reads window, Count0 configured view never samples any producer. `CreateWindowAdjusted` rejects mismatched window/view graph before attachment. SAME shared .NET/actual Unity test body PASS15 checks: required geometry after B5D0 identity reset, exact offset/factor-derived composed matrix, raw pivot preservation, bypasses, flag488 overrides, Count0 retained matrix, missing/foreign owner rejection, zero allocations. VM14 test now uses typed owner with outer bypass/throwing physical callbacks; GPU disabled-view fixture throws on every unexpected geometry/target/composite read.

216Regression all prior families/two217 exchange assertions PASS byte-identically.216Physical two fresh processes PASS1,932,288 GPU oracle pixels plus768 VM pixels/process, zero allocations.216UnityFinal actual Unity6000.5.8f1 normal licensing access compiles current full project and runs GPU/renderer plus all shared numeric/view/VM bodies:1,932,288 GPU pixels,768 VM pixels,3 compositions/768 pixels;24,185 weighted arithmetic/98,404 SSE arithmetic/165 view state/17 prepared view/14 VM/28,360 window arithmetic/15 prepared window-owner checks PASS, reported active allocations0.214 license failure remains historical;216 resolves entitlements without user Hub refresh. Restricted context failed; normal licensing access passed. Do not infer earlier GPU creation failure cause from this licensing result.

216 native writer scan/export recovers00476820 geometry update,00477C20 device/window initialization,00477350 adjusted offset getter and004063E0 settings sources. Retained fields include logical44C/450, physical470/474, requested47C/480, virtual478, AspectMode484, bypass488, mode48C, offsets490/494, viewport498/49C, matrix4A0 and factors4E0/4E4. Disassembly/export complete; decompiler inferred float stack variables do not replace instruction rounding evidence. Nonvirtual branch uses signed wrapped subtraction/divide-by-two truncation, ignores supplied update dimensions and retains matrix. Mode2 uses stored single size ratios, native aspect comparison, staged x87 multiplication/subtraction/half and truncation for centering, or nonuniform scale when AspectMode!=0. Modes0/1 use required retained/display dimensions; not implemented as guessed geometry.

Numeric-only216 catalog scan SHA0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652 confirms CREATEOBJECT2,SCREENX1024,SCREENY576. Requested display keys absent; initializer reads separate display preferences. No installed preferences/registry, protected saves, original process or unknown content inspection. Physical host geometry/default/settings producers remain OPEN; prepared snapshot callback is required, not invented. Saved boundary142,371 still requires native view prefix/snapshot reconstruction before production activation.

Current acceptance: PreparedWindowPivot216Acceptance.json. Next: prove native settings/default/window-size and view-prefix producers, then live transformed record/source/target/movie copy and complete recorded session input/audio policy. No optional user handoff; mandatory gameplay comparison only after corrected build and full native-video/performance/state/save/RNG/replay/input/audio gates.

### Historical C3 static native view-prefix recovery217 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue autonomously until concrete corrected build requires mandatory user comparison. No production native presentation factory installed.

217 recovers static embedded view at actual saved input boundary142,371. Numeric-only trace records81 reached229/22A/22C/22D/22F commands. Last229 resets earlier timed pans, then22C sets translation262/-262/0 and22A sets scale80/80/100; retained range1/49999 and pivot250/550/0. Conservative prefix mirror rejects unresolved operands, still-timed channels, unobserved legacy mutation, foreign owners and partial setup. Never adopts legacy animation completion as native timing proof. Raw185-word view restoration leaves gameplay/RNG, legacy counters and save format unchanged; retained B5D0/window/manager state remains separate.

Owned x86 and independent exact-rational construction PASS81 commands/187 record-and-range words. Shared .NET and actual Unity prefix tests PASS198 checks; fresh native savev5 replay PASS203 checks including all restored words/range.217Regression all prior families and both217-assertion exchanges PASS byte-identically.217UnityVerified current full-project compilation and combined GPU/renderer/view/window/arithmetic/prefix/save tests PASS:1,932,288 GPU pixels,768 actual VM pixels,3 compositions/768 pixels; reported active allocations0. First217Unity compile failed on test-only WorkspaceRoot API mismatch; explicit fixture path repairs shared harness. Failure retained. Original/checkpoint/bak/shipping hashes unchanged.

Scope: static raw view prefix proved; retained B5D0, live window settings/default/size/recalculation producers, transformed records/sources/targets and production presentation remain OPEN. Current Unity/GPU proof is scoped; no native-video or representative gameplay60FPS acceptance. Existing intentional timing, input, audio, RNG, replay/save and pixel gates remain. Next: recover native window initialization/settings and retained view composition, then live record/movie copy and complete session policy. Urgent postcombat graphics/window/fullscreen/resolution/movement/Control/SP/FS gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped217 native/.NET/current Unity/GPU/fresh replay/regression. Current user test optional: shipping179, Load Data, known leftward action, instant forecast, RMB instant FIELD return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeConfiguredView217Acceptance.json.


### Historical C3 retained numeric window geometry218 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until concrete corrected build needs mandatory user comparison. No production native presentation factory installed.

218 implements00476820 retained numeric geometry: nonvirtual signed centering preserves supplied/requested fields and raw matrix; virtual modes0/1/2 recover fitted sizes, explicit24 ratios, aspect branches, staged centering/truncation, viewport, scale matrix and factors. Unknown virtual modes reset matrix/requested dimensions while retaining other fields. Sizes/settings required from owning host. Proved virtual size domain1..16,777,216; unsupported arithmetic rejects before mutation. No OS/default/preference substitution.

Owned x86 and independent rational oracle PASS4,410 cases/141,120 retained words, two identical outputs. Shared .NET/current Unity PASS145,534 checks, zero prewarmed update/snapshot allocations.218Regression all prior families/two217-assertion exchanges PASS byte-identically.218UnityVerified current compilation/all shared view/window/arithmetic tests plus198 prefix/203 fresh native replay checks PASS. First native compile failed on MASM reserved size operand; repaired integerSize name. First Unity snapshot fixture incorrectly demanded signaling-NaN payload retention through Mono float fields; raw32-word state stays exact, finite geometry bit-exact, unsupported NaNs rejected by pivot arithmetic. Failed evidence retained.

Native218 exports00471270/0042DD80 prove initial display ScreenMode/VirtualFullScreen/AspectMode/FullScreenWidth/FullScreenHeight/VirtualFullScreenType defaults all0; stored preferences may override. Installed preferences never read.219 exports00477B20/004773A0/004130E0 retained for initialization/size selection review. Actual settings/adapter/client-size provider, retained B5D0 and live presentation remain OPEN. No backend/shipping change.217 GPU proof historical scoped evidence; no native-video/gameplay60FPS acceptance.

Next: bind numeric initialization to required settings/adapter dimensions, then retained view composition/live record/source/target/movie copy and complete input/audio session. Corrected build must pass12 native-video phases plus performance/state/RNG/replay/save/input/audio gates. Urgent postcombat queue unchanged.

Agent test: PASS scoped218 native/rational/.NET/current Unity/fresh replay/regression. Current user test optional: shipping179, Load Data, known leftward action, instant forecast, RMB instant FIELD return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeWindowGeometry218Acceptance.json.


### Historical C3 native window precision / first view pass219-220 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until concrete corrected build requires mandatory comparison. No production native presentation factory installed.

219 recovers six display defaults, required numeric initialization/adapter/selection order and explicit FPU ownership. Native CRT0055F1CB sets53-bit precision through00568BD2 before D3D creation later establishes24-bit policy. Geometry-before-device initialization cannot silently use runtime24. Prepared geometry now supports explicit24/53 profiles; caller must select initialization precision. Owned x86 and independent rational oracle PASS4,410 cases/141,120 words per profile, two repeats; seven cases differ. Shared .NET/current Unity PASS145,534 checks per profile, zero active update/snapshot allocations. Required numeric initialization/default/provider-order tests PASS15 per profile using effective logical1024x576. Platform adapter/selected-mode enumeration, installed preferences, client-size/reset and actual host FPU producer remain unjoined. Source settings remain explicit, not guessed from screenshots.

220 allows recovered active static view to initialize B5D0 through its first complete captured owner pass. Attachment exposes no seeded retained matrix; matrix reads reject until ready; failed source cannot publish temporary identity. Disabled/timed prefixes require retained recovery. Current actual saved raw prefix passes195 readiness/185 preserved-word checks; prepared window/selection inputs are synthetic. No historical B5D0 reconstruction or production bootstrap acceptance claimed. Existing warm retained-matrix path unchanged.

NativeWindowPrecision219Unity and PreparedFirstViewPass220Unity current project compilations/shared arithmetic/view/window/prefix/save tests PASS;198 prefix and203 fresh native replay checks retain original words/range/state/RNG.220Regression all prior families and both217-assertion exchanges PASS byte-identically. Protected original/Quick/bak/shipping hashes unchanged. First219Unity wrapper failed because count edit accidentally changed165 to155; test report itself165/zero allocations; exact guard repaired. Earlier219Shared wrapper expected16 checks versus actual15; corrected and retained failures. No gameplay/native-video/FPS acceptance from these scoped proofs; GPU backend unchanged,217 GPU evidence historical.

Next: join live configured range to prepared queue owner, then native per-record matrix/source/target and movie picture/copy ownership; complete recorded input/audio session before corrected player and12 native-video plus60FPS/state/RNG/replay/save/input/audio gates. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped219-220 native/rational/.NET/current Unity/first-pass/fresh replay/regression. Current user test optional: shipping179, Load Data, known leftward action, instant forecast, RMB instant FIELD return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/PreparedFirstViewPass220Acceptance.json.



### Historical C3 live configured queue range221 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue autonomously until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared type0 queue now reads live configured first428/count42C from the same graphics-manager owner. Attachment rejects missing/foreign owners before physical queries; range host rejects omitted or different prepared view before publication. Native command FirstA14 determines both scratch-group view masks, including signed overflow. Fixed-range fixtures remain available for their scoped proofs.

221Physical two fresh .NET processes and221Unity current full-project compilation PASS1,932,288 GPU pixel comparisons/process,768 actual-VM pixels and zero active coordinator allocations. Unity renderer PASS3 compositions/768 pixels. New live range tests PASS13 checks per shader level0/1/2; existing arithmetic/window24+53/initialization15/prefix198/first-pass195/fresh native save203 checks PASS.221Regression prior families and both217-assertion exchanges PASS byte-identically; protected originals/checkpoints/shipping unchanged. Physical reports were individually checked; wrapper report guards added afterward, before Unity verification. No backend change or new transformed-record/native-video/gameplay60FPS acceptance.

Next: recover native per-record matrix and copied-record/source/target ownership; ordinary legacy interpolation is not accepted native matrix evidence. Join movie picture/copy and complete input/audio policy before concrete corrected player and12 native-video plus60FPS/state/RNG/replay/save/input/audio gates. Urgent postcombat graphics/window/fullscreen/resolution/movement/Control/SP/FS gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped221 physical/current Unity/regression. Current user test optional: shipping179, Load Data, known leftward action, instant forecast, RMB instant FIELD return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/PreparedQueueView221Acceptance.json.



### Historical C3 copied native record matrices222 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until concrete corrected build requires mandatory comparison. No production native presentation factory installed.

Native4864E0 copies185 raw words before79170 evaluation and commits updated copy only after draw. New internal copied-record owner retains all supplied words independently; immediate anchor/draw-position/scale/translation setters and reached finite scale/translation matrices preserve current/target/local distinctions, shared zero start, unsigned delay/deadline, force/detach and ambient finite pending. Ordinary inactive timed setters write nothing. Required perspective and unsupported positive color/rotation/atlas channels reject before mutation. No legacy elapsed-clock adoption or raw record reconstruction from scene vectors.

Prepared record matrix host composes T(-adjusted anchor), scale, retained raw rotation, translation, T(anchor) with independently proved native SSE arithmetic. Required window/projection callbacks remain synthetic; no ambient evaluator, configured-view append, source rectangle/color/pixel/resource draw or post-draw registry commit joined. Unready/failed passes expose no seeded matrix. Native generated rotation and special mode2/kind20..29 decomposition remain separate gates.

222ComposedShared two .NET processes and222ComposedUnity actual current project compilation PASS236 shared checks/zero active finite and composition allocations. Existing Unity arithmetic/window24+53/initialization/prefix198/first-pass195/fresh native save203 checks PASS.222Regression prior families and both217-assertion exchanges PASS byte-identically; protected saves/original/shipping unchanged. Native code exports and numeric-only actual saved-prefix trace:11,214 relevant commands,293 live records, no currently finite records, input142,371/RNG2888055511. Static BTL has5 scale/32 translation animation sites; source/reference hashes retained. No new GPU/player/native-video/gameplay60FPS acceptance;221 GPU evidence remains scoped historical.

Next: recover native generated rotation/ambient and required window/projection branches; join copied-record source/target lifetime and exact post-draw writeback, actual VM/prefix/replay owners. Complete movie picture/copy and input/audio policy before corrected player and12 native-video plus60FPS/state/RNG/replay/save/input/audio gates. Urgent postcombat graphics/window/fullscreen/resolution/movement/Control/SP/FS gauges/ready save<=2s unchanged.

Agent test: PASS scoped222 native evidence/numeric observation/.NET/current Unity/regression. Current user test optional: shipping179, Load Data, known leftward action, instant forecast, RMB instant FIELD return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordMatrices222Acceptance.json; design: Doc/CombatNativeRecordMatrices.md.



### Historical C3 native generated rotation223 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native rotation dispatch492E3D retains scalar492E66 FSINCOS under explicit SSE policy; normalization4915AA uses SSE49304 RSQRTSS/refinement. Angle conversion uses stored-single pi0057FDD0, staged24 multiply and divide180. New owned pure hardware helper preserves caller x87 control word; no managed sine/cosine approximation. Prepared rotation uses independent24 stored arithmetic and caller-owned scratch. Explicit finite/normal and bounded angle domain; original process/registry dispatch not observed. Other dispatch profiles remain gates.

Owned x86/independent rational oracle PASS6,283 angles/100,528 matrix coefficients, two identical outputs. Hardware sine/cosine/normalization witnesses are native CPU instruction evidence, not a CPU-independent mathematical transcendental oracle. Two .NET processes/current Unity PASS138,233 checks, zero active allocations/control word unchanged; generated immediate/timed rotation setters retain separate axis/degrees/current/target fields and reject arithmetic before raw mutation. Combined copied-record suite now255 checks. Timed rotation evaluation, ambient, finite color/atlas, projection/source/physical draw/VM/prefix/writeback remain unjoined. Source scope is internal, not rendered/native-video acceptance.

223Unity current compilation/existing matrix/window24+53/initialization/prefix198/first-pass195/fresh native save203 checks PASS;223Regression all prior families/both217-assertion exchanges PASS byte-identically. New sys4_rotation_math.dll ABI1 SHA9A0D5AC5A61F248DD32D9085F63CA6C6B6FE1B99C0D1455F386B864729B94032; existing raster/integer/movie backend and protected original/checkpoint/shipping hashes unchanged. No new GPU/player/native-video/gameplay60FPS acceptance.

Next: join native finite color/atlas local output (including239 Crossed Swords) and ambient/required window/projection branches, then copied-record source/target lifetime/post-draw writeback and live VM/prefix/replay owners. Full movie picture/copy/input/audio policy and corrected12-phase native-video/60FPS/state/RNG/replay/save/input/audio gates still required. Postcombat urgent queue unchanged.

Agent test: PASS scoped223 native/rational/hardware/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRotationMath223Acceptance.json.



### Historical C3 finite local color/atlas224 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Copied native record now retains local prepared color/source rectangle separately from raw current/target fields.79170 finite color and239 atlas preserve native unsigned32 multiply-wrap/division, strict delayed visibility, shared zero start, coupled pending, force/detach, endpoint raw writeback and target-white reset. Inactive setters write nothing; invalid positive atlas metadata and unjoined perspective/finite rotation reject before raw mutation. Prepared getters reject incomplete preparation. Native word4 is source binding ID from1FB, distinct from asset kind.

Owned x86/independent integer oracle PASS2,048 cases/393,216 words, two identical outputs. Two .NET processes/current Unity PASS393,222 checks, zero active color/atlas/matrix allocations. Authored Crossed Swords239 delay0/duration1000/28frames/7columns/flags0 tested with synthetic128 rectangle: strict initial hiding, intermediate frame14 and final collapse/raw writeback/wait completion. No source pixels decoded or rendered acceptance inferred. Copied-record composition suite254 checks; native rotation138,233 checks/current geometry24+53/prefix198/first-pass195/fresh native save203 PASS.224Regression prior families/both217-assertion exchanges byte-identical; protected originals/checkpoints/shipping/backends unchanged.

Next: recover ambient record outputs and required window/projection branches, then source/target lifetime, native geometry/physical draw/post-draw writeback and live VM/prefix/replay owners. Finite rotation evaluation remains a generic gate; effective BTL and saved trace contain no21F. Complete movie picture/copy/input/audio policy before corrected12-phase native-video/60FPS/state/RNG/replay/save/input/audio gates. Postcombat urgent graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped224 native/integer/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordColorAtlas224Acceptance.json.


### Historical C3 copied ambient record outputs225-226 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Copied-record ambient evaluation now follows finite preparation with separate five captured start clocks, unsigned32 color/atlas arithmetic, identity-to-target scale/translation, native generated rotation, odd-period overshoot and signed matrix-weight wrap. Ambient never raises finite PendingB57C; atlas dirties only when current/previous integer source frames differ. Opcode230 clears ambient4, atlas start21C and five periods220..230 while retaining four other starts and targets; existing-record reset does not dirty. Native assembly corrects decompiler float aliases. Required ambient pivot owner preserves outer bypass and offset-before-selected acquisition; selected38 applies offsets only in mode1. Complete finite/ambient pivot composition uses proved SSE arithmetic without skipping atlas-only pivot multiplications. Missing/foreign owners, invalid atlas metadata and unjoined perspective decomposition reject; no guessed OS geometry.

225 owned x86/independent rational oracle PASS10,000 pivots/30,000 coefficients; two .NET/current Unity PASS30,015 checks.226 owned x86/independent integer/rational24 oracle PASS2,048 mixed finite/ambient cases/503,808 words, two identical outputs; rotation primitives remain native CPU witnesses. Final two .NET/current Unity PASS469,393 checks, zero allocations with all five ambient channels and complete matrix composition active. Existing finite local393,222/rotation138,233/copied-record254/view/window24+53/prefix198/first-pass195/fresh save203 suites PASS.226Regression all prior families/both217-assertion exchanges byte-identical; this regression preceded reset correction, which final .NET/current Unity directly verify. Initial226Unity retained; native230 reset review corrected its overbroad start clearing before acceptance. Protected originals/checkpoints/shipping/backends unchanged. No new physical transformed-draw/native-video/gameplay60FPS acceptance.

Expanded effective BTL/FIELD numeric census includes202/203/233..235/239. BTL has32 timed colors/40 immediate colors/two finite atlases and no230..235; saved prefix still reaches12 resets/613 ambient atlases/five ambient colors. Legacy native flags do not expose that ambient owner; do not infer absence or reconstruct clocks from legacy elapsed values. Source binding word4 differs from asset kind.

Next: bind native copied-record/source/target lifetime, full geometry/physical draw/post-draw writeback and actual VM/prefix/replay owners; preserve required projection branch and movie picture/copy/input/audio gates. Corrected12-phase native-video and60FPS/state/RNG/replay/save/input/audio acceptance still required. Postcombat urgent graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped225-226 native/integer/rational/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordAmbient226Acceptance.json.


### Historical C3 prepared GPU source lifetime227 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared raster now retains source-upload tokens separately from target/effect tokens. Successful upload replaces identity; failed upload preserves old native source/token; missing/foreign/replaced resources reject through explicit reached RequireSource. Token dimensions/edge are upload facts, not native source clip bounds. Native47DAC0 looks up live A5A8 binding at draw entry; copied185-word record does not carry source pointer. Actual live binding/source bounds and physical draw remain unjoined.

227Physical two fresh .NET processes/current227Unity PASS1,932,288 GPU pixels/process,768 actual-VM pixels; Unity renderer3 compositions/768 pixels. Real resource replacement/failure suite PASS7 checks/zero active allocations; complete coordinator zero allocations. Current Unity225-226 ambient469,393/pivot30,015 and all finite/rotation/window24+53/view/prefix198/fresh native save203 suites PASS. Prior226 numeric exchanges byte-identical; protected originals/checkpoints/shipping/native backend unchanged. Scoped synthetic composition proof, no native-video/transformed-record/gameplay60FPS acceptance.

Next: recover native source clipping/4x4 geometry/window branches and draw/post-draw writeback, then actual VM/prefix/source registry/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped227 repeated GPU/current Unity/resource lifecycle/shared save proofs.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedSourceLifetime227Acceptance.json.


### Historical C3 native sprite source clipping228 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

47DAC0 local source clipping now preserves signed-wrapped differences, stored24 integer-to-float deltas, authored +0 on unused position axes, right/bottom clamps then optional doubled-offset expansion with signed32 wrap and final empty-success decision. Supplied native source41C..428 bounds required; upload dimensions never substituted. Pure local result cannot alter raw185 copied record. Bounded native assembly rejects decompiler float-to-int aliases. Full source/window producer and sprite matrix/quad/raster remain unjoined.

Owned x86/independent integer-rational oracle PASS8,320 cases/66,560 words, two identical outputs; two .NET/current Unity PASS66,565 checks/zero active allocations. Current Unity finite/ambient/window24+53/view/static-prefix/fresh native save suites PASS.227 GPU/resource-lifetime proof remains historical scoped1,932,288 pixels/process plus768 VM/renderer pixels; no backend change. Protected originals/checkpoints/shipping unchanged. No native-video/transformed-record/gameplay60FPS acceptance.

Next: recover exact sprite vertex/4x4 transformation and required source/window branches, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio gates. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped228 numeric oracle/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteClip228Acceptance.json.


### Historical C3 native sprite coordinate array229 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native sprite coordinate array now preserves in-place stride24 XYZ/color/UV, opaque fields and untouched tail. Explicit threshold10/12 selects native four-vertex sums versus scalar remainder. Scalar uses paired x/y and z/translation; bulk sequentially adds z then translation. Hardware RCPPS estimate followed by stored32 refinement2*r-(r*w)*r and XYZ multiply retained; no exact division/affine substitute. Zero-W/nonfinite/subnormal arithmetic and unproved thresholds reject. New owned pure sys4_sprite_math.dll ABI1 SHA FB2C6D7C10E7717B38046882F8356BD494C351FDB238B59345894C7A19CBACC3; existing rotation/raster/integer/movie backends unchanged. Prepare resolves ABI/estimate binding before active work. Actual native process dispatch/batch/flush owner remains unjoined.

Owned x86/independent rational32 oracle PASS4,096 cases/655,360 words, two identical outputs;3,569 threshold-profile differences exposed. Hardware reciprocal estimates are CPU witnesses, not CPU-independent mathematical oracle. Two .NET/current Unity PASS655,366 checks/zero active allocations. Current Unity clipping66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping unchanged.227 physical GPU evidence remains scoped historical; no native-video/transformed-record/gameplay60FPS acceptance.

Next: native sprite quad/UV and viewport projection, actual source/window/batch owners, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped229 owned CPU/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteTransform229Acceptance.json.


### Historical C3 native sprite quad/UV and projection230 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native no-center Draw now preserves TL/BL/TR/BR stride24 XYZ/color/UV, signed width/height and cached texture reciprocals before exact integer UV products. Begin16 projection retains supplied viewport offsets and authored half-pixel terms with staged24 arithmetic. Required texture/viewport facts are explicit; upload/window dimensions never substituted. Unsupported integer/nonfinite/subnormal domains reject before publication. Actual source, viewport, batch/flush and physical draw owners remain unjoined.

Owned x86/independent rational24 PASS4,096 cases/172,032 words, two identical outputs;234 direct UV division differences exposed. Two .NET/current Unity PASS172,039 checks/zero active allocations. Current Unity coordinate655,366/clipping66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No native-video/transformed-record/gameplay60FPS acceptance.

Next: actual source/window/viewport and SetTransform/Begin/Flush/End ownership, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped230 native/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteGeometry230Acceptance.json.


### Historical C3 native CPU sprite batch ownership231 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared Begin16 CPU queue now transforms pending vertices under previous matrix before SetTransform replacement, advances retained cursor, skips exact numeric identity (signed zero accepted), and preserves contiguous texture order at Flush/End. Incremental transforms retain original explicit10/12 scalar/bulk threshold and operate from reached cursor without touching earlier vertices. Required initial matrix, fixed prepared capacity, opaque texture identity and synchronous borrowed-buffer sink. Failed preparation/submission requires retirement. Actual source lifetime, device states, native ring-buffer offsets and failure/HRESULT behavior remain unjoined.

Two .NET/current Unity PASS1,860 independent229 native/rational fixture cases/202,004 batch checks; coordinate suite655,366 checks also PASS after range overload. Zero active allocations including nonidentity transforms. Current Unity quad172,039/clip66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. Initial231 shared run exposed wrong fixture filename; corrected before acceptance. No physical batch/native-video/gameplay60FPS acceptance.

Next: native divided-source child traversal/clipping/position, actual source/window/viewport/device and physical draw/post-draw registry writeback; live VM/prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped231 CPU ownership/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteBatch231Acceptance.json.


### Historical C3 native divided-source traversal232 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared431EB0 traversal now preserves row-major source children, original X reset per row, stored24 accumulated X/Y advances, copied Z=+0 and required actual texture dimensions before cached UV products. Correct earlier177 child-clamping assumption:46B240 forwards RECT directly to Sprite.Draw; sampler clamps out-of-range UVs. Supplied positive in-grid source/division/child facts required. Child identity list retained independently; zero active allocations. Actual live source/division/capability/texture producer and physical drawing remain unjoined.

Owned x86/independent rational24 PASS2,048 cases/1,050,624 words/two identical outputs;36 accumulated-position differences and1,213 rectangles outside actual child dimensions exposed. Two .NET/current Unity PASS1,052,678 checks/zero active allocations. Current batch202,004/coordinate655,366/quad172,039/clip66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No physical/native-video/gameplay60FPS acceptance.

Next: native XYZ/UV physical draw and actual source/window/viewport/device owners, post-draw copied-record registry writeback, live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped232 native/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeDividedSource232Acceptance.json.


### Historical C3 full XYZ/UV physical sprite path233 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Owned target raster ABI2 now provides optional sprite-vertices extension ABI1: required source/target tokens, actual child dimensions, stride24 XYZ/color/UV and explicit projection16. Native triangle order0/1/2,2/1/3 retained; fixed-function identity world/view, linear/clamp and source-alpha selector0/1. Index/state resources prepared before active use; source replacement rejects before output mutation; inherited depth state retained and cached state restored after draw. Native source/window/viewport/device producers, buffer locks and HRESULT policy remain gates.

Separate native-shaped D3D vertex/index-buffer oracle versus repeated .NET/current Unity PASS128 synthetic batches/393,216 pixels/process, zero active managed allocations; partial children, outside UV, alpha0/1, Z clipping and packet offsets covered. Same-context old ABI2 pixels exact after XYZ state restoration. Current Unity submission p95 0.0124ms/max0.0276ms; synthetic cost only, not gameplay60FPS acceptance. Rebuilt backend SHA B481548B70EEEBA663D0302AC4A0F10BC55B89C31525D726CF71326DB5BC1323. Prior GPU queue/fade1932288 pixels/process,768 VM pixels and Unity3x256 composition; current arithmetic/divided/batch/window/prefix/fresh native save203 PASS. Original/checkpoint/shipping hashes unchanged. Initial fixture path/child-count mistakes corrected; no native-video acceptance.

Next: connect prepared divided-source/CPU batch/physical sink with explicit owner identity, then native source/window/viewport/device and post-draw copied-record registry writeback; live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped233 independent physical oracle/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteVertices233Acceptance.json.


### Historical C3 connected prepared source/CPU/GPU234 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

One prepared owner now connects divided-source232, quad230, CPU batch231 and physical XYZ/UV233. Child bindings retain actual queried texture dimensions and owning host identity; foreign/forged children, changed upload division and replaced source/target reject. Explicit supplied projection/matrix/capacity/dispatch and successful captured outer scene required; synchronous borrowed buffer consumed before return. All immutable geometry/bindings prepared before gameplay. Original source/window/device/registry owners and factory remain unjoined.

Independent integer/rational24 traversal plus rational32 CPU arithmetic using pinned RCPPS hardware witnesses, separate native-shaped D3D buffers, two .NET/current Unity PASS64 complete multi-child/nonidentity/homogeneous frames/196,608 pixels/process;136 ownership checks, zero active allocations. Current Unity complete submission p950.0942ms/max8.3849ms, synthetic only. Existing full XYZ393,216/queue-fade1,932,288/VM768/Unity composition768 pixels and current arithmetic/window/prefix/fresh native save203 suites PASS. Backend ABI2/extension1 SHA B481548B70EEEBA663D0302AC4A0F10BC55B89C31525D726CF71326DB5BC1323 unchanged since233. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: native raw record registry initialization/creation/reset/copy and post-draw writeback, then live source/window/viewport/device/VM prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped234 connected synthetic CPU/GPU/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedSpriteConnection234Acceptance.json.


### Historical C3 native record initializer/copied registry235 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Shared478A40 initializer overwrites all185 words with native white/eight-matrix defaults; configured view now uses same initializer without changing reset dirtiness. Registry ensure preserves existing slot identity/raw words, creates initialized missing signed-key slots and dirties once. One reusable copied owner retains registry until draw returns, then commits all185 even when physical draw reports false. Inactive slots skip; foreign host/missing direct lookup/reentry/unsupported exception/raw mutation reject. Native unchecked missing map insertion is undefined and never recreated. Reset/invalidate/copy/VM/source/window/physical host remain unjoined.

Owned native-shaped initializer/independent integer oracle PASS1,024 cases/190,464 words/two outputs; two .NET/current Unity PASS189,640 checks/zero existing-slot draw allocations. Initial sorted-map lookup allocated24 bytes/call; retained diagnostic and replaced hot lookup with dictionary plus signed key list prepared only at creation. Current Unity connected/full XYZ/queue/fade pixels, arithmetic/window/prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No native-video/gameplay60FPS acceptance.

Next: native record reset/invalidation/copy/query lifecycle and authentic VM setter ownership, then live source/window/viewport/device and movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped235 integer/raw/copied ownership/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordRegistry235Acceptance.json.


### Scoped236 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native raw registry supports reset/erase/copy/swap/active source query. Reset preserves pending/both clocks, clears Dirty/Force/Origin/Delay and conditionally all flags on10000. Erase dirties only present slots; signed range overflow preserved through sparse traversal. Clone copies all185; missing source creates nothing. Swap preserves existing slot identities; sole record moves by payload copy; all branches dirty. Actual VM/setter/source/window/physical owners remain unjoined.

Two .NET/current Unity PASS214,902 checks including3,000 independent lifecycle model steps, raw payloads, reset/transition aliases, signed overflow and zero hot allocations. Current Unity connected/full XYZ/queue/fade/arithmetic/window/prefix/fresh save203 regressions PASS. Numeric authentic saved-prefix observer retains142,371 inputs/RNG2888055511. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: authentic VM operand order and complete raw setter/prefix ownership, then live source/window/viewport/device and movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped236 raw lifecycle/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordLifecycle236Acceptance.json.

### Scoped237 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM1F7/21D/214 now publishes progress5 before operand2 then operand1;215 progress precedes source lookup/write. Both renderer/scene retirement retain native signed-end comparison: wrapped positive range empty, count<=1 single erase. Successful ordinary commands preserve state. Native raw registry236 retains complete lifecycle ownership; live raw setter/source/window/physical graph remains unjoined.

Two .NET/current Unity PASS30 actual VM order/progress/error/range checks plus combined raw/GPU/arithmetic/window/prefix/fresh save203 suites. Authentic replay inputs142,371/RNG2888055511 preserved. Both217-assertion exchanges PASS/byte-identical; fixture SHA2CDFCD2F3CA7B14C7237E672DBF9978B79AF7E2944066309890CDADADE9E08C0 unchanged. Regression first failed because old oracle expected unsigned wrapped erase; corrected oracle uses signed native843C0 comparison, failure retained. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: complete required sprite window-position/matrix/source policy and raw VM setter/prefix ownership, then movie picture-copy/input/audio before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped237 actual VM/.NET/current Unity/GPU/save/exchange regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordLifecycle237Acceptance.json.

### Scoped238 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native47DAC0 no-center position now retains outer/selected/source/window branches, source20..29 FMUL/FADD(+0.5)/truncate/FILD24 and ordinary offset/factor additions. Pinned00574620 double3FE0000000000000 proves bias omitted by decompilation. Captured facts required. XYZ raw-word API preserves untouched Z and bypassed coordinates; unsupported touched arithmetic rejects. Centered overload/live source/window/device owners remain gates.

Owned x86/independent rational24/two .NET/current Unity PASS4,096 cases/12,288 words/12,293 checks,469 negative biased conversions, zero active allocations. First Unity caught float-argument quieting of untouched signaling NaN Z; corrected raw-word API passes. Failure artifacts retained. Current Unity connected/full XYZ/queue/fade/arithmetic/actual VM/prefix/fresh save203 regressions PASS; protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: connect copied record/ordinary view/bounds/position/prepared physical draw and raw writeback, then complete actual VM setters/prefix/live resources/window/device/movie picture-copy/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped238 raw numeric position/.NET/current Unity/GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpritePosition238Acceptance.json.

### Scoped239 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Copied raw record now connects to same-manager finite/ambient composition, ordinary configured-view signed range/flag bypass, supplied native bounds, clipping/no-center position and prepared source/CPU/GPU. Physical host requires active registry callback; direct invocation rejects. Missing source returns false after evaluation, commits raw start/endpoint/pending as native; empty clip returns true without physical scene. Source tokens reject retirement. Explicit captured matrices/window/target/source facts required; special mode2 view decomposition, blend/window/center branches and live producers remain gates.

Independent234 packet/D3D oracle versus two .NET/current Unity PASS64 complete static raw-record frames/196,608 pixels/process,263 ownership/raw/clock checks and zero active allocations. Supplied native bounds intentionally independent of upload dimensions. Current Unity full XYZ/queue/fade/arithmetic/actual VM/prefix/fresh save203 regressions PASS; protected originals/checkpoints/shipping unchanged. Synthetic cost only; no native-video/gameplay60FPS acceptance.

Next: make native manager/range traverse raw registry and clear per-record suppression, then actual VM setters/prefix/live source/window/device/movie picture-copy/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped239 copied record physical/.NET/current Unity/GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedRecordRaster239Acceptance.json.

### Scoped240 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native range/whole manager can now traverse canonical raw registry in signed order without legacy layer snapshots. Matching host registry required. Active/non-suppressed predicate and signed range retained; suppression10000 clears on every visited slot, including inactive/out-of-range/extreme keys. Queue phase precedes capture; structural mutation during traversal rejects. Prepared raw range adapter couples copied physical drawer and enforces89C20 flag0. Captured raw slots traverse without allocations.

Two .NET/current Unity PASS64 independent234 packet/D3D frames/196,608 pixels/process,267 raw-manager/ownership/device/clock checks, zero active allocations. Failed physical begin preserves force/pending/dirty; next successful manager consumes retained force. First extended fixture forgot to consume force before timed test; corrected fixture and retained failure. Whole-map signed extremes, suppression cleanup, missing source endpoints pass. Current Unity full XYZ/queue/fade/arithmetic/actual VM/prefix/fresh save203 regressions PASS; originals/checkpoints/shipping unchanged. Synthetic only; no native-video/gameplay60FPS acceptance.

Next: actual VM raw record setters/lifecycle and complete prefix ownership, then live resources/window/device/movie picture-copy/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped240 raw manager-to-physical/.NET/current Unity/GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawRange240Acceptance.json.

### Historical C3 actual VM canonical raw binding241 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM1F6/1F7/1FB/1FD/1FF/214/215/217/219/21D/21E/220/242 now route to attached raw registry. Native progress/read order, repeated RECT reads, exact integer percentage division, full185 copy/swap and inactive timed ensure preserved. No legacy scene/layer synthesis. Unrecovered raw setters stop honestly. Source/window/internal writers/full raw prefix/save remain gates.

Two .NET/current Unity PASS52 actual VM checks; saved-prefix142,371 inputs/RNG2888055511 unchanged. Existing raw manager196,608 pixels, full queue1,932,288 pixels/composition768 and fresh native save203 regressions PASS. First fixture lacked input-bank promotion and used incorrect overflow sum; corrected and retained failures. No native-video/gameplay60FPS acceptance; protected originals/checkpoints/shipping unchanged.

Next: remaining raw getters/color/ambient/atlas and numeric reader contracts, then complete authentic raw prefix/live sources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped241 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm241Acceptance.json.


### Historical C3 raw getters/color/ambient/atlas242 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM218/21A reads retained vectors regardless of active bit; missing reads zero without creation, destination writes preserve order/partial publication.202/203/232 retains alpha/RGB order, conditional ID rereads, missing-white/current color inheritance and explicit alpha clamp. Native ambient mapping231 atlas/232 color/233 scale/234 axis/235 translation;230 clears proven cyclic fields only.239 reverse reads and inactive timed ensure. Existing control/clear/query add no dirty. Exceptional float/pointer ownership remains gated.

Two .NET/current Unity PASS98 actual VM checks and saved-prefix142,371 inputs/RNG2888055511 unchanged. Raw manager196,608 pixels/full queue1,932,288/composition768/fresh save203 regressions PASS; protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: integer-pointer numeric reads and prepared immediate/timed rotation setters, then full raw prefix/internal writers/live resources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped242 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm242Acceptance.json.


### Historical C3 raw integer pointers/prepared rotation243 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical raw reader now retains exact6/12 integer-pointer FILD before percentage division; legacy numeric reader unchanged. Explicit registry preparation resolves rotation hardware before active work.1FE/21F preserve four numeric reads before reversed integers/ID, full current/target matrices, axis/angle/shared start/pending and inactive target gating. Positive finite rotation interpolation remains draw gate, not declared recovered.

Two .NET/current Unity PASS2,410 actual VM checks,64 current/target matrices versus independent223 oracle and saved-prefix142,371 inputs/RNG2888055511 unchanged. Raw manager196,608/full queue1,932,288/composition768/fresh save203 regressions PASS; originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: native finite rotation interpolation/raw tail writeback; full raw prefix/internal writers/live resources/window/device/movie/input/audio remain before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped243 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm243Acceptance.json.


### Historical C3 native finite rotation244 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Finite rotation now follows fresh79170 proof: axis reciprocal multiply versus angle direct division, storedfloat duration, unchanged current/target during interpolation, raw tail2D4..2E0, strict delay, endpoint matrix/axis/angle/reset. Shared clock/order/force/detach/pending retained. Positive finite rotation no longer draw gate; perspective remains gated.

Owned x86/rational24/two .NET/current Unity PASS4,096 cases/81,920 oracle words/159,742 copied checks,2,158 duration-rounding and1,310 angle-division differences exposed; zero hot allocations. Current Unity2,410 actual VM/raw manager196,608/full queue1,932,288/composition768/fresh save203 and prefix142,371 inputs/RNG2888055511 regressions PASS. Oracle initially used Python float1/d instead of Fraction; corrected, failure retained. Both243217-assertion exchanges unchanged; shipping/checkpoints/originals/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: raw internal digit/text/resource writer and complete prefix ownership, then live resources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped244 native/rational/copied/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeFiniteRotation244Acceptance.json.


### Historical C3 native digit record producer245 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical2DA owns eleven cached profiles with known-word masks and native partial writes.23B validates profile before ID, rereads count and erases signed span before per-visible X/Y reads; signed remainder, packed IDs, pixel center division, alignment/zero-fill precedence and wrapped RECT/position preserved. Invisible arithmetic-only tail skipped; no authored wait changed. Unknown profile fields reject. Legacy historical edge discrepancies documented, not accepted as parity.

Two .NET/current Unity PASS6,823 actual VM checks including520 independent decimal/layout cases, all185 existing-record preservation through signed wrap, count0/INT_MIN and coordinate/error/partial-profile cases. Existing finite159,742/raw manager196,608/full queue1,932,288/composition768/fresh save203/prefix142,371 inputs/RNG2888055511 pass; originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: native surface410/414 metrics and per-source209 bounds, source/text/movie writer ownership and complete prefix; then live window/device/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Fresh416250/47BA80 confirms per-source geometry, independent of upload padding. Urgent postcombat queue unchanged.

Agent test: PASS scoped245 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawDigits245Acceptance.json.


### Historical C3 captured native surface geometry246 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical208 reads required captured native410/414 metrics independently of upload padding/bounds;209 preserves repeated coordinate reads, wrapped bounds, progress and ordered/partial destinations. Same source-table geometry now feeds copied physical clipping immediately. Foreign/replaced/retired bindings reject. Record reset preserves separate source table. Missing metrics zero without creation; unrecovered native error policies remain gated. Captured setup is not live native creation/load/release ownership.

Two .NET/current Unity PASS6,839 actual VM checks; two physical/current Unity PASS196,608 pixels/271 checks/zero hot allocations. Mutable empty bounds preserve target without physical scene. Existing finite159,742/full queue1,932,288/composition768/save203/prefix142,371 inputs/RNG2888055511 regressions pass. Originals/checkpoints/shipping/backend unchanged; no native-video/gameplay60FPS acceptance.

Next: native source creation/load/release and movie/text writer ownership, then complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped246 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceGeometry246Acceptance.json.


### Historical C3 native surface release/resource identity247 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1FA retires captured movie owner before rereading slot, then honors required nativeB638 lock. Unlocked release clears718 before source destructor and nulls geometry afterward; locked source keeps identity/geometry.216 reads canonical reload metadata before integer destination. Unknown lifecycle facts gate; raw1F8/1F9 no longer fall through to legacy resources. Captured retirement callbacks are explicit; live movie/loader producers remain required.

Two .NET/current Unity PASS6,858 actual VM checks including callback-mutated integer pointer, locked/missing/repeated release, resource error/read order. Physical/current Unity196,608 pixels/272 checks/zero hot allocations pass with native release retiring bound geometry. Finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. Initial local naming build failure corrected; evidence retained. No native-video/gameplay60FPS acceptance.

Next: native source creation/load producers and text/movie content writers, then complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped247 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceRelease247Acceptance.json.


### Historical C3 native created-surface producer248 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F8 retires first movie owner, reads kind/height/width/repeatedID, clears718/sets728 before unconditional old source destructor, assigns new unknown source before virtual initialization. Successful46B020/433670 path publishes authored dimensions/kind/full bounds before physical binding. Failed initialization retains new unknown owner without fabricated metrics/bind. Same-table prepared backend required; callback adapter proves sequencing, not native device allocation/format/blank content or production cache acceptance.

Two .NET/current Unity PASS6,877 actual VM checks. Physical/current Unity196,608 oracle pixels/278 checks/zero hot draw allocations plus created-source frame equality pass with explicitly supplied synthetic pixels. Existing finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: native1F9/249 loader/read order/content ownership and prepared cached physical source producer, text/movie writers and complete prefix; then live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped248 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceCreate248Acceptance.json.


### Historical C3 native image loader producer249 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F9/249 now retires movie before source resolution/key/repeated slot read; same-table prepared archive lease required. Unconditional old-source destruction precedes new unknown owner/virtual upload. Source/backend publishes actual partial fields. Successful bind precedes718 identity/71C key/728 flag update; failed upload clears only718, retains prior key/flag and partial source. Signed native key conversion preserved. Lease rejects foreign/repeated release and backend rebind. Owned cleanup on invalid operands is transport protection, not recovered native exception policy. Adapter proof does not claim actual VFS/decode/upload/cache/device format recovery.

Two .NET/current Unity PASS6,969 actual VM checks; physical/current Unity196,608 pixels/278 checks/zero hot draw allocations and finite/full queue/composition/save203/prefix regressions pass. Ordinary/divided modes, callback-mutated repeated slot, upload failure and lease ownership covered. Originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: fresh native source/movie pointer and lock initialization, then cached physical image/create producer, text/movie content writers and complete prefix; live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped249 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceLoader249Acceptance.json.


### Historical C3 fresh native source ownership250 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Explicit pristine bootstrap follows484DF0 paired descendingA5A8/B638 zero loop and413E50 exact1000 movie-pointer clear. Required native fresh source/movie absence and zero release locks now produced; reload718/key71C/created728 remain unknown until real writers. Bootstrap rejects captured/active/repeated state. Full window/device/startup not claimed.

Two .NET/current Unity PASS11,973 actual VM checks including1000 fresh releases/resource queries, zero missing metrics and untouched unknown words. Physical/current Unity196,608 pixels/278 checks/zero hot draw allocations plus finite/full queue/composition/save203/prefix regressions pass. Originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: cached physical image source producer and native-created mutable pixel ownership, text/movie content writers/full prefix, then live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped250 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceStartup250Acceptance.json.


### Historical C3 prepared cached physical image loader251 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F9/249 now connects cached required native dimensions/hash/key/mode variants to precomputed physical child grids, fresh logical source owners and GPU range draw. Bind performs no VFS/decode/child construction/upload. Retirement removes matching physical slot; next native draw sees absent source and returns false after evaluation. Distinct archive leases reject stale/foreign release, loader rebind and initialization/release reentry. Captured immutable synthetic pixels prove connection, not actual original decode/device-format/window/cache adoption.

Two .NET/current Unity PASS11,997 actual VM checks and196,608 physical oracle pixels/525 checks/zero hot draw allocations. Ordinary/divided cached frames equal captured physical references; release leaves target unchanged.128 warmed loads per process: Unity p950.0043ms/max0.0085ms, zero grid/upload delta. These isolated immediate operations are not representative gameplay60FPS acceptance. Finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. First synthetic header omitted required1C; corrected and retained failure.

Next: actual immutable VFS/image byte decode/preparation/native32-bit upload facts, then mutable created/text/movie content, complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped251 actual VM/.NET/current Unity/physical cached loader/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedCachedImage251Acceptance.json.


### Historical C3 original logical image preparation252 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Read-only VFS preparation now decodes required native32-bit standard positive-height BMP24/32 and known ACGF8/24/ACIF sections into top-down RGBA, with exact fullARGB key/hash/dimensions. Native BMP fixed-header/sequential/bottom-up interpretation preserved; broader accepted Unity decoder remains unchanged. Unsupported formats/profiles, native allocated padding/device format and mutable source contents remain gated. Cache upload/child preparation occurs outside active commands; duplicate physical key and active preparation reject before upload.

Two .NET/current Unity PASS: 10 independent packets; Unity1,276,439 checks including all1,275,400 original first-battle pixels against accepted decoder. Actual VM249/208 loads prepared originals without active decode/upload/grid work.11,997 raw VM checks,196,608 physical oracle pixels/539 checks/zero hot draw allocations and full queue/composition/finite/save203/prefix regressions pass. Cached Unity p950.0039ms/max0.0062ms; not gameplay FPS acceptance. Protected originals/saves/player/backend unchanged.

Next: native writable texture/LockRect/UnlockRect ownership and created/text/movie content. Fresh431D00 shows divided writable access throws; ordinary46C590 returns D3D texture40C, not CPU bytes. Immutable loaded cache requires private mutable ownership before writers. Complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped252 numeric/.NET/current Unity/original logical bytes/physical/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeImagePreparation252Acceptance.json.


### Historical C3 private mutable GPU transport253 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Optional source-write ABI1 added beside target ABI2/XYZ ABI1. Explicit private ordinary RGBA texture owns native full level0 LockRect, validated RGBA and32-bit native fill writes, UnlockRect and separate content version. Existing GPU resource/token/child dimensions remain stable. Negative alpha preserves alpha; nonnegative low byte replaces it. No blank native creation inferred. Shared immutable cached or divided textures reject writes; mutable textures cannot enter shared image cache. Retired/foreign/unlocked/double-lock/locked-replacement/rectangle guards covered.

Two .NET/current Unity PASS64 cases/28,432 checks/28,288 exact source plus GPU pixels; warmed128 writes zero managed allocations/texture preparation delta. Unity p950.0005ms/max0.0029ms. Existing6,356,992 backend regression pixels,196,608 raw range pixels,1,932,288 queue pixels/768 composition pixels/finite/source lifetime/native save203/prefix regressions pass. Protected originals/saves/player unchanged. Development DLL updated with optional export; shipping179 DLL untouched. Isolated transport measurements are not gameplay60FPS acceptance.

Next: native20B rectangle read/clip/fill sequence and private source producer ownership; nativeB610 initialization/lock/unlock, created/text/movie writers and complete prefix remain. Live device/window/input/audio plus corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped253 numeric GPU transport/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedMutableSource253Acceptance.json.


### Historical C3 canonical rectangle content producer254 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Raw20B now preserves native X/Y/size/alpha/RGB/slot evaluation, signed wrap and alpha upper-only clamp.47F960728=1 publication precedes source validation and retained-bounds clipping; empty rectangles bypass virtual fill. Same-table private ordinary source writer uses actual existing GPU lock/fill/unlock. Geometry/resource718/key71C/raw185/legacy FIELD/RNG preserved. Unrecovered204/205/207 now gate under canonical owner instead of falling through to legacy metadata. Missing source/virtual failure retain preceding728 write; out-of-table memory corruption/native exception policy remains gated.

Two .NET/current Unity PASS12,129 actual VM checks. Eight authored fill variants:1,768 exact source pixels/eight canonical rendered comparisons against independently prepared expected bytes, zero active upload/grid work.128 warmed fill-plus-range frames: zero allocations; Unity p950.0419ms/max0.2772ms. Existing196,608 physical oracle pixels/2,352 checks/full queue/composition/finite/native save203/prefix regressions pass. These isolated synthetic frames do not establish gameplay60FPS/native-video acceptance. First physical test exposed absent private edge0 child-grid route; explicit matching ordinary child route fixed, failure retained. Protected originals/saves/player/backend unchanged.

Next: native private created/loaded source content ownership and shared-cache copy-on-write, then text/movie writers/B610 and complete prefix. Live device/window/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped254 actual VM/native clipping/private GPU/.NET/current Unity/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceFill254Acceptance.json.


### Historical C3 private ordinary image ownership255 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared ordinary load can now own explicit private slot/resource/key GPU texture. Exact immutable source bytes copied into existing private texture before native bind; writer joins same physical geometry/token. Shared cache remains immutable. Private mapping rejects cross-slot texture alias, wrong key/dimensions/owner; writer rejects a payload different from actual draw source. Release/reload restores full native content before display; content version separate from logical source epoch. Divided/native creation/text/movie paths remain separate.

Two .NET/current Unity PASS: eight actual VM load/fill/render/release/reload cycles,7,072 exact synthetic pixels/eight rendered comparisons; original13366/14172 match all1,275,400 logical pixels.128 warmed original private-load-plus-range frames: Unity p951.2125ms/max1.6351ms, no active texture/grid creation. Copy has zero managed allocations. Existing196,608 physical oracle pixels/10,187 checks,6,356,992 full backend pixels, full queue/composition/finite/12,129 raw VM/native save203/prefix regressions pass. Original workloads here are isolated source/range frames, not full gameplay/native-video acceptance. Protected originals/saves/player unchanged; development optional source-copy ABI1 added beside target2/source-write1/XYZ1.

Next: native-created kind0 private sources with unspecified initial content, authored initialization before display, then text/movie/B610 producers and complete prefix. Live device/window/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped255 actual VM/private original bytes/GPU/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PrivateImageOwnership255Acceptance.json.


### Historical C3 native-created kind0 content ownership256 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F8 can now bind required private prepared native kind0 texture: level1/usage0/32-bit/managed/exact unpadded dimensions, no initial clear or upload. Every new logical creation invalidates pixel readiness; no guessed blank/white/preceding-owner contents displayed.208 metrics/full bounds available before authored initialization. Full RGBA write or full nonnegative-alpha20B fill defines content; partial/negative-alpha initialization keeps display/read gated. Same source-table/physical/writer owner required. Other native kinds/divided/padding/device/failure policy remain gated.

Two .NET/current Unity PASS: four actual VM create/fill/render cycles/884 exact white/transparent/partial-alpha pixels/four canonical frame comparisons; replacement, unspecified read/draw, partial fill and release covered.128 warmed create/fill/range frames: Unity p950.0957ms/max1.6246ms, no active texture/grid creation. Existing196,608 physical oracle pixels/11,568 checks,6,356,992 full backend pixels, private original1,275,400 pixels/full queue/composition/finite/12,129 raw VM/native save203/prefix regressions pass. Protected originals/saves/player unchanged; optional created-source ABI1 beside target2/source-write1/source-copy1/XYZ1. Isolated frames are not full gameplay60FPS or native-video acceptance.

Next: native text/font/glyph/B610 ownership and movie/source-copy producers, then full authentic prefix/live device/window/input/audio. Fresh257 font review exposes accepted legacy glyph differences: native gray8 divides65 and alpha=max(existing,coverage), unlike legacy64/alpha-over. Recover native path separately; accepted legacy renderer untouched. Corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped256 actual VM/native-created pixels/GPU/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeCreatedSource256Acceptance.json.


### Historical C3 native glyph byte kernel257 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Pure required native32-bit45CFF0 glyph kernel now preserves mono packed bits/gray4 divide17/gray8 divide65, retained bounds/integer origins, COLORREF channels, zero coverage skip, transparent hiddenRGB replacement, RGB blend and max-alpha. Selected native GDI font/format flags/55C/205 numeric formatting/B610 texture lock producers are not inferred. Existing accepted legacy64/alpha-over renderer untouched. Documentation corrects original204 Y/X/string/ID and205 X/flags/width/value/formatter/Y/ID read order.

Owned x86 plus independent Python byte oracle PASS512 packets/98,304 pixels/two identical repeats. Two .NET/current Unity PASS98,308 checks/zero warmed allocations; invalid GDI coverage rejects before writes. Full native-created/private original/physical range/queue/composition/finite/raw VM/native save203/prefix regressions pass. Initial new CLI mode omitted allowed-mode guard; corrected, retained failure. Protected originals/saves/player/backend unchanged. No actual font/source/GPU glyph/native-video/gameplay60FPS acceptance yet.

Next: B610 native lock/unlock/source ownership and direct GPU glyph byte application, then actual GDI font/55C/204/205/movie producers and complete authentic prefix. Live device/window/input/audio, corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped257 native glyph byte oracle/.NET/current Unity/render/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeGlyphRaster257Acceptance.json.


### Historical C3 nativeB610 texture/glyph ownership258 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Fresh source bootstrap now writes nativeB610=-1. Same-table normal private LockRect publishes slot only after success; UnlockRect clears only after success. Failed callbacks preserve precedingB610/current geometry. Nested/reentrant/wrong-slot/lifecycle/setup replacement gated; recovered valid domain is one owned normal texture. Glyph clip must match actualB610 source bounds and bound draw payload. Exact257 arithmetic now writes actual locked GPU bytes without readback/reupload/recreation; texture cannot be sampled before unlock. Actual GDI/font/55C/204/205/movie producers remain separate.

Two .NET/current Unity PASS12,146 VM/ownership checks;512 glyph packets/98,304 exact GPU pixels/512 complete canonical frames against independent257 x86/Python oracle.128 warmed lock/glyph/unlock/compose frames: zero allocations/resource creation; Unity p950.0463ms/max0.1462ms. Existing196,608 physical oracle pixels,6,356,992 full backend pixels, original/private/created/finite/full queue/composition/native save203/prefix regressions pass. Protected originals/saves/player unchanged; development optional source-glyph ABI1 added beside target2/source-write1/source-copy1/created1/XYZ1. No actual font/native-video/full gameplay60FPS acceptance yet.

Next: native selected GDI font/metric/bitmap producers and204/205 read/format/draw sequencing,55C decoration/movie producers and authentic prefix. Live device/window/input/audio, corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped258 nativeB610/GPU glyph/.NET/current Unity/full backend/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextureGlyph258Acceptance.json.


### Historical C3 selected ANSI GDI preparation259 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Explicit immutable60-byte selected LOGFONTA now uses native DISPLAY information DC/CreateFontIndirectA/GetTextMetricsA/GetGlyphOutlineA/identityMAT2, with complete signed font/profile/packed-character/format cache. Native548/35584 selects mono1/gray4-5/gray8-6. Cache miss gates; no GDI/fallback allocation during active lookup. Native empty bitmap may retain1x1 metrics: preserve metrics and skip pixel operation. Script-selected font/aspect/substitution/55C/204/205 sequencing not inferred; accepted legacy Unicode/default-font/glyph renderer unchanged.

Owned x86 two byte-identical repeats, independent Python complete pixel oracle, two .NET and current Unity PASS12 profiles/576 packets/94,624 bitmap bytes/2,359,296 oracle pixels/576 actual GPU frames. Warm lookup→lock/write/glyph/unlock/render128 frames: Unity p950.0156ms/max0.2101ms, zero allocations/GDI calls/source preparation. Full existing physical/finite/queue/composition/VM/save203/prefix regressions pass. Probe linker/empty bitmap failures corrected and retained. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: recover actual native selected font state, aspect mode/ASCII substitution and204/205/55C command producers, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped259 actual ANSI GDI/native glyph pixels/GPU/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFont259Acceptance.json.


### Historical C3 native205 numeric formatter260 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

407260/4181F0 pure prepared-buffer formatter now preserves native sign/zero-sign precedence, zero-fill/omission/low decimal truncation, sign-with-no-position#, INT_MIN remainder behavior, full-width CP932 bytes, flag2-before4 alignment and32-bit wrap/signed truncation. Exact caller tail preserved; reusable scratch and zero active allocation. Blank extent remains explicit required selected-font result. Negative/oversized unsafe buffer widths gate before writes; native stack-corruption policy not copied. Raw205/font callbacks/source writer still separate; legacy formatter/digit atlas unchanged.

Owned x86 two identical repeats/independent Python/two .NET/current Unity PASS8,192 packets/262,144 caller bytes/16,391 checks.128 warmed formatter calls: Unity p950.0001ms/max0.0103ms/zero allocation. Current ANSI GDI/GPU/physical/finite/full queue/composition/raw VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: actual204/205 read/format/draw command ownership, selected-font/extent/aspect/substitution/55C producer integration, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped260 native formatter/x86/Python/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeNumeric260Acceptance.json.


### Historical C3 actual204/205 command sequencing261 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical204/205 can now use explicitly prepared same-VM/same-source-table text producer.204 progress9 thenY/X/string/slot;205 progress13 thenX/flags/width/value→formatter→Y/slot→draw. Formatter callbacks can mutate late global operands; late failures preserve preceding formatter effects. Reusable32-byte numeric result; malformed output, wrong owner/rebind/reentry and unknown font/source/extent gate. No legacy text metadata fallback. Captured callback adapters prove command order, not actual selected font/GPU text producer integration.

Two .NET/current Unity PASS12,174 actualVM checks, including28 new text success/operand/formatter/output/owner/error/state cases. Current physical/GDI/GPU glyph/finite/full queue/composition/native save203/prefix regressions pass. Initial overly broad signature edit narrowed; retained failed build. Raw185/legacy text metadata/resource/RNG preserved; protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: join actual prepared ANSI font/extent/plain/55C writers and nativeB610 to204/205, recover script font/aspect/substitution, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped261 actualVM order/.NET/current Unity/physical/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextCommands261Acceptance.json.


### Historical C3 prepared plain text/source producer262 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual204/205 can now join same-VM/source-table/private physical writer, selected ANSI GDI glyph cache, native numeric formatter and whole-stringB610 lock/unlock. Required explicit captured domain:313D0=0/55C=0/blank-extent config0/display32/font548/35584/profile/313E8space advance. Native single/double-byte parsing, controls/spaces, signed advance, baselineY+ascent, primaryCOLORREF and source clipping preserved. Missing source/empty Cstring skip35598 clear; nonempty normal source clears before metric/helper. Complete cache preflight avoids active GDI fallback. Font/style rebuild epoch changes gate even when logical values restored; profile reconstruction remains required.

Two .NET/current Unity PASS48 actualVM direct/numeric/mono/gray4/gray8 cases/196,608 exact source pixels/48 complete canonical range frames versus independent Python composition of verified x86 GDI packets.128 warm formatter→font→whole-run lock/glyph/unlock/range frames: Unity p950.0453ms/max0.1187ms, zero allocation/GDI/upload/grid work. Missing/empty/unprepared/profile/aspect/owner guards plus legacy metadata/RNG preservation covered. Existing12,174 VM/physical/finite/full queue/composition/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Captured profile proof does not close native script font/aspect/55C/extent-mode1/new-content save/factory/video/full gameplay60FPS acceptance.

Next: actual native selected font/style/aspect/reference metrics and configured text extents,55C decoration/movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped262 actualVM/font/B610/GPU/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativePlainText262Acceptance.json.


### Historical C3 native GDI reference metrics/extents263 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Selected ANSI font preparation now separately caches GGO_METRICS0/20-byte geometry and packed-character GetTextExtentPoint32A/8-byteSIZE, including spaces and reference character8C83. No bitmap fabricated; metrics-only packet rejects bitmap stride. Existing1/5/6glyph bytes unchanged. Explicit native reference/default/catalog/aspect-selected profiles remain required; bitmap advance/legacy defaultface cannot replace actual extents.

Owned x86 two identical repeats/two .NET/current Unity PASS12 raw profiles/216 metric packets/6,720 bytes.128 warmed metric/extent reads: Unity p950.0001ms/max0.0021ms, zero allocation/GDI calls. Full current actual204/205/GPU/GDI/native glyph/physical/finite/queue/composition/12,174 VM/save203/prefix regressions pass. Initial GGO_METRICS return-zero assumption corrected: actual success28 is metrics-only, only GDI_ERROR indicates failure per Microsoft API contract. Failures retained. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS/new-producer save acceptance yet.

Next: join configured blank extents, actual native font/style/reference/catalog/aspect state and55C decoration, movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped263 reference metrics/extents/x86/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontMetrics263Acceptance.json.


### Historical C3 configured native blank extents264 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual204/205 captured mode0 now supports config==1 ANSI20/8140 spacing and exact numeric half-width2*20/full-width8140 alignment. Other config values retain native raw-height/default313E8 arithmetic. GDI preparation reproduces404DA0 terminated three-byte buffer/strlen. Font/GDI bitmap bytes remain unchanged. Configured control09/other unproven controls gate before active source/B610/35598 writes: owned native runs themselves vary, even with native termination; no guessed tab width or alternate API substituted. Initial two equal control repeats were insufficient and superseded by eight-run failure evidence.

Two .NET/current Unity PASS48 configured cases/196,608 exact source pixels/48 complete canonical frames, plus unchanged48 default cases.128 warm configured format/font/lock/glyph/unlock/compose frames: Unity p950.0634ms/max0.1338ms, zero allocation/GDI/upload/grid work. Current GDI/numeric/physical/finite/queue/composition/12,174 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped captured-profile proof does not close actual native font/reference/catalog/aspect/55C/control policy/source-content save/factory/video/full gameplay60FPS acceptance.

Next: recover actual native font/style/reference/catalog/aspect and55C decoration, movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped264 normal-space/numeric/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeBlankExtent264Acceptance.json.


### Historical C3 native displaced text effect265 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 producer now accepts proven55C1: each selected ANSI glyph uses secondary554 at signed/wrapped568/56C displacement, then primary550 at normal origin, then advances once. Same full-stringB610 ownership/bounds/native32-bit coverage.0 unchanged;2/3/changed effect epochs gate. Actual78/1A4 literal state→204/205→privateGPU→canonical range tested; native style/font rebuild and1A4 error sequencing remain separate.

Two .NET/current Unity PASS768 displaced default/configured cases/3,145,728 exact pixels/768 complete rendered frames across mono/gray4/gray8 and eight zero/signed/clipped/wrapped offsets.128 warm runs: Unity default p950.0479ms/max0.1460ms; configured p950.0458ms/max0.0763ms; zero allocation/GDI/upload/grid. Existing96 plain/configured cases, native GDI/numeric/physical/finite/queue/composition/12,174 VM/save203/prefix regressions pass.

DPI investigation retained failed Unity runs: fresh owned native capture confirms only tmDigitizedAspectX/Y changed96→120, while all glyph geometry/extents/bitmap/pixels remain exact. Original manifest has no DPI opt-in. GDI preparation uses temporary DPI-unaware thread context/restores caller; tests cover four caller DPI contexts. Unity wrapper captures two identical fresh owned x86 font/metrics oracles per run, verifies every semantic byte against immutable accepted captures and compares current raw metrics exactly; no pixel tolerance or forced96 metadata. No global/window DPI/prefs change. Protected originals/saves/player/backend unchanged.

Next: canonical1A4 native Y/X/progress5 sequencing, actual native font/reference/catalog/aspect andremaining55C effects, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped265 actualVM displaced glyph/source/frame/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextShadow265Acceptance.json.


### Historical C3 native effect-offset sequencing266 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical registry-attached1A4 now matches original41D5B0: progress5, Y2 read beforeX1, both signed568/56C writes only after both reads succeed. Bad operands retain preceding offsets/count; malformed arity retains fresh root progress0. No record creation/RNG mutation. Legacy route separate; native style/font rebuild still required.

Two .NET/current Unity PASS12,181 actualVM checks, including seven new1A4 order/progress/global/error/state checks. Existing768 displaced/default/configured cases/3,145,728 exact source pixels/complete frames,96 plain cases, native GDI/current display metadata, physical/finite/queue/composition/save203/prefix regressions pass. Warm default displaced path Unity p950.0440ms/max0.1066ms; zero allocation/GDI/upload/grid. Initial arity test incorrectly assumed root retained77; corrected to proven root initialization0, failure retained. Protected originals/saves/player/backend unchanged. No new-producer save/fullnativeprefix/video/fullgameplay60FPS acceptance.

Next: recover remaining native55C effects and actual font/reference/catalog/aspect, movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped266 canonical1A4/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextOffset266Acceptance.json.


### Historical C3 native repeated glyph effect267 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 now accepts proven55C2: original primary550 glyph then same-metric primary glyph using separate prepared DC8 bitmap, followed by one advance. Every transformed byte uses native SAR signed-byte shift2, including mono sign bits/padding; no opacity approximation. Preparation only; no active bitmap allocation.0/1 unchanged;3/invalid selectors and changed epoch remain gated.

Two .NET/current Unity PASS96 repeated default/configured cases/393,216 exact pixels/96 full canonical frames, plus existing768 displaced cases/3,145,728 pixels and96 plain cases.128 warm repeated runs: Unity default p950.0414ms/max0.1966ms; configured p950.0406ms/max0.1039ms; zero allocation/GDI/upload/grid. Current native GDI/display metadata, numeric, physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Full native font/aspect/prefix/new-content save/factory/video/fullgameplay60FPS acceptance remains open.

Next: native55C3 angular offset/rounding/cache, actual font/reference/catalog/aspect, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped267 actualVM/source/frame/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextRepeat267Acceptance.json.


### Historical C3 native angular offset preparation268 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered460A8C/45DEC0 under explicit single24/nearest: ordered angle[0,360) accumulation,360/(stored sqrt(sum568+56C)*8) step; actual argument=single24(angle*180/pi), X=sine(argument)*568, Y=cosine(argument)*56C, signed half-away/store/truncate. Exact bounded native SSE2 polynomial/table operations transcribed from56680E/56665E; no conventional trig/degree conversion. Rational rounding prevents double rounding; repeats/order retained. Sum0 gives one sample; negative sum/abs radius>4096/53-bit policy remain gates. Immutable offsets prepared outside active draws; no text/GPU integration yet.

Owned x86 two identical repeats/independent rational24+decimal sqrt+original SSE2 instruction interpreter/two .NET/current Unity PASS512 radius pairs/20,213 ordered offsets/657,060 exact bytes/83,418 checks.128 warm offset reads: Unity p950.0001ms/max0.002ms, zero allocation/trig/GDI. Current effects0-2/source/frame/GDI/numeric/physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Original code never loaded/executed; numeric tables read only. Protected originals/saves/player/backend unchanged. Earlier cosine-first/conventional-angle descriptions superseded by native instruction evidence.

Next: join prepared55C3 ordered secondary glyph samples then primary to actual204/205/B610/GPU; actual font/reference/catalog/aspect, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped268 numeric preparation/x86/interpreter/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Acceptance.json.

### Historical C3 native angular glyph integration269 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 now supports proven55C3: each selected glyph writes secondary554 at every immutable native angular offset in original order, including duplicates, then primary550 once and advances once. Radius pairs explicitly prepared before active draws; actual1A4 selects cached pair. Missing pair gates before35598/B610/source writes. Native trig/rounding268 unchanged; no active trig/GDI/bitmap allocation.

Two .NET/current Unity PASS768 angular default/configured cases/3,145,728 exact source pixels/768 complete canonical frames. All effects0-3 total1,728 cases/7,077,888 pixels/complete frames.128 warm angular runs: Unity default p950.0454ms/max0.0797ms; configured p950.0467ms/max0.0534ms; zero allocation/GDI/upload/grid. Numeric512 radius pairs/20,213 offsets and current font/physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped captured-profile proof does not close actual native selected-font producer, source-content save, authentic prefix, factory, video or full gameplay60FPS.

Next: actual native font rebuild/bootstrap/reference/catalog/aspect and style opcode sequencing; movie/source-copy and authentic prefix. Native076/077 both call52320 after color assignment: color-only epoch bypass would miss font/metrics/storage transitions. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped269 actualVM/source/frame/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextEllipse269Acceptance.json.

### Historical C3 native font command sequencing270 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical075/076/077/078/2BD/2DB now dispatch only through a same-VM/source-table prepared font worker: progress3, operand1 read, logical assignment, then size163D0 or rebuild52320 callback. RGB low24 swaps to COLORREF; signed aspect313D0 retained; any nonzero bold means700. Repeated values still rebuild. Unprepared/throwing callback preserves preceding state; absent/foreign owner cannot fall through to legacy style. Callback owner rebind and cross font/text reentry guarded. Captured physical profiles now explicitly initialized; callback proof does not claim actual raw font/GDI/bootstrap/catalog/aspect recovery. Captured mode0 additionally rejects changed/restored313D0 epoch before source writes.

Two .NET/current Unity PASS111 new six-opcode sequencing checks/12,292 rawVM checks; all1,728 effect0-3 cases/7,077,888 exact source pixels/complete frames, current GDI/angular/physical/finite/queue/composition/save203/prefix regressions pass. Warm angular Unity p950.0451ms/max0.0593ms, zero allocation/GDI/upload/grid. Effective BTL/FIELD font sites independently match immutable Readable BIN copies; SYS4433 OpenMaid confirms2DB but revision-local native assembly remains authority. Protected originals/saves/player/backend unchanged. No new-producer save/full native prefix/video/full gameplay60FPS acceptance.

Next: actual native mode0 raw LOGFONTA/reference/scaled font rebuild and prepared profile ownership; then catalog/aspect1/2, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped270 actualVM sequencing/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCommands270Acceptance.json.

### Historical C3 native mode0 raw font layout271 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered163D0/52320 mode0 arithmetic now prepares immutable primary/rotated/reference/scaled60-byte records, native35588/8C/90 and exact distinct glyph-storage sizes. Size setter resets both signed half-widths; rebuild retains widths and restores heights. Primary bold does not overwrite rotated weight. Native reference face0057D0D4 and double0.5 verified read-only. Nonzero sourceB61C bypasses scaling; sourceB61C0 uses explicit single24/truncation and optional AspectMode1 width correction. No transferred prequel odd/32/33-size adjustment. Vertical/empty face, aspect1/2, exceptional scaling and53-bit policy remain explicit gates. GDI handles/metrics/cache retirement and actual command-worker ownership are subsequent recovery, not claimed by numeric snapshots.

Owned x86 two identical repeats/independent rational24/two .NET/current Unity PASS512 cases/133,124 exact packet bytes/126,472 checks. Every raw record byte and storage/native field compared; prepared snapshots detached from input/copy mutation.128 warm reads Unity p950.0002ms/max0.0021ms, zero allocation/GDI. Existing six font command/12,292 rawVM checks and1,728 physical effect cases/7,077,888 pixels/complete frames, finite/queue/composition/GDI/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped font-record preparation does not close authentic font bootstrap/ownership/aspect, new-content save, prefix, video or full gameplay60FPS.

Next: recover52320 GDI selection/retirement and actual prepared font-command rebuild ownership, then catalog/aspect1/2, movie/source-copy and authentic prefix. Native rotated metrics query occurs after creating but before selecting the new rotated font; preserve actual selected-object ownership rather than assuming new rotated metrics. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped271 raw font/x86/independent/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontLayout271Acceptance.json.

### Historical C3 native selected-font GDI ownership272 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered bounded44FE00/52320 GDI preparation now preserves preceding primary/rotated/reference/scaled owners, reference query/restoration, old rotated deletion followed by failed old/null selection, unselected new rotated creation, and final current/scaled replacement. Native rotated metrics query describes stock font when old rotated exists, otherwise preceding selected primary/stock; it does not describe the newly created rotated font. Stock444 owner retained. Immutable result stores exact seven56-byte diagnostic/selected metric packets, reference GGO20 and eight normalized ownership/return observations; no physical HANDLE value comparison. GDI preparation only, temporary DPI-unaware thread context/restored caller, no global/window change. Actual active font-command state integration, defaults/catalog/aspect/failure/save policy remain subsequent gates.

Owned x86 two identical repeats/two .NET/current Unity PASS96 owner/profile combinations/42,628 exact bytes/43,585 checks; verified271 next raw profiles and every metric/geometry/selection byte.3,648 GDI calls confined to preparation.128 warm reads Unity p950.0003ms/max0.0021ms; zero active GDI/allocation. Fresh owned x86 per Unity session verifies all semantic bytes against immutable accepted captures; only tmDigitizedAspectX/Y device metadata may change, and current raw packets compare exactly. Existing1,728 physical effect cases/7,077,888 source pixels/complete frames, rawVM12,292, numeric/rawfont/finite/queue/composition/save203/prefix regressions pass. First Unity run failed asset import because two new GUIDs had33 characters; fixed32-character GUIDs, failed evidence retained. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: actual font-command/prepared selected-font state integration and native bootstrap/catalog/aspect1/2; movie/source-copy and authentic prefix. New native catalog evidence458040/455010 and constructor588D0 retained for next review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped272 native GDI ownership/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontRebuild272Acceptance.json.

### Historical C3 native font-family catalog273 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered458040/455010/423A50 preparation now enumerates charset128/outprecision8, accepts non-raster matching charset, excludes leading@, retains exact order/duplicates/ANSI names and LOGFONT pitch byte. Explicit blocked names, native313BC proportional policy and packed required-glyph threshold prune in native order. Native special constants are IPA P family names (9/13 ANSI bytes), not assumed MS names. Prepared lookup compares exact bytes/length and ignores exactly one leading@; empty count/lookup return-1. Canonical names/pitch metadata captured, not original string-vector RAM/physical pointers. Native empty-before-enumeration/glyph-pass and GDI-failure policy remain gated. Actual startup configuration/defaults/2DC-2DE VM/font state/aspect/save integration remain subsequent recovery.

Owned x86 two identical repeats/two .NET/current Unity PASS32 configurations/928 ordered family packets/33,668 exact bytes/35,410 checks.9,168 GDI calls confined to preparation; caller thread DPI restored.128 warm lookup runs Unity p950.0001ms/max0.0023ms, zero allocation/active GDI. Fresh native Unity-session captures match every accepted semantic byte. First managed test incorrectly assumed shortening a name cannot match another family; corrected bounded-length assertion, failed evidence retained. Existing1,728 physical effect cases/7,077,888 pixels/complete frames, rawVM12,292/font/layout/ownership/angular/finite/queue/composition/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. No full authentic font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: canonical2DC/2DD/2DE sequencing over prepared native catalog, actual startup catalog/default/raw selected-font state/aspect1/2 integration; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped273 native catalog/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Acceptance.json.

### Historical C3 canonical native font catalog commands274 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical2DC/2DD/2DE now use same-VM/source-table prepared catalog owner. Native progress3/5, count empty-minus1, index-read/name-copy-before-destination and query-read/lookup-before-destination ordering retained. Missing prepared query gates before destination; callback exceptions release ownership guards. No legacy case-insensitive fallback. Concrete273 adapter retains lossless CP932 names, first matching duplicate and exactly one leading@; query encoding occurs only during preparation. Foreign/rebinding/reentrant workers rejected. Actual startup configuration/default selected-font/aspect/save integration remains open.

Two .NET/current Unity PASS74 new three-opcode checks; raw VM12,366. Concrete adapter plus owned x86 repeated catalog PASS32 configurations/928 ordered families/33,668 bytes/37,394 checks.128 warm catalog+adapter calls allocate zero/call no GDI; current Unity timings recorded in acceptance. Effective SYSTEM4/CHECKCONFIG/SELFONT numeric font sites match immutable Readable BIN revisions; census uses complete opcode ledger rather than incomplete runtime parser. Initial census/compile failures retained. All1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No authentic startup/font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native bootstrap/default raw font state, actual caller/catalog configuration and aspect1/2; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain. Historical workspace test labels explicitly demoted; current-only handoff rule retained.

Agent test: PASS scoped274 VM/native catalog adapter/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalogCommands274Acceptance.json.

### Historical C3 native raw font bootstrap275 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10 pre-52320 boundary prepares exact primary/secondary/rotated-primary/rotated-secondary60-byte records and eight font/effect/aspect scalars. Primary-24/-12 and secondary-8/-4; both rotated angles2700. Only primary rotated face gets@; secondary rotated retains ordinary native MS Gothic face. Native copy/CRT string writes preserve bytes beyond NUL. Explicit prior record and bounded nonempty ANSI face required; unknown oversized/empty error policy gates. Pointer bindings/string vectors/GDI/whole startup side effects remain separate recovery.

Independent Python/native metadata, two owned x86 CRT repetitions/two .NET/current Unity PASS64 cases/17,412 exact bytes/18,116 checks.128 warm record reads zero allocation/GDI; timings in acceptance. Current catalog commands74/rawVM12,366; all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: selected-font/aspect1/2 helper ownership and prepared glyph/cache integration, actual caller/catalog configuration; movie/source-copy and authentic prefix. Native51340/51910/51B70/52080/4FF60 read-only evidence retained; never assume aspect1 means unchanged mode0 glyphs. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped275 native raw bootstrap/x86/Python/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontBootstrap275Acceptance.json.

### Historical C3 native aspect font helpers276 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered51340/51910/4FF60 bounded preparation preserves native mode1 reference/selected-family TM/GGO, pitch/IPA P exceptions, ASCII/fullwidth width calibration and PC24 arithmetic. Mode2 absent/fixed-family fallback writes positive half width while retaining height/output geometry and calls no GDI. Mode2 tall branch uses global requested313D4, updates31424 and optional geometry; short branch preserves geometry. Mode1 fallback copies original geometry before optional ASCII calibration. Explicit captured catalog flags/prior geometry/reference bbox required. Missing mode1 ASCII family reaches fatal vector policy; zero denominator/unbounded/unknown failures remain gates. Temporary font/DC ownership and caller DPI restored. Actual catalog/font/glyph cache/live producer integration remains required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/GDI/geometry/branch bytes/43,619 checks. Branch counts48 fallback/6 short/10 tall/32 proportional/32 fixed.1,713 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. First test caught missing short branch; known MS Gothic cases added and failed evidence retained. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. All1,728 effect cases/7,077,888 pixels, rawVM12,366/font/bootstrap/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native51B70 calibrated per-glyph cache/selected-font ownership and mode1 draw baseline/advance, concrete catalog/default/bootstrap integration; movie/source-copy and authentic prefix. Native renderer calibrates ASCII only when31478=0/nonzero313D0, uses reference ascent for mode1 and authored reference advances; do not substitute unchanged mode0 packets. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped276 native aspect helper/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontAspect276Acceptance.json.

### Historical C3 canonical font-family selection277 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1A5 now requires selection capability on same prepared font owner: progress3, string-read operand1, then2C080 worker callback. VM does not assign logical face before worker validates family; no legacy font fallback. Repeated/case/@/empty input reaches worker exactly, without claiming native acceptance of those synthetic inputs. Unprepared/fault/rebind/cross-owner behavior preserved; worker-owned partial changes retained on exception and active guard released. Actual2C080 raw font/rebuild/face-vector/error policy remains required.

Two .NET/current Unity PASS55 new opcode checks; rawVM12,421. Current bootstrap64/17,412bytes, aspect128/43,012bytes, catalog32/928families/33,668bytes, all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. Callback sequencing does not claim concrete selected-font producer/startup/GDI/vector/new-content save/factory/video/full gameplay60FPS acceptance.

Next: concrete global52080/52320 raw font transition and calibrated glyph/cache owner, sharing35598 and preserving native rebuild order/generations; actual native caller/catalog/default configuration then direct surface aspect baseline/advance. Direct surface35598=0 uses actual glyph advance in aspect1/2; ADV reference-cell layout is distinct. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped277 actualVM selection/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontSelection277Acceptance.json.

### Historical C3 native global font calibration278 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered52080 setup wrapper always queries4FF60 MS Gothic reference, then displayAspectMode0 bypasses calibration for absent/fixed non-IPA family: current height/2 width, newly measured reference GM. Other paths delegate51340/51910 for8C83, then copy only adjusted height/width into supplied record, preserving all styles/face/tails. Mode2 fixed/short helpers preserve caller geometry. Explicit global/local size, captured catalog flags and caller bbox retained. Actual native catalog/default/bootstrap/full52320/scaled transitions/live glyph-cache producer remain required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/reference/GDI/calibration bytes/50,978 checks;32 per-glyph fallback/6 short/10 tall/32 proportional/16 fixed/32 global bypass.2,790 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. Existing bootstrap/aspect/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/font/layout/GDI/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: full primary/scaled/rotated52320 profile transition and same prepared native font/glyph owner, concrete native catalog/default/bootstrap caller; direct surface aspect baseline/advance. Native original saved settings copy identifies known MS Mincho family, AspectMode0/UseAntiFont1/AntiFontLevel0; snapshot is reference evidence, not assumed current live preferences. Native415A20 reads set:UseProportionalFont and message:Font; preserve actual configuration source/ownership. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped278 native global calibration/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontGlobal278Acceptance.json.

### Historical C3 complete bounded native font layout279 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Bounded52320 setup now composes primary/rotated/reference/scaled raw records for native modes0/1/2, referenceTM/GM/current31424, native35588/8C/90 and distinct storage sizes. Nonzero aspect calibrates primary, then sourceB61C0 separately scales adjusted height and recalibrates scaled copy. Assembly confirms second local size is positive(requested313D4*scaleY+0.5)/truncation; it is NOT negated scaled height. Corrected both code/oracle before tests. DisplayAspectMode1 unequal scales correct width afterward. Primary storage follows adjusted height; rotated height/storage follow requested size. Native primary bold leaves rotated weight intact. Same typed layout now feeds proven GDI ownership272. Explicit captured catalog/raw configuration remains; actual live producer/startup/cache/save/factory remains required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/45,572 exact raw/native-field/reference/current-GM bytes/46,851 checks; modes44/44/40,64 scaled cases.4,246 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. Existing bootstrap/aspect/global/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/font/layout/GDI/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: exact selected-family/raw state/history vectors and prepared transition/glyph owner, concrete catalog/default/bootstrap caller and direct surface mode1 baseline/advance. Native42BF30 is resize and42BFF0 is push_back: initial face vectors contain two blanks then initial family; new family adds blank plus family after rebuild, with exact duplicate search from index1. Error/log sink policy under read-only review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped279 complete native layout/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCompleteLayout279Acceptance.json.

### Historical C3 exact native font-family history280 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10/2C080 family history: resize2 creates two blank strings, then push initial face. Exact byte/length lookup starts at index1. New selection after rebuild resizes by one blank then pushes family; primary and rotated histories independent. Empty selections can diverge counts. Immutable prepared history nodes preserve blanks, repeated/case/@ names and detached prior states; no active allocation. Canonical string metadata is not STL RAM/pointers/capacity.

Static error chain034F0/4766D0/476650/431C00 logs unknown family then returns; negative catalog lookup does not inherently abort2C080 raw writes/rebuild/history. Callback may affect logging; do not invent fatal family-validation policy. Separate mode1 missing-family vector access remains unsupported. Original code never executed, original logs/settings untouched.

Two owned x86 repeats/two .NET/current Unity PASS32 sequences/288 snapshots/132,548 exact bytes/129,316 checks;121 asymmetric snapshots.128 warm reads Unity p950.0023ms/max0.0043ms, zero allocation/active GDI. Current font/bootstrap/aspect/global/full-layout/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live font-selection/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepared selected-family raw transition and shared font/glyph owner, concrete startup/catalog/default configuration and direct surface aspect baseline/advance. Preserve native raw assignment/rebuild/primary-history/logical-face/rotated-history order and retained raw tails. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped280 exact native history/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontHistory280Acceptance.json.

### Historical C3 native direct text advance281 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native direct35598=0 advance distinguishes plain45E4E0 from decorated460250. Successful plain glyph always uses actual signed gmCellIncX; decorated mode0 does likewise, but decorated modes1/2 use reference313E8 divided2 for ASCII/1 for double-byte, +double0.5 then truncate. Blank paths differ: ordinary uses configured extent or signed reference integer half; decorated uses configured extent only for aspects<=1, otherwise requested313D4 integer half. Decorated mode2 ignores configured blank extent. No scaled/ADV/failed-GGO transfer. New kernel remains uninstalled pending coherent glyph/font owner.

Two owned x86 PC24 repeats/independent rational oracle/two .NET/current Unity PASS4,096 cases/16,388 output bytes/4,105 checks,1,026 plain/decorated split cases.128 warm full-kernel reads zero allocation/GDI; timings in acceptance. Full-head audit caught initial wrongly generalized blank oracle; earlier281Checked/Verified/Verified2/Unity evidence retained and rejected, superseded by281Corrected/CorrectedUnity. Existing rawVM12,421/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live glyph/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepare actual per-glyph51B70/base-font packets and shared font owner, respecting native decorated cache key/residency while ordinary renderer has no decorated cache. Native52320 recolor463080 does not clear glyph cache; do not invent rebuild invalidation. Concrete startup/catalog/default configuration and direct surface baseline remain required. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped281 direct advance/x86/rational/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectTextAdvance281Acceptance.json.

### Historical C3 native direct glyph preparation282 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared direct35598=0 uncached45E4E0 or decorated460250-miss query now composes actual51B70 ASCII calibration and GGO bitmap preparation. Native31478 disables calibration; fullwidth/mode0 use raw primary. Preserve exact raw60/current31424/GM20/bitmap and independent signed-SAR effect bitmap. Explicit catalog flags/known families include MS Mincho. Packet lookup has zero active allocation/GDI; no runtime font creation. Resident decorated cache hits must retain original packets and bypass calibration.

Native ordinary restores/deletes preceding temporary before every next nonblank glyph, then optionally calibrates ASCII; decorated restores base after calibrated miss. Wrapper44F8A0 uses initial selected ascent, substitutes reference ascent only for mode1. Per-glyph calibrated ascent does not replace initial draw baseline. Native52320/463080 rebuild does not clear decorated cache. Raw/shared ownership, logical3147C, cache key/residency and failure policy remain required before active producer integration.

Two owned x86 repeats/two .NET/current Unity PASS128 cases/82,724 exact bytes/87,626 checks;42 calibrated, modes48/40/40, formats44/42/42.2,050 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Fresh Unity-session owned captures match every raw/geometry/bitmap byte. Existing rawVM12,421/direct spacing4,096/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live cache/font/save/factory/video/full gameplay60FPS acceptance.

Next: actual decorated cache key/residency/shared owner and prepared raw font transitions, then concrete startup/catalog/default configuration and direct surface drawing. Cache423F30/42DD80 and native bootstrap/hash initialization under review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped282 direct glyph/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Acceptance.json.

### Historical C3 native decorated glyph cache283 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Direct35598=0/31478=0 cache keys preserve native low height byte, low(weight+1), encoded existing face-history index, character word and C-string truncation. Signed-byte hash wraps*33. Width/aspect/format/color are not added to keys.4097 buckets/75% historical insertion count/growth+4097/ascending rehash recovered. Ring4096 advances2; miss erases first occupied hash node with current ring value, preserves count and creates native collision holes, then retires paired ownership before replacement. Resident cache hit returns original prepared packet ID; no allocation/GDI. Bounded preallocated tables support12291 buckets; greater/full/zero-bitmap/GGO-error/physical pointers remain gated.

548 changed413DC0 rebuilds then resets hashes/rings/pointer arrays; unchanged548 retains state.52320/463080 alone does not reset. Explicit cache model remains unjoined to glyph/pixel/shared VM/config/save/factory owners. Native C-string zero-byte aliasing caught incorrect synthetic warm/fill expectations; corrected dedicated boundary sequences, retained truncation cases and failed evidence.

Two owned x86 repeats/independent Python/two .NET/current Unity PASS8,192 operations/401,428 bytes/157,188 checks;170 hits/8,021 misses, two growths/one reset, two still-resident queries hidden by eviction holes. Every key/hash/hit/miss/old packet/ring/count/capacity plus final table/pair residency exact.128 warm misses include3073 insertion growth; Unity p950.0068ms/max0.0416ms; hits p950.0001ms/max0.0021ms. Zero allocation/GDI. Existing rawVM12,421/glyph128/82,724bytes/direct spacing4,096/all1,728 effects7,077,888 pixels/font/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No active shared font/save/factory/video/full gameplay60FPS acceptance.

Next: join prepared direct glyph packets, native cache, shared font/current31424/35598/3147C and same actual204/205 GPU owner; then raw-font transition/canonical callback owner and native startup/configuration. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped283 native cache/x86/Python/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDecoratedGlyphCache283Acceptance.json.

### Historical C3 shared prepared direct text284 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Same VM/source-table owner now joins prepared direct51B70/base glyph packets, native decorated cache and shared31424/35598/3147C through actual204/205 and private GPU/B610. Ordinary calibration/temporary flags and decorated miss-only calibration preserve native ownership. Mode1 baseline uses reference ascent; other modes use initial base ascent. All three aspects/four effects/two blank-extent modes retain native spacing, signed-SAR/ordered ellipse pixels and cache hit geometry. Existing history resolves selected initial family at native bootstrap index2. Missing/empty sources skip35598; unsupported controls/zero-bitmap allocation and stale profiles gate before source writes. Single captured bitmap format only; dynamic format reset remains open.

Two owned x86 captures/independent Python/two .NET/fresh Unity PASS128 profiles/2,048 actual draws/8,388,608 exact source pixels plus2,048 complete rendered frames/8,716,220 checks.16,384 warm paired text/numeric/range frames zero allocation/active GDI/upload/grid work; Unity frame timings in acceptance. Existing1,728 effect cases/7,077,888 pixels/rawVM12,421/font/cache/history/finite/queue/composition/save203/prefix regressions PASS. Earlier empty-bitmap corpus correctly rejected, retained; nonempty bounded corpus plus explicit rejection check accepted. Protected originals/saves/player/backend unchanged. No dynamic native font/save/factory/video/full gameplay60FPS acceptance.

Next: concrete raw font transitions/canonical callback owner and native startup/configuration. Native163D0 nonzero aspect requires52080 before52320 and retains rotated width; mode0 width reset cannot stand in for it. Existing279 explicit52320 raw layout is not acceptance of complete nonzero-aspect075 sequencing. Recover preceding reference/current geometry and native rebuild/history order, then join prepared profiles. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped284 actual text/shared cache/source/full-frame/Unity regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectText284Acceptance.json.

### Historical C3 concrete prepared font callbacks286 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Sealed prepared raw-font graph now owns actual075/076/077/078/2BD/2DB/1A5 callbacks on same VM/source/shared glyph cache/31424. Native size163D0 nonzero aspect runs52080 prepass before52320 and preserves rotated width; primary bold leaves rotated weight. Colors/effects/repeated selections still rebuild. GDI272 snapshots retain all metric/ownership fields; repeated self edges require every raw356/GDI444 byte unchanged. Family selection applies rebuild, primary history, logical face, rotated history in native order. Known catalog/config/root are explicit; unknown/error/vertical policy remains gated. Runtime graph lookup/publish has no GDI/encoding/graph allocation and preserves cache/35598/3147C. Strict epoch tracking rejects stale profiles and retains VM logical assignment on late internal unprepared size failure.

285 two owned x86/two .NET PASS128 prepass/layout cases/63,492 bytes/63,746 checks,81 inherited widths retained.286 two owned x86/two .NET/fresh Unity PASS32 sequences/512 actual operations/544 exact native raw/field/reference/current states/193,668 bytes/206,785 checks.4,096 warm callbacks zero allocation/active GDI; timings in acceptance. Existing2842,048 exact source/full-frame cases/8,388,608 pixels,1,728 old effects/7,077,888 pixels/rawVM12,421/font/cache/history/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No new font/cache save, production factory, native-video or full gameplay60FPS acceptance.

Next: bind prepared direct text to selected native font node through same concrete callback owner, preserving resident glyph packets across changes and permitting only authorized completed generations. Then native startup/default/configuration,548/35584 reset, source-copy/movie/authentic prefix and versioned save. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped285–286 native prepass/actual callbacks/shared state/Unity regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontSession286Acceptance.json.

### Current C3 joined prepared font/text owner287 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Concrete font session now also owns actual204/205 through prepared profiles selected only by completed native callback generations. Each profile verifies exact raw primary, native requested size/aspect/weight, catalog index/pitch/reference box, selected face-history index and owned base/reference metrics. No arbitrary captured-epoch revival: standalone284 profiles remain strict; session profiles become current only for selected node/effect and accepted epoch. Runtime worker changes node without VM rebinding; same shared geometry/cache persists. Color/effect/repeated rebuilds and face/aspect/weight/size changes preserve native cache keys and earlier resident bitmaps. Missing/empty source/string still skips native drawing. SourceB61C1/scale1/displayAspect0/known Mincho/Gothic/gray4 are captured scope, not recovered startup/configuration.

Two owned x86 repeats/independent Python/two .NET/fresh Unity PASS32 sequences/512 font callbacks/544 states followed by1,088 actual204/205 draws:4,456,448 exact source pixels plus1,088 complete frames/4,485,857 checks. Native cache/shared geometry/flags after every draw exact.4,096 warm authorized rebuild/direct/numeric/full-range frames zero allocation/active GDI/upload/grid work; Unity p950.1124ms/max0.3934ms. Existing286 raw callback,2842,048 source/full-frame cases/8,388,608 pixels,1,728 old effects/7,077,888 pixels/rawVM12,421/font/cache/history/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No new producer save, production factory, native-video or full gameplay60FPS acceptance.

Next: recover actual startup/default/configuration and548/35584/reset caller ownership, then source-copy/movie/authentic presentation prefix and versioned save.35584 direct census has constructor zero as sole direct writer; do not assume saved AntiFontLevel controls it without actual caller proof. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped287 same font/text/cache/source/complete-frame owner and Unity regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontSessionText287Acceptance.json.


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

