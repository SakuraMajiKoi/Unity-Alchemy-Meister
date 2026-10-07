# Native per-record matrices — C3 recovery222

## Evidence and implementation order

C3 OPEN; C4 gated. Shipping179 unchanged. No production presentation factory.

Native draw004864E0 copies185 words before evaluating00479170. Current matrices6C/EC/16C are copied into local scale/rotation/translation matrices. Finite targetsAC/12C/1AC remain distinct. Intermediate interpolation updates local matrices; endpoints copy target into retained current and reset target identity. Updated copied record is written back only after0047DAC0 returns. Native B590/B58C is transient draw state, not a persistent scene transform.

Required implementation sequence:

1. Retain supplied raw185-word record; preserve untouched words and copied-record independence. Never manufacture retained state from legacy elapsed counters.
2. Recover immediate anchor18/1C/20, draw position24/28/2C, scale6C and translation16C setters; finite scale21E/translation220 use shared start34, delay3C/44, duration50/58, targetsAC/1AC and enable68.
3. Evaluate reached finite matrices under the same captured managerB56C with explicit projection policy. Reuse independently proved native24 weighted coefficient arithmetic. Unsupported positive color/rotation/atlas channels reject before mutation until joined with their owners. Rotation matrix state is retained raw, not recomputed with managed trigonometry.
4. Recover ambient0047A400 and mode2/kind20..29 decomposition/projection before accepting those draws. No identity or 2D approximation for unsupported branches.
5. Compose T(-adjusted anchor), scale, rotation, translation, T(anchor) using proved native SSE policy. Join configured view with signed range and draw flag bypass; special mode2/kind20..29 view decomposition remains a separate required branch.
6. Join copied source rectangle/color/position and divided-resource lifetime to the physical raster, then actual VM setters and replay/prefix recovery. Test source retirement and post-draw writeback. Production activation requires complete owners and recorded input/audio/movie policy.

## Read-only references

Fresh actual executable exports: Tools/Artifacts/CombatC3Animated/NativeRecordMatrices222/function-00485410.txt,004855E0,004856B0,004857F0,004864E0. Existing native opcode exports establish1FD004206A0,1FF004207C0,217004211D0,21E00421350,22000421490. Actual dispatch addresses override other-revision mnemonic addresses.

Readable ENG_Patched/BTL.TXT numeric sites:217@3EDC/1FD@3F00 (Crossed Swords90000);1FF@4644/4684 and220@46C4/4714/4764 (entrance sequencing). Effective BTL hash8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404; FIELD hash0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4. OpenMaid docs/opcode-reference.md and engine-re.md anchor contract used as primer; SYS4422 addresses are not Kamidori dispatch proof.

Numeric saved-prefix observation222 records11,214 relevant commands,293 current live records, no live finite channels at saved input142,371; RNG2888055511 unchanged. BTL static census has5 scale21E and32 translation220 sites, plus2 immediate rotation1FE sites. Legacy settled channels do not prove native completion or raw matrix equivalence. Operand types0/3/9/12 were reached; unresolved pointer/numeric provenance must remain explicit.

## Acceptance gates

Raw setters and retained/intermediate/endpoint distinctions; unsigned wrap/strict delay/shared zero sentinel; force/detach/ambient pending; required captured owner; fail before unsupported mutation; copied-record independence; zero allocations under active representative matrix work. Shared .NET and actual Unity bodies must agree. Existing native arithmetic and GPU/save/state/RNG/input/audio gates remain. No synthetic test upgrades native-video or gameplay60FPS acceptance. Corrected player still needs all12 native-video phases, including intermediate animation frames, before mandatory user comparison.

## Scoped222 verification

Two .NET processes/current Unity PASS236 shared copied-record and composition checks, zero active allocations.222Regression all prior families/two217-assertion exchanges byte-identical; originals/checkpoints/shipping179 unchanged. Required window inputs synthetic; no ambient/projection/generated rotation/physical draw/live VM/native-video/gameplay60FPS acceptance. See NativeRecordMatrices222Acceptance.json.


### Historical C3 native generated rotation223 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native rotation dispatch492E3D retains scalar492E66 FSINCOS under explicit SSE policy; normalization4915AA uses SSE49304 RSQRTSS/refinement. Angle conversion uses stored-single pi0057FDD0, staged24 multiply and divide180. New owned pure hardware helper preserves caller x87 control word; no managed sine/cosine approximation. Prepared rotation uses independent24 stored arithmetic and caller-owned scratch. Explicit finite/normal and bounded angle domain; original process/registry dispatch not observed. Other dispatch profiles remain gates.

Owned x86/independent rational oracle PASS6,283 angles/100,528 matrix coefficients, two identical outputs. Hardware sine/cosine/normalization witnesses are native CPU instruction evidence, not a CPU-independent mathematical transcendental oracle. Two .NET processes/current Unity PASS138,233 checks, zero active allocations/control word unchanged; generated immediate/timed rotation setters retain separate axis/degrees/current/target fields and reject arithmetic before raw mutation. Combined copied-record suite now255 checks. Timed rotation evaluation, ambient, finite color/atlas, projection/source/physical draw/VM/prefix/writeback remain unjoined. Source scope is internal, not rendered/native-video acceptance.

223Unity current compilation/existing matrix/window24+53/initialization/prefix198/first-pass195/fresh native save203 checks PASS;223Regression all prior families/both217-assertion exchanges PASS byte-identically. New sys4_rotation_math.dll ABI1 SHA9A0D5AC5A61F248DD32D9085F63CA6C6B6FE1B99C0D1455F386B864729B94032; existing raster/integer/movie backend and protected original/checkpoint/shipping hashes unchanged. No new GPU/player/native-video/gameplay60FPS acceptance.

Next: join native finite color/atlas local output (including239 Crossed Swords) and ambient/required window/projection branches, then copied-record source/target lifetime/post-draw writeback and live VM/prefix/replay owners. Full movie picture/copy/input/audio policy and corrected12-phase native-video/60FPS/state/RNG/replay/save/input/audio gates still required. Postcombat urgent queue unchanged.

Agent test: PASS scoped223 native/rational/hardware/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRotationMath223Acceptance.json.


## Planned224 finite local color/atlas output

Native79170 receives separate local color and source RECT copied from raw60/8..14 by4864E0. Intermediate color/atlas changes affect these locals only. Endpoints update retained current color (target resets white) or source rectangle; atlas flags1 retains final frame, flags0 collapses rectangle. Strict delayed-start hiding uses flag2. Shared start34/finite flag2/pending/detach belong to all finite channels, not just matrix channels. Unsigned32 products wrap before integer division; no floating interpolation or64-bit widening.

Implement local prepared color/rectangle alongside copied record matrices, preserve native shared clock and completion order (color, scale, rotation, translation, atlas). Positive finite rotation remains unsupported until its axis/angle interpolation is proved; no21F sites in effective BTL or saved-prefix trace. Invalid positive atlas count/columns reject before raw mutation; exceptional native error policy remains separate. Prove local-versus-retained ownership, exact endpoint writeback, overflow, coupled wait, force/detach, zero sentinel and no active allocations against owned x86 plus independent integer oracle, then .NET/current Unity and existing replay/state/RNG guards. Physical drawing and production remain separate.

Actual references: native-field-238-239 opcode239/callee485B20, native-202-203 callees4856F0/485740 and79170. Readable BTL239@3F24 confirms90000, delay0/duration1000,28frames/7columns/flags0. Effective parser remains authority; do not adopt historical opcode mnemonic addresses. Native word4 is source binding ID from1FB, distinct from texture asset kind; window special range20..29 tests this binding ID.


### Historical C3 finite local color/atlas224 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Copied native record now retains local prepared color/source rectangle separately from raw current/target fields.79170 finite color and239 atlas preserve native unsigned32 multiply-wrap/division, strict delayed visibility, shared zero start, coupled pending, force/detach, endpoint raw writeback and target-white reset. Inactive setters write nothing; invalid positive atlas metadata and unjoined perspective/finite rotation reject before raw mutation. Prepared getters reject incomplete preparation. Native word4 is source binding ID from1FB, distinct from asset kind.

Owned x86/independent integer oracle PASS2,048 cases/393,216 words, two identical outputs. Two .NET processes/current Unity PASS393,222 checks, zero active color/atlas/matrix allocations. Authored Crossed Swords239 delay0/duration1000/28frames/7columns/flags0 tested with synthetic128 rectangle: strict initial hiding, intermediate frame14 and final collapse/raw writeback/wait completion. No source pixels decoded or rendered acceptance inferred. Copied-record composition suite254 checks; native rotation138,233 checks/current geometry24+53/prefix198/first-pass195/fresh native save203 PASS.224Regression prior families/both217-assertion exchanges byte-identical; protected originals/checkpoints/shipping/backends unchanged.

Next: recover ambient record outputs and required window/projection branches, then source/target lifetime, native geometry/physical draw/post-draw writeback and live VM/prefix/replay owners. Finite rotation evaluation remains a generic gate; effective BTL and saved trace contain no21F. Complete movie picture/copy/input/audio policy before corrected12-phase native-video/60FPS/state/RNG/replay/save/input/audio gates. Postcombat urgent graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped224 native/integer/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordColorAtlas224Acceptance.json.


## Ambient225-226 review and implementation plan —2026-10-06

Native0047A400 runs after79170 on the copied185-word record. Recover its separate five start words20C..21C, positive periods220..230, local finite-derived color/rectangle, identity-to-target scale250/translation290, generated axis244 rotation, unsigned32 arithmetic and previous/current captured clocks. Ambient never raises finite PendingB57C. Odd periods deliberately overshoot: period5 phase2 folds to3, doubled weight6/remaining-1; period1 also overshoots. Signed matrix weights and unsigned byte arithmetic must retain that behavior. Atlas indexing uses two integer DIVs followed by signed IDIV, not decompiler float conversions; local offsets use raw source rectangle strides and dirty only when current/previous frame differs.

Ambient pivot differs from finite79170: outer composite bypasses every physical read; otherwise offset acquisition precedes selected-target read. Selected38 only adds offsets in mode1; selected38 mode2 bypasses. Required typed ambient owner must keep native producer order. Owned x86/independent rational/.NET pivot evidence225 prepared before channel integration. Ambient T(-p), channel multiplication and T(p) must execute even for atlas-only records. Native mode2/source binding IDs20..29 translation decomposes matrix and scales translation: reject through required perspective owner until recovered, never substitute ordinary affine translation. Source word4 is binding ID, not asset kind.

Native setters230..235 are unguarded by active1, set ambient4 without activating ordinary record, reset only their own start/period/target;230 clears4/atlas start21C/all five periods but retains other four starts and does not dirty an already-existing record. These pure copied-record contracts do not create registry records, reconstruct raw prefix, bind VM, draw pixels or publish production factory. Prove raw/local outputs with independent integer/rational oracles and owned x86 workers, repeat .NET and actual Unity, allocation checks and existing finite/view/save/state gates before adoption. Native exports: NativeAmbient225Setters; A400 bounded assembly tail NativeAmbient225Tail. Readable_BIN/OpenMaid remain immutable references, labels not dispatch evidence.

### Historical C3 copied ambient record outputs225-226 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Copied-record ambient evaluation now follows finite preparation with separate five captured start clocks, unsigned32 color/atlas arithmetic, identity-to-target scale/translation, native generated rotation, odd-period overshoot and signed matrix-weight wrap. Ambient never raises finite PendingB57C; atlas dirties only when current/previous integer source frames differ. Opcode230 clears ambient4, atlas start21C and five periods220..230 while retaining four other starts and targets; existing-record reset does not dirty. Native assembly corrects decompiler float aliases. Required ambient pivot owner preserves outer bypass and offset-before-selected acquisition; selected38 applies offsets only in mode1. Complete finite/ambient pivot composition uses proved SSE arithmetic without skipping atlas-only pivot multiplications. Missing/foreign owners, invalid atlas metadata and unjoined perspective decomposition reject; no guessed OS geometry.

225 owned x86/independent rational oracle PASS10,000 pivots/30,000 coefficients; two .NET/current Unity PASS30,015 checks.226 owned x86/independent integer/rational24 oracle PASS2,048 mixed finite/ambient cases/503,808 words, two identical outputs; rotation primitives remain native CPU witnesses. Final two .NET/current Unity PASS469,393 checks, zero allocations with all five ambient channels and complete matrix composition active. Existing finite local393,222/rotation138,233/copied-record254/view/window24+53/prefix198/first-pass195/fresh save203 suites PASS.226Regression all prior families/both217-assertion exchanges byte-identical; this regression preceded reset correction, which final .NET/current Unity directly verify. Initial226Unity retained; native230 reset review corrected its overbroad start clearing before acceptance. Protected originals/checkpoints/shipping/backends unchanged. No new physical transformed-draw/native-video/gameplay60FPS acceptance.

Expanded effective BTL/FIELD numeric census includes202/203/233..235/239. BTL has32 timed colors/40 immediate colors/two finite atlases and no230..235; saved prefix still reaches12 resets/613 ambient atlases/five ambient colors. Legacy native flags do not expose that ambient owner; do not infer absence or reconstruct clocks from legacy elapsed values. Source binding word4 differs from asset kind.

Next: bind native copied-record/source/target lifetime, full geometry/physical draw/post-draw writeback and actual VM/prefix/replay owners; preserve required projection branch and movie picture/copy/input/audio gates. Corrected12-phase native-video and60FPS/state/RNG/replay/save/input/audio acceptance still required. Postcombat urgent graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s queue unchanged.

Agent test: PASS scoped225-226 native/integer/rational/.NET/current Unity/regression.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordAmbient226Acceptance.json.


## Prepared source lifetime227 plan —2026-10-06

Native47DAC0 reads live source binding A5A8[sourceId] before sprite-device validation, captures source pointer/bounds41C..428 locally, and clips local source rectangle/draw position before composition. It does not copy a source pointer inside4864E0's185 words. Therefore copied raw record and current source binding are distinct owners: resolve source on reached draw, keep captured resource valid across synchronous draw, and reject replaced prepared resource. Do not freeze arbitrary prior live sources from record-copy time or infer native bounds from uploaded image dimensions. Native clip/window/4x4 geometry, source wrapper/tile draw and live VM registry remain subsequent gates.

Add explicit prepared-upload resource tokens to existing owned raster, matching target/effect lifetime guards. Successful preparation replaces token; failed preparation leaves earlier native source/token valid (owned native helper publishes only after all uploads succeed). Token retains supplied upload dimensions/edge as upload facts, not native source41C bounds. RequireSource must reject absent/foreign/replaced token before draw and allocate nothing in active validation. Keep old scoped fixture API; production draw owner still unjoined. Verify real GPU replacement/failed-preparation/token retention and existing1,932,288 pixels/two fresh .NET/current Unity plus current shared ambient/save proof. No raster DLL/ABI/native backend changes.

### Historical C3 prepared GPU source lifetime227 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared raster now retains source-upload tokens separately from target/effect tokens. Successful upload replaces identity; failed upload preserves old native source/token; missing/foreign/replaced resources reject through explicit reached RequireSource. Token dimensions/edge are upload facts, not native source clip bounds. Native47DAC0 looks up live A5A8 binding at draw entry; copied185-word record does not carry source pointer. Actual live binding/source bounds and physical draw remain unjoined.

227Physical two fresh .NET processes/current227Unity PASS1,932,288 GPU pixels/process,768 actual-VM pixels; Unity renderer3 compositions/768 pixels. Real resource replacement/failure suite PASS7 checks/zero active allocations; complete coordinator zero allocations. Current Unity225-226 ambient469,393/pivot30,015 and all finite/rotation/window24+53/view/prefix198/fresh native save203 suites PASS. Prior226 numeric exchanges byte-identical; protected originals/checkpoints/shipping/native backend unchanged. Scoped synthetic composition proof, no native-video/transformed-record/gameplay60FPS acceptance.

Next: recover native source clipping/4x4 geometry/window branches and draw/post-draw writeback, then actual VM/prefix/source registry/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped227 repeated GPU/current Unity/resource lifecycle/shared save proofs.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedSourceLifetime227Acceptance.json.


## Native sprite clipping228 plan —2026-10-06

47DAC0 captures native source bounds41C..428 and local source rectangle/draw position before matrix composition. Source lookup/sprite availability precede these operations. Left/top clamps shift position by signed-wrapped integer differences loaded/stored as single, then explicit24 additions; unused axes receive authored +0 (signed zero can change). Right/bottom clamps precede optional B630 expansion by doubled477310 offsets, with signed32 wrap; empty result is successful no-draw. No float-to-integer conversion appears in bounded assembly despite decompiler aliases. Recover numeric local clipping only; require supplied native source bounds and already-reached expansion offsets. Never use prepared upload dimensions as native bounds. Raw copied record remains untouched. Prove owned x8624/independent integer-rational oracle, repeated .NET/current Unity, zero active allocations; full matrix/source wrapper/window/device/pixels remain separate gates.

### Historical C3 native sprite source clipping228 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

47DAC0 local source clipping now preserves signed-wrapped differences, stored24 integer-to-float deltas, authored +0 on unused position axes, right/bottom clamps then optional doubled-offset expansion with signed32 wrap and final empty-success decision. Supplied native source41C..428 bounds required; upload dimensions never substituted. Pure local result cannot alter raw185 copied record. Bounded native assembly rejects decompiler float-to-int aliases. Full source/window producer and sprite matrix/quad/raster remain unjoined.

Owned x86/independent integer-rational oracle PASS8,320 cases/66,560 words, two identical outputs; two .NET/current Unity PASS66,565 checks/zero active allocations. Current Unity finite/ambient/window24+53/view/static-prefix/fresh native save suites PASS.227 GPU/resource-lifetime proof remains historical scoped1,932,288 pixels/process plus768 VM/renderer pixels; no backend change. Protected originals/checkpoints/shipping unchanged. No native-video/transformed-record/gameplay60FPS acceptance.

Next: recover exact sprite vertex/4x4 transformation and required source/window branches, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio gates. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped228 numeric oracle/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteClip228Acceptance.json.


## Native sprite coordinate array229 plan —2026-10-06

Native Sprite Flush4A7F80 calls4919A3 through5B5BB0, dispatch slot40. Explicit SSE table4DA337 selects4F8E03 (bulk four-vertex path only count>10); alternative4DA1C4 selects4F808B (count>12). Both use scalar4F74BD for remainder/all-small arrays. Scalar sums (x*m0+y*m1)+(z*m2+m3); bulk sums ((x*m0+y*m1)+z*m2)+m3. Both use native RCPPS estimate and stored SSE32 refinement2*r-(r*w)*r, then multiply XYZ by refined W reciprocal. Never replace with exact division or affine shortcut even when W==1. Preserve actual sprite batch/flush ownership and threshold/profile selection; neither profile proves original process dispatch.

Recover pure in-place stride24 XYZ/color/UV arrays; preserve other three words and untouched tail. Required explicit10/12 threshold, supplied16 raw matrix, bounded finite/normal arithmetic and nonzero W. New owned pure hardware reciprocal helper (separate from accepted rotation/raster ABI) supplies CPU estimate witness; managed staged operations use no FMA/managed approximation. Independent rational32 oracle verifies sums/refinement/output with hardware estimate witnesses; owned x86 repeats/current .NET/current Unity and zero active allocations. CPU instruction primitive witnesses are not CPU-independent mathematical oracle. Native sprite batch/source/device/projection/pixels and production owner remain separate gates.

