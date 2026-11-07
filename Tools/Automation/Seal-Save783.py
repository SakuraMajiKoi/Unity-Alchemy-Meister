"""Retain critical-path construction results without closing wider requirements."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save783'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
result=read(OUT/'HeadlessB/execution.json');assert result['status']=='PASS_CORE_JOIN_ONLY'
music=read(ROOT/'Tools/Artifacts/Save784/VerifiedA/music784/restore-music784.json')
assert music['after']['ByteOffset']==240 and music['after']['Opcode']==160
log=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T12-54-06-01a1825c-4187-7f50-bf82-9fb404fc1961.jsonl')
models=[];usage=[];meta=None
for number,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    r=json.loads(line);p=r.get('payload',{})
    if r['type']=='session_meta':meta=dict(line=number,id=p['id'],agent_path=p.get('agent_path'),source=p.get('source'))
    if r['type']=='turn_context':models.append(dict(line=number,model=p.get('model'),effort=p.get('effort')))
    if r['type']=='event_msg' and p.get('type')=='token_count':usage.append(dict(line=number,info=p.get('info')))
assert models and all(m['model']=='gpt-6-luna' and m['effort'] in ('low','medium') for m in models)
with (OUT/'delegation-review-A.json').open('x') as f:json.dump(dict(requestedModel='gpt-6-luna',requestedEffort='low',contextMode='none; focused read-only follow-up retains only child context',observed=models,session=meta,usage=usage,source=str(log),limitations='Runtime-recorded assignment only, no physical backend/cost claim. Primary rejected proposed caller-track comparison: saved track must override caller; will bind immutable admitted saved identity. Reviewer statement about during-execution caller rechecks exceeds implementation; only bind before/after currently.'),f,indent=2)
doc=ROOT/'Doc/CanonicalRestoreConstruction783.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Canonical restoration construction783 and callback music784

The [2026-10-28 directive](SaveLoadCriticalPathDirective20261028.md) changes priority to functional L1–L6 integration. All132 known checklist requirements and separate proof stages remain;40 scoped DONE,92 outstanding,15 blocked. Session starts92, discovers0, closes0. Eight selected-route P0 rows remain; this is a provisional route classification, not a universal graph claim. Full restoration dependency completeness is unknown.

783 joins each admitted genuine save to the existing canonical core using its actual VM, graphics manager and record registry. No SYSTEM4 restart or saved-bank reset occurs. Existing40FAA0 numeric evidence at410AA6/410AB7/410AC6 and graphics base4A884 establishes range+428/+42C and embedded record+430 restoration. The physical B5D0 matrix remains unknown until a real owner pass computes it; no startup identity is substituted. General execution and adoption remain blocked.

The empirical harness enumerates331 immutable slots, retains DAT/INI/source hashes, groups actual saved source/resource/bank requirements, automatically selects15 representatives, and lets protected refusals remain isolated.329 canonical-core joins pass;2 protected source admissions refuse. The lowest-complexity metadata representative is reference SAVE02: SYSTEM4→ALLMAP, zero saved resource reloads,24 records. Additional representatives include TOWN, STUDIO (Workshop Mode), FIELD and story-source states. Source identifiers are metadata, not dialogue exposure or gameplay coverage. Ranking is an explicit resource/frame/record/byte-size heuristic; it does not prove this is the cheapest complete execution path.

Fresh783B exact binary also passes affected configured-view and source-guard regressions.783A test range omitted its required raw-record-owner interface; aggregate corpus assertion failed, retained before corrected783B. Runtime source was unchanged between A/B. The corrected harness retains per-case diagnostics before aggregate assertions.

784 adds an explicit development restoration-only B7 capability against a witnessed private canonical audio graph. Default724 still refuses B7. The existing canonical music service completes the prior fade and force-restarts the saved track in loop mode; the opcode itself samples no clock. Effects faults are sticky, and normal StepFrame/session adoption remains blocked. An authentic metadata-ranked Map Mode save/private muted Sound and graphics test, with explicitly SYNTHETIC nondefault caller snapshot, advances from B7@228 to conditional branch A0@240. This is not actual Title caller/native preservation or L1/L2 evidence. The boundary can associate the capability with its actual observed caller, but that integration has not run yet.

784 sandbox device creation failed at stage3/HRESULT8876086A. One unchanged exact-binary retry outside the sandbox passed, with immutable source pins, owned hidden windows and isolated outputs. No original executable/API/content rendering was used. New requirements0; no whole requirement was closed by component passes. No active rendered frames were produced; no new performance acceptance.

L1 incomplete: full canonical device/resources/fonts/audio/clock/input service join remains. L2–L6 incomplete. Exact next execution boundary is A0@240; source-established callback control/voice/SE operations will be batched through existing canonical handlers before further native collection. Required later gates include independently verified outcome before adoption, actual resumed gameplay, Unity/user acceptance, complete readiness≤2s, complete frames<33ms, isolated process-restart save writing and whole-corpus/native fidelity. Error formatter/COM/scratch adjacency remains deferred P3 unless demonstrated relevant.

Agent test:783B genuine corpus/core/view/guard;784 unchanged physical retry scoped B7. User test optional: existing709C menus only; no new playable loader is offered. Next actionable step: batch callback control/owned audio initialization and join remaining canonical services, then actual saved-source initialization/ordinary interaction.
''')
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==97
for row in d['requirements']:
    if row['id'] in ('X06','X07','R02','L02','V06'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix())
        row['stages']['implementation']+=';783 same saved VM/registry/manager canonical core join and exact saved range/embedded view, unknown physical B5D0 retained;784 explicit scoped B7 private-owner continuation, no general execution/adoption grant'
        row['stages']['component']+=';783B corpus329joins/331slots/15metadata representatives, view/guard regressions;784 exact binary retry advances authentic callback B7@228 to A0@240 with SYNTHETIC caller snapshot/private physical Sound. Not L1/L2 or actual Title caller/native preservation'
cp=d['critical_path'];cp['selected_route']='Metadata-ranked reference SAVE02: SYSTEM4→ALLMAP (Map Mode), zero saved resource reloads,24records; other15group representatives retained'
cp['first_concrete_failure']='A0@240 after explicitly admitted B7 in isolated restoration test; actual caller/full canonical service join still incomplete'
cp['milestones']['L4']='331 corpus admission/core-construction cases,15representatives; bounded gameplay continuation not implemented'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [('guessed-audio-catalog-paths','Attempted nonexistent Sys4AudioState.NativeLoad750.cs and Sys4StartupOpcodeCatalog.cs. Actual audio code was already identified by rg as Sys4AudioState.cs; corrected reads use actual path. No routing/semantics inferred from absent files.'),('review-track-provenance','Luna proposed comparing candidate DesiredTrack with caller DesiredTrack and claimed during-execution caller checking. Native40FAA0 restores numbered saved40C;750 intentionally overrides caller track. Primary rejected comparison, plans immutable admitted saved identity check. Boundary checks caller before/after bind only; execution-scoped rechecks not yet implemented.')]:
    p=OUT/(name+'.json');p.write_text(json.dumps(dict(status='RETAINED_WORKFLOW_OR_REVIEW_FAILURE',raw=raw)))
    h['record_failure'](ROOT,dict(test='Save783 '+name,build='none',subsystem='native-save-load',classification='Evidence/review correction',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
manifest=OUT/'component-result-A.json'
with manifest.open('x') as f:json.dump(dict(status='PASS_CORE_JOIN_ONLY_AND_SCOPED_B7',scope=doc.relative_to(ROOT).as_posix(),metrics=dict(known=132,done=40,outstandingStart=92,outstandingEnd=92,new=0,closed=0,blocked=15,P0=8),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (doc,OUT/'HeadlessB/execution.json',ROOT/'Tools/Artifacts/Save784/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save784/VerifiedA/music784/restore-music784.json',OUT/'delegation-review-A.json')]),f,indent=2)
m=read(ROOT/'Doc/ProjectProgress.metadata.json');scope='783canonical core329/331genuine slots;15automaticmetadata representativegroups;784private callback B7@228→A0@240 with syntheticcaller.132known40scopedDONE92outstanding/0new/0closed/8routeP0;L1/L2incomplete.'
limits='No fullsession/actualTitlecaller/nativepreservation/adoption/resumedgameplay/Unity/persistence/2s/33msacceptance. Graphcompletenessunknown;allretainedrequirements/stagesremain. Guarded768A/user709Cunchanged.'
m['boundaries'].append(dict(id='Save783 canonical restore core and scoped784 music',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing40FAA0/graphics/musicproofreused;no newcollection',oracle='Saved raw coefficients/hash comparators and existingview regressions;syntheticcaller explicitly labeled',managed='Frozen783B core/view/guard and unchanged784A privatephysicalretry',unity='No new Unity build or frame',production='Guarded development factories only;default724/StepFrame/shippingwrites unchanged',acceptance=limits),blockers=limits))
m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save783 canonical restore integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n')
line='Codex783 (2026-10-28): '+scope+' '+limits+' See Doc/CanonicalRestoreConstruction783.md. Next:batch callback controls/owned audio through existing handlers;complete canonical session join before actual gameplay. Critical-path directive supersedes exhaustive adjacent-native-audit priority.'
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+line+'\n'+rest,encoding='utf-8')
print('SEALED783/784 scoped results;92outstanding/0new/0closed/8P0;L1/L2open.')
