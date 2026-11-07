# Queue producers, current rotation query and range target — scoped native findings

This additive evidence advances the outstanding Claude requests without altering old responses/specs/runtime/progress. All contracts here remain scoped; whole opcode/exception/render/runtime parity is not implied.

## Evidence and verification

[Reviewed numeric-operation profile](../ToolingIsolation/TrustedGhidra/CodexOpcodeWorkers/OperatingMode.md) uses copied pinned job controls, fresh attempts, no game execution/auto-analysis/decompilation and numeric-only executable CFG windows. [Live result](../ToolingIsolation/Attempts/31a112eb21db4f0bbdc91160b893ee15/result.json):PASS,exit0,no timeout,0 active owned processes,unchanged prior research metadata/source/input/tool inventories. Native SHA977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4. Nine windows are budgets, not certified function boundaries. Consumer still had five unresolved edges, including its mode table and omitted tail. Three retained ExportDataDirectory import warnings remain unexplained; they are not semantic acceptance.

[Primary-byte check](numeric-identity-codex-12199ebf3115484fbb9bc472ffe71222/result.json):1969 unique exported instruction sites match fresh native bytes;8 narrow ModRM annotation fixtures pass. This verifies byte identity/selected interpretation, not an independent CPU decoder. Earlier four-byte views of rotation constants are explicitly withdrawn: DC0D/DC35 use64-bit operands; correct doubles are recorded below. The earlier source/result remains retained.

[Prepared producer projection](queue-projection-codex-a45e5c3d645549cc938e9f5658668c01/result.json):432 unique(op,args,prior-state) integer instruction fixtures versus independent field equations. Calls to record ensure/accessor/error formatting are explicit returning adapters; target format already matches device. It proves these prepared instructions/field-write/validation branches, not allocation/default/lookup/renderer/exception semantics. An earlier432-execution run repeated250/251 inputs; the fresh run varies their endpoints and preserves the old result/source rather than disguising duplicate coverage.

Existing79-site effective/Readable identities and wrapper orders remain in [the first response batch](scenario-requests-codex-f1c17d4d42b54a61a266b08226d36092/Findings.md). The three newer parse requests and4 sites have [separate evidence](parser-frontiers-codex-c18e8807ea9e4e07b150b5b6416b926c/result.json). OpenMaid names were considered as secondary hypotheses; the following offsets/type ids come from independently pinned Kamidori instructions.

## Shared queue ownership and replacement limits

All three producers receive managerM=VM+4A884. Queue tree startsM+418, sentinelM+41C, countM+420. Ordinary-object treeM+408/sentinelM+40C is separate. Producers call484BE0(key), then repeated484D40(&key) onM+418. Native484BE0's retained instructions insert a default478D80 record only if key is absent; it does **not** delete/reconstruct an existing record.484D40 is signed-key tree lookup, with zeroed0x60-byte fallback insertion if absent. Producers operate on an existing payload in place; unassigned words survive duplicate keys. Do not substitute a whole-record zeroing or assumed duplicate rejection.

Default478D80 writes type/start/delay/duration0, target−1, four range words0, zero RECT+24..30 through imported helper574340, mode+340, and manager dirtyB574=1. It does not initialize endpoint tail40..5C in its retained instructions. The later fallback accessor's zeroed insertion is a different path. Allocation/node construction/fault/unwind behavior remains separate; no arbitrary undefined words are accepted as initialized.

Before queue access, each producer reads target bindingM+A5A8+4*op2 and deviceM+A638, compares format words+418, and may call47D980(op2,width+410,height+414,deviceFormat) to recreate the source. No opcode-local target-index bound check is visible. The null-binding branch still feeds that binding into later dimension reads; do not invent a safe default/missing-target repair. Lifecycle/format/fault behavior needs the actual source owner. All successful prepared producers writeM+B574=1; none directly writesB57C.

## Exact payload writes (offsets relative to returned0x60-byte command record)

N is the one-based authored operand. Stores are raw32-bit integer words. Every producer also writes+4=0 to reset the lazy start. +24..30 RECT and other unlisted words are not reset by the producer.

| Offset | 24F→486800 (type2) | 250→4869E0 (type3/mode0) | 251→486B90 (type3/mode1) |
|---|---|---|---|
|00|2|3|3|
|04|0|0|0|
|08|N9|N9|N11|
|0C|N10|N10|N12|
|10|N2 target|N2 target|N2 target|
|14|N3|N3|N3|
|18|N5|unchanged|unchanged|
|1C|N4|N4|N4|
|20|N6|unchanged|unchanged|
|34|N7 mode|0|1|
|38|N8 thickness/count parameter|unchanged|unchanged|
|3C|N1 command/object key|unchanged|unchanged|
|40|unchanged|N5 endpointA[0]|N5 endpointA[0]|
|44|unchanged|0|N6 endpointA[1]|
|48|unchanged|0|N7 endpointA[2]|
|4C|unchanged|N6 endpointA[3]|0|
|50|unchanged|N7 endpointB[0]|N8 endpointB[0]|
|54|unchanged|0|N9 endpointB[1]|
|58|unchanged|0|N10 endpointB[2]|
|5C|unchanged|N8 endpointB[3]|0|

24F checks signedN8>=1. If invalid, it changes its local N8 to1,N7 to−1,N9/N10 to0 and invokes55818F/4034E0 opaque diagnostic; **if that diagnostic returns**, it continues queue construction (it bypasses the later mode check). Otherwise, signedN7 outside0..11 invokes diagnostic then returns without queue construction. Exception disposition remains unknown.250/251 show no corresponding mode/timing/count validation before their prepared writes. No general zero-duration/negative-count policy is inferred.

