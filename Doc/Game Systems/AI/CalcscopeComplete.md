# CALCSCOPE eligibility, position and action-list publication

Verified numerical specification of effective logical ID `0x3447`, patched CALCSCOPE.BIN: 6,960 bytes, 272 indexed instructions, SHA-256 `0543eabb621a801ef8fc029a46ba5dbc5a933c5148eabbb9550189293a1adaf2`. Indexed body only; no footer strings inspected. Each audit checks effective identity through the pinned read-only, two-argument VFS probe. Native integer, pointer, fresh-local, bit and branch contracts are reused from the independently pinned [movement projection](MvseekComplete.md) and [methods projection](MovementMethods001-003.md). OpenMaid names are hypotheses; numeric relationships establish the meanings below.

Reproduction, each with a previously nonexistent run directory:

```powershell
python -B "Doc/Game Systems/AI/audit_scope_eligibility.py" eligibility-NN
python -B "Doc/Game Systems/AI/audit_scope_lists.py" lists-NN
python -B "Doc/Game Systems/AI/audit_scope_full.py" scopefull-NN
```

Retained passes: [helper](eligibility-04/result.json), 137 instructions / 23,040 fixtures; [publisher](lists-04/result.json), 51 / 960; [complete caller/helper](scopefull-01/result.json), 272 / 864. Raw-tuple execution and independently written equations compare all global cells, eligibility and queue preservation. These are bounded numerical proofs, with scripted input tables, not native gameplay or runtime integration. Helper cases cover equipment restrictions and geometry that the complete fixtures hold constant; full fixtures cover deduplication and caller ordering absent from the helper-only run.

## Entry, ordering and ranges

Entry zeroes the three counts, ten distance-mask cells per bank and all 729 position-mask cells. It does **not** clear action-ID banks. If actor status intensity slot6 is nonzero, return immediately: incoming G5293B/G5293C survive, along with stale ID entries, although masks/counts/positions have been cleared.

Otherwise equipment slot0 at G53C48[actor*3] selects minimum/maximum G2DDBF8/G2DE3C8. Publish those to G5293B/G5293C; set attack ordinal0 at every distance in the inclusive interval, publish attack ID0 and count1. Inverted intervals set no mask but still publish ID/count.

Scan seven authored skill slots G546A2[actor*11+slot], slots0..6. Ignore ID0; admit only type5..10 or12 at G3A1C80[id]. A fresh local ID-indexed seen array removes duplicates. Mark seen **before** calling eligibility helper340, so an ineligible first occurrence still prevents a later duplicate evaluation.

On helper success, if G3A3BC0[id] is nonzero, action range is `(G3A3BC0[id]-1, G3A3FA8[id]-1)` with signed wrap. Widen G5293B/G5293C now. Otherwise use equipment range. If minimum>0 and association's first member is nonzero, require the actor-coordinate position mask to contain the authored skill-slot bit. This gate runs **after range widening**: an unpublished action can widen the attack-search range. If the gate passes, publish into its type-selected bank.

Local11 is reused: helper eligibility output first, then maximum range in the publisher. Publisher local4 is its incoming positional gate, not the helper's output variable. The helper's slot bit and the list's ordinal bit belong to different namespaces.

## Eligibility helper340..6BA

Reset local11=0. For j=0..2, require `wrap(current[actor,j] + effect[id,j]) >= threshold[j]`. Current is G545DA[actor*3+j]; action effect G3AF740[id*3+j]; threshold G2A2DA4[j]. All three are checked, not just resource0. Fixture thresholds `(1,0,0)` were explicit synthetic inputs. Subsequent [initializer evidence](ScopeStateOrigins.md) independently recovers those exact authored INIT2 values; full bootstrap reachability/later mutations and displayed resource labels remain unknown.

Type<9 is blocked if actor status intensity G60D44[actor*30+7]>0. Type>=9 is blocked if G6380A[actor]>0. The latter counter's lifecycle/display meaning is unresolved; no cooldown label is established.

Restriction G3A4390[id]==0 bypasses equipment filtering. Otherwise form the union of two equipment-type bits: default weapon G2B91A4[actor character], and equipped slot0, each mapped through G2DD428[item]. Require intersection with the restriction mask. Fixtures use types1/3 (mask10), covering zero, rejecting1 and accepting10 restrictions; other type values and invalid-bit errors are not exercised.

Association G3B0AC8[id*2+0/+1]: first member0 immediately accepts after preceding gates. Otherwise normalize actor character through G2B6A94[character] when nonzero, retaining original character when zero. It must match either member; the other is required partner identity. Scan participant IDs1..49, require active bit0 and same category G60CAE as actor, normalize character identically, match partner and require all three partner resource/effect checks. Category reads occur even for inactive rows through eager boolean evaluation.

