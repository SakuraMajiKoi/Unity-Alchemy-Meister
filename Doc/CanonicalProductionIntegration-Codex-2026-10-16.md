# Canonical production integration — 2026-10-16

Current acceptance status remains in [Plan](Plan.md) and [ProjectProgress](ProjectProgress.md). This note explains the functional dependency chain and evidence limits after the user's reprioritization. C3 remains open, C4 gated, shipping179 unchanged. No default canonical frontend or new native-timing save is enabled.

## Functional priorities and retained failures

Crashes, incorrect state, broken input, missing presentation, resource corruption, unrecoverable stalls and materially recurring performance failures block functional progress. Small timing differences can be deferred during development only when their lack of effect on gameplay/state/audiovisual sequence/interaction is established. The existing exact native timing and performance acceptance gates remain open; deferral is not acceptance. The failed551 counter extractor and incomplete native HP/timing comparisons cannot establish that a difference is harmless.

The553F compact route returned to FIELD and retained all246captures, but its1372.5894ms active interval remains failed: FB-016/failure`b514c6f31e2fa36792eb4774`. Main-thread CPU21.185ms and613globalcodec exchanges do not identify the cause. Focused554 in-memory codec/refill and muted audio/SE heartbeat profiles did not reproduce1.37seconds; the600active heartbeats peaked6.5243ms. These bounded results neither close the failure nor prove its harmlessness or recurrence rate. No further full battle replay was used for isolated interval tuning. FB-012, FB-015 and all other retained failures remain unchanged.

## Implementation boundaries now verified

| Boundary | Evidence | Scope still open |
|---|---|---|
| GameSession consumes the existing canonical VM/VFS/frame/movie graph by reference; no legacy bootstrap/state transplant | [555 manifest](../Tools/Artifacts/CombatC3Animated/CodexCanonicalGame555Manifest.json):27managed checks, real824pass LOGO client, joined retirement | Default frontend/bootstrap; native first-battle acceptance |
| Existing window input adapter can be passed to canonical builder, and authored binding writes reach its sampled device; pointer/wheel snapshots exclude duplicate legacy action masks | [556 manifest](../Tools/Artifacts/CombatC3Animated/CodexCanonicalInput556Manifest.json):244managed checks,9Mono native callback/replay checks, real LOGO graph | Physical/manual window and cursor behavior, actual production input attachment |
| Canonical composed backbuffer becomes a complete double-buffered Unity texture only after native Present success | [557 manifest](../Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557Manifest.json):65managed checks, independent2x3GPU pattern,2359296viewport bytes exact,553presented frames | Visible OnGUI/player/display cadence; representative battle publication performance |
| Live host keeps async authored-short worker separate from synchronous modal/manager/tail operations; journal defaults/tags/replay/resume preserved | [558 manifest](../Tools/Artifacts/CombatC3Animated/CodexLiveClock558Manifest.json):888managed checks and8Mono worker/journal checks | Synchronous callbacks were injected; no native cadence or production bootstrap acceptance |
| Unity engine Update drives the frontend consumer, adopted GameSession and texture; stops at terminal/budget boundaries and retires once | [559 manifest](../Tools/Artifacts/CombatC3Animated/CodexCanonicalView559Manifest.json):14actual engine Update checks, queued player loop/runInEditMode | Numeric VM/supplied frame owner; real canonical graph/view attachment and OnGUI/player acceptance |

557 includes full capture/row conversion/upload work: maximum active24.9453ms. Its four target overruns are ledgered (three FB-017, one FB-002), not hidden or presented as60FPS acceptance. Native D3D Present timestamps are not visible Unity display timestamps. Initial557B failed before any VM pass because the viewport verifier was called in setup; failure`3e77d7e8c0e91db782c9f2e6` remains. The subsequent correction moved the fixture check to route completion without runtime or threshold changes. Prewrite patch failure`beb235e681315a67ed5b22c5` also remains.

## Next gates and reuse

1. Capture authentic constructor time and live font-link/catalog inputs; remove fixture1000 and captured catalog dependence from the production bootstrap. Reuse the existing native constructor arithmetic and prepared font catalog, not legacy global transplantation. Preserve the exact inputs needed for later versioned persistence.
2. Deploy the owned verified movie helper and bind existing sound/audio owners, real window input and558recorded clock. Join cold readiness before live work and explicitly join owned retirement. Keep native movie pool/load-path and audible/manual limitations separate.
3. Attach559view to that same graph. Prove input/frame ownership and visible game-owned output in focused fixtures before one justified production first-battle route. Reuse555–558contracts only under their pinned identities and preconditions.
4. Exclude protected sources before resolution/decode and bind the existing registered-scene/shell/Appendix policies before exposing canonical protected navigation. An existing legacy guard is not a canonical producer guard.
5. Version every canonical producer/input/audio/resource/clock owner and validate reconstructed outcomes before adopting saves. Current canonical save rejection occurs before output writes; the workspace save infrastructure remains reusable, but a clock journal alone is not persistence.
6. Run meaningful same-build first-battle integration and mandatory formal native timing/performance/user acceptance. Retain failed samples and all exact gates. Shipping179 and protected legacy saves remain separate regression evidence.

## Why responses remain partial

A native handler, a legal producer, host integration, full lifetime/failure behavior, persistence and end-to-end acceptance are distinct contracts. Each new response closes the named boundary rather than promoting an entire request from one local pass. C020 includes the full implementation takeover and eventual return review, so it cannot be resolved by a GameSession API or fixture alone. Claude retains requester acceptance/closure ownership.

For other native requests, use [completion pathsR14](Game%20Systems/RequestCompletionPathsR14-Codex-2026-10-15.md) for retained contracts and unknowns; this note and the latest Plan supersede its work ordering under the2026-10-16decision. C-015/C-017format/archive/layout remain accepted. C-016/C-018cursor producer/host/lifetime gates remain separate; keyboard-route success is not cursor acceptance. Restricted investigations stay parked and are not prerequisites to repeat. Preserve uncertainties and immediately move to a different permitted dependency when one investigation is blocked.
