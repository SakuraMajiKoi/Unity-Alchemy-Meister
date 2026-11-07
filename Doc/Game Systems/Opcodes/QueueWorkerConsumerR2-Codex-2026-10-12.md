# Queue consumer revision2 and explicit correction

This is additive to [the initial worker note](QueueWorkersCodex-2026-10-12.md). Preserve that note and every earlier response. Its claim that type3 conversion order is0,1,2,3 was a **stack-field interpretation error**: copied payload beginsEBP−CC, so the actual order is **3,0,1,2**. The native field stores and producer mappings there remain valid; the first output temp−D4 is Angle/component3, not Length/component0. No coordination response had accepted/closed that interpretation. The evidence and responses published with this note use the corrected map.

## Fresh evidence

[Reviewed revision2](../ToolingIsolation/TrustedGhidra/CodexOpcodeWorkersR2/OperatingMode.md), [live result](../ToolingIsolation/Attempts/a816701066e14bda898d64707f45ab0b/result.json), [numeric export](../ToolingIsolation/Attempts/a816701066e14bda898d64707f45ab0b/exports/acceptance.json):PASS,exit0,no timeout,0 active owned processes,unchanged installed/source/native input and prior-research metadata. Eleven entry windows include alternate-entry reachability, not eleven disjoint byte intervals. The consumer has2872 decoded instructions and zero unresolved edges under the stated bounds plus independently verified twelve-entry switch at489BE4. This is bounded graph closure, not complete callee/exception/OS semantics. Both R1/R2 preserve the same three unexplained import warnings.

[Fresh byte identity](numeric-identity-codex-b4d160df0d6141ef982749d60d2a8bd4/result.json):3622 unique exported instruction sites match current pinned native bytes;8 annotation checks. [Producer projection](queue-projection-codex-a45e5c3d645549cc938e9f5658668c01/result.json):432 distinct prepared integer cases. [Type3 timing projection](type3-timing-codex-6421ea9d96784c8d88981cbfdf45c615/result.json):84 prepared native instruction paths versus independent signed-wrap equations, exactly binary-representable fixtures and exact integer conversion outputs; general557C30 behavior remains unproved. These are in-memory stdlib projections, not original-game/runtime/graphics execution.

[AIM source check](aim-queue-codex-76f25443f68a4637ac1237cfc62076ed/result.json):effective ENG_Patched AIM SHA1dfb864d256432a1abea5fd4033fb48b15a4da8abefff985ba7598725ec00ef2 matches Readable;251@2F4 consumes12 pairs,next358. Third operand is tag9/raw20, meaning local-int[0x14]; all other raw values match the request. [The first fixture failure](aim-queue-failure-codex-01/failure.md) preserved its mistaken decimal14 expectation and source. No authored text/payload is decoded.

[Opaque graphics parameter check](queue-identifiers-codex-9d022941ca6243509203aa2f55194810/result.json) compares a fixed set of known ASCII identifier candidates+NUL against their native byte IDs without decoding/outputting unknown data. Matched CenterU(58202C),CenterV(582024),Angle(582010),Width(582008),Height(582000),Length(581FF8). Technique-name candidates did not match and remain opaque. These identify bindings; they do not prove the hidden shader algorithm.

## Type3 corrected interpolation and effect bindings

LetM=VM+4A884 andR be the0x60-byte command payload.250 and251 both write type3 inM+418 queue; their modes R+34 are0 and1 respectively. Full producer table and evaluation orders remain in the initial note. The producer resetsR+4=0, stores delayR+8/durationR+C, captures targetR+10/range startR+14/countR+1C, then writes endpoint vectorsR+40..4C andR+50..5C. It edits an existing record in place through484BE0/484D40, preserving unlisted words; no whole-record replacement/default assumption.

The consumer clones24 DWORDs toEBP−CC. StartR+4 maps−C8,delayR+8→−C4,durationR+C→−C0. Start vector+40/+44/+48/+4C maps−8C/−88/−84/−80; end vector+50/+54/+58/+5C maps−7C/−78/−74/−70.

Native conversion calls:

| Call site | Vector component | Output temp | Effect meaning supported by bindings |
|---|---|---|---|
|489154|3 (+4C→+5C)|EBP−D4|Angle|
|48917C|0 (+40→+50)|EBP−E4|Length|
|4891A4|1 (+44→+54)|EBP−E8|Center X|
|4891CC|2 (+48→+58)|EBP−E0|Center Y|

