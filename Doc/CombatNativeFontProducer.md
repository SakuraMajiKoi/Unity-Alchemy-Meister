# Native font producer integration

## Current boundary — 2026-10-07

### Accepted primitive: native glyph writes into fresh allocations317

Reached direct-text destinations71/42/140 are created without witnessed full source fills. Existing physical glyph writer incorrectly requires every destination byte defined before any glyph, although native mono/gray kernels operate directly on existing allocation bytes and leave all other pixels untouched. Permit exact native glyph operation on a current locked private allocation, retaining undefined-content metadata. Do not clear, seed pixels, mark the whole source initialized, or relax ordinary full-content read/save guards. Verify all three formats with inactive before/after allocation snapshots and independent accepted byte kernel, actual1F8/B610 lock/unlock/retirement, clipping/overlap/alpha and no active texture/grid preparation. This primitive does not close font configuration/history or full text/prefix/render/save/factory acceptance.

Implemented and verified:48 cases/42,722 assertions/10,608 pixels in two fresh .NET processes and fresh Unity; NativeFreshGlyph317Acceptance.json. Full-content knownness remains false after partial glyphs.

### Reached font history319 work scope

Compile all1,049 witnessed font callbacks from pinned300 into sealed graph, then replay through same VM/source/shared font reference owner. Begin with two explicit known-family fixture profiles (MS Gothic/MS Mincho), proportional1, empty catalog filters, scales1/aspect0 and explicit zero face tail. These are preparation fixtures, not current native startup adoption. All observed aspect values0 allow existing size calibration contract; nonzero aspect requires preceding live glyph geometry. Verify callback order, native field/reference publication, family histories, epochs and no active GDI/RNG change. Original strings remain internal/hash-only. Then bind reached direct text/source history. Native startup catalog filters/face-tail/configuration and initial718 remain separate gates.

318 configuration research: compiled CreateObject2/AutoFreeTex3 enables native reset/load release paths; EnableAntiFont1/UseProportionalFont1/BlankExtentMode1 are real overrides. No reset observed in reconstructed prefix, so source718 cannot be initialized from that audit. Native importer range/native constructor and immutable copied-reference settings are in NativeStartupNumeric318Acceptance.json.

319 agent proof PASS:two fresh processes, both explicit root profiles,1,049 callbacks/22,030 checks each; zero active GDI/RNG change. Prepared graphs retain1,050 nodes and differing exact family histories (Gothic3/Mincho5). Explicit raw sequence hashes recorded in NativeReachedFont319/repeat-0/native-reached-font319.json; this is callback replay, not independent native startup or rendered text acceptance.

### Next reached blocker320: sample actual partially written allocations

Native sprite draw samples current allocated texture without a whole-content-defined precondition. Reached created71/42/140 and66/67/68 remain partially written. Prepared RenderSpriteVertices currently rejects them at RequireDefined, preventing native text/gauge presentation. Remove only this sampling precondition, retain exact current token/geometry/source ownership and held-write rejection. Preserve PixelsDefined=false and diagnostic/save/full-read guards. Extend317 fixture with before-glyph/after-glyph complete native range rendering versus separately uploaded independent CPU expected bytes seeded from inactive allocation snapshots; unknown allocation bytes are preserved, not fabricated. Verify same GPU and no preparation during actual draws. Full native video/startup/save/factory acceptance remains separate.

320 implemented:96 complete range frame comparisons/1,179,744 checks/294,912 pixels per fresh .NET/Unity run. Glyph primitive317 counts remain unchanged. NativeFreshSampling320Acceptance.json includes319 callback evidence; C3/C4 status unchanged.

### Reached text preparation321 scope

Capture actual345 direct text commands (289 ordinary204,56 numeric205) from fresh pinned saved replay, matching300 text hashes/metadata internally. The remaining1,021 recorded text events are sprite-digit23B/2DA, not new direct text draws; never reuse their stale LastDrawCommand as a glyph command. Build exact packed CP932/glyph/extent/ellipse recipes against319 sealed font nodes using explicit profile fixtures. Deduplicate only byte-identical raw/query profiles. Output hashes/counts only, no original strings/images. Numeric characters come from recovered native formatter, with configured blank extents kept separate. Verify fresh-process determinism and then execute source/font/direct text together, preserving B610/cache/shared geometry/private contents. Full startup/initial718/clock/save/factory/video/gameplay remains gated.

321 preparation PASS two fresh processes:345 draws/690 pinned hash/metadata checks,4 exact raw/query profiles,72 glyph packets/8,240 bitmap bytes,2 blank extent characters/1 ellipse. Native formatter supplies numeric character corpus; configured extent/origin still applied by active owner. CorpusE461D71D09758827C3BA1578228ED041DB6912E81CFCB5C616BEC9012ABFC317; glyph32F0C5FE03F8267E3249D1F6424AA87DEB110DE81E83E36DDB0A3D66D4AC95A2.319 reusable preparer rerun preserves identical full reports. No active direct draw or native startup acceptance claimed.

### Physical allocation lifecycle322 review before joined text replay

