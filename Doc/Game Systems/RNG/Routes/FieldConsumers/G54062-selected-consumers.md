# Selected consumers of runtime row `G[0x54062]`

## Result

The effective runtime bank has 14 columns with stride 14. These selected consumers establish concrete uses for columns 8, 9, and 13 without assigning them unverified stat names:

| Column | Numeric consumer evidence | Bounded role established |
|---:|---|---|
| 8 | MVSEEK byte `0xEC` loads row `G[0x538C2]`, column 8; byte `0x118` adds 1 to the loaded value. FELLOWSTATUS byte `0x54A0` passes column 8 to helper opcode `0x205` at `0x54CC`. STATUS reads column 8 at `0x647C`, `0x64C4`, `0x654C`, `0x6594`, and `0x6610`; at `0x647C` it adds `G[0x2A2DD9]` and compares the result at `0x64F0` and `0x65C0`. | A numeric input to a `+1` calculation in MVSEEK; a numeric helper argument in FELLOWSTATUS; and an input to repeated STATUS comparisons. These are independent consumers. |
| 9 | FELLOWSTATUS byte `0x57E8` loads row `G[0x2A9B89]`, column 9, and passes it to helper opcode `0x205` at `0x5814`. SETEN bytes `0xD30`/`0xD5C` load the runtime row at a loop column. The loop initializes that column to 0 at `0xC04`, tests `<14` at `0xC40`, increments at `0xC24`, and returns to the test. | A numeric helper argument in FELLOWSTATUS; also a term in SETEN's pairwise per-column calculation, where the iteration includes column 9. |
| 13 | FELLOWSTATUS byte `0x5500` loads column 13 and passes it to helper opcode `0x205` at `0x552C`. STATUS byte `0x69DC` loads column 13 and passes the value to helper opcode `0x205` at `0x6A08`. SETEN's bounded 0..13 loop also covers it. | A numeric helper argument in two independent status-related scripts; also included in SETEN's per-column calculation. |

SETEN's dynamic loop reads both `G[0x54062]` at byte offsets `0xD30` and `0xD5C`, row `G[0x2A9B89]`, stride 14, column `local-int[0]`. It adds the second loaded pointer to the first and `local-int[0x18]` at `0xD88`. The separately verified loop initializes the index to zero, continues while it is less than 14, and increments by one. This proves the listed columns participate in that numeric per-column calculation, but not the human meaning of the values or how the resulting values are presented.

The direct FELLOWSTATUS calls are numerical rendering-helper operands with fixed coordinate/format operands in the same instruction. Their visual labels are intentionally not decoded or inferred here. STATUS's column-8 comparisons are likewise recorded only as operand relationships. No broader field census or whole-game completeness claim is made.

## Effective resource identity and reproducibility

Read-only `VfsEntryProbe` runs used only root and logical resource ID, with no output path and an eight-second timeout. The resources resolved identically in `Original Translated Game` and `Ported Game/Original Game`:

| Resource | Length | SHA-256 | Resolution |
|---|---:|---|---|
| MVSEEK.BIN | 5,756 | `82732289f54e34771addd2eb2b182b5c980e3dab1ba0a1ec5c1dccc6d5cd8281` | OriginalArchive, DATA1.ALF offset `0x4FFBB837` |
| SETEN.BIN | 7,624 | `95d63c449231fdf7d40ce8cb7b1825a8270196eec5310e42eaf87c7bb64ed3ac` | OriginalArchive, DATA1.ALF offset `0x4EF1C70C` |
| FELLOWSTATUS.BIN | 29,048 | `c79c10cf82354202282a16af93a0895444e8d6538bd28f34e4a66fb045e80680` | OriginalLoose, `patch/FELLOWSTATUS.BIN` |
| STATUS.BIN | 37,088 | `a54bea53c1ee6ba1fbae1a8d53ae808a094ac662f4b10ba9f1bc91b2063db946` | OriginalLoose, `patch/STATUS.BIN` |

The numeric instruction listings are tied to these effective hashes in `_bin_conversion_manifest.json`. Listing hashes: MVSEEK `b6297a3dd372b856dd50d9a31fb6bdb18b452bf3027590a8cdd006c1954675b2`, SETEN `1c4aa06aae5ee028019b392104ca31b74b46f4d12754689b6bf5c5037de9e3e7`, FELLOWSTATUS `ead8e260302a2b8b0eca1ff2ae04107b91b9dfd4453a02cf80feb46c2f0046e9`, STATUS `af586957e99e228fccf98108ba08c4d25f9e02735b28d50cc39980425550dcdc`.

Run from the workspace root:

```powershell
python "Doc/Game Systems/RNG/Routes/FieldConsumers/audit_field_consumers.py"
```

The script enforces VFS identities in both roots, conversion-manifest and listing hashes, and the raw numeric operands and adjacent instructions cited above. It reads only numeric instruction lines from the four allowlisted system listings; it does not inspect message strings or protected content. Expected result: four `PASS` summary lines.
