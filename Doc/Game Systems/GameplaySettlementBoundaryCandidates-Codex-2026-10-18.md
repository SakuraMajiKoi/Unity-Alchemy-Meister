# Settlement and day-boundary candidates

Read-only follow-on audit after gameplay619-622. No runtime change, execution, native acceptance or save-development restart.

The referenced `Doc/Darkshade/kamidori-buildings-settlement-analysis.md` is absent. Existing database notes refer to it, but their claimed complete settlement/facility/furniture formulas cannot be reused as verified evidence. Do not repeatedly search for that report or import its claimed counts as implementation coverage.

Primary checked the Readable call index and numeric STUDIO3/EXPENSE bodies. STUDIO3 is a switch-based workshop command dispatcher: SALE, ALCHEMY, ENHANCE and EXPENSE are separate command branches, followed by a command loop. They are not a sequential crafting-then-day-end chain. The EXPENSE call alone does not establish day advancement. EXPENSE itself has an input/presentation loop and calls CALCSETTLE/DRAWSETTLE. CHECKREWARD also calls SHOWSETTLE, whose entry calls the same calculation and later display routine. Actual day/upkeep/debt ownership remains unidentified.

Candidate source identities from `_bin_conversion_manifest.json` and call-index metadata, not a fresh runtime VFS acceptance:

| Source | SHA-256 | Scope |
|---|---|---|
| ALF_ORIGINAL/DATA1/EXPENSE.BIN | 1b9f043d115f0643168e69a9a45392df4cc5227c4d2a49de518d4a77f68b6c33 | 234instructions; words3F2/3F5 call CALCSETTLE/DRAWSETTLE |
| ALF_ORIGINAL/DATA1/SHOWSETTLE.BIN | 4dc8f0a2cb378eab8c44933423f4734dd351407819c98ed60df954c335baf883 | 147instructions; CHECKREWARD word577 calls it |
| ENG_Patched/CALCSETTLE.BIN | d2614c96319afc1a90cef69728e26903d965561f9b527e2c26b0174e11bc7f90 | 230instructions; distinct from227instruction ALF body |
| ALF_ORIGINAL/DATA1/CALCSETTLE.BIN | fd6edc3282195f7a1ba623021407047ef05922d1ac35fc137cddb76e0721520e | Original variant; do not borrow translated offsets without matching identity |

STUDIO/STUDIO3/ALINIT/ALCHEMY identities were freshly verified by620, whose immutable result is `Tools/Artifacts/CombatC3Animated/CodexGameplayRecipe620A/Result/gameplay-recipe620.json`. That check does not cover EXPENSE/SHOWSETTLE/CALCSETTLE. A fresh effective VFS match is required before executing a fixture or treating selected offsets as runtime evidence.

The database notes identify a source arithmetic lead at translated CALCSETTLE words4DE/4E9/4F0/4F7: select price-table G30F108[item*3+2], multiply by G13F86F, signed integer divide by100 and accumulate G13FBB1. Loop inputs, complete initialization, quantity/customer/RNG influences, accumulator reset/lifetime and actual consumers must be traced before proposing a transaction. A short expression alone is not own-store or day-close implementation.

Prioritized missing contracts: first identify the true day increment and its caller, distinguishing preview/calculation/display from persistent commit; then pin inputs/reset/consumers and exact source variants; finally recover upkeep/debt/facility/furniture interactions with independent numeric expectations and focused same-VM fixtures. Existing FELLOW eligibility/refund/cancel and roster-to-participant revision remain the nearer implementation gate. This individual research gap does not block unrelated gameplay work.

Delegation: Luna located the absent report, source variants and candidate calls; primary checked metadata and the command dispatcher, rejected a sequential/day-close interpretation and retained only the bounded source leads. No Ghidra, original process, protected payload or writable original/save operation occurred.
