"""Seal744D5input integration;preserve all previous requirement/proof scopes."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save744'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad744A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad744PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessB/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_INPUT_FLUSH_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessB',BUILD):assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(folder/'intent.json')['sources'])
    old=read(OUT/'HeadlessA/input744/input744.json');new=read(OUT/'HeadlessB/input744/input744.json')
    assert old['checks']==new['checks']==65 and len(old['failures'])==34 and new['status']=='PASS'
    assert sha(OUT/'HeadlessA/Sources/Tools/Probes/CombatBoundaryProbe/TimedInput744Tests.cs')==sha(ROOT/'Tools/Probes/CombatBoundaryProbe/TimedInput744Tests.cs')
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD744_INPUT ','CANONICAL_TITLE_LOAD742_CLOCK ','CANONICAL_TITLE_LOAD739_CALLER_COHERENT ','CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(line for line in log.splitlines() if line.startswith(prefix)) for prefix in prefixes]
    assert 'flushes=1 pending=0 inputSlot=2' in markers[0] and 'originSamplesDelta=1' in markers[1]
    assert 'executed=12 opcode=B7' in markers[-1] and 'callerUnchanged=True privateOwnersRetired=True' in markers[-1]
    return head,build,player,markers
def prepare():
    _,_,_,markers=verify()
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected1A1@2D28guard after actualD5inputflush/freshorigin/coherent Sound/private12instructionB7refusal;no native load/adoption.'
    h['record_failure'](ROOT,dict(test='Save744 expected native load guard',build='744UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==40
    d.update(document_version=41,session_status='744native-inputD5flush omission reproduced34failedconditions/65checks;fixedB1081checks/freshUnityAoneflush across42D5reentries PASS. NEW I06narrowintegrationDONE;allparent/load/adoption/gameplaygates retained.79+1new-1closed=79.')
    for row in d['requirements']:
        if row['id']=='I06':
            row['state']='done';row['stages']=dict(implementation='Existing canonicalFlushNativeInput invoked for cursor0/new wait when native inputhost attached,before operand/clock/sort;oneflush acrosspolls;clock-only compatibility unchanged',component='Same65checks pre-fixA34failedconditions→fixedB65PASS,plus1016origin/timing/journal/preparedSound/boundary/guardregressions;badoperand/emptylist/deviceenable/swap/release/oneeventsuppression/byte replay covered',integration='Fresh744UnityAexactbinary actual TitleLoad/slot5confirmation/prelude reportsoneflush across42D5dispatches,pending0/inputslot2,onefreshorigin→privateprefix12/B7guard;caller observationsunchanged/privateownersretired',gameplay='Not accepted;full native input/controller clock/cancel/host/sort/preservation/load/adoption/gameplay gates separate')
        if row['id'] in ('A18','A16','I01','I02','R03','R07','V08','E03'):
            row['evidence'].append('Doc/NativeTimedInput744.md')
            if row['id']=='A18':
                row['stages']['implementation']+=';744missing initialD5inputflush corrected through existingcanonical owner;sorthelpers/tie/alias/error/callback/hostpump closure stillopen'
                row['stages']['integration']+=';744freshUnityoneinputflush/pending0across42D5dispatches;not full nativeinput or audio preservation'
            elif row['id']=='A16':row['stages']['implementation']+=';744D5inputflush fixed independently;no nativepreservation/callerclocktransfer/B7grant'
            elif row['id'] in ('I01','I02'):row['stages']['implementation']+=';744D5entryflush ordered;465DC0controller0may sampletimeGetTime/poll using5C939C/5C93A0globals/latches;full physical/controller nativeclock/order remains explicit dependency revealedbyA18/I06'
            elif row['id']=='R03':row['stages']['component']+=';744same65D5inputconditions include serializedjournal/replaywithout physicalinput;not nativecontrollerclock/originalepoch proof'
            elif row['id']=='R07':row['stages']['implementation']+=';744nativeinputD5recordings mustcontain existing consuming/rawheld/suppression observations;no codec change or silent normalization of oldmissing-flush recordings'
            elif row['id']=='V08':row['stages']['integration']+=';744actual authoredprelude inputflush fixed;ordinarysavedscript/cutoff/AE restoration remainsunverified'
            else:row['stages']['integration']+=';744player timing retained in scoped artifacts;not full loadreadiness/2sacceptance'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-input-A.json',dict(markers=markers,privateMilliseconds=float(markers[4].split('ms=')[1].split(' ')[0]),scope='Observed scoped canonical input/clock and privateprefix/retirement only;not native preservation/full load-to-gameplay.'))
    print('Preparedv41:115known/36scopedDONE/79outstanding/15blocked;79+1new-1closed=79. Render/check beforeseal.')
def seal():
    head,build,player,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==41 and len(d['requirements'])==115 and sum(x['state']=='done' for x in d['requirements'])==36
    old={x['id']:x for x in before['requirements']};now={x['id']:x for x in d['requirements']}
    assert set(now)-set(old)=={'I06'} and all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) for k in old)
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),iniAndSlotPinsStable=True,scope='DAT hashes and54byteSTHheaders/lengths only,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeTimedInput744.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save744')}
    create(OUT/'ReviewA/failures744.json',failures)
    budget=[x for x in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if x['title'].startswith('Save744')];assert budget
    create(OUT/'ReviewA/frame-ledger-entries.json',budget)
    tests=[('input744','input744/input744.json'),('origin742','origin742/origin742.json'),('timed553','timed553/result.json'),('journal','timingRegression/host-clock-journal-tests.json'),('nativeWait','timingRegression/recorded-native-wait-tests.json'),('nativeCallback','timingRegression/recorded-native-callback-tests.json'),('shortSleep','timingRegression/cooperative-short-sleep-tests.json'),('timedCallback','timingRegression/timed-callback-contract.json'),('preparedSound','prepared740/prepared-sound740.json'),('boundary','boundary737/boundary737.json')]
    checks={k:read(OUT/'HeadlessB'/name)['checks'] for k,name in tests};checks['guards']=13;assert sum(checks.values())==1081
    summary='744native-inputD5initialization now reuses canonical inputflush before operand/timer/sort,once perwait. PrefixtestA34failedconditions/65checks retained;fixedB1081checks including65D5inputchecksPASS. Fresh744UnityAexactbinary actualTitleLoadprelude oneflush/pending0across42D5dispatches→coherentprivateprefix12/B7guard;observedcallerunchanged/privateownersretired.'
    limits='NEW I06DONE only narrowinputinitializationintegration. A18/I01/I02/R03/A16/fullcontrollerclock/hostcancel/sort/callback/preservation/B7/AE/outcome/adoption/gameplay/writes/2s/frameacceptance remainopen. Checklistv41all115known/36scopedDONE/79outstanding/15blocked;79+1new-1closed=79;allprior114IDs/stagesretained,graphunestablished. No shippingactivation/user709Cchange;no native original execution.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    refs += [OUT/'HeadlessA/execution.json',OUT/'HeadlessA/input744/input744.json',OUT/'HeadlessA/input744.stderr.log',OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json']+[OUT/'HeadlessB'/name for _,name in tests]
    assert all(p.is_file() for p in refs)
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_TIMED_INPUT',scope=summary,limitations=limits,checks=checks,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='Canonical native-inputD5flush via existing owner;clock-only compatibility unchanged',component='1081checks/65newD5checks;pre-fix reproduction retained',integration='Fresh744UnityAoneflush across42D5dispatches/privateprefix/retirement',gameplay='not accepted'),metrics=dict(known=115,scopedDone=36,outstandingStart=79,outstandingEnd=79,new=1,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save744 native timed-wait input flush',manifest=relative,sha256=identity,scope=summary,stages=dict(native='425FC0/4661C0/465C00direct ordering;fullcontroller/sort/hostpreservationclosureunverified',oracle='Native ordering plus before/after actualVM input/byte replay;not resumedgameplayoracle',managed=summary,unity='Fresh744exactbinary hiddenmutedactualprelude/inputflush/privateprefix,noframeexports',production='Development diagnostic;user709C/adoption/shipping unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save744 native D5input integration',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
