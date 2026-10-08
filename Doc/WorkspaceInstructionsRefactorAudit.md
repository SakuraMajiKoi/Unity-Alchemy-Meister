# Workspace instructions refactor audit — 2026-10-08

This audit concerns documentation only. It does not accept a new build, change C3/C4 gates, or promote historical tests to current results.

## Before/after and preservation

The complete original instructions were read and classified before editing the active file. Three focused read-only reviews covered every line: 1–800, 801–1600 and 1601–2394. The primary review checked the permanent rules, current acceptance baseline, safety details and the authoritative save/feature documents. Reviewers made no changes and performed no native/runtime verification.

Before: **518,440 bytes; 2,394 lines**. Original SHA-256: `e88d47e077d27c05e31de545a5290e9a506ceacc02f4b8bf851eeaf45c806867`.

The [historical archive](History/WorkspaceInstructions-2026-10-08.md) contains an explanatory header followed by **every original byte**, including unique native findings, user verdicts, hashes, failures, old frontiers and artifact paths. Its embedded “current/latest,” permission prompts and next steps are historical provenance, not executable policy. The active instructions link the archive but do not require a full journal replay.

The [machine verification record](History/WorkspaceInstructionsRefactor-baseline.json) records the original/archive identities, final size/count, checked references and progress-source independence. Final measurements and verification are recorded below after replacement.

## Requirements disposition

“Merged” means retained in the named active section without duplicated chronology. “Moved” means detailed technical/history evidence remains accessible in the exact archive and relevant existing docs; it does not mean a native contract was rescinded. Original line numbers below refer to the unmodified archived payload, excluding its new header.

