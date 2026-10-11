# Readable BIN references — 2026-10-04

## Darkshade comparison — not investigated yet (2026-10-11)

The updated external database report and two scene/dynamic metadata catalogs are reviewed in [DarkshadeReconciliation.md](DarkshadeReconciliation.md). All **732/732** incoming selected-source hashes match `Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv`; the included scene catalog matches the dynamic catalog's baseline SHA-256. This is source correlation, not a fresh effective-VFS read or semantic verification.

New field/control/provider claims are **not investigated yet** and copied into our [uninvestigated intake](<Game Systems/DarkshadeUninvestigated.md>). The older `Readable_BIN_Files/Docs/kamidori-databases-analysis.md` remains immutable reference material; incoming updates do not overwrite it. Japanese/original, selected English, physical-version, candidate-scan and actual allocation counts remain distinct. External `.AI/TEMP`, IDA/live captures and linked reports are absent; their passes/user decisions are not our evidence or acceptance.

## Scope and provenance

### Divided C3 source recovery177–178

Relevant searches: Docs/kamidori-script-file-index.md and opcode index; ENG_Patched/BTL.TXT249@67EC source13366 and222@9CC8 gauge range; ALF_ORIGINAL/DATA1/SYSTEM4.TXT248@814 literal128. Effective SYSTEM4 SHA5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF matches the Readable header; ENG_Patched BTL BIN SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404. OpenMaid engine-re selected-target notes and opcodes.toml248 confirm another revision. Actual dispatch/native exports recover24900422940,24800422910,DividedTexture constructor004334F0/vtable005782B4/Draw00431EB0. PE tile256 is a pre-startup default, not current game value; actual SYSTEM4 changes it to128. Current34 scoped geometry/setter tests,97 real producer captures and physical synthetic raster proofs described in CombatNativeRangePresentation.md. No scene-parity/full tiled allocation claim. Future searches of Docs must constrain file globs and output size; database JSONL rows can contain unrelated names/text and are unnecessary for graphics recovery.


### Graphics recovery160–164

Confirmed address mismatch across engine revisions: Readable `u004...` labels for1FB/220/21C do not identify actual Kamidori handlers. Resolve through `Tools/Artifacts/OpcodeCensus/native-dispatch.csv`; actual1FB00420550→004855E0,22000421490→00485A40,21C00417DF0, main manager00411A40. The initially exported00411840 belongs to a message function, not Kamidori main manager. Effective BTL/ENG_Patched numeric239@3F24 and21C@3F8C prove Crossed Swords ownership90000 and sequencing; BUNKIMOVE ownership hypothesis rejected. Native exports and implementation evidence: `CombatNativeGraphicsWait.md`. OpenMaid remains secondary, independently verified against Kamidori.

User supplied `Doc/Readable_BIN_Files/` as an additional massive research reference. Include its indexes, numeric disassembly and BIN copies in new opcode/file/table searches. All references remain immutable; generated audits belong under `Tools/Artifacts/`. Never execute its in-place converter during port research. Keep protected-content masking and targeted inspection; no bulk dialogue/string-table dumps.

Conversion manifest reports PASS and 1,267 BIN files. Its recorded `F:\Kamidori_Modding_Project\Game_Files\Readable_BIN_Files` is historical provenance, not the current search root. Current manifest SHA-256: `554103C73B84332C0E6236C96200EEE9EF52724AA52C3F0698FD15F8143F619C`; opcode metadata SHA-256: `A6CDF9406A566CA8E4182AD127FE5FB166BD457DD9989AF67F82914823485EC4`.

Converter opcode source: Eushully-Bin-Editor commit `2393502f85e6d8466258cfa8c6c8c84a923d9f10`, `src-tauri/src/bin_format/opcodes.rs`, source SHA-256 `c65290cb5ec0e84d42a2f7bfd5c4610f59d0469907d38ff514448f4000d2eea6`. MIT source license does not authorize game-data redistribution. `Docs/kamidori-script-opcode-analysis.md` reports 269 observed opcodes across 1,265 scripts, independently checked arities, but semantic labels/categories copied from Open Maid. These are research hypotheses, not 269 additional native behavioral proofs. Historical `u004...` labels cannot establish Kamidori native addresses.

## Search order

### Reached startup input and unit producers — 2026-10-05

Readable ALF_ORIGINAL/DATA1/SYSTEM4.TXT identifies FE@6D0 count10,
10C bindings@6DC..768 and10B@7F4; effective VFS SYSTEM4 SHA
5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF
independently supplies actual bytes.142 bounded import validates all binding
words before publication; generic10B/10C dispatch remains unrecovered.
Readable ENG_Patched/SYS4INI.TXT states CLICKONUP1. Reference BIN/effective root
BIN SHA0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652 match;
actual bounded decompressed trailer read proves release phase. Native00465540
provides scan→VK map;00471270/0048F110/0048DD90 provide default/read/event owners.
OpenMaid's other-image no-ClickOnUp-reader claim does not establish this game's
behavior. Numeric/source142 proofs in NativePhysicalConfiguration142Complete.

Generic NewGame preparation must follow actual FIELD→SETCH/SETEN appearance
population, not startup where movie source inventory is empty. Effective FIELD
SHA0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4;
SETCH830B36B0AEAF858493EFC2C8C4F6674560C75EB682EE795EFC60B65969B2D96B;
SETEN95D63C449231FDF7D40CE8CB7B1825A8270196EEC5310E42EAF87C7BB64ED3AC.
These producer findings remain preparation gates, not new opcode parity claims.

1. Find candidate script/table/call-site in `Docs/` indexes and manifest.
2. Check relevant ALF_ORIGINAL/DATA1, APPEND and ENG_Patched versions; identify effective VFS override.
3. Match immutable BIN SHA-256 before transferring offsets/operands. Check numeric instruction sections without exposing unrelated strings.
4. Recover native dispatch/operand/manager contract; compare authentic runtime, then implement and test. Existing census confidence remains authoritative.

## Tutorial image and replay storage readiness — 2026-10-04

