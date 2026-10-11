# Status gate, application and stored-roll order

Verified numerical composition: all25 CALCILL343B instructions and55 ADDILLSUB4439 instructions, with the ADDILL343C wrapper's exact five-opcode structure checked separately. [Audit source](audit_status_gate_application.py), [gate-application-02 result](gate-application-02/result.json):14,016 cases and18 ordered three-slot sequences. Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Combat/audit_status_gate_application.py" gate-application-03`, with a fresh directory.

Effective VFS hashes match the immutable Readable bytes. Pinned native signed comparisons,32-bit arithmetic, signed remainder and pointer lookup evidence is rechecked; numeric indexes and OpenMaid comparison limits remain in the [earlier CALCILL contract](Modifiers/CALCILL-roll-gate-contract.md) and [ADDILL contract](Modifiers/ADDILL/ADDILL-status-effect-contract.md). The new projector executes both complete numeric bodies against independently composed equations, compares every supplied global and checks ordered read/write events. It runs no original executable or runtime.

The composition boundary is deliberate: when CALCILL dispatches ADDILL, the audit invokes the actual ADDILLSUB numerical body and records that revision is required. It does not execute wrapper hooks1F4/1F5 or CALCREVISE. Thus it proves the gate and initial mutations under the supplied wrapper boundary, not final revised stats/resources. The wrapper independently reads as1F4→SUB4439→REVISE343D→1F5→RET; even a rejected subroutine return is followed by revision on that ordinary wrapper path.

Let u=G2A9B89, s=G3B2238, v=G3B2239, C=G618FC[u*30+s]. Exact numerical order:

1. C>=5 exits. Otherwise the conjunction G3B2276[s]==0 and G2B66AC[G53BB2[u]]!=0 exits. Both paths preserve the stored cursor.
2. v<=0 dispatches without a stored roll. For v>0, read G4F9DC[G538C3*20+G534D4], publish it to G2A3236, then advance G534D4 using signed remainder of wrapped(cursor+1) divided by20. Only afterward read the width10 threshold G3B2A98[G2B5EDC[G53BB2[u]]*10+G3B223A[s]]. Dispatch exactly when saved roll<threshold; equality rejects after consuming the roll.
3. ADDILLSUB checks that same threshold for nonzero, then reads capability G548C8[u*1000+G3B2258[s]]. A nonzero capability rejects mutation. Neither guard refunds an already consumed roll.
4. Write D=wrap(G60D44[u*30+s]+v), floor it to C when D<C, then cap it at5 when D>5. This is ordered floor/cap publication, not an assumption that C is a valid intensity.
5. D==0 clears G61320[u*30+s]. Otherwise D==C writes−1. Otherwise candidate=G3B22D0[s*5+wrap(D−1)]; v>=0 publishes it, while v<0 publishes only when the prior target is signed-greater than candidate.

There are3,552 stored-roll reads and5,376 ADDILL dispatches in the14,016 fixtures. Neither numerical body invokes fresh opcode60. All18 three-slot sequences reuse one cursor/state: nonpositive inputs add zero cursor advances; positive inputs passing the initial gates advance once apiece. Starts0/18/19 test wrap between slots. This is a conditional stored-buffer order, not native CRT draw order.

The bounded fixture set varies count0/4/5, incoming−1/0/1/3, old intensity0/4/5, current target3/9, both initial gate flags, threshold0/7/100, cursor0/19, roll6/7, capability0/1 and slots1/5. Additional explicit slot17 states exercise negative count, signed-extreme old intensity/input, negative cursor and INT_MAX cursor. Adjacent-address values are supplied explicitly; these do not establish allocation validity or authored reachability. Missing global cells fail rather than becoming implicit zeros.

Retained failure: [attempt01](gate-application-01/failure.txt), [source snapshot](gate-application-01/audit-source.py), guessed26 instructions and attempted to decode one footer word as an opcode. Raw instruction boundaries end at wordAC/RET, yielding25 instructions. Attempt02 corrected only that count/scope label and passed; game equations were unchanged. Header/footer values are not promoted into semantic defaults.

Unknowns: wrapper hook effects, complete CALCREVISE prefix and resulting final state, status labels/selector bounds, actual sequential CALCDMG slot reachability and other stored consumers between calls. [Revision arithmetic](../Tables/FieldMeanings/RevisionFields.md) and [FIELD phase tick](FieldResourceTick.md) retain separate precise contracts.

[Fresh native wrapper-hook evidence](../Opcodes/AtomicUpdateAndQueueRelease.md) now establishes that outer1F5 can release a queued script after revision. The uninterrupted18 sequence fixtures remain scoped synthetic state; intervening queued children can change native state/RNG.
