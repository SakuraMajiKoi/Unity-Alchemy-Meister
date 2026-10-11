# Opcode 0x13F: bounded bit query

Verified against the hash-pinned PE32 executable `Ported Game/Original Game/age.exe`, SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. Native handler is `0x0042A7F0`; the fresh audit covers bytes through `0x0042A863`, including the error branch after the first return. The earlier [NativeOpcodeEvidence](../../NativeOpcodeEvidence.md) gives the normal formula; this contract additionally specifies evaluation order and invalid-index behavior.

Operands are `(destination, value, index)`. The handler first sets the active frame's progress field to7 (`0x42A801`), reads operand3 (`0x42A810`), and compares its unsigned32 representation with31 (`0x42A817`, `JA` at `0x42A81A`). Valid indices are exactly0..31. Negative signed indices and indices≥32 take the error path before reading operand2 or writing operand1. There is no modulo32 normalization for an invalid index.

For a valid index, operand2 is read next (`0x42A820`), then the handler computes `value & (1u << index)`. `NEG; SBB EAX,EAX; NEG` at `0x42A832..0x42A836` normalizes the masked value to0 or1. The operand1 writer is called at `0x42A83B`. This handles bit31 in the same way as other bits, including signed negative values.

The invalid path prepares an opaque native diagnostic and calls `0x4034F0` at `0x42A85C`. The handler itself has no destination write on that path. The broader error manager's effects and return/termination policy remain unknown here; do not infer a complete error ABI from the handler's local return.

MVSEEK's selected usage at body word `0x4D4` (file byte `0x138C`) queries a row/word in `G1EC65` through a local pointer, with local18 as bit index. The preceding table lookup is width100. This proves a normalized query, but does not prove that every caller index is valid or recover the full meaning/initialization of that grid. See [movement investigation](../RNG/Routes/FieldConsumers/Movement/MVSEEK-Field8-and-StoredRollOrdinal.md).

Reproduce: `python -B "Doc/Game Systems/Opcodes/audit_check_bit.py" NEW_RUN_NAME`. The run creates an exclusive new owned output folder; [bit-01/result.json](bit-01/result.json) contains40 synthetic valid/invalid cases and15 fresh native instruction checks. These are static/equation proofs, not native VM execution. The audit verifies the executable hash before inspecting code; it does not inspect diagnostic text or decode assets.

Comparison sources: the Readable BIN script index and the pinned MVSEEK numeric listing locate the authentic call site; the existing Ghidra export is `Tools/Artifacts/OpcodeBatch/native-12C-140/opcode-13F.txt`. A scoped search of `OpenMaidEngine/` yielded no files in this workspace, so no cross-engine semantic claim is made.
