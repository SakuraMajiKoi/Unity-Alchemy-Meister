# SETEN template transfers, level scaling and conditional growth draws

Verified numeric behavior: SETEN resource `0x4434` copies template rows into participant state, derives a level-like scalar, grows fourteen columns in level-major/column-major order, applies a phase-specific adjustment and upper bounds, and prepares eight modifier columns plus three equipment entries. The independent raw interpreter covers words `0x103..0x561` and stops before EQUIP (`0x449D`). This is a participant setup dependency of [ADDEN](../../AI/RecordSpawnSlot.md), rather than an enemy combat action selector.

Effective VFS: archive SETEN, 7,624 bytes, SHA-256 `95D63C449231FDF7D40CE8CB7B1825A8270196EEC5310E42EAF87C7BB64ED3AC`. The Readable file index gives267 instructions. Decode only this indexed numeric body; file byte=`0x3C+4*word`. No string contents are inspected. Define `p=G2A9B89` (participant), `t=G2A9B8B` (template), `r=G2A9B8A` (record). Row widths are cell counts, not byte counts.

| Template source | Participant destination | Verified transfer |
|---|---|---|
| `G2B10BC[t*17+c]` | `G538C4[p*15+c]` | columns0..14 copied in ascending order, words103..123 |
| `G2BEB7C[t*14+c]` | `G54062[p*14+c]` | all14 copied, words12A..14A, before growth |
| `G2BDBDC[t]` | `G53CDE[p]` | baseline level-like scalar; conditional adjustment below |
| `G2C222C[t*14+c]` | local accumulator `L[8+c]` | per-added-level coefficient, words30F..328 |
| `G2B7264[t*8+c]` | `G53D42[p*8+c]` | `wrap32(5+source)`, all8 columns, words4E4..523 |
| `G2B9D5C[t*3+c]` | `G53C48[p*3+c]` | all3 copied, words526..55E; then EQUIP |

The first source width17/destination width15 is deliberate: SETEN copies15, not17. This document identifies transfer roles without guessing names for every column. The14-column destination joins [combat parameter meanings](CombatParameterColumns.md), [revision bounds](RevisionFields.md) and [baseline capture/restore](BaselineTransfer.md). The level interpretation is a strong inference supported by the repeated growth loop and the database index's shared ADDEXP consumers; the scalar's full display/progression semantics remain open.

For `p==0`, SETEN writes the template baseline to `G53CDE[0]` at word472, bypassing level growth and the phase adjustment entirely. It still performs the row transfers and subsequent upper-bound/modifier/equipment loops.

For `p!=0,r==0`, let `b=G2BDBDC[t]`: first raise the existing `G53CDE[p]` to at least `b`. The cap comes from `G2BDFC4[t]`.

For `p!=0,r!=0`, set the scalar to `b`. Choose denominator `d=G140A86[r]` when nonzero, otherwise `G2BE3AC[t]`. If `G4F9A7>b` and `d>0`, add `trunc0(wrap32(G4F9A7-b)/d)`. Then raise it to at least `G140A4A[r]`. The cap is nonzero `G140A68[r]`, otherwise `G2BDFC4[t]`. If `(G321E & 2)!=0`, replace the cap with99 on either record arm. Finally reduce the scalar to the cap only if the scalar exceeds it **and** the cap is positive. Negative denominators suppress scaling; a negative nonzero override is used rather than falling back. Branches use signed comparisons and native32-bit wrap.

At word2C7 the outer counter starts at baseline `b`. While it is less than the resulting scalar, visit columns `c=0..13` ascending:

1. `A[c]=wrap32(A[c]+G2C222C[t*14+c])`.
2. Add `trunc0(A[c]/100)` to `G54062[p*14+c]`, with wrapping addition.
3. Replace `A[c]` with signed remainder `A[c] % 100`.
4. If the remainder is nonzero, invoke opcode60 with bound100 at word37D (file byteE30). On strict `draw<A[c]`, add1 to that stat and set `A[c]=0`. Otherwise retain the remainder for the next added level.

Thus a negative remainder still consumes a draw, although a normal nonnegative output cannot satisfy the strict comparison. Remainder zero consumes none. A successful check discards the remainder rather than subtracting100. Loop ordering and prior successful draws determine later call count. These calls join the shared per-thread CRT stream described in [NativeRngContract](../../RNG/NativeRngContract.md); they do not consume the stored combat roll cursor. No SETEN selected-region opcode writes that cursor. This adds a setup-time dependency to any route-wide RNG ledger; a fixed fourteen-draws-per-level assumption fails.

Fresh native external calls allocate local integer storage and fill it with the encoded-zero value. Fresh PE sites40EDE6..40EE39 show the ascending fill into context field57FD4 using engine field593B0; constructor414195..41419A stores the output of zero-encoding helper4052E0, whose XOR/rotate is independently checked. SETEN's prefix has no direct writes to integer locals8..21; its string-copy and global block-fill operations have separately documented native contracts. The normal fresh-call accumulator is therefore0. The audit additionally supplies37 and-1 to falsify assumptions in the isolated region; these are sensitivity fixtures, not claimed reachable ADDEN calls. No actual native activation was observed.

For `p!=0` and `G320B==2`, after growth, double column10, add20 to column0 and10 to column1, and replace columns2..7 with `trunc0(wrap32(value*12)/10)` (words3C6..46C). This phase's human name is unknown. All14 columns then receive an upper-only clamp against `G2A2DA7[c]` (words485..4E1); there is no lower clamp here. EQUIP and CALCREVISE later perform additional work and must be evaluated before treating these intermediate columns as final stats.

Reproduce: `python -B "Doc/Game Systems/Tables/FieldMeanings/audit_seten_growth.py" NEW_RUN_NAME`. [growth-02/result.json](growth-02/result.json) retains163 decoded instructions,288 raw/equation fixtures, ordered writes/draws, effective VFS identity,13 fresh PE assertions and comparison-source hashes. [growth-01/result.json](growth-01/result.json) preserves the earlier arithmetic-only run. Fixtures vary participant0/7, record0/7, phase0/2, cap flag, incoming accumulators, negative/zero/positive growth coefficients and record overrides. Every global cell is supplied explicitly; missing memory raises rather than becoming zero. Mock draws alternate0/99, testing strict thresholds and carry/reset ordering. Native opcode60/CRT execution is reused as a separate pinned contract, not executed by this projection.

Readable indexes, native exports and fresh executable bytes were consulted. The current OpenMaid comparison has source files available under its ignored checkout; ScriptLifecycle/ExecFrame likewise create a fresh frame, and opcode-map2D8 describes contiguous fill. These are corroborating implementation claims; Kamidori bytes remain the authority. No game/runtime launch, protected content, production edit or shared progress change occurs.

Unresolved: authentic initializer values for template/record rows, human stat/phase labels, reachable level overflow and malformed table inputs, EQUIP's item-slot effects, SETEN's post-EQUIP/CALCREVISE state and complete route placement. The verified local-zero initialization does not establish execution timing, native thread identity, or the full route's relative ordering against FIELD refills and other CRT callers.