Effective SC4500 hash62F9C5A92E79E8A5CD386CAA24EA213043699B10BB4C5F31DE5F7C8A4840F37B matches ENG_Patched/patch. Image opcode1F9 at D198/DA60 reads exact global cellFD41B. Literal0x55 assignments include122 at2A74 and175 at34A0/3DA0; declared alternatives118/120/121 also prepare during loading. Only assignments to the actual global image-source cells are collected; unrelated cells, local shadows and nonpositive values are excluded. No future branches or text are executed or displayed. Evidence TutorialImageReadiness92 and Readable audit.

BTL effective hash8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404 declares1F8 at7EC0, target196,1024x128. Literal/current positive dimensions prepare private bounded64MiB replay storage during loading. Borrowed buffers cannot alias current or retained replay/prefix dependencies. Fresh full replay oracle remains unpooled; thirteen ownership cases and accepted pixels PASS. This changes allocation cost only, not texture opcode semantics.

## First combat audit

Expanded effective-VFS audit PASS (FreshVfsMetadata90/repeat-0 and repeat-1): FIELD ENG_Patched/patch SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8563 instructions; DRAWCH ALF_ORIGINAL/DATA1 `0130F35A8DFC6D32686E5BFDF6AC0805AB56CF449878ADBABCA5A2FB33601ED7`,54; DRAWCHP ENG_Patched `BFFFA1786768C86990D63225EE91BA2487814373FBDD544CADC2840D97654793`,421; SC4500 ENG_Patched/patch `62F9C5A92E79E8A5CD386CAA24EA213043699B10BB4C5F31DE5F7C8A4840F37B`,3002. Other copies remain distinct; semantic labels remain hypotheses.

### Portrait/font readiness review — 2026-10-04

Effective BTL SHA-256 `8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404` matches ENG_Patched/BTL.BIN; ALF_ORIGINAL differs. Numeric BTL offsets6A94/B01C/C578 select portrait bank538C4, stride15, columns11–14. FIELD@1BEC4 also reads column8; DRAWCH/DRAWCHP read7–10. Actual checkpoint source14180 occurs at538DB (unit1, column8). Thus loading-time readiness covers declared columns7–14 independently of appearance scratch presence/value; this is pure asset caching, not execution of future HP branches or CALCDMG. Build87 headless evidence: FieldPortraitReadiness87.

BTL literal font-size75, font-face1A5 and weight2BD declarations supplement currently reached text commands. Glyph alphabet includes native decimal overflow `#`. Font/glyph caching executes no VM instruction or RNG and displays no protected text. Existing implemented opcode contracts unchanged. Expanded audit now includes FIELD, DRAWCH, DRAWCHP and SC4500; effective hashes must be checked before adopting those offsets.

`Tools/Probes/CombatBoundaryProbe/ReadableReferenceAudit.cs` independently hashes and parses eleven relevant copies against manifest and current effective VFS. Evidence: `Tools/Artifacts/CombatC3Animated/ReadableOrderedExchange/repeat-0/readable-reference-audit.json`; repeat-1 agrees. No reference modification or string-table output.

| Script | Effective matching reference | Nonmatching reference |
|---|---|---|
| BTL | ENG_Patched/BTL.BIN, 3,076 instructions | ALF_ORIGINAL/DATA1, 3,069 |
| CALCDMG | ENG_Patched/CALCDMG.BIN, 806 | ALF_ORIGINAL/DATA1, 795 |
| ADDEXP | ENG_Patched/patch/ADDEXP.BIN, 284 | ALF_ORIGINAL/DATA1, 284 |
| REWARD | ENG_Patched/patch/REWARD.BIN, 422 | ALF_ORIGINAL/DATA1, 422 |
| BTANINIT | ALF_ORIGINAL/DATA1, 4,529 | None in bounded audit |
| COMMITBTL | ALF_ORIGINAL/DATA1, 369 | None in bounded audit |
| ADDITEM | ALF_ORIGINAL/DATA1, 74 | None in bounded audit |

Equal instruction counts do not imply equal bytes/offsets. Append-prefixed variants and remaining corpus are not covered by this first bounded comparison. No new opcode/effect parity claimed.
## Pending-wait input review — 2026-10-04

Callback follow-up131–133: ENG_Patched FIELD numeric listing registers
CC50ms@0x5E94 and dispatches CD@0x5248, separately from FB actions0..10 and
FF/100@0x5D78/0x5D7C. Native0041F060/00418810 and the all-immediate63960
write inventory prove that CC alone selects CD's timer target. Old listing
mnemonic get-input-type and legacy host input-target substitution are not native
CD authority. OpenMaid vm-map/opcodes.toml independently describes a timed
resource-owned callback in another revision; addresses are not transferred.
510 bounded new-policy callback assertions PASS; current legacy save histories
retain their old policy until versioned activation/replay/input hosting is ready.

Readable Docs/kamidori-script-opcode-analysis.md identifies0xC8 sleep and input
families; OpenMaid docs/engine-ctx-reference.md has separate sleep/ADV input
fields, with a different game revision. No foreign addresses or guessed semantics
ported. Actual Kamidori exports NativeWaitInput117/NativeWaitDevices118/
NativeWaitLevels119 prove consuming manager-edge polls versus per-instruction
held-level polls and the flag1 wait path. Effective BTL/ADDEXP script identities
remain as pinned by the existing audit. Pure timer primitive has137332 headless
assertions; no new opcode coverage/live policy claimed. See CombatHostWaitRecovery.md.


### C3 range ownership/allocation179 — 2026-10-05

Checked Readable Docs numeric indexes and existing hash-matched SYSTEM4/BTL provenance; OpenMaid docs/asset-resolution-re.md confirms its revision distinguishes ordinary1F9 and divided249 loaders. No new script offsets imported. Actual Kamidori native exports NativeChildAllocation179/Requirements179/Capabilities179 recover00490DFE/00490DD7/00490A22 device dimension normalization. Current-host physical GetLevelDesc evidence and immutable actual range captures are in CombatNativeRangePresentation.md. Device/source upload and full manager remain open; another revision's mnemonic addresses are not accepted.

### C3 actual source/range view180 — 2026-10-05

