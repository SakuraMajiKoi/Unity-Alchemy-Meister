# Configured cursor caller and ordinary constraint retirement on shared memory

The fresh `0x087` caller confirms a **conditional tail transfer**, rather than an extra CALL, to the already verified `48C7D0` refresh helper. In the prepared ordinary contract, a zero constraint flag leaves the configured helper's old-host-handle return in EAX; a nonzero flag tails into refresh, whose normal result is 1. That integer return distinction is not a justification for changing VM dispatch behavior without its own integration proof.

Fresh reviewed collection `86ef725cbf50400eaa423f8333761a96` completed successfully with no owned processes left, unchanged original/tool/research metadata and no original execution. `configured-caller-dispatchjoin-exact-export-codex-235ca81da52549b7a36cf9cf262d223a/result.json` checks **33 primary sites**: 16 caller sites and 17 short-dispatcher sites. The caller's recorded frontier is exactly the known refresh entry `48C7D0`. This investigation joins its previously verified graph; it introduces no new switch seed or automatic target following. The excluded raw flag-store candidate is outside the collection budget and is not consulted.

`project_configured087_constraint_normal_shared_join.py` passes **2,592 prepared cases**, including **1,152 supplied slot callbacks**, in `configured087-constraint-normal-shared-join-codex-55fbe671e4c6441580e0211297c0a8a2/result.json`. Axes: two VM bases, two frames, three constraint values, two configured handles, three previous host handles, three command lists, three enabled/pointer combinations, two byte patterns and two register/callback profiles.

The same byte memory joins the actual caller, configured helper `48D110`, tail refresh `48C7D0`, **prepared empty-rectangle** path of `48C620`, known installed short dispatcher `48CE90`, first-match list helper `40A720`, actual ordinary generic copy `557260`, and slot helper `4344D0`. Host SetCursor and object callbacks remain explicit ordinary-return adapters. The rectangle preconditions make its action branch empty; no positive rectangle record is fabricated and no rectangle/host action helper is followed.

Verified prepared order and state:

- Progress **1** is published before configured-handle application. The configured handle is supplied to the host bridge and then mirrored to active state, preserving the configured word.
- A zero constraint flag skips refresh and returns the supplied previous host handle. A nonzero flag executes the tail refresh and returns **1** on normal completion.
- Refresh supplies the sentinel point pair, then dispatches **22**, reloads the vtable, and dispatches **23**. The dispatcher invalidates the corresponding record word **before** list and slot retirement.
- The dispatcher's **first list helper receives the window owner in ECX**. This closes the earlier local receiver uncertainty for this known dispatcher contract. Canonical owner and dynamic-table production remain separate.
- List retirement removes the first equal ID with the actual generic copy; subsequent IDs retain order and trailing storage is not cleared.
- Enabled nonnull slots invoke the supplied callback with the object on the stack and its table in ECX. The owner slot is cleared only after normal return. The callback is not identified as a destructor.
- A supplied first callback may replace the vtable and mutate the flag. The second dispatch observes the replaced table, and the final flag clear happens after both dispatches return. These are synthetic mutations that distinguish ordering, not evidence of real native reentrancy or exception cleanup.

The independent equation checks the complete **prepared** window, command-list, cursor-owner and progress images, entry ESP/nonvolatile registers and 64 incoming stack bytes. Every joined child has its entry ESP, return token, nonvolatile preservation and actual local RET cleanup checked before the explicit normal transfer bridge. Prepared guard sizes are not native object sizes or initialization defaults. Supplied table cells, CRT feature 0, imported API cell and frame identity remain unchanged.

The host handle/return/stdcall, callback return/RET4/mutations, dynamic vtable, valid owner/list/frame/table storage, generic CRT path and empty rectangle are supplied. Physical native CALL return-slot histories, unwind/nonreturn, positive rectangle producer, callback body/real object lifetime, real host cursor effects/timing, positive flag writers/value domain and canonical startup remain unknown. No game, host API, FPU, fault, error, protected payload, provenance, parked or restricted operation was executed. This does not complete `0x086`/`0x087`, promote the 68/437 accepted count or establish canonical Unity publication.

Root owns primary verification and execution. Source-only reviewers examine separate state-equation and call-boundary questions; their reviews do not inspect native exports/results/bytes or execute tests and share the pinned CPU dependencies. Review agreement is not independent decoding or native acceptance. One initial state reviewer claim confused a DF assertion from the standalone list model with this file; the reviewer re-read the exact current source and retracted that blocker. No source, fixture or golden was changed to accommodate it. The executed source SHA-256 is `1f3eb0414122830c985c51efdad9ca4c67f9d73e156123aa74d1ee7aa3747b3f`.

The call-boundary reviewer identified an explicit method limit: the model merges GPRs, but does not propagate condition flags and supplies DF clear independently at child entries. The separate local CFG audit `audit_configured087_cross_call_condition_dependencies.py` checks **11 recorded CALL continuations** with zero unresolved condition dependencies in `configured087-local-condition-gate-codex-9fd6a391fe094791a1d11b0086ef8e49/result.json`: recorded continuations define the consumed condition bits before reading them, or reach return/another separately audited call. It never follows a call target. This checks that particular local dependency; it does not establish actual flag values, cross-call DF preservation, the copy child's other paths or full ABI. DF clear remains a supplied entry precondition.

Reproduce:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_configured087_constraint_normal_shared_join.py'
```

Next native work concerns permitted upstream owner/rectangle initialization and real callback/positive-writer contracts. A missing producer or individual parked dependency does not stop unrelated work. Claude owns managed/player integration and any mandatory native-versus-port user check. No runtime build or current user test is supplied.
