"""Seal scoped stored-Sound integration, preserving every broader load gate."""
from pathlib import Path
import json,hashlib,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save738'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad738A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad738PlayerA'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/32cfbb05dfc445bd8b237ad05a747e88'
SAFETY=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a83ff3ef4b6746b68c3ce4df194ab5ac'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verified():
    head=read(OUT/'HeadlessA/execution.json');build=read(BUILD/'execution.json');run=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations'] and run['status']=='PASS_STORED_GAINS_PRIVATE_PREFIX'
    assert run['ownedProcessRetired'] and not run['frames'] and not run['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessA/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessA',BUILD):assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(folder/'intent.json')['sources'])
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    markers=[next(x for x in log.splitlines() if x.startswith(prefix)) for prefix in ('CANONICAL_TITLE_LOAD738_SOUND ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')]
    assert 'master=6100 music=7100 se=10000 voice=10000' in markers[0] and 'storedWrites=0 settingsBound=True soundBound=True' in markers[0]
    assert 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in markers[2]
    assert read(NATIVE/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['tests']==20
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(OUT/'fixture-input-pins-A.json')['pins'])
    return head,build,run,markers
def prepare():
    verified();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==28
    d.update(document_version=29,session_status='738samecandidate original stored-gain setup before private callbackprefix;failedsetupcannotfallback. Frozen4400checks/freshUnityAproof;479nativeinstructions reviewed. B7/native preservation/adoption/gameplay/2s/frame acceptance remain open.')
    additions={
        'A06':('738samecandidate master/category/enables startup application beforeSEreload;explicitprivate no-movie boot,postboot runtime propagation refused','738UnityAoriginal6100/7100/10000/10000gains and1/1enables on same candidate Sound;dependent movie/nativecaller merge remains open'),
        'A13':('738existing725gain implementation joined to733candidate Sound/SE/AudioState','738UnityAactualTitleloadcaller→private gain setup→12callbackinstructions/B7guard;not resumed-load/audio parity'),
        'A16':('738fivefixednative dependencies479instructions reviewed;arithmetic/string leaves narrowed,errorcallback identified','No new native preservation/clock transfer acceptance;737caller-invariant scope retained'),
        'R02':('738private settings/query bindings join existing candidateAudioState/SE/Sound owner','738UnityAprivate sameowner gains/prefix/retirement,canonicalcompletegraph remains unverified'),
        'L04':('738failedphysicalsettingattempt consumed;legacy prefix cannot bypass failedsetup','61newcomponentchecks include pending-work refusal with no physical gain change/no binding;complete interrupted-load/active-session isolation remains open')}
    for row in d['requirements']:
        if row['id'] in additions:
            row['evidence'].append('Doc/NativeSaveSound738.md');a,b=additions[row['id']]
            row['stages']['implementation']+=';'+a;row['stages']['integration']+=';'+b
            if row['id'] in ('A06','A13','L04'):row['stages']['component']+=';73861newactual private Sound/owner/failure checks plus existing725/726regressionsPASS'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared v29;generate/check before seal.')
