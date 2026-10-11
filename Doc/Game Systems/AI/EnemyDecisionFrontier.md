# Enemy decision and targeting investigation frontier

Status: bounded static inventory; enemy decision semantics are not established.

## Result

The bounded indexed sweep at FIELD body code offsets 35748–35909, followed by its consumer around 35944–36128, has a recoverable predicate and tie-break. If typed cell 17037 is zero, it initializes typed cell 342211 to zero and local 12166 to 49. The initial jump at 35761 goes directly to the comparison, so index 49 is tested first; the back edge then subtracts one, testing 48 down through 1 before zero terminates the loop. Each qualifying iteration overwrites 342211 with its index, so the smallest positive index that passes the composed predicate wins. Later code reads indexed data through 342211. Independent CALCOCC numeric evidence maps the compared fields to active status, grid coordinates, and a category bit-selector. This makes the FIELD loop a stronger candidate for locating a co-located participant of a different category than for general enemy action ranking. The category enum and gameplay purpose are still unknown. FIELD offsets 36128/36185 call `BTRTN`, whose body is a dynamic script dispatcher rather than a proven standalone target-selection routine.

The similarly named `AIM` candidate is not evidence of enemy AI. The call census has two ordinary direct calls to `AIM` from FIELD at body code offsets 5014 and 10381 and another at 37724, while FIELD calls `BTRTN` twice at 36128 and 36185. `AIM`'s file-index role remains unresolved. The call positions and distinct dispatch neighborhoods are consistent with FIELD-side selection/UI and battle-turn flow respectively, but that interpretation is provisional until numeric operands and callers are traced. Do not promote the filename `AIM` to an AI contract.

## Reproducible inventory and source pins

Source locations below refer to the supplied indexed corpus under `Doc/Readable_BIN_Files`; SHA-256 values are of the physical BIN bytes. The selected patched FIELD is the explicit `ENG_Patched/patch/FIELD.BIN` source used by the call index. Where no patch copy is present, the listed available indexed variant is named explicitly; this does not claim the native loader selects it at runtime.

| Candidate | Corpus identity / file-index facts | SHA-256 |
|---|---|---|
| FIELD dispatch | `ENG_Patched/patch/FIELD.BIN`; file index: 214,932 bytes, 8,563 instructions; calls BTRTN at body code offsets 36128 and 36185, BTL at 36352 | `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4` |
| BTRTN body | Only physical copy found in the indexed corpus: `ALF_ORIGINAL/DATA1/BTRTN.BIN`; 3,264 bytes, 122 instructions; file-index role unresolved; dynamic script-call opcode `0x03` at body code offset 755 takes typed ref `(12,0)`; terminal opcode `0x02` at 799 | `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D` |
| BTL calculation / resolution | `ENG_Patched/BTL.BIN`; 86,728 bytes, 3,076 instructions; direct calls CALCBTPARAM (body code offset 1243), DRAWCHP (3033, 21291), CALCDMG (5521), COMMITBTL (21246) | `8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404` |
| SELACT comparison path | `ENG_Patched/SELACT.BIN`; 32,024 bytes, 1,154 instructions; direct BTRTN calls at body code offsets 1857 and 1884 | `BCCA9B6F118B961B7580861C1EC061CAE9B82B26EFD3ADC3B2D5F4B4B3CF8480` |
| AIM, base | `ALF_ORIGINAL/DATA1/AIM.BIN`; 6,960 bytes, 260 instructions, 5 control sites, 2 calls; index role unresolved | `200629E442E929C28B90780131E5BBB1A0FFA5F351D811EC677D24D3A6235BF0` |
| AIM, patched | `ENG_Patched/patch/AIM.BIN`; 7,380 bytes, 275 instructions, 5 control sites, 2 calls; index role unresolved | `1DFB864D256432A1ABEA5FD4033FB48B15A4DA8ABEFFF985BA7598725EC00EF2` |

These call sites are from `Doc/Readable_BIN_Files/Docs/kamidori-script-calls.csv`; sizes/counts/roles are from `kamidori-script-file-index.md`. The primary static-analysis report warns that filename family labels are navigation candidates only and that static call reachability is not a playthrough. Its battle/AI row says exact damage and AI outcomes remain untested.

## Candidate flow and limits

The corpus supports this narrow call graph: patched FIELD → BTRTN (two literal direct-call sites) and BTL (one literal direct-call site nearby); BTL → CALCBTPARAM, CALCDMG, DRAWCHP and COMMITBTL. Separately, SELACT → BTRTN (two direct-call sites). BTRTN's own numeric body loads typed ref `(12,0)` at offset 748, passes that reference as the dynamic target to opcode `0x03` at offset 755, and reaches terminal opcode `0x02` at 799. This falsifies treating the file as a proven standalone enemy-targeting algorithm: the body is visibly a dynamic script dispatcher. The selection of that callback may still depend on state, but it is not evidence for target ranking. The indexed readable corpus has no ENG_Patched BTRTN copy, so this hash pins the sole supplied physical candidate; actual native mount selection remains unproven.