| Original requirement / decision | Original lines | Disposition and active destination |
| --- | --- | --- |
| Reload instructions each session; preserve fidelity, budget, determinism, persistence and manual acceptance | 1–16 | Merged into introduction, native-fidelity contract, testing and milestone policy. |
| Beneficial supported Luna delegation; specialization/context isolation; bounded tasks | 5–9 | Retained in Conditional GPT-6 Luna delegation. |
| Focused context, safe shared ownership, findings evidence/assumptions/unknowns/changes/verification | 7–9 | Retained in delegation; all subagent gates remain binding. |
| Primary integration/regression/acceptance responsibility; independent native verification; cost overhead and no silent model substitution | 9 | Retained in delegation; availability must be rechecked. |
| Deterministic script/report/metadata; definitions/sources/denominators/unknowns; independent stage matrix/history/deltas/regressions | 11–15 | Retained in reporting and matrix; source hashes and explicit unknown stages stated. |
| Workflow-improvement session-only stop | 17–19 | Removed from active instructions because that task completed, as explicitly requested. Its permanent policies and future C3 autonomy remain. |
| C3 OPEN; C4 gated; historical proofs/factory limits do not constitute acceptance | 23–80; repeated throughout | Merged into milestone policy; changing build/frontier/test status belongs to report/metadata/plan, not instructions. |
| Fresh native-timing checkpoint selected; no inferred timestamps; legacy format1 immutable/ineligible; separate compatibility migration | 25–27; 70 | Retained explicitly with [NativePresentationSaveMigration](NativePresentationSaveMigration.md). No pending migration preference remains. |
| Canonical startup/source/window/device/font/config ownership | 67 | Retained C3 gate 1; fixture defaults/cleanup profiles are insufficient. |
| Actual manager/view/queue/atomic/wait passes, real clocks/input/audio and target lifetime | 68 | Retained C3 gate 2. |
| Same canonical owners active in Unity/GameSession, prepared immediate actions, fresh-start route | 69 | Retained C3 gate 3. |
| Version full producer/clock/input/audio/epochs/knownness/cache/allocation state; uninterrupted/save/load/replay/transient equality | 70; 1471–1483 | Retained testing/persistence and C3 gate 4; detailed owner list in save-migration document. |
| Pre-hit battlers/status, Crossed Swords, authored entrances, Attack Order/Podests, intermediate/settled HP, all twelve phase gates | 71; 1667–1674 | Retained C3 gate 5 and comparison rule with [CombatBattlePresentation](CombatBattlePresentation.md). |
| Full viewport, actual PTS, no interpolated missing frames/arbitrary parity threshold/self-matching golden acceptance | 1653; 1667–1674 | Retained comparison rule; exact diagnostic pipeline remains in battle-presentation docs/artifacts. |
| Same corrected build, 16.67 ms/no repeatable avoidable stalls, complete publication, timing/audio/state/RNG/input/replay/save/cleanup, manual acceptance | 72; 1908–1916 | Retained C3 gate 6 and native-fidelity/testing contract. No isolated fixture closes gameplay gates. |
| Urgent post-C3 graphics/window/resolution/movement/Control/SP/FS and fully controllable initial save load ≤2 seconds | 76; 1622–1624 | Retained milestone policy, linked [Plan](Plan.md)/[CombatRequirements](CombatRequirements.md). |
| Current runnable user test only, agent results and concrete next agent action | 1617–1619; 2023–2033 | Retained session handoff rules; historical instructions to request future tests removed. |
| Complete clean-room Unity game rather than viewer/title/disconnected shells; legal original data/mod APIs | 1900–1904 | Retained mission. |
| Original engine oracle; no guesses/constants/hard-coded screenshot imitation; ask for missing original evidence | 1910–1914 | Retained native-fidelity and investigation contract. |
| Exhaustive opcode census/contracts/effects/implementation/tests/authentic call sites; unknown never no-op/irrelevant | 1912; 1960; 1985 | Retained native-fidelity and investigation protocol. |
| Correctness before optimization; native widths/order/RNG/input/audio/pixel/persistence; remaster opt-in | 1915; 2007–2009 | Retained native-fidelity, code/testing and compatibility boundaries. |
| Stable 60 FPS/16.67 ms active complete gameplay; setup costs scoped; originally instant changes published before next frame | 1908; 1916 | Retained performance and publication rules. |
| StepLimit is not authored boundary; no per-continuation clock aging | 1916; 2335; 2376–2378 | Retained fidelity contract; exact timer/movie manager findings moved to clock/runtime docs and archive. |
| All-original-file read-only research authority, no repeated per-file prompts; no unsafe original process/AppData mutation or unrelated inspection | 1896–1898 | Retained reference/file safety; quarantine unchanged. |
| Original installation/runtime copy/reference saves immutable; writable saves only workspace; no redistribution/proprietary shipping code | 1918–1937 | Retained explicit folder/boundary rules. Reference-fixture byte inspection stays permitted; installed/AppData access stays prohibited. |
| Preserve dirty tree; no reset/checkout/unrelated overwrite/destruction without permission | 2009 | Retained safety. |
| Explicit tested compatibility settings for deviations; pin tools/repos/licenses | 1927; 1935 | Retained safety/layout. |
| Unity owns runtime; pure services separate reader/model/presentation | 1941–1944; 2007 | Retained architecture. |
| Unified exact VFS precedence, logical IDs and patched resource ownership | 1942–1943 | Retained full priority order. |
| RNG traces and named before/after event hooks | 1945–1946 | Retained architecture. |
| Editable exported script schema/DSL/hooks; opaque bytecode is inadequate mod API | 1947 | Retained architecture. |
| Authentic UI skins with proven crops/scaling/alpha/states, no generic replacement | 1948 | Retained architecture. Exact resource ordinals/geometry moved to feature docs/archive. |
| Readable BIN mandatory research reference; indexes/manifest first; immutable/no converter/bulk protected exposure; effective SHA before offsets | 1952 | Retained investigation with [ReadableBinReference](ReadableBinReference.md). |
| OpenMaid semantics/revisions/names only hypotheses; old u004 labels not addresses | 1952; 1981 | Retained investigation. |
| Source/hash/offset/expected/actual/confidence/reproduction; assumptions/unknowns/two samples | 1954–1957 | Retained investigation. |
| Copies/in-memory parser/fuzzing; native needed-contract recovery; Ghidra first | 1955; 1958; 1999–2002 | Retained investigation. |
| Handler-family batching, honest startup stop, exhaustive ledger/audit provisional contracts, earliest-boundary comparison | 1959–1961 | Retained investigation. |
| Exact project Unity version; reproducible packages/commands; golden tests before parity; tests with mechanics | 2003; 2007–2011 | Retained code/testing. |
| Cheapest falsifying proof; headless logic mandatory, actual runtime mandatory for visual/input/audio, no headless rendered parity | 2013–2017 | Retained proof-selection rules. |
| Manual must for mismatch/subjective/physical boundary/major-system entry; optional only after automated visible/logic proofs | 2018–2021 | Retained proof-selection and handoff. |
| Reproduce same state/input with in-player frames/logs before mismatch handoff | 2031 | Retained testing. |
| No global focus/input/pointer/topmost/desktop screenshots/crops; legacy unsafe automation fail closed | 2037–2039; 2045–2046 | Retained explicit workstation prohibitions and examples. |
| Background/batchmode in-player injection; manual OS/window behavior | 2039 | Retained automation/testing. |
| Ready markers/timeouts/owned-process termination/exact successful build; at most twice unchanged failure | 2040–2041 | Retained automation/testing. |
| Frame hashes/once-per-milestone inspection; provenance/results/log/build/artifact lifecycle and scoped output | 2042–2044 | Retained automation. |
| Collection quarantine; opaque metadata only; pre-decode protected exclusion; memory-only shell; no text/audio or protected captures | 2050; 2142–2154 | Retained safety with [EushullyRoomCollection](EushullyRoomCollection.md). |
| Registered-scene filter default off; opaque registry rather than filename/content heuristic; black all CG/mute voice/IDs without script/state effects; preserve protected origins | 2144–2148 | Retained safety. Exact guard/call-chain/predicate/acknowledgment contracts remain in collection docs/archive. |
| Appendix background-only guard, protected layers/text/voice suppressed, missing provenance black | 2050; collection documents | Retained safety reference. Proven opaque entry/navigation does not authorize real-content exposure. |
| Initialization, authored identities, retained backbuffer, speaker/audio/resource ownership, save outcome before active replacement and no save-click leakage | 2054–2084; 2164–2168 | Merged into architecture/testing; detailed per-feature contracts moved intact to docs/archive. |
| Accepted controller behavior and reopen only on reproduced mismatch; unified input/native bindings | 2124–2128 | Retained scoped user verdict and [ConfigurationGamepadParity](ConfigurationGamepadParity.md). New canonical input still requires scoped proof. |
| Native window/menu lifecycle, unknown submenu/reveal thresholds need evidence; opt-in Debug/Port Options, authentic default startup | 2168 | Retained with [WindowMenuAndPortOptions](WindowMenuAndPortOptions.md). |
| PP0A/PP0B/PP1/PP2/PP3A/PP4/PP6/PP3B/PP5 order; gameplay before full native save work; source schemas before native import/write | 1963–1977; 2052 | Retained milestone policy. Old combat-frontier freeze is superseded by user direction. |
| Autonomous future C3 continuation, no optional confirmation pauses, mandatory comparison only on concrete verified corrected build | Repeated 83–1895; 2331; current policy 19 | Retained session rules. Explicit current documentation-task stop overrides continuation only for this task. |