### Historical C3 native sprite coordinate array229 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native sprite coordinate array now preserves in-place stride24 XYZ/color/UV, opaque fields and untouched tail. Explicit threshold10/12 selects native four-vertex sums versus scalar remainder. Scalar uses paired x/y and z/translation; bulk sequentially adds z then translation. Hardware RCPPS estimate followed by stored32 refinement2*r-(r*w)*r and XYZ multiply retained; no exact division/affine substitute. Zero-W/nonfinite/subnormal arithmetic and unproved thresholds reject. New owned pure sys4_sprite_math.dll ABI1 SHA FB2C6D7C10E7717B38046882F8356BD494C351FDB238B59345894C7A19CBACC3; existing rotation/raster/integer/movie backends unchanged. Prepare resolves ABI/estimate binding before active work. Actual native process dispatch/batch/flush owner remains unjoined.

Owned x86/independent rational32 oracle PASS4,096 cases/655,360 words, two identical outputs;3,569 threshold-profile differences exposed. Hardware reciprocal estimates are CPU witnesses, not CPU-independent mathematical oracle. Two .NET/current Unity PASS655,366 checks/zero active allocations. Current Unity clipping66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping unchanged.227 physical GPU evidence remains scoped historical; no native-video/transformed-record/gameplay60FPS acceptance.

Next: native sprite quad/UV and viewport projection, actual source/window/batch owners, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped229 owned CPU/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteTransform229Acceptance.json.


## Sprite quad and Begin16 projection230 plan —2026-10-06

Native4A7A7D no-center/flags16 path copies draw position, stores signed rectangle width/height as single, authors TL/BL/TR/BR24-byte vertices, and computes each UV through exact FILD rectangle coordinate multiplied by cached1/GetLevelDesc width/height. Coordinates limited to exact24 integer domain for this proof; do not substitute direct coordinate division. Native4A7314 Begin16 reads current D3D viewport; actual projection constants00574694=1/00585D28=-2 confirmed directly from original hash977923A7. Projection uses staged24 reciprocal dimensions, (x*invW*-2-invW)-1 and (y+y+1)*invH+1, preserves native authored signs/zeros and requires explicit viewport. No OS/client/default dimensions. Pure quad/UV and projection proof only; real source child bounds/position adjustment, batch/flush/device/physical pixels remain unjoined. Owned x8624/independent rational24 .NET/current Unity and zero active allocations required; native Sprite source/device ownership must supply GetLevelDesc and viewport before production adoption.

### Historical C3 native sprite quad/UV and projection230 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native no-center Draw now preserves TL/BL/TR/BR stride24 XYZ/color/UV, signed width/height and cached texture reciprocals before exact integer UV products. Begin16 projection retains supplied viewport offsets and authored half-pixel terms with staged24 arithmetic. Required texture/viewport facts are explicit; upload/window dimensions never substituted. Unsupported integer/nonfinite/subnormal domains reject before publication. Actual source, viewport, batch/flush and physical draw owners remain unjoined.

Owned x86/independent rational24 PASS4,096 cases/172,032 words, two identical outputs;234 direct UV division differences exposed. Two .NET/current Unity PASS172,039 checks/zero active allocations. Current Unity coordinate655,366/clipping66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No native-video/transformed-record/gameplay60FPS acceptance.

Next: actual source/window/viewport and SetTransform/Begin/Flush/End ownership, physical draw/post-draw registry writeback and live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped230 native/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteGeometry230Acceptance.json.


## Native sprite batch231 review before implementation —2026-10-06

Native vtable00586B08 confirms SetTransform+14=4A6FB1, Begin+20=4A7314, Draw+24=4A7A7D, Flush+28=4A7F80, End+2C=4A6965.4A8344 is constructor, not End. SetTransform while active finishes pending vertices from transformed cursorCC to queued countC4 under previous70 matrix, except exact numeric identity64 or billboard flag8. It then advances cursor even for identity, copies16 words, computes numeric identity (signed zero equal zero), clears68. Flush repeats remaining transforms and advances cursor before flags20/C0 sorting and physical submission. Begin16 disables sort/billboard, resets counts/cache, retains transform matrix. Draw caches texture/GetLevelDesc on identity change and appends24 words in input order. Flush groups consecutive identical texture handles, splitting native vertex ring at0x4000 vertices; success resets queued/transformed/texture/inverse caches. End flushes only nonempty queue, restores device states, clears active and returns flush status.47DAC0 calls End only when source-wrapper draw succeeded, then returns1 without checking End status.

Implement only prepared CPU queue/cursor/identity/contiguous-texture submission for explicit Begin16. Required retained initial matrix, explicit threshold10/12 and prepared fixed capacity; no dynamic growth or unproved flags. Actual native allocation/device-state producer, ring-buffer lock offsets, source live lifetime, sort/billboard and draw-error ownership remain separate gates. Reuse229 independent x86/rational32 fixtures to test previous-matrix ownership, incremental cursor transforms, untouched opaque vertex fields, identity skip and flush grouping. Guard capacity/source/pending and require complete sink submission before resetting queue. Do not claim physical draw or factory adoption.

### Historical C3 native CPU sprite batch ownership231 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared Begin16 CPU queue now transforms pending vertices under previous matrix before SetTransform replacement, advances retained cursor, skips exact numeric identity (signed zero accepted), and preserves contiguous texture order at Flush/End. Incremental transforms retain original explicit10/12 scalar/bulk threshold and operate from reached cursor without touching earlier vertices. Required initial matrix, fixed prepared capacity, opaque texture identity and synchronous borrowed-buffer sink. Failed preparation/submission requires retirement. Actual source lifetime, device states, native ring-buffer offsets and failure/HRESULT behavior remain unjoined.

Two .NET/current Unity PASS1,860 independent229 native/rational fixture cases/202,004 batch checks; coordinate suite655,366 checks also PASS after range overload. Zero active allocations including nonidentity transforms. Current Unity quad172,039/clip66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. Initial231 shared run exposed wrong fixture filename; corrected before acceptance. No physical batch/native-video/gameplay60FPS acceptance.

Next: native divided-source child traversal/clipping/position, actual source/window/viewport/device and physical draw/post-draw registry writeback; live VM/prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped231 CPU ownership/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteBatch231Acceptance.json.


## Native divided source232 review before implementation —2026-10-06

Correct177 wording: native child NormalTexture Draw46B240 forwards RECT/center/position/color directly to Sprite.Draw; it does not independently clamp child RECT. Sampler clamp handles UVs outside actual texture.431EB0 computes rows/columns from retained source410 width and live division5B552C, uses source RECT signed quotient/remainder to visit row-major children, sets copied position Z to +0 regardless input Z, advances X after each child using FILD(right-left)+stored X and resets X from original position for next row; advances Y using FILD(bottom-top)+stored Y. Accumulated position rounding must not become one direct final offset. Child dimensions from GetLevelDesc remain supplied separately from requested edge sizes. Sprite caches reciprocal per texture change; prepared immutable geometry may cache exact same values outside gameplay. Require positive/nonnegative bounded in-grid RECT and fully prepared actual children; unproved negative/OOB/native error paths reject. Empty rectangles already culled by47DAC0; helper may return zero fragments.

Implement prepared divided-source traversal with required child facts and synchronous sink, test owned native-shaped x8724 traversal/quad outputs against independent integer/rational24 oracle plus .NET/current Unity/zero allocations. No live division/registry/texture source or physical drawing/factory adoption claimed. Existing static177 Split remains historical in-bounds geometry only; do not reuse its allocation-heavy list or inferred child clamping for active native draw.

### Historical C3 native divided-source traversal232 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared431EB0 traversal now preserves row-major source children, original X reset per row, stored24 accumulated X/Y advances, copied Z=+0 and required actual texture dimensions before cached UV products. Correct earlier177 child-clamping assumption:46B240 forwards RECT directly to Sprite.Draw; sampler clamps out-of-range UVs. Supplied positive in-grid source/division/child facts required. Child identity list retained independently; zero active allocations. Actual live source/division/capability/texture producer and physical drawing remain unjoined.

Owned x86/independent rational24 PASS2,048 cases/1,050,624 words/two identical outputs;36 accumulated-position differences and1,213 rectangles outside actual child dimensions exposed. Two .NET/current Unity PASS1,052,678 checks/zero active allocations. Current batch202,004/coordinate655,366/quad172,039/clip66,565/ambient469,393/pivot30,015/finite/rotation/window24+53/view/static-prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No physical/native-video/gameplay60FPS acceptance.

Next: native XYZ/UV physical draw and actual source/window/viewport/device owners, post-draw copied-record registry writeback, live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped232 native/rational/.NET/current Unity/shared save proof.  Evidence: Tools/Artifacts/CombatC3Animated/NativeDividedSource232Acceptance.json.


## Native XYZ/UV physical draw233 plan before implementation —2026-10-06

Existing target raster ABI2 Draw packet is 2D affine/XYZRHW. It cannot carry229 CPU-transformed full XYZ,230 UV/viewport projection and231 batch ownership. Add optional sprite-vertices extension ABI1 to existing owned backend without altering ABI2 old exports. Required prepared source token/actual child tile, target token and explicit16-word projection;24-byte XYZ/color/UV packet, native triangle order0/1/2,2/1/3. Preallocate index buffer/state preservation outside gameplay; use fixed-function XYZ/identity world+view/supplied projection/linear-clamp sampler/native source-alpha selectors0/1. Scope does not adopt physical source/window/device producer or native buffer-lock HRESULT behavior. Validate all supplied handles/selectors/normal finite fields before draw; guard source replacement before physical submission. Query actual owned child GetLevelDesc facts for preparation, no inferred dimensions.

Required physical comparison: independent native-shaped D3D vertex/index-buffer oracle (not shared new API), matching supplied CPU packets/geometry/projection with positive and perspective Z/W traces, divided partial children, UV beyond edges, source alpha/blend0/1, repeated batches. Verify preserved old ABI2 pixels/queue/fade/source lifetime and current Unity arithmetic/save; zero managed active allocations and prepared submission cost. Synthetic physical tests cannot close gameplay60FPS/native-video acceptance. Originals/checkpoints/shipping immutable.

### Historical C3 full XYZ/UV physical sprite path233 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Owned target raster ABI2 now provides optional sprite-vertices extension ABI1: required source/target tokens, actual child dimensions, stride24 XYZ/color/UV and explicit projection16. Native triangle order0/1/2,2/1/3 retained; fixed-function identity world/view, linear/clamp and source-alpha selector0/1. Index/state resources prepared before active use; source replacement rejects before output mutation; inherited depth state retained and cached state restored after draw. Native source/window/viewport/device producers, buffer locks and HRESULT policy remain gates.

Separate native-shaped D3D vertex/index-buffer oracle versus repeated .NET/current Unity PASS128 synthetic batches/393,216 pixels/process, zero active managed allocations; partial children, outside UV, alpha0/1, Z clipping and packet offsets covered. Same-context old ABI2 pixels exact after XYZ state restoration. Current Unity submission p95 0.0124ms/max0.0276ms; synthetic cost only, not gameplay60FPS acceptance. Rebuilt backend SHA B481548B70EEEBA663D0302AC4A0F10BC55B89C31525D726CF71326DB5BC1323. Prior GPU queue/fade1932288 pixels/process,768 VM pixels and Unity3x256 composition; current arithmetic/divided/batch/window/prefix/fresh native save203 PASS. Original/checkpoint/shipping hashes unchanged. Initial fixture path/child-count mistakes corrected; no native-video acceptance.

Next: connect prepared divided-source/CPU batch/physical sink with explicit owner identity, then native source/window/viewport/device and post-draw copied-record registry writeback; live VM/prefix/movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped233 independent physical oracle/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSpriteVertices233Acceptance.json.


## Prepared sprite connection234 plan before implementation —2026-10-06

Connect232 prepared divided source to230 quad writer,231 CPU batch and233 physical sink under one explicit owner. Constructor requires live owned raster, source/target generation tokens, immutable supplied projection16, capacity/threshold/initial matrix. Child binding retains actual queried GetLevelDesc dimensions and owning host identity; forged/foreign child or replaced source/target rejects. Begin/Submit require existing successful owned outer scene; do not create a new host clock or adopt a native device/window source. Borrowed sink buffers consumed synchronously. Zero active allocations; precompute all immutable binding/geometry/projection resources.

Prove complete chain using synthetic multi-child frames with native row-major advances/Z=0, nonidentity and homogeneous CPU transforms under explicit10/12 thresholds, source alpha selectors0/1, partial child dimensions and physical pixels against separate native-shaped D3D vertex/index-buffer oracle. Rational32 reference consumes explicit owned CPU RCPPS witnesses. Required future source/registry/window/division/target producers remain gates; never imply actual native factory or video acceptance from synthetic frame success. Preserve233/queue/fade/current shared save evidence.

### Historical C3 connected prepared source/CPU/GPU234 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

One prepared owner now connects divided-source232, quad230, CPU batch231 and physical XYZ/UV233. Child bindings retain actual queried texture dimensions and owning host identity; foreign/forged children, changed upload division and replaced source/target reject. Explicit supplied projection/matrix/capacity/dispatch and successful captured outer scene required; synchronous borrowed buffer consumed before return. All immutable geometry/bindings prepared before gameplay. Original source/window/device/registry owners and factory remain unjoined.

Independent integer/rational24 traversal plus rational32 CPU arithmetic using pinned RCPPS hardware witnesses, separate native-shaped D3D buffers, two .NET/current Unity PASS64 complete multi-child/nonidentity/homogeneous frames/196,608 pixels/process;136 ownership checks, zero active allocations. Current Unity complete submission p950.0942ms/max8.3849ms, synthetic only. Existing full XYZ393,216/queue-fade1,932,288/VM768/Unity composition768 pixels and current arithmetic/window/prefix/fresh native save203 suites PASS. Backend ABI2/extension1 SHA B481548B70EEEBA663D0302AC4A0F10BC55B89C31525D726CF71326DB5BC1323 unchanged since233. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: native raw record registry initialization/creation/reset/copy and post-draw writeback, then live source/window/viewport/device/VM prefix/movie picture-copy/input/audio owners before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped234 connected synthetic CPU/GPU/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedSpriteConnection234Acceptance.json.


## Native record registry235 review before implementation —2026-10-06

484B40 explicitly checks signed-key map408 then initializes missing raw185 through478A40 and inserts it; initializer dirties B574.484C70 is unchecked map indexing and can insert uninitialized stack words if missing; do not imitate undefined missing-record data. Normal setter855E0 calls ensure first, activates bit1 and writes binding/RECT/position then Dirty.4864E0 requires active bit1, copies all185 before evaluation, resets B590/composes finite/ambient/view, calls47DAC0, clears B58C, re-resolves same key and writes all185 AFTER draw returns. Draw boolean is ignored, so a reported draw failure still commits evaluated copy. Managed exceptions/unsupported domain/reentrant mutation are not native HRESULT evidence and require retirement/fail-closed behavior.

Implement shared pure478A40 initializer, native registry ensure/retained setup and one reusable copied-record owner with required same-manager/same-record draw host. Existing slots/setters/prepared draw must allocate zero; dynamic creation remains explicit setup/preparation cost. Missing direct draw rejects; never infer185 from legacy SceneVectors. Ensure existing slot keeps every raw word and does not dirty; missing slot uses exact white/eight-matrix defaults. Draw keeps registry untouched until reached callback returns, commits even callback false, skips inactive records, rejects owner mismatch/reentry/unsupported exception without publishing completion. Source/window/view/physical draw producer and actual VM setter binding remain subsequent gates. Required proof: raw initializer185 words against native-shaped owned fixture and independent integer oracle, copied-slot/dirty/clock isolation/post-draw ordering/false-return/lifetime/zero-allocation tests, current Unity arithmetic/prefix/fresh save. No rendered or production claim from this stage.

### Historical C3 native record initializer/copied registry235 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Shared478A40 initializer overwrites all185 words with native white/eight-matrix defaults; configured view now uses same initializer without changing reset dirtiness. Registry ensure preserves existing slot identity/raw words, creates initialized missing signed-key slots and dirties once. One reusable copied owner retains registry until draw returns, then commits all185 even when physical draw reports false. Inactive slots skip; foreign host/missing direct lookup/reentry/unsupported exception/raw mutation reject. Native unchecked missing map insertion is undefined and never recreated. Reset/invalidate/copy/VM/source/window/physical host remain unjoined.

Owned native-shaped initializer/independent integer oracle PASS1,024 cases/190,464 words/two outputs; two .NET/current Unity PASS189,640 checks/zero existing-slot draw allocations. Initial sorted-map lookup allocated24 bytes/call; retained diagnostic and replaced hot lookup with dictionary plus signed key list prepared only at creation. Current Unity connected/full XYZ/queue/fade pixels, arithmetic/window/prefix/fresh native save203 suites PASS. Protected originals/checkpoints/shipping/backends unchanged. No native-video/gameplay60FPS acceptance.

Next: native record reset/invalidation/copy/query lifecycle and authentic VM setter ownership, then live source/window/viewport/device and movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat graphics/window/fullscreen/resolution/movement/gauges/ready save<=2s unchanged.

Agent test: PASS scoped235 integer/raw/copied ownership/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordRegistry235Acceptance.json.


## Planned236 raw registry lifecycle — before implementation

Native Kamidori workers84330/84370/843C0/4851E0/485000/486120 govern reset, erase, clone, swap and active source query. Reset clears records, Dirty/Force/Origin/Delay and clears all Flags only when bit10000 set; pending and both clocks survive. Erase missing is clean. Handler1F7 count<=1 erases one; otherwise signed end=unchecked(first+count), only first<end visits. Optimize existing-key removal without changing native state. Copy missing source returns false without creating destination; copy existing preserves all185 words and dirties, including self-copy. Swap exchanges complete payloads in existing slots; sole record is copied to missing slot then erased; both missing/equal still dirty. Query returns signed word4 only for active bit1. Never reconstruct from legacy fields.

Draw-time structural mutation rejects; same-manager owner retained. Tests: independent randomized raw185 model, retained pending/clocks/transition aliases and reset mask, signed overflow, existing slot identity, arbitrary payloads, inactive query, copy missing/self, one-present move, signed ordering and zero hot allocations. Run focused two .NET processes, then current Unity combined GPU/arithmetic/save suites before acceptance. Actual VM operand evaluation order/root-prefix binding remains separate. C3 OPEN/C4 gated; no factory/native-video/gameplay60FPS claim.

### Scoped236 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native raw registry supports reset/erase/copy/swap/active source query. Reset preserves pending/both clocks, clears Dirty/Force/Origin/Delay and conditionally all flags on10000. Erase dirties only present slots; signed range overflow preserved through sparse traversal. Clone copies all185; missing source creates nothing. Swap preserves existing slot identities; sole record moves by payload copy; all branches dirty. Actual VM/setter/source/window/physical owners remain unjoined.

