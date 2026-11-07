# Ordinary string-record reader pointers

Partial advance for the urgent generic string-operand request. These direct-record routes are separate from integer-to-text expansion, the unresolved float formatter, literal copying and the 425750 object resolver.

[576 prepared cases](string-record-reader-routes-codex-cbff28b189bf439e92a9b8932d509181/result.json) execute the selected normal paths of retained 418FF0 with synthetic empty string headers. No original string, scene payload or character buffer was decoded, read for viewing or copied into the fixture.

For VM V and active frame F, the existing operand cell contract is unchanged: frame stride 120, operand pointer field 0x57FB8, cell stride eight, tag at cell−4 and index payload in the cell.

| Tag | Record source | Address computation |
|---|---|---|
| 5 | Global record bank at V+0x57F30 | Bank + 28×index |
| 8 | Global record-pointer bank at V+0x57F48 | Dereference bank + 4×index to obtain record |
| 11 | Local record bank at V+120×F+0x57FDC | Bank + 28×index |
| 14 | Local record-pointer bank at V+120×F+0x57FE8 | Dereference bank + 4×index to obtain record |

All four paths compare the record's unsigned 32-bit capacity at +0x14 with 16. Capacity below 16 returns the existing record address as the inline buffer pointer; otherwise the first DWORD supplies the heap-buffer pointer. The selected paths make no helper call and do not copy or normalize character data. This is pointer identity evidence, not an ownership transfer or lifetime contract.

Fixtures vary three frames, three bank indices, four operand positions and capacities 0/15/16/32. They compare returned addresses with independently specified record/heap expectations and verify the three prepared header words are unchanged. The empty synthetic headers establish branch/address behavior only; they do not prove native constructor defaults, nonempty contents, terminators, encoding, string length or buffer allocation validity.

[Separate field audit](string-record-reader-fields-codex-4edc2e0e6cb7421ba532bf5a5b5a94d8/result.json) checks 16 exact memory references, four 32-bit comparisons against 16 and four carry branches to the inline return. These checks reuse the pinned [10493-site primary identity](numeric-identity-codex-63ac46132b184ed7b19a6b7afd927cad/result.json) and R8 export `c063f302663ce2b3752637de1e1920b5dbcfbd318048a356d508a3111a0273e5`. The projection shares the reviewed CPU/annotation model with earlier tests; it is not an independent hardware decoder or native runtime oracle.

[Current managed source observation](string-record-source-observation-codex-77468e3e50534d1b9b86ffe0b5a156ed/result.json) pins Sys4Vm.cs SHA-256 `5e3946acab801d2c17277e01f7ba13e7a90e70d42faf5bb08caed9f9fcc243dd` and selected method snapshots. At that snapshot, ReadOperandText delegates tags 5/8/11/14 to ReadString; direct records use global/local string tables and pointer records use ReadStringPointer's stored bank/index abstraction. This source observation is consistent with those valid-data route kinds, not evidence of native allocation, capacity, alias or lifetime parity. Managed missing-entry defaults are outside the prepared native scope. No Claude tests or runtime were run.

Readable indexes/source-correlation guidance and local OpenMaid reference source were consulted as navigation/secondary context. No new BIN offsets, effective VFS claims or external implementation semantics were accepted here. Only local native and managed snapshots support the findings above.

Still unknown: bank/pointer producers, actual record/buffer lifetime and invalidation, cross-frame aliases, reentrancy, hash/caller copying, undefined/missing data, literal route and object resolver contracts, float formatting and canonical runtime integration. Reported restricted investigations remain parked. No opcode verification, implementation or production acceptance count changes.