The bounded FIELD sweep is reproducible from the numeric instruction stream at these body code offsets. Contracts for `0xA0` and pointer indexing `0x61` have native evidence in [NativeOpcodeEvidence.md](../../NativeOpcodeEvidence.md); direct handler checks for `0x51`, `0x5A` and `0x5E` are recorded in the [combat opcode audit](../Combat/audit-result.json). I also statically disassembled `0x56` and `0x5B` from the read-only AGE executable pinned by that audit. `0x56` dispatches to `0x4273F0` (handler SHA-256 `77E235E15DC8B0717D61AC2AD1F8194A08EB5722BC6F32DC36BFA008E54180DE`) and executes native `AND`; `0x5B` dispatches to `0x427560` (handler SHA-256 `949A5F1F9DB67437C08051C00B82B5278F53B3297F654AC7C3CB6D95B174B672`) and executes `SETNE`. The executable SHA-256 is `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`, and the dispatch table SHA-256 is `8E5436946900B21E6562091F2FE8434D23A3F6AF4D965EC216205D0031C8E68A`. No native process was launched.

| Offset | Numeric instruction / operands | Directly established fact |
|---:|---|---|
| 35741 | `0x0A0 (3,17037) (0,0xFFFFFFFF) (0,35751)` | native `0xA0` contract: nonzero takes operand 2 and falls through; zero takes operand 3, so zero enters initialization and nonzero skips to 35909 |
| 35748 | `0x08C (0,35909)` | alternate path skips the sweep |
| 35751 | `0x055 (3,342211) (0,0)` | writes zero to typed cell 342211 |
| 35756 | `0x055 (9,12166) (0,49)` | seeds local 12166 with 49 |
| 35761 | `0x08C (0,35771)` | initial forward jump bypasses the decrement; index 49 is tested first |
| 35764 | `0x051 (9,12166) (9,12166) (0,1)` | native `0x51` subtracts 1 from local 12166 |
| 35771 | `0x05E (9,21547) (9,12166) (0,0)` | native `0x5E` writes signed-greater-than `(12166 > 0)` to local 21547 |
| 35778 | `0x0A0 (9,21547) (0,0xFFFFFFFF) (0,35898)` | positive index falls through into loop body; zero takes exit at 35898 |
| 35785–35799 | `0x061` binds pointer `(12,4)` to `343062 + 12166`; `0x056` combines the pointed value with 1; `0x0A0` branches on the result | under the registry's bitwise-AND label, only rows whose value at `343062 + i` has bit 0 set reach the remaining checks |
| 35806–35876 | `0x061` binds pointers to bases 396512, 396562, 396462, using index 12166 and the value in 342210; equality/inequality results are combined into local 21557 | predicate is `(G[343062+i] & 1) != 0 && G[396512+i] == G[396512+342210] && G[396562+i] == G[396562+342210] && G[396462+i] != G[396462+342210]` |
| 35883 | `0x0A0 (9,21557) (0,0xFFFFFFFF) (0,35895)` | nonzero predicate falls through to assignment; zero skips assignment and takes the loop back edge |
| 35890 | `0x055 (3,342211) (9,12166)` | fallthrough overwrites cell 342211 with the current index |
| 35895 | `0x08C (0,35764)` | unconditional backward edge subtracts one, then retests; sequence is 49, 48, …, 1, then zero exits |
| 35944–35963 | indexed reads use cell 342211 as row/index operand | downstream logic consumes the selected index |

The separate [CALCOCC numeric occupancy audit](../Combat/audit_occupancy.py) pins the selected source BIN to SHA-256 `411509DB71B5A8234FD6BDDE29A3E43FB13F37E53D4FB46D1C26C80174550CDC` and independently traces 51 numeric instructions across the first three loops using 30 explicit synthetic cases. Its numeric layout evidence assigns base 343062 (`0x53C16`) as an active field whose low bit is tested, base 396512 (`0x60CE0`) as column, base 396562 (`0x60D12`) as row, and base 396462 (`0x60CAE`) as category bit-selector; the coordinate bases index a `27`-wide cell table. This corroborates field layout at the numeric level; that occupancy work remains a probe, not a final behavior specification, and provides no category enum or battle-action proof.

Thus, on the zero-17037 path, the smallest index in 1..49 that is active, shares both coordinate values with the record at 342210, and differs in category-selector value is stored in 342211; if no index passes, initialized zero remains. This is a proven bounded last-write rule for that numeric predicate, not a proven enemy-target tie-break. There is no separate score comparison in this region. Earlier draft text misread opcode `0x51` as an increment; the direct native `SUB` contract corrects that reading. The initial tested index is 49 because the unconditional jump at 35761 bypasses subtraction; subsequent passes test 48 down to 1.

## Equation versus raw-byte projection and consumer

