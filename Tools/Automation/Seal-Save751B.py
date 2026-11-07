"""Version and publish a stronger751snapshot without changing sealed751A evidence."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    for stage in ('Tools/Artifacts/Save750/HeadlessA','Tools/Artifacts/Frontend576/CodexLoad750A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    old=read(OUT/'component-result-A.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in old['evidence'])
    assert sha(ROOT/'Tools/Artifacts/Save750/HeadlessA/Build/CombatBoundaryProbe.dll')==old['headlessAssemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad750A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==old['unityAssemblySha256']
    n=read(OUT/'native-review-B.json');assert n['instructions']==48 and n['normalChecks']==3360 and n['ownedProcessesRetired']==4
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in n['functions'])
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(OUT/'ArrayNormalA/intent.json')['sources'])
    return old,n
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==55
    d.update(document_version=56,session_status='751follow-up compilerarray normalroute verified:3360checks/560cases/80of90instructions;4newhelpers48rows. R09normaltemporaryFS/stack/registerrestoration narrowed;unwind558230/handler560620 remainopen. Cumulative273367componentassertions/54560cases,3nativejobs/17exports970rows/15distinctfinal838/all12processesretired.119known/38scopedDONE/81outstanding/15blocked;80+1new-0closed=81;allpriorIDs retained;graphunestablished.')
    for row in d['requirements']:
        if row['id'] in ('R09','A16','R02','V08','X08','U04'):
            row['stages']['component']+=';751D4newhelpers48instructions/20safetychecks/all4ownedprocessesretired.3360normalchecks/560syntheticFS/cookie/stride/countcases verifyforward/reversecallbacks andtemporaryFS/stack/nonvolatile-register restoration despitevolatilecallbackclobbers.80of90combinednormal/helperinstructionsvisited;10unwind-forwarding instructions untested'
            row['stages']['implementation']+=';751Dnormal completionflag1skips558230;compilerstack housekeeping is temporary,not a newpersistedgameowner.558230unwindwalker andregistered560620handler/OSdispatch remainR09dependencies,not noops'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save751.md').open('a',encoding='utf-8') as f:f.write('\n751D89b633be5cf24b83afb9993120d0d12cpassed20safetychecks/4functions48instructions/stablepins/all4ownedprocessesretired.3360syntheticnormalchecks/560cases PASS;558230unwindwalker/registered560620handler remainR09. Cumulative3jobs/17exports970rows/15distinctfinal838/all12ownedprocessesretired. No nativepreservation/adoption/gameplay grant.\n')
    print('Preparedv56;R09stillNEWunfinished;119known/38scopedDONE/81outstanding/15blocked.')
def seal():
    old,n=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==56
    before=read(OUT/'ChecklistA/SaveLoadChecklist.json');a={r['id']:r for r in before['requirements']};b={r['id']:r for r in d['requirements']};assert set(a)==set(b) and all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    for row in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/row['path'])==row['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-B.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DATfull hashes/STH54byteheaders+lengths/INI+slotpins only;noSTHpixels.'))
    for folder,names in [('ChecklistB',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewB',('NativeBufferEffects751.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    summary=old['scope']+' Follow-up751Dadds4helpers48instructions and3360normalcompilerarray assertions/560cases. TemporaryFS/stack/nonvolatile-register restoration verified on syntheticvalues withvolatilecallbackclobbers;normalcompletion skipsunwindwalker. Cumulative273367componentassertions/54560cases,3nativejobs17exports970rows/15distinctfinal838/60pre-job safetychecks/all12ownedprocessesretired.'
    limits=old['limitations']+' Strongerv56retainsall119IDs/states/discoveryparents;R09unwind558230/registeredhandler560620/OSdispatch/actualcallbackallocation/error semantics remainunverified. Normal80of90helperinstructions visited;10unwind-forwarding instructions deliberatelyuncovered. 750runtime/source/binaryunchanged;no newUnity/frame sample.'
    refs=[OUT/'component-result-A.json',OUT/'native-review-B.json',OUT/'native-operation-review-D.json',OUT/'fixture-post-B.json',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/713444a867944e7cb76761de572cb774/result.json',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/89b633be5cf24b83afb9993120d0d12c/result.json']
    refs+=list((OUT/'ArrayNormalA').iterdir())+list((OUT/'ChecklistB').iterdir())+list((OUT/'ReviewB').iterdir())+[ROOT/p['path'] for p in n['functions']]
    p=OUT/'component-result-B.json';create(p,dict(status='PASS_SCOPED_NATIVE_BUFFER_AND_NORMAL_ARRAY',scope=summary,limitations=limits,checks=dict(buffer=268806,pinnedProfile=1201,arrayNormal=3360,nativeOperationSafety=60,rejectedOperationSafety=20),cases=54560,nativeInstructions=970,finalDistinctNativeInstructions=838,verification=dict(implementation='Verification tooling only;runtime750unchanged',component='273367syntheticbyte/normalarray assertions;nativeCPU/unwind/aliasgraphnotclosed',integration='750source/binarypins retainpriorTitle/privateprefixproofonly;no newUnityrun',gameplay='not accepted'),metrics=old['metrics'],evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in refs]))
    rel=p.relative_to(ROOT).as_posix();digest=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save751D normal compiler array effects',manifest=rel,sha256=digest,scope=summary,stages=dict(native='Threefixedjobs cumulative17exports970rows,15distinct838;unwind/handler/error/aliasopen',oracle='Numericnormalroute vsindependentcallbacksequences;not nativeCPU/OSexceptiondelivery',managed='Verificationtoolingonly;runtime750unchanged',unity='Not rerun;prior750source/binarypinsverified',production='User709C/shipping/adoptionunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=digest,category='Save751D normal compiler array effects',scope=summary+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=digest)))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