Two .NET/current Unity PASS214,902 checks including3,000 independent lifecycle model steps, raw payloads, reset/transition aliases, signed overflow and zero hot allocations. Current Unity connected/full XYZ/queue/fade/arithmetic/window/prefix/fresh save203 regressions PASS. Numeric authentic saved-prefix observer retains142,371 inputs/RNG2888055511. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: authentic VM operand order and complete raw setter/prefix ownership, then live source/window/viewport/device and movie picture-copy/input/audio policy before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped236 raw lifecycle/.NET/current Unity/GPU regressions/shared save.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordLifecycle236Acceptance.json.

## Planned237 VM lifecycle operand and signed range corrections

Actual1F7/21D/214 handlers publish progress5 before evaluating operand2 then operand1;215 publishes progress5 before lookup/write. Existing VM did forward evaluation and late/absent progress. Fix these proven routes before raw-owner integration. Preserve missing-copy behavior and all successful authored operands. Both legacy renderer/scene retirement must reject wrapped count>1 signed end<=first, matching843C0; count<=1 still erases one, including intMax. This only fixes native signed range membership, never copies legacy fields into raw records. Test actual VM first-error order/progress/no partial mutation, count0/negative/overflow and normal ranges, repeated saved-prefix input/RNG and existing exchange/save/GPU regressions. No production factory or visual acceptance from this step.

### Scoped237 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM1F7/21D/214 now publishes progress5 before operand2 then operand1;215 progress precedes source lookup/write. Both renderer/scene retirement retain native signed-end comparison: wrapped positive range empty, count<=1 single erase. Successful ordinary commands preserve state. Native raw registry236 retains complete lifecycle ownership; live raw setter/source/window/physical graph remains unjoined.

Two .NET/current Unity PASS30 actual VM order/progress/error/range checks plus combined raw/GPU/arithmetic/window/prefix/fresh save203 suites. Authentic replay inputs142,371/RNG2888055511 preserved. Both217-assertion exchanges PASS/byte-identical; fixture SHA2CDFCD2F3CA7B14C7237E672DBF9978B79AF7E2944066309890CDADADE9E08C0 unchanged. Regression first failed because old oracle expected unsigned wrapped erase; corrected oracle uses signed native843C0 comparison, failure retained. Protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: complete required sprite window-position/matrix/source policy and raw VM setter/prefix ownership, then movie picture-copy/input/audio before corrected12-phase native-video/performance/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped237 actual VM/.NET/current Unity/GPU/save/exchange regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRecordLifecycle237Acceptance.json.

## Planned238 sprite no-center position policy — before implementation

47DAC0@7DF5D..7E1FF uses78920 (selected<0 or selected==38). Outer B61C!=0 leaves position unchanged. Outer0, selected>=0!=38 scales source IDs20..29 only, then adds no offset. Outer0 selected<0/38: Mode48C1 plus negative target adds zero without scaling; otherwise20..29 scales then adds integer offset; ordinary source adds stored offset/factor. Flag488 forces offsets0/factors1. Scaling FMUL then FADD double00574620(+0.5), both PC24, then557C30 truncation and stored FILD32; decompilation omits0.5. Do not substitute conventional symmetric rounding. Z untouched; center pointer null is required. Captured explicit window/selected/outer/source facts; no OS/default producer. Shared arithmetic rejects unsupported nonfinite/subnormal/touched conversions; bypass retains untouched raw words.

Proof: pinned PE constant, x86 native-shaped arithmetic, independent rational24 oracle, all branch combinations/half negatives/signed zeros/integer offsets, two .NET/current Unity and existing save/GPU gates. Keep centered overload/full graphics graph as gates; no native-video/gameplay60FPS claim. Relevant BTL/FIELD1FB sites re-read through effective VFS236/237 plus readable SHA-correct variants and OpenMaid docs reviewed.

238 correction found by current Unity: passing untouched Z through a float API quieted a signaling NaN in test data. API now accepts/returns raw XYZ uint words; converts only touched X/Y. Outer/ordinary selected bypass and Z preserve every raw bit. First Unity failure retained; new .NET raw API proof12293 checks/zero allocations. No production activation.

## Planned239 copied record through physical draw — before implementation

Join raw registry235/236 copied owner, finite/ambient composition222/226, ordinary configured-view append, bounds clipping228, no-center position238, divided source232 and prepared CPU/GPU234. Required same-manager record/view and live generation-bearing source/target tokens; source native bounds supplied independently of allocation dimensions. Required captured selected/outer/window/matrix/viewport facts; actual resource creation/device producer remains separate. Explicit draw flag1 bypass and signed first/count gate. Skip B590 when raw68 absent and ambient false unless view append enables it; native boolean draw failure does not suppress raw writeback. Empty/missing-source native behavior must be proved before joining. Mode2 sources20..29 view decomposition and unproved blend/center/device branches remain explicit gates. Reuse prepared arrays/dictionaries; zero active allocations. Full synthetic rendered pixels against independent packets/native D3D oracle; intermediate/raw endpoint/dirtiness/clock tests; current save/state/RNG/replay/input/audio/GPU suites. No production factory/native-video/gameplay60FPS adoption until complete graph.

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

## Planned240 canonical raw manager/range traversal — before implementation

89DF0/89C40 native signed map traversal reads raw flags, calls4864E0 on active non-suppressed records in requested range (or whole map), clears suppression10000 on every visited slot including inactive/out-of-range. Native raw registry is canonical when supplied; do not materialize legacy layer snapshots or reconstruct flags from SceneEntityState. Same-manager constructor validates owner. Signed ordered IDs retain native iteration; structural mutation during traversal rejects before publication; queue phase precedes capture. Preparation/traversal allocate nothing for existing raw slots. Existing legacy fixture path stays independently tested. Connect raw range scene/manager/view/copied physical draw with same independent234 pixel packets; verify signed extremes, suppressed/inactive/out-of-range cleanup, missing sources/false return, device failure, whole-map path, no allocations and current Unity/save/GPU gates. Actual VM raw producer/full resource/window/device/movie/input/audio factory remains gated.

240 native89C20 wrapper explicitly forwards4864E0 flag0. Prepared raw range adapter now uses DrawForManager to enforce that flag independently of direct draw facts. Raw range constructor requires host exposing matching raw registry; generic legacy callback cannot silently stand in for native raw owner.

### Scoped240 verification

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native range/whole manager can now traverse canonical raw registry in signed order without legacy layer snapshots. Matching host registry required. Active/non-suppressed predicate and signed range retained; suppression10000 clears on every visited slot, including inactive/out-of-range/extreme keys. Queue phase precedes capture; structural mutation during traversal rejects. Prepared raw range adapter couples copied physical drawer and enforces89C20 flag0. Captured raw slots traverse without allocations.

Two .NET/current Unity PASS64 independent234 packet/D3D frames/196,608 pixels/process,267 raw-manager/ownership/device/clock checks, zero active allocations. Failed physical begin preserves force/pending/dirty; next successful manager consumes retained force. First extended fixture forgot to consume force before timed test; corrected fixture and retained failure. Whole-map signed extremes, suppression cleanup, missing source endpoints pass. Current Unity full XYZ/queue/fade/arithmetic/actual VM/prefix/fresh save203 regressions PASS; originals/checkpoints/shipping unchanged. Synthetic only; no native-video/gameplay60FPS acceptance.

Next: actual VM raw record setters/lifecycle and complete prefix ownership, then live resources/window/device/movie picture-copy/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped240 raw manager-to-physical/.NET/current Unity/GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawRange240Acceptance.json.
## C3 actual VM canonical raw binding241 — plan before implementation

Route only when attached recorded native range owns a raw registry. Proven family:1F6/1F7/1FB/1FD/1FF/214/215/217/219/21D/21E/220/242. Preserve native progress-before-read, reverse integer argument order, vector-before-ID, repeated1FB RECT reads and exact signed integer percentage division before float storage. Same registry as copied draw; no conversion from legacy layer/scene snapshots. Unrecovered raw record mutators stop honestly; legacy route stays available without raw owner. Production factory remains absent.

Evidence: native420550,4206A0,4207C0,4211D0,421250,421350,421490,4227F0 plus484330/843C0/851E0/85000/86120/85670/856B0/86020. Effective/readable BTL8687A3D9...D4404 and patched FIELD0C93C681...CBFD4 verified; relevant numeric draw/vector/timed sites and Readable_BIN_Files Docs index/OpenMaid opcode-leads consulted. OpenMaid labels remain hypotheses.

Verify actual VM under complete recorded synthetic graph: full raw payload identity, progress/read failures before mutation, signed overflow, inactive timed setters, copied ownership, native pending/dirty/clock, legacy preservation and RNG. Then two .NET saved-prefix regression and current Unity shared suites. Scope excludes live source/window producers, full raw authentic prefix/save, native video and representative gameplay60FPS; C3 OPEN/C4 gated.


### Historical C3 actual VM canonical raw binding241 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM1F6/1F7/1FB/1FD/1FF/214/215/217/219/21D/21E/220/242 now route to attached raw registry. Native progress/read order, repeated RECT reads, exact integer percentage division, full185 copy/swap and inactive timed ensure preserved. No legacy scene/layer synthesis. Unrecovered raw setters stop honestly. Source/window/internal writers/full raw prefix/save remain gates.

Two .NET/current Unity PASS52 actual VM checks; saved-prefix142,371 inputs/RNG2888055511 unchanged. Existing raw manager196,608 pixels, full queue1,932,288 pixels/composition768 and fresh native save203 regressions PASS. First fixture lacked input-bank promotion and used incorrect overflow sum; corrected and retained failures. No native-video/gameplay60FPS acceptance; protected originals/checkpoints/shipping unchanged.

Next: remaining raw getters/color/ambient/atlas and numeric reader contracts, then complete authentic raw prefix/live sources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped241 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm241Acceptance.json.

## C3 canonical raw getters/color/ambient/atlas242 — plan before implementation

Continue241 attached recorded owner, without factory activation. Native218/21A read retained anchor/position or zero missing (not active-bit gated), snapshot before ordered426CA0 numeric writes. Native202/203/232 evaluate alpha then RGB, conditionally reread ID through non-creating86260, clamp explicit alpha>255 and inherit current color for negative arguments, then reverse remaining integers. Correct actual ambient mapping:231 atlas,232 color,233 percentage scale,234 axis,235 translation; native439-era labels are not authoritative.230 clears only proven fields without extra dirty.239 reverse six integers and inactive gating. Existing matrix/color/ambient/atlas evaluators supply retained state.

Native evidence: existing OpcodeBatch scene-bootstrap218/21A/86180/861F0/426CA0;202-203/86260;field230/231/232-236/238-239 and225 setters. Readable Docs index/opcode analysis and BTL numeric239@3F24/203@44E8/202@450C consulted; effective patched identities same241. OpenMaid leads remain primer. Prove mutation/read order, missing non-creation, numeric destinations/partial writes, color inheritance, inactive timed ensure, all channel ownership, clear semantics, RNG and current Unity/save/pixel regressions. Exceptional floats/pointer float reader/full authentic raw prefix remain explicit gates.


### Historical C3 raw getters/color/ambient/atlas242 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual VM218/21A reads retained vectors regardless of active bit; missing reads zero without creation, destination writes preserve order/partial publication.202/203/232 retains alpha/RGB order, conditional ID rereads, missing-white/current color inheritance and explicit alpha clamp. Native ambient mapping231 atlas/232 color/233 scale/234 axis/235 translation;230 clears proven cyclic fields only.239 reverse reads and inactive timed ensure. Existing control/clear/query add no dirty. Exceptional float/pointer ownership remains gated.

Two .NET/current Unity PASS98 actual VM checks and saved-prefix142,371 inputs/RNG2888055511 unchanged. Raw manager196,608 pixels/full queue1,932,288/composition768/fresh save203 regressions PASS; protected originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: integer-pointer numeric reads and prepared immediate/timed rotation setters, then full raw prefix/internal writers/live resources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped242 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm242Acceptance.json.

## C3 raw pointer numeric reads/prepared rotation243 — plan before implementation

Native419C30 integer pointer types6/12 dereference signed integer and retain exact FILD value until percentage FDIV/store. Add this to canonical raw reader only; legacy ReadNumeric remains unchanged. String atof/encoded arrays/nonfinite/float pointer remain honest gates. Native1FE420730 reads four numbers then ID, progress11.21F4213F0 reads four numbers then duration/delay/ID, progress15; inactive record ensures before rejecting target write. Reuse223 hardware/rational rotation matrix worker and required preparation outside active manager; no first-use DLL resolution during command. Finite positive rotation interpolation remains separately gated at draw.

Evidence: OpcodeBatch entity-vector-writes419C30 disassembly/FILD; next1ff1FE/next21e21F/85480/858D0 and223. Readable Docs opcode analysis and BTL1FE@9950/9C58 plus authored pointer integer sites consulted; patched identities same241. OpenMaid vm-map leads remains primer. Verify actual VM exact pointer percentage, current/target full matrix words against independent223 prepared fixture, vector-before-ID/fourth numeric ordering, inactive target unchanged, shared start/pending, prepared owner and RNG. Two .NET/current Unity/save/pixel regressions; no full native prefix/finite rotation/movie/live acceptance claim.


### Historical C3 raw integer pointers/prepared rotation243 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical raw reader now retains exact6/12 integer-pointer FILD before percentage division; legacy numeric reader unchanged. Explicit registry preparation resolves rotation hardware before active work.1FE/21F preserve four numeric reads before reversed integers/ID, full current/target matrices, axis/angle/shared start/pending and inactive target gating. Positive finite rotation interpolation remains draw gate, not declared recovered.

Two .NET/current Unity PASS2,410 actual VM checks,64 current/target matrices versus independent223 oracle and saved-prefix142,371 inputs/RNG2888055511 unchanged. Raw manager196,608/full queue1,932,288/composition768/fresh save203 regressions PASS; originals/checkpoints/shipping unchanged. No native-video/gameplay60FPS acceptance.

Next: native finite rotation interpolation/raw tail writeback; full raw prefix/internal writers/live resources/window/device/movie/input/audio remain before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped243 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawVm243Acceptance.json.

## C3 finite rotation244 — plan before implementation

Fresh bounded79170 ranges799A4..79C70 plus159Worker establish interior: signed elapsed/remaining storedfloat weights, axis stored products/sums then stored reciprocal of storedfloat duration multiply. Angle weighted current+target sum directly divides storedfloat duration then pi/180, distinct from axis reciprocal path. Original492E66 copies axis before normalization; raw tail2D4/2D8/2DC retains interpolated unnormalized axis,2E0 radians. Endpoint copies target matrix/current axis/degrees, resets target identity/axis/degrees/delay/duration and writes tail. Strict delay leaves local current matrix/tail untouched. Shared finite clock/force/detach/pending/order preserved.

Owned x86 fixture and independent rational24 oracle must prove all four intermediates and staged matrix using existing hardware FSINCOS/RSQRT witnesses, including large duration rounding. Then copied raw185 delay/interior/endpoint/force/detach/zero sentinel, all existing actual VM/Unity/state/save/pixel gates. Do not infer native video/gameplay acceptance from this foundation. No production factory.


### Historical C3 native finite rotation244 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Finite rotation now follows fresh79170 proof: axis reciprocal multiply versus angle direct division, storedfloat duration, unchanged current/target during interpolation, raw tail2D4..2E0, strict delay, endpoint matrix/axis/angle/reset. Shared clock/order/force/detach/pending retained. Positive finite rotation no longer draw gate; perspective remains gated.

Owned x86/rational24/two .NET/current Unity PASS4,096 cases/81,920 oracle words/159,742 copied checks,2,158 duration-rounding and1,310 angle-division differences exposed; zero hot allocations. Current Unity2,410 actual VM/raw manager196,608/full queue1,932,288/composition768/fresh save203 and prefix142,371 inputs/RNG2888055511 regressions PASS. Oracle initially used Python float1/d instead of Fraction; corrected, failure retained. Both243217-assertion exchanges unchanged; shipping/checkpoints/originals/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: raw internal digit/text/resource writer and complete prefix ownership, then live resources/window/device/movie/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped244 native/rational/copied/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeFiniteRotation244Acceptance.json.

## C3 native digit record producer245 — plan before implementation

Native23B422000 consumes2DA seven-word profile: validate profile operand2 first, read ID/value/count/flags, reread count for signed raw erase, then read X/Y only on each visible digit. Packed visible IDs, signed decimal remainder (no absolute value), center pixel division after advance multiplication, right alignment ignoring zero-fill, wrapped RECT/position arithmetic must be retained. Current legacy digit helper differs at those boundaries; new raw owner must use native producer.2DA4234E0 writes each profile word before next read; don't infer untouched words after partial failure. Cache all eleven profile rows before active work; mark known fields and reject unavailable/incomplete profile, not synthesize unknown native words. No native factory activation.

Native evidence:236Workers422000 plusOpcodeBatch field23B/2DA; Readable Docs index/opcode analysis and BTL23B@7CC4/7D38/7E00/7E84; effective identities same241. OpenMaid leads remain primer. Prove independent decimal/layout packets, signed/overflow ranges, partial profile writes, error order and retirement-before-position failure, all185 SetDraw preservation, RNG/legacy regressions. Internal text/surface writers and complete raw prefix remain next gates.


### Historical C3 native digit record producer245 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical2DA owns eleven cached profiles with known-word masks and native partial writes.23B validates profile before ID, rereads count and erases signed span before per-visible X/Y reads; signed remainder, packed IDs, pixel center division, alignment/zero-fill precedence and wrapped RECT/position preserved. Invisible arithmetic-only tail skipped; no authored wait changed. Unknown profile fields reject. Legacy historical edge discrepancies documented, not accepted as parity.

Two .NET/current Unity PASS6,823 actual VM checks including520 independent decimal/layout cases, all185 existing-record preservation through signed wrap, count0/INT_MIN and coordinate/error/partial-profile cases. Existing finite159,742/raw manager196,608/full queue1,932,288/composition768/fresh save203/prefix142,371 inputs/RNG2888055511 pass; originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: native surface410/414 metrics and per-source209 bounds, source/text/movie writer ownership and complete prefix; then live window/device/input/audio before corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Fresh416250/47BA80 confirms per-source geometry, independent of upload padding. Urgent postcombat queue unchanged.

Agent test: PASS scoped245 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeRawDigits245Acceptance.json.

## C3 captured native surface geometry246 — plan before implementation

Fresh416250 confirms209 writes source object41C/420/424/428, not manager-global/window/upload bounds.47BA80/208 reads source410/414 or zero if missing; source clip changes don't alter metrics. Raw geometry must be required captured facts, same source-table/manager owner, independently of actual padded/tiled upload dimensions. Attach mutable geometry to copied physical source binding; replacement/retirement must reject stale geometry. Keep existing supplied-static fixture path explicitly synthetic; no live loader/default reconstruction claim.

Actual208 progress7/ID first/ordered integer destinations;209 progress11 reads left/top,width/left,height/top,ID and publishes wrappedLTRB once after all reads. Missing source/error branch requires honest gate. Native source capture/setup isolated from active manager;209 update zero allocations/noDirty. Readable Docs208 index/BTL208@6DB8/6FFC and source209 absent from effective BTL consulted; OpenMaid remains primer. Verify distinct retained metrics/upload/bounds, partial destination/error/order, source retirement/owner identity and live-empty clipping with physical pixels, then current .NET/Unity/save/RNG regressions.


