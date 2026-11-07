"""Retain receiver evidence, complete checklist and unchanged-runtime proof."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    assert read(OUT/'CoverageA/result.json')['checks']==21 and read(OUT/'ReaderClockA/result.json')['properties']==3
    for stage in ('Tools/Artifacts/Save746/HeadlessB','Tools/Artifacts/Frontend576/CodexLoad746A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    head=read(ROOT/'Tools/Artifacts/Save746/HeadlessB/execution.json');build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/execution.json')
    assert sha(ROOT/'Tools/Artifacts/Save746/HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    n=read(OUT/'native-review-A.json');assert n['instructions']==1194 and n['ownedProcessesRetired']==8
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in n['functions'])
    return head,build
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==50
    d.update(document_version=51,session_status='749fullcallback683rowsreplaceslegacy500rowtail;11functions1194instructions/40safetychecks+21coveragechecks+3clockpropertiesPASS. NEW R08source-readerclockowner unfinished.79+1new-0closed=80outstanding;all117priorIDsretained.')
    for row in d['requirements']:
        if row['id'] in ('A16','F02','X10','U04','R03','V07','V08'):
            row['evidence'].append('Doc/NativeLoadCleanup749.md')
            row['stages']['implementation']+=';749complete683rowcallback closeslegacy500rownumericfalloff;temporarydestructor/contextcleanup/resource/locale directeffects reviewed,not transitivepreservation.431090reader410to40CthenfreshquantizedtimeGetTime408 exposes NEW R08;canonical owner/recording/consumers unbound. Transportassociation corrected toF02,F01inventoryunchanged'
            row['stages']['component']+=';74921listingcoveragechecks+3readerclockquantizationproperties/8589936bucketendpoints+40native safetychecks;twofreshjobs11functions1194instructions/all8ownedprocessesretired. No newUnity/gameplay acceptance'
    f01=next(r for r in d['requirements'] if r['id']=='F01');f01['stages']['component']+=';749clarification:F01isimmutablecorpusinventory. Historical747/748parserannotations retained as context only;transportproof belongsF02,with no inventoryacceptance change'
    d['requirements'].append(dict(id='R08',group='runtime ownership',state='unfinished',requirement='Bind native source-reader completion bookkeeping and fresh clock observation in saved-source entry:reader410to40C,then timeGetTime-derived seconds408;preserve canonical owner,recording/persistence/order and knownness without borrowing BGM or timed-manager state.',target_level='integration',stages=dict(implementation='749431090native12instruction/PEimport/store-order/quantization evidence;no canonicalreader owner/raw410producer/408consumer/clockpurpose/persistence binding',component='3arithmetic/provenanceproperties across8589936quotientbucketendpoints establish fulluintquantization;not liveclock/nativeepoch/ownersemantics or full x86proof',integration='not verified;native40F0C0source-entry bookkeeping mustjoin canonicalreader/clock and replay before savedprologue/AE acceptance',gameplay='not accepted'),evidence=['Doc/NativeLoadCleanup749.md'],introduced_session='20261026-749',revealed_by=['R03','V07','V08','A16'],blocking_dependencies=[]))
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Preparedv51:118known/38scopedDONE/80outstanding/15blocked;1new/0closed.')
def seal():
    head,build=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==51
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(now)-set(old)=={'R08'} and set(old)<=set(now)
    assert all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) and old[k]['blocking_dependencies']==now[k]['blocking_dependencies'] for k in old)
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadCleanup749.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save749')};create(OUT/'ReviewA/failures749.json',failures)
    create(OUT/'unchanged-runtime-A.json',dict(status='PASS_PINS_UNCHANGED',headless746Assembly=head['assemblySha256'],unity746Assembly=build['assemblySha256'],scope='No new runtime build/test or frame measurement;existing746proof only within originalguardedscope.'))
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())+[OUT/'CoverageA/result.json',OUT/'ReaderClockA/result.json']
    refs += [ROOT/r['path'] for r in read(OUT/'native-review-A.json')['functions']]
    for ident in ('25f513e2b6af466aad81eb34c7deebd6','9d48e6d19bc446849ccdb7e83feb78c4','234a6adbb6c749f9b3f52ff192f3d711','7798b1f1c6d54f8b80d765d546be5b1f'):refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    refs += [ROOT/p for p in ('Tools/Automation/NativeFunctionCoverage749.py','Tools/Automation/Test-NativeFunctionCoverage749.py','Tools/Automation/Test-NativeReaderClock749.py','Tools/Automation/Review-Save749.py','Tools/Artifacts/Save746/component-result-A.json')]
    summary='749twofreshnativejobs11functions1194instructions/40safetychecksPASS/all8ownedprocessesretired. Full683rowcallbackreplaceslegacy500rownumericcap;21coveragechecksdetectfalloff andfreshcompletecallbackhasnone. Temporarydestructor/contextcleanup/resource/locale effects narrowed;3readerclockproperties provefloor(uinttick/1000). NEW R08source-readerowner/recordingunfinished;F01inventory/F02transport associationcorrected. No runtimechange;746source/binarypinsunchanged.'
    limits='A16nativepreservation/callerbinding/B7/AE/load/adoption/gameplay/writes/performance remainunproved. Fullcallbacklistingcoverage isnottransitiveeffect/CRT/alias/errorproof. Reader410producer/408consumers/owner/recording/knownness needR08integration. Checklistv51retainsall117priorIDs/stages/parents/blockers+NEW R08:118known/38scopedDONE/80outstanding/15blocked;79+1new-0closed=80;graphunestablished. No newUnity/frameperformance sample;previousFB089gateopen,user709Cunchanged.'
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_NATIVE_CALLBACK_AUDIT',scope=summary,limitations=limits,checks=dict(coverage=21,readerClockProperties=3,nativeSafety=40),nativeInstructions=1194,verification=dict(implementation='Listingcoverage/readerclock verification tooling only;runtime unchanged',component='21coveragechecks/3clockproperties/40safetychecks,11functions1194instructions/directreceiverreview',integration='Unchanged746frozenproof retained only;no new actualload integration',gameplay='not accepted'),metrics=dict(known=118,scopedDone=38,outstandingStart=79,outstandingEnd=80,new=1,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    rel=p.relative_to(ROOT).as_posix();identity=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save749 native callback cleanup/clock audit',manifest=rel,sha256=identity,scope=summary,stages=dict(native='1194instruction directreceiver review;transitivegraphopen',oracle='Pinnedcompletecallback/listingtail checks and source-reader arithmetic;not originalprocesstrace',managed='No runtimechange;coverage/clockverificationtoolimplemented',unity='Not rerun;746source/binarypinsunchanged',production='User709C/shipping/adoptionunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save749 native callback audit',scope=summary+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