For each eligible partner set local11=1 **before** position marking. For direction slots0..4, with authored dx/dy tables G2A2D9A/G2A2D9F, require nonzero half-grid edge G4FDE5[(2*y+dy)*53+2*x+dx] and nonzero endpoint class G2A3561[G4FDE5[2*(y+dy)*53+2*(x+dx)]]. OR the source skill-slot bit into G2A3237[(y+dy)*27+x+dx]. Thus an eligible partner can produce no marks and leave the later positional gate false. Fixtures explicitly supply self/down/left/up/right; authentic direction-table initialization remains a separate dependency. No RNG or child script call occurs in this helper.

## List schemas and the ordinal7 alias

| Type | Distance mask base | Action ID base | Count cell |
|---|---|---|---|
|7,8|G52C28|G52C32|G52C39|
|9,10,12|G534D6|G534E0|G534E7|
|Other admitted types5,6|G52C16|G52C20|G52C27|

With incoming count n, OR bit n into each inclusive distance cell, write action ID at `IDbase+n`, then increment the count by **rereading its global cell**. Every count sits exactly seven cells after its ID base. At n=7 the ID write aliases the count: publishing ID100 leaves count101, not8. The same cell cannot retain an independent eighth action ID. At n=31 the mask becomes signed bit31; wide synthetic ID writes can cross other globals. The flat global storage must be retained in the specification; imposing an independent host list would conceal these effects.

The publisher-only proof exercises counts0,1,6,7,31, zero/nonzero incoming positional gate, inverted ranges and preset positive/negative masks. It also exercises hypothetical type11 classification; full caller excludes type11. The complete fixtures publish at most four attack entries and do not establish that ordinal7 is reachable with authentic authored skills. Since the attack bank begins at count1 and seven skill slots exist, recover authored type/eligibility constraints before ruling the collision out. No bounds repair or intended-capacity claim is justified.

A supplementary [complete seven-skill projection](capacity-02/result.json) passes128 fixtures using [audit_scope_capacity.py](audit_scope_capacity.py), reproducible with a fresh `capacity-NN` argument. Seven distinct eligible synthetic type6 skills, IDs100..106, produce attack mask255 and count107: default attack consumes ordinal0, so the last skill writes106 into ordinal7's count alias, then increments it. Seven support/bomb skills start at ordinal0 and end at count7, with seven intact IDs. Status/resource/inverted-range variants are included. This proves the collision through complete control flow for supplied synthetic tables, while authentic loadout reachability remains unknown. [capacity-01 failure](capacity-01/failure.txt) was a preparation-source string split that matched a nested string literal; anchoring to a real newline fixed the harness before02. No native behavior was repaired.

Complete CALCSCOPE has no direct random draw and no external helper. Its local call8F reuses its frame. It can change later RNG order by changing masks, action counts and widened ranges, but this audit does not join SELACT/BTRTN or FIELD execution.

## Retained failures and unknowns

[eligibility-01 failure](eligibility-01/failure.txt): missing opcode5F support in the projection. [eligibility-02](eligibility-02/failure.txt): missing inactive-row category fixture values exposed eager reads. [eligibility-03](eligibility-03/result.json) passed 18,432 fixtures;04 additionally separates open edges from zero endpoint class.

[lists-01](lists-01/failure.txt) seeded 32 ID cells after counts, accidentally overwriting alias cells with777. Seeding counters last produced [lists-02](lists-02/result.json), 576 passing fixtures. Expanding to counts6/7 exposed the real count alias: [lists-03](lists-03/failure.txt), input type5 / positional gate1 / range0..0 / count7 / preset0. Its oracle incorrectly expected8. Corrected04 models the ID write followed by count reread. All attempts are retained; latest source hashes are in their result records, and earlier passes are historical rather than claimed current-source runs.

Subsequent [scope-state provenance](ScopeStateOrigins.md) recovers the original threshold/direction arrays and six counter mutation paths, superseding their earlier unknown initializer/ownership status. Counter lifecycle cadence/display label, status-slot displayed names, equipment type enum/invalid IDs, authored bank capacity constraints, partner normalization initialization, unrestricted out-of-range table/native-error behavior, downstream SELACT range filtering and route-wide RNG interleaving remain unknown. See [paired mapping](SelactPairedMapping.md), [radius provenance](ScopeRadiusOrigin.md) and [draw-order boundaries](../RNG/EnemyMovementDrawOrder.md).

Contradictory external reconstruction metadata is retained: OpenMaid `vm-map/globals.toml` describes four equipped active slots and bits1..4, whereas the effective indexed caller scans seven slots0..6. Its names cannot establish a four-slot bound or disprove the ordinal7 alias. No game descriptions were inspected for this comparison.
