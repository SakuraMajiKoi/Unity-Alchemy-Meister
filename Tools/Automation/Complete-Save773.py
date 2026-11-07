"""Retain 772/773 evidence, scoped implementation and every unfinished gate."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save773';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
run=read(OUT/'HeadlessB/execution.json');assert run['status']=='PASS_SCOPED_CANONICAL_DATA_OWNER773' and run['sourceAndFixturePinsStable']
checks=[]
for group in ('data773','raw770','clock558','guard'):
    for p in sorted((OUT/'HeadlessB'/group).glob('*.json')):
        d=read(p);assert d['status'].startswith('PASS')
        if 'checks' in d:checks.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
assert sum(x['checks'] for x in checks)==1968 and read(OUT/'HeadlessB/data773/data-owner773.json')['checks']==572
for pin in read(OUT/'HeadlessB/intent.json')['sources']+read(OUT/'HeadlessB/intent.json')['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==run['assemblySha256']
for name,raw in [
 ('failed-wildcard-lookup-A','rg: Ported Game/Assets/Scripts/Sys4Vm.NativeSave*: The filename, directory name, or volume label syntax is incorrect. (os error 123)'),
 ('failed-report-path-A',"Get-Content: Cannot find path 'Tools/Artifacts/Save773/HeadlessA/raw770/native-audio-journal.json' because it does not exist. Correct discovered file is native-audio-journal-tests.json."),
 ('source-review-correction-A','Primary source review: initial773 helper did not retain exact RecordedClock reference, allowing a replacement clock to supply a different raw uptime after initialization. Frozen545-check A retained;freshB adds reference pin/refusal and27 replacement tests. Also removed a draft call to nonexistent SetCurrentDataString before the first build. No failing binary/test expectations suppressed.')]:
    p=OUT/(name+'.json');create(p,dict(status='RETAINED_FAILURE_OR_REVIEW_CORRECTION',raw=raw,unchangedRetries=0))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='Save773 '+name,build='773A-source-review' if name.startswith('source') else 'none',subsystem='native-save-load/workflow',classification='Retained lookup or source-review correction',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T08-03-20-01a18152-0c86-7c71-a8b8-e147a56f13b3.jsonl');rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)]
observed=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context'];assert observed and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='low' for x in observed)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-A.json',dict(agent='/root/luna773_data_owner',requestedModel='gpt-6-luna',requestedReasoningEffort='low',contextInheritance='none;identity-handshake before focused readonly source-finding and review;no primary history',rollout=str(rollout),observed=observed,usage=usage,scope='Recordedassignment/cumulativeandlastturninput/cachecounters,not physicalbackend/cost/savings. Primary superseded historical749 unknowns using765 producer/consumer proof. Review accepts called helper scope only;native constructor-before-completion/lifecycle/sourceentry remain unproved. No delegated edits/tests/processes.'))
create(OUT/'component-review-A.json',dict(status='PASS_SCOPED_CANONICAL_DATA_OWNER773',checks=1968,dataChecks=572,assemblySha256=run['assemblySha256'],tests=checks,sourceAndFixturePinsStable=True,scope='VM-owned Data fields and immutable numbered header stage/raw journal helper component only;no sourceentry/candidateclock installation/fullsnapshot persistence/nativeconstructor/Unity/gameplay/adoption/write/performance acceptance.'))
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d==read(OUT/'before-SaveLoadChecklist.json') and d['document_version']==87
d.update(document_version=88,session='20261028-773')
for r in d['requirements']:
    if r['id'] in ('R02','R03','R04','R05','R07','R08','R12','R15','U02','U03','U04'):
        r['stages']['component']+=';772fourfixedexports63instructions/20safetychecks/all4ownedprocessesretired,collectionnotsemanticclosure.773freshB1968checks:572Dataowner54cases+1396affectedrawclock/audio/timing/journal/guard. Native765producer/consumer reused;canonicalVMnullablefields/header118staging/exactclockreference/storeorder/fault/thread/reentry/replay/refusal. A545checksretained,primaryexact-clockbindinggapcorrectedB. No nativeconstructor/sourceentry/privateclock/fullpersistence/Unity/gameplay/adoption/writer/performanceacceptance.'
        if 'Doc/NativeDataOwner773.md' not in r['evidence']:r['evidence'].append('Doc/NativeDataOwner773.md')
    if r['id']=='R08':
        r['stages']['implementation']='773implementsnullable408/40C/410bookkeepingintheexistingcanonicalVMalongsidecurrentDatamaps;allnumberedcandidateconstructorsstageheader118into410only. Explicitinit/completion/save-numerichelpersusetheexistingrecordedrawTimerowner,exactclockidentity/storeorder/terminalfault/ownerlease. Supersedes749unknownproducer/consumerlistwith765nativeproof. Nativeconstructor/versionwordlifecycleandactual40F0C0sourceentryactivationremainunwired.'
        r['stages']['integration']='Partial constructor header-to-canonical-candidate410 join in source/component fixtures only;native40F0C0completionandprivateclockinstallation/replay/fullsnapshot persistence/nativecallerpreservationnotintegrated. No B7/AE/adoption permit.'
        if 'R15' not in r['blocking_dependencies']:r['blocking_dependencies'].append('R15')
    if r['id']=='R15':
        r['stages']['implementation']+=';773existingcanonicalVMownsnullableDatafieldsandusesrecordedrawcapabilitywithlatchedclockreference. Defaultbootstrap/developmentclockselectionunchanged;nativeconstructor/sourceentry/privateclock/fullstatepersistenceunwired.'
        r['stages']['integration']+=';773componentjoinsDatafieldstoattachedrecordedTimerclockandnumberedheaderstaging,notactualprivatecandidateclockinstallation/sourceentry. Fullnativeconstructorlifetime/rawresumerejected/retirement-publication/sourceauthentication/fullpersistencegatesremain.'
d['session_status']='GoalACTIVE;773131known40scopedDONE91outstanding15blocked;91start+0newrows-0closed=91. PartialcanonicalDataowner/header118join1968freshBcomponentchecks;77263instructioncollection. Exactclockbindingreviewgap/failinglookupsretained. Graph65jobs292listings435entries228pinned2285edges752frontiers/notcomplete. NewexplicitR08->R15edge;allpriorIDs/states/targets/parents/gatesretained. No newUnity/frame/gameplay/adoption/write/performanceacceptance;internal768A/user709Cremainverifiedplayers.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(status='PREPARED_CHECKLIST88',checks=1968,known=131,done=40,outstanding=91,new=0,closed=0,assembly=run['assemblySha256'])))
