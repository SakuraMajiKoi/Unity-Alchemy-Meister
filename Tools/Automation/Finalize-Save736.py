"""Seal actual initialized caller proof; never claim a native load/adoption."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad736C'
PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad736PlayerC';REJECT=ROOT/'Tools/Artifacts/Frontend576/CodexLoad736RejectB'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verified():
    head=read(OUT/'HeadlessD/execution.json');build=read(BUILD/'execution.json');run=read(PLAYER/'execution.json');reject=read(REJECT/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and run['status']=='PASS_EXPECTED_LOAD_CALLER_GUARD' and reject['status']=='PASS_DEFAULT_ROW_REJECTED'
    for directory,result in ((PLAYER,run),(REJECT,reject)):
        assert result['ownedProcessRetired'] and not result['frames'] and not result['changedPins']
        assert read(directory/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessD/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    assert read(OUT/'HeadlessD/caller736/caller736.json')['checks']==107
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(OUT/'HeadlessD/intent.json')['sources'])
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(BUILD/'intent.json')['sources'])
    assert run['boundary']['opcode']=='1A1' and run['boundary']['offset']=='2D28' and run['boundary']['slot']=='5'
    assert read(OUT/'ChecklistMetricsA/result.json')['status']=='PASS'
    return head,build,run,reject
def prepare():
    verified();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==24 and d['session']=='20261026-736'
    d['document_version']=25;d['session_status']='736Dcomponents/736UnityCactualTitleLoadslot5confirmation/preload→unchanged1A1guard;default row rejection verified on samebinary. NEW I05narrow input-binding integration DONE;native load/adoption/gameplay/readiness not accepted.'
    for row in d['requirements']:
        if row['id'] in ('I05','L02','A18','V08'):
            if 'Doc/NativeLoadCaller736.md' not in row['evidence']:row['evidence'].append('Doc/NativeLoadCaller736.md')
            if row['id']=='I05':
                row['state']='done'
                row['stages']=dict(implementation='Early sameVM/FIELD/SAVEguard binding beforeTitleinput;defaultpolicyunchanged,exactsource/fixture/mode/page/slot diagnostic exception only',component='736D107caller/owner/source/whitelistchecks plus legacy18listing/13guardPASS',integration='Actual736UnityCsamebinarydefault row5gesturedenied and explicitpinnedrow5/nativeconfirmation reachesunchanged1A1guard',gameplay='Not a resumed-gameplay claim;I01–I04/E01remain open. DONEtarget is development input-guard integration only.')
            elif row['id']=='L02':
                row['stages']['implementation']+=';736early inputguard/exactpinnedTownrow+nativeconfirmation diagnostic,1A1effect remainsrefused'
                row['stages']['integration']+=';736UnityCactualTitleLoad→slot5→two-rowconfirmation→metadata recheck/preload→1A1@2D28guard;default rowdenial independent samebinary'
            elif row['id']=='A18':
                row['stages']['integration']+=';736UnityCauthoredSAVEprelude reachespre1A1afterD3x1/D4x2/D5x42dispatches(singlewaitingD5);flags0/BGM36/progress0/step0/inputslot2observed only. Callback/helper closure/preservationnot accepted'
            else:
                row['stages']['integration']+=';736actualinitializedTitle/SAVEcaller reached1A1guard,full load/cutoff/callback restoration not executed'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared v25;generate/check before sealing.')
def seal():
    head,build,run,reject=verified();d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==25 and len(d['requirements'])==110
    assert sum(x['state']=='done' for x in d['requirements'])==32
    facts=read(OUT/'HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for fact in facts:
        p=ROOT/fact['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==fact['headerSha256']
        assert p.stat().st_size==fact['length']
    dat=read(OUT/'HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in dat)
    create(OUT/'fixture-post-player-B.json',dict(status='PASS',datHashes=len(dat),sthHeaderHashesAndLengths=len(facts),scope='331DATfullhashes and331STH54byteheader hashes/lengths stable after all owned runs;STHpixels not read.'))
    for name,names in [('ChecklistB',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewB',('NativeLoadCaller736.md',))]:
        folder=OUT/name;folder.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,folder/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save736')};create(OUT/'ReviewB/failures736.json',failures)
    budgets=[e for e in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if e['id'] in ('FB-077','FB-078','FB-079','FB-080','FB-081')];assert len(budgets)==5
    create(OUT/'ReviewB/frame-ledger-entries.json',budgets)
    summary='736D8973component/regression checks(107caller+2346thumbnail+6489metadata+18legacy+13guard)PASS. Actual736UnityCinput-onlyTitleLoad→pinnedTownslot5/nativeconfirmation/metadata/preload→unchanged1A1guard;default row rejection samebinaryPASS.'
    limits='Native1A1notexecuted;candidatefrontier12instructions/B7unchanged. A16/A17/A18/fullcallback/AE/ownerreconstruction/independent outcome/adoption/resumedgameplay/writes/2s remainopen. 110known/32scopedDONE/78outstanding/15blocked;78+1newI05-1closedI05=78. Full dependency graphunestablished. Allfive736runs7794complete/33slow/8>=33and3partialrows retained;no performanceacceptance. User709Cunchanged.'
    refs=[OUT/'HeadlessD/execution.json',OUT/'HeadlessD/intent.json',OUT/'HeadlessD/caller736/caller736.json',OUT/'HeadlessD/thumbnail735/thumbnail735.json',OUT/'HeadlessD/listing734/listing734.json',OUT/'HeadlessD/legacy-listing/save663.json',OUT/'ChecklistMetricsA/result.json',OUT/'risk.json',OUT/'fixture-post-player-B.json',OUT/'baseline-metric-finding.json',OUT/'seal-A-failure.json',OUT/'patch-failure-B.json',OUT/'finalizer-source-before-sealB.py',BUILD/'execution.json',BUILD/'preflight.json',ROOT/'Tools/Artifacts/Save735/component-result-A.json',ROOT/'Tools/Artifacts/Save733/component-result-B.json',ROOT/'Tools/Artifacts/Save730/component-result-A.json',ROOT/'Tools/Artifacts/Save709/SourceD/SAVE.BIN.numeric.json',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt']
    for name in ('CodexLoad736RejectA','CodexLoad736PlayerA','CodexLoad736PlayerB','CodexLoad736PlayerC','CodexLoad736RejectB'):
        folder=ROOT/'Tools/Artifacts/Frontend576'/name
        refs += [folder/'execution.json',folder/'intent.json',folder/'Player.log',folder/'frame-journal.tsv',OUT/(name+'-slow-frames.json')]
    refs+=sorted((OUT/'HeadlessD/guard').glob('*.json'))+sorted((OUT/'ChecklistB').iterdir())+sorted((OUT/'ReviewB').iterdir())
    manifest=OUT/'component-result-B.json'
    create(manifest,dict(status='PASS_SCOPED_INITIALIZED_TITLE_LOAD_CALLER_GUARD',scope=summary,limitations=limits,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='earlyinputguard/exactsource&fixture guardedselection/nativeconfirmation',component='8973runtime/component+3metricchecksPASS',integration='actualTitle→1A1guard and defaultrowrejection samebinary',gameplay='not accepted'),metrics=dict(known=110,scopedDone=32,outstandingStart=78,outstandingEnd=78,new=1,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';meta=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    meta['boundaries'].append(dict(id='Save736 initialized canonical Title-load caller and input-guard binding',manifest=relative,sha256=identity,scope=summary,stages=dict(native='PinnedSAVE/SBUNKIauthoredUI/prelude;actualnative loader/preservation helperclosure remainsopen',oracle='Source/fixturepins/syntheticowner rules,no originalgameplay/process oracle',managed=summary,unity='Fresh736Chiddenmutedactualcaller/defaultrowrejection,noframesorload',production='Explicit developer diagnostic only;default/user709C/shippingwrite/adoption unchanged',acceptance=limits),blockers=limits))
    meta['test_evidence'].append(dict(path=relative,sha256=identity,category='Save736 actual pre1A1caller and default input guard',scope=summary+' '+limits));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',path=relative,sha256=identity,retainedFailureEntries=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare,generate/check,seal.')
