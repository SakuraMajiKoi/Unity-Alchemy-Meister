# Party user-click failure and corrected guard653

The user check on652Bfailed: clicking Party threw `Development FIELD Save/Load table unavailable`, then the canonical Unity view stopped updating. The frozen frame was a blocking defect, not loading progress. Three matching user-session logs are retained under Tools/Artifacts/Frontend576/CodexPartyLive653UserFailure. The prior652navigation diagnostic ran before live guard activation and therefore did not verify this input path. Its navigation evidence remains scoped; its user-launch recommendation is withdrawn.

## Cause and bounded correction

The development Save/Load pointer guard strictly required every accessed local cell to be explicitly written. FIELD12Euses bounds base0, whose inset cells0..3remain authored unwritten zero. The VM's ordinary integer read uses ValueOrZero, but the guard's first attempted inset1read threw. This happened even for a Party click, since the guard checks the Save/Load rectangles before forwarding ordinary input.

Only FIELD inset0..3now use zero when unwritten. Count2EE4, Save rectangleFD8..FDB, Load rectangleFDC..FDF, Xorigins11/12and Yorigins7E1/7E2remain strict. The rectangles are populated by opcode64at55C/570, origins by64at638/64C. Effective FIELD SHA256is0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4. This matches ordinary native-compatible integer-read semantics; no gameplay state is assigned and no missing geometry is silently accepted.

The same guard is activated at the authored complete FIELD boundary before staged menu diagnostics as well as before real local input. Both snapshot paths pass through its Observe method. Window attachment remains one-shot, VM/script guard identity cannot change, and the original native action/raw-button filtering plus pre-effect/resolver Save/Load backups remain. The confirmation counter measures confirm-down snapshots, including held repeats and child menus; it is not a click count or a count of blocked gestures.

An independent read-only source review confirmed the narrow zero defaults, explicit geometry initialization and guard activation/ownership. Root owns all mutations, build and runtime execution. No other Unity/Ghidra/native process was delegated. No default startup profile or user lifetime cap changed.

## Verification and remaining gates

New sparse-inset regression653A reproduced the user's exact exception before the fix. Corrected653Bpassed365focused checks;653Cpassed368, including sparse Party forwarding, sparse Save/Load suppression, pre-handoff guard activation, immutable guard ownership and refusal of missing non-inset geometry. Existing asymmetric-inset, held/released, swapped-button, keyboard and child-bank tests remain. These are scoped managed proofs, not physical-input acceptance.

Fresh653Areal6000.5.8f1development build passed in91.7810s with fresh success marker/output, unchanged source/protected hashes and active license. Only the development input guard and provider activation/capture seam differ from652B; route, clock and resource-preparation sources remain unchanged. Reuse the successful652normal-timing reference rather than replaying it for this guard repair, and compare the new pre-menu state to it.

Failures eaf3aa6c0a51db150e7563a4(user) and b42068e6613061a7f8ddb8a0(regression reproduction) remain immutable. Prior pixel differences, complete resource/context/readmark/Sound lifetime unknowns, slow loading and every C3/performance failure remain open. Saving/loading and shipping/legacy saves stay unchanged. No automatic process retry or shutdown is added to normal use.

The corrected653player passed Party entry, Status/return, all eight categories and FIELD return with the guard active. It recorded30confirm-down samples, no logged exception and no changed protected/binary pins. Local input attached at111419.1142ms; the bounded harness completed in122.6127s including process startup and forced OS retirement. All eleven game-owned PNG byte hashes exactly match652's previously inspected frames, so those visual observations are reused without reopening unchanged images. No new physical-input or normal-close proof is inferred.

Pre-menu104472global rows and all ten compared semantic/readiness checks exactly match the retained reference. Reference pixel equality still fails. Corrected persistent launcher `--check-only` admission passes in the normal context without launching. The root launcher admits only this exact corrected build after the reviewed guarded-menu/comparison evidence; old652is no longer offered.

**User test must:** relaunch the same root `Play Canonical FIELD Development.cmd`, click Party, right-click back to FIELD, then try Select Unit. It should open the same Party screen instead of freezing. Close it yourself when finished. Loading remains slow and variable (this diagnostic about123seconds); this repair does not solve setup performance. Save/Load remain disabled.

Next actionable step after the corrected manual entry check: continue reachable character/item/equipment interactions on the same running canonical session. The653manifest records the guarded agent pass and still-open manual gate.
