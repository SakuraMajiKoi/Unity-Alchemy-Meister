"""Version and seal scoped745manager integration;retain unfinished sort discovery."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save745'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad745A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad745PlayerA'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/8943c7b2c5a14ee98626f989a4937406';SAFETY=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/97982af1914d41cdac9d81c94249fafa'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_MANAGER_INPUT_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessB',BUILD):assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(folder/'intent.json')['sources'])
    assert len(read(OUT/'HeadlessA/manager745/manager745.json')['failures'])==21 and read(OUT/'HeadlessB/manager745/manager745.json')['checks']==40
    assert read(SAFETY/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['tests']==20
    native=read(NATIVE/'result.json');assert native['status']=='PASS' and native['process']['active_processes_after']==0
    for r in native['acceptance']['functions']:assert sha(NATIVE/'exports'/('function-'+r['address']+'.txt'))==r['disassembly_sha256']
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD745_MANAGER ','CANONICAL_TITLE_LOAD744_INPUT ','CANONICAL_TITLE_LOAD742_CLOCK ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(s for s in log.splitlines() if s.startswith(prefix)) for prefix in prefixes]
    assert 'polls=41 cursor=41 pending=0' in markers[0] and 'flushes=1 pending=0' in markers[1] and 'originSamplesDelta=1' in markers[2]
    assert 'executed=12 opcode=B7' in markers[-1] and 'callerUnchanged=True privateOwnersRetired=True' in markers[-1]
    return head,build,markers
def prepare():
    _,_,markers=verify();h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected1A1@2D28guard after41nativeinput/freshelapsedmanagerpolls,oneinitialflush,coherentprivateprefix12/B7refusal;no native load/adoption.'
    h['record_failure'](ROOT,dict(test='Save745 expected native load guard',build='745UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==42
    d.update(document_version=43,session_status='745nativeinput timedmanager consume/clear/freshelapsed/cancel-return order fixed:21/40prefail→1121fixedchecks/freshUnityA41pollsPASS. NEW I07narrowintegrationDONE;NEW V12secondsortkeyunfinished.79+2new-1closed=80;allprior115rowsretained.')
    for row in d['requirements']:
        if row['id']=='I07':
            row['state']='done';row['stages']=dict(implementation='Attached nativeinput wait consumes and clears actionmask before fresh existingManagerclock sample;cancel clears40/redirects before required sleep/callback;duecallback returns to cancelPC. Clock-only compatibility unchanged',component='Same40checks pre-fixA21failedconditions→fixedB40PASS,plus1081regressions;uintwrap/poll-order/absentcancel/farandshortcancel/overdue/oversleep/absentcallback/callbackreturn/serializedreplay covered',integration='Fresh745UnityAexactbinary actualTitleLoad/slot5prelude non-cancel route reports41input/freshelapsedpolls/cursor41across42D5dispatches,oneinitialflush/pending0→privateprefix12/B7guard;cancel variants component-tested,not actual authored gameplay acceptance',gameplay='Not accepted;full host/input/controller clock/sort/caller preservation/load/adoption/gameplay gates remain separate')
        if row['id'] in ('A18','I01','I02','R03','R07','V08','A16'):
            row['evidence'].append('Doc/NativeTimedManager745.md')
            if row['id']=='A18':
                row['stages']['implementation']+=';745per-poll input/freshelapsed/cancel-return correction;615native sortinstructions expose signedsecondkey NEW V12and remaining4244C0/418F30/tie/alias/error edges'
                row['stages']['integration']+=';745actualnoncancelTitleprelude41input/elapsedpolls,oneinitialflush→B7guard;fullhost/callerpreservation and general sort remainunverified'
            elif row['id']=='A16':row['stages']['implementation']+=';745nativeinput poll ordering corrected without native caller preservation/binding or B7permit'
            elif row['id']=='R07':row['stages']['implementation']+=';745nativeinput recordings require consuming-action then freshManagerobservations per timedpoll;existingcodec/purpose retained,oldmissing-observation histories cannot silentlynormalize'
            elif row['id']=='R03':row['stages']['component']+=';74540poll/cancel/uintwrap/journalchecks;fresh elapsed after input,not originalepoch/nativephysicalcontroller timing proof'
            elif row['id']=='V08':row['stages']['integration']+=';745actualprelude orderedpolls;fullsavedprologue/cutoff/AE restoration stillunverified'
            else:row['stages']['implementation']+=';745timedmanager consumes/clears per poll before clock/cancel dispatch;physical/controller clock and completehost/error/context ownership stillopen'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-manager-A.json',dict(markers=markers,privateMilliseconds=float(markers[3].split('ms=')[1].split(' ')[0]),scope='Actual current non-cancel prelude and privateprefix/retirement only;not full load/gameplay/native preservation.'))
    print('Preparedv43:117known/37scopedDONE/80outstanding/15blocked;79+2new-1closed=80.')
def seal():
    head,build,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==43 and len(d['requirements'])==117 and sum(r['state']=='done' for r in d['requirements'])==37
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']}
    assert set(now)-set(old)=={'I07','V12'} and now['V12']['state']=='unfinished'
    assert all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) for k in old)
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Immutable DATfull hashes/STH54byteheaders+lengths/INI+slotpins,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeTimedManager745.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save745')};create(OUT/'ReviewA/failures745.json',failures)
    budget=[r for r in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if r['title'].startswith('Save745')];assert budget;create(OUT/'ReviewA/frame-ledger-entries.json',budget)
    tests=[('manager745','manager745/manager745.json'),('input744','input744/input744.json'),('origin742','origin742/origin742.json'),('timed553','timed553/result.json'),('journal','timingRegression/host-clock-journal-tests.json'),('nativeWait','timingRegression/recorded-native-wait-tests.json'),('nativeCallback','timingRegression/recorded-native-callback-tests.json'),('shortSleep','timingRegression/cooperative-short-sleep-tests.json'),('timedCallback','timingRegression/timed-callback-contract.json'),('preparedSound','prepared740/prepared-sound740.json'),('boundary','boundary737/boundary737.json')]
    checks={k:read(OUT/'HeadlessB'/name)['checks'] for k,name in tests};checks['guards']=13;assert sum(checks.values())==1121
    summary='745nativeinput timedmanager now consumes/clears actions before fresh elapsed,installs cancel before required sleep/duecallback,and pushescancelPCasreturn. ReproducerA21failedconditions/40checks retained;fixedB1121checks/40newPASS. Fresh745UnityAexactbinary actualTitleLoadprelude41polls/cursor41across42D5dispatches,oneflush→coherentprivateprefix12/B7guard;observedcallerunchanged/privateownersretired.20native safetychecks/four sortfunctions615instructions/all4ownedprocessesretired.'
    limits='I07DONE narrowintegration:actualUnitynoncancelroutepluscomponentcancelvariants;no resumedgameplay/nativepreservation claim. NEW V12signedsecondarysortkeyunfinished;4244C0/418F30/equal-key algorithm/alias/error closure remains. A18/A16/fullhost/controllerclock/callerbinding/B7/AE/outcome/adoption/gameplay/writes/2s/frameacceptance open. Checklistv43all117known/37scopedDONE/80outstanding/15blocked;79+2new-1closed=80;allprior115IDs/stagesretained,graphunestablished. User709Cunchanged.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    refs+=[OUT/'HeadlessA/execution.json',OUT/'HeadlessA/manager745/manager745.json',OUT/'HeadlessA/manager745.stderr.log',OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',NATIVE/'result.json',NATIVE/'manifest.json',SAFETY/'result.json']+[OUT/'HeadlessB'/name for _,name in tests]+list((NATIVE/'exports').iterdir())
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_TIMED_MANAGER',scope=summary,limitations=limits,checks=checks,nativeSafetyChecks=20,nativeInstructions=615,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='Nativeinput poll/fresh elapsed/cancel-return ordering',component='1121checks/40new plus20native safetychecks',integration='Actual745UnityA41polls/oneflush/noncancelprelude/privateprefix/retirement;cancelcomponent-only',gameplay='not accepted'),metrics=dict(known=117,scopedDone=37,outstandingStart=79,outstandingEnd=80,new=2,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save745 native timed-manager ordering',manifest=relative,sha256=identity,scope=summary,stages=dict(native='4085D0input/cancel/elapsed/callback ordering;615sortinstructions criticalreview/generalclosureunfinished',oracle='Nativeordering and before/after VM/serializedreplay;not native gameplayoracle',managed=summary,unity='Fresh745actualnoncancelprelude41polls/privateprefix;nocapture',production='Development diagnostic;user709C/shipping/adoption unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save745 timedmanager integration',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