Readable Docs script index and ENG_Patched/patch/FIELD numeric229 sites at bytes3154C/33750 reviewed; header SHA0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4 matches effective VFS. Actual22900421690/00478DD0/00478E00 prove configured first/count ownership; reached captures show[1,50000) excludes90000-family gauges. OpenMaid docs/engine-re.md remains a different-revision primer; u004219E0 mnemonic is not the Kamidori native address. Source13366 resolves through priority VFS to patched SO016.AGF BMP32 SHA8E1E140EECA6A85D4B15E3F4C513F493BFC7388D1B796588467C214510194DBA. Native249 normalizes negative key toARGB0 before divided upload; initial raw-key research invalidated, corrected actual pixel/raster evidence retained in CombatNativeRangePresentation.md. No new opcode or production renderer/wait activation.

### C3 device and queue ownership181 — 2026-10-05

Readable Docs/kamidori-script-opcode-analysis.md numeric entries0223/0224 corroborate eight-operand queued transition/zero-operand clear. OpenMaid docs/engine-re.md foreground transition lifecycle is a primer only: its223 handler00423620 and worker0047F440 are different-revision addresses. Actual native-dispatch.csv instead maps223→004215B0,224→00417E20,21D→00421310. Read-only exports recover actual worker004862B0, independent queued tree and native scene nesting00476EF0/00476F30. Details and scoped headless/owned physical evidence in CombatNativeRangePresentation.md. No new opcode coverage or production timing/render acceptance.

### C3 type0 queue sampling182 — 2026-10-05

Continues same Readable numeric223/224 and OpenMaid crossfade references; exact actual engine worker branch addresses verified by scoped assembly exports. Generic/type3 slices rejected as type0 timing evidence; decisive type0 branches89812..898AE and fallback899E1..89B1D recover signed wrapped timing, zero-alpha delay boundary, double255/truncation and scratch36/37 ownership. Internal separate queue20 tests plus full repeated exchange PASS; no production/coverage increment. See CombatNativeRangePresentation.md, NativeSurfaceQueue182Verified and NativeQueueType0Composite182Verified.

### C3 native range pass and explicit clear183 — 2026-10-05

Reviewed Readable Docs opcode0222/0223/0224 and existing effective BTL provenance; actual native-dispatch22200421570→00489DF0 remains authority. OpenMaid engine-re.md late incremental-range correction corroborates that222 preserves prior target pixels and20E owns clear, but its482230/4709D0/470A10 addresses are another revision. New actual VM diagnostic witnesses97 BTL20E@95F0 operations before9CC8 gauge222, counts76..172 with same retained target lifetime/generation. No content strings/images decoded for this investigation. Internal range-pass23 headless cases and owned x86/x64/repeated incremental targets PASS; no production opcode/clock/raster acceptance increment. See CombatNativeRangePresentation.md.

### Native queued effects188

Readable Docs numeric0223/0224 and effective patched BTL range producers remain script provenance; OpenMaid engine-re.md type0 primer remains another-revision corroboration. Actual shader quad0047E280 and effect/resource helpers00495F4A/00495E37/004A5D35 verified from original read-only exports. RCDATA200/201/203 payload hashes, half-pixel constant and comment-free technical shader contracts retained in CombatNativeRangePresentation.md/NativeQueueEffectPayload188Final. Direct scratch-target sampling ABI2 pixel equivalence is physically proved; Fade effects/zero-alpha behavior/full queued compositor are not yet physically accepted. No new opcode coverage or authored script modification.
## C3 Fade/fallback189 retained numeric evidence — 2026-10-05

No new opcode/file census coverage. Existing Readable numeric0223/0224 index/effective BTL and OpenMaid type0 primer remain reference; actual Kamidori native assembly/resource payloads authoritative. Owned NativeQueueFade189Final proves retained200/201 shader/VB versus prepared draw and fallback81,920 pixels exact across x86/x64 repeats; installed D3DX24 interface differs from native embedded revision, so raw slots cannot transfer. Zero-alpha diagnostics retained; original embedded compiler/clock/manager/native-video equivalence remains open. See CombatNativeRangePresentation.md. Protected originals/checkpoint/bak/shipping179 unchanged; no production activation.

## C3 numeric timing/FPU190 — 2026-10-05

Existing Readable numeric0223/0224 and OpenMaid crossfade primer retained; no new opcode/file census coverage. Actual type0 timing0048981F..898A7 and alpha00489AAB..89AF4 authoritative. NativeQueueProgress190FinalVerified staged rational versus owned x86 arithmetic156,546 records/626,184 fields exact for explicit24/53/64 profiles;128 adversarial53/64 differences. NativeQueuePrecision190Create recovers00476E80 device flags without FPU preserve, owned matching flags select nearest24. Full native host/thread/reset/compiler policy still unjoined. See CombatNativeRangePresentation.md; no production change, original/checkpoint/shipping179 protected.

## C3 managed24 arithmetic191 — 2026-10-05

No new opcode/file recovery;190 native timing/FPU and existing Readable/OpenMaid references authoritative. Explicit24 progress/fallback service matched owned190 oracle72,108 checks/run, two .NET and two Unity-bundled Mono runs. Double-rounded division rejected and replaced with exact quotient rounding. Queue/exchange regression PASS; Editor project/render fixture blocked by licensing exit198, no new Unity/pixel/FPS acceptance. Source unbound; shipping179 unchanged. See CombatNativeRangePresentation.md.


## C3 milestone192 — prepared fallback and owned probe failure handling

No new opcode/script/text/image recovery this milestone. Retained190 arithmetic and187/188 target/queue evidence used; immutable Readable_BIN_Files identities unchanged. Native auto vertex-processing order from retained00476E80 export informs private backend; managed FPU-preserve remains explicit isolation, not proof of native host policy. See CombatNativeRangePresentation.md milestone192 identities/failed device-creation scope.


## C3 milestone193 — owned host verification

No new opcode/file/table investigation; no Readable_BIN_Files or original bytes changed. Current backend and retained native-shaped oracle identities reverified. New managed loaded-device/library/driver diagnostics and current-backend raster proofs recorded in CombatNativeRangePresentation.md. Earlier host creation failure is not established as native semantics or opcode failure.


## C3 milestone194 — prepared Fade

Uses previously retained188 native shader quad/effect exports and190 arithmetic/device evidence; no new opcode/script/string/media investigation or Readable_BIN_Files modification. Exact RCDATA200/201 payload hashes pinned;203/full-worker initialization still unbound. New independent clock-derived x86 oracle and prepared x64 callback comparison documented in CombatNativeRangePresentation.md. Installed D3DX24 remains research compiler, not original embedded compiler equivalence.


