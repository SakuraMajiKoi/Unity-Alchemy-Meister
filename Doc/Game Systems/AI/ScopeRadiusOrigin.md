# CALCSCOPE publishes ATSEEK's min/max range inputs

Verified static producer linkage: effective CALCSCOPE (`0x3447`) writes G5293B/G5293C from the participant's equipment entry0, and eligible action rows can widen those bounds. G5293C is the signed inclusive radius used by [ATSEEK](AtseekDistanceField.md). This recovers a table source for the radius without assuming a default or identifying the full FIELD owner order.

Effective loose CALCSCOPE is6,960 bytes, SHA-256 `0543EABB621A801EF8FC029A46BA5DBC5A933C5148EABBB9550189293A1ADAF2`,272 indexed instructions. It supersedes the6,792-byte archive for this investigation. All offsets are body words; file byte=`0x3C+4*word`.

At entry, CALCSCOPE clears several list/count/mask banks, then reads status intensity `G60D44[G2A9B89*30+6]` at word2A. Nonzero takes word6BB before the equipment range assignments. Thus this prefix does not establish that min/max become zero on that arm; their previous values are preserved through the branch. This is distinct from claiming what the remaining6BB path or its later callers do.

On the normal arm, `item=G53C48[p*3+0]` is read at word3C. At words4C..5F:

| Source | Published field | Recovered role |
|---|---|---|
| G2DDBF8[item] | G5293B | inclusive lower distance bound |
| G2DE3C8[item] | G5293C | inclusive upper distance bound / ATSEEK radius |

The loop at words64..8D visits each signed distance from the lower bound through the upper bound, setting bit0 in `G52C16[distance]`. Then G52C20=0 and G52C27=1 establish candidate0 and the initial list count. Empty/inverted ranges still reach these assignments; no authored range-domain or safe index bound is inferred from this loop alone.

Later the script scans seven participant action entries `G546A2[p*11+i]`, `i=0..6`. A nonzero action passes a category test for5..10 or12, a local deduplication gate and an internal eligibility helper before the examined action-range arm. If `G3A3BC0[action]!=0`, it computes lower=`wrap32(G3A3BC0[action]-1)` and upper=`wrap32(G3A3FA8[action]-1)`. It lowers G5293B only when the existing value is greater than the new lower (15F..16D), and raises G5293C only when the existing value is less than the new upper (180..18E). When the action lower source is0, locals instead receive the equipment bounds; the examined arm does not widen the globals. Full helper eligibility and subsequent mask/list publication are separate dependencies.

The minus1 is an authored conversion, not an assumed display offset. The numerical range roles follow the inclusive distance loop and ATSEEK's use; original UI labels and range-table initialization remain unresolved. An action's presence alone does not prove that it widens the range because several gates precede this arm.

Reproduce: `python -B "Doc/Game Systems/AI/audit_scope_radius_origin.py" NEW_RUN_NAME`. [radius-01/result.json](radius-01/result.json) retains21 independently reviewed raw tuple assertions and all8 direct typed references to the two range globals in the indexed stream. This is static producer evidence, **not** an independent execution/formula test or full CALCSCOPE specification. It excludes alias writes, other sources and mutation through native helpers. Native pointer/branch/arithmetic contracts reuse pinned preceding audits; Readable file/call/database indexes and effective VFS identities are checked. OpenMaid's current source comparison gives no authoritative human range/slot names.

Unknown: canonical order of CALCSCOPE versus ATSEEK across FIELD routes, the previous range owner on the status6 arm, full internal eligibility/deduplication/count behavior, authored item/action range values, malformed range handling and masks outside the normal distance domain. The [paired caller](FieldBattleRoutineCallOrder.md) invokes ATSEEK before its second-participant CALCSCOPE call, so that later call cannot be assumed to have supplied the radius already used by ATSEEK.