The independent [numeric projection](field_occupancy_projection.json) executes only the decoded numeric loop instructions from body offset 35741 through the exit at 35898 and compares its selected index, boundary checks and assignment order with the separately written bank equation. It first asserts that `Ported Game/Original Game/patch/FIELD.BIN` and `Doc/Readable_BIN_Files/ENG_Patched/patch/FIELD.BIN` are byte-identical and both have SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`.

The projection passed 11 explicit cases: no match; a single match at 49; a single match at 1; multiple matches at 42, 17 and 3 (writes occur in that order and 3 remains); an active field whose low bit is clear; candidate equal to the current reference with equal category; another candidate with equal category; column mismatch; row mismatch; mixed filters with two valid candidates; and a nonzero 17037 gate that skips initialization and retains prior 342211. All raw instruction results matched the independent equation. Candidate visits are 49 through 1; the terminal zero comparison is separately recorded and exits before candidate evaluation. The first harness assertion exposed this distinction because it compared candidate indices (49..1) against every raw boundary predicate (49..0), although selected values matched. The corrected projection records candidate visits and boundary checks separately. This validates this projection only; it is not native dynamic parity or a proof of category semantics.

The immediate numeric consumer at offsets 35944–36188 gives the chosen index a stronger, bounded role. It reads the selected row's column and row through bases 396512/396562 into locals 12151/12152, reads its category through 396462, and compares that category to literal 1. On equality it copies 342211 to typed cell 17035 and calls `DRAWCHP`. It then reads category values for both 342210 and 342211 and branches on whether either equals 1. On the path where neither equals 1 and typed cell 17034 has bit 0 set, FIELD copies 342210 to 2792329 and calls `BTRTN`; later it copies 342211 to 2792329, calls `CALCSCOPE`, calls `BTRTN`, then calls `CALCBTPARAM` at offset 36188. Direct call sites are indexed in `kamidori-script-calls.csv`.

This is strong evidence that 342211 is the co-located second record passed into a battle-parameter path in that branch. It is not evidence that the preceding scan is general enemy action selection, nor does it identify the category enum as a faction. The useful next frontier is the exact dynamic script selected by the two `BTRTN` calls and the outputs of `CALCBTPARAM`; the AI policy boundary remains unresolved.

The instruction index records BTRTN's dynamic target site but no direct target name. Consequently static direct-call CSV is insufficient to identify any target-selection provider; dynamic branch tables, callbacks, data banks, and callee side effects still need numeric tracing. RTINIT and BTANINIT/BTANINIT2 are data/animation provider candidates per the report, but provider selectors and transient work banks are explicitly distinct from stable unit definitions. They should not be called AI policy without a proven read/write dependence from BTRTN.

OpenMaid comparison is a caution, not a behavioral oracle for this question. `Doc/OpenMaidEngineReview.md` says the project is a fast-track port, warns that opcodes can be wrong, and prohibits transferring Himegari contracts without checking SYS4433 native evidence. Its recorded numeric native work concerns unrelated opcodes (`0x191` and `0x216`) and does not establish enemy decision or target selection. No native enemy-decision trace, controlled battle observation, or captured decision output was found in the referenced local evidence.

## Bounded next pass

1. Trace the callback target value at local pointer bank `(12,0)` in the two `BTRTN` invocations and the numeric outputs of `CALCBTPARAM`, keeping script strings out of the inspection.
2. Recover the category enum for `396462` only from authored numeric writers/consumers; do not equate a differing selector with a faction without a source-backed mapping.

## Unknowns and failed/limited searches

- The FIELD gate and exact integer predicate/tie-break are statically recovered; independent CALCOCC numeric evidence identifies active/coordinate/category field roles. Enemy identity, category enum, legal-target/faction semantics, score ranking, RNG, and fallback interpretation remain unknown.
- The available call index identifies direct calls and one BTRTN dynamic-call site but does not resolve the dynamic target. It cannot establish the meaning of table reads.
- The local OpenMaid review supplied no AI/target-selection native evidence; no native process was run for this inventory.
- AIM's role is explicitly unresolved in the file index. Its name is not sufficient to infer targeting, and its observed direct callers here are FIELD, not a documented enemy-turn provider.
- Physical source variant identity and authored call evidence do not prove which patch/root/archive source a live native loader selects.

## Provenance and safety scope

Reproduce the numeric windows with `py -3 "Doc/Game Systems/AI/trace_enemy_selector_numeric.py"` and the equation projection with `py -3 "Doc/Game Systems/AI/project_field_occupancy_loop.py"`. Both validate their source hashes. The projection writes only `field_occupancy_projection.json` beside itself. This note uses the indexed call CSV, file index and analysis report, hashes of the named BIN files, numeric-only BIN framing/projection scripts, and static instruction disassembly of the pinned AGE executable. It records only script structure and numeric handler metadata; no string dumps, protected scene content, media, native/game process execution, or shared runtime/evidence/progress changes were made. The source BINs and executable were read-only inputs. Hashes make the candidate identity independently checkable.
