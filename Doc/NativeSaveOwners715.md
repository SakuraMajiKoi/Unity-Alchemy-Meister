# Native save fresh string and pointer owners715

Codex,2026-10-25. Scope: blocked candidate value owners and ordinary same-frame pointer cases, not a working original-save loader. All Play launchers remain709C.

Native evidence: pinned age.exe through reviewed TrustedGhidra Save715A/B/C operations; no original execution or save writes. Constructor409850 stores capacity15 at+14, length0 at+10 and byte0 at+0. Only the logical empty string is admitted; other record bytes are not invented. Destructor409870 resets these fields after conditional heap release. Numeric exported C hashes are retained; decompiled text was discarded.

4261A0 ordinary address sources3/5/6/8/9/B/C/E select global/local integer/string cells or their stored pointers.416810 writes ordinary destination6/8/C/E;416900 adds integer4/string28 byte stride. Ordinary paths do not update pointer shadows. Dynamic8003/8005/8009/800B routes and mixed-kind raw reinterpretation remain outside this implementation. Native4198D0 tagC dereferences the raw pointer; null is not global cell0. Full cross-context local pointer identity remains unresolved.

Native0x63 handler427840 writes progress5 at427850 before resolving source and writing destination. Canonical ordinary same-kind string addresses now join the existing integer path. Copies preserve address identity: mutations and writes through the alias affect the target, rebinding replaces the old target, unrelated cells stay unchanged. Native unsupported/mixed cases are not silently accepted. Fresh local strings now occupy actual canonical local string dictionaries; integer/float/return/entry/value-slot budgets and incomplete-candidate refusal remain intact.

Evidence collection B initially omitted indirect switch bodies in no-analysis import and decoded table data as instructions. Its process PASS was never semantic acceptance. Corrected reviewed C seeds fixed tables426720x12,416A00x9,4168DCx9 and bounds each body before its table. Primary closure checks cover all30 table slots and direct in-helper branch targets. Tool confinement reviews do not establish complete native semantics. Three separate focused tooling suites each passed20 static/synthetic checks.

Exact fresh HeadlessB:78 pointer-family checks,11681 local-bank checks across331slots/664frames,4representative canonical value-alias frames,7329 load-sequence,2995 candidate,4701 integer and3511 combined-value checks; selected atomic/frame/input/manager/callback/source-guard regressions also pass. Build0errors/135warnings. All tests use the same frozen DLL; source/dependency pins unchanged. Full commands/logs/times and source snapshots are retained in HeadlessA/B. Independent owned fixture fails on714B string copy, passes on715A; the progress fixture fails on715A with0vs5 and passes on exact715B. No original authored source execution or active session replacement occurred.

Failures retained in WorkflowFailures:869c0c672fc8e73180913833(incomplete B discovery),fa16315345af613d42eecbdf(old string-copy refusal),6673dcb7923c6d9e15dc7627(progress marker),6b2c15c98f30d6200f090c84(guessed summary filename; execution.json discovered without rerunning). No unchanged failure repeated. No rendered frames, new slow-frame rows or2s readiness claim.

One read-only subagent used explicit gpt-6-luna/Medium with fresh context and related focused followups. All4 recorded turn assignments match; requested/observed/context/input/cache counters are separate in delegation-final.json. Managed review pins A; primary resolution documents B progress-marker change. Primary owns final semantic/integration acceptance.

Agent test: exact HeadlessB and independent ProgressAfter PASS within this scope. User test optional: existing Play Workshop Mode Development.cmd, System Save/Load pages and return to Workshop; slot operations remain disabled. No new manual mismatch is claimed fixed.

Next actionable step: bind canonical source/context/PC/callback restoration through authored initialization and numeric AE/return sequence while retaining incomplete-candidate refusal. Close pointer ownership and the remaining runtime owners before session replacement. Then verify guarded Unity rendered/controllable original-save load within2s; shipping save writes remain disabled.

Pinned evidence: [component-result-B](../Tools/Artifacts/Save715/component-result-B.json), [trusted operation](<Game Systems/ToolingIsolation/TrustedGhidra/Save715.md>), [previous local layout](NativeSaveLocals714.md).
