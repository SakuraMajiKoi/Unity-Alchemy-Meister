# Owned native pixel backend: review before implementation

## Current accepted performance — Build143, 2026-10-05

Four repeated representative VM/composition/upload profiles all zero overruns:
animated16.659/16.327ms,compact15.203/15.003ms. Both comparison JSONs PASS.
Full animated/compact native/scalar/raw pixels, fresh savev4/all-cell/RNG PASS.
AssemblyA982C6EADE7BF7D7E35F87E647E9CE70A9C6C6FDF939E6716B498773541C4599;
native modules unchanged. Source144 pure audio owners headless only. Earlier141
and139 performance checkpoints below retained; live timing/audio/readiness open.

## Current accepted performance — Build141, 2026-10-05

Direct RGBA upload139 correction remains in141. Full default/compact native/
scalar/raw pixels and fresh savev4/all-cell/RNG PASS. Four representative active
profiles: animated15.460/15.271ms,compact15.908/15.602ms, all zero overruns;
both comparison JSONs PASS. Assembly3B062385CBF0FFD910F3BBFA58AB926D4AFCDF721187C7DD6C1B76FA45C29450.
142 pure input helpers headless only, no new player/compositor acceptance claim.
139 isolated event and137/138 repeated failures remain historical evidence.

## Direct RGBA upload139 — 2026-10-04 (superseded)

PresentationTarget guarantees readable RGBA32 without mipmaps. Existing Color32
bytes now upload via SetPixelData without color conversion; Apply and all retained
buffer/texture ownership remain unchanged. Full default/compact native/scalar/raw
pixels and independent savev4/all-cell/RNG replay PASS. Both active comparisons
PASS: animated339frames,max16.727/16.005ms (one isolated0.057ms final overrun in A,
zero in B); compact239frames,max15.646/15.216ms,zero overruns. Do not claim every
139 sample meets budget.139 assembly3EDAAF219E9D76A97571CF530E4DC584D9646612C09DD5F8920B468F1CAF02F1;
native modules unchanged. C3 remains open for timing/input/audio/readiness.

## Performance gate138 — 2026-10-04 (superseded)

Build138 full animated/compact native/scalar/raw pixels and fresh savev4/state/RNG
PASS. Compact239-frame maxima15.594/16.394ms have zero overruns; comparison PASS.
Animated339-frame final FIELD return repeats19.498/16.748ms; comparison FAIL.
Diagnostic attribution17.178ms includes9.103ms instructions,1.532ms managers,
6.348ms composition with no collection. Build137 compact18.031/20.349ms failure
is retained.138 isolates dormant native-clock helpers/lazy deadline allocation;
no pixel/clock/budget/native policy change.139 tests direct Color32 RGBA upload
into the existing readable RGBA32 presentation target; acceptance pending.
C3 OPEN; C4 remains gated. Historical passing profiles do not waive current stalls.

## Performance preservation133 — 2026-10-04 (superseded)

Pixel ABI5 and integer ABI3 unchanged. Build133 full default/compact
native/scalar/raw and independent replay/save/state proofs PASS. Repeated active
comparisons PASS: animated339frames each,max18.650/16.609ms (A one isolated
final-return GC overrun, B zero); compact239frames each,max16.407/15.895ms,zero
overruns. Retain isolated event; do not claim every133 frame meets budget.
Build125 prior animated16.305/15.723ms and compact16.598/15.883ms all zero
overruns remains the accepted reference. Experimental recorded native clock
binding is unactivated; no pixel, native backend or authored timing change in
these profiles. C3 remains open for live timing/input/audio/readiness integration.

## Current verified backend — Builds109–116, 2026-10-04

Optional Windows x64 pixel ABI5 now includes exact clipped bottom-up rectangle
fill. SSE2 four-pixel lanes and scalar tails preserve the managed byte formula:
alpha0 leaves all bytes unchanged, alpha255 stores the color, partial alpha uses
floor((source*alpha+destination*(255-alpha))/255) and output alpha255. All256
alphas pass512 independent synthetic cases, plus complete native/scalar/raw and
fresh FIELD replay comparisons in Player114VerifiedDefault and Player116VerifiedDefault.
Empty clipped regions remain no-op; dimensions and nonempty rectangles are
validated before native entry. Unsupported hosts retain original managed path.

