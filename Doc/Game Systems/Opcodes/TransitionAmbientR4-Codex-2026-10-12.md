# Fresh027 alternate engine and234 phase evidence

Additive partial findings; [earlier scoped027/234 note](Transition027AndAmbient234-Codex-2026-10-12.md) remains intact. [Reviewed R4](../ToolingIsolation/TrustedGhidra/CodexOpcodeWorkersR4/OperatingMode.md) and [live result](../ToolingIsolation/Attempts/7083ca0b70d54e7db3f5632670371a34/result.json) PASS:17 bounded windows; setup573 instructions,tick1761,ambient784,copied-record212,feature initializer5; no unresolved edges within these windows/seeds. [7004 unique native byte checks](numeric-identity-codex-6c528ff152d04bb398bc8ccdbbd9333d/result.json) and8 annotation fixtures pass. No semantic closure follows from CFG coverage. Native input SHA256977923a7...6ee84f4 and earlier source/failed attempts retained.

##027 mode7 on two engine branches

Fresh twelve-target tables43D64C/43D67C and43F098 are independently pinned in R4. Index7 targets setup43D07B (engine+9D738==1), setup43D3BE (alternate), tick43DDDD and alternate tick43EA01. This closes the earlier numeric setup/alternate computed-table gap only.

Engine==1 behavior and1380 prepared progress cases are unchanged: exact H/N remainder check, startP=0, increase by r+1, clamp to signed quotientq=H/N, source strips anchored from bottom. Earlier description is explicitly limited to this branch.

Alternate setup43D3BE loads H from setup's wrapped bottom-minus-top temporary, CDQ/IDIV by countN, and requires remainder0. Success43D35A sets sharedP to quotientq, then436BA0 receives setup rectangle/position/source arguments. Native diagnostic branch for nonzero remainder and integer divide faults are preserved; success does not prove rendering or timer readiness.

Alternate tick43EA01 first computes signed wrapped `(P-r-1)`. If <=0, it takes43E7EF: passes current source rectangle/left/top/sourceID into436BA0, calls436BA0 again with rect1F90..1F9C and zero positions/source arguments, then returns0 at43E469. It does **not** reset liveP on this completion path. Helper errors/side effects are not recovered by returned0.

Otherwise it computes q=signedIDIV(wrapped(bottom-top),N). For each i=0..N-1, rectangle1FE0..1FEC starts `(left, top+P-r-1+q*i, right, top+P+q*i)`, using wrapped integer adds. Two by-value copies of that sameRECT are passed with literal1 flags and leading0 into4367C0. After each call top/bottom advance byq. After the loop43EAC2..43EAC8 stores wrapped `P-r-1`, then common43F04F returns1. No physical present call appears in that common return tail; don't reuse engine==1's478160 tail. This is a distinct native rectangle/helper path, not the displaced float32 drawing loop or staggered modes8/9.

Engine selector's producer/current value,4340D0 region acquisition,4367C0/436BA0 copy/target/ownership/clip/device behavior, diagnostic/error/unwind, timers44C8C0/44C950, input/cancel, save/replay and native visible timing remain open. Geometry here is instruction-derived; the existing progress projection executes only engine==1's prefix, not this alternate full path.

##234 fresh copied consumer and phase projection

R4 freshly recovers ambient47A400 and copied-record4864E0, matching retained numerical consumer map. Block47AAF6..47AB8D confirms signed period<=0 skips only this rotation block; positive period lazily initializes214 from currentB56C, computes uint elapsed/remainder, low32 phase*360, unsigned integer division, staged native doublePI/180 float32 radians, axis244 matrix492E60 then append492265 anddirtyB574. Its phase is integer degree quantization, not a smooth fractional degree.

[432 prepared phase cases](ambient234-phase-codex-cf55b19e03ee45e88006e5b03da518f6/result.json) compare current numeric integer rows with separately authored wrap/modulo/degree equations. Includes144 signed nonpositive-period skips; start/current clocks0, high-bit/wrap boundaries; periods1/2/5/100/700/INT32_MAX; unsigned product wrap; zero-start/current0 stays sentinel and a later tick initializes again. These fixtures establish the modeled phase branch even across uint clock subtraction wrap; they do **not** establish real clock producer/lifecycle/persistence, entire negative-period channel behavior or floating/matrix/render acceptance. This narrows the earlier integer wrap uncertainty while retaining live-owner uncertainty.

Counterexample: start1,nowINT32_MAX,periodINT32_MAX has phase2147483646; low32 multiply360 wraps before division, yielding integerdegree1. A generic smooth360*phase/period would approach360, so native overflow order must be retained. For period5,now0,start1, unsigned elapsedFFFFFFFF mod5 is0; signed elapsed modulo would differ.

R4's copied consumer calls47A400 at486618 after finite evaluation. It reaches actual47DAC0 then re-resolves/copies185 words back; callback bool does not itself cancel writeback. Native helper allocation/fault/reentry/exception/capability and ownership policy remain unproved by this instruction extraction. Existing prepared shared/Unity artifacts were reused only under previous identities; no Claude/current runtime tests were run.

All outstanding requests stay partial. No V/implementation/progress/production/native pixel or timing acceptance changes.