### Historical C3 captured native surface geometry246 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical208 reads required captured native410/414 metrics independently of upload padding/bounds;209 preserves repeated coordinate reads, wrapped bounds, progress and ordered/partial destinations. Same source-table geometry now feeds copied physical clipping immediately. Foreign/replaced/retired bindings reject. Record reset preserves separate source table. Missing metrics zero without creation; unrecovered native error policies remain gated. Captured setup is not live native creation/load/release ownership.

Two .NET/current Unity PASS6,839 actual VM checks; two physical/current Unity PASS196,608 pixels/271 checks/zero hot allocations. Mutable empty bounds preserve target without physical scene. Existing finite159,742/full queue1,932,288/composition768/save203/prefix142,371 inputs/RNG2888055511 regressions pass. Originals/checkpoints/shipping/backend unchanged; no native-video/gameplay60FPS acceptance.

Next: native source creation/load/release and movie/text writer ownership, then complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped246 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceGeometry246Acceptance.json.


## C3 native surface release/resource identity247 — plan before implementation

Fresh4204E0/47B6B0 confirms two ID reads separated by movie stop/destruction: movie owner56E60 retires first, then reread ID for sourceA5A8. Native source release skips ALL reload/geometry destruction ifB638 lock is nonzero; otherwise718 becomes-1 even if missing and destructor precedes null publication. No graphics dirty write.21642B010 reads718 independent of active object, before integer destination. Do not route these commands through legacy texture state while canonical raw registry attached. Required captured lock/reload/movie/source destructor facts must reject unknown ownership; no fabricated zero lock or movie absence. Creation/load helpers fresh47D980/47E4F0 now known to own metadata and reverse/repeated reads, but remain next live producer gate.

Prove actual VM release/read-order using pointer changed by movie callback, locked retention, missing source identity reset, destructor-before-null, ordered destination error and independent185/dirty/RNG/legacy preservation. Physical captured geometry binding must reject actual release. Numeric native exports, Readable Docs indexes/effective BTL identities and OpenMaid leads consulted. Current .NET/Unity/save/GPU gates remain; no production/video claim.

### Historical C3 native surface release/resource identity247 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1FA retires captured movie owner before rereading slot, then honors required nativeB638 lock. Unlocked release clears718 before source destructor and nulls geometry afterward; locked source keeps identity/geometry.216 reads canonical reload metadata before integer destination. Unknown lifecycle facts gate; raw1F8/1F9 no longer fall through to legacy resources. Captured retirement callbacks are explicit; live movie/loader producers remain required.

Two .NET/current Unity PASS6,858 actual VM checks including callback-mutated integer pointer, locked/missing/repeated release, resource error/read order. Physical/current Unity196,608 pixels/272 checks/zero hot allocations pass with native release retiring bound geometry. Finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. Initial local naming build failure corrected; evidence retained. No native-video/gameplay60FPS acceptance.

Next: native source creation/load producers and text/movie content writers, then complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped247 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceRelease247Acceptance.json.


## C3 native created-surface producer248 — plan before implementation

4203001F8 retires movie by first ID read, then reads kind/height/width/ID in reverse and repeated order.47D980 sets reload718=-1 and728=1 BEFORE unconditional old source destruction (B638 lock does not protect replacement); assigns newly constructed NormalTexture or DividedTexture before virtual initialization.46B020/433670 success establishes authored410/414 width/height,418 kind and41C..428=(0,0,width,height), independent of actual D3D allocation. Uninitialized fields must remain unknown, including failure, rather than fabricated zero metrics. No source helper dirty write.

Implement canonical producer with same-table prepared backend: explicit construction/destructor/init/bind contract, successful native metric/bounds publication, native old/new ownership sequence. Missing backend remains honest gate. Proof captured callback adapter is not production loader/cache/device-format acceptance. Verify actual VM movie callback pointer change, reverse read errors and early movie retirement, unconditional locked replacement, metadata-before-destructor/new-owner-before-init, created native dimensions versus upload padding, failed initialization retaining unknown object, record185/state/RNG/dirty invariants and physical owner retirement. Next physical cached creators/native1F9 loader, text/movie writer join and full prefix remain required.

### Historical C3 native created-surface producer248 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F8 retires first movie owner, reads kind/height/width/repeatedID, clears718/sets728 before unconditional old source destructor, assigns new unknown source before virtual initialization. Successful46B020/433670 path publishes authored dimensions/kind/full bounds before physical binding. Failed initialization retains new unknown owner without fabricated metrics/bind. Same-table prepared backend required; callback adapter proves sequencing, not native device allocation/format/blank content or production cache acceptance.

Two .NET/current Unity PASS6,877 actual VM checks. Physical/current Unity196,608 oracle pixels/278 checks/zero hot draw allocations plus created-source frame equality pass with explicitly supplied synthetic pixels. Existing finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: native1F9/249 loader/read order/content ownership and prepared cached physical source producer, text/movie writers and complete prefix; then live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped248 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceCreate248Acceptance.json.


## C3 native image loader producer249 — plan before implementation

Fresh420390/422940 share47E4F0/47B700: retire movie from first slot read, read source, resolve/seek before key, pack negative key0 or nonnegativeFF000000|RGB24, reread slot, then load mode0/1.47B700 unconditionally destroys old source before decode and assigns Normal/Divided owner before virtual upload. Successful47E4F0 writes718 source for mode0/-1 mode1,71C packed key and728=0 only AFTER source initialization; failure writes718=-1 and retains prior71C/728, potentially newly allocated/partially initialized source. Decoder/backend owns actual partial metric fields; never assume upload failure means no dimensions. Archive owner release after normal load; unknown native exception/error paths remain gated.

Same-table required prepared resolve/construct/init/bind/release bridge; no VFS/decode/upload/cache/device semantics inferred from numeric adapter. Raw249 must not reach legacy FIELD texture owner. Verify native callback-visible ordering, first/repeated pointer effects, mode metadata, signed keys, failed-upload partial geometry and retained metadata, archive release, missing backend and source read errors, raw185/dirty/RNG/state regressions. Physical cached image producer and writer/prefix join remain next acceptance gates.

### Historical C3 native image loader producer249 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F9/249 now retires movie before source resolution/key/repeated slot read; same-table prepared archive lease required. Unconditional old-source destruction precedes new unknown owner/virtual upload. Source/backend publishes actual partial fields. Successful bind precedes718 identity/71C key/728 flag update; failed upload clears only718, retains prior key/flag and partial source. Signed native key conversion preserved. Lease rejects foreign/repeated release and backend rebind. Owned cleanup on invalid operands is transport protection, not recovered native exception policy. Adapter proof does not claim actual VFS/decode/upload/cache/device format recovery.

Two .NET/current Unity PASS6,969 actual VM checks; physical/current Unity196,608 pixels/278 checks/zero hot draw allocations and finite/full queue/composition/save203/prefix regressions pass. Ordinary/divided modes, callback-mutated repeated slot, upload failure and lease ownership covered. Originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: fresh native source/movie pointer and lock initialization, then cached physical image/create producer, text/movie content writers and complete prefix; live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped249 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceLoader249Acceptance.json.


## C3 fresh native source ownership250 — plan before implementation

Fresh484DF0 loop zeros pairedA5A8/B638 arrays descending999..0; engine413E50@414476..414481 clears exactly1000 movie pointers56E60. Scene helper47B110 initializes outer matrices, not five-word source reload records718..; neither export proves default resource/key/created metadata. Implement explicit pristine-owner bootstrap for those pointers/locks/movie absence only. Reject any captured or active state; preserve metadata unknown until real release/create/load writes. This bootstrap is not full window/device/startup factory acceptance.

Prove1000 actual VM releases and216 queries under fresh raw owner, missing metrics before release, unknown reload fields before write, zero allocations in source-table primitives, capture/active/repeat rejection and185/RNG/legacy/dirty preservation. Numeric export/profile/readable indexes remain immutable. Cached physical resource producer/text/movie writers/full prefix/native-video/60FPS/save/input/audio still required.

### Historical C3 fresh native source ownership250 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Explicit pristine bootstrap follows484DF0 paired descendingA5A8/B638 zero loop and413E50 exact1000 movie-pointer clear. Required native fresh source/movie absence and zero release locks now produced; reload718/key71C/created728 remain unknown until real writers. Bootstrap rejects captured/active/repeated state. Full window/device/startup not claimed.

Two .NET/current Unity PASS11,973 actual VM checks including1000 fresh releases/resource queries, zero missing metrics and untouched unknown words. Physical/current Unity196,608 pixels/278 checks/zero hot draw allocations plus finite/full queue/composition/save203/prefix regressions pass. Originals/checkpoints/shipping/backend unchanged. No native-video/gameplay60FPS acceptance.

Next: cached physical image source producer and native-created mutable pixel ownership, text/movie content writers/full prefix, then live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped250 actual VM/.NET/current Unity/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceStartup250Acceptance.json.


## C3 prepared cached physical image loader251 — plan before implementation

Connect249 canonical loader to actual prepared source payload/child-grid/GPU owner. Cache divided-source child descriptors before active VM work; bind/release only logical source epochs. Payload token and same host/table identity required, native decoded dimensions and immutable byte SHA required independently of actual allocated child padding. Mode/key variants explicitly prepared; no assumed blank contents or actual original decoder/device-format acceptance. Unique archive leases prevent stale release after another resolve. Native source destruction removes active physical slot before geometry null; subsequent draw sees native missing source and returns false rather than stale captured binding fault. Existing static-capture retirement guards stay.

Prove complete actual VM1F9/249→source metadata→canonical range→physical output against234 independent fixtures, lease/source replacement/retirement and repeated prepared-load cost. No load-time VFS/decoder/D3D upload/child-grid construction on active path. Source logical owner/lease allocation permitted if bounded/no visible stalls; native original source objects also allocate. Authored delays/state/RNG/source geometry remain unchanged. Actual immutable VFS/read/decode preparation, mutable created/text/movie sources and complete authentic prefix remain next gates.

### Historical C3 prepared cached physical image loader251 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F9/249 now connects cached required native dimensions/hash/key/mode variants to precomputed physical child grids, fresh logical source owners and GPU range draw. Bind performs no VFS/decode/child construction/upload. Retirement removes matching physical slot; next native draw sees absent source and returns false after evaluation. Distinct archive leases reject stale/foreign release, loader rebind and initialization/release reentry. Captured immutable synthetic pixels prove connection, not actual original decode/device-format/window/cache adoption.

Two .NET/current Unity PASS11,997 actual VM checks and196,608 physical oracle pixels/525 checks/zero hot draw allocations. Ordinary/divided cached frames equal captured physical references; release leaves target unchanged.128 warmed loads per process: Unity p950.0043ms/max0.0085ms, zero grid/upload delta. These isolated immediate operations are not representative gameplay60FPS acceptance. Finite/full queue/composition/save203/prefix regressions pass; originals/checkpoints/shipping/backend unchanged. First synthetic header omitted required1C; corrected and retained failure.

Next: actual immutable VFS/image byte decode/preparation/native32-bit upload facts, then mutable created/text/movie content, complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio acceptance. Urgent postcombat queue unchanged.

Agent test: PASS scoped251 actual VM/.NET/current Unity/physical cached loader/shared GPU/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedCachedImage251Acceptance.json.


## C3 original image byte preparation252 — plan before implementation

Fresh4036D0/403720 reads BMP file header14, then fixed40-byte info/palette and positive-height bottom-up byte rows sequentially; it does not implement LegacyBmpDecoder's generic top-down/extended-header/offset interpretation. Native46B47032-bit logical upload retains alpha, exact fullARGB key comparison and top-down output, with AGF2 alpha in top-down order. Keep native preparation subset explicit: standard positive40-byte BMP24/32 and ACGF8/24 known container/sections, required native32-bit profile; reject other formats/profiles until recovered. Palette/unwritten allocated padding and16-bit conversion remain separate physical facts, not fabricated. Existing accepted Unity decoders stay unchanged.

Add pure logical top-down RGBA decoder/hash/key preparation and immutable VFS/cache bridge. Probe independent synthetic BMP/AGF/raw/literal-compressed/palette/alpha packets, signed key/partial alpha/zero hiddenRGB, source/header/hash and malformed/gated formats. Compare all logical bytes for ordinary first-battle sources13366/14172 against existing accepted Unity decoder; no image viewing/OCR. Upload and prepare variants during loading only; actual VM cached loader remains zero active decode/upload/grid work. Validate physical source connection and original/save/replay/Unity gates. This closes logical32-bit byte preparation only; native device/padding/mutable/text/movie/window/full-prefix/video acceptance remain required.

### Historical C3 original logical image preparation252 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Read-only VFS preparation now decodes required native32-bit standard positive-height BMP24/32 and known ACGF8/24/ACIF sections into top-down RGBA, with exact fullARGB key/hash/dimensions. Native BMP fixed-header/sequential/bottom-up interpretation preserved; broader accepted Unity decoder remains unchanged. Unsupported formats/profiles, native allocated padding/device format and mutable source contents remain gated. Cache upload/child preparation occurs outside active commands; duplicate physical key and active preparation reject before upload.

Two .NET/current Unity PASS: 10 independent packets; Unity1,276,439 checks including all1,275,400 original first-battle pixels against accepted decoder. Actual VM249/208 loads prepared originals without active decode/upload/grid work.11,997 raw VM checks,196,608 physical oracle pixels/539 checks/zero hot draw allocations and full queue/composition/finite/save203/prefix regressions pass. Cached Unity p950.0039ms/max0.0062ms; not gameplay FPS acceptance. Protected originals/saves/player/backend unchanged.

Next: native writable texture/LockRect/UnlockRect ownership and created/text/movie content. Fresh431D00 shows divided writable access throws; ordinary46C590 returns D3D texture40C, not CPU bytes. Immutable loaded cache requires private mutable ownership before writers. Complete prefix/live window/device/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped252 numeric/.NET/current Unity/original logical bytes/physical/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeImagePreparation252Acceptance.json.


## C3 prepared mutable texture transport253 — plan before implementation

Native46C590 exposes normal source40C D3D texture;431D00 divided virtual+20 throws10007.47E580 performs level0/full-rectangle/flags0 LockRect and writesB610 only after success;47E600 UnlockRect clearsB610 only after success.46B270 native32-bit rectangle fill replacesRGB and preserves alpha for negative alpha, otherwise packs low alpha byte. Native created texture contents are unspecified until writers; no blank initialization inferred.

Add optional source-write ABI1 alongside unchanged target ABI2/XYZ ABI1. Explicitly prepared private ordinary RGBA sources only; immutable shared cached textures and divided child grids reject mutation. Lock existing level0 texture, apply validated byte/fill writes, unlock without texture recreation, token/child-grid replacement or active allocation. Keep original APIs unchanged. Prove exact BGRA/RGBA transport, hiddenRGB/partial alpha, rectangle preservation/negative-alpha native fill, actual GPU consumption, lock/foreign/stale/divided guards and warm write budget. These are transport gates; actual source-tableB610/text/movie/created ownership and native writer read order remain next, not inferred. Re-run existing physical/Unity/full queue/save/state regressions because optional DLL extension changes development backend. Shipping179 untouched.

### Historical C3 private mutable GPU transport253 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Optional source-write ABI1 added beside target ABI2/XYZ ABI1. Explicit private ordinary RGBA texture owns native full level0 LockRect, validated RGBA and32-bit native fill writes, UnlockRect and separate content version. Existing GPU resource/token/child dimensions remain stable. Negative alpha preserves alpha; nonnegative low byte replaces it. No blank native creation inferred. Shared immutable cached or divided textures reject writes; mutable textures cannot enter shared image cache. Retired/foreign/unlocked/double-lock/locked-replacement/rectangle guards covered.

Two .NET/current Unity PASS64 cases/28,432 checks/28,288 exact source plus GPU pixels; warmed128 writes zero managed allocations/texture preparation delta. Unity p950.0005ms/max0.0029ms. Existing6,356,992 backend regression pixels,196,608 raw range pixels,1,932,288 queue pixels/768 composition pixels/finite/source lifetime/native save203/prefix regressions pass. Protected originals/saves/player unchanged. Development DLL updated with optional export; shipping179 DLL untouched. Isolated transport measurements are not gameplay60FPS acceptance.

Next: native20B rectangle read/clip/fill sequence and private source producer ownership; nativeB610 initialization/lock/unlock, created/text/movie writers and complete prefix remain. Live device/window/input/audio plus corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped253 numeric GPU transport/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PreparedMutableSource253Acceptance.json.


## C3 canonical rectangle content producer254 — plan before implementation

Fresh420D60 reads X/Y/width/height/alpha/RGB/slot in native order, signed unchecked right/bottom, alpha upper-only clamp.47F960 sets source728=1 before source validation/clip, clamps against retained41C..428, returns success for empty rectangle without virtual fill; nonempty virtual+18 invokes46B270 for normal sources. Resource718/key71C/geometry/raw185/dirty remain unchanged. Native divided fill432080 has a separate row/child traversal and remains gated.

Own raw20B under attached canonical registry rather than legacy FIELD fallback. Same-table prepared writer receives clipped native rectangle and packed RGB/alpha after728 publication; private existing ordinary texture performs actual lock/fill/unlock with no active upload/grid allocation. Explicitly captured source payload supplies initial bytes; this does not recover unspecified native fresh texture contents or shared-cache copy-on-write. Prove actual VM operand/error/partial metadata order, clipping/empty/missing/negative/wrapped cases and actual canonical GPU output against independently prepared expected bytes; preserve185/RNG/legacy/save/queue/performance gates. Next: private source creation/load/COW and native text/movie owners.

### Historical C3 canonical rectangle content producer254 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Raw20B now preserves native X/Y/size/alpha/RGB/slot evaluation, signed wrap and alpha upper-only clamp.47F960728=1 publication precedes source validation and retained-bounds clipping; empty rectangles bypass virtual fill. Same-table private ordinary source writer uses actual existing GPU lock/fill/unlock. Geometry/resource718/key71C/raw185/legacy FIELD/RNG preserved. Unrecovered204/205/207 now gate under canonical owner instead of falling through to legacy metadata. Missing source/virtual failure retain preceding728 write; out-of-table memory corruption/native exception policy remains gated.

Two .NET/current Unity PASS12,129 actual VM checks. Eight authored fill variants:1,768 exact source pixels/eight canonical rendered comparisons against independently prepared expected bytes, zero active upload/grid work.128 warmed fill-plus-range frames: zero allocations; Unity p950.0419ms/max0.2772ms. Existing196,608 physical oracle pixels/2,352 checks/full queue/composition/finite/native save203/prefix regressions pass. These isolated synthetic frames do not establish gameplay60FPS/native-video acceptance. First physical test exposed absent private edge0 child-grid route; explicit matching ordinary child route fixed, failure retained. Protected originals/saves/player/backend unchanged.

Next: native private created/loaded source content ownership and shared-cache copy-on-write, then text/movie writers/B610 and complete prefix. Live device/window/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped254 actual VM/native clipping/private GPU/.NET/current Unity/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeSurfaceFill254Acceptance.json.


## C3 private ordinary image ownership255 — plan before implementation