SourceF13333D756EC295D92B1626A29AC8F4D8F10A79CDD03316F83D746CAD055EE2D;
moduleA91635CE457B724C6899845F4758877AB94D3E0387E7167AA652ED4887145929.
Build116 assembly389BC4134DDF52E400282DCE7A7C6FC9C6D7945C224FE3F79FDC024D4A3927AB.

FIELD metadata conservatively unions every touched pixel, including alias draws;
256 clipping/alias/positive and negative affine fixtures pass. Blended uniform
affine surfaces now use the existing exact native mapping kernel. Synchronous
nested composition scopes retain array-identity pins and free them on every
return/exception; six ownership fixtures pass. No pixel values are cached by
the pin scope, so private pooled arrays may mutate safely during composition.

Private prefix storage is prepared during loading and reused only after its
prior pixels have been consumed. Public returned textures stay independent;
ten storage cases pass including explicit prefix replacement and resize.
Build116 two339-frame active profiles have maxima15.722/15.746ms, zero overruns;
automated same-identity comparison PASS. This closes the five measured stalls
for the first-battle workload. C3 remains open for native wait/input/replay,
production audio/cadence/restoration, New Game readiness and final/manual gates.
Accepted FIELD pixels, state, RNG and save/protected identities remain unchanged.
No authored timing or VM instruction policy changes.

Build75–77 exact four-pixel opaque/transparent/untinted fast paths PASS complete
scalar/native/raw comparisons and full route/save/RNG. Native ABI4 unchanged;
sourceE8716E9C2727163A940947E0526E157E70CC6BE427F76D4D0FEE972862C3D9D2,
module1C5A5A93B33514A4C5CE99B6C2C8F0E6B5AFE43BA98F9608C03DC99E61C00080.
Sampling-axis8MiB cache uses exact coordinate/dimension/float-bit keys; native
mapping still consumes managed integer coordinates. FIELD append-only index
changes scans only. Build77 gameplay retains three overruns; no performance
closure claimed. See CombatC3Timing.md and Player77VerifiedDefault evidence.

ABI4 Build61 actual-player native/raw versus scalar pixels and complete C3 route
PASS. Source3F9EB7C95E62802FBC7C12DFBEBD338B14D0DE8976974C01135764DD65B54968;
module400119D57E7D2A5F0D122F25E9E04F3B4BC20F8EF95E44570412F10F86B6CA09.
Gameplay still FAIL; direct RGBA is not a proven frame-budget closure. See
CombatC3Timing.md for the removed zero-benefit overwrite experiment and reviewed
static FIELD-prefix cache. Physical audio/clock and native waits remain separate
open contracts; no production clock switch or opcode skipping.

## Purpose

2026-10-04 next reviewed scope: general four-pixel SSE2 blending, including
mapped integer-index sampling. Preserve existing managed float mapping and
top-down/bottom-up orientation; gather only already validated source coordinates,
use transparent zero for invalid coordinates. Expand bytes to16-bit lanes;
derive repeated per-pixel alpha, apply exactly the old separate tint/alpha
floor divisions, then ordinary weighted blend or saturated additive contribution.
All numerators stay0..65025, already exhaustively checked against floor /255.
Restore the original destination bytes when effective alpha is zero; otherwise
output alpha255. Scalar tails and full managed oracle remain. No VM/audio/timer
change. Existing varied-alpha/tint/selector/scale/raw-layout tests plus full route
must pass before performance acceptance. Native ABI unchanged (implementation only).

C3 composition still misses16ms after measured managed-kernel improvements.
Test a small clean-room Windows x64 helper for identity layer blending. Unity/C#
retains source resolution, decoded immutable pixels, clipping/transforms, render
ownership, timing, input, script execution and final texture publication.

The helper performs existing byte arithmetic on pinned pixel buffers only.
Its inputs are dimensions, the already clipped rectangle, source offset, ARGB
layer tint, blend selector and independently derived opaque/uniform properties.
It owns no assets, original code, VM state, clocks, RNG, threads or persistence.
Managed general composition remains the comparison oracle and fallback.

## Contract and acceptance

- Exact RGBA byte layout, bottom-up rows and source/destination clipping.
- Existing integer division/truncation, alpha-zero preservation, opaque copy,
  ordinary alpha blend and additive saturation; output alpha follows each kernel.
