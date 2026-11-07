# Signed record lookup and getter accessor correction

The getter accessor **0x00484C70 takes one key-pointer argument**, with primary RET4. The reviewed 0x218/0x21A call sites push that pointer once. Two following words previously labeled arguments were saved registers. Earlier response `codex-response-57e9b707919445fd9912b41e896512b5` and its R2 model's cleanup12 assumption are withdrawn by a new exchange correction. The [previous note](VectorGetterWorkerContracts-Codex-2026-10-13.md) and source/results stay immutable. Their positive-zero miss and raw-word copy findings remain supported; the argument/cleanup description was wrong.

[Corrected getter R3](vector-getter-values-r3-codex-e4e30370dd054d69ae7ccc3449294994/result.json) passes **120 prepared cases**, 60 hit/60 miss, including overlapping/disjoint output memory and explicit ESI/EDI restoration. The accessor remains supplied in this model; corrected stack cleanup4 is independently established by the retained helper's primary bytes. The model stops at RET and does not prove complete caller ABI or actual object values.

## Shared lookup contract

The helper at **0x004522B0** reads sentinel H from treeReceiver+4, then root from H+4. Each visited node uses left link +0, right link +8, signed key +0xC and a byte sentinel marker +0x2F5. Its comparisons use signed branches. Starting with candidate H, it moves right if nodeKey<query; otherwise it records that node as candidate and moves left. After reaching a sentinel, it writes H to the supplied iterator destination if no candidate exists or query<candidateKey; otherwise it writes the candidate. It returns the destination pointer, with primary RET8.

For a valid strictly ordered unique-key tree, this is exact-key lookup after a signed lower-bound traversal. Native tree validity, uniqueness, sentinel construction and balancing are prerequisites, not established by this reader. Do not replace signed order with unsigned order. For malformed or concurrently mutated structures, equality is not an independent final native test; no permissive/default recovery is inferred. The normal reader makes no allocator/API calls or tree writes in the tested scope.

For 0x218/0x21A the treeReceiver is getterManager+0x408, so H is getterManager+0x40C. A returned H selects the three-positive-zero miss route. The similarly numbered cursor fields belong to a different owner.

## Accessor existing and absent paths

Accessor 0x00484C70 performs the same signed traversal. On a preexisting exact-key hit it returns **node+0x10**, without modifying the prepared tree. Thus the getter's raw source offsets are relative to that value area: 0x218 +0x18/+0x1C/+0x20 and 0x21A +0x24/+0x28/+0x2C. The getter still loads/stores the first output before loading the remaining two, whose loads precede their stores.

On an absent key, the accessor reaches a local-template copy and calls allocator/insertion helpers. Verification stops **before** that copy. No uninitialized template/default records, REP MOVSD direction, allocation failure, insertion balancing or pointer lifetime is invented. The earlier lookup followed by accessor therefore has a preexisting-hit contract only under a stable tree; a race or owner mutation between calls could reach the unresolved branch.

[Independent prepared tree tests](record-tree-lookup-codex-1a42b5dbdf68413691ceaa833a8285ef/result.json): **168 lookups, 39 existing accessor returns and 129 absent boundaries**. Four signed key sets (including empty, INT_MIN, negative, zero, positive and INT_MAX), left/right/balanced valid shapes and fourteen queries exercise boundaries/gaps and sentinel misses. Prepared tree memory remains unchanged. Primary memory addressing, short branch targets and RET immediates are checked; register operands otherwise use retained numeric disassembly. Byte-marker fixtures have valid isolated prepared storage; no arbitrary byte alias/fault tests are claimed. Cookie callbacks are supplied as returning. No host API, original/Unity execution, payload/string viewing or restricted investigation occurred.

Pinned read-only retained sources:

| Helper | Source SHA-256 |
|---|---|
| 0x004522B0 | `da528cb927928294e7a758a699fc4188947dcf1e4a326d9f5e7557c46414d70e` |
| 0x00484C70 | `29ba4617bdcd7f22118f5347bfbfec96602b19f7850a82e4e4eade5b5af9087a` |

Both are numeric helper files under `Tools/Artifacts/OpcodeBatch/native-sc0000-scene-bootstrap/`; only DISASSEMBLY was used. Native executable identity and fresh getter collection identity remain pinned. Readable caller/census and OpenMaid hypothesis boundaries remain in [wrapper survey](VectorGetterWrappers-Codex-2026-10-13.md) and [census](VectorGetterCensus-Codex-2026-10-13.md). No production inventory promotion or Claude-owned edits.

Next dependencies: compose these preexisting tree paths with the actual getters; separately recover native tree construction/update/lifetime and missing allocation/insertion helpers as needed, and matrix/timing owners for 0x226/0x228. C-016 loader remains first priority once independent X-005 review is available. Divisor guards and restricted investigations stay parked.

Reproduce `project_record_tree_lookup.py` and `project_vector_getter_values_r3.py` with `C:\Python314\python.exe -I -S -B` from their absolute workspace paths; both allocate fresh owned evidence.
