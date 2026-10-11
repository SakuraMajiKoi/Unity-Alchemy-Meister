# MVSEEK field seed, cell path, and stored-roll ordinal

## Effective inputs and registered entry

The pinned numeric resource index identifies `MVSEEK.BIN` as resource `0x453F`. Effective `SYSTEM4.BIN` byte `0x848` executes opcode `0x06` with resource `0x453F` and frame slot 31. Effective patched `FIELD.BIN` calls slot 31 with opcode `0x08` at bytes `0xEBE8` and `0x21BBC`. Native evidence in [NativeOpcodeEvidence](../../../../../NativeOpcodeEvidence.md#opcodes-0x060x08-retained-script-contexts) confirms that `0x06` prepares the loaded context without running it and `0x08` activates a prepared context and preserves its local store across restarts; original-engine memory evidence identifies slot 31 as resource `0x453F`.

The read-only `VfsEntryProbe` resolved identical bytes in `Original Translated Game` and `Ported Game/Original Game`:

| Resource | Length | SHA-256 | Resolution |
|---|---:|---|---|
| MVSEEK.BIN | 5,756 | `82732289f54e34771addd2eb2b182b5c980e3dab1ba0a1ec5c1dccc6d5cd8281` | OriginalArchive, DATA1.ALF offset `0x4FFBB837` |
| SYSTEM4.BIN | 12,300 | `5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf` | OriginalArchive, DATA1.ALF |
| FIELD.BIN | 214,932 | `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4` | OriginalLoose, `patch/FIELD.BIN` |
| RTN_B001.BIN | 808 | `f675772502424c66d41fd0502453c40848b1ae96950a15760bba87d57cdb7a97` | OriginalArchive, DATA1.ALF offset `0x4F668207` |

The corresponding numeric listing hashes are MVSEEK `b6297a3dd372b856dd50d9a31fb6bdb18b452bf3027590a8cdd006c1954675b2`, SYSTEM4 `bc8534bba15811c413b6c98de71d401aef3a46c5ceff4e3817cb8ad6da64c7b7`, FIELD `4528f9af3d7e37e8f4eecd7aab6005c8e1bbe9b4988212b408980f8c34f55bf3`, and RTN_B001 `81935854eb0d33ca7c60e2cedcb5a1b31b431b9af4d23d1b2af94421b61c8a10`.

## What column 8 does in MVSEEK

MVSEEK byte `0x3C` branches on `G[0x2A2D97]`. The raw `0xA0` operands are condition, `-1`, and label `0x14`; the native VM's `0xA0` contract selects operand 2 for nonzero and operand 3 for zero, with `-1` meaning fallthrough. Therefore nonzero falls through and executes local4=9999/local5=9999 at bytes `0x58`/`0x6C`, then jumps to word `0x50`. Zero jumps to word `0x14`, reads the field statistics/coordinates at `G[0x60CE0 + G[0x538C2]]` and `G[0x60D12 + G[0x538C2]]`, then loads `G[0x54062 + G[0x538C2]*14 + 8]` at byte `0xEC`, adds one at `0x118`, and holds that value in local 4. It also loads `G[0x545DA + G[0x538C2]*3 + 2]`, adds one, and holds that value in local 5. After clearing three 27×27 work grids, MVSEEK writes local 4 to `G[0x51AFD]` at the selected origin coordinate and local 5 to `G[0x52388]` at the same coordinate. These are literal transfer and seed roles; the second field is a separate seeded score.

Explicit parsed-word fixtures produce mode `0 → (R8+1, current2+1)` and modes `1,2 → (9999,9999)`. The fixture uses source-table values 6 and 8 to verify the literal additions produce `(7,9)`; those synthetic inputs test bytecode arithmetic and are not an observed gameplay snapshot. The labels here name outcomes only, not gameplay mode semantics.

The first branch fixture recorded during investigation assigned zero to the 9,999 seed and nonzero to the table-derived path. This reversed the actual fallthrough and label blocks. A parsed raw-word interpreter that follows the `0xA0`, `mov`, `jmp`, `lookup-array`, `lookup-array-2d`, and `add` operations falsified that fixture; the audit retains the failed result as a corrected assumption rather than silently replacing it.

The first seeded grid has a directly visible step rule. For a candidate cell that passes the neighboring-cell checks, MVSEEK writes local 4 minus one to `G[0x51AFD]`; it writes local 5 minus local 6 to `G[0x52388]`; and it writes local 6 to `G[0x52661]`. The visited-cell score comparison at bytes `0xC54..0xD70` determines whether the candidate is retained. Thus column 8 plus one is the origin value for a remaining-step score that decreases by one at each accepted edge. It participates in the path traversal allowance; it is not a stored-roll cursor or a draw count.

## Cell and cost operands

At byte `0x198`, MVSEEK copies 2,809 dwords (`53*53`) from `G[0x4FDE5]` into the local-20 grid using opcode `0x1B0`. Operand order is confirmed by native evidence: operand one is source, operand two is destination. The local copy is then read as a 53-wide grid. For a neighbor, MVSEEK reads the two shared direction-offset tables, doubles the resulting X/Y positions, and indexes the copied grid using stride 53. This matches the separate numeric coordinate contract: `G[0x4FDE5]` is a 53-wide doubled-coordinate cell grid, distinct from the 27-wide path score grids. See [CoordinateBonus](../../../../Combat/Terrain/CoordinateBonus.md) for the independently recovered width-53 address arithmetic and [LandPropertyLinkage](../../../../Combat/Terrain/LandPropertyLinkage.md) for numeric writers to this cell grid.

The candidate cell value is placed in local 8. The code loads the acting row's `G[0x548C8]` columns 1 and 3 into locals, ORs them at byte `0x104C`, and tests the result at `0x1068`. For nonzero OR (flags `01`, `10`, or `11`), `0xA0` selects `-1` and falls through to literal local-6 value 1 at `0x1084`. Only when both are zero (`00`) does the branch target label `0x41A`, read `G[0x2A35B1 + local8]`, and assign that cell-indexed table value to local 6. A synthetic fixture with table value 5 yields `00 → 5` and `01/10/11 → 1`. A further conjunction of numeric predicates can multiply local 6 by three: `G[0x537F8] == 0`, `G[0x60CAE + G[0x538C2]] == 1`, and `G[0x4FDD7] > G[0x4FDD2]`. Local 6 is then subtracted from the second seeded score when the candidate score is written. This establishes an operational cell-indexed increment and its guard, without naming the indexed class or the globals. The first written cost-guard interpretation also inverted the literal/table cases; the same raw `0xA0` fixture caught and retains that failed reading.

Other numeric filters are separate from that increment: the code reads `G[0x2A3561 + local8]`, tests its value against 0 and 3, reads a bit from `G[0x1EC65 + G[0x378B]*100 + row]` using opcode `0x13F`, and loops over the two values in `G[0x2A35D9 + local8*2 + index]` to index the actor row in `G[0x548C8]`. Opcode `0x13F` is independently pinned to native handler `0042A7F0` in `Tools/Artifacts/OpcodeBatch/native-12C-140/opcode-13F.txt` (SHA-256 `208ac1596c3f115e55f28e497ba723f65729a2a4471453a4ef9113659e72641a`). The handler compares operand 3 as an unsigned index to `31`; valid indices read operand 2 and write operand 1 as normalized `(value & (1 << index)) != 0`. An index above 31 takes the error path before reading operand 2 or writing the destination. Thus the script's operand order is destination local 0, bitmask pointer local 0, index local `0x12`; the valid-path value contract is now proven, while invalid-index side effects beyond the observed handler path remain outside this script's ordinary bounds. Property IDs and any terrain label are not inferred.

The movement loop drains queue 0 using opcodes `0x132..0x134`, unpacks coordinates, expands direction indices 1 through 4, validates each candidate, compares its combined scores to the current grid entry, and enqueues accepted coordinate pairs. Native `0x132..0x134` handler behavior is independently documented and traced in [NativeOpcodeEvidence](../../../../../NativeOpcodeEvidence.md#field-initialization-families-0x1ad-0x1320x134-0x10d-0x2300x231). Native `0x1B0` operand order and counted dword copy are independently proven there as well. The task audit statically checks this one complete loop's bounds and writebacks but does not execute a fabricated route. No recorded full MVSEEK global-bank snapshot was found for a raw interpreter run, so an actual native movement expansion is not claimed.

## Distinct stored-roll indexing in corrected RTN_B001

The same pinned listing shows why `RTN_B001` reads are distinct from exchange cursor consumption. Its candidate index is local `0xFA1`, initialized to zero and loop-tested against 1,000. Eligibility requires the indexed value at `G[0x52C3A+i]` to be greater than zero and `G[0x3A1C80+i]` to differ from 2. Its separate eligible ordinal `n` is local `0xFA0`, initialized to zero; the ordinal increment is at byte `0x25C`, reached only after the eligible candidate's sort-key and ID writes. At byte `0x190`, the roll column is `n % 20`. Byte `0x1AC` reads `G[0x4F9DC + G[0x2A9B89]*20 + (n % 20)]`. It then combines the value with the candidate weight shifted by 16, negates the key, and compacts eligible keys and IDs by ordinal before the sort call. The corrected interpretation follows these pinned RTN_B001 numeric operands, not a prior handwritten model that treated rejected entries as part of an unfiltered 1,000-entry ranking.

Two counterexamples separate this index from global cursor `G[0x534D4]`:

- If `G[0x534D4]` is 7 before RTN_B001 runs, its first eligible candidate still reads column 0 because local `n` starts at zero. The routine has no operand reference to `G[0x534D4]` and executes no opcode `0x60`.
- If candidate 0 is rejected and candidate 1 is eligible, candidate 1 reads column 0: the eligible ordinal has not advanced for candidate 0. With 21 eligible candidates, the columns are `0..19,0`; the twenty-first candidate reuses column 0 without a global cursor write.

By contrast, the recorded CALCDMG call in [CombatC2j-CalcdmgStoredRollTrace](../../CombatC2j-CalcdmgStoredRollTrace.md) reads columns selected by `G[0x534D4]` and updates that cursor modulo 20 after each stored-roll read. RTN_B001's ordinal-based table sampling is therefore a separate consumer pattern, not a CRT draw and not a cursor-advancing exchange roll.

## Reproduction and limits

Run from the workspace root:

```powershell
python "Doc/Game Systems/RNG/Routes/FieldConsumers/Movement/audit_mvseek_operational.py"
```

The read-only audit re-probes the four effective resources in both roots, checks the conversion-manifest and numeric listing hashes, and asserts the cited SYSTEM4/FIELD/MVSEEK/RTN_B001 instruction operands. Its minimal `0xA0` interpreter evaluates the entry fixtures for values 0/1/2 and the cost fixtures for OR inputs 00/01/10/11 against the pinned branch graph. It reads only numeric instruction lines from these four allowlisted resources. It does not parse message strings, read protected content, launch a native game process, or mutate existing evidence. Expected result: five `PASS` summary lines.

The existing OpenMaidEngine phase-B report at repository commit `01ce421e6e95fe7f80cde409be185ed67b8b50a5` records seeded managed-VM executions of the authored MVSEEK script and a native-backed queue analysis. That is supporting VM evidence, not an original-executable movement trace. The unresolved native bit-test and the absence of a recorded full MVSEEK global-bank snapshot are the remaining boundaries for stronger route execution claims.