Native46B470 ordinary load produces its own managed32-bit texture;46C590 then exposes that exact texture to native writers. Shared immutable251 cache cannot be directly written. Prepare explicit slot/resource/key private ordinary texture/payload beside immutable variant. Before each ordinary bind, copy exact immutable bytes into existing private texture without CreateTexture, redecoding, child-grid rebuild or changing source dimensions. Private mapping is exclusive across live slots; divided images retain separate native semantics. Successful bind joins writer to the same physical source epoch; stale/foreign/mismatched bindings reject. Copy changes content version independently of token/geometry ownership.

Optional source-copy ABI1 alongside target2/source-write1/XYZ1. Match unpadded32-bit dimensions, preserve fullRGBA/hiddenRGB/alpha, native source0 kind and718/key71C/728 load publication. No native device/padding/error policy inferred. Prove read-only cache unchanged after actual VM1F9→20B→canonical render, reloading restores exact immutable bytes, release/reload epochs, cross-slot alias/mismatched mapping guards and warmed immediate private-load/update costs. Source-initialization binding guards must allow exact canonical producer transaction while preventing setup/live-draw replacement. Native created/text/movie producers and full native-video/gameplay acceptance remain next.

### Historical C3 private ordinary image ownership255 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared ordinary load can now own explicit private slot/resource/key GPU texture. Exact immutable source bytes copied into existing private texture before native bind; writer joins same physical geometry/token. Shared cache remains immutable. Private mapping rejects cross-slot texture alias, wrong key/dimensions/owner; writer rejects a payload different from actual draw source. Release/reload restores full native content before display; content version separate from logical source epoch. Divided/native creation/text/movie paths remain separate.

Two .NET/current Unity PASS: eight actual VM load/fill/render/release/reload cycles,7,072 exact synthetic pixels/eight rendered comparisons; original13366/14172 match all1,275,400 logical pixels.128 warmed original private-load-plus-range frames: Unity p951.2125ms/max1.6351ms, no active texture/grid creation. Copy has zero managed allocations. Existing196,608 physical oracle pixels/10,187 checks,6,356,992 full backend pixels, full queue/composition/finite/12,129 raw VM/native save203/prefix regressions pass. Original workloads here are isolated source/range frames, not full gameplay/native-video acceptance. Protected originals/saves/player unchanged; development optional source-copy ABI1 added beside target2/source-write1/XYZ1.

Next: native-created kind0 private sources with unspecified initial content, authored initialization before display, then text/movie/B610 producers and complete prefix. Live device/window/input/audio and corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates remain. Urgent postcombat queue unchanged.

Agent test: PASS scoped255 actual VM/private original bytes/GPU/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/PrivateImageOwnership255Acceptance.json.


## C3 native-created kind0 content ownership256 — plan before implementation

Native46B020 kind0 allocates level1/usage0/A8R8G8B8/managed source, publishes authored dimensions/full bounds after success, and does not initialize texture bytes. Prepare required exact unpadded dimensions/private texture/payload during loading, bind only a new logical source owner at canonical1F8. Reused physical storage becomes unspecified for every new native creation; never seed blank/white or expose preceding owner's pixels. Block reads/draws until an authored full RGBA write or full nonnegative-alpha20B fill defines all logical bytes. Partial initialization remains explicitly gated for presentation until its coverage owner is recovered. Metrics/bounds remain queryable before pixels.

Required private slot/dimensions/kind0 producer joins existing creator sequencing and writer physical ownership. Other kinds/divided sources/device-reset/native allocation failures remain gated. Prove actual VM1F8→208→20B→range exact authored white/transparent/colored contents, replacement invalidates pixel readiness, source release/epochs, no active GPU/grid creation and immediate warm create/fill/draw cost. Preserve original/cache/finite/queue/save/RNG/input/audio gates. This introduces no guessed fresh pixel contents.

### Historical C3 native-created kind0 content ownership256 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1F8 can now bind required private prepared native kind0 texture: level1/usage0/32-bit/managed/exact unpadded dimensions, no initial clear or upload. Every new logical creation invalidates pixel readiness; no guessed blank/white/preceding-owner contents displayed.208 metrics/full bounds available before authored initialization. Full RGBA write or full nonnegative-alpha20B fill defines content; partial/negative-alpha initialization keeps display/read gated. Same source-table/physical/writer owner required. Other native kinds/divided/padding/device/failure policy remain gated.

Two .NET/current Unity PASS: four actual VM create/fill/render cycles/884 exact white/transparent/partial-alpha pixels/four canonical frame comparisons; replacement, unspecified read/draw, partial fill and release covered.128 warmed create/fill/range frames: Unity p950.0957ms/max1.6246ms, no active texture/grid creation. Existing196,608 physical oracle pixels/11,568 checks,6,356,992 full backend pixels, private original1,275,400 pixels/full queue/composition/finite/12,129 raw VM/native save203/prefix regressions pass. Protected originals/saves/player unchanged; optional created-source ABI1 beside target2/source-write1/source-copy1/XYZ1. Isolated frames are not full gameplay60FPS or native-video acceptance.

Next: native text/font/glyph/B610 ownership and movie/source-copy producers, then full authentic prefix/live device/window/input/audio. Fresh257 font review exposes accepted legacy glyph differences: native gray8 divides65 and alpha=max(existing,coverage), unlike legacy64/alpha-over. Recover native path separately; accepted legacy renderer untouched. Corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped256 actual VM/native-created pixels/GPU/.NET/current Unity/full backend/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeCreatedSource256Acceptance.json.


## C3 native glyph byte kernel257 — plan before implementation

Fresh45CFF0/45C420 selects source bounds through nativeB610. Required native32-bit plain glyph output: monochrome packed bits, gray4 coverage*255/17, gray8 coverage*255/65; zero coverage skips writes. Glyph position is integer originX+gmOriginX+column and baselineY-gmOriginY+row, clipped against retained source bounds. Transparent destination discards hiddenRGB and receives glyph RGB/coverage; nonzero destination alpha blendsRGB by255 while alpha=max(old,coverage). Native BGR/COLORREF channel order preserved. This differs from accepted legacy Unity glyph64/alpha-over; do not modify that renderer or infer font/device adoption.

Implement pure prepared bitmap/metric/bounds32-bit byte kernel. Owned x86 numeric behavior probe plus independent fixture inputs compare mono/gray4/gray8, complete destinations/hiddenRGB/partial alpha/clipping/origin/zero coverage, deterministic repeats, zero warmed allocations. Native16-bit/actual selected GDI font/substitution/format flags/55C decoration/205 formatting and sourceB610 lock/timing/movie remain next ownership gates. No story text exposed or imagery viewed. Source/docs lookup includes Readable BIN indexes/OpenMaid, original executable remains authority.

### Historical C3 native glyph byte kernel257 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Pure required native32-bit45CFF0 glyph kernel now preserves mono packed bits/gray4 divide17/gray8 divide65, retained bounds/integer origins, COLORREF channels, zero coverage skip, transparent hiddenRGB replacement, RGB blend and max-alpha. Selected native GDI font/format flags/55C/205 numeric formatting/B610 texture lock producers are not inferred. Existing accepted legacy64/alpha-over renderer untouched. Documentation corrects original204 Y/X/string/ID and205 X/flags/width/value/formatter/Y/ID read order.

Owned x86 plus independent Python byte oracle PASS512 packets/98,304 pixels/two identical repeats. Two .NET/current Unity PASS98,308 checks/zero warmed allocations; invalid GDI coverage rejects before writes. Full native-created/private original/physical range/queue/composition/finite/raw VM/native save203/prefix regressions pass. Initial new CLI mode omitted allowed-mode guard; corrected, retained failure. Protected originals/saves/player/backend unchanged. No actual font/source/GPU glyph/native-video/gameplay60FPS acceptance yet.

Next: B610 native lock/unlock/source ownership and direct GPU glyph byte application, then actual GDI font/55C/204/205/movie producers and complete authentic prefix. Live device/window/input/audio, corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped257 native glyph byte oracle/.NET/current Unity/render/save regressions.  Evidence: Tools/Artifacts/CombatC3Animated/NativeGlyphRaster257Acceptance.json.


## C3 nativeB610 texture lock/glyph ownership258 — plan before implementation

Fresh484DF0@484F43 initializesB610=-1.47E580 invokes source virtual+20/normal40C then full level0 LockRect(flags0); only successful lock publishesB610=slot.47E600 UnlockRect(level0) clearsB610=-1 only on success.45CFF0 reads bounds through45C420 from that slot. Restrict recovered valid domain to one current same-table normal private source; native invalid nested/mismatched/error/out-of-table/divided policies remain gated, not approximated. Lifecycle/setup replacement cannot cross held writer ownership.

Join exact prepared GPU locked texture and257 glyph arithmetic without source readback/reupload/recreation. SourceB610/current geometry/token/physical binding required; bitmap/metric/format/source bounds explicit, full previously defined destination required. Numeric failure callbacks must preserve B610 before/after native lock/unlock failures. Actual GPU glyph pixels compare every destination against257 x86/Python oracle with mono/gray4/gray8, clipping/hiddenRGB/partial alpha, range frame comparison and zero warmed allocation/update budget. Native GDI/font/55C/204/205/movie producers remain next; preserve accepted legacy renderer and source/save/performance gates.

### Historical C3 nativeB610 texture/glyph ownership258 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Fresh source bootstrap now writes nativeB610=-1. Same-table normal private LockRect publishes slot only after success; UnlockRect clears only after success. Failed callbacks preserve precedingB610/current geometry. Nested/reentrant/wrong-slot/lifecycle/setup replacement gated; recovered valid domain is one owned normal texture. Glyph clip must match actualB610 source bounds and bound draw payload. Exact257 arithmetic now writes actual locked GPU bytes without readback/reupload/recreation; texture cannot be sampled before unlock. Actual GDI/font/55C/204/205/movie producers remain separate.

Two .NET/current Unity PASS12,146 VM/ownership checks;512 glyph packets/98,304 exact GPU pixels/512 complete canonical frames against independent257 x86/Python oracle.128 warmed lock/glyph/unlock/compose frames: zero allocations/resource creation; Unity p950.0463ms/max0.1462ms. Existing196,608 physical oracle pixels,6,356,992 full backend pixels, original/private/created/finite/full queue/composition/native save203/prefix regressions pass. Protected originals/saves/player unchanged; development optional source-glyph ABI1 added beside target2/source-write1/source-copy1/created1/XYZ1. No actual font/native-video/full gameplay60FPS acceptance yet.

Next: native selected GDI font/metric/bitmap producers and204/205 read/format/draw sequencing,55C decoration/movie producers and authentic prefix. Live device/window/input/audio, corrected12-phase/native-video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped258 nativeB610/GPU glyph/.NET/current Unity/full backend/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextureGlyph258Acceptance.json.



## C3 selected ANSI GDI preparation259 — plan before implementation

Fresh native588D0 creates DISPLAY information DC with CreateICA, not compatible memory DC.58C10 supplies raw60-byte LOGFONTA;163D0 size writes signed negative height and, in aspect mode0, negative truncated half-width.52320 rebuild selects CreateFontIndirectA;45E4E0 calls GetGlyphOutlineA with nativepacked CP932 character words and identityMAT2.548=0 chooses mono1; nonzero chooses gray4/5 unless35584=1 selects gray8/6.313D0 modes1/2 can rebuild fonts per character through51B70/51340/51910; do not infer these from legacy Unicode/default400/width0 renderer.

Implement explicit immutable60-byte selected-font profile and preparation-only ANSI GDI metric/bitmap cache keyed by complete profile, packed character and actual GGOformat. Capture raw56-byte TEXTMETRICA,20-byte GLYPHMETRICS and exact bitmap, identityMAT2 and DWORD stride. Owned x86 Win32 producer independently compares every metric/bitmap byte with managed ANSI preparation; synthetic numeric glyphs only, no story text or original imagery. Repeat deterministic output, prove cache hit performs zero GDI calls/allocations; unknown/unprepared fonts/glyphs gate rather than silently falling back or creating GDI during gameplay. Preserve existing kernel/GPU renderer/VM/save/pixels. Native script-selected font state, aspect/ASCII substitution/55C/204/205 integration remain next explicit gates.

### Historical C3 selected ANSI GDI preparation259 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Explicit immutable60-byte selected LOGFONTA now uses native DISPLAY information DC/CreateFontIndirectA/GetTextMetricsA/GetGlyphOutlineA/identityMAT2, with complete signed font/profile/packed-character/format cache. Native548/35584 selects mono1/gray4-5/gray8-6. Cache miss gates; no GDI/fallback allocation during active lookup. Native empty bitmap may retain1x1 metrics: preserve metrics and skip pixel operation. Script-selected font/aspect/substitution/55C/204/205 sequencing not inferred; accepted legacy Unicode/default-font/glyph renderer unchanged.

Owned x86 two byte-identical repeats, independent Python complete pixel oracle, two .NET and current Unity PASS12 profiles/576 packets/94,624 bitmap bytes/2,359,296 oracle pixels/576 actual GPU frames. Warm lookup→lock/write/glyph/unlock/render128 frames: Unity p950.0156ms/max0.2101ms, zero allocations/GDI calls/source preparation. Full existing physical/finite/queue/composition/VM/save203/prefix regressions pass. Probe linker/empty bitmap failures corrected and retained. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: recover actual native selected font state, aspect mode/ASCII substitution and204/205/55C command producers, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped259 actual ANSI GDI/native glyph pixels/GPU/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFont259Acceptance.json.



## C3 native205 numeric formatter260 — plan before implementation

Fresh407260/4181F0 confirms exact32-byte scratch, sign reservation/zero-sign flags8/10/20, zero-fill1, leading omission and low decimal truncation; sign with no digit position writes#. Flags2 center precedes4 left; default right uses omitted-cell offset and10000 half-width changes divisors2/4, with native32-bit multiply/add wrap and signed division towardzero. Full-width conversion maps digits to824F..8258, plus817B/minus817C/#8194; other signed-int-min remainder characters become8148 according to4181F0. Blank extent must come from actual selected native font/context or native404DA0 GetTextExtentPoint32A when configured; producer callback sequencing remains explicit, not guessed.

Implement pure allocation-free prepared-buffer formatter taking an already recovered blank extent. Preserve caller tail, reuse32-byte scratch, explicit native arithmetic; restrict safe native buffer domain half-width0..31/full-width0..15 and gate larger/negative widths before writes rather than copying native stack corruption. Owned x86 plus independent Python oracle cover8192 value/flag/width/origin/extent combinations, overflow/INT_MIN/sign priorities/full-width and exact packet/tail; repeated .NET/current Unity agreement and zero warmed allocation. Raw205 remains gated until actual font/extents/source writer is joined; legacy formatter and digit atlas remain unchanged.

### Historical C3 native205 numeric formatter260 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

407260/4181F0 pure prepared-buffer formatter now preserves native sign/zero-sign precedence, zero-fill/omission/low decimal truncation, sign-with-no-position#, INT_MIN remainder behavior, full-width CP932 bytes, flag2-before4 alignment and32-bit wrap/signed truncation. Exact caller tail preserved; reusable scratch and zero active allocation. Blank extent remains explicit required selected-font result. Negative/oversized unsafe buffer widths gate before writes; native stack-corruption policy not copied. Raw205/font callbacks/source writer still separate; legacy formatter/digit atlas unchanged.

Owned x86 two identical repeats/independent Python/two .NET/current Unity PASS8,192 packets/262,144 caller bytes/16,391 checks.128 warmed formatter calls: Unity p950.0001ms/max0.0103ms/zero allocation. Current ANSI GDI/GPU/physical/finite/full queue/composition/raw VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: actual204/205 read/format/draw command ownership, selected-font/extent/aspect/substitution/55C producer integration, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped260 native formatter/x86/Python/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeNumeric260Acceptance.json.



## C3 actual204/205 command sequencing261 — plan before implementation

Join original420A60/420AB0 operand sequencing to explicitly prepared same-VM/same-source-table text producer.204 progress9 precedes Y2/X1/string3/ID0, then draw.205 progress13 precedes X1/flags5/width4/value3, formatter/extent callback, then Y2/ID0 and draw. Preserve formatter-before-late-operand-failure and callbacks changing late global pointers. Producer binding/unknown font/source must gate canonical commands; never legacy fallback. Reusable32-byte numeric result buffer, explicit ownership and callback/reentry/range replacement guards. This stage proves actualVM ordering through captured numeric producers; selected native font/GDI/source/55C/font-style/save producer joining remains required before production. Test actualVM success/error/formatter callback mutation/outputbytes/read order/progress/raw185/legacy/resource/RNG invariants, current Unity and existing source/GPU/save regressions.

### Historical C3 actual204/205 command sequencing261 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical204/205 can now use explicitly prepared same-VM/same-source-table text producer.204 progress9 thenY/X/string/slot;205 progress13 thenX/flags/width/value→formatter→Y/slot→draw. Formatter callbacks can mutate late global operands; late failures preserve preceding formatter effects. Reusable32-byte numeric result; malformed output, wrong owner/rebind/reentry and unknown font/source/extent gate. No legacy text metadata fallback. Captured callback adapters prove command order, not actual selected font/GPU text producer integration.

Two .NET/current Unity PASS12,174 actualVM checks, including28 new text success/operand/formatter/output/owner/error/state cases. Current physical/GDI/GPU glyph/finite/full queue/composition/native save203/prefix regressions pass. Initial overly broad signature edit narrowed; retained failed build. Raw185/legacy text metadata/resource/RNG preserved; protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS acceptance yet.

Next: join actual prepared ANSI font/extent/plain/55C writers and nativeB610 to204/205, recover script font/aspect/substitution, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped261 actualVM order/.NET/current Unity/physical/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextCommands261Acceptance.json.



## C3 prepared native plain-text/source producer262 — plan before implementation

Join actual204/205 through261 to same-VM/source-table/writer/private physical source,259 selected ANSI GDI glyphs,260 formatter and258 nativeB610 lock/unlock. Recovered domain: explicit captured313D0=0/55C=0/display32/font548/35584/profile and313E8space advance, blank-extent config0. Selected primary size/face/weight must match captured rawLOGFONTA; changed/unprepared profile gates without legacy/GDI fallback. Font color may use current proven primaryCOLORREF. Script strings prepared outside active draw; numeric bytes parse native single/double-byte grouping directly and use complete precomputed glyph cache.

Preserve missing source/empty Cstring outer no-op before35598clear; nonempty normal source clears35598 before metrics/draw. Mode0 baselineY+selected tmAscent, signed glyph advancement, native space/control handling and retained sourcebounds; same source lock spans entire string, unlock once. Complete preflight before GPU writes is cache-miss safety, not recovered native GDI-error policy. Font/aspect/55C rebuild producers, blank-extent mode1, missing texture/device/error/save/full prefix remain gated. Test actualVM direct/numeric→GDI→B610→privateGPU→canonical range frames against independent x86-composed byte oracle, empty/missing/profile/ownership/error guards, authoredresource/raw185/legacy/RNG preservation, warm timing/no GDI/upload/grid work and current Unity/save regressions.

