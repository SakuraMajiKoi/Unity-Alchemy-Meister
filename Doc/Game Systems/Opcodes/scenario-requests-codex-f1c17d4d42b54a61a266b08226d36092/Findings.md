# Six pending scenario opcode requests — bounded native evidence

These are **partial answers**, not complete opcode contracts or permission to implement unknown behavior. [Fresh audit](result.json) checks six native windows/export pins, handler/arity/call-count ledger rows, and79 opaque call sites across29 selected scripts. [Supplemental byte checks](selected-helper-bytes.json) independently verify seven234 setter encodings, the027 helper switch table and the227 float-writer tag3 conversion call. Five synthetic framing checks pass. No original executable process, Ghidra, Unity/runtime test, third-party decoder, text/CG/voice decode or shared implementation edit occurs. Native input SHA256 is `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.

Every listed site in result.json has script/logical ID, absolute BIN byte offset, next byte offset, raw tag/u32/signed-i32 pairs, SHA256 and matching Readable profile. Offsets include the60-byte header; do not confuse them with body-word offsets or offsets from other language/revision profiles. All27 selected numbered scenarios match ENG_Patched bytes and current original-profile loose-file precedence. DEBUGADV/DEBUGADV3 match ALF_ORIGINAL archive snapshots; their retained archive selections are **not** a fresh ALF/VFS resolution. Mods/Remaster profiles are not assessed. The current loose bytes are freshly hashed before/after parsing; no VFS probe is launched.

The corpus and Readable catalog supply fixed structural framing; native handler access/progress provides independent correspondence. Each opcode is one little-endian u32 plus N pairs of u32 tag/value. There is no inline string payload or variable operand list at these sites. Semantic readers are distinct from the serialized tag/value format. Never dereference a string pointer while inventorying these sites. Integers are32-bit values; signed tests are explicitly identified below. Known integer-reader routes:0 immediate,3 encoded global integer,6 address from global integer-pointer bank,9 encoded local integer,12 address from local integer-pointer bank. Pointer tags6/12 are **indirect integer reads**, not raw pointer-value arguments. Readers/writers also touch scratch/codec/exception state documented in the retained arithmetic proofs; no whole-helper/error contract or universal zero-RNG guarantee is inferred.

Common marker is `VM+0x58014+0x78*load32(VM+0x57FA0)`, written before operand evaluation. Marker values agree with fixed word length (`2*N+1`). They are neither wait durations nor sufficient proof of complete dispatcher routing. All six direct handlers return; worker failures/VM outer dispatch remain separately scoped.

## 0x24F — ten integer-reader operands; distinct patterned-command worker

Handler422ED0 writes marker21, reads operands **10→1** through4198D0, then calls486800 with `this=VM+4A884` and arguments1..10 in source order. No direct status writer, explicit timer, RNG or yield/control-bit write appears in this handler; nested reader/worker/consumer effects are not proved absent. It consumes84 bytes of fixed framing.

All ten sites have tags `[9,12,9,0,12,0,3,3,3,3]` and raw values `[0,2,3,1,4,1,1037408,1037409,1037405,1037406]`. They occur once each in SC0010/0050/0100/0110/0150/0200/0250/0300/0350/0400. **Logical870 is SC0200**; its site is byte53960, next54044. It is already part of those ten, not an eleventh call.

OpenMaid calls this a patterned surface-transition producer and claims type2/thickness/mode/delay/duration fields and wipe/strip modes. Those claims are secondary leads. This batch verifies the handler's reader order, operand width/framing, manager receiver and call target; it does **not** verify486800 record layout, validation/partial mutations, replacement/lifetime, finite start, manager pending/dirty, rendering or error behavior. Do not assign argument meanings beyond those supported by independently recovered worker evidence.

## 0x250 — same wrapper structure, different command producer

Handler422F60 writes marker21 and reads **10→1** through4198D0, but calls **4869E0**, not486800. Same arity/evaluation/receiver does not imply the same command contract. Framing84 bytes. The wrappers share4198D0 and receiverVM+4A884; a shared downstream worker/consumer is not established here.

All34 sites have tags `[9,3,3,0,9,9,9,9,0,0]`: local integer command identity, global integer references, immediate range count and timing words, and local integer endpoint references at positions5..8. This is an observed shape, not evaluated runtime values. Twenty calls occur in SC0050/0450/0470/0700/0720/4830/6250/6350/6750; fourteen additional calls are DEBUGADV/DEBUGADV3. Exact sites/values/hashes are in result.json.

OpenMaid claims a retained type3 directional effect with length/angle endpoint fields and mode0. Neither its prose nor its borrowed Himegari consumer establishes Kamidori native effect/clock/range/width/height/retirement behavior. Missing:4869E0 producer,486800 comparison and actual Kamidori retained-command consumer/dispatcher/error path proof. No direct handler timer/RNG/yield call proves nested absence.

## 0x234 — configure retained cyclic-axis channel; float-aware operands

Handler421C60 writes marker11. It reads **3,4,5** using float-aware419C30 and materializes each x87 result to **float32** before reading integer operands **2,1** through4198D0. Calls485ED0 with `(handle,period,axisX,axisY,axisZ)` onVM+4A884. Framing44 bytes. Do not turn all five into integer-reader operations or reverse all five simply because other graphics handlers do so.

Native485ED0 calls ensure484B40(handle), repeatedly acquires the retained ordinary record through484C70 on `(VM+4A884)+408`, then:

- OR record flags+0 with4.
- Reset record+214 to0.
- Write operand2's raw32-bit period word to record+228.
- Write the three materialized float32 words to record+244/+248/+24C, without a scale/division in this setter.
- Write manager+B574=1 (absolute VM+55DF8).

These seven stores are checked against current native machine bytes in selected-helper-bytes.json. The direct setter does not validate period/axis, branch on active flag or set B57C. Ensure/acquisition allocation/default/error effects are not thereby closed. The existing ambient225–226 research supports a cyclic rotation interpretation and a lazily sampled start; the full consumer/axis-angle/window/source integration is not newly proved here. OpenMaid's label `anim-start` is too general to substitute for this specific channel contract.

All21 sites have tags `[3,0,0,0,9]`. The first axis components are zero; the third comes from local integer2. Callers include **SC0050** in addition to the request's SC0100/0110/0610/1010/1510/6150/6460. Record initialization/ensure, full419C30 conversion/error/locale environment, periodic consumer behavior (including nonpositive/wrapped period), actual timing and partial failures remain open.

## 0x227 — query wrapper; float-writer destinations are not bit copies

Handler42B230 writes marker13. It reads **operand2 only**, via4198D0; calls484510 onVM+4A884 with that handle and four float-result stack addresses. If worker returns zero, it calls426750 to write **operand1=1**, leaving3..6 untouched. If nonzero, it writes float outputs through426CA0 in **3→4→5→6 order**, then writes integer **operand1=0** through426750. Framing52 bytes. Output locations may alias; do not batch the writes or publish success first. A writer failure can leave earlier outputs already published; no transactional rollback is established.

All twelve sites in SC0600/SC2060 use tags `[3,3,3,3,3,3]`, **including global integer output destinations**. Native426CA0 tag3 dispatch reaches426D16, calls557C30 on the float, and stores through the native integer codec/global bank. Its tag3 branch/call is independently checked in selected-helper-bytes.json. Therefore float results must be **converted**, not stored as IEEE bits or written to the float bank merely because the handler uses a float writer. General float-to-int boundary/rounding/error behavior remains unresolved in the existing557C30 research.

OpenMaid identifies the query as current rotation axis/angle from cloned retained-object fields+1EC/+1F0/+1F4/+204. The worker484510 copy/map/field/cleanup contract is missing from independently pinned native evidence consulted here. Neither those offsets nor its claimed no-target-read can be promoted from secondary prose. The direct wrapper's miss/success/write-order contract is established; full worker, writer errors, scratch state, alias/callback/lifetime and extreme conversion remain unknown.

## 0x22E — range rotation-target wrapper; four float-aware reads

Handler421940 writes marker13. Reads **3→4→5→6** through419C30 with float32 materialization, then integer **2→1** through4198D0. Calls479020 onVM+4A884 with six arguments in source order. Framing52 bytes. It is not a six-integer reverse-read handler.

The sole current ENG_Patched SC6400 site is absolute byte79784, next79836, all-immediate tags `[0,0,0,0,0,0]`, raw signed values `[0,700,0,0,1,0]`. This confirms syntax only, not actual execution/state/timing. Old external offsets belong to a different profile/convention and must not be reused.

OpenMaid calls this the range rotation target setter, with delay/duration, target axis/angle and a cleared one-shot start. Missing independent native proof:479020 embedded-range ownership/offsets, validation/matrix convention/zero axis, channel flags/dirty/pending/lazy clock, consumer/exception behavior. Direct handler shows no explicit wait/timer/RNG, which does not prove their absence in helper/dependencies.

## 0x027 — selector-to-mode4..8 wrapper; conditional rereads and timer

Handler41B070 writes marker9; framing36 bytes. Exact static order/branches:

1. Read operand4 via4198D0. If **signed<0**, error route. Otherwise read4 again; if **signed>4**, error route.
2. Read operand3. If **signed<1**, take immediate route. Otherwise testVM+A5198 bit08000000; if set, take immediate route.
3. Immediate route: read1; call43A3D0 onVM+1C38 with `(operand1,0)`; return. **Operand2 is never read.**
4. Timed route: read4 a third time, add4 (32-bit); read3 again; read1; call43CE80 onVM+1C38 with `(operand1,operand3,operand4+4)`.
5. If setup returns zero, return without setting control bit10 or reading2. If nonzero, ORVM+A5198 with10, read2, then call44C8C0 on **VM+63650**; return. A later read2/timer failure would occur after bit10 was published.
6. Invalid selector: format an opaque error via407AB0 intoVM+8 (bound0x400), call4034F0; no error string is inspected. Native disposition/unwind/outer routing remains unproved.

The sole current SC1050 call is absolute byte148208, next148244, tags `[0,0,0,0]`, values `[2,40,64,3]`. It selects native mode**7**, not the028 route's modes8..12. Fresh native jump-table entries43D64C show modes4/5→43D024,6→43D045,7→43D07B,8→43D098. Do not substitute028's staggered width algorithm for027's mode7.

Shared43CE80 first writes transition+2010/+2014=0, derives source/region sizes through device/profile-specific helpers, writes+2018/+201C bounds,+1FC0 source,+1FBC mode,+2020 count, then branches by native rendering profile. In profile engine+9D738=1, mode7 tests signed region height `(transition+200C - transition+2004)` divisible by count usingIDIV, failing through its opaque error path otherwise; success clears+1FB8 and presents through478160, returning1. These setup effects precede timer setup; do not assume rejection is side-effect-free. Width/height/count interpretation must follow the actual branch, not old prose calling the count a strip width.

The established bit10 pump from028 invokes44C950(VM+63650), applies EffectSkipOnClick forcing, services43D6B0 and clears10 when the worker completes. This supports a blocking transition interpretation but **mode7 tick/render/completion/cleanup**, other device profiles and native exception/fault paths are not verified by028's mode8/9 acceptance. No timer-zero default or completion formula is newly established for027 here.

## Publication, confidence and smallest missing proof

Each requester gets its own immutable Codex response pointing to these scoped findings and exact numeric evidence. All six dispositions are `partial`: complete contracts were requested, and retained wrapper/structural evidence cannot close helper/consumer/environment/error/dispatcher behavior. No opcode-index V status or runtime/progress acceptance is changed. Current approved Ghidra operation remains native-entry-check; it cannot export the missing workers. No unsafe historical exporter is resumed and no allowlist is silently expanded.

Prioritize a reviewed, pinned, numeric-only bounded worker-evidence operation covering486800/4869E0 and the relevant retained-command consumer, then484510/479020, with complete function boundaries and no scene text/assets. Separate027 mode7 consumer/error and234 ensure/cyclic dependencies can reuse existing scoped evidence before expanding. Such an operation needs the established source/pin/allowlist review; this response is not execution authority. Meanwhile the fixed framing, exact reader order and all79 authentic site metadata are immediately discoverable for Claude's own parser review, without guessed execution side effects.
