# Enemy movement: recovered conditional draw order

This is a verified **partial order** from pinned numeric callers/methods. It does not establish a complete route-wide native stream. Native opcode60 advances its CRT/phase state before evaluating the modulus, as recorded in [NativeRngContract](NativeRngContract.md). Stored `G4F9DC` reads are distinct from fresh CRT draws.

| Owner | Fresh bound100 draws in recovered scope | Ordering |
|---|---|---|
| [MVRTN](../AI/MvrtnRulePolicy.md) | One for each mapped entry passing flag and positive-cap gates | Entry index ascending; before threshold check and method invocation; threshold0 still draws |
| [M001](../AI/MovementMethods001-003.md) | Zero | Usage increment/result only |
| M002 | One per nonzero interior work cell | All draws occur row-major before sorting or any route attempt |
| M003 | One per eligible participant | All draws occur participant1..49 before sorting/routing; duplicates count separately |
| [M004](../AI/MovementMethod004.md) | Zero on arrival/unreachable/empty paths; otherwise one per cell positive in both grids | Goal MVSEEK→work filter→actor MVSEEK, then all row-major draws before sort/routing |
| [M005](../AI/MovementMethod005.md) | Same conditional candidate draws as M004 | Direct-coordinate goal and alternate-arrival check precede preparation; normal success does not increment usage |
| [M006](../AI/ComposedMovementMethods006-017.md) | One target-tie draw, then one bound100 draw per positive route-intersection cell | Target scan has no positive-work gate; route scan uses G4287/G4288; complete numerical helper composition supplements the earlier corrected caller mocks |
| [M007](../AI/MovementMethod007.md) | One destination draw, then conditional bound100 candidate draws | Destination draw precedes goal preparation; duplicate coordinates remain separate choices; failed later routing does not refund it |
| [M008](../AI/MovementMethod008.md) | Conditional bound100 candidate draws only | Fifty-slot object sorting is deterministic, including unused-slot fallback; no usage increment on success |
| [M009](../AI/MovementMethod009.md) | Conditional bound100 candidate draws only | Two-filter multiplicity does not duplicate sorted object slots; deterministic fifty-slot selection precedes goal preparation |
| [M010](../AI/MovementMethod010.md) | Conditional bound100 candidate draws only | Inclusive signed resource-percentage gate precedes all movement; type15/16 object sorting adds no draw |
| [M011/M012](../AI/MovementMethods011-012.md) | Conditional bound100 candidate draws only | M011 arrival advances cyclic cursor/usage but leaves result0, potentially allowing later policy entries; M012 uses mode2 goal search and strict arrival cap |
| [M013/M015](../AI/MovementMethods013-015.md) | Conditional bound100 approach draws only | M013's first cell sort uses fresh0, then randomized approach; M015's selected-object gradient-difference gate precedes all candidate rolls |
| [M014](../AI/MovementMethod014.md) | One bound100 per positive aggregate/actor-step candidate | All target searches and summed-grid occupancy erasure precede row-major draws; positive wrapped keys sort ascending; actor-sum equality skips routing |
| [M016/M019](../AI/MovementMethods016-019.md) | One target-bound draw, then conditional bound100 approach draws | M016 appends lower-scoring qualifying targets after its last strict maximum; M019 retains conventional maximum ties |
| M018 | One bound100 per admitted participant | Incoming mode/origin are inherited; fixed G538C3 coefficient row governs admission; no destination-choice draw |
| [M017](../AI/ComposedMovementMethods006-017.md) | Zero | Stable current-resource sort has no randomized tie breaker; initial helper inherits mode/origin |
| [M051](../AI/ActionMethod051.md) | Two variable-bound draws after target-list formation | Nearest-target tie choice first; selected target's action choice second; count1 still draws |
| [M053](../AI/ActionMethod053.md) | One variable-bound draw after full scoring | Choice among maximum-score target/action pairs, including zero-score ties |
| [M052/M054](../AI/ActionMethods052-054.md) | Two variable-bound draws | Minimum-resource or restricted-nearest target choice, then its action choice |
| [M061](../AI/ActionMethod061.md) | One variable-bound draw | Minimum percentage target tie choice; projected-resource action recurrence draws nothing |
| [M071](../AI/ActionMethod071.md) | One final variable-bound draw when candidates survive | All action/cell/helper evaluations precede it; ranged-action resets can remove earlier winners |
| [BOMBSEEK](../AI/BombseekGeometry.md), [SETBOMBTARGET](../AI/BombTargetPublication.md) | Zero | Complete numerical geometry/target publishers contain no RNG/child scripts |
| [MVSEEK](../AI/MvseekComplete.md), [SETMVWORK](../AI/MovementWorkFilter.md), [SETROUTE](../AI/SetrouteBacktracking.md) | Zero | Full numeric bodies have no RNG/external calls |
| [CALCSCOPE](../AI/CalcscopeComplete.md) | Zero | Eligibility, paired position marks and three action-list publishers; can change later draw eligibility |
| [BTRTN caller](../AI/BtrtnPolicyAndCoefficients.md) | Zero | Probability reads stored G4F9DC[aliasedParticipant*20+entry]; opposite-participant coefficient publication precedes policy; [all five real RTN_B children are composed](../AI/ComposedBtrtnSelection.md) |
| [RTN_B001..005](../AI/BattleActionMethods001-005.md) | Zero | Complete bodies add no fresh draws/children; B001 cyclically rereads20 stored rolls by admitted-candidate ordinal; other four selectors are deterministic |
| [FIELD retry gate](../AI/ActionRetryGate.md) | Zero | Capability33 compares stored row0; does not advance a cursor there |