def seal():
    head,build,run,markers=verified();d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==29 and len(d['requirements'])==110 and sum(x['state']=='done' for x in d['requirements'])==32
    assert {x['id'] for x in d['requirements']}=={x['id'] for x in read(OUT/'checklist-before.json')['requirements']}
    facts=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for fact in facts:
        p=ROOT/fact['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==fact['headerSha256']
        assert p.stat().st_size==fact['length']
    pins=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(pins),sthHeaderHashesAndLengths=len(facts),iniAndSlotPinsStable=True,scope='331DATfullhashes/331STH54byteheaderhashes+lengths and both actualINI/slot5pins stable;noSTHpixelsread.'))
    create(OUT/'actual-private-sound-A.json',dict(markers=markers,privateMilliseconds=float(markers[1].split('ms=')[1].split(' ')[0]),scope='Private boot/setup/prefix/retirement diagnostic duration only,not full load-to-gameplay or completed rendering frame.'))
    for name,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeSaveSound738.md',))]:
        folder=OUT/name;folder.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,folder/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save738')};create(OUT/'ReviewA/failures738.json',failures)
    budgets=[e for e in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if e['title'].startswith('Save738')];assert budgets
    create(OUT/'ReviewA/frame-ledger-entries.json',budgets)
    checks={name:read(OUT/'HeadlessA'/folder/file)['checks'] for name,folder,file in [('sound738','sound738','sound-owner738.json'),('boundary737','boundary737','boundary737.json'),('preparation733','preparation733','load-preparation733.json'),('preferences726','sound726','result.json'),('startup725','sound726/physical-original-preferences','result.json')]};checks['guards']=13;assert sum(checks.values())==4400
    summary='738A4400focused component/regressionchecksPASS. Fresh738UnityAactualguardedTitleLoadcaller→private samecandidate storedgains/enables/settings/query→12callbackinstructions/B7refusal;privateownersretired,observedcallerunchanged. Native738A479instructions/5fixedhelpers reviewed after20safetytests;all4ownedprocesses retired.'
    limits='No complete native preservation/helper/clock/movie/settings-merge/retainedSEbuffer closure,B7/AE/fullcallback/independent outcome/adoption/resumedgameplay/writes/2s/frameacceptance. Fullchecklistv29retains110known/32scopedDONE/78outstanding/15blocked;78+0new-0closed=78,graph completenessunestablished. Currentuser709Cunchanged.'
    refs=[OUT/'HeadlessA/execution.json',OUT/'HeadlessA/intent.json',OUT/'risk.json',OUT/'checklist-before.json',OUT/'fixture-input-pins-A.json',OUT/'fixture-post-player-A.json',OUT/'actual-private-sound-A.json',OUT/'native-operation-review-A.json',OUT/'native-review-A.json',OUT/'native-review-parser-A-failure.json',OUT/'Review-Native738-before-parser-fix.py',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',OUT/'CodexLoad738PlayerA-slow-frames.json',NATIVE/'result.json',NATIVE/'manifest.json',SAFETY/'result.json',ROOT/'Tools/Artifacts/Save737/component-result-A.json',ROOT/'Tools/Artifacts/Save725/component-result-B.json']
    refs+=sorted((NATIVE/'exports').iterdir())+sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())
    for folder in ('sound738','boundary737','preparation733','sound726','sound726/physical-original-preferences','guard'):refs+=sorted((OUT/'HeadlessA'/folder).glob('*.json'))
    assert all(p.is_file() for p in refs)
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_STORED_SOUND_PRIVATE_PREFIX',scope=summary,limitations=limits,checks=checks,nativeSafetyChecks=20,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='sameprivatecandidate stored-gain/query bindings and consumedfailure',component='4400focusedchecks',integration='actualTitlecaller/private Soundgains/prefix/retirement/scoped caller invariants',gameplay='not accepted'),metrics=dict(known=110,scopedDone=32,outstandingStart=78,outstandingEnd=78,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';meta=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    meta['boundaries'].append(dict(id='Save738 stored Sound gain owners/private prefix',manifest=relative,sha256=identity,scope=summary,stages=dict(native='725gain contract reused;738479helperinstructions partialreview,not A16closure',oracle='OriginalINIdecimal conversion and owner/failure invariants;not nativegameplayoracle',managed=summary,unity='Fresh738Ahiddenmutedsameowner gain/prefix proof,noframes',production='Development diagnostic only;user709C/shipping unchanged',acceptance=limits),blockers=limits));meta['test_evidence'].append(dict(path=relative,sha256=identity,category='Save738 private stored Sound integration',scope=summary+' '+limits));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',path=relative,sha256=identity,retainedFailureEntries=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare,generate/check,seal.')
