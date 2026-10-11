# Native0x12F signed stable ranking contract

This is independent static verification of the sort used by RTN_B001. Native dispatch gives handler `0042A210`; pinned age.exe SHA-256 is `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. The inspected control-flow span is `0042A210..0042A448`, including the branch target **after** the first RET at `0042A433`; stopping disassembly at the first RET would omit the stable insertion case. Existing Ghidra artifact is `Tools/Artifacts/OpcodeBatch/native-enemy-turn-12f/opcode-12F.txt`. Readable RTN_B001 supplies the authentic call site; OpenMaid sort labels remain comparison leads rather than authority.

Run `python -B "Doc/Game Systems/Opcodes/audit_sort_rank.py" NEW_RUN_NAME`. [sort-01/result.json](sort-01/result.json) pins the complete inspected range, checks nine critical machine-instruction sites and four operand4 reader sites, and compares a direct insertion-sort projection with an independent stable sorting equation over28 fixtures. No native/game/runtime code is executed. This does not close the complete handler ABI, error/allocation or alias domains.

## Operand and state order

The four operands are destination index span, first key span, second key span, count. The handler sets current context progress to9, resolves operand1 address, resolves operand2 address, resolves operand3 address, stores those pointers into process-global scratch at `005C90E4`, `005C90E0`, `005C90DC`, then **writes raw DWORD0 to destination[0] before evaluating count operand4**. It initializes an outer index to1.

For stable disjoint spans and positive count n, it insertion-sorts logical indices0..n−1 by the signed key:

`key(i) = wrap32(first[i] + second[i])`

The native key reads decode the engine's integer storage codec before adding. At `0042A35C/35E`, both sums wrap via native32-bit ADD. At `0042A360/367`, a signed comparison leaves the earlier item in place when earlierKey≤newKey. Otherwise the earlier index is shifted one position right. Equal sums retain input order; no secondary tie comparison is performed. The original logical index is the sorted payload.

After ordering, a second loop encodes each output index through the native integer storage codec. Thus a game-level consumer reads logical sorted indices, despite temporary raw internal index storage. RTN_B001 then uses those sorted indices to select from its separate candidate-ID bank.

Count operand4 is **read repeatedly**, at native reader-call sites `0042A276`, `0042A3AA`, `0042A3CC`, `0042A41E`. A single immutable-count snapshot would discard this evaluation order. The concrete B001 disjoint-bank use allows a fixed count for the scoped equation fixtures; aliasing count/key/output storage or a side-effecting operand requires additional recovery. Process-global scratch also means this handler is not independently reentrant merely because VM locals are separate; native scheduling of concurrent calls remains unproved.

## Boundary and independence limits

There is an unconditional raw destination[0] write even for nonpositive count; the final encoding loop then has no positive count to encode that slot. Do not normalize this path to a no-op or claim destination[0] is logical zero. B001 guards its call on nonzero eligible count, so this native edge does not occur on its ordinary no-candidate path. Negative count and overlapping spans are outside the tested positive-count projection.

Fixtures cover equal keys, reverse order, alternating duplicates, negative signed keys and overflow of the two-key sum. A sum crossing the signed boundary can reorder ahead of a numerically large positive unwrapped sum. These fixtures validate the recovered comparator/insertion equation, not live execution or all operand codec cases.

This native stable-sort contract does not establish B001's candidate construction. Its separate raw script must prove whether candidates are compacted, which counter indexes stored rolls, and the actual count passed. The initially handwritten family equation confused candidate and eligible counters; it was rejected during primary review and is retained in that family's correction record.
