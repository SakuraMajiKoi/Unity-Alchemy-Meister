"""Version and seal741 native evidence without changing runtime acceptance."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
ATTEMPTS=['4e215b181c5a4c6dab7116b1c7e65f01','be4c0d5dd784445c84d6f9e3e831a10c']
SAFETY=['6c321312e0fb49529468d92067bf45cd','a439c1c46f414b44bc81a6ce962423c6']
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    assert read(OUT/'pe-parser-tests-A.json')['checks']==19
    assert read(OUT/'native-review-A.json')['finalDistinctFunctionInstructions']==754
    for nonce in ATTEMPTS:
        p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/nonce
        r=read(p/'result.json');assert r['status']=='PASS' and r['process']['active_processes_after']==0 and r['process']['total_owned_processes']==4
        m=read(p/'manifest.json')
        for name,pin in m['source_sha256'].items():assert sha(ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'/name)==pin
    for nonce in SAFETY:
        r=read(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/nonce/'result.json');assert r['status']=='PASS' and r['tests']==20
    for folder in (ROOT/'Tools/Artifacts/Save740/HeadlessA',ROOT/'Tools/Artifacts/Frontend576/CodexLoad740A'):
        assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(folder/'intent.json')['sources'])
    assert sha(ROOT/'Original Translated Game/age.exe')=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==34
    d.update(document_version=35,session_status='741fixed PE/import/surface ABI/destructor/error-case evidence:59tool checks,two native jobs,754final instructions/8functions. X10/A16/A18clock/helper closure remain unfinished;no runtime change or gate promotion.79+0new-0closed=79.')
    notes={
        'X10':'741pinnedReadFile/wsprintf/LocalFree/Sleep imports,surface3Lock/Unlock receiverABI,403A70→403A60→403680destructor and43renderer-errorcase targets;remaining55B5EBfree,55CBB8/55DFC2CPUtails,copytables,aliases/otherformats/errorcallbacks explicit',
        'A16':'741narrows native imagehelper effects;Sleep0allows elapsed wall time,no native preservation/clock transfer certificate or B7admission',
        'A18':'741Sleep0image-loader observation is separate from still-unverified authored pre-loadD3/D4/D5/host40pump contract',
        'R03':'741nativeSleep0not a frozen-time guarantee;existing rawtimerOrigin0observation cannot supply native clock domain/epoch',
        'R07':'741renderer formatter globals5C91F0/5C9208 explicitly named as scratch owners,not gameplay restore or complete alias proof',
        'U04':'741unlisted CRTfree/CPUtails/copytables and separate476650error callback retained;complete native graph still not established'}
    for row in d['requirements']:
        if row['id'] in notes:
            row['evidence'].append('Doc/NativeLoadEffects741.md')
            row['stages']['implementation']+=';'+notes[row['id']]
            if row['id']=='X10':row['stages']['component']+=';74159tool checks and fixed PE/ABI/case-linkage evidence;no new live runtime/gameplay verification'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    print('Prepared v35;all113IDs/stages retained;79outstanding/0new/0closed. Render/check before seal.')
def seal():
    verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==35 and len(d['requirements'])==113
    old={x['id']:x for x in before['requirements']};now={x['id']:x for x in d['requirements']}
    assert set(old)==set(now) and all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] for k in old)
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadEffects741.md',))]:
        target=OUT/folder;target.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,target/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save741')};assert len(failures)==4
    create(OUT/'ReviewA/failures741.json',failures)
    refs=[OUT/'checklist-before.json',OUT/'native-operation-review-A.json',OUT/'native-operation-review-B.json',OUT/'native-fixed-pe-B.json',OUT/'native-fixed-pe-C.json',OUT/'official-abi-observations.json',OUT/'native-review-A.json',OUT/'pe-parser-tests-A.json',OUT/'Inspect-NativeLoad741-before-pe-fix.py',ROOT/'Tools/Artifacts/Save740/component-result-A.json']
    refs+=sorted(OUT.glob('*-failure.json'))+sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())
    for nonce in ATTEMPTS:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/nonce
        refs += [folder/'result.json',folder/'manifest.json']+sorted((folder/'exports').iterdir())
    for nonce in SAFETY:refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/nonce/'result.json')
    for name in ('Inspect-NativeLoad741.py','Inspect-NativeLoad741C.py','Test-NativeLoadPe741.py','Prepare-Save741Operation.py','Prepare-Save741B.py','Review-Native741.py','Record-Save741Failures.py','Finalize-Save741.py'):refs.append(ROOT/'Tools/Automation'/name)
    assert all(p.is_file() for p in refs)
    summary='741read-only fixed imports/surface ABI/destructor/renderer error-case evidence:59synthetic toolchecks,two fresh native jobs/all8owned processes retired,8distinct final functions754instructions,43renderer case pointers covered. No runtime source change/new Unity execution.'
    limits='X10/A16/A18/R03andfullnativegraph remainopen:CRTfree/CPUtails/copytables,aliases/otherformats/errorcallbacks,preloadhost40pump and clockdomain. B7/AE/fullcallback/outcome/adoption/gameplay/writes/2s/frame acceptance unchanged. User709C/runtime740A unchanged. Checklistv35retains113known/34scopedDONE/79outstanding/15blocked;79+0new-0closed=79;no graph completeness claim.'
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_NATIVE_EFFECT_REVIEW',scope=summary,limitations=limits,verification=dict(implementation='fixed read-only PE/native collection and numeric linkage tooling',component='19PEparser+40native operation safety checks',integration='static import/GUID/receiver/destructor/case-table linkage only;no new live Unity proof',gameplay='not accepted'),metrics=dict(known=113,scopedDone=34,outstandingStart=79,outstandingEnd=79,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    m['boundaries'].append(dict(id='Save741 native image effects and clock limits',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Fixed numeric/PE/official API evidence;transitive graph incomplete',oracle='Pinned sameimage metadata plus dated Microsoft SDK/API observation;not native gameplay execution',managed='Research tooling only;runtime unchanged',unity='No new execution;740exactbinary scoped proof retained',production='No activation or adoption change;user709C',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save741 bounded native effect review',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity)))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal.')