- No pin escapes a call; exceptions/failure release both handles.
- Original arrays remain immutable; output is owned by current composition.
- Native module and source identities retained in player/build artifacts.
- General-versus-native tests cover all additive channel pairs, coverage/color
  alpha cases, tint, negative/off-screen crops and exact accepted framebuffer.
- Actual animated/compact/cancel/save/source/RNG and cleanup proofs required.
- Adopt only after real player cost improves and comparison passes. This does
  not change native wait/audio gates or qualify C3 as complete.

Build infrastructure must use the existing installed C++ toolchain, bounded
owned process and workspace outputs. Ship helper source/runtime only; no game
files or proprietary executable code. No original reference modifications.

## Build48/49 and reviewed next scope

Build48 native availability/calls900 and every pixel differential pass. Full
animated route, final FIELD pixels, resources/RNG and fresh save replay pass.
Identity sourceA0B8F3A8C569FD5683D079E3DA597670E2B893439429265B695CB116A28B3352;
DLLDF28B8F202DA5B445C106C08925C4D89431CB52F96E856BFD46AD4B159678DED.
Build49 records plugin identity and checks architecture/malformed module fallback.
Empty dimensions fall back to managed drawing instead of rejecting an empty draw.

Build49 isolates layer kernels7–8ms, transforms0.06ms, with180–195 axis-aligned
scaled blits. Next reviewed scope: C# computes the exact existing integer sample
mapping from its float arithmetic; native helper consumes those indices only.
No native floating-point transform arithmetic or altered sampling. Invalid
columns/rows retain destination pixels. Managed general comparison covers scales,
negative/offscreen clips, tint, blend selectors and complete route framebuffer.
ABI must change when adopting the additional export. Strict16ms gate remains open.

Build50 mapped-kernel differentials and full route pass, native calls2687.
Warm composition remains16.6–17.2ms, so this is insufficient alone. Next scope:
reuse the identity kernel for already clipped, distinct-buffer FIELD alpha blits.
Opaque FIELD row copies and aliased forward traversal retain their managed paths.
Native fallback can blend unknown properties correctly without scanning complete
source surfaces; only immutable, already known properties enable shortcuts.
No property inference may change pixels or make mutable arrays appear opaque.

## Reviewed SIMD extension —2026-10-04

Build59 full FIELD/text/prefix-disabled/storage/route/save tests pass. Gameplay
still fails sustained overruns despite95th percentile16.393ms. Hot layers include
an opaque scaled uniform background and additive RGB movie pictures. Preserve
the existing fast managed uniform scaled path instead of generic mapped blending.
Recover opaque/uniform properties directly from immutable pixel bytes through
SSE2, including transparent clears; never presume movies opaque. Use recovered
opaque property for the already tested saturated-add vector kernel.

Extend constant-color identity blending with exact16-bit arithmetic. Every
ordinary-blend numerator is0..65025; floor division by255 equals
((value+1)+(value>>8))>>8 on that domain. Test all65026 values against scalar
division, plus existing general-versus-optimized tint/alpha/blend/pixel suites.
Destination alpha remains unchanged for zero source alpha and255 otherwise.
ABI changes to3; source/module identities and fresh player tests required.
No VM/timer/audio behavior changes. Performance remains unaccepted in advance.

## Reviewed direct canonical RGBA input

Build60 general/scalar/cache/pixel/save proofs pass. Representative gameplay
still FAIL:335frames, p95 13.856ms, six overruns, including entry and FIELD return.
Movie canonical payloads are already immutable top-down RGBA. Compositor currently
allocates another bottom-up Color32 array for each payload. Next scope: pin that
same immutable payload for a synchronous native read; pass its row orientation
explicitly. Destination stays bottom-up. Managed/general fallback retains the old
flipped materialization and acts as the pixel oracle. Compare opaque/translucent,
uniform/additive/tint, crop, scaled and negative-scale cases under both layouts.
Payload/source epochs, immutable byte ownership, retained clear semantics, script
execution, VM/RNG, transport, timing and save observations remain unchanged.
Pinning exposes no mutable array; release every pin on all paths. Source identities
use the payload object without triggering conversion. Recycled FIELD targets must
remain distinct from every immutable input. ABI changes to4; actual-player tests
and source/module identities required before adoption.