Current prepared creator reuses one physical payload per slot/dimension/kind and resets only content metadata. Native1F8 constructs a new texture; reusing previously written bytes is not proof of fresh native allocation. Pinned history recreates71/70 each56 times and66/67/68 each54. Introduce explicit one-shot occurrence pools with separate cold-created physical textures per witnessed native creation, FIFO consumption, exact current geometry/token binding and exhausted-pool rejection. Never seed/clear or treat previous pixels as fresh native state. Existing reusable fixture API stays separate from this explicit allocation history; production factory remains off. Verify distinct physical payloads, untouched allocation snapshots, retired geometry rejection, no active upload/grid and no fallback on exhaustion. Then use exact294 occurrence recipes for source/font/direct-text replay. Versioned allocation cursor/save and future dynamic allocation remain separate gates.

322 accepted:all294 fresh occurrence allocations consumed once in7547 source commands, unchanged315 known-channel masks, two fresh runs2,901,281 checks. Full fresh .NET/Unity suites pass; initial final direct-text composite budget failure retained, failure-only timing journal added, strict reruns pass. NativeOccurrences322Acceptance.json records scope/identities.

### Joined source/font/direct text323 implementation plan

Use same canonical source table/physical writer/exact occurrence pools for7547 source operations,1049 font callbacks and345 direct draws. Capture missing79 layout commands as numeric ordered events from fresh pinned replay rather than reconstructing spacing only at draw boundaries. Cold-prepare72 glyph packets/4 query profiles and per-node/effect direct-text owners, native extents/ellipses/string encoding. Actual numeric origins use recovered formatter with real configured extents. Verify every draw's complete allocation against independent CPU glyph/advance/ellipse/cache model seeded only from inactive actual allocation snapshots; snapshots are comparison baselines, not native default pixels or save adoption. Preserve partial knownness, B610 lock/unlock, cache residency, shared reference, source epochs and no active GDI/upload/grid/RNG. Both initial metadata queries and native startup/font roots/clock/manager/render/save/factory/video/gameplay remain explicitly outside closure. Additional static323 ADV exports recover70/71 setup owners for later startup; no parser/runtime activation yet.

C3 remains open; C4 remains gated. Shipping179 is unchanged. The production native presentation factory is not installed. Continue implementation and automated proof until a corrected playable build requires mandatory comparison.

Preparation and command dispatch are separately proved. A complete producer must connect their ownership and state; independently passing helpers do not prove battle presentation parity.

## Accepted foundations

- Native catalog/filter/order/exact ANSI lookup and actual2DC/2DD/2DE dispatch:273–274.
- Raw58C10 bootstrap,1A5 dispatch, per-glyph51340/51910, global52080 and complete52320 layout:275–279.
- Family vectors preserve two initial blanks, exact lookup from index1, inserted blank plus new family and independent rotated history:280.
- Direct35598=0 plain/decorated successful-glyph and blank advance branches:281. Earlier generalized blank proof is rejected; corrected evidence is authoritative.
- Direct51B70/base-font GGO/raw/current31424/bitmap/SAR packets:282.
- Direct decorated binary keys, signed-byte hashing, native eviction holes,4096-slot paired ring,4097-bucket growth/history and explicit548 reset:283.
- Private GPU/B610/glyph composition and effects0–3 remain separately proved; their existing captured mode0 tests remain unchanged.

## Accepted shared direct surface owner284

1. Bind one prepared packet pool and cache to the same VM/source-table owner. Cache packet IDs must resolve to immutable prepared GGO packets throughout their lifetime.
2. Keep native35598,31424 and3147C shared across calls. A nonempty successful source clears35598 before drawing. Empty/missing sources skip it.
3. Use wrapper44F8A0's initial selected ascent; mode1 substitutes reference313F0 ascent. A calibrated ASCII font does not supply a new baseline.
4. Ordinary45E4E0 restores/deletes its preceding temporary before every next nonblank glyph, then optionally calibrates ASCII and sets3147C. Decorated460250 calibrates only on cache miss and restores base afterward; it does not set3147C. Preserve the final logical flag until its native writer changes it.
5. A decorated cache hit returns the resident packet, even when another raw-font state would prepare different pixels under the same native key. Never add aspect, width, color or bitmap format to that key. Preflight unsupported formats/zero-bitmap/error cases before mutating internal prepared state.
6. Only mode2 tall calibration writes current31424. Other packets retain current geometry; replaying an immutable packet must not overwrite a newer geometry owner with an old preparation snapshot.
7. Apply281 spacing, configured blank extents and actual effect offsets. Control extents remain gated where their native GDI measurement is not deterministic.
8. Draw through actual204/205, one B610 lock/unlock and existing private GPU writer. Verify exact source pixels, complete composed frames, cache hit/miss state, missing/empty behavior, RNG and legacy command counters.

## Join raw font transitions