## C3 195–197 — initialization, matrix, prepared type0 host

Consulted Readable Docs0223/0224 numeric opcode indexes and OpenMaid engine-re queued/wait-owner primer. Actual read-only Ghidra195 exports00486D50 initialization00486D50..00486EF0 and tail00489B1D..00489BE1 establish Kamidori contracts;1870047B370/0047B510 assembly establishes raw matrix scope. No new script offsets, strings or unknown imagery inspected. Prepared host/203 setup and actual Unity proof remain separate from full VM/session activation. See CombatNativeRangePresentation.md.

## VM/range/frame198-202 (2026-10-06)

Reviewed exact numeric0222/0223/0224 Docs index and existing effective BTL provenance/manifest; actual native175/181 handler exports and00489C40 frame export govern binding. OpenMaid engine-re.md remains another-revision primer, no addresses imported. No authored bytes changed or new opcode census coverage claimed. PreparedFrameVm202Acceptance.json retains reference/source/result identities. Full timing/session/native-video acceptance remains open.

## C3 static prefix217 / numeric window geometry218-219 (2026-10-06)

Immutable Readable opcode/file indexes and conversion manifest consulted; SYS4INI identity0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652 retained.217 numeric view trace uses effective FIELD209 identity;81 commands/final229 reset precede static22C/22A at boundary142,371. OpenMaid engine-re/phase-a/opcode-reference window/aspect notes reviewed as another-revision primer. Native00476820/00471270/0042DD80 and21900477B20/004773A0/004130E0 exports govern Kamidori contracts. No original/reference mutations, unknown content exposure or installed preference inspection. Defaults all0 are constructor evidence, not user-effective settings. See217/218 acceptance manifests.

### Copied record matrix recovery222

Effective BTL/FIELD numeric census and saved-prefix observer retain11,214 commands/293 live records at input142,371; no finite channels currently live. Relevant Readable BTL sites217@3EDC/1FD@3F00,1FF@4644/4684 and220@46C4/4714/4764 match effective numeric parser. OpenMaid SYS4422 anchor notes are primer only. Actual native fresh exports485410/485570/4855E0/4856B0/4857F0/485A40/4864E0 establish ordinary copied-record contracts; see CombatNativeRecordMatrices.md. No unknown content decoded or references modified.

### Native rotation223

Readable BTL1FE sites9950/9C58 use axis0/0/1 and local degree operands; effective parser confirms exactly2 sites, no21F. Actual prefix includes116 immediate rotations. Native492E3D/492E66 plus5B5BD8 dispatch-table seed and4DA337 SSE table prove scalar FSINCOS remains selected while vector normalization uses49304. Other-revision OpenMaid labels are not native dispatch proof. See CombatNativeRecordMatrices.md and223 acceptance.

### Native local color/atlas224

Actual79170, native-202-2034856F0/485740 and native-field-238-239485B20 recover raw/current/target/local color and rectangle. Readable BTL239@3F24 supplies90000,0/1000/28/7/0; scoped integer tests use synthetic128 rectangles only. No pixel/asset/production/native-video/FPS claim. See224 acceptance and CombatNativeRecordMatrices.md.

## Ambient225-226 numeric follow-up —2026-10-06

Effective BTL SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404:202×32/203×40/239×2/no230..235. FIELD SHA0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4:202×5/203×28/239×2/230×1/232×1. Readable_BIN_Files/ENG_Patched BTL/FIELD retained immutable; prior manifest identities remain prerequisite. Saved prefix numeric observation reaches230×12/231×613/232×5, input142371/RNG2888055511. Expanded NumericRecordMatrixReview includes233..235 as well. OpenMaid docs engine-re cyclic-channel/engine-ctx previous-clock notes serve as primer only; native SYS4433 A400 bounded assembly proves integer DIV/IDIV atlas indexing and differing finite/ambient selected38 window branches. Native setters485C00..485F80 prove230 reset retains four non-atlas starts, clears21C..230; no unknown strings, imagery or audio exposed. Evidence NativeAmbient225Setters/NativeAmbient225Tail/NativeRecordAmbient226Review; independent owned proofs do not execute original engine or establish raw prefix ownership/production rendering.

##236 retained record lifecycle numeric verification

Effective VFS BTL matches ENG_Patched/BTL.BIN; FIELD matches ENG_Patched/patch/FIELD.BIN, not unpatched FIELD. Identity checks enforce hashes before using sites. Native84330/84370/843C0/4851E0/485000/486120 reviewed for1F6/1F7/21D/214/215; readable Docs index and OpenMaid vm-map/docs consulted. Older revision offsets/reset wording not adopted. Numeric actual sites/operands and saved-prefix counts: NativeRecordLifecycle236Prefix/managed-0/native-record-matrix-review.json; source pins NativeRecordLifecycle236Acceptance.json. No unknown content exposure.

## Canonical raw VM241

Readable Docs index and OpenMaid opcode-leads consulted. Effective/readable patched BTL SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404; patched FIELD SHA0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4. Numeric BTL1FB@3E60/217@3EDC/1FD@3F00 and220@46C4 onwards confirm relevant authored contracts. Native handlers determine behavior, imported historical labels do not. Actual canonical partial VM52 checks pass; full raw authentic prefix not claimed.

## C3 source/image ownership246–252 numeric findings

Effective BTL8687A3D9 and FIELD0C93C681 identities unchanged. Readable BIN/OpenMaid opcode indexes remain primer only; original executable confirms208/209 metrics/bounds,1FA movie-first/lock/release,1F8 unconditional replacement and1F9/249 resolve/key/repeated-slot ordering. Resource718/key71C/created728 distinct; fresh484DF0 source/lock loop and413E50 movie clear do not initialize reload records.403720 fixed40-byte BMP header and bottom-up rows;401620 ACIF24 dimensions/allocation;46B47032-bit exactARGB key. No text/story/image viewing.431D00 divided virtual+20 throws10007;46C590 normal returns40C D3D texture.47E580/47E600 LockRect/UnlockRect nativeB610 sequencing now under review, not accepted as implemented.

## C3 mutable source/text numeric re-audit253–257