### Historical C3 prepared plain text/source producer262 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual204/205 can now join same-VM/source-table/private physical writer, selected ANSI GDI glyph cache, native numeric formatter and whole-stringB610 lock/unlock. Required explicit captured domain:313D0=0/55C=0/blank-extent config0/display32/font548/35584/profile/313E8space advance. Native single/double-byte parsing, controls/spaces, signed advance, baselineY+ascent, primaryCOLORREF and source clipping preserved. Missing source/empty Cstring skip35598 clear; nonempty normal source clears before metric/helper. Complete cache preflight avoids active GDI fallback. Font/style rebuild epoch changes gate even when logical values restored; profile reconstruction remains required.

Two .NET/current Unity PASS48 actualVM direct/numeric/mono/gray4/gray8 cases/196,608 exact source pixels/48 complete canonical range frames versus independent Python composition of verified x86 GDI packets.128 warm formatter→font→whole-run lock/glyph/unlock/range frames: Unity p950.0453ms/max0.1187ms, zero allocation/GDI/upload/grid work. Missing/empty/unprepared/profile/aspect/owner guards plus legacy metadata/RNG preservation covered. Existing12,174 VM/physical/finite/full queue/composition/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Captured profile proof does not close native script font/aspect/55C/extent-mode1/new-content save/factory/video/full gameplay60FPS acceptance.

Next: actual native selected font/style/aspect/reference metrics and configured text extents,55C decoration/movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped262 actualVM/font/B610/GPU/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativePlainText262Acceptance.json.



## C3 native GDI reference metrics/extents263 — plan before implementation

Fresh4FE00/4FF60/51340/51910 queries GetGlyphOutlineA(format0) geometry against selected/native reference-font profile; this is distinct from bitmap-format1/5/6 metrics.404DA0 creates packed single/double-byte ANSI string, optionally selects31438, queries GetTextExtentPoint32A, then restores prior selection. Native font/style/aspect and extent-mode1 cannot infer these results from legacy width/defaultface or bitmap gmCellIncX.

Extend immutable explicit selected-font preparation with separately keyed format0 metric packets and cached ANSI text extentSIZE. Query/create/select outside active use only; no format0 bitmap fabricated. Owned x86 compares56-byteTEXTMETRICA/20-byteGGO0metric/8-byteSIZE and deterministic two repeats across raw60-byte profiles/numeric/space/reference glyph8C83. Existing1/5/6cache outputs remain byte-identical and active miss still gates. Preparation preserves callerprofile, allhandles restored/deleted; existing Unity/GPU/text/VM/save regressions required. Actual native reference face/catalog/aspect-selected profile reconstruction remains separate; these explicit raw GDI facts enable those producers rather than inventing them.

### Historical C3 native GDI reference metrics/extents263 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Selected ANSI font preparation now separately caches GGO_METRICS0/20-byte geometry and packed-character GetTextExtentPoint32A/8-byteSIZE, including spaces and reference character8C83. No bitmap fabricated; metrics-only packet rejects bitmap stride. Existing1/5/6glyph bytes unchanged. Explicit native reference/default/catalog/aspect-selected profiles remain required; bitmap advance/legacy defaultface cannot replace actual extents.

Owned x86 two identical repeats/two .NET/current Unity PASS12 raw profiles/216 metric packets/6,720 bytes.128 warmed metric/extent reads: Unity p950.0001ms/max0.0021ms, zero allocation/GDI calls. Full current actual204/205/GPU/GDI/native glyph/physical/finite/queue/composition/12,174 VM/save203/prefix regressions pass. Initial GGO_METRICS return-zero assumption corrected: actual success28 is metrics-only, only GDI_ERROR indicates failure per Microsoft API contract. Failures retained. Protected originals/saves/player/backend unchanged. No native-video/full gameplay60FPS/new-producer save acceptance yet.

Next: join configured blank extents, actual native font/style/reference/catalog/aspect state and55C decoration, movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped263 reference metrics/extents/x86/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontMetrics263Acceptance.json.



## C3 native configured blank extents264 — plan before implementation

407260/45E4E0 configset_BlankExtentMode==1 uses404DA0actual ANSI extents, not313E8default. Mode0current selected primaryfont is used; aspectnonzero temporarily selects reference31438 and remains a separate producer. Numeric half-width10000extent=2*ANSI20width with nativewrap; full-width uses8140width. Plain blank/control uses actual packed character extent, including09/7F rather than replacing every control with20. NativeFont264ControlStudy proves numeric09 GGO0/extent preparation succeeds across12 profiles.

Enable explicit mode0/config1 prepared producer with required extent cache; retain config0 arithmetic/output, exact native character classification, epoch/B610/source guards. Independent x86/owned GDI packets plus Python full string/formatter/composition oracle must cover numeric alignment, half/full spaces, control09, zero/missing/empty/profile guards and every GPU/source/frame pixel. No active GDI/alloc/upload/grid work; current Unity/save/timing regressions. Native reference/aspect-selected font0x31438/catalog/style/55C/movie/factory/new-content save/video/gameplay remains required.

### Historical C3 configured native blank extents264 — 2026-10-06

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Actual204/205 captured mode0 now supports config==1 ANSI20/8140 spacing and exact numeric half-width2*20/full-width8140 alignment. Other config values retain native raw-height/default313E8 arithmetic. GDI preparation reproduces404DA0 terminated three-byte buffer/strlen. Font/GDI bitmap bytes remain unchanged. Configured control09/other unproven controls gate before active source/B610/35598 writes: owned native runs themselves vary, even with native termination; no guessed tab width or alternate API substituted. Initial two equal control repeats were insufficient and superseded by eight-run failure evidence.

Two .NET/current Unity PASS48 configured cases/196,608 exact source pixels/48 complete canonical frames, plus unchanged48 default cases.128 warm configured format/font/lock/glyph/unlock/compose frames: Unity p950.0634ms/max0.1338ms, zero allocation/GDI/upload/grid work. Current GDI/numeric/physical/finite/queue/composition/12,174 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped captured-profile proof does not close actual native font/reference/catalog/aspect/55C/control policy/source-content save/factory/video/full gameplay60FPS acceptance.

Next: recover actual native font/style/reference/catalog/aspect and55C decoration, movie/source-copy producers and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped264 normal-space/numeric/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeBlankExtent264Acceptance.json.


## C3 native displaced text effect265 — plan before implementation, 2026-10-07

Original460250@460A44–460B59 effect1 composites each glyph using secondary554 at(x+568,baseline+56C), then primary550 at original origin, before advancing once. Same bitmap/metrics/bounds/native32-bit kernel and whole-stringB610 lock; no Unity Label shadow/approximation. Extend captured mode0 producer to proven55C1 alongside0; retain epoch ownership and gate2/3 until their full native arithmetic is recovered. Authored1A4 offsets remain signed/wrapping current state. Independent Python composition of owned x86 GDI bitmaps must compare every pixel/frame for mono/gray4/gray8, zero/positive/negative/clipped/wrapped offsets, spaces/numeric and both default/configured spacing. Immediate warm path allocation/GDI/upload/grid-free. Full current Unity/VM/save regressions; no production/factory/video/gameplay acceptance inferred.

Sources reviewed: native-config2-glyph/window00460A44 and original1A4 handler41D5B0 (offsets14EA0/14EA4=14938+568/56C), native78 font refresh; effectiveBTL/Readable ENG_Patched BTL and patchedFIELD source identities unchanged. OpenMaid vm-map1A4 corroborates displaced effect but prequel564/568 differs; use our native568/56C. Unknown story text/images not viewed. Font/script/aspect/save serialization still separate.

## C3 native effect-offset command266 — plan before implementation, 2026-10-07

265 re-audit found legacy1A4 reads X/Y without native progress. Original41D5B0 publishes5, reads operand2(Y) thenoperand1(X), writes568/56C only after both succeed; no font rebuild, draw, allocation, record creation or RNG. Canonical registry-attached route must preserve that order/failure behavior; accepted legacy route stays separate. Actual VM must cover literals/globals/wrapped signed offsets, first/second invalid operand precedence, bad arity progress policy, unchanged offsets/count on read errors, no source/record/RNG mutation. Re-run actual205/displaced/GPU/current Unity/save regressions. This does not close native style/font rebuild or production presentation.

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


## C3 native55C2 repeated transformed glyph267 — plan before implementation, 2026-10-07

460B5E–460B88 effect2 draws original primary550 glyph, then same-metric primary550 glyph using separate cachedDC8 bitmap. Source460820–460840 constructs every DC8 byte using SAR DL,2 (signed-byte arithmetic shift, including mono high bits); logical SHR or opacity approximation is wrong. Prepare immutable transformed bytes with selected font packet outside active draw; retain one advance/full-stringB610/bounds. Mode0/1 unchanged,3 still gated. Independent Python composition must compare every actual204/205/privateGPU/canonical-frame pixel in both spacing modes, all mono/gray4/gray8 packets, overlap/hiddenRGB/alpha/bounds/string/numeric cases. No warm allocation/GDI/upload/grid. Current VM/Unity/save/timing regressions required; font/aspect/factory/fullprefix/video/gameplay remain gated.

### Historical C3 native repeated glyph effect267 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 now accepts proven55C2: original primary550 glyph then same-metric primary glyph using separate prepared DC8 bitmap, followed by one advance. Every transformed byte uses native SAR signed-byte shift2, including mono sign bits/padding; no opacity approximation. Preparation only; no active bitmap allocation.0/1 unchanged;3/invalid selectors and changed epoch remain gated.

Two .NET/current Unity PASS96 repeated default/configured cases/393,216 exact pixels/96 full canonical frames, plus existing768 displaced cases/3,145,728 pixels and96 plain cases.128 warm repeated runs: Unity default p950.0414ms/max0.1966ms; configured p950.0406ms/max0.1039ms; zero allocation/GDI/upload/grid. Current native GDI/display metadata, numeric, physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Full native font/aspect/prefix/new-content save/factory/video/fullgameplay60FPS acceptance remains open.

Next: native55C3 angular offset/rounding/cache, actual font/reference/catalog/aspect, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped267 actualVM/source/frame/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextRepeat267Acceptance.json.


## C3 native55C3 angular preparation268 — plan before implementation, 2026-10-07

Review actual460A8C–460B38/45DEC0 instruction arithmetic before adding55C3. Constants are360float/360double/8double;45DEC0 FMUL double57CC70=180, FDIV double57D2A8=pi, then native cosine/sine helpers and signed integer radii; do not substitute conventional degree→radian conversion. Native stored single angle/step accumulation and signed half-away then truncation must match owned x86 instruction oracle; retained repeated offsets/order matter for blended pixels. Unknown exceptional radii/timing/FP policy remain gates. Prepare complete required offset pairs outside active draw, no per-frame trig/alloc/GDI/upload/grid. Cross-validate numeric offset sequences before joining text/GPU, then exact all source/frame pixels plus current Unity/VM/save/performance. Native style/aspect/font/factory/fullprefix/video/gameplay still separate.

268 trig-core correction before implementation: native59650→5667F0→56680E is sine (tiny branch returns argument);59520→566640→56665E is cosine (tiny branch1-abs(argument)). Therefore45DEC0 uses X=sin(arg)*568, Y=cos(arg)*56C, arg=single24(angle*180/pi), with native half-away/truncation. Older OpenMaid degree/cos-first descriptions cannot replace this revision. Transcribe actual bounded SSE2 CRT polynomial/table operations and exact numeric constant tables; no Math.Sin/Math.Cos approximation or original executable/code execution. Own x86 instruction-semantic oracle plus independent Python/managed comparisons must establish every offset/argument/step word before text integration. Limit preparation to explicit finite radii and24-bit policy; exceptional/53-bit domains remain gated.

### Historical C3 native angular offset preparation268 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered460A8C/45DEC0 under explicit single24/nearest: ordered angle[0,360) accumulation,360/(stored sqrt(sum568+56C)*8) step; actual argument=single24(angle*180/pi), X=sine(argument)*568, Y=cosine(argument)*56C, signed half-away/store/truncate. Exact bounded native SSE2 polynomial/table operations transcribed from56680E/56665E; no conventional trig/degree conversion. Rational rounding prevents double rounding; repeats/order retained. Sum0 gives one sample; negative sum/abs radius>4096/53-bit policy remain gates. Immutable offsets prepared outside active draws; no text/GPU integration yet.

Owned x86 two identical repeats/independent rational24+decimal sqrt+original SSE2 instruction interpreter/two .NET/current Unity PASS512 radius pairs/20,213 ordered offsets/657,060 exact bytes/83,418 checks.128 warm offset reads: Unity p950.0001ms/max0.002ms, zero allocation/trig/GDI. Current effects0-2/source/frame/GDI/numeric/physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Original code never loaded/executed; numeric tables read only. Protected originals/saves/player/backend unchanged. Earlier cosine-first/conventional-angle descriptions superseded by native instruction evidence.

Next: join prepared55C3 ordered secondary glyph samples then primary to actual204/205/B610/GPU; actual font/reference/catalog/aspect, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped268 numeric preparation/x86/interpreter/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Acceptance.json.


## C3 native55C3 glyph integration269 — plan before implementation, 2026-10-07

Join verified268 ordered immutable offset cache to captured mode0/55C3 producer. Required current568/56C pair prepared outside drawing; changed unprepared pair gates beforeB610/content/35598 mutation. Each glyph composites secondary554 for every native sample in order (keep duplicates), then primary550 once, then advances once. Same selected GDI bitmap/metrics/bounds/full-string lock. Independent Python composition using verified x86268 integer sequence and259GDI bytes must match all source/frame pixels: eight zero/positive/signed/degenerate pairs, mono/gray4/gray8, text/numeric/blank spacing modes, alpha/hiddenRGB/overlap/clipping. Warm whole draw/range path no trig/alloc/GDI/upload/grid and within16.67ms; existing state/save/VM/Unity regressions required. Explicit partial mode0 profile remains; actual native font/aspect/fullprefix/source-content save/factory/video/gameplay separate.

### Historical C3 native angular glyph integration269 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 now supports proven55C3: each selected glyph writes secondary554 at every immutable native angular offset in original order, including duplicates, then primary550 once and advances once. Radius pairs explicitly prepared before active draws; actual1A4 selects cached pair. Missing pair gates before35598/B610/source writes. Native trig/rounding268 unchanged; no active trig/GDI/bitmap allocation.

Two .NET/current Unity PASS768 angular default/configured cases/3,145,728 exact source pixels/768 complete canonical frames. All effects0-3 total1,728 cases/7,077,888 pixels/complete frames.128 warm angular runs: Unity default p950.0454ms/max0.0797ms; configured p950.0467ms/max0.0534ms; zero allocation/GDI/upload/grid. Numeric512 radius pairs/20,213 offsets and current font/physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped captured-profile proof does not close actual native selected-font producer, source-content save, authentic prefix, factory, video or full gameplay60FPS.

Next: actual native font rebuild/bootstrap/reference/catalog/aspect and style opcode sequencing; movie/source-copy and authentic prefix. Native076/077 both call52320 after color assignment: color-only epoch bypass would miss font/metrics/storage transitions. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped269 actualVM/source/frame/.NET/current Unity/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextEllipse269Acceptance.json.


### Planned C3 native font command sequencing270 — 2026-10-07

Review before implementation: native075/076/077/078/2BD/2DB all publish progress3, read operand1, then mutate selected text/font state before invoking163D0 or52320. Color assignment swaps low RGB24 into COLORREF;2BD writes primary weight and35594 only, not the rotated font directly.2DB writes313D0.75's raw LOGFONT/aspect mutation belongs to its owned font worker. OpenMaid SYS4433 docs/opcodes corroborate2DB but SYS4422 sizes/offsets are not authority; readable/effective font call sites will be audited numerically without exposing strings.

Implementation270: add separately owned prepared font-command interface and canonical dispatch for these six opcodes; preserve preceding logical state when rebuild declines/fails. Reject absent/foreign owner and callback rebind/reentry; keep legacy route unchanged without canonical registry. Captured physical font/effect tests initialize explicit captured profiles directly instead of silently executing an unimplemented rebuild. No color-only epoch bypass. No claim of actual52320/font/bootstrap/catalog/aspect production recovery from callback tests.

Agent gates: actual VM success/progress/invalid-read/bad-arity/late failure/signed globals/repeated values/ownership/reentry, raw185/legacy draw/RNG unchanged; two .NET plus current Unity existing physical source/frame/finite/save203/prefix gates. Then recover actual mode0 raw font records and prepared rebuild state before authentic prefix/factory installation. C3 OPEN; C4 gated; no mandatory user test yet.

### Historical C3 native font command sequencing270 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical075/076/077/078/2BD/2DB now dispatch only through a same-VM/source-table prepared font worker: progress3, operand1 read, logical assignment, then size163D0 or rebuild52320 callback. RGB low24 swaps to COLORREF; signed aspect313D0 retained; any nonzero bold means700. Repeated values still rebuild. Unprepared/throwing callback preserves preceding state; absent/foreign owner cannot fall through to legacy style. Callback owner rebind and cross font/text reentry guarded. Captured physical profiles now explicitly initialized; callback proof does not claim actual raw font/GDI/bootstrap/catalog/aspect recovery. Captured mode0 additionally rejects changed/restored313D0 epoch before source writes.

Two .NET/current Unity PASS111 new six-opcode sequencing checks/12,292 rawVM checks; all1,728 effect0-3 cases/7,077,888 exact source pixels/complete frames, current GDI/angular/physical/finite/queue/composition/save203/prefix regressions pass. Warm angular Unity p950.0451ms/max0.0593ms, zero allocation/GDI/upload/grid. Effective BTL/FIELD font sites independently match immutable Readable BIN copies; SYS4433 OpenMaid confirms2DB but revision-local native assembly remains authority. Protected originals/saves/player/backend unchanged. No new-producer save/full native prefix/video/full gameplay60FPS acceptance.

Next: actual native mode0 raw LOGFONTA/reference/scaled font rebuild and prepared profile ownership; then catalog/aspect1/2, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped270 actualVM sequencing/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCommands270Acceptance.json.


### Planned C3 native mode0 raw font layout271 — 2026-10-07

Review before implementation:163D0 mode0 writes both negated heights and negative truncated half-widths;52320 always restores both heights from313D4 but retains widths.2BD primary weight does not directly overwrite rotated weight.44FE00 constructs reference LOGFONTA from native0057D0D4, requested size/half-width and primary weight, zero orientation/quality and DEFAULT_CHARSET1.52320 copies primary to scaled font; nonzero sourceB61C skips scaling. Otherwise native PC24 computes trunc(height*355E4 + double0.5), truncated half-width, then optional display AspectMode1 width rescale via width/355E4*355E0. Primary/rotated glyph allocation byte counts use different signed-divide formulas. No transferred prequel odd/32/33-size adjustment.

271 scope: immutable prepared four raw60-byte records and exact numeric fields/storage sizes for explicit nonempty/nonvertical mode0 captures, optional163D0 size mutation, bounded signed sizes and scales, explicit single24 only. Original resource handles, GDI metrics/selection and cache retirement remain subsequent owned-producer work. Unknown/@ face, aspect1/2, exceptional scaling and53-bit policy gate. Original code never loaded/executed.

Agent gates: owned reconstructed x86 x87 native instruction semantics versus independent rational24 Python oracle, two identical repeats/two .NET/current Unity; compare every record byte, widths/heights/reference weight/native35588/8C/90 and allocation formulas. Preparation outside active gameplay; prepared immutable reads no allocation/GDI. Existing actualVM/source/frame/save203/prefix gates retained. Then join prepared profiles to actual mode0 font-command rebuild ownership. C3 OPEN; C4 gated.