## Type3 manager consumption — timing and four components

Consumer486D50 clones0x18 DWORDs from the queue node payload, then lazily assigns live record+4 from **M+B56C** when+4==0 and updates the clone. This path does not useB570. A captured zero clock remains the zero sentinel; preserve the actual record behavior instead of introducing an invented nonzero origin.

Branch4890E7 selects type3. LetS=cloned+4,D=cloned+8,T=cloned+0C,Now=load32(M+B56C). Native ADD/SUB use32-bit wrapping. Completion branch tests **signed Now >= signed wrap(S+D+T)**, or forceM+B578==1. If complete, it uses the four end words+50/+54/+58/+5C and writes live+0C=0 via484D40. It does **not** clear an independently demonstrated active bit there. Later tree retirement/iteration was outside the first export bounds and remains open in this note.

Otherwise, native computes signed wrap(Now−D−S) using integer SUB, FILDs it, divides by signed duration with FIDIV, then interpolates each signed32 component:

`557C30(startComponent + signedWrap(endComponent-startComponent) * (signedWrap(Now-D-S) / signedT))`

Evaluation/output order is component0,component1,component2,component3; the latter pops the retained x87 ratio. Native integer differences wrap **before** FILD. No early-delay clamp or minimum ratio appears in this branch: a positive delay can yield negative progress/extrapolation before the delay. This differs from the recovered type0 fade gate. Do not silently clamp alpha/coordinates or use unsigned/saturating endpoint arithmetic. Noncomplete branch writesM+B57C=1. Exact557C30 rounding/overflow/NaN/environment closure remains open; the equation specifies ordering, not a universal C# cast.

Type3 first captures ordinary objects over the signed range beginning+14 with count+1C into target36, sets their10000 suppression, ends that pass, then selects the command target+10. Shader-present/capability>=2 path selects different parameter routes by+34 mode:1 feeds components0/1/2 and target dimensions;0 feeds components0/3 plus target dimensions, with components1/2 still used. Fallback481200 receives all four interpolated integer components and mode. No shader parameter string was read/quoted. Full shader/481200 effect meaning, actual draw/source geometry/capability/device failure and suppression cleanup need separate native evidence. Thus the precise type/mode distinction is proved, while any broad label such as "fade"/"motion blur" remains scoped to independently recovered consumers.

251's authenticated AIM wrapper sets marker25, reads12→1 using4198D0, and calls486B90. Authored request site byte2F4 has argument values `(90000,14,local-int[0x14],23,100,512,204,0,512,204,100,500)` (raw local index20): raw start/end component1/2 agree, component0 changes100→0, delay100,duration500. This is not evidence for an invented general movement path. Its complete effective-byte identity/nearby framing is checked separately; the prior requests pin the opaque AIM metadata. Native execution/visual/timing acceptance remains open.

## 227 current-rotation query worker now independently recovered

484510 looks up key inM+408 via4522B0. Missing sentinelM+40C returns0 without output stores. Success copies**185 DWORDs** from node+10 into an on-stack ordinary record snapshot, then emits float32 fields **record+1EC/+1F0/+1F4/+204** to its four output pointers and returns1. It does not read target rotation fields or manager clocks in this worker. This independently supports OpenMaid's current-axis/angle interpretation. No new manager mutation/ensure call appears in the worker. Full lookup/fault/unwind/reentrancy remains separate.

Handler42B230 retains the earlier status order: miss only writesoperand1=1; success writesfloat3→4→5→6, theninteger1=0. Authentic destinations are global integer tag3:426CA0 converts through557C30 and codec593AC, **not IEEE bit copies**. Those conversion/environment/error/alias boundaries remain open.

## 22E range rotation-target worker now independently recovered

479020 writes the embedded range record atM+430: OR flags2, resetsM+464(embedded+34) to0, storesinteger delayN1 atM+470(+40), durationN2 atM+484(+54), and setsM+498(+68)=1. Float32 target axis N3/N4/N5 goesM+628/+62C/+630 (embedded+1F8/+1FC/+200); raw degree N6 goesM+638(+208). It computes radians through nativeFMUL thenFDIV, materializesfloat32, and calls492E60 to build matrix atM+55C (embedded+12C). The numeric64-bit constants are **3.1415927410125732** at57FDD0 (`00000060fb210940`) and **180.0** at57CC70 (`0000000000806640`): do not substitute host double Math.PI or reverse/order-fold the operations. FinallyM+B574=M+B57C=1. Cookie checker remains a separate error dependency.

This closes the target setter's field map under prepared normal state;492E60 matrix/axis normalization/zero-axis behavior, complete419C30 float-reader conversion and embedded range consumer/lazy-clock/device/persistence/error semantics remain open. The handler's float3→4→5→6,integer2→1 evaluation order remains unchanged.

## Open boundaries

No opcode is promoted to V/implementation/runtime acceptance by this export/projection. Consumer mode2 switch and final iteration/retirement are specifically the next bounded numeric revision; the reviewed revision2 preserves this evidence and adds only verified numeric successors/full tail plus ensure/default entries. Underlying tree allocation/node insertion, source recreation, shader/fallback/framebuffer,557C30/control-word, clocks/input/audio, exception/unwind and authentic composed-route proof remain separate. New coordination responses will link these facts and unknowns without silently replacing any earlier evidence.
