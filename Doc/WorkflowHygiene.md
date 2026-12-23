# Workflow hygiene

This toolkit replaces duplicate selection/evidence bookkeeping. It never runs tests, changes runtime behavior, promotes verification stages or closes C3. C3 remains open and C4 gated; all native/Unity/save/replay/performance/user requirements apply.

No generated handoff is required. After compaction or instructed continuation, reload workspace instructions and current progress/plan boundary. Retrieve evidence by the question and dependency, not by directory or journal length. Check measured allowance as the workspace policy section "Usage-aware development" describes; do not extrapolate a percentage from token counts.

## Conservative test selection

`python Tools/Automation/Workflow-Hygiene.py select --input <workspace-change.json>` prints selected checks, rationale, downstream scope and outstanding gates. It never invokes them.

Change input:

```json
{"changed_files":["Tools/Automation/Workflow-Hygiene.py"],"dependencies_known":true}
```

- **Tier 1:** reviewed isolated changed contract, owner/state/error/edge-case proof. Any applicable native oracle is still required.
- **Tier 2:** crossing or downstream ownership: focused checks plus integration checks on both sides. Evidence must identify affected owners, not merely list tests.
- **Tier 3:** uncertain/unmapped dependency, missing/changed review pins, shared owners, integration milestone, corrected build or final acceptance. These triggers select the tier but no longer start a run: since the user decision of 2026-12-23 a broad run needs the explicit permission of the user, normally for a release candidate (workspace policy, "Contract and verification rules"). Until then run short focused tests and report the rest as unchecked. The full *applicable* regression stays mandatory before final acceptance; review selected scripts/parameters and add missing actual-player/native/performance/user checks.

Optional escalation flags: `crosses_boundary`, `shared_owner_change`, `integration_milestone`, `corrected_build`, `final_acceptance`. Omitted dependency knowledge means uncertain. A session boundary alone does not force broad reruns.

[Metadata](WorkflowHygiene.metadata.json) initially maps reporting/hygiene tools only. Runtime/native dependencies are **unmapped**, so they conservatively select Tier 3. Do not invent a native graph to make runs cheaper. Add a small contract entry only after reviewing actual producers/consumers and exact source/test/toolchain/profile pins; the reviewed evidence must state upstream/downstream scope and checks. No automatic discovery or orchestration framework is introduced.

The listed broad .NET/Unity scripts are existing entry points, not a claim they cover every final gate. They need fresh artifact directories, owned-process/timeouts, the exact project editor and relevant oracle preparation. Consult their parameters and current milestone plan before execution. Native/GPU/state/RNG/save/replay, active 16.67 ms and mandatory manual comparisons cannot be waived by the advisor. Record source/build/profile, selected tier/reason and uncovered checks in the existing milestone evidence; reuse unchanged pinned dependencies only within their verified scope.

## Failure registry

`python Tools/Automation/Workflow-Hygiene.py import-failures` merges retained-failure references from existing progress manifests into [WorkflowFailures](WorkflowFailures.json). It hashes evidence, parses only small structured diagnostics and never summarizes historical logs. Repeated manifest references are not new reproductions. Reimporting identical evidence changes no registry bytes.

The primary key is test + build + subsystem + normalized signature. Unknown builds get occurrence-specific identity, never wildcard matching. Every occurrence preserves path/hash, raw signature, measurements, recorded build and supporting manifests. Candidate family keys may link symptoms across builds, but do not prove shared cause.

Classifications distinguish structured performance-budget observations from unclassified retained evidence. Missing/changed pins are visible limitations. Build/compiler/oracle error, deterministic regression or intermittent reproduction should be classified only from decisive evidence. A transient later pass neither makes the failure harmless nor proves intermittent cause.

Before reopening an investigation, inspect the matching test/build/signature and its original/reproduction evidence. Do not reread identical logs. Escalate new evidence, source/build changes, differing signatures or untested hypotheses. The maximum two unchanged failed runs remains; another run requires code/test change or decisive inspection.

For new occurrences use `record-failure --input <event.json>` with `test`, `build` (null if unknown), `subsystem`, `classification`, `normalized_signature`, `raw_signature` and pinned `evidence`; optional `measurements` and `manifests` retain context. Raw/normalized signatures must preserve contract/operand/workload distinctions; only incidental timing may be normalized for candidate grouping.

Cause/resolution starts unknown/unresolved. The importer never resolves entries. Record a proven cause/resolution only after primary review, with separate pinned causal evidence and scoped regression verification; retain all original occurrences. Review any family merge separately from resolution. The registry supplements the existing report's failure history, not a competing completion ledger.

## Subagent contract

Use the existing conditional Luna policy. A task package contains bounded question/completion criterion, relevant evidence identities, assumptions to challenge, read-only or explicitly delegated write scope, file ownership and forbidden actions. Avoid shared-owner edits and needless reviews.

Deliver one verified finding, falsified hypothesis or documented unknown, with evidence/counterexamples/conflicts, method and independence limits, unresolved behavior, actual changes and checks. Different-method validation is preferred where practical. Primary review targets risky native call order, signed/FPU arithmetic, lifetimes and owner boundaries; reject unsupported conclusions. Agreement and task completion are not independent native verification or integration.

## Low-overhead session measurements

`python Tools/Automation/Workflow-Hygiene.py metrics --input <session.json>` stores one immutable local record under `Tools/Artifacts/WorkflowHygiene/sessions/`. Record at a natural completed boundary, not every tool call/change. `Usage-Status.py --record` stores allowance measurements in the same store. It runs on request only; no background monitor or automatic handoff is added.

Fields: `session_id`, `usage_allowance_consumed`, `working_seconds`, `coordination_seconds` (null where unavailable), `provenance`, `verified_results`, `accepted_integrations`, `failure_ids`, `subagents`, and optional measured automation observations. Actual quota/token counters must come from the environment; wall time is not token consumption. Measurement window is distinct from full-session working time. No estimated savings or invented counters.

Each result has stable `id`, pinned passing structured `evidence`, category and scope. Workflow tests are workflow results, not newly verified native contracts. Duplicate result IDs reject. Integrations additionally need explicit reviewer, real production path and evidence recording `productionIntegrationVerified: true`; a PASS alone rejects. This records reviewed production integration, never user gameplay acceptance. Unknown/unavailable denominators remain unknown.

The CLI reports measured automation seconds. Review whether duplicate references/investigations and unnecessary tests were avoided versus actual automation/coordination overhead; remove or simplify mechanisms costing more than demonstrated benefit. Native work per allowance and long-term savings remain unmeasured until comparable sessions supply real evidence. Do not require ceremony to manufacture metrics.

## Validation and maintenance

Run `python Tools/Automation/Test-WorkflowHygiene.py` for isolated tooling contracts. Runtime/player suites are unnecessary for changes restricted to these docs/tools; final native gates remain unchanged. No test-selection command executes code. Registry/session updates use atomic replacement, preserve original evidence, and require a single writer. Existing progress reporting remains authoritative for changing status.
