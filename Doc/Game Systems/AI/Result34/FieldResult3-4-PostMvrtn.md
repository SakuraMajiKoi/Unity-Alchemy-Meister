# FIELD result 3/4: post-MVRTN dispatch and first external calls

This bounded audit follows the numeric FIELD control flow after the MVRTN result gate. It establishes the exact result-to-local-helper dispatch and a conservative control-flow projection of each helper through its first cross-script call. It does not execute FIELD, interpret all helper state mutations, or claim a complete battle route.

## Source identity and reproduction

Readable indexes were checked first. The patched FIELD row is resource `0x4547`, 214,932 bytes and 8,563 instructions; MVRTN is resource `0x4482`, 2,828 bytes and 112 instructions. Read-only VFS resolves effective FIELD as `Original Translated Game/patch/FIELD.BIN`, SHA-256 `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4`; patched Readable and Ported copies match. The audit also pins the calls index (`5beabe19c6cca2dcaaa769b36e3622c5282600bcc20cd7cea75ad8600c5d7b44`), opcode metadata (`a6cdf9406a566ca8e4182ad127fe5fb166bd457dd9989af67f82914823485ec4`), VFS helper (`48d3fd3efac1c7f14b4fee214ad4899c624f18017f87aa75f3005f2629addf1d`) and effective `SYS4INI.BIN` (`0f061f10505631b10da734b090f6f424247fd95c96c4121ad823c837b7cbc652`). No script listing text, strings, footer, protected content, or native executable was read for this audit.

Run from the workspace root, selecting a new result directory each time:

```powershell
python -B "Doc/Game Systems/AI/Result34/audit_result34.py" result-05
```

The successful [result](result-05/result.json) includes pins, audit-source hash, operand-target checks, zero dropped-state counts, reached opcode inventory, helper entries, reachable external call sites, shortest projected paths and return offsets. The [initial failure](result-01/failure.txt) is retained: its index assertion expected an incorrect FIELD file-index row and failed before tuple interpretation. The corrected check validates the effective patched row and MVRTN row. No prior artifact was overwritten.

## Caller gate and result selection

At FIELD word `0x538B`, `A0 G[0x428D], -1, 0x5395` has two routes. A nonzero `G[0x428D]` falls through to the jump at `0x5392`, which goes directly to the result dispatcher at `0x53A8`; it skips the call to MVRTN and dispatches the already-held `G[0x4289]`. Zero continues setup, including the local calls at `0x539F` and `0x53A2`, then external `call-script 0x03` at `0x53A5` invokes resource `0x4482` (MVRTN). The direct calls index independently names this target MVRTN.BIN.

After that script call returns, FIELD compares `G[0x4289]` in this order:

| Test | Passing value | Local helper | Meaning established here |
|---|---:|---:|---|
| word `0x53A8` | 4 | `0x53B6` calls local word `0x5DC5` | result-4 branch |
| word `0x53BC` | 3 | `0x53CA` calls local word `0x5894` | result-3 branch |
| word `0x53D0` | 2 | `0x53DE` calls local word `0x579C` | result-2 branch, outside this audit |

