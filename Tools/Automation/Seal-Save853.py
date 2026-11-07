"""Seal selected Map/Town integration, preserving all broader requirements and failures."""
from pathlib import Path
import hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save853'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')

proof=read(OUT/'selected-integration-A.json');assert proof['status']=='PASS_SELECTED_MAP_AND_TOWN_UNITY_INTEGRATION'
budget=read(OUT/'BudgetA/execution.json');assert budget['activeHardBudgetPassed']
assert read(OUT/'user-launcher-check-A.json')['status']=='PASS_BOTH_CHECK_ONLY_NO_PLAYER_LAUNCHED'
headless=read(OUT/'VerifiedA/execution.json');assert headless['status']=='PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS'
assert len(headless['stages'])==6 and all(s['exit']==0 for s in headless['stages'])
audio=read(OUT/'VerifiedA/map837/restore-map850-reads.json')
assert not audio['reads'] and audio['adoptedAfter']>audio['adoptedBefore'] and audio['rebuiltAfter']==audio['rebuiltBefore']
active=[x for x in budget['records'] if x['name'].endswith(' restoredUpdate')]
assert len(active)==2 and all(x['above33']==0 and x['partial']==0 for x in active)
adopt=read(OUT/'adopted-user-profiles-A.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in adopt['pins'])

# Retain the complete relevant failure inventory; these are occurrences, not a
# count of independent bugs or failed gameplay cases.
failures=[]
for ident,entry in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items():
    for occurrence in entry['occurrences'].values():
        e=occurrence['evidence'];path=e['path']
        matches=re.search(r'(?:Save|CodexLoad)(\d+)',path)
        if matches and 837<=int(matches[1])<=853:
            failures.append(dict(registryId=ident,classification=entry['classification'],signature=entry['normalized_signature'],evidence=e))
create('retained-failure-inventory-A.json',dict(scope='All registry occurrences whose evidence path names Save/CodexLoad837–853. Not independent root-cause counts;historical failures and incomplete timing exports remain retained.',occurrences=failures))

# Resolved model identity/usage for the verified fresh Luna review and focused
# follow-up. Do not infer physical backend, cost, savings or uncached tokens.
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/30/rollout-2026-10-30T13-51-26-01a18cdd-75e5-7902-9a2e-b00b6e91308e.jsonl')
rows=[(i,json.loads(l)) for i,l in enumerate(rollout.open(encoding='utf-8'),1)]
meta=next(x['payload'] for _,x in rows if x['type']=='session_meta');assert meta['agent_path']=='/root/luna850_transition_cost'
contexts=[(i,x['payload']) for i,x in rows if x['type']=='turn_context'];assert contexts and all(x['model']=='gpt-6-luna' and x['effort']=='low' for _,x in contexts)
usage=[(i,x['payload']['info']) for i,x in rows if x['type']=='event_msg' and x['payload'].get('type')=='token_count' and x['payload'].get('info')];last=usage[-1] if usage else None
create('delegation-review-A.json',dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none',followup='same verified child;focused audio-service review only'),
    observed=dict(session=meta['id'],agent=meta['agent_path'],contexts=[dict(line=i,model=x['model'],effort=x['effort']) for i,x in contexts],usageLine=last[0] if last else None,totalTokenUsage=last[1].get('total_token_usage') if last else None,lastTokenUsage=last[1].get('last_token_usage') if last else None,source=str(rollout),sha256=sha(rollout)),
    primaryReview='Accepted same Sound/Streams/candidate/task retirement review. Rejected initial cold-closure attribution without an active-frame call path. Follow-up source-only review missed the ALF_ORIGINAL versus effective TOWN offset;851guard/test exposed it and852hash-verified correction is authoritative. Child agreement did not waive any test or native gate. No child edits/processes/tests/nativecollection.',
    limits='Recorded assignment only;reported cumulative/last-turn counters,not physical backend/cost/savings. Initial source/action Luna review is separately retained in Save837/delegation-review-A.json.'))

