# Bounded initializer source check for `0x3B2A98` and `0x3B2A8C`

## Finding

The effective SYS4 entries `0x4544` (`INIT.BIN`) and `0x4505` (`IMINIT.BIN`) do not directly initialize either target in the bounded numeric instruction areas examined. `INIT` has 5 instructions; `IMINIT` has 814. Neither stream has a typed operand whose value is `0x3B2A98` or `0x3B2A8C`, and neither contains opcodes `0x61`–`0x64` that could directly bind/copy an alias or an inline integer array. This is a narrow negative result for these two entries, not evidence that either array is zero, absent, or uninitialized at runtime.

The Readable runtime index lists `0x3B2A8C` as a 20-cell integer family with a one-dimensional extent `type0:1`, and `0x3B2A98` as a 20-cell family with extent `type0:10`; those index shapes are useful search hypotheses, not proof of initializer contents. The same index associates `0x3B2A8C` with `BTRTN`, `CALCBTPARAM`, and several other scripts; it associates `0x3B2A98` with `ADDILLSUB` and `CALCILL`. No authored threshold or weight value was recovered here.

## Effective-source identity

The Readable script-file index maps `0x4544` to `ALF_ORIGINAL/DATA1/INIT.BIN` (144 bytes) and `0x4505` to `ENG_Patched/IMINIT.BIN` (23,044 bytes). Effective VFS resolution was checked with the pinned `VfsEntryProbe` executable and source, supplying only the game-data root and numeric ID under a 30-second timeout. `0x4544` resolves from `DATA1.ALF` and matches the Readable INIT candidate at SHA-256 `72A30BA25BF3B971AE53CFFF101BB9D6EB3017E569BC82B960A9FB752173475A`. `0x4505` resolves from loose `IMINIT.BIN` and matches the ENG_Patched candidate at SHA-256 `3AE30F46B777431B13FBE8F60AA544908A65DE981C5AAFB71A37F16ABC80A524`; the ALF_ORIGINAL IMINIT candidate differs (`D7B96CDC1B3D1DCC946F50DBD9BDAC02FEB80140F0E350B58B8B96DD60362EE6`) and is not treated as effective.

The audit hashes both source candidates, the index, conversion manifest, runtime index, VFS probe, native dispatch export, and native evidence note. It decodes instruction headers and typed numeric operands directly from candidate BIN bytes; it does not read or emit string/footer payload. Reproduce from workspace root:

`python "Doc/Game Systems/Combat/Modifiers/ThresholdOrigin/threshold-origin-audit.py"`

## Opcode and reference boundaries

The pinned native dispatch table maps opcode `0x64` to handler `0x00427880`. The native evidence record describes it as resolving a destination integer address and an inline-array word offset, reading the length prefix, then copying that many consecutive 32-bit integer cells. Opcode `0x61` binds an integer pointer to a base plus signed index; `0x62` uses the reverse index, and `0x63` binds a pointer to a resolved source address. These contracts explain why the audit also checks typed operands and alias/copy opcodes, not just scalar-write mnemonics. None of these four opcodes occurs in either selected initializer. Therefore no `0x64` destination or array record is attributable to these entries.

OpenMaidEngine source was not present in the workspace checkout (`OpenMaidEngine/OpenMaidEngine-develop` has no tracked source files), so it contributes no independent claim. Its possible memory-collection analogies remain hypotheses and are not used to infer the target arrays' values or defaults.

## What remains unresolved

The scans do not exclude an address computed through a different instruction family without the target literal in these entries, data-loader side effects, writes in another initializer, runtime mutation, or aliases established by prior state. Earlier bounded scans of `ILINIT` and `INIT2` did not find direct typed references; those negative findings likewise do not prove absence of computed aliases. The next useful dependency is a complete, numeric-only search over the remaining initialization call graph and any non-script data loader that writes these global ranges, followed by the specific consumer projections (`BTRTN` for `0x3B2A8C`; `CALCILL`/`ADDILLSUB` for `0x3B2A98`). Until that producer chain is found, authored values, defaults, and semantic enum names remain unknown. Do not substitute zero for missing provenance.

Later [29-source numerical startup search](../../../Tables/AffinityCoefficientsAndStatusThresholds.md) found explicit producers in patched AFINIT450D. This preserves the narrower INIT/IMINIT negative result while resolving the base authored-value question:12 coefficient cells and15 seven-column threshold rows.
