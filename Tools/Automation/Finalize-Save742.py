"""Version and seal the fixed742 clock-origin integration;no build/game launch."""
from pathlib import Path
import hashlib,json,shutil,sys,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad742A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad742PlayerA'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/7b5d2c964cdd44f1b5f706200395127d'
SAFETY=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/740649e0a74f4241a2eca2f99fdd5294'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_FRESH_ORIGIN_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessB',BUILD):assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(folder/'intent.json')['sources'])
    assert read(OUT/'HeadlessA/origin742/origin742.json')['status']=='FAIL'
    assert read(OUT/'HeadlessA/origin742/origin742.json')['checks']==25 and len(read(OUT/'HeadlessA/origin742/origin742.json')['failures'])==14
    assert read(NATIVE/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['tests']==20
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD742_CLOCK ','CANONICAL_TITLE_LOAD739_CALLER_COHERENT ','CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(line for line in log.splitlines() if line.startswith(prefix)) for prefix in prefixes]
    assert 'originSamplesDelta=1' in markers[0] and 'originalEpochKnown=False' in markers[0]
    assert 'executed=12 opcode=B7' in markers[-1] and 'callerUnchanged=True privateOwnersRetired=True' in markers[-1]
    return head,build,markers
def prepare():
    _,_,markers=verify()
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected1A1@2D28guard after actual fresh D5origin/coherent prepared Sound/private12instruction B7refusal;no native load/adoption.'
    h['record_failure'](ROOT,dict(test='Save742 expected native load guard',build='742UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==36
    d.update(document_version=37,session_status='742fresh D5origin before sort fixes stale host-pass timing. ReproducerAfailed14/25;fixedB1016checks/freshUnityAoneorigin across42D5dispatches PASS. NEW A21narrowintegrationDONE;A16/A18/X10/B7/full load/adoption/gameplay/performance remainopen.79+1new-1closed=79.')
    for row in d['requirements']:
        if row['id']=='A21':
            row['state']='done'
            row['stages']=dict(implementation='Recorded-clock D5samples fresh existingSleepOrigin after operand read/before sort;one sample per wait;legacy synthetic-clock path unchanged',component='ReproducerA14failedconditions/25checks;fixedB27checks retainsall25plus2orderingchecks;989timing/journal/callback/cooperativeSleep/preparedSound/boundary/guardregressionsPASS',integration='Fresh742UnityAexactbinary actualTitleLoad/slot5confirmation/prelude observesonefreshorigin across42D5dispatches→coherentprivateprefix12/B7guard;callerobservationsunchanged/privateownersretired',gameplay='Not accepted;nativeoriginalepoch/fullhostpump/preservation/load/adoption/performance gates remain independently open')
        if row['id'] in ('A18','A16','R03','V08','R07','E03'):
            row['evidence'].append('Doc/NativeLoadClock742.md')
            if row['id']=='A18':
                row['stages']['implementation']+=';742freshD5timer-origin correction plus1108instruction selective nativehost/vector/sort audit;audio4000/200stages precedehost40manager andbackedge'
                row['stages']['integration']+=';742UnityAonefreshorigin across42D5reentries;fulltransitiveinput/control/vector/sort/callback/clock/audioordering remainsunverified'
            elif row['id']=='A16':row['stages']['implementation']+=';742D5origin fixed independently;no native loader-preservation certificate/clocktransfer/B7grant'
            elif row['id']=='R03':row['stages']['component']+=';74227origin checks withwrap/stalework/before-sort/order andnewjournalbyte-replay;not native saveepoch/replaymigration'
            elif row['id']=='V08':row['stages']['integration']+=';742actualpreloadorigin corrected;ordinarysavedprologue/cutoff/AE restoration stillunverified'
            elif row['id']=='R07':row['stages']['implementation']+=';742requiredD5SleepOrigin observation uses existingcodec/purpose;oldmissing-observation sequences mustnot silentlyreplayas correctednative history'
            else:row['stages']['integration']+=';742canonicalsetup37.920s/private404.147msdiagnostic,notfull loadreadiness/2sacceptance'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-origin-A.json',dict(markers=markers,privateMilliseconds=float(markers[3].split('ms=')[1].split(' ')[0]),scope='Observed current port clock/counter;originalepoch unknown.Private setup/prefix/retirement only,not full load-to-gameplay.'))
    print('Prepared v37:114known/35scopedDONE/79outstanding/15blocked;79+1new-1closed=79. Render/check before seal.')
def seal():
    head,build,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==37 and len(d['requirements'])==114 and sum(x['state']=='done' for x in d['requirements'])==35
    old={x['id']:x for x in before['requirements']};now={x['id']:x for x in d['requirements']}
    assert set(old)<=set(now) and all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] for k in old)
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),iniAndSlotPinsStable=True,scope='DAT hashes and54byteSTHheaders/lengths only,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadClock742.md',))]:
        target=OUT/folder;target.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,target/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save742')};assert len(failures)==5
    create(OUT/'ReviewA/failures742.json',failures)
    budget=[x for x in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if x['title'].startswith('Save742')];assert budget
    create(OUT/'ReviewA/frame-ledger-entries.json',budget)
    tests=[('origin742','origin742/origin742.json'),('timed553','timed553/result.json'),('journal','timingRegression/host-clock-journal-tests.json'),('nativeWait','timingRegression/recorded-native-wait-tests.json'),('nativeCallback','timingRegression/recorded-native-callback-tests.json'),('shortSleep','timingRegression/cooperative-short-sleep-tests.json'),('timedCallback','timingRegression/timed-callback-contract.json'),('preparedSound','prepared740/prepared-sound740.json'),('boundary','boundary737/boundary737.json')]
    checks={k:read(OUT/'HeadlessB'/name)['checks'] for k,name in tests};checks['guards']=13;assert sum(checks.values())==1016
    summary='742fresh recorded-clock D5origin before sort fixes stale host-pass wait timing. ReproducerA14failedconditions/25checks retained;fixedB1016checks including27originchecksPASS. Fresh742UnityAexactbinary actualTitleLoadprelude samplesoneorigin across42D5dispatches→coherentprivateprefix12/B7guard;observedcallerunchanged/privateownersretired. Native20safetychecks/5functions1108instruction selective audit;all4ownedprocessesretired.'
    limits='NEW A21DONE only narrowclock-originintegration. A16/A18/X10/transitiveinput/sort/vector/callback/alias/CRT/clockdomain/nativepreservation,B7/AE/fullcallback/outcome/adoption/gameplay/writes/2s/frameacceptance remainopen. Checklistv37all114known/35scopedDONE/79outstanding/15blocked;79+1new-1closed=79;allprior113IDs/stagesretained,graphunestablished. Setup37.920s/private404.147msnotfullload;FB0865slowrows/2>=33unaccepted. User709Cunchanged.'
    refs=[OUT/'checklist-before.json',OUT/'risk.json',OUT/'native-operation-review-A.json',OUT/'native-review-A.json',OUT/'native-clock-import-A.json',OUT/'preload-callbacks-A.json',OUT/'preload-callbacks-B.json',OUT/'actual-origin-A.json',OUT/'fixture-post-player-A.json',OUT/'publication-path-failure.json',OUT/'numeric-output-scope-failure.json',OUT/'HeadlessA/execution.json',OUT/'HeadlessA/intent.json',OUT/'HeadlessA/origin742/origin742.json',OUT/'HeadlessA/origin742.stderr.log',OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',OUT/'CodexLoad742PlayerA-slow-frames.json',NATIVE/'result.json',NATIVE/'manifest.json',SAFETY/'result.json',ROOT/'Tools/Artifacts/Save741/component-result-A.json',ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json']
    refs+=sorted((NATIVE/'exports').iterdir())+sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())+[OUT/'HeadlessB'/name for _,name in tests]
    assert all(p.is_file() for p in refs)
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_FRESH_TIMED_ORIGIN',scope=summary,limitations=limits,checks=checks,nativeSafetyChecks=20,nativeInstructions=1108,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='Fresh D5clock sample before sort;legacy syntheticclock unchanged',component='1016checks/27neworigin;pre-fix reproduction retained',integration='Actual742UnityATitleLoadprelude oneorigin42D5reentries/privateprefix/retirement',gameplay='not accepted'),metrics=dict(known=114,scopedDone=35,outstandingStart=79,outstandingEnd=79,new=1,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    m['boundaries'].append(dict(id='Save742 fresh timed-control origin',manifest=relative,sha256=identity,scope=summary,stages=dict(native='PinnedD5restart/timeGetTime contract;1108instruction selective host/control audit,transitiveclosureunfinished',oracle='Before/after clock/wait/journal behavior and native ordering,not original saveepoch/gameplayoracle',managed=summary,unity='Fresh742exactbinary hiddenmutedactualpreloadorigin/privateprefix,noframeexports',production='Development diagnostic;user709C/adoption/shipping unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save742 fresh D5origin integration',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal.')