## Removed from always-loaded prose, preserved as historical evidence

- Completed PoC/PP/C0/C1/C2 milestones and dated C3 low-level checkpoints; repeated test/assertion/pixel counts, timings, build hashes and hardware-specific profiles.
- Obsolete native startup/opcode frontiers, old “next actionable” steps and planned future user tests.
- Failed/rejected experiments, invalidated or narrower fixture claims and their precise corrections. These remain archived, not rewritten as successful results.
- Historical savev1–v5 descriptions, movie clock prototypes, old catalog/font roots and scope-specific shader/device/renderer findings. Their original hashes/offsets/evidence paths remain intact; current owner contracts require the corresponding authoritative document and artifact review.
- The completed workflow-improvement task's special stopping paragraph. Permanent Luna/reporting/matrix rules were retained, not removed.

## Explicit supersessions and unchanged decisions

1. **Performance:** original lines 1908–1916 explicitly say the 2026-10-04 **16.67 ms** active-gameplay target supersedes earlier strict16ms checkpoint wording. Current baseline lines 67–72 and Plan use 16.67 ms. Old Build46/other strict16ms results remain historical passes/failures with their original thresholds; refactoring does not re-evaluate or accept them.
2. **Original-file access:** authoritative 2026-10-03 grant (1896–1898) supersedes the older MVB010 restriction and pending candidate permission (2341/2352). It does not supersede immutable sources/saves, prohibited installed/AppData access, quarantine or non-mutating-process restrictions.
3. **Save timing:** current 2026-10-08 baseline (25–27) and [NativePresentationSaveMigration](NativePresentationSaveMigration.md) resolve the old pending migration preference. A separate fresh Unity native-timing checkpoint is required; protected format1 checkpoints never gain invented timestamps and cannot satisfy C3.
4. **Work order:** the 2026-09-30 direction (1963–1977/2052 and Plan) parks deep PP3B save work behind PP6 state owners and lifts the old combat freeze. PP3A bounded persistence remains required.
5. **Desktop automation:** workstation rules (2035–2046) supersede older foreground/physical-click/capture automation narratives. Those narratives are provenance only; physical behavior uses manual evidence or safe in-player injection.
6. **Collection:** 2026-09-29 confirmation (2052 and collection document) closes the earlier all-page safe-shell check. It does not remove protected-content guards; later proven guarded opaque navigation is distinct from shell-only tests and real-content viewing.
7. **Handoff:** current 2026-10-05 rule (1617–1619) and operational rules (2023–2033) require a currently runnable verified-build user test only. Older future-user-test paragraphs are not active instructions.
8. **Status/technical chronology:** C2 numeric completion, compact/animated route proofs, lower-level native reconstruction and later isolated passes never close C3. C3 stays open and C4 gated. Corrections such as 333 frontier, native130 meaning, font/rational oracle details and source-key interpretation stay attached to their historical evidence and authoritative subsystem docs; no new technical resolution is invented here.

