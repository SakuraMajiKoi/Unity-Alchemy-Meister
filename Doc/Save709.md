# Canonical current-progress Save/Load709 — boundary audit

The next implementation follows the shared708G development-build verification and its normal-presentation user check. Shipping Save/Load remains disabled. The existing675 named initial Workshop Mode recipe reconstructs an outcome; it does not save changes made during play.

The bounded independent audit is retained in `Tools/Artifacts/Save709/boundary-audit.json`. The primary checked its separation against `CanonicalSave663`, `WorkshopMode675`, `SaveFormat`, `NativePresentationSaveMigration` and the canonical refusal in `GameSession.ValidateNativeSavePolicy`. No native payload, protected presentation or installed save root was opened for this audit. Native findings reuse the cited retained evidence; they are not a new native execution proof.

The native continuation uses the game-save type3 loader at0040FAA0, presentation helper resets, optional CALLBACK_LOAD execution and saved-context continuation through0040F0C0. Callback sentinel -0xB also resumes that context. This save type is distinct from graphics queue type3. Authored SAVE exposes commit19E at33F0 and load1A1 at2D28, but the canonical listing-only guard still denies both. No generic frame/idle stop has been established as a safe save boundary.

The first implementation must select and prove one authored Workshop/Town save boundary. At that boundary, inventory the VM/context/global/value aliases and knownness, current-data dictionaries/queues, RNG, callbacks, input/audio and the required presentation/resource owners. A complete-frame predicate alone is insufficient. Unsupported live producers or unknown required owners must refuse before a file write; they must not be silently reset or replaced with legacy state.

Use an opt-in development format under `Ported Game/Saves/` or an isolated test root, with explicit version/capability/source identities and no in-place overwrite of existing evidence. Reconstruct into a separate candidate, compare the outcome and subsequent continuation against uninterrupted execution, and only then permit active-session replacement. Failed candidates must leave the original session intact. Save/load clicks must not become VM confirmations.

This does not authorize native S4SD import/export, active-movie/mid-animation serialization, thumbnail content inspection or arbitrary source admission. C3's producer/clock/GPU ownership requirements remain open. Loading must later be measured launch/action-to-rendered-and-controllable readiness, with a2s ceiling; moving work into a later visible stall does not satisfy it.

Agent test: read-only owner/boundary audit; no current-progress persistence implementation or acceptance yet. Current User test **must** is the shared708G normal-presentation smoke check in [Unified708](Unified708.md). Next actionable step: prove the selected authored save boundary and implement its owner-completeness/refusal checks before enabling the first current-progress writer.
