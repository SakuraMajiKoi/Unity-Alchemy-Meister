# CALCREVISE preserved and working banks

Before modifiers and clamps, CALCREVISE chooses the direction of two bank copies using participant p=G2A9B89. Effective source0x343D matches Readable SHA-256 `E8DDEE4B02EE021AB4D69813DD3AACC239A7472509B5B892511BBC9B2067F662`.

If `(G53C16[p] & 0x800001) == 1`, it copies eight cells G53ED2[p*8] into G53D42[p*8], then fourteen cells G5431E[p*14] into G54062[p*14]. Otherwise both transfers reverse direction. Flags1/3 restore; flags0/2/0x800001/-1 capture. Other flag bits do not affect this choice. Bit23 suppresses restore even with bit0 set; its human name is unknown.

The bank roles are therefore preserved/baseline (G53ED2/G5431E) and working/revised (G53D42/G54062). These descriptive roles do not establish their original producers or actor/faction ownership. The [revision tail](RevisionFields.md) later modifies and clamps working rows; the [combat parameter columns](CombatParameterColumns.md) consume G54062. Repeated revision depends on this transfer and intervening flag/caller changes.

The eight-cell copy precedes the fourteen-cell copy, with no scale or clamp here. Opcode0x63 aliases an operand address; native handler0x427840 resolves operand2 via0x4261A0 and stores its address into pointer operand1 via0x416810. Opcode0x1B0 copies source operand1 to destination operand2. See [native evidence](../../../NativeOpcodeEvidence.md) and `Tools/Artifacts/OpcodeBatch/native-060-06C/opcode-063.txt`.

Run `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_baseline_transfer.py" NEW_RUN_NAME`. [baseline-01/result.json](baseline-01/result.json) retains24 raw/equation cases over all25 entry instructions, rows0/7/49 and eight flags, with distinct supplied bank contents and ordered copy events. Missing fixture memory fails; no zero default is guessed. Effective VFS is checked before offsets are used.

No native/game/managed runtime is executed. Readable indexes and the scoped OpenMaid comparison are inherited from the revision investigation; no external labels are adopted. Initialization, capture callers, invalid indices and overlapping ranges outside the distinct fixture banks remain unresolved.
