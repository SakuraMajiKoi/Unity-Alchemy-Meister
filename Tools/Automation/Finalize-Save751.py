"""Version complete restoration checklist and seal native buffer-effect scope."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751'
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    for stage in ('Tools/Artifacts/Save750/HeadlessA','Tools/Artifacts/Frontend576/CodexLoad750A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    head=read(ROOT/'Tools/Artifacts/Save750/HeadlessA/execution.json');build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad750A/execution.json')
    assert sha(ROOT/'Tools/Artifacts/Save750/HeadlessA/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad750A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in ('BufferA','ProfileA'):
        assert read(OUT/folder/'result.json')['status']=='PASS_SCOPED'
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(OUT/folder/'intent.json')['sources'])
    n=read(OUT/'native-review-A.json');assert n['finalDistinctInstructions']==790 and n['ownedProcessesRetired']==8
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in n['exports'])
    return head,build
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==54
    d.update(document_version=55,session_status='751native buffer-family table/tail effects narrowed:270007assertions/54000syntheticcases,700instructions/60cells exercised. PinnedTown23340byteinlinecopy misses namedmusic/hostflagfields;other12callerbuffer aliases remain. NEW R09normal-return compilerarray EHcleanup dependency unfinished.80+1new-0closed=81outstanding;all118priorIDs retained;graphunestablished.')
    for row in d['requirements']:
        if row['id'] in ('A16','X08','X10','R02','V08','U04','F02'):
            row['evidence'].append('Doc/NativeBufferEffects751.md')
            row['stages']['implementation']+=';751two full244row copy bodies/60reachabletablecells plus scalar/SIMDtails reviewed;nativefree chain reachesHeapFree with separateTLS/errorroute. Compilerarray helpers unconditionally callEHsetup/cleanup on valid path,NEW R09;caller aliases/extents and othercallees remain open'
            row['stages']['component']+=';751270007assertions/54000syntheticcases exercise700bufferinstructions/60cells against independentbytearrays,through4097andactualTown23340byte extent. No sourceoverread or out-of-destinationwrite in testedcases;not nativeCPU/alllength/heapalias/preservation proof.40actualjob safetychecks+20rejected-operationchecks;8ownedprocessesretired'
            row['stages']['integration']+=';no newUnity run or runtimeC#change;750source/binarypins retain prior observedbinding/privateprefix scope. Pinnedlogical8E110copy count23340doesnotreach sixnamedmusicfields/hostFlags;12otherdirectbuffercallsitepreconditions remain unproved'
    assert not any(r['id']=='R09' for r in d['requirements'])
    d['requirements'].append(dict(id='R09',group='runtime ownership',requirement='Establish normal-return and unwind effects of compiler array construction/destruction helpers5582F1/55828E, including unconditional5605C0/560605and5582D9/55833Ecleanup, before using them in load-caller noninterference proof;bind constructor409850/destructor409870and owner/stride/count/partial-failure semantics.',state='unfinished',target_level='component',introduced_session=d['session'],revealed_by=['A16','R02','V08','X08'],blocking_dependencies=[],stages=dict(implementation='Newly localized native dependency,not implemented as a no-op or caller-preservation permit. Normal valid constructor/destructor path invokescompilerEHhelpers;cannot classify whole dependency as error-only',component='75120/22row array-helper listings and two actualcallsitecallback/stride arguments reviewed;normal/unwind callees5605C0/560605/5582D9/55833Eand focused partial-construction/destruction tests remain unverified. Buffer interpreter explicitly refusesCALL and doesnotcoverthisfamily',integration='Unverified;actual750player still stopsafter12callbackinstructions/B7guard. Source/contextentry and adoption retain prior guards',gameplay='Not accepted;no resumed-gameplay or writer/performance grant'),evidence=['Doc/NativeBufferEffects751.md']))
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save751.md'
    with note.open('a',encoding='utf-8') as f:f.write('\nCompleted751A d9a3f02054554c62b046ea790ea40103 and751C 521352bb937a4c08b12441e42a850d23:13exports922instructions/11distinctfinal790;40pre-job safetychecks/all8ownedprocessesretired/stablepins.751Bwas never authorized/executed:fixed-metadata preflight failed on unreachable alignmentzero instruction/padding. Retain its source/profile/tests solely as rejected evidence;do not launch751B.751Cnarrows two tablespercopy toreachableindices1..3,total60cells. Extra751Bsafety20checks do not implynativejob acceptance. See [751](../../../NativeBufferEffects751.md).\n')
    print('Preparedv55:119known/38scopedDONE/81outstanding/15blocked;NEW R09,0closed.')
def seal():
    head,build=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json')
    assert d['document_version']==55 and len(d['requirements'])==119 and sum(r['state']=='done' for r in d['requirements'])==38
    old={r['id']:r for r in before['requirements']};now={r['id']:r for r in d['requirements']};assert set(now)-set(old)=={'R09'}
    for k in old:
        assert old[k]['state']==now[k]['state'] and old[k]['target_level']==now[k]['target_level'] and old[k]['introduced_session']==now[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(now[k]['revealed_by'])
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Immutable DATfull hashes/STH54byteheaders+lengths/INI+slotpins,noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeBufferEffects751.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save751')};create(OUT/'ReviewA/failures751.json',failures)
    summary='751native load-buffer effects narrowed:two full244row copy bodies/60reachable tablecells,scalar/SIMDfill/copytails andHeapFreewrapper reviewed.270007assertions/54000syntheticcases exerciseall700bufferinstructions/60cells against independentbytearrays;no overread/out-of-destinationwrite in testedcases. PinnedTowncutoff1logicalcopy23340bytes misses sixnamedmusicfields/hostFlags;other12directbuffercallerpreconditions remainopen. Twofreshjobs13exports922instructions/11distinctfinal790/40pre-job safetychecks/all8ownedprocessesretired.'
    limits='NEW R09normal-return/unwind compilerarray EHcleanup unfinished;not error-only. All118priorIDs/states/targets/discoveryparents retained:checklistv55all119known/38scopedDONE/81outstanding/15blocked;80+1new-0closed=81,graphunestablished. No runtimeC#change/nativeCPU/fullx86/alllength/heapalias/wholecallerpreservation/clock/backend/B7/AE/adoption/gameplay/writes/2s/frameacceptance.750source/binarypins unchanged,prior guardedintegration scope only;user709Cunchanged. R08source-reader entry stillunfinished.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    for folder in ('BufferA','ProfileA'):refs += list((OUT/folder).iterdir())
    for ident in ('69ca786bc39843eda9be063ce47c3eb6','7fad5c7c5e7d426e9fd21d9825ee6e2c','6cc34cfe1abd49b684f08cf768d515ec','d9a3f02054554c62b046ea790ea40103','521352bb937a4c08b12441e42a850d23'):
        refs.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    refs += [ROOT/r['path'] for r in read(OUT/'native-review-A.json')['exports']]
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_NATIVE_BUFFER_EFFECTS',scope=summary,limitations=limits,checks=dict(buffer=268806,pinnedProfile=1201,nativeOperationSafety=40,rejectedOperationSafety=20),cases=54000,nativeInstructions=922,finalDistinctNativeInstructions=790,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=read(OUT/'native-review-A.json')['verification'],metrics=dict(known=119,scopedDone=38,outstandingStart=80,outstandingEnd=81,new=1,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save751 native buffer effects',manifest=relative,sha256=identity,scope=summary,stages=dict(native='Twofreshfixedjobs13exports/922rows,11distinctfinal790;remainingcaller/exceptionaliasgraphopen',oracle='Pinnednumericoperation interpreter vsindependentbytearrays;not nativeCPU differential',managed='Verification tooling only;runtime750unchanged',unity='Not rerun;750source/binarypins retain original scopedprivateprefixproof',production='User709C/shipping/adoption unchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=relative,sha256=identity,category='Save751 native buffer effects',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
