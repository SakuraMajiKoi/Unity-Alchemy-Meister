# CALCDMG numeric ratio-band block (words `0x8D5`–`0xA24`)

This is a bounded numeric audit of one scalar-adjustment loop before CALCDMG's later hit/critical roll block. It does not establish that the inputs represent terrain. Run [CALCDMG-ratio-band-audit.py](CALCDMG-ratio-band-audit.py) to check effective byte identity, native handler evidence, raw instruction tuples, and synthetic counterexamples. The audit reads only pinned resources and invokes `VfsEntryProbe` in its two-argument, no-output mode with a 30-second timeout.

## Inputs and provenance

Readable indexes identify CALCDMG as SYS4 `0x3435`, CALCBTPARAM as `0x3431`, `0x54062` as type-0 width 14, `0x545DA` as type-0 width 3, and `0x548C8` as type-0 width 1000. These index dimensions are discovery evidence; they do not establish row counts, semantic field names, or terrain ownership.

The effective VFS reads resolve CALCDMG to `Original Translated Game/CALCDMG.BIN` (22,720 bytes, SHA-256 `D47F30B8AFA9DDF5382B73D0DC790A29E7379C8B632336C20C7880460A0F78A9`) and CALCBTPARAM to `Original Translated Game/CALCBTPARAM.BIN` (10,564 bytes, SHA-256 `74AAD214966F3F929E0F7AFE5A1FE88C8597F9221D0683F52A7FD43777582D70`). Both match `ENG_Patched` Readable BIN candidates byte-for-byte. The script-file index names both IDs and candidate lengths; the Readable disassemblies carry the same BIN hashes.

CALCBTPARAM words `0x2B4`–`0x3B1` look up a row identifier through `G[0xF29C8 + index]`, then use it to read several columns from `G[0x54062 + row*14 + column]`. This independently links CALCBTPARAM's numeric initializer/consumer path to the 14-wide base. It does not define column 10's human meaning. In CALCDMG, locals 9 and 10 are loaded from the two sides of `G[0xF29C8 + index]` at words `0x74F`–`0x769`; the ratio below uses local 9, while the loop gate uses `G[0x3B2BAD]` directly. No source recovered here links those values to map coordinates or a terrain table.

## Verified numeric behavior

At CALCDMG word `0x76E`, local 4 is initialized to 100. The loop begins at word `0x8D5` with `i=80`, continues while signed `i <= 82`, and increments by one. At each iteration:

1. Read the first gate cell `G[0x3B2BB6 + G[0x3B2BAD]*1000 + i]`. At `0x919`, a nonzero condition selects the `-1` fallthrough sentinel and reaches the ratio calculation; zero selects target `0x992` and skips it.
2. For the first row, read `A = G[0x545DA + local9*3 + 0]`, multiply by 100 with native 32-bit integer arithmetic, and read `B = G[0x54062 + local9*14 + 10]`. Opcode `0x53` computes signed operand 2 divided by operand 3, so `qA = trunc_toward_zero(wrap32(A*100) / B)`. The second row uses `local10` and produces `qB` for local 5. There is no zero-divisor guard in this block.
3. Compute `low = 20 + 15*(i-80)` and `high = low + 30`. The `0x944` test is signed `qA < low`. At `0x94B`, true selects the `-1` fallthrough and applies `local4 = trunc_toward_zero(local4*150/100)`; false selects `0x963`. There, true for `qA < high` falls through to `local4 = trunc_toward_zero(local4*120/100)`. False selects `0x982`, which looks up the first gate cell again and writes zero through the bound pointer at `0x98D`.
4. The second row is tested at `0x9CF`/`0x9D6` and `0x9EE`/`0x9F5` with the same thresholds. It applies the 150-percent scalar to local 5 when `qB < low`, the 120-percent scalar when `low <= qB < high`, and otherwise clears its gate cell through the pointer at `0xA14`/`0xA1F`. The gate row is `1-G[0x3B2BAD]`. The full `i=80` pass uses separate local 4 and local 5 scalars, both initialized to 100 at `0x76E`/`0x773`; each has its own gate and ratio.

For `i=80`, `low=20` and `high=50`: q values 19, 20, 49, and 50 produce per-side scalars 150, 120, 120, and 100 respectively. Equality at `low` is in the 120-percent window; equality at `high` takes the gate-clear path without scaling. The 120-percent windows for `i=81` and `82` are `[35,65)` and `[50,80)`; lower values take 150 percent and values at/above the upper bound clear the gate without scaling. There is no scalar cap in the block. After the loop, local 4 and local 5 are consumed separately in the pre-roll damage calculation; this note assigns neither a human stat name.

The per-iteration bounds are `(20,50)`, `(35,65)`, and `(50,80)`. Thus, when each corresponding gate cell is zero, `q=19` leaves 100 unchanged; `q=20` changes it to 150; and `q=51` also changes it to 150. A nonzero gate cell skips that iteration, so `q=20` with a nonzero first gate leaves local 4 at 100. These are synthetic projections of the pinned numeric instructions, not authored data records or live game runs. For negative inputs, both multiplications wrap as signed 32-bit operations and division truncates toward zero; behavior on overflow or division by zero is not normalized by this audit.

## Native proof and unresolved ownership

The audit pins dispatch entries `0x12C -> 00429c80`, `0x52 -> 00427300`, `0x53 -> 00427340`, `0x5C -> 004275b0`, and `0x5D -> 00427600`. The native handlers show row-major `0x12C` operand resolution, integer `IMUL`, signed `CDQ; IDIV`, and signed `SETL`/`SETLE`. `Doc/Sys4ScriptFormat.md` supplies the conditional-branch rule: nonzero selects argument 2, zero selects argument 3; `-1` preserves fallthrough. Its pointer contract states pointer-backed reads and writes dereference storage. The audit decodes the bounded instruction stream from pinned BIN bytes, uses the TXT listing only for instruction boundaries/operand types, checks each decoded tuple against the BIN, and executes the relevant opcode subset in a minimal interpreter. Six fixtures cover q=19/20/49/50 and zero/nonzero values for both gate rows.

## Retained failed interpretation

An earlier draft inverted the `0xA0` sentinel/target selection and concluded that nonzero gate entries skipped the calculation, the 120-percent branch was unreachable, and the gate clear belonged to that path. That interpretation was wrong. In the actual tuples, at `0x919` nonzero falls through and zero skips; at `0x94B` a true `q<low` falls through to 150 percent; at `0x96A` a true `q<high` falls through to 120 percent. The corrected raw interpreter reproduces those branches and the pointer-backed gate clear. Preserve this note as the superseded failed reading.

No inspected CALCBTPARAM or CALCOCC numeric consumer establishes `0x3B2BB6`, `0x545DA`, or `0x548C8` as terrain data; the runtime index instead shows these bases have broad consumers. No coordinate inputs reach the selected ratio block in the bounded source trace. Therefore the verified result is a conditional ratio-band scalar update over numeric tables, not a terrain modifier claim. To close ownership, the next dependency is a numeric writer/initializer chain for `0x3B2BB6` or the relevant `0x545DA` row that ties its values to a coordinate or map-cell owner. Until then, terrain association and human field meanings remain unknown.

## Reproduction

From workspace root, run `python "Doc/Game Systems/Combat/Modifiers/CALCDMG-ratio-band-audit.py"`. The script asserts hashes before probing, verifies no-output probe source/executable pins, uses a timeout, decodes and executes the pinned bytecode range, validates native dispatch/handler evidence, and checks six fixtures. It writes no output artifact and starts no game/player process.