Each equality test writes a local temporary; `A0` treats nonzero as its selected branch and `-1` as fallthrough. The helpers at `0x5894` and `0x5DC5` are same-script `0x8F` subroutines, not external script calls. Native `0x8F`/`0x05` call-return stack behavior is reused from the already reviewed [NativeOpcodeEvidence](../../../NativeOpcodeEvidence.md#opcodes-0x8f-and-0x5-same-script-callreturn), pinned at SHA-256 `d6fc2eb515c0b3c497e18554285149c21c8b7d1ba36acb94a32e38c7a5352ae8`; this task did not perform fresh Ghidra/PE analysis.

The preceding RNG owner is MVRTN: for each eligible row entry it draws bound 100, then invokes that row's selected method only when the draw is below its threshold; it stops when a method leaves `G[0x4289]` nonzero. In the separately pinned method bodies, M061/result 3 draws once from its retained compatible-target list when nonempty, while M071/result 4 draws once from its surviving action/cell candidate list when nonempty. Those draws happen inside MVRTN before FIELD reaches the result helper. See [MVRTN policy](../MvrtnRulePolicy.md), [M061](../ActionMethod061.md), and [M071](../ActionMethod071.md). Their helper inputs and dynamic route reachability remain outside this FIELD-prefix projection.

The preceding RNG owner is MVRTN: for each eligible row entry it draws bound 100, then invokes that row's selected method only when the draw is below the authored threshold; it stops when a method leaves `G[0x4289]` nonzero. In the separately pinned method bodies, M061/result 3 draws once from its retained compatible-target list when nonempty, while M071/result 4 draws once from its surviving action/cell candidate list when nonempty. Those draws happen inside MVRTN before FIELD reaches the result-3/result-4 helper. See [MVRTN policy](../MvrtnRulePolicy.md), [M061](../ActionMethod061.md), and [M071](../ActionMethod071.md). Their helper inputs and dynamic route reachability remain outside this FIELD-prefix projection.

## Bounded helper projection

The audit decodes all 8,563 indexed raw tuples from effective FIELD bytes, then starts at each selected helper. Its graph walk explores both targets of every `0xA0`, takes `0x8C` jumps, pushes/pops the same-script `0x8F`/`0x05` stack, advances other opcodes linearly, and stops each path at the first opcode `0x03` external script call. It asserts literal type-0 targets for traversed jumps, branches and local calls, and literal type-0 resource IDs at external calls. The traversal records and asserts zero invalid PCs, invalid target types/PCs, depth-limit drops, and path-limit drops. Thus the explored script CFG is complete under this opcode control-flow model; it intentionally over-approximates conditions rather than supplying guessed globals. Every reported external target is cross-checked against the numeric script-call index.

For result 3 (`0x5894`), the reachable first external sites are `DRAWCHP.BIN` at word `0x5A12` and `SETADVFLAG.BIN` at `0xA765`. The shortest over-approximate path reaches `SETADVFLAG` after 11 instruction visits; a different gate path reaches `DRAWCHP` after 68. Helper-return sites are `0x5D3B` and `0x5DC4`.

For result 4 (`0x5DC5`), reachable first external sites are `CALCOCC.BIN` at `0xA461` (shortest path 9 visits), `DRAWCHP.BIN` at `0x5FBA` (18), `SETADVFLAG.BIN` at `0xA765` (18), `DRAWCHP.BIN` at `0x8F85` (76), and `DRAWCHSTATE.BIN` at `0xBC14` (81). Return sites are `0x5E95`, `0x68E3`, `0x6914`, `0x69F3`, and `0x6A98`. These are possible first boundaries under independently relaxed branches; they are not an observed ordered route.

No opcode `0x60` site is reachable before any first external opcode `0x03` boundary in either helper. This establishes only that the numeric result-dispatch/helper prefix has no reachable direct CRT draw before handing off to another script. It does not constrain RNG inside MVRTN or its selected method, before the result helper, after the external call, through native services, or on another thread. The helpers do reach graphics/service opcodes (inventory retained in the JSON); the CFG advances these instructions linearly, so their native side effects are not modeled. The native opcode-`0x60` order and per-thread CRT limits are in [NativeRngContract](../../RNG/NativeRngContract.md). Existing MVRTN/M061/M071 contracts establish their own draw sites; combining them with these FIELD boundaries is a static ordering relationship, not a live route trace.

## Confidence and limits

Verified: effective byte identity; raw caller dispatch tuples; result 4 → `0x5DC5`, result 3 → `0x5894`; both helpers' reachable first external call sites under two-way conditional exploration; zero reachable direct opcode-`0x60` sites before those boundaries.

Inference: the listed first external sites are the possible initial handoffs for a helper route. Additional condition and state facts can narrow them, but no route inputs were assumed.

Unknown: which input/state gates choose each helper path; exact writes/arguments and effects inside the external scripts; external/native callback RNG; seed/thread interleaving; whether the `G[0x428D]` bypass reuses a result from a previously entered MVRTN frame; and complete route ordering. This is not a result-name enum or proof of a battle execution.

OpenMaidEngine's SYS4422/SYS4433 opcode reference confirms the cross-revision distinction between external opcode `0x03` and same-script `0x8F`, but is only a hypothesis source. The pinned effective FIELD bytes and reused Kamidori native evidence are authoritative here; OpenMaid labels do not supply the result semantics.
