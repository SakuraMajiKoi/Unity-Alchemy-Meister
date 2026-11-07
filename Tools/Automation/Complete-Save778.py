"""Retain failures/model evidence and seal bounded canonical Data publication."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save778';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
run=read(OUT/'HeadlessB/execution.json');assert run['status']=='PASS_SCOPED_DATA_TRANSACTION778' and run['sourceAndFixturePinsStable']
for pin in read(OUT/'HeadlessB/intent.json')['sources']+read(OUT/'HeadlessB/intent.json')['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==run['assemblySha256']
checks=[]
for group in ('transaction778','lifetime775','data773','raw770','clock558','guard'):
    for p in sorted((OUT/'HeadlessB'/group).glob('*.json')):
        d=read(p);assert d['status'].startswith('PASS')
        if 'checks' in d:checks.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
assert sum(x['checks'] for x in checks)==2057 and read(OUT/'HeadlessB/transaction778/data-transaction778.json')['checks']==36
runtime=['Ported Game/Assets/Scripts/'+n for n in ('ISys4RecordedHostClock.cs','Sys4TimerState.cs','WorkspaceHostClockJournal.cs','Sys4Vm.NativeDataClock773.cs')]
assert all((OUT/'HeadlessA/Sources'/p).read_bytes()==(ROOT/p).read_bytes() for p in runtime)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [('literal-glob-path','rg was given literal Sys4Vm.NativeSourceEntry* path;Windows os error123. Corrected by rg --files and -g discovery;not retried unchanged.'),('guessed-music-paths','rg read guessed Sys4Vm.NativeSaveInitialization724.cs and Sys4Vm.NativeSaveAudio730.cs,os error2. Actual discovered owner is Sys4Vm.NativeSaveMusic724.cs. No source mutation/retry of failed paths.')]:
    p=OUT/(name+'-A.json');create(p,dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw,unchangedRetries=0));h['record_failure'](ROOT,dict(test='Save778 '+name,build='none',subsystem='native-save-load/workflow',classification='Failed source-path query',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T08-03-20-01a18152-0c86-7c71-a8b8-e147a56f13b3.jsonl');rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)]
observed=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context'];assert observed and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='low' for x in observed)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-A.json',dict(agent='/root/luna773_data_owner',requestedModel='gpt-6-luna',requestedReasoningEffort='low',contextInheritance='noneinitialspawn;focusedtestdesign/diffreviewfollowup,no primaryhistory',observed=observed,usage=usage,rollout=str(rollout),scope='Recordedassignment/input/cachecounters,notbackend/costattestation. ReadonlyreviewfoundnogapincurrentDatahelpers;genericrawfactorysourcelabel/leaseauthenticationandgeneralClockconcurrencyremainunproved,notproductionfactorydefect. Primaryacceptsboundedfindingonly;no delegatededits/processes/tests.'))
scope='778:canonical Data pre-stores/sample/journal/Clock.Time/NativeSample/TimerState/Data success or sticky fault now publish inside775ownedhostretirementlease. Fresh frozenB2057checks,including36new/11cases,572Data,53lifetimeand1396affected. Replaywronginput/purposepreflight,ownerswap,query/publicationfailure,reentry,retired/oldcapabilityrefusalverified.131known40scopedDONE91outstanding15blocked;91start+0new-0closed=91.'
limits='Componentonly;explicitinternaloptin,singleownerprotocol/notgeneralthreadsafeclockorhostauthentication. GenericRecordRaw770canomitlease/labelsarenotprovenanceauthentication;ownedNativeTimingHostfactorysuppliesit. Nativeconstructor/source-entry/privatecandidateclock/fullproducerpersistence/rawresume/B7/fullcallback/AE/outcome/adoption/writes/Unity/resumedgameplay/2s/33msgatesremainopen. No requirementclosedbycomponentpass;graph18nativeinventoryunchanged67jobs302listings60roots454entries239pinned2365edges788frontiers/notcomplete. AtestmissingRuntimenamespacefailedbuildretained,freshBfixesonlytestimport;runtimeA/Bidentical. No newUnity/frame;guarded768A/user709Cretained. GoalACTIVE.'
doc=ROOT/'Doc/NativeDataPublication778.md';doc.write_text('# Canonical Data publication778\n\n'+scope+'\n\n'+limits+'''

The additive internal raw Data transaction capability preserves the existing journal format and default activation. It rejects invalid operation/source/order/capacity, and checks replay's exact next input/purpose before calling any native pre-store callback. The owned native host lease spans native stores, fresh raw observation, recorded row, clock mirrors, VM timer mirror and Data epoch. A fault after stores becomes sticky before lease disposal. An already recorded sample is retained after publication failure; no false rollback is claimed. A retired admission or replay mismatch leaves Data untouched and usable for a corrected operation.

TimerState captures the exact clock binding and refuses replacement before publication. The canonical Data helper requires this capability; an older raw-only implementation cannot silently publish outside the lease. Clock reentry through observation/input/audio/sleep and development detach is refused during publication. This is a single-owner internal protocol, not arbitrary concurrent Clock thread safety. VM construction-thread/capture ownership remains enforced. Generic raw-factory source labels alone do not authenticate the host or an optional lease; full private candidate admission still needs that dependency.

Agent verification used one freshB build and the exact resulting DLL for every mode. HeadlessA failed compilation because the new test omitted Kamidori.Runtime; all35 emitted errors and137 warnings, original traceback and source are retained. The primary read full error diagnostics and every distinct warning; duplicate build-summary lines were not replayed. A/B runtime sources are byte-identical. No native/Unity/gameplay acceptance follows from headless results. The bounded fresh/minimal-context Luna Low source review was independently checked by the primary and did not execute tests. Requested/observed model and available input/cache counters are retained separately.

Current User test optional: existing Play Workshop Mode Development.cmd → Workshop Mode → System → Save/Load pages → Return. This exercises menus only. No resumed-save test is ready. Next agent step:reuse the collected native bodies and batch missing normal audio/source-entry contracts before private-clock wiring; preserve all graph unknowns and source admission gates.
''',encoding='utf-8')
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);before=read(OUT/'Before/Doc/SaveLoadChecklist.json');assert d==before and d['document_version']==92
d.update(document_version=93,session='20261028-778',session_status=scope+' '+limits)
for r in d['requirements']:
    if r['id'] in ('R02','R05','R07','R08','R15','U03','U04'):
        r['stages']['component']+=';'+scope+' '+limits
        r['evidence'].append('Doc/NativeDataPublication778.md')
    if r['id'] in ('R08','R15'):r['stages']['implementation']+=';778canonicalDatahelpersuseadditivetransactioncapability;sameownedhostleasecoversnativeprestores/sample/journal/clock/VM/Dataorfaultpublication. Oldrawonlycapabilityrefused;defaultactivationandjournalbytesunchanged. Notwiredtosourceentry/privatecandidate/persistence/adoption.'
for a,b in zip(before['requirements'],d['requirements']):assert all(a[k]==b[k] for k in ('id','state','target_level','requirement','introduced_session','revealed_by','blocking_dependencies'))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');runpy.run_path(str(ROOT/'Tools/Automation/Update-SaveLoadChecklist.py'))['main']()
p=ROOT/'Doc/SaveLoadRestorationGraph.json';g=read(p);assert g['document_version']==18;previous=sha(p)
for b in g['managedOwnerBindings']:
    if any(s['path'] in runtime for s in b.get('sources',[])):
        b['activeSourceStatus']='Historical proof;778changesaffectedruntime. Reuseonlyfrozen775B/773Bscope,notcurrentSourcehashclaim.'
g['managedOwnerBindings'].append(dict(requirements=['R02','R05','R07','R08','R15'],canonicalOwner='same Sys4Vm Data/TimerState/rawjournal owned host publication778',sources=[dict(path=p,sha256=sha(ROOT/p)) for p in runtime],state='componentverified;singleowner/ownedfactoryonly;privateclock/sourceentry/persistence/adoptionunverified'))
g.update(document_version=19,session='20261028-778',requirements_document_version=93,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save778/ReviewA/SaveLoadRestorationGraph.json');g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeDataPublication778.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=19,path='Tools/Artifacts/Save778/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=93,previousDocumentSha256=previous,scope='CanonicalDataownedhostpublicationbinding;nativegraphunchangedandfullcompletenessunknown.'))+'\n')
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log')]+list((ROOT/'Tools/Automation').glob('*778*.py'));manifest=OUT/'component-result-A.json'
create(manifest,dict(status='PASS_SCOPED_CANONICAL_DATA_PUBLICATION778',scope=scope,limitations=limits,metrics=dict(known=131,done=40,outstandingStart=91,outstandingEnd=91,new=0,closed=0,blocked=15),tests=checks,assemblySha256=run['assemblySha256'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save778 canonical Data publication',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing765/770proofwithinpreconditions',oracle='Syntheticcontrolledvisibilityandfailure/retirementlease',managed='2057frozenBchecks;componentonly',unity='No newUnity/frame;768Aretained',production='Defaultactivationandshippinggatesunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save778 canonical Data publication',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex778 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex778 (2026-10-28): '+scope+' '+limits+' See Doc/NativeDataPublication778.md. Next:batchmissingnormalownersbeforeprivateclock/sourceentryintegration.\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED778',checks=2057,checklist=93,graph=19,outstanding=91,new=0,closed=0,assemblySha256=run['assemblySha256'],goal='ACTIVE')))