before=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad836A/intent.json')['sources']
after=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad853A/intent.json')['sources']
old={x['path']:x['sha256'] for x in before if x['path'].endswith('.cs')}
changed=[x for x in after if x['path'].endswith('.cs') and old.get(x['path'])!=x['sha256']]
create('changed-runtime-sources-A.json',dict(baseline='CodexLoad836A',current='CodexLoad853A',changed=changed,
    probe='Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs',
    documentation=['Doc/SaveLoadChecklist.json','Doc/SaveLoadChecklist.md','Doc/SaveLoadChecklist.history.jsonl','Doc/Plan.md','Doc/Game Systems/ResearchIndex.md','Doc/ProjectProgress.metadata.json','Doc/ProjectProgress.md','Doc/ProjectProgress.history.jsonl','Doc/FrameBudgetLedger.json','Doc/FrameBudgetLedger.md','Doc/WorkflowFailures.json'],
    tooling='Fresh exclusively named Save837–853 automation/build/test/verification/adoption/publication tools and isolated retained artifacts. Original/reference/save inputs and other agents records are unchanged. No return/handoff note: no new availability event.'))

doc=ROOT/'Doc/CanonicalRestoreMap853.md';assert not doc.exists()
map_active=next(x for x in active if 'MapPlayer' in x['name']);town_active=next(x for x in active if 'TownPlayer' in x['name'])
ledgers=', '.join(x['ledger'] for x in budget['records'])
timings=proof['timings']
doc.write_text(f'''# Original Map Mode save reconstruction 837–853

The selected original SAVE02 now restores Map Mode, accepts ordinary region/selector input, enters Town and presents its settled day0 frame through the same canonical GameSession and normal Unity Update. The independently parsed raw mode/day and first complete Map frame are verified before replacing Title. Changed-candidate and duplicate activation refusal, old-owner retirement, real owned-window/device binding and new graph/Sound/Timing retirement pass. The original SAVE05 Town regression still advances day0 to day1 on that exact binary. This is selected development integration, with mandatory physical Map entry confirmation still pending.

The batch started on2026-10-29 and completed on2026-10-30. [Selection](../Tools/Artifacts/Save837/selection-A.json) authenticates SAVE02 by actual SYSTEM4→ALLMAP source/state/resource metadata: zero saved resource reloads, two source frames and24records. The original DAT hash is e2b3e9074cf0b984938e5470cb0a1d3965248de524ebfb763dc5ddc68f4b7edb. The first-page slot number identifies this pinned fixture; it is not a corpus-coverage claim. The native corpus still contains42zero-resource FIELD cases and2STUDIO cases to investigate as subsequent representatives. No Field Mode or full Workshop Mode restoration is claimed by the Town shell.

## Changes and causal evidence

- Restored readiness, raw outcome validation and slot-specific production input/caller guards support the authenticated Map02 or existing Town05 profile. Other slots, public incomplete-candidate execution and shipping writers remain refused. The first Map framebuffer is captured before replacement.
- The font selection/transition owner now shares the restored Font/Direct/ADV graph. Its reached font region prepares before input without selecting a new logical font. The ordinary action needs no late extension.
- The restored fresh kind0 allocator uses the existing canonical key policy. Authenticated selector preview images and literal transition targets reuse the normal source-derived planners, shader queue and sprite destinations. The actual action consumes three fresh occurrences, with unsupported target shapes still refused.
- The saved parent return previously reused the saved in-flight call site7016 and re-entered ALLMAP after SELSTAGE had already set Town mode. The correction validates the exact literal child call, reached native operand progress and decoded next instruction7028. Raw saved redirect metadata, locals, permissions and input owners remain unchanged. [Pinned evidence](../Tools/Artifacts/Save848/saved-call-return-proof-A.json) reuses the native003/418360 subset and ordinary canonical call contract; full V08/native/all-profile acceptance remains open.
- The functional849player exposed an active124.014ms Map-to-Town frame. The focused850metadata probe located an in-action1256230-byte music read, matching the1226KB Unity journal delta, and a missing prepared stream. Restoration now joins the same Sound/catalog/Streams loop preparation used by the canonical route and retains the public Map/Town roots' literal menu SE bytes. TOWN BF@71C reads the authored music scalar; SIINIT's literal alternatives and ALLMAP's literal request supply candidates. No live channel is started by preparation; saved music identity and PCM mode remain unchanged.853records zero action VFS reads, one adopted prepared stream and no rebuilt stream. Native old-channel destruction remains synchronous and unchanged.

The conditional development19Eautomatic-save refusal is bound before any possible I/O. The corrected selected navigation does not invoke19E; its observed refusal count is0. W11 remains unfinished/P2. A bound policy is not an executed automatic-save test or a native writer.

## Verification and limits

The frozen853headless binary passed six affected stages:28Map checks, owned Town continuation/retirement,179caller guards,37boundary checks, the existing normal-host chain and protected-source guard. Fresh Unity6000.5.8f1 build CodexLoad853A passed before either guarded hidden player ran. Both exact-binary player runs passed actual Title/manual-startup branch→production Load→verified replacement→ordinary action→settled Town→retirement. Agents used only in-player snapshots and game-owned frames, with the protected-content guard retained. No global input, focus change, desktop capture, original process, protected scene/CG/voice inspection or original/save write occurred.

The first Map raw hash095645b175f11b02fc327e99868285b0c4e0d037ba8010e5ad14dc10bd8d0025 and settled day0 Town hash531eda7d589705a78ceb73688ea4b731723fd54c3375bf3b5324dcacd9f78492 match the safe849frames inspected once after hashing. Their observations are reused without reopening pixels. The Town05 day1 hash also matches the earlier observed frame. Hash identity and coherent images are scoped composition evidence, not independent native pixel/layout/timing parity.

The final Map run measured {map_active['count']}complete active Update rows, {map_active['slow']}above16.67ms, none at or above33ms, maximum{map_active['maximumMs']}ms. Town measured {town_active['count']}rows, {town_active['slow']}above16.67ms, none at or above33ms, maximum{town_active['maximumMs']}ms. Every retained complete slow sample from850–853and both final players is ledgered in {ledgers}; earlier837–849samples remain in FB132–152. Failed838Map first/action samples were lost before export and remain explicitly unknown. Headless/private preparation and old Title construction/loading samples above33ms remain retained and unaccepted; this selected live-frame pass does not close broad performance/C3.

Loading remains far above the user's2-second requirement. Map Title readiness is at journal{timings['map']['titleReadyJournalMs']:.3f}ms and its largest old Title construction frame is{timings['map']['maximumOldTitleFrameMs']:.3f}ms. Town values are{timings['town']['titleReadyJournalMs']:.3f}ms and{timings['town']['maximumOldTitleFrameMs']:.3f}ms. These journal/setup measurements are not exact process-launch-to-controllable-readiness or native timing acceptance. Ordinary Map-to-Town action time is{proof['outcomes']['map']['milliseconds']}ms; Town day advance is{proof['outcomes']['town']['milliseconds']}ms. Loading optimization remains required before background agent playtesting.

## Retained failures and incomplete dependencies

The immutable [failure inventory](../Tools/Artifacts/Save853/retained-failure-inventory-A.json) retains all matching registry occurrences. Success does not erase the failed font, fresh surface, preview image, target, automatic-save, bounded-poll/clock-journal or saved-call-return stages. The840preview assertion incorrectly demanded a future SIINIT write already be present. The842planner extraction/patch/compiler failures were corrected without overwriting the failed evidence.848incorrectly required an autosave refusal on a route that no longer calls it.849functional success failed the active frame budget.851refused an ALF_ORIGINAL TOWN offset;852uses the hash-matched translated BF@71C.852then exposed an incorrect zero-global-codec-exchanges assertion: the global counter also includes native old-channel cleanup.853checks actual adoption/no rebuild while preserving that cleanup and the33ms gate. Tooling path/output/registry-identity failures remain recorded separately. No unchanged failing route ran more than twice.

The full restoration dependency graph is still not audited. Native graph22is retained unchanged; no new native collection/catalog promotion occurred. Wider caller/fade/input/config preservation, resources and knownness, font/graphics producers, voices/notification state, ownership/failure paths, all other original saves, repeated native Load UI, process-restart persistence and writers remain independent open requirements. Two restored states do not establish L3completion; L4bounded corpus continuation, L5and L6remain unfinished. Shipping save/load stays disabled.

The complete [versioned save/load checklist](SaveLoadChecklist.md) retains all143known rows, eleven system groups plus completeness-unknown dependencies and separate implementation/component/integration/gameplay stages. Six new selected integration contracts close: X12,X13,X14,X15,V13,A23. W11stays unfinished. Session20261029-837starts89outstanding, discovers7and closes6, ending90outstanding:53scoped DONE,14blocked and5selected-route P0. Earlier requirements are not removed, merged or promoted by these passes. Full native/gameplay acceptance remains distinct from these integration closures.

## Current user entry and next action

The original launcher now uses the verified853Town profile. `Play Original Saves Map Mode Development.cmd` uses the verified853Map profile. Both persistent commands passed check-only; agents never launched their user-only players or inspected quarantined user output. They have no diagnostic driver or timed shutdown; the user owns physical input and lifetime. The prior836wrapper is retained in this milestone.

Agent test: frozen853headless batch and both exact guarded Unity players passed; all complete slow frames retained. Current User test **must**: open Play Original Saves Map Mode Development.cmd, wait for Title, choose Load Data and first-page SAVE02(third row), then enter Town from Map Mode. The day should stay0and Town music/controls should work. Startup and load still each take tens of seconds; this tests restored entry/physical input, not the2-second target. Close the window when finished. Next actionable step: after that entry confirmation, integrate a metadata-selected zero-resource original Field Mode save and verify one ordinary action before broadening admission further.
''',encoding='utf-8')