Readable SYSTEM4/BTL indexes and OpenMaid vm-map/docs checked for surface fill/text families; original revision remains authoritative.20B420D60 evaluates X1/Y2/width3/height4/alpha5/RGB6/ID0;47F960 writes728 before validation/retained-bounds clipping and virtual+18.46B27032-bit negative alpha preserves alpha; nonnegative replaces low byte.46B020 kind0 allocates uninitialized managed32-bit texture; no implicit blank fill.45CFF0 native glyph65/17/max-alpha differs from accepted legacy presentation.204/205 order corrections documented in NativeOpcodeEvidence.md; full native font/GDI/B610 producer still gated. Effective BTL8687A3D9/FIELD0C93C681 identities unchanged.


### Native font259 source review — 2026-10-06

Readable effectiveBTL indexes contain1A5global-string27A atword1FD9/225C; SYSTEM4 text-aspect2DB route and OpenMaid engine-re.md/fontcatalog/vm-map checked without reading story strings. OpenMaid records mode1 atSYSTEM4@BD, native235C0 fresh export agrees313D0write/progress3/rebuild. Native588D0/58C10/52320/51B70 remain authority for our revision; font/profile offsets differ from prequel. Selected ANSI GDI numeric packet proof259 does not close actual script-selected font/aspect/substitution. No original files changed.


### Numeric text260 source review — 2026-10-06

EffectiveBTL readable205 numeric sites use width3/10000 and10004 flags atknownforecast regions; numeric-only operands inspected, no strings/story exposure. OpenMaid engine-re/vm-map numeric contracts checked asprimer, original407260/4181F0/404DA0 authority. Full-width/sign/alignment explicit260 oracle; selected native font/extent and actualVM205 producer still pending.


### Native text262 prepared producer review — 2026-10-06

Prepared captured mode0/plain source writer uses original420A60/420AB0/44F8A0/45E4E0contracts,259ANSI font cache and260numeric bytes. Existing effectiveBTL numeric205/font1A5/SYSTEM4aspect2DBlookup retained; OpenMaid remainsprimer. Native style/aspect/reference/default-font callbacks not replaced by accepted legacy metadata; next263 fresh51340/51910/4FF60/catalog exports recover these dependencies. No new original content exposed or files changed.

## Native displaced text265 — 2026-10-07

Native shadow265 reviewed readableeffectiveBTL8687A3D9/FIELD0C93C681 and OpenMaid1A4effectnotes. OpenMaidprequel564/568 differs; original568/56C offsets authoritative. Source audit records numeric tokencounts only, not decodedopcode census; no story strings exposed. Actual204/205/GPU768frame proof does not close font/aspect/other effects/fullprefix.


### Native font sequencing270 — 2026-10-07

270 numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native font layout271 — 2026-10-07

271 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native font ownership272 — 2026-10-07

272 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native font catalog273 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native font catalog commands274 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native raw font bootstrap275 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native aspect helpers276 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native family selection277 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native global calibration278 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native complete font layout279 — 2026-10-07

273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.


### Native face history280 — 2026-10-07

58C10/2C080 exact histories proved32 sequences/288 snapshots/132548 bytes/129316 checks. Native42BF30 resizes,42BFF0 pushes. Unknown family logging returns through431C00; no intrinsic abort. Native evidence280Vector/ErrorPolicy/ErrorSink/ErrorTerminal retained. Existing numeric SYSTEM4/CHECKCONFIG/SELFONT effective Readable BIN census274 and OpenMaid font references retained; revision-local native authority. Live selector/font/glyph/save/factory remains required.


### Native direct text advance281 — 2026-10-07

45E4E0/460250 full-head+tail assembly proves distinct successful glyph/blank paths. New kernel4096 cases/16388 bytes/4105 checks matches owned PC24 and rational arithmetic. Earlier281 partial blank proof rejected before acceptance. Native282CacheIdentity/GlyphKeys/RebuildCache evidence retained: ordinary has no decorated cache;52320 color preparation463080 does not clear cache. Effective Readable BIN numeric font census274 and OpenMaid SYS4433 ADV section retained; ADV spacing cannot transfer wholesale to direct surface.


### Native direct glyph282 — 2026-10-07

51B70/base GGO descriptors128/82724bytes/87626checks proved against owned x86. ASCII-only calibration, raw/current31424/GGO/SAR bytes exact. Native282DirectWrapper/GlyphKeys/CacheIdentity/RebuildCache evidence proves temporary restore/initial baseline and preserved cache across52320; actual cache/shared font owner remains required. Effective Readable BIN census274 and OpenMaid ADV distinction retained.


### Native decorated glyph cache283 — 2026-10-07

460250/423F30/42DD80/2D990/413C70/413D40/413DC0 logical direct positive-packet cache8192 operations/401428bytes/157188checks matches owned x86 and independent Python. Native binary key truncation/byte-sign hashing/collision holes/ring/history/growth/reset preserved. Actual shared font/GDI-packet/pixel/save/factory integration remains required. Native283CacheBootstrap/CacheReset/HashInitialize and282GlyphKeys/CacheIdentity evidence retained; effective Readable font census274/OpenMaid references retained.


### Shared native direct text284 — 2026-10-07

Actual204/205 captured direct modes0/1/2 effects0–3 and shared cache/31424/35598/3147C:2048 exact source/full-frame cases,8388608 pixels. Explicit native bootstrap index2; controls/zero-bitmap/stale owner rejection preserved. Native282/283 evidence and effective Readable font census274/OpenMaid references retained. Native163D0 nonzero aspect pre-calibrates52080 before52320 and retains rotated width; actual transition/startup/save/factory remains required.


### Prepared native font callbacks285–286 — 2026-10-07

163D0 nonzero aspect requires preceding-reference52080 prepass before52320, retaining rotated width.128 exact cases63492bytes. Actual075/076/077/078/2BD/2DB/1A5 sealed graph512 commands544 exact states193668bytes. Same native VM/source/cache/geometry with full GDI272 snapshots and ordered face history. Native259/282 evidence; Readable census274 and OpenMaid SYS4422-only size description are retained as revision-specific context, not Kamidori authority. Text delegation/startup/config/error/format reset/new save/factory remain open.


### Joined native font/text owner287 — 2026-10-07

