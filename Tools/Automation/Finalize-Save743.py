"""Version the full retained checklist and seal scoped743tool/native evidence."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51b79d6c2cad42b3b2368d09e16f7956'
SAFETY=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/d4711ca51d644c728a0f37b3794e2a41'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    test=read(OUT/'numeric-control-tests-A.json');assert test['status']=='PASS_SCOPED' and test['checks']==217
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in test['pins'])
    assert read(SAFETY/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['tests']==20
    native=read(NATIVE/'result.json');assert native['status']=='PASS' and native['process']['active_processes_after']==0
    assert read(OUT/'native-review-B.json')['instructions']==153
    for r in native['acceptance']['functions']:assert sha(NATIVE/'exports'/('function-'+r['address']+'.txt'))==r['disassembly_sha256']
    for folder in ('Tools/Artifacts/Save742/HeadlessB','Tools/Artifacts/Frontend576/CodexLoad742A'):
        assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(ROOT/folder/'intent.json')['sources'])
    player=ROOT/'Tools/Artifacts/Frontend576/CodexLoad742A'
    assert sha(player/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==read(player/'execution.json')['assemblySha256']
    return test,native
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==38
    d.update(document_version=39,session_status='743bounded callback inventory implemented/217checks;20native safetychecks/four functions153instructions. Native/virtual/error dependencies narrowed,no runtime change or B7advance.79+0new-0closed=79;all114rows retained.')
    additions={
        'A18':('implementation',';743literal control inventory43on-time/2overdue instructions returns8170;direct authored audio absence doesnot prove helper/audio preservation;20Cgraphics-clock and1F7/203/21Drender/error edges explicit'),
        'A16':('implementation',';743407AB0formatting/44ED50stream-close reviewed numerically;5580EE/44E710/error/alias/indirect effects remain unresolved;no caller binding or nativepreservation grant'),
        'X05':('implementation',';743476EF0/476F30 corroborate existing181deviceSceneState owner;native original-load device/virtual/lifetime provenance stillunverified'),
        'X07':('implementation',';743A18callback20C samplesgraphicsclock before489C40subject635D8;existing458/45C/460sceneowner and prior181proof reused;full original-load state/lifetime/pump ordering remainsopen'),
        'X08':('implementation',';743preloadcopy/erase error/tree dependencies explicit;no all-path/destructor/nativeerrorclosure'),
        'X10':('implementation',';74344ED50conditional44E710release/alias and407AB0→5580EECRT/error effects remainexplicit;previous memory/format/virtual dependencies retained'),
        'R02':('implementation',';743reuse existing canonical nativeDeviceSceneState ratherthan parallelsceneowner;complete caller/candidate binding stillunverified'),
        'R03':('component',';743metadata inventory identifies pre-load20Cclock effect,not new clock execution/replay/originalepoch verification'),
        'V08':('component',';743217numeric tooling/byte checks establish bounded pre-load authored control inventory only;not callback/ordinarysavedscript execution')}
    for row in d['requirements']:
        if row['id'] in additions:
            stage,text=additions[row['id']];row['stages'][stage]+=text;row['evidence'].append('Doc/NativeLoadPrelude743.md')
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    print('Preparedv39:114known/35scopedDONE/79outstanding/15blocked;0new/0closed. Render/check before seal.')
def seal():
    tests,native=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==39
    old={x['id']:x for x in before['requirements']};now={x['id']:x for x in d['requirements']}
    assert set(old)==set(now) and all(old[k]['state']==now[k]['state'] and old[k]['introduced_session']==now[k]['introduced_session'] and old[k]['target_level']==now[k]['target_level'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) for k in old)
    assert len(now)==114 and sum(x['state']=='done' for x in now.values())==35
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadPrelude743.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save743')};assert len(failures)==3
    create(OUT/'ReviewA/failures743.json',failures)
    summary='743bounded numeric callback inventory implemented:217tool checks/real-byte operands PASS,43on-time and2overdue instructions.20native safetychecks PASS,four nativefunctions153instructions collected/reviewed,all4ownedprocessesretired;two scene functions corroborate existing181owner. No runtime code changed or B7execution advance.'
    limits='Native helper/alias/error/input/sort/host/device/clock/caller binding remains open;B7/fullcallback/AE/outcome/adoption/gameplay/writes/2s/frame gates retained.114known/35scopedDONE/79outstanding/15blocked,79+0new-0closed=79;graph not established. No freshUnity/gameplay/performance result;742runtime pins stable/currentuser709Cunchanged. Native reviewBsupersedes incorrect GetLastError label in exploratoryA;all3failures retained.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())+[NATIVE/'result.json',NATIVE/'manifest.json',SAFETY/'result.json',SAFETY/'test.log']+list((NATIVE/'exports').iterdir())
    refs+=[ROOT/'Tools/Automation'/name for name in ('Inspect-Preload743.py','Audit-NumericControl743.py','Test-NumericControl743.py','Prepare-Save743Operation.py','Review-Save743.py','Review-Native743.py','Finalize-Save743.py','Record-Save743Syntax.py','Record-Save743Import.py')]
    refs+=[ROOT/'Ported Game/Assets/Scripts'/name for name in ('Sys4NativeDeviceSceneState.cs','Sys4NativeRangeRenderPass.cs','Sys4Vm.cs','Sys4TimerState.cs')]
    refs+=[ROOT/'Doc/CombatNativeRangePresentation.md',ROOT/'Doc/CombatNativeGraphicsWait.md',ROOT/'Tools/Artifacts/Save742/component-result-A.json']
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_PRELOAD_INVENTORY',scope=summary,limitations=limits,verification=dict(implementation='Bounded numeric inventory tool only;no engine change',component='217tool checks and20native operation safety checks',integration='not newly verified;742runtime/source pins unchanged',gameplay='not accepted'),metrics=dict(known=114,scopedDone=35,outstandingStart=79,outstandingEnd=79,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save743 pre-load callback effect inventory',manifest=relative,sha256=identity,scope=summary,stages=dict(native='153numericinstructions/partial effects;transitive preservation unverified',oracle='Pinned authored numeric bytes/native code;not native gameplay oracle',managed='217Python tooling checks only;no new managed runtime tests',unity='No new run;742unchanged identity rechecked',production='User709Cunchanged;development tool only',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save743 bounded preload inventory',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=3)))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
