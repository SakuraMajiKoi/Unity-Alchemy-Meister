# CALCOCC coordinate and occupancy schema

Scope: the first three loops of CALCOCC, words `1..0x143`; graphics command at word 0 and all later expansion/rendering are outside the projection. This is independent original-script research, with explicitly supplied local scratch state.

## Source identity

Original patch/root-selected `Ported Game/Original Game/CALCOCC.BIN`: 5,556 bytes, SHA-256 `411509DB71B5A8234FD6BDDE29A3E43FB13F37E53D4FB46D1C26C80174550CDC`; no higher checked original patch/root loose or `.aroduc` override. Bytes equal `Doc/Readable_BIN_Files/ENG_Patched/CALCOCC.BIN`. The audit checks all 51 selected instruction frames and typed operands against the pinned numeric TXT. Optional mod/remaster precedence is not part of this original-data investigation.

The Readable file and runtime-table indexes identify the candidate and indexed bases; meaning comes from the arithmetic below. OpenMaid `vm-map/opcodes.toml` supplies cross-revision leads only; pinned native dispatch/PE evidence independently establishes row × width + column, signed comparisons, AND, and guarded bit setting. Related native addresses and byte-range hashes are in sibling `audit-result.json` (first-linear-return prefixes, not complete error-branch closure).

## Recovered tables and roles

| Base / cell | Verified role in these loops |
|---|---|
| `G[0x50BB7 + row*27 + column]` | Coordinate-to-cell-ID map; width operand 27 |
| `L[0x10 + cellId]` | Scratch occupancy bit mask |
| `G[0x50EC2]` | Upper inclusive cell-ID bound for the mask pass |
| `G[0x2A2D63 + objectIndex]` | Object eligibility flags; bit mask 2 required |
| `G[0x1404AA + objectIndex]` | Object category/filter value, required signed range 1..4 |
| `G[0x140446 + objectIndex]` | Object column coordinate |
| `G[0x140478 + objectIndex]` | Object row coordinate |
| `G[0x43655 + G[0x378B]*50 + objectIndex]` | Independently authored object occupancy bit selector |
| `G[0x53C16 + participantIndex]` | Participant flags; bit mask 1 required |
| `G[0x60CE0 + participantIndex]` | Participant column coordinate |
| `G[0x60D12 + participantIndex]` | Participant row coordinate |
| `G[0x60CAE + participantIndex]` | Participant occupancy bit selector/category |

“Column” and “row” are their positional roles in a 27-wide coordinate map. Screen orientation, walkability, movement costs, and human-readable category/faction labels are not established by this range. Do not equate the object range-filter value with its separate bit-selector table.

## Ordered operations

1. Scan object indexes 1..49 in ascending order. For each object with flag mask 2 and filter value 1..4, read its coordinates, translate to cell ID through the 27-wide map, then OR `1 << objectBitSelector` into local scratch `L[16+cellId]`. The bit-selector comes from the table keyed by `G[0x378B]`, not the filter field.
2. Scan cell IDs 1..`G[0x50EC2]` inclusive. AND each local scratch mask with literal 30 (`0b11110`), retaining only bits 1..4 from the previous accumulation. Cell ID 0 is outside this pass.
3. Scan participant indexes 1..49 in ascending order. For each with flag mask 1, translate its column/row coordinates through the same map, then OR `1 << G[0x60CAE+index]` into local scratch. There is no second AND-30 pass before word `0x144`.

The placement of the mask pass matters: participant bit 0, bit 5 and bit 31 survive at this boundary when explicitly supplied as legal bit indexes, while object bits outside 1..4 are removed. These are arithmetic facts for synthetic inputs, not proof that ordinary authored participants use those categories. An invalid bit selector is guarded by native unsigned compare against 31 before shifting; this projection supplies valid selectors only.

No scratch clear occurs in this selected range. Initial known-zero local scratch is a declared harness condition. The local-bank constructor, startup defaults and retained-context reuse must be recovered separately before claiming fresh versus repeated CALCOCC behavior.

## Cross-check with FIELD selection

The FIELD loop recorded in `../AI/EnemyDecisionFrontier.md` reads precisely the participant flag, column, row and category bases above. Its same-coordinate and differing-category predicate therefore operates over co-occupants of this coordinate map. Its descending scan with last overwrite is a structural selection rule; full action purpose and enemy policy remain open.

## Reproduction and unknowns

Run `python -B "Doc/Game Systems/Combat/audit_occupancy.py"`. The independent numeric projection compares raw instruction execution against separate mask equations and writes only `occupancy-result.json`. Current result: 50 cases PASS, covering excluded filter values 0/5, accepted range 1..4, shared-cell OR, duplicate categories, category bits 0/5/31, and independent object filter/bit selectors. The audit imports only the sibling research helper, not production source.

Verified initial scope is 51 instruction frames, explicit synthetic inputs and static native dependencies. No original process, port/player, rendering, AI decision trace or persistence proof is claimed.

## Extended rectangle and point-replacement boundary

An additional projection runs through exclusive word `0x2F9` (118 checked instruction frames, 72 synthetic footprint cases). These follow-up findings have a separate scope in `occupancy-result.json`.

For each cell ID 1..`G[0x50EC2]`, rectangular publication occurs only if the scratch mask equals exactly one of 2, 4, 8, 16. This is an equality gate, not merely a test for one of those bits. Mixed values such as 6 fail it.

| Per-cell base | Rectangular role established by arithmetic |
|---|---|
| `G[0x50EC3+cellId]` | Starting column |
| `G[0x513A7+cellId]` | Column extent |
| `G[0x51135+cellId]` | Starting row |
| `G[0x51619+cellId]` | Row extent |
| `G[0x508DE+row*27+column]` | Published coordinate-grid mask |
| `G[0x1EC65+G[0x378B]*100+row]` | Row bitset; marks column only when scratch mask is exactly 2 |

Both rectangular loops use half-open ranges `[start,start+extent)`, with signed comparisons and wrapping ADD. Even within the rectangle, publication is gated on coordinate-to-cell map `G[0x50BB7+row*27+column] == currentCellId`. Empty or negative extents produce no visits for non-overflowing starts. The projection checks one-cell and larger rectangles, mixed coordinate-to-cell mappings, zero extents, and negative extents; it checks all 81 supplied grid positions and three row bitsets for each extended case. Overflow-domain rectangles are not dynamically projected.

After rectangular propagation, another ascending participant 1..49 pass visits active participants. At each participant coordinate it writes grid mask zero and then sets that participant's category bit. This replaces the previous mask rather than merging it. When multiple active participants share a coordinate, the highest participant index wins this point-replacement pass. Synthetic `[1,2]` versus `[2,1]` at one coordinate produce final masks 4 versus 2 respectively; their prior scratch mask is 6 in both cases and is ineligible for rectangle expansion. The row bitset is marked during the earlier rectangle pass; it is not rederived during the point-replacement pass.

These two ordered owners explain why scratch and published grid can differ at the same coordinate. They do not establish the final grid after the later object and rendering passes, nor the human-readable meaning of the row bitset. Next numeric boundary: object publication beginning at word `0x2F9`, then FIELD consumers of `G[0x508DE]` and `G[0x1EC65]`.