### Historical C3 native mode0 raw font layout271 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered163D0/52320 mode0 arithmetic now prepares immutable primary/rotated/reference/scaled60-byte records, native35588/8C/90 and exact distinct glyph-storage sizes. Size setter resets both signed half-widths; rebuild retains widths and restores heights. Primary bold does not overwrite rotated weight. Native reference face0057D0D4 and double0.5 verified read-only. Nonzero sourceB61C bypasses scaling; sourceB61C0 uses explicit single24/truncation and optional AspectMode1 width correction. No transferred prequel odd/32/33-size adjustment. Vertical/empty face, aspect1/2, exceptional scaling and53-bit policy remain explicit gates. GDI handles/metrics/cache retirement and actual command-worker ownership are subsequent recovery, not claimed by numeric snapshots.

Owned x86 two identical repeats/independent rational24/two .NET/current Unity PASS512 cases/133,124 exact packet bytes/126,472 checks. Every raw record byte and storage/native field compared; prepared snapshots detached from input/copy mutation.128 warm reads Unity p950.0002ms/max0.0021ms, zero allocation/GDI. Existing six font command/12,292 rawVM checks and1,728 physical effect cases/7,077,888 pixels/complete frames, finite/queue/composition/GDI/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped font-record preparation does not close authentic font bootstrap/ownership/aspect, new-content save, prefix, video or full gameplay60FPS.

Next: recover52320 GDI selection/retirement and actual prepared font-command rebuild ownership, then catalog/aspect1/2, movie/source-copy and authentic prefix. Native rotated metrics query occurs after creating but before selecting the new rotated font; preserve actual selected-object ownership rather than assuming new rotated metrics. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped271 raw font/x86/independent/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontLayout271Acceptance.json.


### Planned C3 native52320 selected-font ownership272 — 2026-10-07

Review before implementation:44FE00 captures current font, optionally selects444/deletes previous reference, creates/selects reference font, queriesTEXTMETRICA/GGO_METRICS8C83, then restores captured current.52320 optionally selects444/deletes previous rotated; next SelectObject uses the old/null/deleted18DDC before CreateFontIndirectA replaces it. GetTextMetrics follows creation with no new-font selection, then restores the failed selection result. Thus first/nonfirst rotated metrics may describe different selected owners. End restores444/deletes current43C, deletes scaled44C, creates current/scaled, selects new current and publishes previous444. No assumption that rotated metrics describe the newly created font.

272 scope: reproduce this exact bounded GDI preparation order with explicit previous primary/rotated/reference/scaled captures and verified271 next records. Capture stock/previous-current/reference/observed-rotated/final-current and independent diagnostic new-rotated/scaled metrics plus reference GGO20. Normalize selected-owner/return flags rather than comparing physical HANDLE values. Original executable/code never loaded/executed. Use temporary thread DPI-unaware preparation/restoration, no global/window changes. Prepared result immutable; all GDI outside active gameplay. Complete native null/failure/font-catalog/aspect/bootstrap/save policies remain later gates.

Agent gates: two owned x86 repeats and same-session managed/Unity exact56-byte metric packets/20-byte geometry/selection/retirement flags over96 combinations; previous-owner flags and distinct font sizes prove absent-versus-existing rotated selection. Current existing rawVM/source/frame/font/layout/save203/prefix regressions retained. Then integrate prepared native font-command state transitions with real204/205 writer; C3 OPEN/C4 gated/no mandatory user test yet.

### Historical C3 native selected-font GDI ownership272 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered bounded44FE00/52320 GDI preparation now preserves preceding primary/rotated/reference/scaled owners, reference query/restoration, old rotated deletion followed by failed old/null selection, unselected new rotated creation, and final current/scaled replacement. Native rotated metrics query describes stock font when old rotated exists, otherwise preceding selected primary/stock; it does not describe the newly created rotated font. Stock444 owner retained. Immutable result stores exact seven56-byte diagnostic/selected metric packets, reference GGO20 and eight normalized ownership/return observations; no physical HANDLE value comparison. GDI preparation only, temporary DPI-unaware thread context/restored caller, no global/window change. Actual active font-command state integration, defaults/catalog/aspect/failure/save policy remain subsequent gates.

Owned x86 two identical repeats/two .NET/current Unity PASS96 owner/profile combinations/42,628 exact bytes/43,585 checks; verified271 next raw profiles and every metric/geometry/selection byte.3,648 GDI calls confined to preparation.128 warm reads Unity p950.0003ms/max0.0021ms; zero active GDI/allocation. Fresh owned x86 per Unity session verifies all semantic bytes against immutable accepted captures; only tmDigitizedAspectX/Y device metadata may change, and current raw packets compare exactly. Existing1,728 physical effect cases/7,077,888 source pixels/complete frames, rawVM12,292, numeric/rawfont/finite/queue/composition/save203/prefix regressions pass. First Unity run failed asset import because two new GUIDs had33 characters; fixed32-character GUIDs, failed evidence retained. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: actual font-command/prepared selected-font state integration and native bootstrap/catalog/aspect1/2; movie/source-copy and authentic prefix. New native catalog evidence458040/455010 and constructor588D0 retained for next review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped272 native GDI ownership/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontRebuild272Acceptance.json.


### Planned C3 native font-family catalog preparation273 — 2026-10-07

Review before implementation:458040 clears313C0/C4, EnumFontFamiliesExA query charset128/outprecision8;455010 accepts fontType!=1/charset128, discards only leading@, copies exact ANSI face and LOGFONT byte27 pitch/family without sorting/dedup. Blocked names remove exact matches in order.313BC0 additionally removes native IPA proportional special names0057D124/0057D118 and entries with pitch bit0 clear. Remaining fonts created at height-64,width-32,weight0,charset1 and queried for each configured packed CP932 required glyph; any glyph with both dimensions<2 removes family. Restore444/delete font each iteration.423A50 ignores exactly one leading@, compares exact length/bytes, returns first index or-1. Native constructors default313BC0 and empty glyph vector, but actual caller overrides/config lists still require recovery.

273 scope: explicit captured preceding selected primary/stock, allow-proportional value, blocked family byte lists and required glyphs; exact immutable family order/pitch and allocation-free ANSI lookup. Owned synthetic configuration combinations only; no claim actual startup settings/default face population or generic2DC/2DD/2DE VM integration. Empty-on-entry and GDI failure policy gate rather than imitating unknown native vector-failure state. GDI only in preparation; temporary thread DPI context restored. Original files/code/process untouched.

Agent gates: two owned x86 repeats/two .NET/current Unity compare every ordered family byte/pitch/end-selection flag over32 configurations. Independently test first-index, one-leading@, case/length mismatch, immutability and prepared lookup no allocation/GDI. Retain current raw font/VM/pixel/frame/save203/prefix gates. Then actual startup configuration and prepared font state transitions/aspect1/2. C3 OPEN/C4 gated/no mandatory user test yet.

273 review correction: immutable native constants0057D118/0057D124 are IPA P family names (9/13 ANSI bytes), not MS P families. Exact metadata hex retained; do not transfer a familiar-family assumption. Callback exclusion constant0057D14C is byte40 (@).

### Historical C3 native font-family catalog273 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered458040/455010/423A50 preparation now enumerates charset128/outprecision8, accepts non-raster matching charset, excludes leading@, retains exact order/duplicates/ANSI names and LOGFONT pitch byte. Explicit blocked names, native313BC proportional policy and packed required-glyph threshold prune in native order. Native special constants are IPA P family names (9/13 ANSI bytes), not assumed MS names. Prepared lookup compares exact bytes/length and ignores exactly one leading@; empty count/lookup return-1. Canonical names/pitch metadata captured, not original string-vector RAM/physical pointers. Native empty-before-enumeration/glyph-pass and GDI-failure policy remain gated. Actual startup configuration/defaults/2DC-2DE VM/font state/aspect/save integration remain subsequent recovery.

Owned x86 two identical repeats/two .NET/current Unity PASS32 configurations/928 ordered family packets/33,668 exact bytes/35,410 checks.9,168 GDI calls confined to preparation; caller thread DPI restored.128 warm lookup runs Unity p950.0001ms/max0.0023ms, zero allocation/active GDI. Fresh native Unity-session captures match every accepted semantic byte. First managed test incorrectly assumed shortening a name cannot match another family; corrected bounded-length assertion, failed evidence retained. Existing1,728 physical effect cases/7,077,888 pixels/complete frames, rawVM12,292/font/layout/ownership/angular/finite/queue/composition/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. No full authentic font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: canonical2DC/2DD/2DE sequencing over prepared native catalog, actual startup catalog/default/raw selected-font state/aspect1/2 integration; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped273 native catalog/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Acceptance.json.


### Planned C3 canonical native font catalog commands274 — 2026-10-07

Review before implementation: native2DC42BA80 publishes3, counts signed32-byte family span, maps empty to-1, then integer-writes operand1.2DD42D880 publishes5, reads signed index2, copies selected name or empty, then resolves/writes string destination1.2DE42BAC0 publishes5, reads name2, calls423A50 exact ANSI/one-leading@ first-index lookup, then integer-writes destination1. Legacy FontCatalog/FindFontIndex is case-insensitive and lacks full native progress; canonical registry must not fall through to it. OpenMaid SYS4433 font-query notes agree; native assembly authoritative.

274 scope: same-VM/source-table prepared catalog-command interface plus concrete273 adapter with immutable decoded names and precomputed exact ANSI query results. Validate lossless CP932 roundtrip at preparation; prepare allowed query strings outside active gameplay; missing query gates before destination write, no active encode/GDI/fallback. Actual2DC/2DD/2DE argument/progress/read-before-write/error/empty/boundary/ownership/repeated/reentry checks under actualVM; concrete adapter separately compares real273 catalogs. Legacy route untouched without canonical registry. No claim actual startup catalogue/profile/default/aspect/font-rebuild/factory/save integration.

Agent gates: numeric effective/readable SYSTEM4/CHECKCONFIG/SELFONT font query sites plus current BTL/FIELD version identity; two .NET/current Unity actualVM/captured adapter and real catalog adapter; exact current source/frame/font/GDI/save203/prefix regressions. Then selected-font state/actual startup configuration/aspect1/2. C3 OPEN/C4 gated; no mandatory user test ready.

### Historical C3 canonical native font catalog commands274 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical2DC/2DD/2DE now use same-VM/source-table prepared catalog owner. Native progress3/5, count empty-minus1, index-read/name-copy-before-destination and query-read/lookup-before-destination ordering retained. Missing prepared query gates before destination; callback exceptions release ownership guards. No legacy case-insensitive fallback. Concrete273 adapter retains lossless CP932 names, first matching duplicate and exactly one leading@; query encoding occurs only during preparation. Foreign/rebinding/reentrant workers rejected. Actual startup configuration/default selected-font/aspect/save integration remains open.

Two .NET/current Unity PASS74 new three-opcode checks; raw VM12,366. Concrete adapter plus owned x86 repeated catalog PASS32 configurations/928 ordered families/33,668 bytes/37,394 checks.128 warm catalog+adapter calls allocate zero/call no GDI; current Unity timings recorded in acceptance. Effective SYSTEM4/CHECKCONFIG/SELFONT numeric font sites match immutable Readable BIN revisions; census uses complete opcode ledger rather than incomplete runtime parser. Initial census/compile failures retained. All1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No authentic startup/font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native bootstrap/default raw font state, actual caller/catalog configuration and aspect1/2; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain. Historical workspace test labels explicitly demoted; current-only handoff rule retained.

Agent test: PASS scoped274 VM/native catalog adapter/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalogCommands274Acceptance.json.



### Planned C3 raw native font bootstrap275 — 2026-10-07

Review58C10 before implementation: before52320, primary60-byte record sets height-24/width-12, zero orientation/weight/styles/precision/pitch and charset1, then copies supplied ANSI face. Secondary copies primary, changes height-8/width-4 and face to native0057D0D4. Rotated primary copies primary, sets both angles2700 and face@supplied; rotated secondary copies secondary and sets angles2700 but retains ordinary MS Gothic face. Copy/string operations preserve bytes beyond terminating NUL; do not zero unspecified tails. Scalars564=6/313D4=24/355D8=8/colorsFFFFFF,0/558=0/effect55C=1/aspect313D0=0. This captures pre-rebuild records only; physical GDI/string vector/whole startup side effects are separate. Maximum30-byte nonempty face bounds both32-byte destinations; overlong/error policy remains gate.

Proof: known/synthetic ANSI faces and randomized preceding records, independent Python byte oracle plus owned x86 CRT copy/format reproduction and two .NET/current Unity. No original code executed or font names exposed. Source research includes274 effective/readable numeric startup font sites, original58C10/415A20/58F20 and OpenMaid SYS4433 documentation. Next actual caller/config/cache/aspect ownership rather than guessed defaults. C3 OPEN/C4 gated.

### Historical C3 native raw font bootstrap275 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10 pre-52320 boundary prepares exact primary/secondary/rotated-primary/rotated-secondary60-byte records and eight font/effect/aspect scalars. Primary-24/-12 and secondary-8/-4; both rotated angles2700. Only primary rotated face gets@; secondary rotated retains ordinary native MS Gothic face. Native copy/CRT string writes preserve bytes beyond NUL. Explicit prior record and bounded nonempty ANSI face required; unknown oversized/empty error policy gates. Pointer bindings/string vectors/GDI/whole startup side effects remain separate recovery.

Independent Python/native metadata, two owned x86 CRT repetitions/two .NET/current Unity PASS64 cases/17,412 exact bytes/18,116 checks.128 warm record reads zero allocation/GDI; timings in acceptance. Current catalog commands74/rawVM12,366; all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: selected-font/aspect1/2 helper ownership and prepared glyph/cache integration, actual caller/catalog configuration; movie/source-copy and authentic prefix. Native51340/51910/51B70/52080/4FF60 read-only evidence retained; never assume aspect1 means unchanged mode0 glyphs. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped275 native raw bootstrap/x86/Python/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontBootstrap275Acceptance.json.



### Planned C3 native aspect helper preparation276 — 2026-10-07

Review51340/51910/4FF60/51B70: mode1 first obtains native MS Gothic reference TM/8C83 geometry, then width0 selected-family TM/GGO, resets requested height and adjusts width by exact native branch/catalog pitch/IPA P exception. ASCII proportional adjustment has reference-height PC24 division/multiply and caller-reference bbox clipping; fullwidth selects caller bbox or actual bbox divided by signed advance. Fallback copies initial geometry before optional ASCII width adjustment. Mode2 skips all GDI for absent/fixed family and writes positive trunc(size/2) width while retaining height/geometry; proportional family measures width0 font, optionally adjusts height using global313D4 (not always local size), updates31424 and optional geometry only in tall branch. Preserve these surprising distinctions. All selected objects restored, temporary fonts retired, caller DPI restored.

276 bounded setup snapshot: explicit prior raw font/global size/local size/native aspect/captured catalog index+pitch/caller reference bbox/output-GM presence and prior geometry. Gate zero denominators/absent mode1 ASCII fatal vector policy and unsupported precision/domain. Native x86 PC24 instruction transcription independently compares C# prepared raw/GDI/geometry/branch packets; warm reads zero GDI/allocation. Actual catalog lookup/bootstrap/live glyph cache/command/save factory remains separate; no approximated rendering or mandatory user build. C3 OPEN/C4 gated.

### Historical C3 native aspect font helpers276 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered51340/51910/4FF60 bounded preparation preserves native mode1 reference/selected-family TM/GGO, pitch/IPA P exceptions, ASCII/fullwidth width calibration and PC24 arithmetic. Mode2 absent/fixed-family fallback writes positive half width while retaining height/output geometry and calls no GDI. Mode2 tall branch uses global requested313D4, updates31424 and optional geometry; short branch preserves geometry. Mode1 fallback copies original geometry before optional ASCII calibration. Explicit captured catalog flags/prior geometry/reference bbox required. Missing mode1 ASCII family reaches fatal vector policy; zero denominator/unbounded/unknown failures remain gates. Temporary font/DC ownership and caller DPI restored. Actual catalog/font/glyph cache/live producer integration remains required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/GDI/geometry/branch bytes/43,619 checks. Branch counts48 fallback/6 short/10 tall/32 proportional/32 fixed.1,713 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. First test caught missing short branch; known MS Gothic cases added and failed evidence retained. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. All1,728 effect cases/7,077,888 pixels, rawVM12,366/font/bootstrap/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native51B70 calibrated per-glyph cache/selected-font ownership and mode1 draw baseline/advance, concrete catalog/default/bootstrap integration; movie/source-copy and authentic prefix. Native renderer calibrates ASCII only when31478=0/nonzero313D0, uses reference ascent for mode1 and authored reference advances; do not substitute unchanged mode0 packets. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped276 native aspect helper/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontAspect276Acceptance.json.



### Planned C3 canonical selected-family command277 — 2026-10-07

Review1A5 handler42C530: publish3, read string operand1 with418FF0, call2C080. Worker validates exact installed family before any raw-font assignment, resets primary/rotated height and half widths, copies face/@face, calls52320, then updates historical face vectors (search starts index1; duplicate rules matter). VM dispatch must delegate complete selection to same font owner, never preassign logical face before worker validation and never fall through legacy SetFontFace. Unknown fatal-log/vector/invalid-face policy and actual raw worker remain gates.

277 scope: separate selection capability on prepared font-command owner; actualVM argument/progress/read/callback/order/cache-miss/ownership/fault/repeat/state/RNG checks. Six existing setters unchanged. Concrete global52080/52320 profile transitions/glyph-cache producer follows; no callback-only claim of native font selection/GDI/vector/factory completion. Native direct surface draw with35598=0 uses actual glyph advance even in aspect1/2; mode1 baseline uses reference ascent, unlike OpenMaid ADV layout’s reference-cell progression. Preserve separate routes. C3 OPEN/C4 gated.

### Historical C3 canonical font-family selection277 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1A5 now requires selection capability on same prepared font owner: progress3, string-read operand1, then2C080 worker callback. VM does not assign logical face before worker validates family; no legacy font fallback. Repeated/case/@/empty input reaches worker exactly, without claiming native acceptance of those synthetic inputs. Unprepared/fault/rebind/cross-owner behavior preserved; worker-owned partial changes retained on exception and active guard released. Actual2C080 raw font/rebuild/face-vector/error policy remains required.

Two .NET/current Unity PASS55 new opcode checks; rawVM12,421. Current bootstrap64/17,412bytes, aspect128/43,012bytes, catalog32/928families/33,668bytes, all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. Callback sequencing does not claim concrete selected-font producer/startup/GDI/vector/new-content save/factory/video/full gameplay60FPS acceptance.

Next: concrete global52080/52320 raw font transition and calibrated glyph/cache owner, sharing35598 and preserving native rebuild order/generations; actual native caller/catalog/default configuration then direct surface aspect baseline/advance. Direct surface35598=0 uses actual glyph advance in aspect1/2; ADV reference-cell layout is distinct. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped277 actualVM selection/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontSelection277Acceptance.json.



### Planned C3 global selected-font calibration278 — 2026-10-07

