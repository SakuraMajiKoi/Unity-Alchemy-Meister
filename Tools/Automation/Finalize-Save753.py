"""Version753buffer preflight without promoting native-resume acceptance."""
from pathlib import Path
import hashlib,json,re,shutil,sys,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save753';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad753PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    h=read(OUT/'HeadlessA/execution.json');b=read(BUILD/'execution.json');r=read(PLAYER/'execution.json')
    assert h['status']=='PASS_SCOPED' and b['status']=='PASS' and not b['violations'] and r['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and r['ownedProcessRetired'] and not r['changedPins']
    for stage in (OUT/'HeadlessA',BUILD):assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(stage/'intent.json')['sources'])
    assert sha(OUT/'HeadlessA/Build/CombatBoundaryProbe.dll')==h['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==b['assemblySha256']
    n=read(OUT/'native-review-A.json');assert n['instructions']==968 and n['ownedProcessesRetired']==4 and all(sha(ROOT/x['path'])==x['sha256'] for x in n['functions'])
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig');assert re.search(r'CANONICAL_TITLE_LOAD753_BUFFERS sites=13 inlineBytes=23340 graphicsBytes=740 runtimeBankBytes=[1-9]\d* nativeHeapAliasesVerified=False guarded=True shippingLoad=False',log)
    frame=read(OUT/'CodexLoad753PlayerA-slow-frames.json');assert frame['journalSha256']==sha(PLAYER/'frame-journal.tsv')
    return h,b,r,n,frame
def prepare():
    verify();hygiene=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=hygiene['load'](ROOT,'Doc/WorkflowFailures.json')
    raw='Fresh753BTitle-load slot5:13-sitebufferpreflight/inlines23340/graphics740->same-private-owner observedbinding->12callbackinstructions->B7@228refusal;outer1A1@2D28guard retained. Expected unresolved load boundary,not fullcallback/adoption/gameplay.'
    p=OUT/'expected-native-guard-A.json';create(p,dict(raw=raw))
    hygiene['record_failure'](ROOT,dict(test='Save753 expected native load guard',build='753UnityB',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);hygiene['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==59
    d.update(document_version=60,session_status='753numeric13-site bufferplan implementedbeforecandidatecreation;24251headlesschecks/331slots/59490graphicsrecords PASS. Onefixednativejob3functions968instructions/20safetychecks/all4ownedprocessesretired. Correctedmetadatafresh753BUnityexactbinary actualTitle slot5plan->12callbackprefix/B7guard;nativeheapaliases/preservation/fullcallback/adoption unproved. All120requirements/states retained:38scopedDONE/82outstanding/15blocked;82+0new-0closed=82;graphunestablished. Failures/frameledger retained;user709Cunchanged.')
    for row in d['requirements']:
        if row['id'] in ('F03','A16','R02','R04','V08','X01','X06','X07','X08','X10','U04'):
            row['evidence'].append('Doc/NativeLoadBuffer753.md')
            row['stages']['implementation']+=';753pure13-sitebufferplanjoinedPrepareSlotbeforecallbackresolution/candidateconstruction:payload/count/offset/stride/copywidth/runtime-suffix/aggregatebudget admission. No nativepointer/RNG/copyexecution or adoptionpermit'
            row['stages']['component']+=';75324251headlesschecks:17640geometry/331opaqueslots/59490records,3962preparation/329prepared/2protectedrefusals,2615observed/21boundary/13guard. Threefixednativeexports968rows/20safetychecks/all4processesretired. Allocationprefix/suffixalgebra conditional;actual558368RNGdomain/556878allocator/virtual/lifetime/error/nonaliasremainopen'
            row['stages']['integration']+=';fresh753BexactUnitybinary actualTitleLoadslot5reports13sites/inlines23340/graphics740 before12callbackprefix/B7refusal;callerobservations unchanged/privateownersretired. Failed753Ainvalidmetadataretained/corrected,neverused. No fullcallback/AE/nativepreservation/adoption/gameplay/performance grant'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save753.md').open('a',encoding='utf-8') as f:f.write('\n753A f429d0a91c5044bd9507c2f5367b6489PASS:3functions968rows/20safetychecks/all4ownedprocessesretired. FixedPEimportsSetRect/VirtualAlloc/VirtualLockreviewed. Buffergeometry/runtime-suffix argument narrowed,actualRNG/allocator/virtual/alias/lifetime/error/fullpreservationnotclosed. Runtime753preflightcomponentandintegration evidence:[753](../../../NativeLoadBuffer753.md).\n')
    print('Preparedv60:120known/38scopedDONE/82outstanding/15blocked;82start+0new-0closed=82end.')
def seal():
    h,b,r,n,frame=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==60
    old={x['id']:x for x in before['requirements']};new={x['id']:x for x in d['requirements']};assert set(old)==set(new) and len(new)==120
    assert all(old[k]['state']==new[k]['state'] and old[k]['target_level']==new[k]['target_level'] and old[k]['introduced_session']==new[k]['introduced_session'] and set(old[k]['revealed_by'])<=set(new[k]['revealed_by']) for k in old)
    for x in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/x['path'])==x['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='Read-onlyDATfullhashes/STH54byteheaders+length/INI+slotpins;noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadBuffer753.md',))]:
        target=OUT/folder;target.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,target/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save753')};create(OUT/'ReviewA/failures753.json',failures)
    summary='753development loadpreflight validates13directnativebuffer sitesbeforecandidateconstruction;24251headlesschecks/331opaqueslots/59490records,329prepared/2protectedrefusals andaffectedprefix/guardregressionsPASS. Fixednative3exports968instructions/20safetychecks/all4ownedprocessesretired. Fresh753BUnityexactbinary actualTitle slot5reports13sites/23340inlinebytes/740graphicsbytes->12callbackprefix/B7guard;callerunchanged/privateownersretired.'
    limits='Conditionalbuffergeometry/suffixcapacity proof,notactualnativeheapaliases/RNGdomain/allocator/virtual/lifetime/error/fullcallerpreservation. R08/R09/R10andgraphics/resource/clock/backenddependencies remainopen. Failed753Ainvalidmetadataandallworkflow/guard/framefailuresretained;no unchangedfailedrerun. All120IDs/states/targets/discoveryparentsretained;v60:38scopedDONE/82outstanding/15blocked;82+0new-0closed=82;graphunestablished. No B7/fullcallback/AE/private-outcome/adoption/resumedgameplay/writer/2s/hard33msacceptance. User709Cunchanged.'
    refs=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ChecklistA').iterdir())+list((OUT/'ReviewA').iterdir())
    for folder in (OUT/'HeadlessA',BUILD,PLAYER,ROOT/'Tools/Artifacts/Frontend576/CodexLoad753A'):
        refs += [folder/name for name in ('intent.json','execution.json') if (folder/name).is_file()]
    for folder in ('buffers753','preparation733','observed750','boundary737','guard'):refs+=list((OUT/'HeadlessA'/folder).glob('*.json'))
    refs += [ROOT/x['path'] for x in n['functions']]
    refs += [ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/i/'result.json' for i in ('438c4505157d48a3b254f808357dae68','f429d0a91c5044bd9507c2f5367b6489')]
    refs += [Path(__file__),ROOT/'Tools/Automation/Review-Save753.py',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',ROOT/'Tools/Artifacts/Frontend576/CodexLoad753A/build.log']
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_NATIVE_BUFFER_PREFLIGHT',scope=summary,limitations=limits,checks=dict(buffer=17640,preparation=3962,observed=2615,boundary=21,guard=13,nativeSafety=20),headlessAssemblySha256=h['assemblySha256'],unityAssemblySha256=b['assemblySha256'],metrics=dict(known=120,scopedDone=38,outstandingStart=82,outstandingEnd=82,new=0,closed=0,blocked=15,retainedFailures=len(failures)),verification=dict(implementation='Runtimebufferpreflightintegratedbeforecandidatecreation',component='24251checks andfixednativeevidence,notnativeCPU',integration='Fresh753BguardedTitleLoad/privateprefix/B7refusalonly',gameplay='Notaccepted;normalresume/write/adoptiondisabled'),frames=frame,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(refs)]))
    rel=manifest.relative_to(ROOT).as_posix();identity=sha(manifest);p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p)
    m['boundaries'].append(dict(id='Save753 native load buffer admission',manifest=rel,sha256=identity,scope=summary,stages=dict(native='Threefixedexports968instructions;actualRNG/allocator/alias/lifetime/erroropen',oracle='Separatepresentationreader/suffixalgebra/adversarialgeometry;notnativeCPU',managed='Pre-candidatebufferplanimplemented;24251checksPASS',unity='Fresh753Bexactbinary13-siteplan/privateprefix/B7refusal;failed753Aretained',production='Opt-indevelopmentpreflight;shippingload/writes/adoptiondisabled,user709Cunchanged',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save753 native load buffer admission',scope=summary+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=rel,sha256=identity,retainedFailures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