512 native font callbacks/544 states followed by1088 actual204/205 draws,4456448 exact source pixels and full frames versus owned x86/Python; current native epoch/node/effect authorizes prepared profiles without VM rebinding. Exact catalog/reference-box/history/base-metric profile identity and retained native cache packets. Explicit Mincho/Gothic/gray4/source1/scale1/display0; not startup/config/reset/new save/factory/video acceptance. Native35584 census has ctor588D0 zero as sole direct writer; actual configuration caller remains required. Readable274 font census/native259–283/OpenMaid revision evidence retained.

### Current C3 canonical surface copy289 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Actual207 now dispatches through canonical source owner with progress17, all native repeated reads and wrapped rectangle arithmetic.47E670 marks destination728 before source/destination validation, clips destination then source while shifting corresponding edges, tests only source emptiness and skips physical worker for empty rectangles. Captured same-table copier is required; missing/foreign/unprepared/error paths remain internal gates rather than guessed native logging policy. No legacy layer/blit/RNG/manager dirty mutation. No GPU copy implementation yet.

Agent test: PASS independent Python/two .NET/fresh Unity4,096 cases/49,719 checks,70 nonempty calls and4,026 empty cases;4,096 warm dispatches zero allocation. Existing physical/font/text/source/frame/finite/queue/composition/save203/rawVM12,421 regressions PASS; protected originals/checkpoints/shipping/backend unchanged. Initial Unity wrapper rejected raw aggregate12,420 after one obsolete unsupported207 assertion was removed; added meaningful manager dirty/RNG copy invariant and explicit copy report gate, retained failure. Final Unity PASS. Evidence:NativeSurfaceCopy289Acceptance.json.

Next: recover exact same-format D3DX copy pixel/alias/ownership path and attach prepared physical copier, then movie-picture producer/authentic prefix and versioned save. Native settings/reset288 stays explicit; corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio and urgent postcombat queue unchanged. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause.


### Current C3 physical native surface copy290 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Same canonical207 writer now copies ordinary kind0/managed/A8R8G8B8/equal extent pixels into existing private texture, preserving hidden RGB/alpha/outside pixels. Native490E9A alias source snapshot and4975D8 raw-byte fast copy recovered; system32 D3DX9_24 is an independent owned-library oracle, original game code never executes. Alias scratch preallocated with source preparation; no active texture/scratch/grid creation. Publication increments destination content once after successful copy. Stale/shared/locked/wrong-kind/undefined-partial/nonmatching bindings gate. Native kind1/2/divided3 staging/error/undefined coverage remains open.

Agent test: PASS two .NET/fresh Unity512 actual207 cases (256 alias attempts;75 nonempty copies),113,152 exact source pixels plus512 complete frames/115,203 checks against system D3DX plus independent snapshots.4,096 warm copy/range frames zero allocation/upload/grid, exact timings in acceptance. Existing full backend6,356,992 pixels, rawVM12,421/font/text/cache/source/frame/finite/queue/composition/save203/prefix regressions PASS; protected originals/checkpoints/shipping unchanged. Development backend adds rectangle-copy ABI1 beside existing APIs; new DLL hash in acceptance. Initial C++ CopyRect/Win32-name collision fixed before adoption, failed logs retained.

Effective/readable DRAWMINIMAP BIN SHA A157AD7C6C3024F4F4F638F531E0074DEE019EF6A98904971C23173795077B94 identical;21 numeric207 callers retained. Old effective-call-sites.csv identifies decompiled TXT hash, not BIN identity; use Corpus/effective-sys4-scripts.csv for bytes. Static caller proof is not authentic execution acceptance.

Next: join native movie-picture copy to canonical private source owner, then authentic prefix/live settings/font/source save and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Urgent postcombat queue unchanged. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence:NativeSourceCopy290Acceptance.json.


### Movie owner research295 — 2026-10-07

Effective/readable ENG_Patched BTL BIN8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404 retained. Numeric236 byte sites10D24/1115C/12354 inspected without string tables. Readable u004221A0 is historical semantic label; native dispatch236 is00421D60. OpenMaid engine-re RGB24/32 preroll/texture documentation checked as secondary hypothesis; native68230/468DC0 and real DoRenderSample callbacks authoritative. No new authentic opcode execution claimed.


### Movie ownership296 numeric cross-reference

Native236 dispatch00421D60 is authoritative; Readable BTL historical label004221A0 is not dispatch proof. Effective/ReadableENG BTL SHA2568687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404 retained. Numeric236 byte sites10D24/1115C/12354;23A F440;1FA3FA4/C260/C2F4/CEE0. OpenMaid23A boolean/null0 agrees with native0042B380; native source42C and original binary ownership remain authoritative. Evidence:NativeMovieVm296Evidence and NativeMovieVm296Acceptance.json.


### Saved-prefix ownership inventory300

All20 reached effective script identities match Readable BIN bytes; detailed paths/hashes in NativePrefixOwnership300Targets/readable-cross-reference.json. Root label cannot identify source alone: bounded SYSTEM4 surface bootstrap and GAMESTART both use vm.Start(root); exact instruction bytes prove each observed root provenance. Numeric/hash-only inventory retains target/source/font caller order; full startup/native timing/pixel ownership remain separate.


## C3 command301 native contract update — 2026-10-07

Actual1F4/1F5/20C/20D/20E now route in explicit coupled native presentation policy. Native hold/nesting/raw-clock/callback-PC, unsigned target and color/depth/window ordering verified in37 assertions across two fresh .NET processes; legacy/RNG preserved. Native source/target alias and depth still unprepared; unsupported clear stops before mutation. Native initialization research identifies kind2 targets1/2 and kind1 targets14/70; D16 default depth and format capability cannot be approximated. Effective/Readable identities and numeric call sites use300 hash-pinned inventory; OpenMaid marker/no-op interpretation does not establish Kamidori behavior. Full contracts and artifacts:Doc/CombatNativeTargetCommands.md and NativePresentationCommands301Acceptance.json. Initial sandbox Unity/license and physical CreateDevice failures retained; authorized host-session Unity/full physical regressions PASS. Native target/depth binding and representative gameplay60FPS remain gates. C3 open, C4 gated, shipping179 unchanged.

## Canonical queued ownership305 — 2026-10-07

