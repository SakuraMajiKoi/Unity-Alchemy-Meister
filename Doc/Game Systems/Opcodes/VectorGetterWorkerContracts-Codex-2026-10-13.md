# Neighbor vector getter worker contracts

Independently reviewed count-corrected getter R3 profile completed in fresh owned attempt **914b5fb142bc4194b613a7f508ff65e2**, PASS. [Exact verification](reviewed-fixed-export-identity-codex-a3068a5806134dea933895282d95f14a/result.json) checks four fixed windows and **268 primary sites**, with no unresolved edges in these workers. Opaque called helpers, external matrix implementation and errors are not thereby closed.

Two42-row workers are paired with already primary-verified wrappers:

| Opcode | Worker | Hidden return arguments | Accessor-relative source fields |
|---|---|---|---|
| 0x218 | 0x004861F0 | output-vector pointer, integer key | 0x18,0x1C,0x20 |
| 0x21A | 0x00486180 | output-vector pointer, integer key | 0x24,0x28,0x2C |

Both call lookup0x004522B0 on M+0x408, passing a local iterator destination and pointer to the key parameter, and compare the resulting iterator to sentinel M+0x40C. These are the **getter manager's** members, not the cursor owner's similarly numbered fields.

On supplied lookup miss, workers write three binary32 **positive zero** words and return the output-vector pointer. This differs from0x227's previously verified miss route, which returnsfalse without output writes. Do not generalize one family member's miss behavior to others or substitute scale defaults of1.

On hit, both call0x00484C70 on the same M+0x408, supplying &key,0,0. The helper's returned pointer supplies the fields listed above; no value/formula/ownership meaning is inferred from the offsets. Worker copies raw32-bit words, not recomputing a transform or rounding floats. Copy order: load first word/write first destination, then load **both** remaining words before writing their destinations. Valid overlapping-source/output fixtures therefore depend on ordering; this is not always a simultaneous snapshot copy.

[Frontier fixtures](vector-getter-frontiers-codex-3d517853db66475ab8685509f4d11137/result.json) verify24miss/24hit-boundary cases, stopping before484C70 on hits. [Value R2 fixtures](vector-getter-values-r2-codex-b26cabdad4a1456992598a9782fd50e6/result.json) add **120 prepared cases**,60hits/60misses, with disjoint and overlapping buffers and separately authored ordered-copy equations. Lookup/accessor/stack cleanup, valid memory and incoming nonoverflowingx87stack remain supplied; no helper implementation, allocator/lifetime, native FP faults or live output behavior proved.

The other two92-row workers,0x004843F0 (0x226) and0x00484590 (0x228), call the same lookup plus clone/cleanup helpers, matrix thunk0x0049224C,0x004772F0 and an opaque error path. Their three floating outputs are copied from locals after those dependencies. They cannot inherit the two simple workers' raw-field or zero-miss semantics. Matrix and transform owners need independent contracts before an oracle/implementation claim; no matrix API identity guessed.

Existing Readable/census/wrapper/OpenMaid observations remain in [the wrapper survey](VectorGetterWrappers-Codex-2026-10-13.md) and [family census](VectorGetterCensus-Codex-2026-10-13.md); static frequency is not runtime hotness and OpenMaid names are hypotheses. No native original/API/Unity execution or protected payload exposure. Native verification/production counts unchanged. The next shared dependencies are4522B0,484C70 and applicable matrix/record owners; C-016 cursor loader remains first priority once X-005 review arrives.