d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==124 and d['session']=='20261029-837';d['document_version']=125
descriptions={
 'X12':'Same restored Font/Direct/ADV selection owner;reached font region prepared before input with logical node/knownness unchanged;no late extension in actual Map navigation.',
 'X13':'Existing canonical fresh kind0/key allocator bound to restored creator;actual selector/action consumes three fresh occurrences on the same owner;unsupported kinds still refused.',
 'X14':'Authenticated SELSTAGE preview scalar dataflow and all authored literal variants prepare through ordinary VFS/image services before the selected action;no future SIINIT state seeding.',
 'X15':'Normal canonical literal-creation planner reused without semantic change;restored render-target/queue/sprite recipes and fresh occurrence ownership serve the actual transition.',
 'V13':'Exact saved literal parent call/child/progress/decoded-next validation replaces the erroneous call-site resume in the return frame;raw metadata/locals/permissions/input owners preserved.',
 'A23':'Same owned Sound/catalog/Streams prepares authenticated Map/Town loop alternatives and menu SE before input;native old-channel destruction and start/fade/loop order preserved.'}
for row in d['requirements']:
    ident=row['id']
    if ident in descriptions:
        assert row['state']=='unfinished' and row['target_level']=='integration'
        row['state']='done';row['completed_session']=d['session'];row['evidence'] += [doc.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save853/selected-integration-A.json','Tools/Artifacts/Save853/VerifiedA/execution.json']
        row['stages']=dict(implementation=descriptions[ident],
            component='DONE within selected profile: frozen853headless Map28checks/ordinary action/raw receipt/state guard/Town/179caller/37boundary/normalHost/sourceguard regression. Audio action has zeroVFSreads/adopted0→1/rebuilt0→0;no native whole-contract claim.',
            integration='DONE at selected exact853A guarded integration scope: raw firstMap receipt before replacement,production input,changedcandidate/duplicate guards,realownedwindowbind,ordinary Map→Town/day0unchanged/settledframe/allhost retirement. Town0→1regression passed;all active complete rows below33ms and slow rows ledgered.',
            gameplay='Guarded actual resumed navigation verified. Mandatory physical/persistent Map entry remains;native/corpus/otherprofiles/fullfont-resource-audio ownership/persistence/writing/2s/C3 acceptance is not closed by this scoped integration row.')
    elif ident=='W11':
        row['evidence'].append(doc.relative_to(ROOT).as_posix());row['stages']['integration']+=';853actualMap→Town binds the policy and reports0refusals;correct route doesnotcall19E. Conditional policy execution/native saving remains unverified and this row stays unfinished/P2.'
    elif ident in ('E01','L03','L05','I02','V08','X04','X06','A07','A11'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix());row['stages']['integration']+=';853selected originalMap02/ordinaryTownentry and Town05day0→1 verified on same canonical GameSession/Unitybinary;physicalMap entry/native/allprofiles/persistence/writing/broader requirement scope remains unfinished.'
    if ident in ('E02','E03','E05'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix());row['stages']['integration']+=f';853selected live Map{map_active["maximumMs"]}ms/Town{town_active["maximumMs"]}ms maxima,0>=33;allcomplete slow samples retained.849active124ms failure retained;loading/private/headless costs and838lost samples remain unaccepted/unknown. No whole-game/2s/native/C3 closure.'
        if ident=='E03':
            row['selected_route_priority']='P1';row['priority_scope']='853corrected selected Map/Town active workload passes hard33ms with complete coverage. Broader native/otherprofiles/gameplay performance remains unfinished acceptance;prior concrete849failure/phase retained,not silently closed.'
assert len(d['requirements'])==143 and sum(r['state']=='done' for r in d['requirements'])==53
p0=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements']);assert p0==5
d['critical_path']['outstanding_p0']=p0
d['critical_path']['milestones']['L1']='Verified selected Town05 and Map02 canonical construction/firstframe/one owned GameSession with Sound/Timing/retirement. Other profiles/native knownness remain open.'
d['critical_path']['milestones']['L2']='Verified actual guarded Title/production originalLoad/independent pre-replacement receipt/adoption/normalUnity ordinary action:Town05day0→1,Map02→Town/day0unchanged. Town836physicalentry confirmed;new Map physicalentry stillmandatory.'
d['critical_path']['milestones']['L3']='Partial:selected original Town shell and Map Mode actual continuations verified. Field Mode/Workshop Mode STUDIO/story and other representative states not yet integrated;not L3completion.'
d['critical_path']['first_concrete_failure']='None on selected853guarded Map02/Town05continuations and active33msworkloads. Mandatory physical Map entry pending;original corpus/Field/Workshop/story,retainednative P0,writing and tens-of-seconds loading remain unsupported/unaccepted.'
d['session_status']='USER_ENTRY_GATE853:originalMap02→Town/dayunchanged and Town05day0→1 actualUnitypass;selectedactive33msgatepasses,allcomplete slow rows ledgered.143known53scopedDONE90outstanding14blocked/5P0;89start+7new-6closed=90. PhysicalMapentry MUST;wholegraph/native/corpus/persistence/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')