Continues effective/Readable223/224 type0 sites and OpenMaid crossfade primer referenced182/195. Kamidori48959C..489B1D raw-registry underlay/range/suppression now joins same canonical target/source selector as20D/20E and dynamic projection304. Existing accepted shader/fallback primitive retained. Three levels/six clocks/147,456 complete pixels versus independent physical reference PASS; native scratch36/37/window38 bootstrap remains open. No new opcode coverage claimed. See NativeCanonicalQueue305Acceptance.json.

## Native context target bootstrap306 — 2026-10-07

Readable Docs numeric20D/20E catalog and OpenMaid engine-re retained lifecycle/create-surface/type0 sections reviewed. Kamidori481D70/481C60 and477C20 determine internal36/37/38 bootstrap; these are native startup helpers, not invented script opcodes. Shader-version selection, kind2 capability usage0 and independent window/logical geometry recovered from exact native instructions. OpenMaid revisions remain primer only. No opcode coverage increment. Evidence:NativeTargetBootstrap306Acceptance.json.

## Native window publication308 — 2026-10-07

Existing actual20D/20E/20C opcode catalog and Readable_BIN cross-reference retained. Static483390/481FD0/47DAC0/4864E0 establish direct source38 publication, ONE/ZERO window override and cleared copied-record transform; no new opcode coverage claimed. OpenMaidEngine retained-window/sprite implementation remains primer, not native authority. Acceptance:Tools/Artifacts/CombatC3Animated/NativeWindowPublication308Acceptance.json.

### Native private display background348 - 2026-10-08

Progress348: native25A stores raw mode/color then independently recreates private background sourceB618 for each reached display/window condition. Actual cold window-mode0 fixture creates two distinct1024x576 lifetimes outside ordinary1000-slot bank;1179648 opaque-black pixels exact in two fresh1179677-check startup runs, exact006@2080 frontier after12153 instructions. Native4803D0 uses device470/474 window dimensions, correcting OpenMaid logical-canvas wording. Same-raster/source ownership, malformed/read errors, signed colors, six mode combinations, occurrence exhaustion and retirement proven;24 physical cases/2550 checks/2448 pixels in full .NET twice/fresh Unity. Initial test expected BGR from RGBA readback; corrected oracle, runtime color path unchanged, failure retained. No active upload/allocation or RNG changes. Explicit cold window profile remains scoped; live B618 manager draw/full boot/factory/fresh native-timing save/video/gameplay acceptance open. Shipping/protected checkpoints unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup348Acceptance.json.


### Native constructor codec/preloaded contexts349 - 2026-10-08

Progress349: native constructor CRT recipe now exposes actual nonzero codec key/ROL21 encoded-zero/eight-pair reseed; existing game reseed remains exact.521 independent owned System32 CRT cases/4169 checks in .NET twice and Unity. Native006 preloads authored29/30/31 without executing bodies, uses constructor-derived codec guard and owned debugger query before operand reads, prepared separate local banks, parent/progress/restore/history metadata and callback disposal. Native008 with loaded owner restarts PC and retains locals; replacement consumes fresh bank, missing loaded slot rejects without lazy resolver; existing legacy resolver behavior preserved.19 shared VM tests cover load/activation/return/replacement/errors. Two fresh31-check actual startup prefixes execute12156 operations, deliberately stop StepLimit before unprepared1F8@2140; research budget is not native wait/frame boundary. Full .NET twice/fresh Unity rendering/state/save/timing regressions PASS. Initial unprepared-canvas exception, missing fixture termination and failed build retained. Negative/active replacement and failed-load partial-state ownership remain open. Synthetic constructor tick1000 is fixture only; no native save timestamps inferred. Factory off, shipping/protected checkpoints unchanged, complete boot/live manager/full producer persistence/fresh timing save/native video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup349Acceptance.json.


### Native shared canvas/INIT2 startup350 — 2026-10-08

Progress350: same canonical startup now executes authored1F8 ordinary shared canvas3(1024x576/kind0),20B full opaque-white fill and remaining1F9 image loads15/17. Two fresh589860-check prefixes prove589824 pixels/all three resource identities/zero keys/closed archive leases, no active upload/draw/RNG. Cold-prepared effective INIT2 matches Readable patched bytes;77040 body/nested operations complete, every integer/float/string global equals independent execution. Two fresh589867-check joined routes89209 operations reach exact unprepared1A5@2456 after seven native size/color/weight rebuilds, current epoch intact. Size transition requires explicit subsequent rebuilds rather than assumed stable self edge. Tools-only producer join, runtime/shipping/checkpoints/GPU unchanged; targeted owned hidden D3D9 readback/state tests suffice, no repeated full suite. Failed build/cold-call closure/unprepared external/rebuild assertions retained. Constructor-empty catalog remains fixture; complete native boot/catalog/factory/manager/full persistence/fresh recorded timing/video/gameplay gates open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup350Acceptance.json.


### Native pre-script font catalog351 — 2026-10-08

Progress351: native pre-script415A20 catalog stage recovered through settings471270/vtable57EF00(+30 font links,+34 checker vector),40B060 packing and458040 enumeration/pruning. Three repeated authored VALIDFONTCHECKER pairs retained; read-only32-bit HKLM Windows FontLink metadata yields83 names/74 exclusions.67 ordered ANSI families/pitch/stock exactly match independent owned x86 GDI in two fresh processes; unchanged legacy32 native oracle also exact. Authored INITCONFIG/CHECKCONFIG queries prepared cold; actual1A5 family selection and2BD bold700/size22 complete through ten rebuilds/current epoch. Two fresh589876-check startup routes89216 instructions stop exact unsupported130@2556. Every INIT2 global still matches independent execution, all589824 canvas pixels exact, no active GDI/upload/draw/RNG change. Constructor-empty catalog remains historical narrower fixture; never fresh boot acceptance. Tools-only join, existing runtime/shipping/checkpoints/GPU unchanged, no redundant full suite. Initial input cursor/query/rebuild failures retained. Synthetic constructor/unit-window profile remains; complete boot/window/config/live manager/factory/full producer persistence/fresh native timing/video/gameplay gates open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup351Acceptance.json.


### Native initial-root-run352 — 2026-10-08

