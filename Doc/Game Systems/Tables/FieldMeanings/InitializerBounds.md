# INIT2 bounds for the 14-cell revised vector

The effective `INIT2.BIN` is SYS4 ID `0x4542`, original loose patch, 3,984 bytes, SHA-256 `A60B27687B52D51C06ECFB1371E3AEA7393B45A21612BB3715992EF2970925F8`. The no-output VFS probe verifies this selection. It matches Readable `ENG_Patched/patch/INIT2.bin`; the Readable index lists 154 instructions. Only three numeric instructions and their referenced integer arrays were parsed here; no string-pool decoding was performed.

The new [audit-04/result.json](audit-04/result.json) expands [RevisionFields.md](RevisionFields.md)'s projection to 146 passing cases, including two cases using these authored bounds. It also adds raw INIT2 copy-site assertions and independently checks native opcode `0x64` at `00427880..00427930` against pinned age.exe. Earlier audit03 results remain unchanged. Reproduction: `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_revision.py" NEW_RUN_NAME`.

| INIT2 instruction word | Destination | Referenced array word | Count | Consumer role |
|---|---|---|---:|---|
| `0x1E9` | `G[0x2A2DA7]` | `0x35C` | 14 | Row0 of a two-row parameter bank; other consumers require separate recovery. |
| `0x1EE` | `G[0x2A2DB5]` | `0x36B` | 14 | Row1 of `0x2A2DA7`, used as CALCREVISE's upper bound. |
| `0x1F3` | `G[0x2A2DC3]` | `0x37A` | 14 | CALCREVISE's lower bound. |

The count is at each referenced word; 14 following DWORDs are literal cells. File-byte mapping is `60+4*word`. Native `0x64` resolves destination operand1, reads operand2 twice, takes the source-cell span from script-body+4*offset+4 and count from script-body+4*offset, then copies while count>0 through the native integer storage codec. The inspected encode sequence rotates right7, XORs the engine integer key, then rotates left21; its presence does not mean gameplay values themselves become rotated stats. The recovered logical-value interpretation is documented in `Doc/Sys4ScriptFormat.md` and consistent with OpenMaid's direct body-DWORD copying in `VirtualMachine.MemoryCollections.cs`. Opcode error/allocation boundaries and alias overlaps are outside this audit.

| Revised column | Lower bound | Upper bound | INIT2 row0 value | Current recovered meaning |
|---:|---:|---:|---:|---|
| 0 | −99 | 200 | 100 | Intermediate hit-bank additive contribution. |
| 1 | −99 | 200 | 100 | Intermediate attacking quantity contribution. |
| 2 | 0 | 200 | 100 | Intermediate opposing quantity contribution. |
| 3 | 0 | 200 | 100 | Unknown. |
| 4 | 0 | 200 | 100 | Unknown. |
| 5 | 0 | 200 | 100 | Unknown. |
| 6 | 0 | 200 | 100 | Adds into `0xF29D0` bank. |
| 7 | 0 | 200 | 100 | Intermediate critical-bank additive contribution. |
| 8 | 1 | 200 | 100 | Unknown. |
| 9 | 0 | 200 | 100 | Unknown. |
| 10 | 1 | 500 | 500 | Maximum for current resource bank column0. |
| 11 | 0 | 100 | 100 | Maximum for current resource bank column1. |
| 12 | 0 | 100 | 100 | Maximum for current resource bank column2. |
| 13 | 0 | 200 | 100 | Unknown. |

These are values written by the effective INIT2 source when its copy instructions run. They are not assumed immutable whole-game constants: later writes, startup reachability, DLC/route overrides and mods must be traced separately. The projection starts with explicit bounds and checks CALCREVISE's consumption; it does not run startup or claim those bounds apply to every checkpoint.

The column10/current-bank-column0 association gains an independent combat link from [CombatC2j-ClosedExchangeProjection.md](../../RNG/Routes/CombatC2j-ClosedExchangeProjection.md): BTL's last-delta calculation writes `G[0x545DA+selectedParticipant*3+0]`, while its cap addresses `G[0x54062+selectedParticipant*14+10]`. That supports identifying this pair with the HP resource in the recorded first exchange. The report separates observed managed calculation from later isolated projection; this is not fresh native execution. No independent SP-versus-FS label has yet been assigned to columns11/12.

Contradiction retained: earlier generic bound discussion correctly allowed reversed bounds as an input-domain counterexample, but the authored arrays here have lower≤upper for all14 columns. Do not treat the synthetic reversed-bounds fixture as an authored game configuration. Unknowns remain: row0 role, later bound mutations, names of the remaining stat fields, and complete current-resource action costs/recovery ownership.
