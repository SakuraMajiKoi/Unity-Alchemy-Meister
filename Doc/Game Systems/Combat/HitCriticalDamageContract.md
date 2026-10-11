# CALCDMG hit, critical and signed HP-delta contract

Research only. This contract covers 54 instructions from word `0x1197` to the exclusive boundary `0x1301` of the original patch/root-selected `CALCDMG.BIN`. It does not describe the entire damage formula or accept a runtime implementation.

## Identity and method

`Ported Game/Original Game/CALCDMG.BIN` is 22,720 bytes, SHA-256 `D47F30B8AFA9DDF5382B73D0DC790A29E7379C8B632336C20C7880460A0F78A9`. No higher original patch/root `.aroduc`/loose override exists in the checked candidates. Its bytes equal `Doc/Readable_BIN_Files/ENG_Patched/CALCDMG.BIN`. This does not audit optional Mods/Remaster configurations. Every opcode and raw typed operand in the selected range agrees with the numeric TXT listing; offsets are words relative to the 60-byte header (`fileByte = 60 + 4*word`).

Executable pin: SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`, x86 PE32 image base `0x400000`. The audit reads section headers and disassembles relevant native handler bytes independently using Capstone 5.0.7. Existing Ghidra dispatch evidence supplies the handler addresses; it is pinned separately in `audit-result.json`.

Discovery references: Readable `Docs/kamidori-script-file-index.md`, runtime-table index and conversion manifest; existing `Doc/CombatExchangeDryRun.md`; OpenMaid `vm-map/opcodes.toml`. OpenMaid's reference defaults explicitly concern Himegari SYS4422, so its engine addresses and behavior are not transferred. The original versus translated CALCDMG versions have different instruction counts and offsets; this result applies only to the pinned translated bytes.

## Input and output schema at this boundary

All `G` and `L` below are signed 32-bit integer-cell values; pointer indexing uses wrapping address arithmetic. These are boundary roles, not claims of complete globally stable variable names.

| Cell | Meaning verified in this range |
|---|---|
| `L[0]` | Already-scaled attacking quantity, consumed in signed delta calculation |
| `L[1]` | Already-scaled opposing quantity |
| `L[2]` | Hit threshold |
| `L[3]` | Critical threshold |
| `G[0x538C3]` | Row selector for stored rolls |
| `G[0x534D4]` | Roll cursor, advanced with signed remainder modulo 20 |
| `G[0x4F9DC + row*20 + cursor]` | Stored roll value; no opcode `0x60` executes in this region |
| `G[0x3B2BAD]` | Index into current exchange-side input cells |
| `G[0xF29C8 + side]` | Participant index for second-chance eligibility lookup |
| `G[0x60CAE + participant]` | Exact value 1 permits second-chance hit attempt |
| `G[0xF29CC + side]` | Negative value selects additive negative-delta path |
| `G[0x2A3236]` | Last consumed stored roll |
| `G[0x3B2BAF]` | 0 miss, 1 ordinary, 2 critical; zero initialized earlier at word `0x5` |
| `G[0x3B2BB0]` | Signed HP delta output; boundary harness explicitly supplies zero before selection |

The established encounter evidence labels eligibility 1 as player and the other side as enemy. This independent range audit proves equality to 1, not the complete faction/ownership enum. It does not prove initializer defaults for unseen participants.

Earlier opcode `0x6C` at word `0x11` fills three encoded cells from native `engine+0x593B0`. Existing `Doc/NativeOpcodeEvidence.md` pins this as encoded zero via helper `0x4052E0`; independently inspected helper instructions load zero, XOR the supplied codec key and rotate left by 21. Its installation into the engine field is not re-audited by this projection. Miss-path damage=0 in the harness remains explicit boundary input. The authored hit flag initialization at word `0x5` is a direct literal-zero move. Raw encoded storage values must not be treated as decoded gameplay integers.

## Verified selection and consumption

At word `0x1197` (file `0x4698`), read the selected stored roll and then advance the cursor. Hit succeeds exactly when `roll < L[2]`. Equality fails (`0x5F`, signed greater-or-equal).

When the first roll fails, the eligibility lookup at word `0x11C3` permits a second roll only when its value equals 1. The second attempt succeeds exactly when `roll < truncTowardZero(L[2]/2)`. That division precedes comparison and uses native signed `IDIV`. A failed second attempt branches to word `0x14DC`, outside this audited range.

On success, write flag 1 and consume a fresh critical roll at word `0x1217`. Set flag 2 exactly when this roll is strictly less than `L[3]`. Equality is ordinary.

| Path | Stored-roll consumption |
|---|---:|
| First attempt succeeds | 2: hit, critical |
| First fails, eligibility differs from 1 | 1: hit |
| First fails, eligible, second succeeds | 3: hit, second hit, critical |
| Both eligible attempts fail | 2: hit, second hit |

Every consumed roll advances `cursor = signedRemainder(wrap32(cursor+1),20)`. For valid initial cursor 0..19 this wraps 19 to 0. Negative or invalid starting cursors are not silently normalized; the audited harness only supplies valid indexes. Stored-table production and CRT RNG draws are separate owners.

## Verified signed HP-delta arithmetic

After successful hit selection, let `A=L[0]`, `D=L[1]`, and `F` be flag 1 or 2. All addition/subtraction/multiplication wrap to 32 bits in instruction order.

1. If `G[0xF29CC+side] < 0`, compute `v=min(wrap32(A+D),-1)`; otherwise compute `v=max(wrap32(A-D),1)`.
2. Compute `v=wrap32(v*F)`.
3. If this multiplication produces zero, replace it with -1 when `A<0`, otherwise 1.
4. Clamp the signed result to -999..999 and publish it to `G[0x3B2BB0]`.

Clamping occurs after critical multiplication. This region does not mutate participant HP or establish the final application direction of this delta; those are downstream caller responsibilities. The earlier scaling at words `0x117B..0x1190` is outside this projection.

## Native operand contracts and contradictory wording

Direct PE checks establish `0x53@0x427340`: quotient from `CDQ; IDIV`; `0x54@0x427380`: remainder from the same signed operation. Native divide-by-zero and INT_MIN/-1 belong to the processor exception domain; this audit never invents a normal value for them. Signed comparisons use `SETL`, `SETG`, `SETGE` at `0x4275B0`, `0x427650`, `0x4276A0`.

`0x12C@0x429C80` resolves operand 4, then operand 3; multiplies them at `0x429CBD`; resolves operand 5, adds it at `0x429CCD`; resolves base operand 2; writes destination operand 1 through `0x416900`. The authored call is `(destination, base, row, width, column)`. `Doc/NativeOpcodeEvidence.md` describes these positional names as `(destination,base,width,row,column)` in its older section. Multiplication commutes numerically, but evaluation order and positional names matter. Retain the discrepancy; the shared document was not changed. Full base/destination resolver error semantics remain outside this audit.

## Reproduction and proof limits

Run `python "Doc/Game Systems/Combat/audit_hit_region.py"` from the workspace root. It writes only `audit-result.json` beside the script. Current result: 3,514 independent equation-versus-raw-instruction projection cases PASS, covering comparison equality, odd hit-threshold division, eligibility values 0/1/2, cursor 19 wrap, critical boundaries, signed delta branches, bounds and one integer-overflow case. Samples include 95/46/6 producing critical 12 after three rolls, and 95/47 missing after two.

The harness imports no runtime code and launches no original/player process. It supplies explicit known boundary inputs and stops before downstream status/resource logic. Machine-code checks are static; agreement between a numeric interpreter and equations is scoped corroboration, not full native execution, rendered proof, save parity or complete CALCDMG reconstruction. Retained audit defects and unavailable methods are in `FailedInvestigations.md`.

Next dependency: recover hit/critical threshold producers and effect/terrain transformations before this boundary, then verify downstream affliction/resource application separately.
