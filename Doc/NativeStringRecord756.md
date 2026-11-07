# Native numbered-load string and record writes756

Normal string assignment/growth and graphics-record construction/insertion now have bounded numeric contract tests joined to their mode3 call sites. This is verification tooling, not a new runtime build or a session-adoption permit. Runtime753B still refuses at B7 after its existing private callback prefix.

## Native contracts and loader joins

At4108B6,40FAA0 passes the measured saved-string length and sourceEDI into40AA90 on the active1C-byte CString bank57F30. The earlier mode3 clear sets each admitted destination's logical length to0. Consequently the helper's source-in-old-logical-range test cannot succeed: the range is empty, even if source and buffer addresses coincide. This discharges40A940 for this cleared assignment only. It does not prove source lifetime, allocation validity or general overlapping assignment semantics.753's bound/count admission is still required so each saved destination was cleared.

40AA90 selects inline storage below capacity10hex and heap storage otherwise. On the admitted no-growth route it copies exactly the requested bytes, publishes the length and writes the terminator; zero-length assignment still writes length/terminator. Requests beyond capacity call409990. That helper rounds with OR15 unless it exceedsFFFFFFFE, considers old capacity plus its half, and saturates the growth choice atFFFFFFFE. Arithmetic tests compare native MUL/shift/branch instructions with independent integer division and boundary expectations. This is a capacity rule, not a guessed runtime default.

409990 calls408F40 with capacity+1.408F40 returns0 for size0, otherwise calls the already studied55768D wrapper; a null result reaches557F8C exception construction. It does not silently succeed. On successful growth the helper copies the old logical length, frees old heap storage only when capacity>=16, publishes the new pointer/capacity/length and terminates it. The numbered-load route's cleared length means no old content copy; the subsequent assignment copies the saved bytes. Tests use explicit synthetic55768D/free/copy contracts.754/755's normal heap/lookup facts are reusable within their preconditions; actual heap aliases/lifetimes and failure delivery are not newly established.

At410A58 the loader copies185DWORDs into a stack pair after the record ID.410A7A calls40AF50 with ownerVM+4AC8C;410A8D calls40AB90 on the same owner. The bool0 pushed before allocation remains on the stack across40AF50's RET4 and is consumed by40AB90's RETC. This is the tested insertion mode.

40AF50 requests2F8hex bytes through55768D. A node contains three header pointers(12bytes), key(4),185DWORD record(740), color/sentinel word(2) and an untouched2-byte tail.40AC70 performs the key/record copy; it does not resolve textures or interpret the record. Insertion40AB90/409B40 and rotation/predecessor409120/409180 maintain signed ID ordering and red-black links. Duplicate IDs free the new node and retain the existing node/payload. F03's conservative duplicate refusal stays unchanged; all existing admitted corpus/reader limits remain in force. This does not declare duplicate-format compatibility accepted.

Logical writes are confined in the modeled successful route to the destination CString/buffer, new node, owned tree metadata/links, result pair, temporary stack and temporary FS chain. Physical nonaliasing between those owners and caller/audio/resource memory still needs binding. Node payload construction does not prove resource restoration, graphics publication or whole-caller preservation. Keep X08/X10/R02/A16 and the remaining virtual/resource/clock/backend receivers open.

## Evidence and verification scope

Seven prior exports were reused only after successful job/retired-process/hash/instruction-count checks. Two fresh fixed trusted-Ghidra jobs collected409990 and408F40:127new instructions,40safety checks,all8owned processes retired. The combined nine-function inventory has675listed instructions and no direct-CFG fall-off/outside conditional target. Listing coverage is necessary, not transitive semantic closure; exception handlers/catches are not admitted as no-ops.

The research MCP identity matches its existing limited20-function catalog; these additional helpers are not claimed available through it. Darkshade's save-collection analysis and OpenMaid's NativeGfxSaveLayout/NativeNumberedSaveCodec are pinned secondary framing leads, not allocator/tree ownership evidence. Readable script index was consulted for scope: this is engine-native restoration, no new authored BIN investigation or protected source admission. No Darkshade tool, TEMP/wiki output, protected text/CG/voice/thumbnail pixels or original executable was executed/viewed.

- HelpersA:255670assertions/6768cases;747tree orders including all six-key permutations, signed extremes, ascending/descending and deterministic shuffled orders. Independent sorted-key, parent, acyclic, color/black-height, count/min/max, raw payload and duplicate-retention checks; normal ABI/FS and bounded string writes.
- GrowthA:1048assertions/168cases with explicit408F40 boundary/contract.
- GrowthB:1048assertions/168cases through the actual408F40 numeric body, stopping at55768D for large arithmetic probes and using successful synthetic allocations for joined assignments.
- AllocatorA:59assertions/17cases; zero-size/success ABI and explicit557F8C null-allocation frontiers for string/node allocation.

Total257825assertions/7121cases;597distinct numeric instructions visited. This is not native CPU/OS execution, exhaustive all-length/alias/error coverage or257825independent restoration requirements. A/B proofs retain their separate scope. Free hooks record the call and preserve synthetic bytes; they do not model deallocation/lifetime. All synthetic addresses/bytes/capacities are test inputs, never game defaults. Unknown instructions/calls/accesses refuse.

One avoidable missing evidence-filename lookup was recorded and corrected by filename discovery. No native job or numeric suite failed. No unchanged failed command was retried. Primary owned this bounded work; no subagent was spawned because resolved identity for a new delegated session was not established.

## Acceptance and continuation

No runtimeC#changed.753Bsource/binary pins and immutable fixture identities are rechecked at sealing; no redundant Unity rebuild, player run or new frame sample. Existing753B13-site plan/private12-instruction prefix/B7guard remains its integration scope. FB-091 retains8frames>16.67ms,2>=33ms,max105.012ms;339.0993ms private preparation is not full load readiness. Full callback/AE/outcome verification/adoption/resumed gameplay/writing/2s/33ms gates remain open.

[Full persistent checklist](SaveLoadChecklist.md) v65 retains all121IDs,states,targets and discovery parents:38scopedDONE/83outstanding/15blocked.83start+0new-0closed=83end. No new independent requirement was exposed; the narrowed contracts remain under existing M05/M07/X08/R02/A16/L03/U04 requirements. Graph completeness remains unestablished. Implementation, component verification, integration and actual resumed-gameplay acceptance stay independent.

Agent test:257825bounded assertions/7121cases plus40safety checks/two fresh static jobs; no resumed-gameplay claim. Current User test **optional**: existing709C `Play Workshop Mode Development.cmd` → System → Save/Load pages → Return, menus only. Next actionable step: bind the normal string/tree write sets to the private candidate and retained caller ownership graph, then discharge the next unproved normal40FAA0receiver before admitting B7; do not expand cold CRT/error graphs as automatic successful-load prerequisites.
