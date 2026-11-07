"""Finalize scoped notes and retained frame-failure references before publication."""
from pathlib import Path
import json
r=Path.cwd()
p=r/'Doc/VisualNovelMode680.md'
s=p.read_text(encoding='utf-8').replace('positive heights, glyph vector/cursor unchanged.','positive heights, glyph counts/cursor unchanged.')
p.write_text(s,encoding='utf-8')
p=r/'Doc/FrameBudgetLedger.json';d=json.loads(p.read_text(encoding='utf-8'))
e=next(x for x in d['entries'] if x['id']=='FB-046')
for fid in ['053580d085d880876de4e6fe','e02fda6f058b906030e9610f','90edc9cf7f9872863b8d1f4a','60b723c5076b754606a14fdb','f748e93bc504b245758cb8f9','b2907e8b79791fefe0f95804','af3b68218e6bb5d62c4956da']:
 if fid not in e['failureIds']:e['failureIds'].append(fid)
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
changes=json.loads((r/'Tools/Artifacts/MapMode681/runtime-changes-vs679L.json').read_text(encoding='utf-8'))
note='''# Codex return addendum: modes680–681, 2026-10-22

Continued Claude's authorized implementation handoff in place. Preserved all existing dirty work and every Claude record. Current gates/status belong to Plan and ProjectProgress; detailed proof and current mandatory user tests are in VisualNovelMode680.md and MapMode681.md. This supplements the already-pinned codex-return-20261022.md; that record is unchanged.

## Changes

Backlog original-message restoration uses canonical native20A/450480 retained-glyph draw owners. Map Mode adds opt-in authored TITLE Full Map→DEBUGAM startup, source-derived ALLMAP cold preparation, isolated exact-site native-save failure and input-only entry/Town-return drivers. No parallel gameplay state, native save writer or installed-save access. Shipping saves remain disabled. Runtime file inventory (before/after hashes relative to679L): Tools/Artifacts/MapMode681/runtime-changes-vs679L.json.

'''
note+='\n'.join('- '+x['path'] for x in changes)+'\n'
note+='''
Supporting changes: Tools/Probes/CombatBoundaryProbe/{Program.cs,Map680Audit.cs}; Tools/Automation/{Finalize-CodexVisualNovel680.py,Ledger-CodexVisualNovel680.py,Test-CodexMap681.py,Ledger-CodexMap681.py,Finalize-CodexMap681.py,Launch-CodexMap681.py,Finish-CodexModes680681.py,Publish-CodexModes680681.py,Document-CodexModes680681.py}; both Workshop Python launchers adopted immutable680B pins; new Play Map Mode Development.cmd. Documentation: VisualNovelMode680.md, MapMode681.md, Game Systems/ResearchIndex.md, Plan.md, frame ledger, WorkflowFailures.json, progress metadata/generated report/history and this note. All evidence and coordination publications are new Codex-owned artifacts.

## Verified

Exact680B build, full control/Backlog tour PASS169.418s:40 original message records restored; independent initial Workshop recipe106266 fields PASS100.488s before local input. Both Workshop launcher admission checks PASS. No dialogue pixels/text/voices inspected.

Exact681E build PASS33.147s; direct Full Map entry/local-input handoff PASS53.189s and separate authored Town-region→SELSTAGE Town row→Town return PASS62.917s on that same binary. Adoption and launcher admission PASS. SourceJ six failure-branch checks PASS; SourceK numeric selector proof PASS. Owned processes retired, changedPins empty. Only safe Map/Town overview screenshots inspected under hash-once policy. Source and evidence identity remain scoped; no native/performance/C3 promotion.

Three read-only fresh/minimal Luna/Medium investigations used explicit selection and observed turn_context verification. Requested/observed/context and reported cumulative input/cache counters: Tools/Artifacts/{VisualNovel680,MapMode681}/context-usage.json. Primary rejected unsupported overlap/World-gate claims and independently recovered20A, the event1490 guard, DEBUGAM and save refusal. No forbidden fallback/full-history inheritance.

## Failures retained

Backlog user report ec4621fca8523fdd05b9fba6, reproduction1c8c28549c6ac2dc0128bc79. Map profile/World/19E/selector attempts:1de4407e99be5b7e47abdf68,7dba1ef3717d6cd629a81343,cb22eb8253412eb70024a929,bf2bd11b533b402f1b0f905c,7842b0abbbc1e9d4ccf7ff4b. Workflow/probe failures:78d8688318b72fb8e9d62ed4,2a33eee2ca017e68c38a0638,37d5abff33ce00c9559044e8,deb86b8b365cc338be96b169. All timing observations and failure IDs are retained in FB-045/046 and per-run slow-frame artifacts, including final entry b2907e8b79791fefe0f95804/return af3b68218e6bb5d62c4956da. No unchanged failed gameplay action repeated more than twice.

## Remaining

User test **must**:680B Workshop follow-up Backlog close restores original message;681E Map Mode local entry/selection/Town return. Ordinary Town World1490 story gate remains intact. Map zoom/pan/destinations, sprite offsets, Workshop furniture/mutation and arbitrary progress states, full voice/ruby/history profiles, native saves, performance/native/C3 remain open. C-020/C-021 updates remain partial; unresolved native C-001…C-019 questions are not falsely closed.

Next actionable step: after physical Map Mode entry confirmation, verify zoom/pan and one authored destination transition.
'''
p=r/'Doc/AgentCoordination/codex-modes680681-20261022.md'
with p.open('x',encoding='utf-8') as f:f.write(note)
print('Finalized notes and FB-046 references; existing published return note untouched')
