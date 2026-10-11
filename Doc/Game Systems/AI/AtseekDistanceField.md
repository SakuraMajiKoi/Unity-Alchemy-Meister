# Context29 ATSEEK: unit-distance field used by BTRTN criteria

Verified: SYSTEM4 preloads ATSEEK (`0x453D`) into retained context29 at body word505 (file byte820): exact tuple `(opcode6,literal0x453D,literal29)`. FIELD activates that context at words3AEE and8D26. The latter feeds `G5293D[y*27+x]` into G3B2BAC in the [paired BTRTN caller](FieldBattleRoutineCallOrder.md). This resolves the context's script identity and numeric field meaning; the whole enemy-turn owner still requires upstream state/participant evidence.

Effective ATSEEK: OriginalArchive DATA1.ALF offset4FFBA7EB,1,872 bytes, SHA-256 `05DCC955151FF27A474A5D041B423D6B9A0179CBC56E142E948FBE7300FB9ADD`,72 indexed instructions. Effective SYSTEM4:12,300 bytes, SHA-256 `5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF`. Both match immutable Readable numeric candidates and the pinned VFS probe. No string/asset contents are decoded.

| Field | Recovered role |
|---|---|
| G2A2D95/G2A2D96 | origin X/Y for this traversal |
| G2A2D97 | zero selects first participant coordinates; any nonzero preserves supplied origin; reset0 on return |
| G538C2 | participant whose coordinates/category are queried |
| G5293C | signed inclusive distance limit |
| G5293D | cleared27×27 output distance field, row=`y`, column=`x` |
| G4FDE5 |53-wide doubled-coordinate grid; only intervening-cell nonzero gate is used here |
| G1EC65[stage*100+y] | category1 target-cell allow bitmask, bit=`x` |
| G2A2D9A/G2A2D9F | direction X/Y offsets, indices1..4 |

At entry, if G2A2D97==0, copy first participant X/Y from G60CE0/G60D12 to the origin globals. Other signed values retain the supplied origin. Clear729 distance cells with opcode6C, reset queue0, and enqueue `wrap32((originX<<16)+originY)`. At each FIFO dequeue, status0 terminates traversal; the value destination is still written according to the [native empty-queue contract](../Opcodes/QueueEmptyValue.md), but ATSEEK branches before unpacking it. Nonempty values unpack X with arithmetic right shift16 and Y with bitwise ANDFFFF.

For a dequeued coordinate `(x,y)`, compute `nextDistance=wrap32(G5293D[y*27+x]+1)`. Only if `nextDistance<=G5293C` (signed) process directions1..4. INIT2's previously pinned vectors establish arithmetic order `(0,+1),(-1,0),(0,-1),(+1,0)`; no screen orientation names are assumed.

For offset `(dx,dy)`, the internal helper:

1. Returns if `G4FDE5[(2*y+dy)*53+2*x+dx]==0`.
2. Sets target `(nx,ny)=(wrap32(x+dx),wrap32(y+dy))`. Returns if target output is positive **and** target output is at most nextDistance. Thus equal distances retain the first visit; an existing positive larger distance can be overwritten.
3. Only for `G60CAE[G538C2]==1`, queries bit`nx` of `G1EC65[G378B*100+ny]` and returns when the bit is0. Other categories skip this map-bit gate.
4. Publishes nextDistance to the target field, then appends `(nx<<16)+ny` to queue0.

The origin starts as0 rather than a marked visited cell. It can be revisited, written2 and enqueued again when radius/edge/category gates permit. This extra visit must be preserved in a byte/state trace. At final words1AE..1BE, ATSEEK explicitly resets the origin's output cell to0 and G2A2D97 to0. Consequently the final0 value does not distinguish origin from an unreachable cell. The audit's full-grid oracle verifies final minimum distances; retained raw queue events separately preserve the extra origin visit.

No terrain classification, participant movement resource, per-terrain cost, occupancy bank or endpoint land property is queried by these72 instructions. The traversal's own radius increment is1 for each accepted edge. These facts distinguish this field from [MVSEEK's weighted relaxation](../Combat/Terrain/MovementRelaxation.md). The full script has no opcode60, stored-combat-roll reference or external script call; this is a script-level RNG absence, not a transitive native allocator/thread proof. G3B2BAC's later use as a criteria index supports a range-related inference, with exact authored family/count reachability still open.

Reproduce: `python -B "Doc/Game Systems/AI/audit_atseek_field.py" NEW_RUN_NAME`. [atseek-02/result.json](atseek-02/result.json) retains all72 instructions,135 cases, effective identities, raw preload tuple, FIFO/write events and seven fresh PE assertions for opcode58 at427470 (read operand3 then2, SAR EAX,CL, then write1). Native shift counts use the low5 bits. [atseek-01/result.json](atseek-01/result.json) preserves the earlier graph-only run. Cases cover origin mode0/1/-1, limit-1/0/1/2/3, category0/1/4 and no/all/checkerboard allowed bits. All729 final cells are compared against an independent graph-distance oracle on a bounded3×3 synthetic map. Zero border edges are supplied explicitly, not inferred from original maps. Synthetic empty dequeue value12345678 represents a supplied context pointer, not an observed native address.

Investigation failures retained as method limits: an initial shell probe used an incorrect relative executable path and raised `FileNotFoundError [WinError2]`; the corrected attempt reused the established helper's absolute pinned path. An initial opcode58 lookup compared a CSV display string to `0x058` and raised `StopIteration`; numeric hexadecimal parsing resolved it. Neither attempt yielded a semantic result or changed evidence. Original tool diagnostics remain in the conversation; these notes retain the failed leads in the research record.

Readable script/call/database indexes, native retained-context evidence and the current OpenMaid lifecycle source comparison were consulted. Native opcode8 reactivates retained local storage, rather than creating a fresh call frame; ATSEEK nevertheless initializes all locals used on this bounded path before their reads. No native game/player launch, runtime edit, protected scene inspection or shared progress modification occurs.

Unknown: upstream G5293C/origin/mode initialization, authored border/coordinate guarantees and invalid bit indices, full FIELD sequencing of ATSEEK versus MVSEEK and paired participant selection, native queue allocation lifetime, and the meaning of each distance-dependent BTRTN criteria row. The map-bit lookup has valid0..31 index evidence; malformed targets outside that range are not assigned a guessed behavior.
