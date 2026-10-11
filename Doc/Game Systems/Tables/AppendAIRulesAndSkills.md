# Append AI source identities and conditional merged tables

The base-only VFS limitation is bypassed with the existing **LegacyProbe metadata mode**, not by modifying it. [Source resolver](audit_append_ai_sources.py), [six-source identity result](append-ai-01/result.json). It supplies exact local ordinal, `-` for null output directory and AAI index name; selected archive slices stay in memory. Only target entries are requested. Root/patch overrides use the pinned read-only VFS precedence; Mods/Remaster roots are asserted absent. Loose sources receive an additional two-argument VFS identity check. Binary/DLL/source hashes, index hashes, offsets, lengths, archive-entry hashes and effective hashes are retained. This proves data identity/selection for this installation, not native mount invocation.

| Namespace | RTINIT effective SHA256 / source | SKINIT effective SHA256 / source |
|---|---|---|
|1|`536fdab139e495c3157baada078780e5aebc17163f978819676de72fb99fe8ad` / archive|`0fd4d105b19265e18ac4e119804ce7dfe06739be588f12d70179f9cd682b8352` / root loose|
|2|`7714192289df4529ae36988f04ae8873db4aedc2b15cc54ce6eff551dcc8dae3` / archive|`0151b628a30f7823dbf11971a34b201be881eaaf31dc8dc64f5a9b0a5564f592` / root loose|
|3|`0b084a70820461002b6e303e2f032c389692b301fea70010ef9755c049f7641f` / archive|`bbd37f5666ec42e658ccfd458e8d615a2420b77990781fd275f0ae9b21e2313d` / root loose|

The logical names are `$1$/$2$/$3$RTINIT.BIN` and SKINIT.BIN respectively. Local ordinals are RTINIT540/256/570 and SKINIT535/251/565. Selected instruction counts are433/206/348 and222/41/839. SKINIT string opcodes28/6/118 are counted and skipped without reading payloads; RTINIT has none. The source remains read-only and no original bytecode file is copied into research outputs.

[Append field audit](audit_append_ai_fields.py), [append-fields-02](append-fields-02/result.json), [conditional merged rule records](append-fields-02/RTINIT.merged-fields.json), [conditional merged skill records](append-fields-02/SKINIT.merged-fields.json). It pins [base assignments](AuthoredAIRulesAndSkills.md) and append identities, then evaluates literal MOV/SUB assignments. Sixteen subset/permutation profiles per family (32 total) reveal **zero order conflicts**. Append numeric destinations do not overwrite differing earlier assigned values. Therefore the recorded union is independent of append order **if all three corresponding initializers are invoked**. Missing assignments, invocation and global defaults remain unknown; no complete startup state is claimed.

The conditional all-source union has1202 method entries across307 rows. Code7 remains the only mapped code absent from authored RTINIT data. Rule probability spans10..100;963 entries explicitly have100. Bank6 at19647E remains unassigned. There are139 M011 entries/ordinals,64 positive usage caps,31 required-flag cells and41 forbidden-flag cells. Base row239's repeated ordinal16→1 and row221's gaps remain unchanged.

The conditional skill union has452 explicit type IDs,283 range pairs,46 equipment masks,193 coefficient columns and292 resource-effect cells. Types include12 at two IDs, explaining why CALCSCOPE admits12 despite its absence from base SKINIT. All47 area-action rows have target mode/template/counter fields:29 type9,16 type10 and2 type12. Counter increments are29 values5,13 values3,5 values4. Area target modes now include3 (two rows), beyond the base1/2. There are37 paired IDs/74 cells. These are table populations, not usable loadouts or reachable action counts.

Reproduce with fresh suffixes:

```text
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_append_ai_sources.py" append-ai-NN
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_append_ai_fields.py" append-fields-NN
```

[First append-field failure](append-fields-01/failure.txt) arose after calculating the tables: a loop variable named base shadowed the base-result path before hashing it. [Original source](append-fields-01/audit_snapshot.py) and partial outputs remain retained. Renaming the evidence path produced02; no arithmetic/table expectation changed. A separate exploratory shell command interpolated `$AUTORUN` inside a double-quoted Python command, attempting nonexistent `$1.BIN`; no target bytes were read. Future autorun investigation must use owned script files/literal quoting. This failed command established no autorun semantics.

Remaining work: verify native/VM append registration, G3D42E0's32 dynamic startup script slots and G428C invocation gate; recover autorun child order and global default allocation. Existing shared documents disagree in description of opcode143: OpcodeCensus associates it with namespace queuing, while NativeOpcodeEvidence identifies a zero-argument module-handle flush. Preserve that discrepancy until native registration/flush evidence closes it. Do not infer order solely from archive names or sorted namespace numbers.
