# Native type3 shader203 and CPU fallback

Partial answer to graphics technique follow-up. [Reviewed R5 operation](../ToolingIsolation/TrustedGhidra/CodexOpcodeWorkersR5/OperatingMode.md) and [live result](../ToolingIsolation/Attempts/f44d7577ffde4468b266f81b998b773f/result.json) PASS; [8624 primary instruction-byte checks](numeric-identity-codex-04490e5819044606be0c6fb2dd024114/result.json).838 bounded fallback481200 instructions have no unresolved edges;23windows total; pointer/writer computed switches remain unresolved. No original execution/Claude tests/compilation/GPU/native pixel acceptance.

## Corrected scratch ownership

The earlier [R1 note](QueueWorkersCodex-2026-10-12.md) labeledM+A638 a device. That interpretation is withdrawn: `A638 = A5A8 + 4*36`, so it is the **same binding as scratch slot36**. Actual D3D device access in this consumer is via manager714 and wrapper+410. The earlier432 producer projections remain valid as numerical prepared fixtures: their variable named `device` merely supplied the pointer atA638 and its418 word; they never executed a device or proved device semantics. Source/snapshots and incorrect label remain preserved. No published response explicitly assertedA638 was a device; this additive correction supersedes that supporting-note interpretation, without withdrawing unaffected field/timing results.

Producers compare the command targetN2 binding's418 word against scratch36's418 and may recreate targetN2 through47D980 using its dimensions and scratch format word. Do not treat this as device-format negotiation. Native type3 captures the ordinary signed range(startN3,countN4) into slot36, draws copied records, marks10000 suppression, ends that scene, then selects targetN2. Shader `Tex0` binds scratch36's native texture getter(vtable20). Fallback receives source36/destinationN2 and full source/destination rectangles. AIM'sN2 is14; raw20 is local-int[0x14] supplying range start, not target slot20.

## Current source identity and native bindings

[Fresh PE resource audit](effect203-source-codex-7f4a24633732471b98ed78960806cbf9/result.json) reads only RCDATA(type10)/id203/language1041:1776bytes SHA256`0ec494f035f7a6678b0b8aea1ec25a3ed8b4967b6084b8e4469a3e94ec5847bd`. Exact current native bytes equal the retained188 artifact; comments omitted for technical grammar inspection, no shader source copied into research/shipping files. This is HLSL **source identity**, not compiled bytecode identity. No explicit constant registers are declared; actual register assignment requires pinned compiled output.

[Bounded native graphics identifiers](graphics-technique-symbols-codex-9d1caa7ac32a4a788f65738d2b5c6514/result.json) verify582034=`ZoomBlur`,582018=`SlideBlur` and581FF0=`Tex0`. The older candidate-name checks legitimately failed to identify these techniques; no old evidence is rewritten.

When effectB568 exists and signed capabilityB614>=2, mode1 selectsZoomBlur; othermode selectsSlideBlur. Native mode1 uploads float32CenterU=integerCenterX/targetwidth410 andCenterV=integerCenterY/targetheight414. Mode0 uploads float32Angle from integer degrees and float32Width/Height from target dimensions. Both upload float32Length. Native effect getter/SetFloat slots and staged conversions are in current489314..48944D; dimensions0/FPU/callback failures remain open. Begin(flags0), iterate returned pass count, BeginPass/CommitChanges, draw481FF0(targetW,targetH), EndPass, End. No assumed fixed pass count replaces the native loop, although source203 declares oneP0 for each technique.

Both source techniques compile `ps_2_0`, one `P0`, samplingTex0 with U/V clamp and linear min/mag/mip filtering. Their source programs declare no blend state. Existing188 numeric quad evidence supplies full-surface positions/UV0..1/whiteARGB,36byte vertices/FVF244/twoUVsets,0.5 subtraction onXY, triangle strip5/two triangles; ZENABLE andZWRITEENABLE false for draw then true afterward. Ambient blend/capability/viewport/target/resource/error ownership and actual effect-state restore still require joined evidence; old prepared normal-blend fixtures are not a universal state contract.

## Program equations and endpoint limits

Letuv be sampled texture coordinates andC=(CenterU,CenterV).

ZoomBlur has ten taps i=0..9. DefineD=C-uv and `offset = normalize(D) * (1/1024) * Length * length(D)` in the authored operation order. Tap i samplesuv+i*offset, weighted in order `[.19,.17,.15,.13,.11,.09,.07,.05,.03,.01]`. Nominal weights total1. For nonzeroD, algebraic simplification givesoffset=D*Length/1024, but **do not replace the native expression atD=0**: source still normalizeszero, and compiled/GPU NaN behavior is not established. Independent read-only source review confirmed these facts and limits.

SlideBlur samples21 taps i=-10..10 along direction `(cos(radians(Angle)),sin(radians(Angle)))` with step `Length/max(Width,Height)*.05`. Each RGBA sample receives weight.0476; nominal total.9996. There is no source divide-by-zero guard. Both effects operate on RGBA, not an authored opacity interpolation.

At signed completion/force the consumer selects endpoint integer words, setsduration0, then follows the draw branch; nodes remain until whole-queue retirement when parentB57C==0. For AIM, finalLength0: shaderZoom taps collapse for nonzeroD, with zero-center and floating accumulation/GPU quantization still unknown. Slide zeroLength has nominal.9996 weighting, so cannot be replaced with an exact-copy assumption. Fallback zeroLength calls47E670 to copy source36 to targetN2 before its general positive-Length loop. Physical pixels/device errors/completion frame are not proved by selecting endpoint values or returning1.

## CPU fallback481200

Native fifteen-stack-argument map: sourceID,destinationID,sourceRECT4words,destinationRECT4words,CenterX,CenterY,Length,Angle,Mode. The authentic caller489592 pushes36,N2,fullsource/destinationrectangles and those four interpolated components/mode.

It diagnoses missing source/destination, same-source/destination, negativeLength and invalid bounds; Length0 calls47E670 directly before general bounds checks. Returning diagnostics can reach generic return1, so don't treat return1 as successful pixels. Surface acquisition47D130 and native COMlock/unlock/release/error branches precede/after per-pixel work. Global5B5828==16 selects16bitpacked conversion; otherwise32bit reads/writes. Source descriptor418/slot36 governs zero-alpha treatment; accumulation/weight/channel integer divisions are visible but full format/lock/HRESULT behavior remains open.

Mode1 derives radial per-pixel sampling via center-distance square roots, atan helpers and sin/cos, using native constants:574610double16.0,574688double1.0,5816F8double1.5707963705062866. Mode0 delegates angle/kernel setup47CE20 with2*Length+1 and normalizeddegree; that helper is not exported in this revision. Native coordinate conversion/clamping, weighted ARGB accumulations and raw channel averaging are materially different from source203's ten/21tap shader algorithms. Do not infer pixel equivalence or replace one fallback with the other. Further native integer/x87 projections and full acquisition/copy/kernel contracts remain required.

Type2/24F retains its separate twelve geometry/ordinary-record branches; type3's203 techniques cannot be assigned to it by shared queue ownership. Full type2 geometry/raster/composition coverage remains outstanding.

Remaining: actual native effect compiler/version/flags and generated bytecode/constant registers, GPU rounding/sampler/blend/state/source/destination lifetime, capability startup/current device, complete fallback/kernel/copy/format/errors, type2 twelve modes and authentic clocks/input/persistence/replay/native rendered timing. No V/runtime/progress/production acceptance changes.
