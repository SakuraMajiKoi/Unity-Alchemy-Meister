"""Seal scoped private reconstruction integration without adoption acceptance."""
from pathlib import Path
import json,hashlib,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save737'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad737A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad737PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verified():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');run=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations'] and run['status']=='PASS_PRIVATE_PREFIX_AND_CALLER_GUARD'
    assert run['ownedProcessRetired'] and not run['frames'] and not run['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessB',BUILD):assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(folder/'intent.json')['sources'])
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    marker=next(x for x in log.splitlines() if x.startswith('CANONICAL_TITLE_LOAD737_PRIVATE '))
    assert 'executed=12 opcode=B7 byte=228 root=0 sources=3' in marker and 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in marker
    return head,build,run,marker
def prepare():
    verified();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==26
    d.update(document_version=27,session_status='737 private reconstruction at actual Title pre1A1caller:12admitted callbackinstructions→B7refusal on fresh retired Sound/graphics;observed caller unchanged. No native1A1dispatch/adoption/gameplay/2s acceptance.')
    additions={
        'L02':('737exactcaller/private733preparation diagnostic','737UnityAactual guarded UI→private candidate/services→12instructions/B7;normal1A1 remains guarded'),
        'V08':('737private preparation bound to actual pre1A1caller observer','737UnityAprefix executed inside owning caller boundary;fullload/cutoff/AE not executed'),
        'A16':('737effect-free live managed audio/flags/timer boundary capture','737UnityAcaptured concrete caller before private prefix and compared unchanged after owner retirement;not native preservation'),
        'R02':('737actualcaller-associated private VM/AudioState/SE/record preparation','737UnityAfresh candidateSound/graphics prefix and retirement;completecanonicalgraph/adoption open'),
        'L04':('737scoped observed caller-state comparison after private prefix','737UnityAobserved RNG/frame/input/flags/fade/timer/backendidentity unchanged;full failure/adoption isolation remains open')}
    for row in d['requirements']:
        if row['id'] in additions:
            row['evidence'].append('Doc/NativeLoadBoundary737.md')
            a,b=additions[row['id']];row['stages']['implementation']+=';'+a;row['stages']['integration']+=';'+b
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared checklistv27;run generator/check before seal.')
def seal():
    head,build,run,marker=verified();d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==27 and len(d['requirements'])==110 and sum(x['state']=='done' for x in d['requirements'])==32
    before=read(OUT/'checklist-before.json');assert {x['id'] for x in d['requirements']}=={x['id'] for x in before['requirements']}
    facts=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for fact in facts:
        p=ROOT/fact['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==fact['headerSha256']
        assert p.stat().st_size==fact['length']
    pins=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(pins),sthHeaderHashesAndLengths=len(facts),scope='Only54STHheaderbytes,never pixels;331DATfullhashes and331STHheaderhashes/lengths stable.'))
    create(OUT/'actual-private-boundary-A.json',dict(marker=marker,scope='Managed observation only; no native preservation certificate or defaults. Caller component comparison excludes a full-session state graph/hash.'))
    for name,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadBoundary737.md',))]:
        folder=OUT/name;folder.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,folder/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save737')};create(OUT/'ReviewA/failures737.json',failures)
    budgets=[e for e in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if e['title'].startswith('Save737')];assert budgets
    create(OUT/'ReviewA/frame-ledger-entries.json',budgets)
    counts={}
    for name,file in [('boundary737','boundary737.json'),('preparation733','load-preparation733.json'),('caller736','caller736.json'),('audio730','result.json')]:counts[name]=read(OUT/'HeadlessB'/name/file)['checks']
    counts['timers']=read(OUT/'HeadlessB/audio730/native-deadline-timer-tests.json')['checks'];counts['guards']=13
    assert sum(counts.values())==186545
    summary='737B186545scoped component/regression checksPASS. Fresh737UnityAactualTitleLoadslot5confirmation/prelude→private733candidate with fresh muted Sound/graphics→12CALLBACK_LOADinstructions→retainedB7refusal. Private owners retired;observed caller fields unchanged;normal1A1stillguarded.'
    limits='No native preservation/helper closure,B7/AE/fullcallback/completecanonicalowners,independent outcome/adoption,resumedgameplay/writes/2s/frame acceptance. Full checklistv27retains110known/32scopedDONE/78outstanding/15blocked;78+0new-0closed=78;graph completenessunestablished. Currentuser709Cunchanged;no playtester.'
    refs=[OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',OUT/'risk.json',OUT/'checklist-before.json',OUT/'fixture-post-player-A.json',OUT/'actual-private-boundary-A.json',OUT/'native-load-observed-callgraph.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',OUT/'CodexLoad737PlayerA-slow-frames.json',OUT/'HeadlessA/execution.json',OUT/'HeadlessA/boundary737.stderr.log',ROOT/'Tools/Artifacts/Save736/component-result-B.json',ROOT/'Tools/Artifacts/Save733/component-result-B.json',ROOT/'Tools/Artifacts/Save730/component-result-A.json']
    refs+=sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())
    for folder in ('boundary737','preparation733','caller736','audio730','guard'):refs+=sorted((OUT/'HeadlessB'/folder).glob('*.json'))
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_PRIVATE_CALLER_PREFIX',scope=summary,limitations=limits,checks=counts,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='guarded observer/private preparation association',component='186545scopedchecks',integration='actual caller/private prefix/retirement/scoped caller invariants',gameplay='not accepted'),metrics=dict(known=110,scopedDone=32,outstandingStart=78,outstandingEnd=78,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';meta=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    meta['boundaries'].append(dict(id='Save737 actual caller/private reconstruction prefix',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Existing730/736pins;MCPobservedloadercallgraph explicitly incomplete',oracle='Componentnegative/identitytests,not nativegameplay oracle',managed=summary,unity='Fresh737Ahiddenmutedplayer;no frame exports;normal1A1guard retained',production='Development diagnostic only;user709C/shipping unchanged',acceptance=limits),blockers=limits))
    meta['test_evidence'].append(dict(path=relative,sha256=identity,category='Save737 private caller-prefix integration',scope=summary+' '+limits));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',path=relative,sha256=identity,retainedFailureEntries=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare,generate/check,seal.')