Clock and branch equation: lazy liveR+4 receivesM+B56C when zero (notB570). Now/end tests are **signed32** after wrapping start+delay+duration. If complete orM+B578==1, use exact end words and set liveR+C=0. Otherwise compute signed wrapped `(Now-delay-start)/signedDuration`, retain that x87 ratio, then for components3,0,1,2 compute native signed-wrapped end−start, FILD/FMUL/FIADD,557C30. No delay clamp exists in this type3 branch. Pending writesM+B57C=1. Exact-binary prepared checks cover negative pre-delay progress, endpoint equality/force, signed clock wrap and component ordering; they do not settle nonbinary/extreme557C30/FPU/exception cases.

Shader/capability>=2 mode1: choose opaque techniqueID582034, bind CenterU=interpolatedCenterX/target width+410 and CenterV=interpolatedCenterY/target height+414, plus sharedLength. Mode0 chooses opaque techniqueID582018 and binds Angle plus Width/Height, then sharedLength. Thus AIM's100→0 endpoint is **Length**, not an established opacity parameter. The radial-blur interpretation is supported by center-normalized bindings and OpenMaid as secondary evidence; exact native shader/visual semantics still need independently pinned shader/fallback proof. Do not implement a guessed alpha fade.

Fallback481200 receives source/target rectangles and the four interpolated integer components plus mode. Its exact mode0/1 transform/sampling/length interpretation is not proved by record layout or names. Target dimensions can be zero/invalid; division/error/capability fallback must remain explicit unknowns, not defaults. Authentic AIM endpoints hold centers(512,204) constant whileLength100→0,delay100,duration500. Its local range base is a runtime value; raw local index20 is not itself an object id.

## Consumer tail, dirty, suppression and retirement

489B1D..489B79 walks next queue nodes; it does **not** erase completed nodes individually.489B7F restores prior targetB548 when changed.489B8F..489BA7 setsB574=1 whenB57C OR B578 is nonzero; cookie/epilogue return ends the routine. Missing ordinary bounds object in type2 goes489BB8: sets this command's durationR+C=0 and returns early. That path is not a generic successful rendering completion.

Retained native parent wrappers489C40 and489DF0 show separate queue retirement: successful initial device Begin476EF0 then resetsB574/B57C, resets render matrix47B370/47D450, invokes486D50, traverses ordinary records drawing eligible nonsuppressed items and clears10000 suppression. At end, restores matrix47B510; **only if B57C==0** calls4840A0 onM+418 (whole queue clear), then resetsB578=0. Initial Begin failure returns before these mutations. These are retained numeric wrapper facts, not fresh live rendering or complete4840A0 destructor/allocation proof. A completed record can remain while another command keepsB57C pending. Never delete each command immediately merely becauseR+C becomes0.

Relevant retained sources:Tools/Artifacts/CombatC3Animated/NativeRawRange240/function-00489c40.txt and NativeRangeWorker175/function-00489df0.txt. Their source lifetime/device/present/error and outer manager/native21C integration preconditions remain separately scoped.

## Type2 advancement and remaining work

The fixed mode table489BE4 has12 entries:48779A,48798C,487B69,487D1A,487EFA,48813B,488363,48859F,4887DA,488A15,488C55,488E95. R2 follows all as numeric successors of487793 after the native mode<=11 unsigned guard. This closes the prior decode gap but not a sampled complete raster/clock/geometry contract for all modes. Mode clock math uses a different unsigned-clock-to-x87 route (adds2^32 for negative signedNow); type3 instead FILDs the signed wrapped elapsed directly. Do not unify their interpolation arithmetic from shared tree ownership.

The initial note's227 field reads and22E target setter are now backed by the same byte-checked primary evidence.227 worker reads current-axis+1EC/+1F0/+1F4 and current angle+204 from a185-DWORD clone;22E writes embedded one-shot target/flags/start/delay/duration/matrix and bothdirty/pending, with native widened-float PI constant. Full float writer/conversion, matrix, query lookup/error, original view clocks and composed route/render semantics remain open.

No V/implementation/runtime/accepted-progress counts change. Next independent native work should verify the type2 geometry branches and481200/shader algorithms, then close the distinct027 mode7 transition and234 ambient consumer. Preserve all failed source/fixture/interpretation/review attempts; do not repeat unchanged tooling runs or republish unchanged responses.