52080 differs from per-glyph helper: always queries local MS Gothic4FF60 reference first, then displayAspectMode0 can bypass calibration for absent/fixed non-IPA family, writing current record height/2 and returning reference GM. Otherwise mode1 dispatch51340 or mode2 dispatch51910 for8C83, and copies only adjusted height/width back into original record. Mode2 short/fixed branches leave caller outputGM unchanged; full raw record replacement would corrupt styles/face/tails. Keep explicit global313D4/local size/caller313D8 bbox distinct. Actual52320 also invokes52080 for scaled copy when sourceB61C0 and nonzero aspect, then display width correction; this second call can overwrite31424.

278 bounded setup global wrapper uses proven276 helper and exact captured flags, explicit prior raw/GM/caller bbox/weight/display config. Owned x86 native-instruction wrapper compares every output byte, standalone reference GDI and branch behavior; no GDI on warm route. Concrete catalog lookup and full primary/scaled/rotated transition producer follow. All protected state and current Unity regressions retained. C3 OPEN/C4 gated.

### Historical C3 native global font calibration278 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered52080 setup wrapper always queries4FF60 MS Gothic reference, then displayAspectMode0 bypasses calibration for absent/fixed non-IPA family: current height/2 width, newly measured reference GM. Other paths delegate51340/51910 for8C83, then copy only adjusted height/width into supplied record, preserving all styles/face/tails. Mode2 fixed/short helpers preserve caller geometry. Explicit global/local size, captured catalog flags and caller bbox retained. Actual native catalog/default/bootstrap/full52320/scaled transitions/live glyph-cache producer remain required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/reference/GDI/calibration bytes/50,978 checks;32 per-glyph fallback/6 short/10 tall/32 proportional/16 fixed/32 global bypass.2,790 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. Existing bootstrap/aspect/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/font/layout/GDI/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: full primary/scaled/rotated52320 profile transition and same prepared native font/glyph owner, concrete native catalog/default/bootstrap caller; direct surface aspect baseline/advance. Native original saved settings copy identifies known MS Mincho family, AspectMode0/UseAntiFont1/AntiFontLevel0; snapshot is reference evidence, not assumed current live preferences. Native415A20 reads set:UseProportionalFont and message:Font; preserve actual configuration source/ownership. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped278 native global calibration/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontGlobal278Acceptance.json.



### Planned C3 complete bounded native font layout279 — 2026-10-07

Compose52320 raw profile dependencies before VM producer: size setter resets both widths; rebuild restores primary/rotated heights but retains widths. Reference44FE00 uses primary weight. Nonzero313D0 calls verified52080 for primary; sourceB61C0 then scales the adjusted primary height with PC24/+0.5, zeros scaled width and calls52080 again using separately rounded positive(requested313D4*scaleY+0.5) local size while retaining global requested313D4 and original313D8 bbox. Second calibration may overwrite31424. DisplayAspectMode1 unequal scales correct scaled width after helper. Primary glyph-storage extent uses adjusted primary height; rotated storage uses requested/rotated height. Raw bold does not rewrite rotated weight. Keep complete referenceTM/GM/currentGM with four raw records/native35588/8C/90/storage sizes.

279 bounded immutable layout implements modes0/1/2 for explicit captured catalog flags/current raw profile, positive requested size and safe positive scaled calibration size, same precision policy. General GDI rebuild consumes typed layout interface; mode0 existing271 remains unchanged and separately tested. Owned x86 PC24 complete composition plus .NET/Unity byte equality is acceptance; setup GDI only, zero warm allocation/GDI. Real catalog/default/cache/selection vectors/shared35598/VM producer and new-state save remain next integration, not claimed here. C3 OPEN/C4 gated.


279 pre-test assembly correction:52320@45253B FILD313D4/FMUL355E4/FADD remaining0.5/truncate supplies second52080 local size. It is NOT negative rounded scaled height, nor derived from adjusted primary height. Even scale1 differs after negative+0.5/truncation. Corrected both C# and owned x86 oracle before validation.

### Historical C3 complete bounded native font layout279 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Bounded52320 setup now composes primary/rotated/reference/scaled raw records for native modes0/1/2, referenceTM/GM/current31424, native35588/8C/90 and distinct storage sizes. Nonzero aspect calibrates primary, then sourceB61C0 separately scales adjusted height and recalibrates scaled copy. Assembly confirms second local size is positive(requested313D4*scaleY+0.5)/truncation; it is NOT negated scaled height. Corrected both code/oracle before tests. DisplayAspectMode1 unequal scales correct width afterward. Primary storage follows adjusted height; rotated height/storage follow requested size. Native primary bold leaves rotated weight intact. Same typed layout now feeds proven GDI ownership272. Explicit captured catalog/raw configuration remains; actual live producer/startup/cache/save/factory remains required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/45,572 exact raw/native-field/reference/current-GM bytes/46,851 checks; modes44/44/40,64 scaled cases.4,246 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. Existing bootstrap/aspect/global/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/font/layout/GDI/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: exact selected-family/raw state/history vectors and prepared transition/glyph owner, concrete catalog/default/bootstrap caller and direct surface mode1 baseline/advance. Native42BF30 is resize and42BFF0 is push_back: initial face vectors contain two blanks then initial family; new family adds blank plus family after rebuild, with exact duplicate search from index1. Error/log sink policy under read-only review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped279 complete native layout/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCompleteLayout279Acceptance.json.



### Planned C3 exact font-family history280 — 2026-10-07

Native58C10 erases each1C-string vector,42BF30 resizes2 default-empty strings,42BFF0 pushes initial family/@family: count3, family index2. Native2C080 after52320 searches exact bytes starting index1; if absent resizescount+1 (blank) then pushes family, preserving new even cache indices. Primary and rotated histories independent; empty selected family can match primary blank while@ family adds to rotated history. No case folding or@ stripping in history lookup. Installed catalog423A50 lookup is separate.

Error chain034F0→4766D0→476650 invokes configured error callback, optionally writes error log through431C00, then returns. Missing installed family logs before assignments and continues native2C080; not intrinsically fatal. Unsupported GDI/vector/error-callback policy remains separate. Do not change native selection to mandatory reject solely because lookup is-1. Prepared cache miss remains explicit internal gate, not native family-validation semantics.

280 immutable history snapshots normalize variable native strings into length/32-byte metadata, never pretend to preserve STL physical pointer/capacity/RAM. Known/synthetic raw ANSI sequences; owned x86 std::vector resize+push versus C#, mutation detach, empty/case/prefix/duplicate/independent counts, warm no allocation. Preparation only; live transition owner and new-state save still required. All originals immutable. C3 OPEN/C4 gated.

### Historical C3 exact native font-family history280 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10/2C080 family history: resize2 creates two blank strings, then push initial face. Exact byte/length lookup starts at index1. New selection after rebuild resizes by one blank then pushes family; primary and rotated histories independent. Empty selections can diverge counts. Immutable prepared history nodes preserve blanks, repeated/case/@ names and detached prior states; no active allocation. Canonical string metadata is not STL RAM/pointers/capacity.

Static error chain034F0/4766D0/476650/431C00 logs unknown family then returns; negative catalog lookup does not inherently abort2C080 raw writes/rebuild/history. Callback may affect logging; do not invent fatal family-validation policy. Separate mode1 missing-family vector access remains unsupported. Original code never executed, original logs/settings untouched.

Two owned x86 repeats/two .NET/current Unity PASS32 sequences/288 snapshots/132,548 exact bytes/129,316 checks;121 asymmetric snapshots.128 warm reads Unity p950.0023ms/max0.0043ms, zero allocation/active GDI. Current font/bootstrap/aspect/global/full-layout/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live font-selection/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepared selected-family raw transition and shared font/glyph owner, concrete startup/catalog/default configuration and direct surface aspect baseline/advance. Preserve native raw assignment/rebuild/primary-history/logical-face/rotated-history order and retained raw tails. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped280 exact native history/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontHistory280Acceptance.json.



### Direct text advance281 planned correction — 2026-10-07

Native45E967 ordinary successful direct35598=0 glyph advances actual signed gmCellIncX in every aspect. Native460BE3 decorated successful direct glyph uses actual signed gmCellIncX only in mode0; aspects1/2 use signed313E8 divided2 for ASCII or1 for double-byte, +double0.5 then truncation. Blanks use configured extent when config1; otherwise same reference rounding. Earlier generalized direct-aspect actual-advance statement is superseded for decoration. Mode0 scoped existing pixels unchanged; new kernel remains uninstalled pending coherent glyph/font owner. Failed glyphs/scaled/ADV require distinct branches. Bounded original assembly exports281GlyphTailBounded/281PlainTailBounded; two failed export ranges retained, corrected to actual recovered body. Readable BIN SYSTEM4/CHECKCONFIG/SELFONT census274 retained; OpenMaid SYS4433 ADV reference metrics are distinct. Prove4096 numeric cases against owned x86 PC24 and independent rational arithmetic.

281 further full-head audit correction before acceptance: blank routes are distinct from failed-GGO routes. Ordinary45E76A uses configured extent or signed reference313E8/half integer division, no+0.5. Decorated460402 uses configured extent only for aspects<=1; otherwise requested313D4/half integer division (mode2 ignores config1). Previous281Verified2/Unity passed a wrongly generalized oracle; retained as rejected semantic scope, not acceptance. Corrected both independent rational/x86/C# kernel and added three explicit branch cases; new fresh evidence required.

### Historical C3 native direct text advance281 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native direct35598=0 advance distinguishes plain45E4E0 from decorated460250. Successful plain glyph always uses actual signed gmCellIncX; decorated mode0 does likewise, but decorated modes1/2 use reference313E8 divided2 for ASCII/1 for double-byte, +double0.5 then truncate. Blank paths differ: ordinary uses configured extent or signed reference integer half; decorated uses configured extent only for aspects<=1, otherwise requested313D4 integer half. Decorated mode2 ignores configured blank extent. No scaled/ADV/failed-GGO transfer. New kernel remains uninstalled pending coherent glyph/font owner.

Two owned x86 PC24 repeats/independent rational oracle/two .NET/current Unity PASS4,096 cases/16,388 output bytes/4,105 checks,1,026 plain/decorated split cases.128 warm full-kernel reads zero allocation/GDI; timings in acceptance. Full-head audit caught initial wrongly generalized blank oracle; earlier281Checked/Verified/Verified2/Unity evidence retained and rejected, superseded by281Corrected/CorrectedUnity. Existing rawVM12,421/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live glyph/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepare actual per-glyph51B70/base-font packets and shared font owner, respecting native decorated cache key/residency while ordinary renderer has no decorated cache. Native52320 recolor463080 does not clear glyph cache; do not invent rebuild invalidation. Concrete startup/catalog/default configuration and direct surface baseline remain required. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped281 direct advance/x86/rational/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectTextAdvance281Acceptance.json.



### Direct native glyph preparation282 planned — 2026-10-07

Prepare actual base-primary GGO or51B70 adjusted ASCII GGO at direct35598=0, preserving raw60/current31424/GM20/bitmap/SAR bytes. Native31478 disables calibration; fullwidth never calibrates. Ordinary renderer restores base and deletes preceding temporary before every next nonblank glyph, then optionally creates adjusted ASCII; decorated miss restores base after each calibrated query. Native wrapper44F8A0 selects reference ascent only for mode1, otherwise initial selected ascent; calibrated font ascent does not replace draw baseline. Ordinary has no decorated residency cache. Decorated cache hit bypasses51B70 and retains old packets;52320/463080 does not clear cache. Actual cache key/residency/shared owner still required, descriptor alone cannot install production factory. Explicit known-font/synthetic captured catalog flags, no unknown imagery shown. Independent owned x86 GDI packets128, modes0/1/2/formats1/5/6/MS Mincho included; warm reads no allocation/GDI. Native282CacheIdentity/GlyphKeys/DirectWrapper/RebuildCache evidence retained; existing effective Readable font census274/OpenMaid ADV distinction retained.

### Historical C3 native direct glyph preparation282 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared direct35598=0 uncached45E4E0 or decorated460250-miss query now composes actual51B70 ASCII calibration and GGO bitmap preparation. Native31478 disables calibration; fullwidth/mode0 use raw primary. Preserve exact raw60/current31424/GM20/bitmap and independent signed-SAR effect bitmap. Explicit catalog flags/known families include MS Mincho. Packet lookup has zero active allocation/GDI; no runtime font creation. Resident decorated cache hits must retain original packets and bypass calibration.

Native ordinary restores/deletes preceding temporary before every next nonblank glyph, then optionally calibrates ASCII; decorated restores base after calibrated miss. Wrapper44F8A0 uses initial selected ascent, substitutes reference ascent only for mode1. Per-glyph calibrated ascent does not replace initial draw baseline. Native52320/463080 rebuild does not clear decorated cache. Raw/shared ownership, logical3147C, cache key/residency and failure policy remain required before active producer integration.

Two owned x86 repeats/two .NET/current Unity PASS128 cases/82,724 exact bytes/87,626 checks;42 calibrated, modes48/40/40, formats44/42/42.2,050 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Fresh Unity-session owned captures match every raw/geometry/bitmap byte. Existing rawVM12,421/direct spacing4,096/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live cache/font/save/factory/video/full gameplay60FPS acceptance.

Next: actual decorated cache key/residency/shared owner and prepared raw font transitions, then concrete startup/catalog/default configuration and direct surface drawing. Cache423F30/42DD80 and native bootstrap/hash initialization under review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped282 direct glyph/x86/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Acceptance.json.



### Native decorated glyph cache283 planned — 2026-10-07

Native direct35598=0/31478=0 binary key contains low byte of negated primary height, low byte(weight+1), existing primary face-history index encoded by4605A8, little-endian character word, trailing NUL. Hash423F30/42DD80 uses signed byte*33 wrap and strlen prefix; zero bytes intentionally alias/truncate. No width/aspect/format/color key added.4097 buckets,75% historical insertion threshold, growth+4097 with ascending occupied-node rehash; historical count survives growth/eviction.4DC4 starts0 and advances2 modulo4096; positive prepared packet pairs only. Miss erases first ascending occupied hash node valued current ring slot, creating actual hole without chain repair/count decrement, then retires paired ownership before replacement query. Hash holes may hide still-resident colliding keys. Prepared owner uses preallocated tables through12291 buckets, zero active allocation; full/greater/empty-bitmap/GGO failure/pointer policies gated.548 changed413DC0 rebuilds then resets hashes/rings/pointers; same548 leaves them intact.52320 alone does not reset. Owned x86/Python8192 operations cover collisions/zero-prefix/ring/holes/two growths/reset and final normalized table/residency. Actual shared VM/font/pixel/save/factory still required. Native283CacheBootstrap/CacheReset/HashInitialize and282GlyphKeys/CacheIdentity evidence; Readable census274 and OpenMaid font/ADV references retained.

283 test correction: first synthetic fill/warm sequences included word low-byte0, naturally truncating keys and aliasing, so did not reach intended ring/growth boundaries. Preserve truncation cases in main8192 oracle; use explicitly nonzero word bytes in dedicated fill/warm boundary sequences. Verified8192 C# trace/final hash already matched Python/x86; only warm threshold assertion failed. Failed283Checked/Debug/Debug2/Verified retained; corrected fresh evidence follows.

### Historical C3 native decorated glyph cache283 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Direct35598=0/31478=0 cache keys preserve native low height byte, low(weight+1), encoded existing face-history index, character word and C-string truncation. Signed-byte hash wraps*33. Width/aspect/format/color are not added to keys.4097 buckets/75% historical insertion count/growth+4097/ascending rehash recovered. Ring4096 advances2; miss erases first occupied hash node with current ring value, preserves count and creates native collision holes, then retires paired ownership before replacement. Resident cache hit returns original prepared packet ID; no allocation/GDI. Bounded preallocated tables support12291 buckets; greater/full/zero-bitmap/GGO-error/physical pointers remain gated.

548 changed413DC0 rebuilds then resets hashes/rings/pointer arrays; unchanged548 retains state.52320/463080 alone does not reset. Explicit cache model remains unjoined to glyph/pixel/shared VM/config/save/factory owners. Native C-string zero-byte aliasing caught incorrect synthetic warm/fill expectations; corrected dedicated boundary sequences, retained truncation cases and failed evidence.

Two owned x86 repeats/independent Python/two .NET/current Unity PASS8,192 operations/401,428 bytes/157,188 checks;170 hits/8,021 misses, two growths/one reset, two still-resident queries hidden by eviction holes. Every key/hash/hit/miss/old packet/ring/count/capacity plus final table/pair residency exact.128 warm misses include3073 insertion growth; Unity p950.0068ms/max0.0416ms; hits p950.0001ms/max0.0021ms. Zero allocation/GDI. Existing rawVM12,421/glyph128/82,724bytes/direct spacing4,096/all1,728 effects7,077,888 pixels/font/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No active shared font/save/factory/video/full gameplay60FPS acceptance.

Next: join prepared direct glyph packets, native cache, shared font/current31424/35598/3147C and same actual204/205 GPU owner; then raw-font transition/canonical callback owner and native startup/configuration. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped283 native cache/x86/Python/.NET/current Unity/source/frame/save regressions. Evidence: Tools/Artifacts/CombatC3Animated/NativeDecoratedGlyphCache283Acceptance.json.



### Captured direct text owner284 in progress — 2026-10-07

New same VM/source prepared pool/cache/current31424/35598/3147C joins283 residency,282 base/calibrated packets,281 spacing and existing B610/effect/private GPU writer. Explicit mode0/1/2 captured current profile; ordinary temporary logical flags and decorated miss-only geometry side effects retained. Only51910 tall calibration overwrites live31424; other immutable snapshots cannot replace newer geometry. Single bitmap-format pool; zero-bitmap cached allocation, changed font epoch, unprepared chars/ellipse/config controls and dynamic font/config/save/factory remain gated. Raw selected/base descriptor metadata added for profile matching. Plan Doc/CombatNativeFontProducer.md. No284 acceptance before independent source/full-frame/current Unity/state/zero-active-work proof.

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


### Scoped C3 canonical movie picture291 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Captured same-VM movie bank/source epoch now binds ordinary private canonical texture. Native68230 unmasked RGB24 copies identical sample coordinates inside retained bounds, writes opaque alpha, preserves outside pixels and publishes content once after complete unlock. Independent padded bottom-up BGR oracle covers negative/partial/empty bounds and368-to304 dimensions. Stale/foreign/new-source/new-movie epoch callbacks reject before mutation. No legacy texture snapshots, RNG changes, fontB610 or invented movie ready flag. Actual decoder callbacks,5B4/lifecycle/manager timing, other movie formats/masks, audio/config/save and production factory remain gates.

Agent test: PASS two .NET/fresh Unity128 cases/765,848 source pixels plus128 complete frames/766,621 checks.4,096 warm304 picture/range frames zero allocation/upload/grid, Unity p950.2325ms/max0.9547ms. Full backend6,356,992 pixels PASS/max8.2784ms; existing source-copy/font/text/rawVM/save/finite/queue/composition regressions PASS. Initial reference upload division mismatch corrected before adoption; failed evidence retained. Protected originals/checkpoints/shipping unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeMoviePicture291Acceptance.json.

Next: real muted native decoder callbacks into same canonical picture owner, then authentic prefix/settings/source/save/live factory and corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Urgent postcombat queue unchanged.

