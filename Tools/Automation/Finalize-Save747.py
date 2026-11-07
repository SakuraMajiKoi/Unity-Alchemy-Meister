"""Retain receiver evidence, complete checklist and unchanged-runtime proof."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save747'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    assert read(OUT/'InventoryA/result.json')['checks']==36
    for stage in ('Tools/Artifacts/Save746/HeadlessB','Tools/Artifacts/Frontend576/CodexLoad746A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    head=read(ROOT/'Tools/Artifacts/Save746/HeadlessB/execution.json');build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/execution.json')
    assert sha(ROOT/'Tools/Artifacts/Save746/HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    n=read(OUT/'native-review-A.json');assert n['instructions']==652 and n['ownedProcessesRetired']==4
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in n['functions'])
    return head,build
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==46
    d.update(document_version=47,session_status='747mode3direct route607/1256instructions53/101calls inventoried;36toolchecks+20native safetychecks/fivefunctions652instructionsPASS. Receiver effects narrowed;no caller preservation/binding/native load/adoption grant.79+0new-0closed=79.')
    for row in d['requirements']:
        if row['id'] in ('A16','A18','X10','F01','U04','I02','R03'):
            row['evidence'].append('Doc/NativeLoadReceivers747.md')
            row['stages']['implementation']+=';747mode3 direct-CFG607instructions/53calls and652newnativeinstructions narrow caller/stream/parser receivers;403EA0no-call resets disjoint from music;44E710streamunlock;4309C0receiver410isVM+518C,not musicVM+A503C.55BA8B/transform/checksum/constructor/virtual/error/CRT/alias dependencies remain explicit;not native preservation or transfer permit'
            row['stages']['component']+=';74736inventorychecks/20native safetychecks and fixedPEimport/receiver review;unchanged746source/binary pins retained,no new runtime/gameplay proof'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Preparedv47:117known/38scopedDONE/79outstanding/15blocked;0new/0closed.')
def seal():
    head,build=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==47
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(old)==set(now)
    assert all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) and old[k]['blocking_dependencies']==now[k]['blocking_dependencies'] for k in old)
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadReceivers747.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save747')};create(OUT/'ReviewA/failures747.json',failures)
    create(OUT/'unchanged-runtime-A.json',dict(status='PASS_PINS_UNCHANGED',headless746Assembly=head['assemblySha256'],unity746Assembly=build['assemblySha256'],scope='No new runtime build/test or frame measurement;existing746proof only within originalguardedscope.'))
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())+[OUT/'InventoryA/result.json']
    refs += [ROOT/r['path'] for r in read(OUT/'native-review-A.json')['functions']]
    for ident in ('a8a1cd79fd484f75975896c0d8bc29f0','b76e75dc1e584854ac30ff86c4b22173'):refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    refs += [ROOT/p for p in ('Tools/Automation/NativeLoadEffectInventory747.py','Tools/Automation/Test-NativeLoadEffectInventory747.py','Tools/Automation/Review-Save747.py','Tools/Artifacts/Save746/component-result-A.json')]
    summary='747implements strict numeric direct-CFG inventory:mode3reaches607/1256instructions53/101calls;36inventorychecksPASS.20native safetychecks/fivefunctions652instructionsPASS/all4ownedprocessesretired. Directreceiver review separates403EA0inputreset/44E710streamunlock/4309C0save-reader410atVM+518CfrommusicControl410atVM+A503C. FixedPEimports pinned;no runtime/source/fixture changes;746source/binarypinsunchanged.'
    limits='No A16nativepreservation/callerbinding/B7/AE/load/adoption/gameplay/writes/performance grant.55BA8B/parserconstructors/transforms/checksums/CRT/virtualdestructor/errors/aliases/clock/resourceeffects remainnamedwithinexistingA16/F01/X10/U04. Staticcountsareintraprocedural overapproximation,notexecutedtrace/fullgraph. Checklistv47all117IDs/stages/parents/blockers retained:38scopedDONE/79outstanding/15blocked;79start+0new-0closed=79end;graphunestablished. No newUnity/frameperformance test;previousFB089gateopen,user709Cunchanged.'
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_NATIVE_RECEIVER_AUDIT',scope=summary,limitations=limits,checks=dict(inventory=36,nativeSafety=20),nativeInstructions=652,verification=dict(implementation='Bounded numeric inventory tooling only;runtime unchanged',component='36inventorychecks/20safetychecks,fixednativecollection/receiver/import review',integration='Unchanged746frozenproof retained only;no new actualload integration',gameplay='not accepted'),metrics=dict(known=117,scopedDone=38,outstandingStart=79,outstandingEnd=79,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    rel=p.relative_to(ROOT).as_posix();identity=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save747 numbered-load receiver audit',manifest=rel,sha256=identity,scope=summary,stages=dict(native='652instruction directreceiver review;transitivegraphopen',oracle='Pinnedmodecomparisons and strictsynthetictoolchecks;not originalprocesstrace',managed='No runtimechange;inventorytoolimplemented',unity='Not rerun;746source/binarypinsunchanged',production='User709C/shipping/adoptionunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save747 native receiver audit',scope=summary+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
