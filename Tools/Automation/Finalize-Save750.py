"""Seal effect-free observed caller binding; retain every native/load acceptance gate."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save750'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad750A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad750PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessA/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessA/Build/CombatBoundaryProbe.dll')==head['assemblySha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessA',BUILD):assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(folder/'intent.json')['sources'])
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD750_OBSERVED ','CANONICAL_TITLE_LOAD746_SORT ','CANONICAL_TITLE_LOAD745_MANAGER ','CANONICAL_TITLE_LOAD744_INPUT ','CANONICAL_TITLE_LOAD742_CLOCK ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(s for s in log.splitlines() if s.startswith(prefix)) for prefix in prefixes]
    assert 'sameCanonicalOwners=True clockCalls=0 nativePreservation=False' in markers[0]
    assert 'executed=12 opcode=B7 byte=228' in markers[-1] and 'callerUnchanged=True privateOwnersRetired=True' in markers[-1]
    return head,build,markers
def prepare():
    _,_,markers=verify();h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected1A1@2D28guard after observed same-owner binding;privateprefix12/B7refusal retained;no native load/adoption.'
    h['record_failure'](ROOT,dict(test='Save750 expected native load guard',build='750UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    p=OUT/'tooling-failure-5.json';raw='Get-Content guessed native-bgm-forced-start-tests.json missing;actual test writes native-bgm-forced364-tests.json.'
    create(p,dict(diagnostic=raw,correction='Enumerated only generated JSON check summaries through Python;no repeated lookup or runtime impact.'))
    h['record_failure'](ROOT,dict(test='Save750 tooling lookup 5',build='750tooling',subsystem='workflow',classification='Avoidable tooling lookup error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==52
    d.update(document_version=53,session_status='750observed caller binding verified in existing private candidate audio/flags; saved track retained; effect-free attachment; freshUnity twelve-instruction prefix still refusesB7. Native preservation/clock/backend equivalence/adoption/gameplay remain unproved.118known/38scopedDONE/80outstanding/15blocked;80+0new-0closed=80;graphunestablished.')
    for row in d['requirements']:
        if row['id'] in ('A08','A16','A18','R02','R03','R04'):
            row['evidence'].append('Doc/NativeObservedCaller750.md')
            row['stages']['implementation']+=';750opt-in observed binding targets existing candidate AudioState/TransitionState, retains saved40C and all observed fade/timer fields, and grants no native preservation or clock capability'
            row['stages']['component']+=';7502615focused checks/324synthetic cases plus affected audio/timer/prepared/guard regressions PASS;alias/thread/null/freshness refusal and actual muted private Sound prefix;not native transfer/backend cloning'
            row['stages']['integration']+=';fresh750Unity actualTitle slot5/observed caller→same-owner binding with saved track/no clock calls→12callback instructions/B7refusal;caller observations unchanged/private owners retired;not full callback/AE/adoption'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-binding-A.json',dict(markers=markers,privateMilliseconds=float(markers[-2].split('ms=')[1].split(' ')[0]),scope='Observed binding only;actual private preparation/Sound/graphics/prefix/retirement,not full load/native preservation/gameplay.'))
    print('Preparedv53:118known/38scopedDONE/80outstanding/15blocked;0new/0closed.')
def seal():
    head,build,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==53 and len(d['requirements'])==118 and sum(r['state']=='done' for r in d['requirements'])==38
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(now)==set(old)
    for k in old:
        assert old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by'])
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Immutable DATfull hashes/STH54byteheaders+lengths/INI+slotpins,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeObservedCaller750.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save750')};create(OUT/'ReviewA/failures750.json',failures)
    budget=[r for r in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if r['title'].startswith('Save750')];assert budget;create(OUT/'ReviewA/frame-ledger-entries.json',budget)
    tests=[];checks={}
    for p in sorted((OUT/'HeadlessA').rglob('*.json')):
        if any(n in p.parts for n in ('Sources','Build','Obj')):continue
        result=read(p)
        if isinstance(result,dict) and 'checks' in result:
            tests.append(p);checks[p.relative_to(OUT/'HeadlessA').as_posix()]=result['checks']
    assert checks['observed750/observed750.json']==2615
    summary='750opt-in diagnostic binds observed caller fade/timer/control fields into existing private candidate AudioState/TransitionState, retains saved music40C, and uses private Sound backend with no attachment playback/clock calls.2615focused checks/324synthetic cases plus affected audio/prepared/prefix/guard regressionsPASS. Fresh750UnityAactualTitle slot5same-owner observed binding→12callback instructions/B7guard;caller observations unchanged/private owners retired.'
    limits='Observed managed-state proposal only,not native preservation proof or physical playback/gain/backend cloning;source clock delegate refuses dispatch. Native1A1/B7/fullcallback/AE/adoption/resumedgameplay/writes/2s/frameacceptance remain guarded/open. A16/A08/A18/R02/R03/R04/R08notclosed;fulltransitiveCRT/resource/error/alias/clock/backend effects unresolved. Checklistv53all118known/38scopedDONE/80outstanding/15blocked;80+0new-0closed=80;allpriorIDs/stages/discoveryparentsretained,graphunestablished. User709Cunchanged.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    refs += [OUT/'HeadlessA/execution.json',OUT/'HeadlessA/intent.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv']+tests
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_OBSERVED_CALLER_BINDING',scope=summary,limitations=limits,checks=checks,totalChecks=sum(checks.values()),headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='Same canonical owners/saved identity,observed fields only',component='Focused binding plus audio/timer/prepared/refusal regressions',integration='Fresh750actualTitle observed binding/privateprefix/retirement;nondefault variants component-only',gameplay='not accepted'),metrics=dict(known=118,scopedDone=38,outstandingStart=80,outstandingEnd=80,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save750 observed caller binding',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Existing727/730/737/747-749evidence reused within scope,no newnative job',oracle='Synthetic exactfield/ownership/effect/refusal checks,not nativeoriginal-process differential',managed=summary,unity='Fresh750same-owner actualTitlebinding/privateprefix;no capture',production='Opt-in guarded development diagnostic;user709C/shipping/adoption unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save750 observed caller binding',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,totalChecks=sum(checks.values()),failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
