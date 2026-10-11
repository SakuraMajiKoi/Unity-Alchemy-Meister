# SETMVWORK occupancy and effectiveness filter

Verified: all59 numeric instructions of logical resource44BB, effective SHA-256 `8bd902cda46eb125ac72e6cc117c044a26aa6b7478d047f9b4d91241b8c46214`, archive offset4F668D47. [Audit source](audit_setmvwork.py) and [work-01 evidence](work-01/result.json) retain 720 raw/independent-model cases and complete global-state comparisons, including all729 copied cells. No native gameplay or external calls execute.

SETMVWORK copies 729 contiguous cells from step field `G51AFD` to work field `G51DD6` using native opcode1B0's source1→destination2 contract. It then scans participants1..49 ascending, requiring active bit0 and explicitly skipping actor `G538C2`.

For each occupant, the default replacement is zero. Retention requires its category bit to be absent from compatibility mask `G5340A` and signed `G52C16[0] > 0`. Target capability29 nonzero limits candidate enumeration to ordinal0; otherwise the count is `G52C27`. Each ordinal also requires its bit in `G52C16[0]`.

For action ID `G52C20[ordinal]`, choose column `G3A5330[id]-1` when that value is nonzero; otherwise use `G2DEB98[G53C48[actor*3+0]]`. Look up index `G53D42[target*8+column]`, then coefficient `G3B2A8C[index]`. A signed positive coefficient retains the **current** work-grid cell and stops candidate scanning. If no action qualifies, overwrite that occupant's cell with zero.

This coefficient path agrees with [BTRTN's weight producer](WeightProducerRaw.md), with explicitly different actor ownership. It does not establish authored coefficient values or displayed action meanings.

Overlapping participants have an observable consequence: an earlier rejection sets the cell to zero; a later qualifying participant only preserves that current zero and cannot restore the copied step value. An earlier acceptance can still be erased by a later rejection. The actor is skipped, so actor occupancy alone does not clear its cell.

No RNG is drawn here. The [first movement methods](MovementMethods001-003.md) call it after context31 MVSEEK and before enumerating/ranking candidates. Work-grid values are step-field values filtered by occupants, not independently computed attack damage or terrain costs.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_setmvwork.py" work-02`, choosing a new directory. Fixtures include category masks, target capability29 values0/2, zero/negative action masks, candidate counts0/3, negative/zero/positive coefficients, duplicate coordinates, active high flags and preexisting destination garbage. A nonzero capability with count0 still inspects ordinal0 in the raw contract; whether authored state can produce that combination is unknown. Invalid category shifts, out-of-range indices, coefficient initialization and full route acceptance remain unresolved.
