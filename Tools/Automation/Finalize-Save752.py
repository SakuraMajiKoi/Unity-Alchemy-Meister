"""Retain every known restoration requirement; seal only the verified752 scope."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    old=read(ROOT/'Tools/Artifacts/Save751/component-result-B.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in old['evidence'])
    for stage in ('Tools/Artifacts/Save750/HeadlessA','Tools/Artifacts/Frontend576/CodexLoad750A'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(ROOT/stage/'intent.json')['sources'])
    predecessor=read(ROOT/'Tools/Artifacts/Save751/component-result-A.json')
    assert sha(ROOT/'Tools/Artifacts/Save750/HeadlessA/Build/CombatBoundaryProbe.dll')==predecessor['headlessAssemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad750A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==predecessor['unityAssemblySha256']
    old={**old,'headlessAssemblySha256':predecessor['headlessAssemblySha256'],'unityAssemblySha256':predecessor['unityAssemblySha256']}
    n=read(OUT/'native-review-A.json');assert n['listedInstructions']==378 and n['distinctInstructions']==371 and n['ownedProcessesRetired']==16
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in n['functions'])
    for stage in ('UnwindA','DispatchA','LocalUnwindA'):
        assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(OUT/stage/'intent.json')['sources'])
    return old,n
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==57
    d.update(document_version=58,session_status='752bounded array-unwind/handler/localfinally audit:143301syntheticassertions/20710cases,4fixednativejobs15exports378rows371distinct/80safetychecks/all16ownedprocessesretired. NEW R10processglobalunwindrecordownership unfinished;R09OS/reentry/actualobject/errorsemantics retained. Runtime750unchanged;normal12bufferextent/aliasfrontier next.120known/38scopedDONE/82outstanding/15blocked;81+1new-0closed=82;graphunestablished.')
    for row in d['requirements']:
        if row['id'] in ('R09','A16','R02','V08','X08','U04'):
            row['evidence'].append('Doc/NativeArrayUnwind752.md')
            row['stages']['component']+=';752143301syntheticassertions/20710cases,threepinnedscopeprofiles/all256flagbytes/cookiepass-fail/partialcleanup/injectedfaultfrontiers. Actualnumeric-prologueframes throughhandler/localunwind/notification/finally/reversewalker verified,not OSdelivery/realcallbacks. Fourfixedstaticjobs15exports378rows371distinct/80safetychecks/all16ownedprocessesretired'
            row['stages']['implementation']+=';752scopeparentpublished beforefinally;failed/currentobject excludedfromremainingcleanup. Successfulmodeledcleanup restoresFS/stack/nonvolatiles. NEW R10global5C6804/8/Cwrites explicitlyretained,not harmless/private. R09nestedguard56BCF0/terminationTLS55DB0F+slot78/fallback566C02/security55DEBC/actualobjectallocation/errorsemantics remainunfinished;normal-success andexceptionfailure-isolation proofs separate'
            row['stages']['integration']+=';752no runtimeC#change/newUnity/frames;750source/binarypins retained. Twelveothernormal-loader buffercallsiteextent/aliaspreconditions next;no B7/adoption grant'
    assert not any(r['id']=='R10' for r in d['requirements'])
    d['requirements'].append(dict(id='R10',group='runtime ownership',requirement='Establish consumers, ownership and lifetime of process-global nonlocal-transfer notification record5C6800(fields+4/+8/+C) written by55B905, including exceptional private-candidate isolation and whether any persistence relevance exists. Do not invent a GameSession owner or assume debugger-only harmlessness; distinguish unwind-side effects from normal successful-load preservation.',state='unfinished',target_level='component',introduced_session=d['session'],revealed_by=['R09','R02','U04','A16'],blocking_dependencies=[],stages=dict(implementation='New native dependency;55B905writesphase/code/frame to5C6808/4/C on reviewed unwindnotification. Not encountered on verifiednormalarray return path;not automatically new B7normal-success prerequisite',component='752numeric16rowhelper reviewed and modeledexactwrites inlocalcleanup/faulttests;initialglobalvalues unknown,not zero. Consumers/lifetime/ownership/persistence relevance unestablished',integration='Unverified. No active-session replacement or shipping writes enabled;native termination/errorroute cannot be assumed private-candidate-safe',gameplay='Not accepted;no resumedgameplay/failureisolation or persistence grant'),evidence=['Doc/NativeArrayUnwind752.md']))
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save752.md').open('a',encoding='utf-8') as f:f.write('\nAllfour752fixedjobs passed:15exports378listedrows/371distinctinstructions,80pre-job safetychecks,all16ownedprocessesretired.143301syntheticchecks/20710cases narrowhandler/localunwind/finally/reversecleanup,notOSdelivery/actualobjectcallbacks/fullerrorgraph. NEW R10processglobalnotificationrecordownership unfinished;R09remainsopen. See [752](../../../NativeArrayUnwind752.md). No runtimechange/newUnity/adoption/preservation grant.\n')
    print('Preparedv58:120known/38scopedDONE/82outstanding/15blocked;81+1new-0closed=82;allpriorIDs/statesretained.')
def seal():
    old,n=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==58
    a={r['id']:r for r in before['requirements']};b={r['id']:r for r in d['requirements']};assert set(b)-set(a)=={'R10'} and set(a)<=set(b)
    assert len(b)==120 and sum(r['state']=='done' for r in b.values())==38 and sum(r['state']=='blocked' for r in b.values())==15
    assert all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    for r in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/r['path'])==r['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/r['path'])==r['sha256'] for r in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for r in sth:
        p=ROOT/r['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==r['headerSha256']
        assert p.stat().st_size==r['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Read-only DATfullhashes/STH54byteheadersandlength/INI+slotpins;noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeArrayUnwind752.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save752')};assert len(failures)==1
    create(OUT/'ReviewA/failures752.json',dict(failures=failures,scope='One sealpreflight manifestfieldlookup failure retained,corrected beforechecklistmutation;no unchangedretry. No failedcomponenttest/nativejob. Injectedfaultfrontiers are passing refusal assertions,not failedruns.'))
    summary='752bounded array-unwind/registeredhandler/localfinally audit:143301syntheticassertions/20710cases;threepinnedscopeprofiles/all256flagbytes andactualnumeric-prologueframes;partialcleanup/exactnotifications andinjectedfaultstops. Fourfixedstaticnativejobs15exports378rows371distinctinstructions/80safetychecks/all16ownedprocessesretired.'
    limits='NEW R10processglobalnotificationrecord5C6800owner/consumer/lifetime/persistence relevance unfinished;R09actualcallbackallocation/OSdelivery/nestedguard/termination/errorgraph unverified. Separate normal-success preservation fromprivatefailureisolation. All119priorIDs/states/targets/discoveryparentsretained;checklistv58:120known/38scopedDONE/82outstanding/15blocked;81+1new-0closed=82;graphunestablished. No runtimechange/newUnity/frames/nativeCPU/B7/AE/fullcallback/adoption/gameplay/writes/2s/frameacceptance.750source/binarypinsstable,user709Cunchanged;FB090>=33msgateopen. Next12normal-loaderbufferextent/aliaspreconditions;R08retainedunfinished.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    for stage in ('UnwindA','DispatchA','LocalUnwindA'):refs+=list((OUT/stage).iterdir())
    for ident in n['nativeJobs']+n['safetyJobs']:refs.append(ATT/ident/'result.json')
    refs += [ROOT/r['path'] for r in n['functions']]
    refs += [Path(__file__),ROOT/'Tools/Automation/Review-Save752.py']
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_ARRAY_UNWIND',scope=summary,limitations=limits,checks=dict(unwind=43392,dispatch=90837,localUnwind=9072,nativeSafety=80),cases=20710,nativeInstructions=378,distinctNativeInstructions=371,headlessAssemblySha256=old['headlessAssemblySha256'],unityAssemblySha256=old['unityAssemblySha256'],metrics=dict(known=120,scopedDone=38,outstandingStart=81,outstandingEnd=82,new=1,closed=0,blocked=15),verification=dict(implementation='Verificationtoolingonly;no runtimeC#change',component='Scopednumericnativeprojection withsyntheticcallbacks;notnativeCPU/OSdelivery',integration='No newUnity;prior750source/binarypinsretained',gameplay='Notaccepted;shippingload/write/adoptiondisabled'),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(refs)]))
    rel=manifest.relative_to(ROOT).as_posix();digest=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save752 bounded native array unwind',manifest=rel,sha256=digest,scope=summary,stages=dict(native='Fourfixedjobs15exports378rows371distinct;OS/error/realcallback/globalownerunfinished',oracle='Syntheticnumericprojection vsindependentcallbacksequence/ABI;notnativeCPU',managed='Verificationtoolingonly;runtime750unchanged',unity='Notrerun;750source/binarypinsverified',production='User709C/shipping/adoptionunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=digest,category='Save752 bounded native array unwind',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=digest)))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
