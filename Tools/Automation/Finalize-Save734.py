"""Version and seal the scoped734 Title-load dependency milestone."""
from pathlib import Path
import hashlib,json,shutil,sys

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save734'
PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad734PlayerA'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad734A'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as stream:json.dump(d,stream,indent=2);stream.write('\n')


def verified():
    head=read(OUT/'HeadlessD/execution.json');run=read(PLAYER/'execution.json');build=read(BUILD/'execution.json')
    assert head['status']=='PASS_SCOPED' and run['status']=='PASS_EXPECTED_GUARDED_BOUNDARY' and build['status']=='PASS'
    assert run['ownedProcessRetired'] and not run['changedPins'] and not run['frames']
    assert sha(OUT/'HeadlessD/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(OUT/'HeadlessD/intent.json')['sources'])
    assert read(OUT/'HeadlessD/listing/listing734.json')['checks']==6489
    return head,run,build


def prepare():
    verified();path=ROOT/'Doc/SaveLoadChecklist.json';d=read(path)
    assert d['document_version']==20 and d['session']=='20261026-734'
    d['document_version']=21
    d['session_status']='734D header listing verified;actual734UnityA TitleLoad reaches10original headers then unchanged1AFguard. F07thumbnail remains next UI dependency;normal restoration/adoption/gameplay/performance open.'
    for row in d['requirements']:
        if row['id'] in ('F07','L02','A18'):
            row['evidence'].append('Doc/NativeSaveListing734.md')
            if row['id']=='F07':
                row['stages']['component']+=';734Dnumeric header listing verified,STHnot read/decoded;actual canonical UI first1AF@6C5Crefusal retained'
                row['stages']['integration']+=';734UnityA10original header queries inrealTitleLoad route,stoppedbeforepreview;complete menu/presentation not verified'
            elif row['id']=='L02':
                row['stages']['implementation']+=';opt-in734header-only metadata owner and actualVMoutputs,default663owner unchanged'
                row['stages']['component']+=';734D6489original-header/alias/failure/source checks,331slots'
                row['stages']['integration']+=';734UnityAactualTitleLoad→10header queries/2920bytes→existing1AFguard;full file combination/loading not verified'
            else:
                row['stages']['integration']+=';734UnityAobserves pre-thumbnail canonical flags0/BGM36/progress0/step0/inputslot2;later1A1caller/preservation/host40pump not verified'
    path.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    print('Prepared checklist v21;generate/check before sealing.')


def seal():
    head,run,build=verified();ledger=read(ROOT/'Doc/SaveLoadChecklist.json')
    assert ledger['document_version']==21 and len(ledger['requirements'])==109
    fixture=read(OUT/'HeadlessD/listing/listing734.json')['pins']
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in fixture)
    create(OUT/'fixture-post-player.json',dict(status='PASS',checkedSlots=len(fixture),changed=[],scope='All331DATfixture content hashes match the pre-player header suite after the owned player retired.'))
    copies=OUT/'ChecklistA';copies.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl'):shutil.copyfile(ROOT/'Doc'/name,copies/name)
    review=OUT/'ReviewA';review.mkdir();shutil.copyfile(ROOT/'Doc/NativeSaveListing734.md',review/'NativeSaveListing734.md')
    budgets=read(ROOT/'Doc/FrameBudgetLedger.json');entry=next(e for e in budgets['entries'] if e['id']=='FB-075');create(review/'frame-ledger-entry.json',entry)
    failures=read(ROOT/'Doc/WorkflowFailures.json');selected={k:v for k,v in failures['entries'].items() if v['test'].startswith('Save734')}
    create(review/'failures734.json',selected)
    summary='734D6489checks/331original DAT headers;18legacy663and13quarantine checksPASS. Header-only opt-in1A0owner and canonicalVMsuccess/failure/alias output ordering. Exact734UnityArealTitleLoad→10header queries/2920bytes→unchanged1AF@6C5Cguard;no preview/callback/load/adoption.'
    limits='F07thumbnail replacement/lifetime and guarded black producer isnextactualUIdependency;A16/A17/A18latercaller/fullcallback/AE/adoption/gameplay remainopen. Native candidate frontier12instructions/B7unchanged. 109known/31scopedDONE/78outstanding/15blocked;78+0new-0closed=78;graphcompletenessunestablished. FB075all4over-target rows retained,2LOGOrows>=33ms;~44ssetup/59.870stestfails2sreadiness. Currentuser709Cunchanged.'
    refs=[OUT/'HeadlessD/execution.json',OUT/'HeadlessD/intent.json',OUT/'HeadlessD/listing/listing734.json',OUT/'HeadlessD/legacy-listing/save663.json',OUT/'HeadlessB/build.stdout.log',OUT/'HeadlessC/listing.stderr.log',
        OUT/'mcp-identity.json',OUT/'mcp-header-reader.json',OUT/'route-risk.json',OUT/'fixture-post-player.json',OUT/'playerA-slow-frames.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',
        ROOT/'Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-1A0.txt',ROOT/'Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-1AF.txt',ROOT/'Tools/Artifacts/OpcodeBatch/native-texture-source/helper-47b700.txt']
    refs+=sorted((OUT/'HeadlessD/guard').glob('*.json'))+sorted(copies.iterdir())+sorted(review.iterdir())
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_HEADER_LISTING_REACHED_THUMBNAIL_REFUSAL',scope=summary,limitations=limits,
        headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],
        verification=dict(implementation='header reader,VMoutputs,input-onlyTitle diagnostic',component='6489+18+13checksPASS',integration='actualTitle→headers→expected1AFguard only;complete menu/load not verified',gameplay='not accepted'),
        metrics=dict(known=109,scopedDone=31,outstandingStart=78,outstandingEnd=78,new=0,closed=0,blocked=15),
        evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    metadata=ROOT/'Doc/ProjectProgress.metadata.json';d=read(metadata);path=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    d['boundaries'].append(dict(id='Save734 canonical Title-load original header listing',manifest=path,sha256=identity,scope=summary,stages=dict(native='Pinned428900/4310C0header/outputcontract;full native diagnostics,1AFandhelperclosure unverified',oracle='Raw original-header comparisons,synthetic alias/failure cases;no original execution or pixels oracle',managed=summary,unity='Fresh734Abuild/ownedhiddenmutedplayer reachesunchanged1AFguard;no frames exported',production='Opt-in developer diagnostic only;default listing/userlaunchers remain709C',acceptance=limits),blockers=limits))
    d['test_evidence'].append(dict(path=path,sha256=identity,category='Save734original header listing and canonical Title-load reached boundary',scope=summary+' '+limits))
    metadata.write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',path=path,sha256=identity,retainedFailureEntries=len(selected))))


if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare,generate/check,then seal.')
