# Authored recipe discovery620

Gameplay reconstruction remains the current priority. Saving is disabled; checkpoint code/tests/evidence and all C3/performance failures are preserved. This milestone joins the existing canonical VM to a raw recipe-state reader and verifies the authored discovery routine. It does not add a host recipe scheduler, parallel state, crafting rules or save serialization.

## Priority and owner audit

The619inventory foundation is published in [GameplayReconstruction619](GameplayReconstruction619.md). A bounded independent CHANGEARM review found that its indexed nondebug callers are in later SC0800, outside the current first-battle route. Its transfer loop also uses a distinct template-like table G63905, while verified EQUIP status composition consumes G53C48. Their consumer relationship and CALCREVISE scheduling remain incomplete. CHANGEARM therefore moves below the earlier workshop/discovery dependency; no implementation was manufactured from its name.

Static STUDIO -> STUDIO3 -> ALCHEMY calls lead to CHECKRECIPE resource17468. ALCHEMY contains an ADDITEM call at wordAE1 and a CHECKRECIPE call at word12D5. Static order does not establish that every interaction reaches both. Full crafting still needs initialization, validation-before-mutation, ingredients/output/resource accounting and actual menu interaction evidence. The discovery scan can be tested independently without inventing those contracts.

## Scoped contract

Effective CHECKRECIPE is expected to match Readable ALF_ORIGINAL/DATA1 SHA7294d488fbb04dec9b0fabb5eae164e137ddb0773a1fc391530594831b432bb8,2204bytes/91instructions. ADDITEM retains619identity. Fixture also checks effective STUDIO/STUDIO3/ALCHEMY/ALINIT identities before using their static evidence. Only the complete CHECKRECIPE and ADDITEM bodies execute; an owned numeric call wrapper supplies explicit synthetic entry state. No authored body is sliced or replaced.

- Word0 copies2000global G8115F recipe flags into child locals5..2004. The scan considers IDs0..1999 in ascending order, with positive G38C8D9 output and zero incoming flag.
- Requirements G399BC9/G39A399 compare against G7EA49/G7EA4A; G39BB09/G39C2D9/G39CAA9/G39D279 compare against wrapped one-plus G7EA4B..7EA4E; G39DA49/G39E219 compare against G13F873/G13F876. A requirement greater than its supplied value returns without discovery. Gameplay labels for these resource/upgrade requirements are not inferred here.
- Nonzero G39AB69 selects an item-like table row via G8098F and width11 G31AC89. A nonzero selected cell blocks discovery. Nonzero G39B339 selects a prerequisite flag from the frozen incoming local copy; any nonzero prerequisite satisfies this gate.
- Three G39E9E9 entries are optional one-based G50D flag indices. Each nonzero entry requires the referenced cell to equal exactly1; value2 fails. The selected ALINIT source explicitly writes8005 at G39E9F4 (recipe3,slot2), so that requirement reads G50D[8004]. Other recipe3 inputs and actual event scheduling remain separate dependencies.
- A new discovery writes1 to live G8115F[id], G F686B[id], records the latter with1A2 and sets GF35A2=1. Existing nonzero raw recipe flags remain unchanged; repeated scans do not repeat the record operation for them. One newly discovered recipe cannot satisfy another recipe's frozen prerequisite until a subsequent invocation, even if it appears earlier in the current scan.

The native A0 target-selection and1A2current-data contracts are reused from NativeOpcodeEvidence; complete machine-ledger promotion remains separate. An independent review initially treated their globally unassessed status as absence of any scoped contract. Primary corrected this using the existing handler/operand evidence. OpenMaid remains secondary/profile-specific and supplies no acceptance oracle.

ADDITEM writes G50D[9000+itemID] for classifications1/2. A synthetic recipe requirement9625 therefore tests the shared flag-address mechanism with item624. **No shipped recipe dependency on that item is established.** The actual ALINIT requirement8005 belongs to a different flag index. Tests keep this distinction explicit rather than inventing a real recipe chain.

## Production integration and verification

GameSession.TryReadCanonicalRecipeFlag reads the existing canonical VM directly. It shares619admission with the quantity reader: no absent-state defaults, legacy fallback, duplicate owners, partial continuations, atomic publication, callback reentry or failed-step publication. It exposes the raw flag and explicit presence; it does not run CHECKRECIPE or modify discovery state. Authoritative ALCHEMY scheduling remains in authored scripts.

Focused proof: all eight numeric gates, special-table zero/nonzero, prerequisite zero/nonzero/nonbinary, output absence, preserved raw existing flags, last index, exact-one event requirement in slot2, first/second/third scan behavior, once-only current-data keys, unchanged quantity/balance and canonical save refusal. Selected619inventory and owner/quarantine regressions cover shared read-admission changes. Synthetic state does not close authentic startup, full workshop/gameplay, Unity/native/user or performance acceptance. No full-route replay is required for this source-only read API and numeric routine fixture.

Delegation: Luna independently reviewed the discovery snapshot/flag contract and late CHANGEARM reachability; a separate Luna reviewer checks the API/oracle. Primary verifies effective identities, owns all source/tests/processes and integration. Failed/speculative interpretations remain recorded with their correction; no competing device, Unity or Ghidra process is launched.

Frozen SDK8.0.403run CodexGameplayRecipe620A passes390recipe checks across24synthetic cases,1011inventory checks,13quarantine/lifetime checks and selected562shared-owner/input/budget regressions. Assembly SHA349125ea92e0582847f66dd320d71f76c0d6b419ae2346428ee986d9baf2dba8. All recorded source pins remained stable. No failed runtime attempt in620;619failed review and all previous failure records remain preserved. Exact active-owner absent recipe state is checked; exception/fatal/atomic admission is covered through the shared helper by the freshly rerun619matrix. No native device, Unity, audio, framebuffer capture, original process, Ghidra or save writes occurred. C3 remains OPEN and C4 gated; all outstanding timing/frame/manual acceptance remains unchanged.