Progress352: correction to351 wording: native130 is initial-root-run query, not display-mode query; numeric351 proof unchanged. Actual2A450 publishes5927C constructor1 through resolved output at progress3. Same engine owner survives fixture root starts; duplicate/late/unowned/invalid output/malformed guards proven. Native9 is sole later writer but complete reset remains unrecovered; opted native owner rejects legacy teardown, never clears only flag. Eighteen .NET/fresh Unity checks plus two same-binary589877-check actual startup prefixes89217 operations publish local2=1 before LOGO/OP branch; research StepLimit@2568 is not authored frame. Native movie20F/210/211 framing recovered3/1/1; complete LOGO25/OP8 parse matches Readable BINs, no guessed movie execution. Measured full .NET twice/fresh Unity rendering/state/save/timing suites PASS. Initial second-process warmed callback stall retained without telemetry/cause; failure-only metrics added,16.67ms unchanged; accepted callback maxima1.8116/1.6129ms. Shipping/checkpoints/GPU unchanged, factory off; full root opening/native manager/clock/window/persistence/fresh timing/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup352Acceptance.json.


### Native opening pre-wait353 — 2026-10-08

Progress353: same canonical startup VM now executes actual SYSTEM4 call3@2596 into LOGO17731 and reaches genuine authored21C@652/resume656 after89236 operations, twice. All immediate pre-wait image/layer/color/fade commands complete atomically; no StepLimit boundary used. Three ordinary records90000..90002 match all185 words against independent native setter recipe. Both lazy fade origins remain0 before first manager pass:500ms fade-out and4500ms delay+500ms fade-in. Image17710/source42 exact prepared1024x576 pixels/key0; all four image leases close. Pending/host wait ownership established; zero active GDI/upload/draw and unchanged RNG. Tools-only scope; accepted352 runtime regressions remain applicable. Physical manager/live clock/media/audio/window/full producer persistence/fresh native checkpoint/video/gameplay acceptance still open. Shipping/checkpoints/GPU unchanged; factory off. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup353Acceptance.json.


### Canonical authored opening manager354 — 2026-10-08

Progress354: same actual SYSTEM4/LOGO-produced records/source/image/font owners joined to canonical range/queue manager and real hidden native device/backbuffer/scratch bootstrap, Begin/End/Present. Ten authored boundary/intermediate clocks compare5898240 pixels exactly against independent direct-raster fade arithmetic, twice. Lazy origins initialize at first captured manager clock1000; pending remains through complete4500+500ms sequence and clears exactly at5000ms. No extra source preparation/RNG. Default hidden-device geometry mismatch corrected via existing native device parameters. Independent oracle A8 alpha mismatch corrected to proven native X8 format; all channels remain exact. Failures, failed compile and excluded stale run retained. Tools-only, explicit synthetic clock/unit-window/outer1/shader0 profile; no physical/live C3 timing acceptance. Shipping/checkpoints/GPU unchanged, factory off. Complete window/private background/live VM dispatch/audio/movie/persistence/fresh native checkpoint/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup354Acceptance.json.


### Native modal/direct movie ownership357 — 2026-10-08

Progress357: batched native modal20F/210/211 and movie ready/pending/interlock/cancellation exports corroborate existing manager ownership. Native20F directly calls689C0 Run, unlike236 delayed68AF0 scheduling. New internal direct Run primitive preserves424/428/42C/430, publishes440/playing only after asynchronous acknowledgment, and retains native ignored HRESULT behavior. Forty-eight checks across six flags PASS twice/.NET and Unity, with captured source/epoch/retirement and overlapping transport guards. Repeated full .NET and fresh pinned Unity suites PASS. Initial Unity had one21.8454ms text-composition sample of16384 (p950.4271ms), exact2048 rendered cases/state; failure retained. Unchanged-source repeat PASS, cause unproved,16.67ms gate unchanged; no full gameplay performance acceptance inferred. Modal20F VM/backend/audio/routing remains unsupported,210/211 framing only. Shipping/checkpoints/GPU unchanged; factory off, no compatibility timestamp synthesis. Complete boot/window/live manager/modal/media/audio/producer persistence/fresh native save/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect357Acceptance.json.


### Native direct movie backend358 — 2026-10-08

Progress358: prepared canonical backend now exposes direct689C0 Run with explicit asynchronous acknowledgment barrier; native presence publishes only after completion, scheduling origin/delay remain0, and manager/frame queries reject partial acknowledgment. Real muted MVB010 callbacks, no fabricated preroll, flags4/6 EOF transparent clear/retained pixels, source epochs and no active upload/grid work PASS in two fresh focused processes, two measured full .NET processes and pinned Unity. Direct movie frame maxima1.6386/2.0209ms .NET and1.9325ms Unity. Initial full second process failed one23.447ms text sample among16384 with2048 exact rendered cases; retained. Added allocation-free text/numeric/composition phase telemetry before rerun; measured text maxima4.8288/8.0536ms .NET and2.6078ms Unity, strict16.67ms unchanged, cause unproved. Modal20F/210/211 VM routing, authentic LOGO/OP/media/audio/cadence and canonical replay remain open. Shipping/checkpoints/GPU unchanged; factory off; no compatibility timestamp synthesis or native save/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect358Acceptance.json.


### Native modal bank/input/cancellation359 — 2026-10-08

Progress359: constructor-empty legacy56E5C modal branch now has an internal owned service preserving captured pre-EOF local768, consuming-input poll, removal only of bit10, ascending0..999 cancellation and one native Sleep0. Partial cancellation acknowledgments retain flags/input/cursor until completion; final bank presence clears/reasserts2000 independently of9F6EC or playing state. Unknown legacy owner rejects before mutation. Backend cancellation tests scheduled/retained flags&5==4, queries fresh StopTime then seeks exact double stop, with no effect mute, stop-minus0.001, extra Run or invented EOF; retirement joins submitted work. Forty-one state/input checks and two real muted MVB010 cancellation/EOF cases PASS in fresh full .NET twice and pinned Unity, zero active uploads/grids. Modal host/render maxima1.9406/2.4391ms .NET,2.0567ms Unity; async acknowledgment gaps separately scoped. Static control batch confirms210 uses69330 graph teardown then surface clear, distinct from69350 forced effects;211 saves current, Stop, resumes through seek plus Run43C. Controls/VM20F/replay remain unsupported. Readable LOGO/OP and OpenMaid consulted; Kamidori numeric evidence authoritative, no Accept/Cancel approximation. Shipping/checkpoints/GPU unchanged; factory off, no native timing synthesis/save/video/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeModal359Acceptance.json.

