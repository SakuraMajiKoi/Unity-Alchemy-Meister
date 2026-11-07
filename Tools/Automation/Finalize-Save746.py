"""Version and seal normal timed-row sorting; retain independent restoration gates."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save746'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad746PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_NATIVE_SORT_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessB',BUILD):assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(folder/'intent.json')['sources'])
    review=read(OUT/'native-review-A.json');assert len(review['functions'])==9 and review['instructions']==1025
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in review['functions'])
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD746_SORT ','CANONICAL_TITLE_LOAD745_MANAGER ','CANONICAL_TITLE_LOAD744_INPUT ','CANONICAL_TITLE_LOAD742_CLOCK ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(s for s in log.splitlines() if s.startswith(prefix)) for prefix in prefixes]
    assert 'sorts=1 rows=42 profile=nativeInput' in markers[0] and 'polls=41 cursor=41 pending=0' in markers[1]
    assert 'flushes=1 pending=0' in markers[2] and 'originSamplesDelta=1' in markers[3]
    assert 'executed=12 opcode=B7' in markers[-1] and 'callerUnchanged=True privateOwnersRetired=True' in markers[-1]
    return head,build,markers
def prepare():
    _,_,markers=verify();h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected1A1@2D28guard after one native42row sort/41managerpolls/oneflush;privateprefix12/B7refusal retained;no native load/adoption.'
    h['record_failure'](ROOT,dict(test='Save746 expected native load guard',build='746UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    p=OUT/'tooling-failure-3.json';raw='Get-Content Tools/Automation/Generate-ProjectProgress.py: path does not exist; guessed filename instead of rg discovery.'
    create(p,dict(diagnostic=raw,correction='rg --files located Update-ProjectProgress.py;failed lookup not repeated;no runtime impact.'))
    h['record_failure'](ROOT,dict(test='Save746 documentation path lookup 3',build='746tooling',subsystem='workflow',classification='Avoidable tooling path error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==44
    d.update(document_version=45,session_status='746normal owned timed-row sorting verified:211sortchecks+1121regressions;freshUnity once/42rows. V12scopedintegrationDONE;80+0new-1closed=79outstanding;all117known IDs retained. Full dependency graph/gameplay unestablished.')
    for row in d['requirements']:
        if row['id']=='V12':
            row['state']='done';row['stages']=dict(implementation='Native-input D5 uses signed timestamp/second comparison and recovered16byte-row insertion/median/partition/heap algorithm;clock-only compatibility remains separate. Valid owned rows only;invalidextent/pointer/allocation errors remain X08/A18',component='211checks/116cases on frozen746HeadlessB plus1121regressions PASS;49/142pre-fix failures retained. Nine-function1025instruction static call/branch closure;native branch-derived equal-key goldens,independent LINQ unique-key oracle;random duplicate-key cases verify order/permutation only',integration='Fresh746UnityA exact guarded TitleLoad/slot5prelude uses one native sort over42strictly increasing rows;41managerpolls/oneflush→privateprefix12/B7guard. Secondary/tie/heap edge cases component-only',gameplay='Not accepted;no native original-process differential,malformed-pointer/error parity,fullhost/callerpreservation/B7/AE/adoption/resumedplay/performance/writes grant')
            row['evidence'].append('Doc/NativeTimedSort746.md')
        elif row['id'] in ('A18','V08','R03','A16'):
            row['evidence'].append('Doc/NativeTimedSort746.md')
            row['stages']['implementation']+=';746normal owned timed-row algorithm recovered through nine functions;V12 scoped closure does not close vector allocation/alias/error/host/input/nativeclock or caller-preservation requirements'
            row['stages']['integration']+=';746actualTitleprelude one42row native sort;ties/heap component-only;B7/load/adoption stillguarded'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-sort-A.json',dict(markers=markers,privateMilliseconds=float(markers[4].split('ms=')[1].split(' ')[0]),scope='Actual42strictrow prelude/privateprefix/retirement only,not full load/nativepreservation/gameplay.'))
    print('Preparedv45:117known/38scopedDONE/79outstanding/15blocked;80+0new-1closed=79.')
def seal():
    head,build,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==45 and len(d['requirements'])==117 and sum(r['state']=='done' for r in d['requirements'])==38
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(now)==set(old)
    assert all((k=='V12' and old[k]['state']=='unfinished' and now[k]['state']=='done' or old[k]['state']==now[k]['state']) and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) for k in old)
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Immutable DATfull hashes/STH54byteheaders+lengths/INI+slotpins,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeTimedSort746.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save746')};create(OUT/'ReviewA/failures746.json',failures)
    budget=[r for r in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if r['title'].startswith('Save746')];assert budget;create(OUT/'ReviewA/frame-ledger-entries.json',budget)
    tests=[('sort746','sort746/sort746.json'),('manager745','manager745/manager745.json'),('input744','input744/input744.json'),('origin742','origin742/origin742.json'),('timed553','timed553/result.json'),('journal','timingRegression/host-clock-journal-tests.json'),('nativeWait','timingRegression/recorded-native-wait-tests.json'),('nativeCallback','timingRegression/recorded-native-callback-tests.json'),('shortSleep','timingRegression/cooperative-short-sleep-tests.json'),('timedCallback','timingRegression/timed-callback-contract.json'),('preparedSound','prepared740/prepared-sound740.json'),('boundary','boundary737/boundary737.json')]
    checks={k:read(OUT/'HeadlessB'/name)['checks'] for k,name in tests};checks['guards']=13;assert sum(checks.values())==1332
    summary='746native-input D5normal owned-row sorting now matches signed timestamp/second and recovered insertion/median/partition/heap row movement.211sortchecks/116cases+1121regressionsPASS;49/142prefailretained. Fresh746UnityAexactbinary actualTitleprelude one42row sort/41managerpolls/oneflush→coherentprivateprefix12/B7guard;callerobservationsunchanged/privateownersretired.40native safetychecks/four newfunctions316instructions/eightownedprocessesretired;nine-functionnormal sortfamily1025instructions reviewed.'
    limits='V12DONE narrow normal-owned-row integration:actualUnitystrict timestamps;secondary/tie/heap cases component-only,static nativegoldens and independent unique-key ordering oracle,not original-process differential. Malformedextent/pointer/allocation/alias/error/wholehost/nativeclock/controller/caller audio-timer preservation/B7/AE/outcome/adoption/gameplay/writes/2s/frameacceptance remainopen. Checklistv45all117known/38scopedDONE/79outstanding/15blocked;80+0new-1closed=79;all117priorIDs/stages/discoveryparentsretained,graphunestablished. User709Cunchanged.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    refs+=[OUT/'HeadlessA/execution.json',OUT/'HeadlessA/sort746/sort746.json',OUT/'HeadlessA/sort746.stderr.log',OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv']+[OUT/'HeadlessB'/name for _,name in tests]
    for ident in ('f56aa48c92c847d285d1bd8f2865a9d8','f11a85f2907b49949d5e3482a54aae15','9f826bdb3e6d4195bb575d8ec28444d9','3c24e0c67b0b45b08d41a34a2c6f0cab'):refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    refs += [ROOT/r['path'] for r in read(OUT/'native-review-A.json')['functions']]
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_NATIVE_TIMED_SORT',scope=summary,limitations=limits,checks=checks,nativeSafetyChecks=40,nativeInstructions=1025,newNativeInstructions=316,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='Normal native-input timed-row algorithm',component='1332checks/211sort plus40native safetychecks;static nativegoldens/independentunique-key oracle',integration='Fresh746actualTitle42row once/privateprefix/retirement;ties/heap component-only',gameplay='not accepted'),metrics=dict(known=117,scopedDone=38,outstandingStart=80,outstandingEnd=79,new=0,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save746 normal native timed sort',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Nine-function1025instruction normal owned-row call/branch review;not malformed/nativeexecution proof',oracle='Native branch-derived equal-key goldens/independent LINQ unique-key ordering;randomduplicates order/permutation only',managed=summary,unity='Fresh746actual42row sort/noncancelprelude/privateprefix;nocapture',production='Developmentdiagnostic;user709C/shipping/adoption unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save746 normal timed sort integration',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
