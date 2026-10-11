# M071: action/cell affected-target count ranking

Verified complete144-instruction effective RTN_M07144D4, patched3764 bytes; SHA-256 `8114675a69aa9dcf1eaf158284891d2b3e6c619ae81609d3014c537310f5fd52`. Archive3232-byte/125-instruction version differs. Effective offsets use `Doc/Readable_BIN_Files/ENG_Patched/RTN_M071.BIN`; script/table indexes supply identity and cross-references, not equations. OpenMaid exact method/field searches found no match.

[Audit source](audit_m071.py), [12,960-case result](method71-01/result.json). Reproduce from root: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m071.py" method71-02`, using a new directory. Source/operator/fresh-local dependencies are pinned; decoder/interpreter transforms are recorded. BOMBSEEK4497 is an identity replacement and SETBOMBTARGET447D publishes controlled target lists. Their true geometry/mutations are **not** established by this proof.

## Gates, fields and order

Return if G534E7==0 (offered action count) or actor G54062[actor*14+10]==0. Calculate signed `q=trunc(wrap32(G545DA[actor*3]*100)/maximum)`. Proceed only if q<=G171A8E[ruleRow*50+entry]. Initial retained hit count is G16573E[ruleRow*50+entry]. Neither threshold is guessed from a displayed label.

Scan action ordinals ascending, ID=G534E0[j], assigning G3A10C7. Coefficient-selector column is G3A5330[ID]-1 if nonzero; otherwise equipment G2DEB98[G53C48[actor*3]]. If G534D6[0] contains ordinal j, evaluate the actor coordinate once. Otherwise **clear candidate count unconditionally**, then scan y=1..height and x=1..width. A cell qualifies if its ATSEEK value is nonzero and G534D6[value] contains j; this uses nonzero, not positive, distance truth.

For each evaluation set G2A2D95/G2A2D96 to the coordinate, call BOMBSEEK4497 then SETBOMBTARGET447D. Iterate the resulting G537C2[0..G537F4-1] list. Count an entry if its G5340A category bit is clear and G3B2A8C[G53D42[participant*8+selectedColumn]] is **positive**. Count magnitude does not weight the score; duplicate participant IDs count repeatedly. M071 itself performs no active-flag or capability39 check on these helper-owned entries.

If hits<retained best, reject. If hits>best, replace best and clear candidates. Equal hits append, including zero when the supplied initial threshold permits it. Candidate packing is wrapped `(actionID<<16)+(x<<8)+y`. Normal cell ordering is action ordinal, then row-major y/x, subject to the resets.

The ranged-action reset retains the best hit count. Consequently a later ranged action with no qualifying cells, or only lower-hit cells, can erase all earlier winners and return without selection. It does not choose a global maximum across every offered action. This surprising control flow is present in the effective raw body; do not repair it in a fidelity implementation.

After all actions, an empty list returns. Otherwise opcode60 draws once with bound=count, including count1. Unpack action as arithmetic-shift16 ANDFFFF, x as arithmetic-shift8 ANDFF, y as ANDFF. Publish action/coordinates, call both helpers again for the selected tuple, write G60C4A[originalActor], increment wrapped rule usage and publish G4289=4. Coordinates/IDs outside the packing widths can corrupt one another; only ordinary fixture values were modeled.

## Scope and uncertainty

12,960 cases compare every global, helper order and selection draw against an independent count/list model: zero/wrapped/current resources, inclusive percentage thresholds, negative/zero/positive hit thresholds, origin/ranged/mixed/no-cell action masks, three affected-list layouts, duplicate entries, coefficients positive/zero/negative, compatibility and usage overflow. The helpers share explicit fixture publishers between models: agreement verifies the M071 consumer/ranking, not those publishers' native behavior. No new failure occurred.

Strong inference: this is area-effect targeting because it ranks action/coordinate tuples using affected participant counts and named BOMB helpers. Authored action enums, helper geometry, all action-count/index error cases and FIELD result4 execution remain unresolved. Direct RNG is one final selection draw; helper and callback draws are unclosed route dependencies.
