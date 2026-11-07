"""Conserve checklist/graph state while recording the scoped host lease correction."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save775';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
run=read(OUT/'HeadlessB/execution.json');assert run['status']=='PASS_SCOPED_RAW_CLOCK_LIFETIME775' and run['sourceAndFixturePinsStable']
checks=[]
for group in ('lifetime775','data773','raw770','clock558','guard'):
    for p in sorted((OUT/'HeadlessB'/group).glob('*.json')):
        d=read(p);assert d['status'].startswith('PASS')
        if 'checks' in d:checks.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
assert sum(t['checks'] for t in checks)==2021 and read(OUT/'HeadlessB/lifetime775/raw-clock-lifetime775.json')['checks']==53
for pin in read(OUT/'HeadlessB/intent.json')['sources']+read(OUT/'HeadlessB/intent.json')['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==run['assemblySha256']
for rel in ('Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Scripts/Sys4NativeTimingHost.cs'):
    assert (OUT/'HeadlessA/Sources'/rel).read_bytes()==(ROOT/rel).read_bytes(),'Only refusal fixture changed after A'
assert (OUT/'HeadlessA/failure.json').is_file()
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T08-03-20-01a18152-0c86-7c71-a8b8-e147a56f13b3.jsonl');rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)]
observed=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context'];assert observed and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='low' for x in observed)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-A.json',dict(agent='/root/luna773_data_owner',requestedModel='gpt-6-luna',requestedReasoningEffort='low',contextInheritance='noneinitialspawn;focusedrawleasefollowupinverifiedreadonlychildcontext,no primaryhistory',rollout=str(rollout),observed=observed,usage=usage,scope='Recordedassignment/input-cachecountersnotbackendattestation/cost;readonlysource reviewconfirmslimitedintervalandouterData/VMpublicationgap. No delegated edits/processes/tests.'))
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);before=read(OUT/'before-SaveLoadChecklist.json');assert d==before and d['document_version']==89
d.update(document_version=90,session='20261028-775')
for r in d['requirements']:
    if r['id'] in ('R02','R04','R05','R07','R08','R15','U03','U04'):
        r['stages']['component']+=';775freshB2021checks(53hostlease+1968affected),actualownedhostgate/workercontrolledquery-retirementoverlap/anchor/query/journal/Clock.Time/NativeSamplepublication/reentry/wrongthread/failure/postretirerefusal. Afixturecaughtwrongexceptionclass;retained,correctedB/runtimeunchanged. OuterTimerState/Datafieldpublicationstillafterlease;notfullVMtransaction/privatecandidate/sourceentry/persistence/adoption/Unity/gameplayclosure.'
        if 'Doc/NativeRawClockLifetime775.md' not in r['evidence']:r['evidence'].append('Doc/NativeRawClockLifetime775.md')
    if r['id']=='R15':
        r['stages']['implementation']+=';775ownednativefactoryprovidessynchronoushostgateleaseforanchor/rawandnormalizedquery/journal/Clock.Time/NativeSamplepublication;rejectsnestedobservation/reentrantretire/wrongthreadrelease. Policy1Record/Sampleandbytesunchanged.'
        r['stages']['integration']+=';775closesonlyhost-query-to-journal/Clockmirrorsinterval;outerTimerState.VirtualTime/Dataepochpublicationcanfollowleaserelease. RetainR15->R02/R05/R07andallprivateclock/fullpersistence/epochresume/sourceentry/lifetime/adoptiongates. Directinternalrawfactorywithnolifetimeseamnotauthenticatedbyasourcelabel.'
d['session_status']='GoalACTIVE;775host/rawjournalpublicationlease2021freshBchecks/controlledownedhostretirementoverlap.131known40scopedDONE91outstanding15blocked;91start+0new-0closed=91. OuterVM/Data/publication/privateclock/nativeconstructor/sourceentry/persistence/B7/adoption/gameplay/write/performancegatesremain;allIDs/states/targets/parents/dependenciesretained. AfixtureexceptiontypefailurecorrectedB;no runtime775A->Bchange. Nativegraphcountsunchanged/notcomplete;no newUnity/frame/nativecollection. Internal768A/user709Cretained.'
for a,b in zip(before['requirements'],d['requirements']):assert all(a[k]==b[k] for k in ('id','state','target_level','requirement','introduced_session','revealed_by','blocking_dependencies'))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');runpy.run_path(str(ROOT/'Tools/Automation/Update-SaveLoadChecklist.py'))['main']()
p=ROOT/'Doc/SaveLoadRestorationGraph.json';g=read(p);assert g['document_version']==15;previous=sha(p)
g.update(document_version=16,session='20261028-775',requirements_document_version=90,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save775/ReviewA/SaveLoadRestorationGraph.json')
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
g['managedOwnerBindings'].append(dict(requirements=['R02','R05','R07','R15'],canonicalOwner='Sys4NativeTimingHost raw journal observation lease775',sources=[dict(path=rel,sha256=sha(ROOT/rel)) for rel in ('Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Scripts/Sys4NativeTimingHost.cs')],state='scoped-host-journal-interval-only;outerTimerState/Data/privatecandidatepublicationunverified'))
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeRawClockLifetime775.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=16,path='Tools/Artifacts/Save775/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=90,previousDocumentSha256=previous,scope='Nativegraphunchanged;scopedrawhost-journalleasebinding,outerVM/Data/privatecandidate/fullgraphunknownsretained.'))+'\n')
scope='775rawhost/journalpublicationlease:ownednativefactoryholdsretirementgateforanchor/query/journal/Clock.Time/NativeSample,normalizedandrawobservations;reentry/thread/exception/postretireguards. FreshB2021checks(53lifetime+1968affected),controlledsyntheticquery/actualownedhostoverlapandactualWinMMregressions.131known40scopedDONE91outstanding15blocked;91start+0new-0closed=91.'
limits='Host/journalintervalonly;TimerState/Datafieldpublicationcanfollowlease,R15->R02/R05/R07retained. No privatecandidateclockinstall/nativeconstructor/sourceentry/fullproducerpersistence/rawresume/sourceauthentication/wholeownertransaction/B7/callback/AE/outcome/adoption/writes/Unity/gameplay/2s/33msacceptance. Graph16nativecountsunchanged65jobs292listings59roots436entries229pinned2287edges753frontiers/notcomplete. AfixtureexpectedArgumentExceptionwasuncaught;failedsource/binary/logsretained,freshBcorrectscatcher/runtimeunchanged. Internal768A/user709Cretained,no newframes/nativecollection. FreshobservedLunaLowreadonlyreview/counters,nomodel/backend/costassumption. GoalACTIVE.'
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log')]+list((ROOT/'Tools/Automation').glob('*775*.py'));manifest=OUT/'component-result-A.json'
create(manifest,dict(status='PASS_SCOPED_RAW_CLOCK_LIFETIME775',scope=scope,limitations=limits,metrics=dict(known=131,done=40,outstandingStart=91,outstandingEnd=91,new=0,closed=0,blocked=15),tests=checks,assemblySha256=run['assemblySha256'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save775 raw clock publication lifetime',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='No newnativecollection;770WinMM/nativeData765proofreusedwithinscope',oracle='Controlledhostgateoverlap/visibility-before-lease-release/refusal/failureandpolicy1regressions',managed='2021freshfrozenBchecks;hostjournalintervalonly',unity='No newUnity/frame;verified768Aretained',production='Defaultpolicy1bootstrap/shippingload/write/adoptionunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save775 raw clock lifetime',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
line='Codex775 (2026-10-28): '+scope+' '+limits+' See Doc/NativeRawClockLifetime775.md/fullSaveLoadChecklist. Next:batchfixedCOMcallsite-containingbodies/nativeaudioconstructor/SEreloadafterreuseadmission,thenprivateclock/sourceentryonlyfromprovedcontracts.Noroutinefinalstop.'
for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Raw clock lifetime775](../NativeRawClockLifetime775.md): ')]:
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex775 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED775',checklist=90,graph=16,checks=2021,assemblySha256=run['assemblySha256'],outstanding=91,new=0,closed=0,goal='ACTIVE')))
