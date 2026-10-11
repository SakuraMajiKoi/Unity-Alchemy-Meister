# FIELD local `0x2F54`: bounded entry and reset ownership

This note answers who directly writes the status local, when the literal-zero assignment can execute, and what incoming values the nearby checks accept. It does not assign a gameplay name to the local or claim a complete census of computed aliases/callers.

## Source identity and reproduction

The Readable script index maps FIELD to resource `0x4547`, with 8,563 indexed instructions. Effective FIELD is `Original Translated Game/patch/FIELD.BIN`, 214,932 bytes, SHA-256 `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4`; `Ported Game/Original Game/patch/FIELD.BIN` and the Readable binary copy match. The indexed numeric listing hash is `4528f9af3d7e37e8f4eecd7aab6005c8e1bbe9b4988212b408980f8c34f55bf3`.

The read-only VFS check reuses the pinned [equipment-modifier audit helper](../../Tables/equipment-modifier-audit.py), SHA-256 `48d3fd3efac1c7f14b4fee214ad4899c624f18017f87aa75f3005f2629addf1d`. The audit also pins effective `SYS4INI.BIN` SHA-256 `0f061f10505631b10da734b090f6f424247fd95c96c4121ad823c837b7cbc652`, a dependency of the helper's source/VFS proof. It verifies the helper's VFS probe and source pins, then invokes its probe with only the effective root and `0x4547` (no output argument; 30-second timeout). It decodes exactly the 8,563 indexed little-endian instruction tuples beginning at byte `0x3C`; it never opens the disassembly text or decodes the script's string/data tables.

Run from the workspace root:

```powershell
python -B "Doc/Game Systems/AI/ReturnStatus/audit_local_2f54.py"
```

The latest retained output is in [review-01](review-01/result.json), with captured stdout/stderr and the audit source hash. It is a fresh audit result, not a replacement for any earlier evidence.

The first audit invocation imported the pinned helper without bytecode suppression and created ignored `Doc/Game Systems/Tables/__pycache__/equipment-modifier-audit.cpython-314.pyc`; it was left intact after review. The audit now sets `sys.dont_write_bytecode` before import, and the reproduction command uses `-B` to prevent another cache write.

## Direct local writes

Raw instruction tuples establish ten direct literal `MOV` assignments to local integer slot `0x2F54` in this body:

| Body word | File byte | Raw assignment |
|---:|---:|---|
| `0x145E` | `0x51B4` | `L[0x2F54] = 0` |
| `0x2BE9` | `0xAFE0` | `L[0x2F54] = 1` |
| `0x88FC` | `0x2242C` | `L[0x2F54] = 1` |
| `0x93AE` | `0x24EF4` | `L[0x2F54] = 1` |
| `0xA7C6` | `0x29F54` | `L[0x2F54] = 1` |
| `0xA7D2` | `0x29F84` | `L[0x2F54] = 1` |
| `0xA882` | `0x2A244` | `L[0x2F54] = 1` |
| `0xA9A8` | `0x2A6DC` | `L[0x2F54] = 1` |
| `0xA9DA` | `0x2A7A4` | `L[0x2F54] = 1` |
| `0xAD19` | `0x2B4A0` | `L[0x2F54] = 1` |

The audit checks the full instruction body for these literal MOV destinations and for competing first-operand destinations in the arithmetic/test family `0x50..0x5F` and bit-test `0x13F`; it finds no other such destination. It also counts typed operands naming pointer-variable slot `0x2F54` separately from local-int slot `0x2F54`; that pointer slot is a different store and its operand count is not an alias count. A bounded scan of address-producing opcodes `0x61`, `0x62`, `0x63`, and `0x12C` finds zero operand-2 bases typed as local-int slot `0x2F54`. The body has ten `0x1B0` block-copy sites, but their runtime pointer targets are not proven here. Other computed paths, native memory writes, other resources, and external callers can still affect the local; the direct-MOV census does not exclude them.

## Entry checks and the one zero assignment

Offsets below are body words; file byte offset is `0x3C + 4*word`. After the internal call at word `0x13BE`, the `A0` at `0x13C1` tests local `0x2F54`: any nonzero value selects target `0xC5A8`; zero selects the `-1` fallthrough. Later, word `0x13DF` compares the local to exactly 1. Word `0x13D8` computes `G[0x2A2DDF] > 0`; word `0x13E6` ORs that result with the equality result; and word `0x13ED` selects target `0xC5A8` when either is nonzero. These are raw branch conditions, not labels for why a status was produced.

After the calls ending at word `0x144A`, word `0x1452` tests the then-current local `0x2F54`, selecting target `0xC5A8` for any nonzero value and falling through for zero. Only on that zero fallthrough does FIELD execute `MOV L[0x2F4E],0` at `0x1459`, then the sole literal reset `MOV L[0x2F54],0` at `0x145E`. Thus this instruction cannot clear a nonzero value present at the check; it branches around the assignment. The audit fixtures cover values `0`, `1`, and `7` at the check; only zero reaches the reset path.

Afterward, word `0x1484` compares local `0x2F54` to exactly 1. The following `A0` at `0x148B` branches to `0xC5A8` for equality; otherwise the body executes one-unit `sleep` at `0x1492` and jumps back to the input-type check at `0x1483`. This bounded branch is consistent with a status check around a wait loop, but does not make A753 itself a wait routine. The existing [A753 contract](../CallbackReturnState.md) proves that A753 dispatches callbacks and leaves its local return status sticky; it does not prove what all callbacks do or establish which caller initialized this local.

The direct set-to-one sites at `0xA7C6` and `0xA7D2` lie inside A753's bounded body, matching the documented sticky status writes. The other seven assignments are separate FIELD body sites. Their exact direct offsets and literal values are verified; the audit does not infer authored result names from nearby data or comments.

## Frame lifetime and evidence limits

Native `0x8F` (`0x0041DCB0`) is same-script subroutine call and `0x05` (`0x004184F0`) returns through that frame's return stack, so local `0x2F54` is shared across those internal calls. Native `0x08` can reactivate a prepared script context while retaining its local store; a reset must be established from script control flow rather than assumed at each activation. See [NativeOpcodeEvidence](../../../NativeOpcodeEvidence.md#opcodes-0x8f-and-0x5-same-script-callreturn) and the existing callback-state contract.

OpenMaidEngine at commit `593a48c5b2a941863e12b388f7ad70894cee9e89` has an [opcode reference](../../../../OpenMaidEngine/OpenMaidEngine-develop/docs/opcode-reference.md) that records the matching `0x8F` call as intra-script for SYS4422/SYS4433, while its `0x05` return entry is catalog-only for SYS4433. That cross-revision reference does not identify FIELD local `0x2F54` or provide evidence for its initialization; the Kamidori native handler evidence above is the authority for call-frame sharing.

The audit's address-producer scan is limited to direct base operands in these four opcode families. It does not establish that no computed alias exists and does not resolve the ten block-copy destinations. It also does not prove which external route enters this FIELD body, whether a specific active frame is fresh or retained, or how other scripts/native code may write through aliases. The bounded verified result is one explicit zero assignment guarded by an already-zero status, nine explicit set-to-one assignments, and the stated consumers.
