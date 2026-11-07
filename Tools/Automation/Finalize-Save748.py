"""Retain receiver evidence, complete checklist and unchanged-runtime proof."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    assert read(OUT/'CrcA/result.json')['checks']==19
    for stage in ('Tools/Artifacts/Save746/HeadlessB','Tools/Artifacts/Frontend576/CodexLoad746A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    head=read(ROOT/'Tools/Artifacts/Save746/HeadlessB/execution.json');build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/execution.json')
    assert sha(ROOT/'Tools/Artifacts/Save746/HeadlessB/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad746A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    n=read(OUT/'native-review-A.json');assert n['instructions']==541 and n['ownedProcessesRetired']==8
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in n['functions'])
    return head,build
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==48
    d.update(document_version=49,session_status='748fifteenfunction541instruction temporary transform/checksum/locale review;40safety+19numericCRCchecks/512entriesPASS. No runtime/callerbinding/B7advance.79+0new-0closed=79outstanding.')
    for row in d['requirements']:
        if row['id'] in ('A16','F01','X10','U04','R03'):
            row['evidence'].append('Doc/NativeLoadTransforms748.md')
            row['stages']['implementation']+=';748temporaryconstructors/CRCtableinitializers/transport/LZSSdirectreceivers reviewed across15functions541instructions;42FFF0/42FBF0call42FE20/42F560destructorbodies;55BA8Blocale/TLS/invalidparameter edges explicit. No native callerpreservation/transfer permit'
            row['stages']['component']+=';74840native safetychecks+19bounded numericCRCchecks comparing512tableentries;twofreshnativecollections/all8ownedprocessesretired. Unchanged746source/binarypins retained;no newUnity/gameplay proof'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Preparedv49:117known/38scopedDONE/79outstanding/15blocked;0new/0closed.')
def seal():
    head,build=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==49
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(old)==set(now)
    assert all(old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by']) and old[k]['blocking_dependencies']==now[k]['blocking_dependencies'] for k in old)
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadTransforms748.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save748')};create(OUT/'ReviewA/failures748.json',failures)
    create(OUT/'unchanged-runtime-A.json',dict(status='PASS_PINS_UNCHANGED',headless746Assembly=head['assemblySha256'],unity746Assembly=build['assemblySha256'],scope='No new runtime build/test or frame measurement;existing746proof only within originalguardedscope.'))
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())+[OUT/'CrcA/result.json']
    refs += [ROOT/r['path'] for r in read(OUT/'native-review-A.json')['functions']]
    for ident in ('4a2d409295d84d5cb9f706c7621df84a','c5408a5fc511409b8c01b0b7cc473c7a','5abd8e6a87a04ee1b84187d90485e970','c906465ab9bb43168f4c1951f2373ecd'):refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    refs += [ROOT/p for p in ('Tools/Automation/Verify-NativeCrcTables748.py','Tools/Automation/Review-Save748.py','Tools/Artifacts/Save746/component-result-A.json')]
    summary='748twofixednativecollections15functions541instructions/40safetychecksPASS/all8ownedprocessesretired. Temporaryconstructors/CRC/transport/LZSS/comparison receivers narrowed;19numericCRCchecks/512native-derivedtableentries agreewith independentbitwise formulas and zlib/messagechecks. Destructorwrappers42FFF0/42FBF0and locale/CRT/error edges explicit. No runtimechange;746source/binarypinsunchanged.'
    limits='No A16nativepreservation/callerbinding/B7/AE/load/adoption/gameplay/writes/performance grant.42FE20/42F560destructorbodies,5585E6/55BAD2locale,55E2A1/55E24FTLS/error,allocator/copytails andcallbackresource/clock remainwithinexistingA16/F01/X10/U04. Numericmodel isnot completex86/nativeexecution. Checklistv49all117IDs/stages/parents/blockers retained:38scopedDONE/79outstanding/15blocked;79start+0new-0closed=79end;graphunestablished. No newUnity/frameperformance test;previousFB089gateopen,user709Cunchanged.'
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_NATIVE_TRANSFORM_AUDIT',scope=summary,limitations=limits,checks=dict(crcNumeric=19,nativeSafety=40),nativeInstructions=541,verification=dict(implementation='Bounded numericCRC verification tooling only;runtime unchanged',component='19numericCRCchecks/40safetychecks,15functions541instructions/directreceiverreview',integration='Unchanged746frozenproof retained only;no new actualload integration',gameplay='not accepted'),metrics=dict(known=117,scopedDone=38,outstandingStart=79,outstandingEnd=79,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    rel=p.relative_to(ROOT).as_posix();identity=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save748 native temporary transform audit',manifest=rel,sha256=identity,scope=summary,stages=dict(native='541instruction directreceiver review;transitivegraphopen',oracle='PinnednumericCRCinitializers/independentbitwise/zlibchecks;not originalprocesstrace',managed='No runtimechange;CRCverificationtoolimplemented',unity='Not rerun;746source/binarypinsunchanged',production='User709C/shipping/adoptionunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save748 native transform audit',scope=summary+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
