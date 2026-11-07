"""Retain the newly exposed clock/driver gate and known component progress."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save896'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==154 and len(d['requirements'])==170
rows={r['id']:r for r in d['requirements']}
assert read(ROOT/'Tools/Artifacts/Save892/VerifiedA/execution.json')['status']=='PASS_GUARDED_STORY_FRAME_AND_SHARED_REGRESSIONS'
assert read(ROOT/'Tools/Artifacts/Save895/VerifiedA/execution.json')['status']=='PASS_PRIVATE_GUARDED_STORY_ACTION'
rows['X42']['stages']['implementation']='892separate pinned private storyguard;ordinary unregistered source admission/opaque literal preparation/header-only black images/voice suppression/child guard retention and black frame witness before readback. No public adoption.'
rows['X42']['stages']['component']='892first canonicalPresent reaches SC1150native6E@84808 with45opaque imageheaders/oneopaque textread;6guard/firstframe checks. Full14-stage shared regressions pass.895one native dialogue completion0to1 reaches source-validatedBUNKI C8@CC8/freshblackwitness;no originalpixels/voice output.'
rows['X42']['stages']['integration']='ActualTitle896firstframe/ordinaryclick/compositeframeowner retirement pending;not a pass.'
rows['X42']['evidence']+=['Tools/Artifacts/Save892/VerifiedA/execution.json','Tools/Artifacts/Save895/VerifiedA/execution.json']
rows['X31']['stages']['component']+=';892privateguarded firstframe/895one dialogue acknowledgement reaches authoredchoicewait. Synthetic caller/private graph only;actualTitle continuation/GameSession/adoption pending.'
rows['X31']['evidence']+=['Tools/Artifacts/Save892/VerifiedA/execution.json','Tools/Artifacts/Save895/VerifiedA/execution.json']
d['requirements'].append(dict(id='X43',group='load execution',state='unfinished',target_level='integration',
    requirement='Bound restored-continuation driver polling/recording use while preserving native async waits,clock observations,input order and immediate instruction-budget completion. Verify one native dialogue acknowledgement and authored next input wait through actualTitle/private runtime without exhausting or widening the clock journal bound;retain failed traces and distinguish driver cadence from native pacing/performance.',
    stages=dict(implementation='895paced complete/blocked diagnostic polls;pure instructionbudget continuations immediate;native4millionobservation bound unchanged.896shared capability-gated runtime helper/actualTitle hook underverification.',component='8931,978,623polls in2063.88ms hit the existing bound after one successful acknowledgement.895corrected source-validated choice outcome passes69polls/one native completion/nextBUNKIwait. This is not normalUnity/native timing acceptance.',integration='ActualTitle896sharedhelper/guardedfirstframe/action/allownerretirement pending.',gameplay='OrdinarynormalUnityUpdate/repeatedload/playtester/native/user acceptance pending.'),
    evidence=['Tools/Artifacts/Save893/VerifiedA/failure.json','Tools/Artifacts/Save893/VerifiedA/storyAction/story893-costs.json','Tools/Artifacts/Save894/test-intent-A.json','Tools/Artifacts/Save895/VerifiedA/execution.json'],introduced_session=d['session'],revealed_by=['X31','X42','R15','U04'],blocking_dependencies=[],selected_route_priority='P1',priority_scope='Actual893bounded-continuation recording failure exposes a test/runtime integration acceptance dependency;not evidence of a native successful-path state-layout blocker or authorization to widen the recording bound.'))
d['document_version']+=1
d['session_status']='ACTIVE896:171known73scopedDONE98outstanding14blocked/11P0;session90start+14new-6closed=98.892guardedprivate firstframe/14-stage regression and895one native dialogue→choice acknowledgement pass. ActualTitle896continuation pending;no normalUnityUpdate/adoption. Fullgraph/native/corpus/persistence/writers/2s/C3open.'
d['critical_path']['first_concrete_failure']='893driver observation-limit failure corrected in895private ordinary acknowledgement proof;894missingtestnamespace compile failure retained. ActualTitle896guardedcontinuation/ownedframe retirement underverification. NormalGameSession/adoption/user/native acceptance remains unimplemented.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
failures=[('workflow-path-error-A.json','892outcome-owner filename discovery','Get-Content: Cannot find path Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreOutcome834.cs because it does not exist.','Guessed a nonexistent source filename. Read-only command;source discovery must precede reading.'),
    ('workflow-rg-error-A.json','893choice-document search','rg: Doc/CanonicalField*: IO error: filename,directoryname or volume label syntax incorrect (os error123).','Literal wildcard path was passed to rg;use an existing directory and -g. No mutation.'),
    ('workflow-report-check-A.json','892progress freshness check','Progress report out of date;exit1.','Runtime source changed after the previous891report generation. Refresh the generated report after current frozen milestone;not a runtime/native/gameplay test failure.')]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,raw,cause in failures:
    p=OUT/name
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,cause=cause),f,indent=2)
    h['record_failure'](ROOT,dict(test=test,build='source/metadata command',subsystem='workflow',classification='Retained read-only workflow diagnostic',normalized_signature=test,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
with (OUT/'component-progress-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PARTIAL_PENDING_ACTUAL_TITLE_CONTINUATION',metrics=dict(known=171,scopedDone=73,outstandingStart=90,outstandingCurrent=98,new=14,closed=6,blocked=14,P0=11),scope='892guarded firstframe/fullsharedregressions and895one dialogue acknowledgement pass;896sharedhelper/actualUnitypending. X43recording/driver dependency now explicit. No requirement closed from component success. Fullgraph/native/adoption/persistence/writing/2s/C3open.'),f,indent=2)
print('Version155:171known73DONE98outstanding14new6closed;actualTitle896pending;no component-to-integration promotion.')