- Prepare transitions outside gameplay using preceding raw primary/rotated/reference/current records. Native size075/163D0 resets both widths only for aspect0. Nonzero aspect writes requested heights, runs52080 primary prepass against preceding reference/current geometry, retains rotated width, then runs52320 and its separate calibration. Family1A5 resets both widths before52320. Primary bold must not overwrite rotated weight. Existing279 explicit raw layout does not prove complete nonzero-aspect075 sequencing.
- Colors/effects and repeated values still rebuild. Preserve native generation/owner order even when immutable glyph payloads can be reused.
-1A5 order: catalog lookup/error logging, raw assignments,52320, primary history, logical355AC face, rotated history. Unknown-family logging returns; it is not an intrinsic rejection. Unsupported prepared transitions are internal gates, not invented native acceptance policy.
- Rebuild52320/463080 does not reset decorated cache. Changed548 via413DC0 does; unchanged548 does not. Recover35584/configuration and reset callers before supporting live format changes.
- Keep canonical callback guards and epoch ownership. Old captured profiles cannot become valid merely because logical font values were restored.

## Startup, persistence and production gates

Use the effective VFS and274 numeric SYSTEM4/CHECKCONFIG/SELFONT census, their immutable Readable BIN identities, revision-local native code and OpenMaid as supporting evidence. Preserve actual configuration source, catalog ownership and raw defaults. The original saved config's MS Mincho/AspectMode0 snapshot is reference evidence, not current user preferences.

Prepare reachable glyph/text/source workloads before active gameplay. Cache misses must use already prepared packets; no active GDI, encoding, texture creation, image decode or child-grid construction. Version native font/cache/source state for deterministic workspace save/replay before enabling the production factory.

Then complete source-copy/movie producers and the authentic presentation prefix. Retain native12-phase video gates, intentional waits/audio/animation/input and same-build60FPS/state/RNG/replay/save acceptance. Mandatory user comparison follows an agent-tested corrected playable build.

## Evidence

See `Tools/Artifacts/CombatC3Animated/NativeFontHistory280Acceptance.json`, `NativeDirectTextAdvance281Acceptance.json`, `NativeDirectGlyph282Acceptance.json`, `NativeDecoratedGlyphCache283Acceptance.json` and native282/283 assembly exports. Scoped warm timings do not establish full gameplay acceptance.

## Accepted raw transition and joined text285–287

285 size preparation:128 owned x86 cases/63492 bytes/63746 checks in two .NET runs.81 inherited rotated widths expose incorrect universal half-width reset.6,138 GDI calls confined to preparation; warm reads zero allocation/GDI. Evidence:NativeFontSize285Checked. Pure helper proof, followed by actual command acceptance286.

286 accepted concrete owner: sealed prepared raw-font graph, same VM/source/shared cache/geometry, native075 prepass, primary-only bold, effect/color/repeated rebuilds,1A5 raw/rebuild/history/logical-face sequence and strict epoch tracking. Compile transitions outside gameplay. Runtime misses gate; no graph growth/GDI/encoding. Prove actual canonical opcodes against independent owned x86 sequence snapshots, cache retention and RNG, then bind prepared direct text without arbitrary stale-profile revival. Startup/default/config,548/35584 reset and versioned save remain open.

287 accepted joining actual204/205 to completed font callback generations with shared cache/geometry and strict authorized epoch ownership. Two owned x86/independent Python/two .NET/fresh Unity PASS1,088 draws/4,456,448 exact source pixels plus complete frames;4,096 warm joined frames zero allocation/GDI/upload/grid, Unity p950.1124ms/max0.3934ms. Evidence:NativeFontSessionText287Acceptance.json.

## Native settings and reset ownership288

Constructor471270 defaults are EnableAntiFont0, UseAntiFont1, AntiFontLevel0, UseProportionalFont0, BlankExtentMode0 and MS Gothic. Defaults precede game-specific settings and saved overrides. Do not infer current preferences from constructor or original saved-config copy.

Main font base14938 aliases main49EBC to font35584 and main45CF4 to font313BC. Startup415A20 checks EnableAntiFont, applies raw UseAntiFont413DC0, then stores AntiFontLevel; proportional/face reads precede58C10, catalog setup follows later. This corrects the earlier literal35584 writer census.465500 persists bool(raw!=0) before413DC0(raw). Raw2-to1 is a changed toggle despite identical persisted boolean/bitmap format.

413DC0 changed548 invokes52320, resets primary and vertical hash/ring/pointer arrays, then4596F0. The latter always invokes58F20, publishing source scales (forced1 with sourceB61C), resetting primary cache again, and invoking52320 plus secondary44EFE0. It then visits retained ADV slots1..9, restores their authored font/style/content and ends35598=0. Empty retained slots skip their per-slot drawing, not the initial scale/cache/font operations. A simple cache-only AA toggle is incomplete. Live AA changes remain gated until this shared ADV/source/font owner exists. Level-only35584 changes have no demonstrated reset; preserve resident native keys without adding format.

Read-only verifier:python Tools/Automation/Verify-NativeFontConfiguration288.py. Evidence:Tools/Artifacts/CombatC3Animated/NativeFontConfiguration288Evidence.json and referenced assembly exports. No runtime/configuration import/factory/save/video acceptance added. Next recover actual207 source-copy/movie producers and authentic prefix; use reachable startup requirements to bound production setup.
