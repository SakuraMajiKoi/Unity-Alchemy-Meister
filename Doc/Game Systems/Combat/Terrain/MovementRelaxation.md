# MVSEEK edge comparison, updates and enqueue gate

After its cell-validation routine returns local9=0, MVSEEK executes words0x306..0x3CA. The effective217-instruction resource0x453F is pinned to SHA-256 `82732289F54E34771ADDD2EB2B182B5C980E3DAB1BA0A1EC5C1DCCC6D5CD8281`. This bounded region recovers the comparison exactly; it must not be replaced with a conventional best-path equation.

Let candidate coordinates be x=local18,y=local19, origin step score S=local4, resource score R=local5 and candidate cost C=local6. Read prior candidate scores Sold=G51AFD[y*27+x] and Rold=G52388[y*27+x]. Native signed32 arithmetic computes:

`old = wrap32(wrap32(Rold << 16) + Sold)`

`Rnew = wrap32(R-C)`

`threshold = wrap32(wrap32(int(Rnew < 16) + S) - 1)`

If `old > threshold`, return without updates. Otherwise, including equality, write S-1 into G51AFD, Rnew into G52388, and C into G52661, in that order at the candidate index. **The threshold contains only a boolean test of Rnew, not Rnew shifted16.** The old score does contain the shifted prior resource. A normal positive Rold therefore often rejects revisits regardless of a larger incoming resource score; overflow or negative values preserve their raw signed behavior.

Examples from raw interpretation: with S=5,Rold=0,Sold=5 and C=0, R=15 gives threshold5 and accepts equality; R=16 gives threshold4 and rejects. Rold=1 adds65536 to the old score and rejects these cases. Rold=65536 wraps its shift to0; it is not treated as an arbitrarily large priority. These are synthetic boundary values, without claims that all are reachable in gameplay.

After updates, enqueue `(x<<16)+y` into FIFO queue0 only if `G2A2D97>0` or signed `(G508DE[y*27+x] & G5340A)>0`. Otherwise the grids update but the coordinate is not queued. This strict positive test differs from the entry's nonzero mode test: negative modes take the9999 seed arm but do not force enqueue through this gate. Masked negative values also fail the positive test. Full meanings/initialization of the footprint/mask banks remain unknown.

Run `python -B "Doc/Game Systems/Combat/Terrain/audit_movement_relaxation.py" NEW_RUN_NAME`. [relaxation-02/result.json](relaxation-02/result.json) retains1,728 raw/equation cases over27 instructions, ordered writes and mocked queue appends, including equality, the15/16 threshold, negative/overflow prior scores and positive/zero/negative mode/mask values. [relaxation-01/result.json](relaxation-01/result.json) preserves the first result before the native shift-artifact pin was added.

Opcode0x59's pinned native handler0x4274C0 reads operand3 then operand2 and executes SHL EAX,CL; the count is masked by x86 to five bits and the result wraps32. Other arithmetic/pointer/branch and queue contracts are documented in the preceding [movement audit](../../RNG/Routes/FieldConsumers/Movement/MVSEEK-Field8-and-StoredRollOrdinal.md), [queue empty-value contract](../../Opcodes/QueueEmptyValue.md) and native evidence. OpenMaid provides no accepted movement-policy names.

No full path expansion, game/native/managed runtime or visual test occurs. The earlier cell gates, direction loop, initialized queue/retained local state and caller-supplied masks remain separate dependencies. No genre-derived tie rule, cost clamp or priority queue is substituted.