paths=[doc,OUT/'selected-integration-A.json',OUT/'user-launcher-check-A.json',OUT/'adopted-user-profiles-A.json',OUT/'frame-observation-A.json',OUT/'BudgetA/execution.json',OUT/'VerifiedA/execution.json',OUT/'retained-failure-inventory-A.json',OUT/'changed-runtime-sources-A.json',OUT/'delegation-review-A.json',ROOT/'Tools/Artifacts/Save852/effective-source-correction-A.json',OUT/'codec-oracle-correction-A.json']
paths += [ROOT/path/'execution.json' for path,_ in proof['runs']]
create('component-result-A.json',dict(status='PASS_SELECTED_ORIGINAL_MAP_AND_TOWN_INTEGRATION',
    metrics=dict(known=143,scopedDone=53,outstandingStart=89,outstandingEnd=90,new=7,closed=6,blocked=14,P0=5),
    activeBudgets=active,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],
    limits='New restoredMap physicalentry mandatory;whole dependencygraph completeness unestablished. Native/corpus/Field/STUDIO/story/repeatedLoad/persistence/writers/2s/C3 remain open. W11conditional policy bound not exercised.838lost samples remain unknown.'))
manifest=OUT/'component-result-A.json'
scope='853: authenticated original Map02 restores through verified candidate replacement and normal Unity input into settled Town with day0 unchanged; Town05 day0→1 regression passes on the same binary. Six selected integration requirements closed; 143 known,53 scoped DONE,90 outstanding,14 blocked,5 P0; batch7 new/6 closed.'
limits='Mandatory physical Map entry pending. Full restoration graph/native/corpus/persistence/writers/repeated UI/2s/C3 remain open; current startup/loading takes tens of seconds. Final selected active Map/Town rows all below33ms; every retained slow complete sample ledgered;838missing samples remain unknown.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save853 original Map Mode continuation',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,
    stages=dict(native='Existing003/418360/font/target/audio contracts reused within pins;no newcollection/fullnativepromotion.',oracle='Independent raw savedmode/day/call boundary;safe849frame observations reused by exact853hashes;negative transaction guards.',managed='Frozen853six-stage affected chain;Map28checks/noactionIO/preparedstreamadoption/norebuild;Town/caller/boundary/normalHost/guard.',unity='Exact853A guarded manual-startup/Title/originalMap02→Town and Town05day0→1/replacement/windowbind/retirement.',production='Persistent development Map/Town commands pin verified853binary and proofs;both check-only;shippingwriters/other-slot admission remain refused.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save853 original Map Mode integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n')
    p.write_text(first+'\n\nCodex853 (2026-10-30): '+scope+' '+limits+' See Doc/CanonicalRestoreMap853.md. Current User test MUST: Play Original Saves Map Mode Development.cmd → Title → Load Data → first-page SAVE02(third row) → enter Town; day stays0. Next: after entry confirmation, metadata-selected zero-resource original Field Mode save and ordinary action.\n'+rest,encoding='utf-8')
print('SEALED853:143known53scopedDONE90outstanding14blocked5P0;session7new6closed. MandatoryphysicalMapentry;native/corpus/writing/2s/graph/C3open.')
