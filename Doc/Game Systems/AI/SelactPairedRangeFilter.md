# SELACT paired zero-range filter

Verified effective SELACT447F SHA256 `bcca9b6f118b961b7580861c1ec061cae9b82b26efd3adc3b2d5f4b4b3cf8480`, word8DE..9AC,31 instructions. [Audit](audit_selact_pair_filter.py), [1440-case result](pair-filter-02/result.json). Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_selact_pair_filter.py" pair-filter-NN` and a fresh suffix. Effective VFS identity is checked without extraction; only indexed numeric instructions are inspected. This follows the [paired mapping producer](SelactPairedMapping.md).

For each selected participant C9's seven skill slots `G546A2[C9*11+j]`, j0..6:

1. Read action ID s. If `G3B0AC8[s*2] == 0`, skip it.
2. If `G3A3BC0[s] != 0`, minimum=`wrap(field-1)`; otherwise read C9's equipment slot0 `G53C48[C9*3]` and its `G2DDBF8[item]` minimum.
3. If minimum is not exactly0, skip it. This is an equality gate, not a test of current distance or maximum range.
4. Write paired participant C8's X/Y into **L417/L418**, then read `G2A3237[Y*27+X]` bit j.
5. If bit j is absent, clear `L41C[s]`; otherwise leave eligibility unchanged.

The filter never sets eligibility, changes the paired mapping L804, writes globals, calls a child script or consumes RNG. It does not independently check skill type, resources, normalized identities or actor activity; it relies on preceding CALCSCOPE marks. L419 supplied distance is not read here. Duplicate skill IDs can clear a previously accepted ID through a later absent slot bit; later present bits cannot restore it.

Coordinate writes happen whenever a paired skill reaches minimum0, even when the bit is present and no eligibility changes. Therefore the earlier supplied target coordinates can be overwritten with C8's position. If no slot reaches that gate, they remain unchanged. Later consumers must be traced before deciding whether this affects final targeting; it is a verified local-state mutation, not yet an end-to-end target claim.

The independent model compares all4096 local integer cells and all globals, including unchanged mapping cells and reused temporaries. Fixtures cover absent/all/alternating pairing metadata, encoded minima0/1/2/negative/INT_MIN, weapon minima0/1/negative, missing/present position bits, duplicate IDs, two coordinates and preset eligibility0/1. INT_MIN's decrement wraps to INT_MAX. Native operand/bit/arithmetic contracts are reused from the existing pinned evidence rather than re-executed here.

[First failed attempt](pair-filter-01/failure.txt) guessed30 instructions before decoding; actual count is31. Its [source snapshot](pair-filter-01/audit_snapshot.py) is preserved. Correcting the census assertion yielded02 without changing formulas. OpenMaid `vm-map/globals.toml` supplies encoded-minimum names as hypotheses, at different addresses, and describes four active slots; the effective seven-slot loop contradicts using that slot bound. No description text or external guide establishes these contracts.

Remaining questions: compose this filter with real CALCSCOPE and paired mapping, trace L417/L418 beyond the following same-frame helper, and recover authored pairing/range rows. No UI, native gameplay, authored reachability or route-wide RNG proof is claimed.

[Real-helper composition](ComposedSelactSelection.md) now joins mapping, full scope/battle ranking, this range filter and controlled final publication in3,072 states. Selector UI and native route reachability remain outside that proof.