## Progress generator independence

The unchanged generator was inspected and its actual evidence reads instrumented read-only. It uses explicit catalogs, metadata, plans and artifact references. It read **64 distinct evidence paths and zero workspace-instruction paths** at baseline. The guard rejects any attempted instruction read. Completion metrics were fingerprinted before replacement and compared afterward.

The active reporting policy now explicitly forbids instruction length, line count and journal contents as completion evidence. No generator, tests, report, reporting metadata or progress history was edited by this refactor. Trimming instructions cannot remove counted accomplishments; ongoing C3 evidence changes may independently make a report stale.

## Full original section classification

The following index covers every original Markdown heading and all original line ranges. “Archive” always means the exact payload remains accessible in the archive above. Requirements within historical sections were extracted into the permanent rules or moved with an explicit authoritative feature reference; history is not accepted current behavior.

| Original lines | Heading | Classification / disposition |
| --- | --- | --- |
| 1–4 | Permanent workflow policy — 2026-10-08 | Workflow policies retained; no journal loading |
| 5–10 | Conditional GPT-6 Luna delegation | Delegation retained |
| 11–16 | Deterministic progress and verification coverage | Reporting/matrix retained |
| 17–20 | Current workflow-improvement task stopping condition | Completed session-only stop retired; archive retained |
| 21–22 | Kamidori Alchemy Meister Port Workspace | Old title/layout replaced; archive retained |
| 23–82 | Current C3 fresh native-timing acceptance baseline — 2026-10-08 | Current gates/save decision retained; status/test statistics archived and delegated to report/metadata/plan |
| 83–93 | Historical C3 joined native record control331 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 94–104 | Historical C3 supplemental presentation inventory330 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 105–115 | Historical C3 joined native configured view329 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 116–126 | Historical C3 explicit native host-load source profile328 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 127–137 | Historical C3 joined native sprite digits327 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 138–148 | Historical C3 full cold raw producer join326 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 149–159 | Historical C3 joined explicit targets325 and startup audit324 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 160–170 | Historical C3 joined source/font/text replay323 — 2026-10-08 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 171–183 | Historical C3 fresh native allocation history322 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 184–194 | Historical C3 reached font replay and partial texture sampling320 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 195–205 | Historical C3 native startup numeric configuration318 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 206–216 | Historical C3 native fresh glyph destination317 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 217–227 | Historical C3 initial resource hint sensitivity316 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 228–240 | Historical C3 reached source writer history315 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 241–251 | Historical C3 native fresh partial destination copy314 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 252–262 | Historical C3 reached physical image cache313 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 263–273 | Historical C3 reached image recipes/division312 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 274–284 | Historical C3 cached ordinary read-only copy311 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 285–295 | Historical C3 shared native scratch/window bootstrap310 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 296–306 | Historical C3 native device parameters/full-size publication309 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 307–317 | Historical C3 direct native window publication308 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 318–330 | Historical C3 actual backbuffer/Present ownership307 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 331–343 | Historical C3 native scratch/window/device profile306 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 344–354 | Historical C3 canonical queue/full-frame ownership305 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 355–365 | Historical C3 actual selected-target VM/projection304 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 366–376 | Historical C3 canonical created-target source epochs303 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 377–387 | Historical C3 shared GPU target/source and D16 primitive302 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 388–400 | Historical C3 native atomic/target/present commands301 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 401–412 | Historical C3 reached source/font/target bootstrap inventory300 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 413–422 | Historical C3 witnessed native record-prefix inventory299 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 423–432 | Historical C3 native movie-bank presence298 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 433–442 | Historical C3 native created-source movie replacement297 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 443–454 | Historical C3 actual canonical movie VM ownership296 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 455–465 | Historical C3 real canonical movie runtime295 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 466–476 | Historical C3 canonical movie lifecycle/manager294 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 477–487 | Historical C3 movie renderer ready/interlock293 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 488–498 | Historical C3 real movie callbacks292 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 499–509 | Historical C3 canonical movie picture291 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 510–522 | Historical C3 physical native surface copy290 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 523–533 | Historical C3 canonical surface copy289 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 534–544 | Historical C3 font configuration/reset evidence288 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 545–556 | Historical C3 joined prepared font/text owner287 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 557–568 | Historical C3 concrete prepared font callbacks286 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 569–580 | Historical C3 shared prepared direct text284 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 581–594 | Historical C3 native decorated glyph cache283 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 595–608 | Historical C3 native direct glyph preparation282 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 609–620 | Historical C3 native direct text advance281 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 621–634 | Historical C3 exact native font-family history280 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 635–646 | Historical C3 complete bounded native font layout279 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 647–658 | Historical C3 native global font calibration278 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 659–670 | Historical C3 canonical font-family selection277 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 671–682 | Historical C3 native aspect font helpers276 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 683–694 | Historical C3 native raw font bootstrap275 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 695–706 | Historical C3 canonical native font catalog commands274 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 707–718 | Historical C3 native font-family catalog273 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 719–730 | Historical C3 native selected-font GDI ownership272 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 731–742 | Historical C3 native mode0 raw font layout271 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 743–754 | Historical C3 native font command sequencing270 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 755–766 | Historical C3 native angular glyph integration269 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 767–779 | Historical C3 native angular offset preparation268 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 780–792 | Historical C3 native repeated glyph effect267 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 793–805 | Historical C3 native effect-offset sequencing266 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 806–820 | Historical C3 native displaced text effect265 — 2026-10-07 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 821–833 | Historical C3 configured native blank extents264 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 834–846 | Historical C3 native GDI reference metrics/extents263 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 847–859 | Historical C3 prepared plain text/source producer262 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 860–872 | Historical C3 actual204/205 command sequencing261 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 873–885 | Historical C3 native205 numeric formatter260 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 886–898 | Historical C3 selected ANSI GDI preparation259 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 899–911 | Historical C3 nativeB610 texture/glyph ownership258 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 912–924 | Historical C3 native glyph byte kernel257 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 925–937 | Historical C3 native-created kind0 content ownership256 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 938–950 | Historical C3 private ordinary image ownership255 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 951–963 | Historical C3 canonical rectangle content producer254 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 964–976 | Historical C3 private mutable GPU transport253 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 977–989 | Historical C3 original logical image preparation252 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 990–1002 | Historical C3 prepared cached physical image loader251 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1003–1015 | Historical C3 fresh native source ownership250 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1016–1028 | Historical C3 native image loader producer249 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1029–1041 | Historical C3 native created-surface producer248 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1042–1054 | Historical C3 native surface release/resource identity247 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1055–1067 | Historical C3 captured native surface geometry246 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1068–1079 | Historical C3 native digit record producer245 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1080–1091 | Historical C3 native finite rotation244 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1092–1103 | Historical C3 raw integer pointers/prepared rotation243 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1104–1115 | Historical C3 raw getters/color/ambient/atlas242 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1116–1127 | Historical C3 actual VM canonical raw binding241 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1128–1140 | Historical C3 canonical raw manager/range240 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1141–1153 | Historical C3 copied record physical draw239 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1154–1166 | Historical C3 native sprite no-center position238 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1167–1179 | Historical C3 actual VM record lifecycle237 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1180–1192 | Historical C3 native raw record lifecycle236 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1193–1204 | Historical C3 native record initializer/copied registry235 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1205–1216 | Historical C3 connected prepared source/CPU/GPU234 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1217–1228 | Historical C3 full XYZ/UV physical sprite path233 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1229–1240 | Historical C3 native divided-source traversal232 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1241–1252 | Historical C3 native CPU sprite batch ownership231 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1253–1264 | Historical C3 native sprite quad/UV and projection230 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1265–1276 | Historical C3 native sprite coordinate array229 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1277–1288 | Historical C3 native sprite source clipping228 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1289–1300 | Historical C3 prepared GPU source lifetime227 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1301–1314 | Historical C3 copied ambient record outputs225-226 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1315–1327 | Historical C3 finite local color/atlas224 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1328–1342 | Historical C3 native generated rotation223 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1343–1357 | Historical C3 copied native record matrices222 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1358–1370 | Historical C3 live configured queue range221 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1371–1385 | Historical C3 native window precision / first view pass219-220 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1386–1400 | Historical C3 retained numeric window geometry218 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1401–1413 | Historical C3 static native view-prefix recovery217 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1414–1428 | Historical C3 prepared window/view ownership216 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1429–1445 | Historical C3 configured-view composition/routing212-215 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1446–1458 | Historical C3 force/view recovery208-211 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1459–1470 | Historical C3 native movie/frame ownership205-207 - 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1471–1483 | Historical C3 atomic policy/save203-204 - 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1484–1498 | Historical C3 VM/range/frame ownership198-202 - 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1499–1514 | Historical C3 prepared coordinator / Unity195–197 — 2026-10-06 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1515–1528 | Historical C3 prepared clock-derived Fade194 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1529–1540 | Historical C3 device-host verification193 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1541–1552 | Historical C3 prepared fallback192 / probe crash correction — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1553–1562 | Historical C3 explicit24 arithmetic service191 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1563–1572 | Historical C3 clock/progress/alpha arithmetic proof190 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1573–1582 | Historical C3 owned Fade/fallback physical proof189 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1583–1616 | Historical C3 direct target sampling recovery188 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1617–1621 | Current user-test handoff rule — user correction 2026-10-05 | Current-only handoff retained |
| 1622–1626 | User priority update — 2026-10-05 | Post-C3 user priorities retained |
| 1627–1636 | Historical C3 source/raster proof180 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1637–1646 | Historical C3 retained range recovery179 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1647–1660 | Historical C3 recovery178 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1661–1666 | Current graphics ownership/wait recovery164 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1667–1675 | C3 native presentation discrepancies — 2026-10-05 (current gates) | Active discrepancy/acceptance gates retained; old build facts archived |
| 1676–1688 | Runtime152 and native owner recovery154 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1689–1698 | Internal audio/input VM binding147 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1699–1712 | Current runtime143 and internal audio144 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1713–1726 | Internal physical input checkpoint142 — 2026-10-05 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1727–1736 | C3 callback banks and repeated frame budgets — Build141, 2026-10-04 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1737–1744 | C3 direct RGBA upload checkpoint — Build139, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1745–1754 | C3 performance regression and internal timing contracts — Build138, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1755–1762 | C3 recorded native timing contracts — Build133, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1763–1776 | C3 animated and compact performance checkpoint — Build125, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1777–1788 | C3 five-boundary performance checkpoint — Build116, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1789–1798 | C3 scoped presentation storage checkpoint — Builds111–115, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1799–1808 | C3 integer journal and FIELD bounds checkpoint — Builds108–110, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1809–1818 | C3 local integer execution checkpoint — Builds104–107, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1819–1828 | C3 owned integer executor checkpoint — Build102, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1829–1836 | C3 integer operand checkpoint — Builds97–98, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1837–1844 | C3 replay storage checkpoint — Build96, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1845–1852 | C3 entry/reward budget checkpoint — Build90, 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1853–1862 | C3 cold presentation and readiness checkpoint — 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1863–1872 | C3 five-stall continuation checkpoint — 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1873–1885 | C3 static FIELD cache checkpoint — 2026-10-04 (superseded) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1886–1895 | C3 representative gameplay checkpoint — 2026-10-04 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1896–1899 | Original-file permission — user update 2026-10-03 (authoritative) | All-original read-only grant retained; supersedes movie prompts |
| 1900–1905 | Mission | Mission retained |
| 1906–1917 | Perfect Parity doctrine | Native fidelity/performance/publication retained |
| 1918–1927 | Non-negotiable boundaries | Safety boundaries retained |
| 1928–1938 | Required layout | Layout merged with safety/architecture |
| 1939–1949 | Runtime architecture | Architecture retained |
| 1950–1962 | Investigation protocol | Investigation retained |
| 1963–1986 | Perfect Parity work order | Phase order retained; completed history archived |
| 1987–1996 | Current combat continuation — 2026-10-03 (supersedes next-step text above) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 1997–2004 | Tooling | Tooling/Unity requirements retained |
| 2005–2012 | Code and review rules | Code/review retained |
| 2013–2022 | Proof-selection protocol | Proof selection retained |
| 2023–2034 | Required user handoff | Current-only handoff retained |
| 2035–2047 | Workstation-safe automation | Workstation-safe automation retained |
| 2048–2189 | Current milestones | Quarantine/user verdicts and feature contracts retained via rules/docs; detailed chronology archived |
| 2190–2200 | C2g3 completed Run acknowledgment — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2201–2213 | C2h fresh movie query foundation — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2214–2226 | C2h2 duration writeback and clock ownership — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2227–2241 | C2h3 timed callback continuation — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2242–2253 | C2i prepared movie entry coordination — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2254–2267 | C2i2 readiness placement and reuse review — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2268–2279 | C2i3 isolated activation timing — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2280–2292 | C2 concluded; C3 ready — 2026-10-03 (latest, supersedes earlier next-step text) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2293–2307 | C3a sink/clock attribution; C3b numeric animation inventory — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2308–2328 | C3 compact battle execution and original reference — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2329–2345 | C3 absolute presentation clock and savev3 — 2026-10-03 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2346–2355 | C3 clock/atlas verified checkpoint — 2026-10-03 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2356–2363 | C3 actual animated route and savev4 continuation — 2026-10-03 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2364–2373 | C3 continuation and readable references — 2026-10-04 (latest) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2374–2381 | Native movie pass corrections — 2026-10-04 (supersedes earlier timing prototype) | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2382–2385 | C3 event transport and timing checkpoint — 2026-10-04 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |
| 2386–2394 | C3 compositor and PCM owner checkpoint — 2026-10-04 | Historical scoped technical/evidence/status narrative and superseded next steps archived; active obligations merged/referenced |

## Final verification

- Active instructions: **26,266 bytes; 156 lines** (from 518,440 bytes/2,394 lines).
- Reduction: **94.93% by bytes; 93.48% by lines**.
- Exact archived original payload and original SHA-256 verified. Every one of the 189 original section ranges is classified above.
- Before/after requirement audit and focused reviews completed; 46 policy/gate presence checks passed. No active C3/C4 gate, user decision or safety requirement was weakened.
- All **30 distinct active document references** exist; audit links checked separately. Historical embedded references are retained exactly, not rewritten as active requirements.
- Progress collector read zero workspace-instruction inputs before/after; completion metrics fingerprint is unchanged. Generator, existing reporting tests, report, metadata and history hashes are unchanged.
- No runtime code/tests/native behavior, C3 implementation or acceptance criteria changed. No native/.NET/Unity/player tests were run or acceptance claimed.
- Current refactor stops here; future C3 continuation remains subject to the permanent instructions and explicit user task scope.