For an eligible rule invoking M002 withN candidates, the scripted order is its policy roll, then allN candidate rolls, all route attempts, then caller clock/service checks, then the next eligible policy roll if the method returns flag0. A successful method stops the list. Rejected/unmapped/capped entries do not draw, except that a mapped entry rejected by the probability threshold already consumed its roll. M004 can continue without candidate draws after its arrival-count check, so “one draw per action” and “one draw per rule plus one tie roll” are both unsupported.

[Composed movement evidence](../AI/ComposedMovement.md) closes numeric helper effects for M002/M003's bounded fixtures; M004 has a separate composed proof. The original MVRTN fixtures mock methods, CALCSCOPE, ATSEEK, clocks and native20C. A subsequent [shared-cursor composition](../AI/PolicyMovementSharedStream.md) joins real numerical M001..003 to MVRTN in5400 fixtures, including60 where a later policy draw follows method draws. It retains CALCSCOPE/ATSEEK/service mocks and synthetic clocks. Scripted fixture rolls do not validate a native seed or global CRT interleaving.

[Composed bomb selection](../AI/ComposedBombSelection.md) closes M071's numerical BOMBSEEK/SETBOMBTARGET boundary in864 cases. Its zero-or-one direct draw occurs after every ranking evaluation and before the final selected-tuple helper pair. These helpers add no direct draws; preceding MVRTN and following FIELD execution remain separate.

All25 mapped bodies (1..19,51..54,61,71) now have bounded numerical proofs, with numerical helper composition for all movement methods1..19 where called. This is not complete AI or route coverage: action selectors51..54/61 retain documented mock boundaries. Unresolved route joins include FIELD actor helper and DRAWCHSTATE effects, initializer and reseed owners, native20C rendering/callbacks and other threads using shared CRT, stored-buffer refresh/reset cadence, conditional SETEN growth and CALCDMG204/207 draws, and exact battle/field path reachability. [A753](../AI/CallbackReturnState.md) dispatches up to32 mutable callback slots, preserves return status and can add child RNG: it is not a simple wait. [SELACT mapping](../AI/SelactPairedMapping.md) sometimes invokes BTRTN twice, while its positive-distance original-actor path skips those paired calls. [Refill/exchange order](Routes/Order/Refill-and-Exchange-Order.md) and [growth](../Tables/FieldMeanings/SetenTemplateGrowth.md) retain their separate scopes; linear file offset order does not join these paths. [Result dispatch](../AI/PolicyResultDispatch.md) establishes that MVRTN includes action channels2/3/4 as well as movement1; this file's earlier movement terminology covers only part of that policy.

[FIELD result3/result4 prefixes](../AI/Result34/FieldResult3-4-PostMvrtn.md) have no reachable direct opcode60 before first external script handoff under complete bounded conservative branch exploration. Native graphics/service effects and all child/post-boundary paths remain open. [Phase resource arithmetic](../Combat/FieldResourceTick.md) and [counter mutation slices](../AI/ScopeStateOrigins.md) likewise add no direct draws, with child/lifecycle joins separately scoped.

[Composed paired selection](../AI/ComposedSelactSelection.md) additionally joins SELACT6F8..9AC to true CALCSCOPE/BTRTN/RTN_B bodies and controlled paired publication:3,072 states, no fresh RNG. It does not join live UI selection, stored-buffer refresh or native stream scheduling.

[CALCILL/ADDILLSUB composition](../Combat/StatusGateAndApplication.md) verifies conditional stored-cursor advances across18 supplied three-slot sequences. Positive-input rolls advance before later capability rejection; nonpositive dispatch skips the roll. Fresh CRT, wrapper hooks and revision remain outside this proof.

[Native1F4/1F5 queue release](../Opcodes/AtomicUpdateAndQueueRelease.md) adds a concrete route boundary: ADDILL outer return can dispatch a pending script after revision, whereas nested atomic state or gate73D60 defers it. Complete route order must include pending child execution; direct no-draw numerical bodies do not prove uninterrupted native adjacency.

[Queued RET−10 bridge](../Opcodes/QueuedChildReturn.md) restores the interrupted frame and clears dispatch gate73D60, then may call the pending consumer again. Route reconstruction must distinguish release, child execution/return, zero queue items and atomic suppression; eager full-drain behavior is not established.
