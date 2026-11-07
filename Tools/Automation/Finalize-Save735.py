"""Version and seal735 without closing broader preview/load acceptance."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save735'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad735B';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad735PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verified():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');run=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and run['status']=='PASS_GUARDED_POPULATED_MENU'
    assert not run['changedPins'] and not run['frames'] and run['ownedProcessRetired']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    assert read(OUT/'HeadlessB/listing/thumbnail735.json')['checks']==2346
    assert run['boundary']['loads']=='10' and run['boundary']['headerQueries']=='10'
    differences=[]
    for pin in read(OUT/'HeadlessB/intent.json')['sources']:
        if sha(ROOT/pin['path'])!=pin['sha256']:
            assert pin['path']=='Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'
            before=(OUT/'HeadlessB/Sources'/pin['path']).read_text()
            after=(ROOT/pin['path']).read_text()
            assert before.count('client.Prepared.Presenter')==2 and before.replace('client.Prepared.Presenter','prepared.Presenter')==after
            assert before.startswith('#if UNITY_5_3_OR_NEWER')
            differences.append(dict(path=pin['path'],scope='Two Unity-only presenter owner references;whole file excluded from headless build. Fresh735UnityB verifies corrected path.'))
    assert len(differences)==1
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(BUILD/'intent.json')['sources'])
    return head,build,run,differences
def prepare():
    verified();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==22 and d['session']=='20261026-735'
    d['document_version']=23;d['session_status']='735Bguarded TitleLoad reaches10original headers/10opaque thumbnails and publishedSAVEinputpoll;full native preview/load/adoption/gameplay/readiness not accepted.'
    for row in d['requirements']:
        if row['id'] in ('F07','L02'):
            row['evidence'].append('Doc/NativeSaveThumbnail735.md')
            row['stages']['implementation']+=';735opt-in header-only BMP24black producer and native file-resource lifetime;default guards unchanged'
            row['stages']['component']+=';735B2346checks/331STHheaders,lifecycle/status/descriptor preservation;no original pixel read'
            row['stages']['integration']+=';735UnityBactualTitleLoad10DATheaders/10opaque thumbnails→publishedSAVEB0Cpoll;full formats/pixel parity/load not verified'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared v23;generate/check before seal.')
def seal():
    head,build,run,differences=verified();d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==23 and len(d['requirements'])==109
    facts=read(OUT/'HeadlessB/listing/thumbnail735.json')['facts']
    for fact in facts:
        p=ROOT/fact['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==fact['headerSha256']
        assert p.stat().st_size==fact['length']
    dat=read(OUT/'HeadlessB/listing734/listing734.json')['pins'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in dat)
    create(OUT/'fixture-post-player.json',dict(status='PASS',datHashes=len(dat),sthHeaderHashesAndLengths=len(facts),scope='331DATfullhashes and331STH54byteheader hashes/lengths stable after player;STHpixels not read.'))
    for name,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeSaveThumbnail735.md',))]:
        folder=OUT/name;folder.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,folder/n)
    selected={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save735')}
    create(OUT/'ReviewA/failures735.json',selected)
    entry=next(e for e in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if e['id']=='FB-076');create(OUT/'ReviewA/frame-ledger-entry.json',entry)
    summary='735B2346checks/331original header-onlySTHplus6489metadata/18legacy/13guardPASS. Actual735UnityBTitleLoad→10DATheaders/10opaque thumbnails→publishedSAVEinputpoll. No real pixels/load/adoption.'
    limits='F07full formats/presentation,A16/A17/A18caller,callback/AE/independent outcome/adoption/resumedgameplay/writes open. 109known/31scopedDONE/78outstanding/15blocked;78+0new-0closed=78;full dependency graphunestablished. FB076all8slowframes retained,3>=33ms;64.833ssetup fails2sreadiness. User709Cunchanged.'
    refs=[OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',OUT/'HeadlessB/listing/thumbnail735.json',OUT/'HeadlessB/listing734/listing734.json',OUT/'HeadlessB/legacy-listing/save663.json',OUT/'HeadlessA/build.stdout.log',OUT/'risk.json',OUT/'fixture-post-player.json',OUT/'playerA-slow-frames.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',ROOT/'Tools/Artifacts/Frontend576/CodexLoad735A/build.log',ROOT/'Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-1AF.txt',ROOT/'Tools/Artifacts/OpcodeBatch/native-texture-source/helper-47b700.txt',ROOT/'Tools/Artifacts/CombatC3Animated/NativeImageDecode252Evidence/function-00403720.txt']
    refs+=sorted((OUT/'HeadlessB/guard').glob('*.json'))+sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_GUARDED_POPULATED_TITLE_LOAD_MENU',scope=summary,limitations=limits,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],headlessToUnitySourceDifference=differences,verification=dict(implementation='opt-in opaque thumbnail capability/resource lifetime',component='2346+6489+18+13PASS',integration='actualTitle→published10slot opaque menu/inputpoll',gameplay='not accepted'),metrics=dict(known=109,scopedDone=31,outstandingStart=78,outstandingEnd=78,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';meta=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    meta['boundaries'].append(dict(id='Save735 guarded canonical Title-load populated menu',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Pinned1AF/47B700/BMPsubset;full formats/errors/device closure open',oracle='Original metadata/synthetic lifecycle;no original pixel/process oracle',managed=summary,unity='Fresh735Bhiddenmutedinput-onlyTitleLoadpublishedSAVEpoll,noframes',production='Explicit guarded development profile;user/default unchanged',acceptance=limits),blockers=limits))
    meta['test_evidence'].append(dict(path=relative,sha256=identity,category='Save735 header-only opaque thumbnails and actualTitleLoadmenu',scope=summary+' '+limits));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',path=relative,sha256=identity,retainedFailureEntries=len(selected))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare,generate/check,seal.')
