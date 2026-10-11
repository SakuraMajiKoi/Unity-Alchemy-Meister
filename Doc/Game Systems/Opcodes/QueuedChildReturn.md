# Queued child return and next dispatch

Verified selected native RET002 branch for return marker−10, plus its loader/saved-state producers. [Source](audit_queued_child_return.py), [queued-return-01 result](queued-return-01/result.json):77 fresh native instructions,28 exact site checks,768 selected-equation fixtures. Reproduce `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_queued_child_return.py" queued-return-02` with a new directory. Pinned age.exe SHA-256 is `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.

The earlier [queue dispatch proof](AppendAutorunQueue.md) establishes frame/state capture and pending positive child loading. Fresh code now bridges its return marker: queue consumer40F4D0 assigns VM57FA4=−10; common loader40E6B0 copies57FA4 into the selected frame's57FEC. RET418360 reads active-frame57FEC into57FA4, distinguishes ordinary nonnegative returns and the separate−11 arm, then enters the queued restoration branch exactly for−10. Other negative markers follow another error arm, outside this contract. No diagnostic or referenced string is read.

The−10 branch at4183D6..418447 restores these fields in order:

1. Restore active frame57FA0 from saved57FA8 and write that restored frame's progress58014=0.
2. Read current A5198, retain bit14 (`&4000`), OR saved57FAC, clear gate73D60 to0, clear bit21 (`&FFDFFFFF`) and publish merged A5198. Numeric flag names remain unknown.
3. Compare read cursor73D4C with write cursor73D50 using signed comparison. If read>=write, skip dispatch. Otherwise compute wrapped(write−read), and skip if that signed result<=0. Otherwise call40F4D0.

This provides a next-child release after a queued child's ordinary−10 return. The consumer still has its independently verified635D8 atomic gate; a dispatch call does not prove another child was loaded. Nor does it imply an eager loop that executes all pending children inside1F5: outer end releases the first consumer invocation, and each−10 child return can release another. A zero queue item consumes one cursor entry and returns without a child; this selected return branch therefore supplies no automatic subsequent child-return trigger for that zero item.

Fixtures vary saved parent0/2/35, current and saved flag combinations, and signed cursor pairs including extrema. Current bit14 survives return independently of saved flags; saved bit21 is cleared. The extra signed wrapped-difference gate matters for invalid extreme cursor pairs: read−1/writeINT_MAX passes the first comparison but its difference becomes INT_MIN and suppresses dispatch. These are supplied edge states, not valid authored queue bounds.

Method scope: fresh native instruction checks plus explicit equations, not full RET emulation or live loader/child execution. Existing Ghidra opcode002/common-loader exports and pinned dispatch agree. OpenMaid lifecycle names are comparison leads already recorded in [queue evidence](AppendAutorunQueue.md), not authority for Kamidori's marker/bit behavior. No failed audit run occurred; an initial search for zero-padded CSV opcode spelling found no row, then inspection confirmed the census uses0x2/0x3 formatting.

Route implication: the [ADDILL outer end](AtomicUpdateAndQueueRelease.md) may initiate this queued-child chain before the script returns to its ordinary caller. Exact pending entries, child effects/draws, outer nesting, atomic changes during child execution, exception unwinding, and main scheduler resume order remain unresolved. Numerical no-draw status/AI bodies cannot close that route-wide stream without these owners.
