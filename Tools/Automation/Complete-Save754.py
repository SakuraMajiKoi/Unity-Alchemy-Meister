"""Seal bounded normal-prefix/allocation progress, with no runtime/adoption change."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
NATIVE=('a860620fa8714201abf01669cc25bccc','7010a6522beb49528b280b300d467069');SAFETY=('e260536fb854477cbf91c0e39d9fe6aa','8006f21778de4d58869709a883705819')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    prior=read(ROOT/'Tools/Artifacts/Save753/component-result-A.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in prior['evidence'])
    for stage in (ROOT/'Tools/Artifacts/Save753/HeadlessA',ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B'):
        assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(stage/'intent.json')['sources'])
    assert sha(ROOT/'Tools/Artifacts/Save753/HeadlessA/Build/CombatBoundaryProbe.dll')==prior['headlessAssemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==prior['unityAssemblySha256']
    for stage in ('PrefixA','AllocationB'):
        assert read(OUT/stage/'result.json')['status'].startswith('PASS_SCOPED')
        assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(OUT/stage/'intent.json')['sources'])
    return prior
def prepare():
    verify();functions=[];parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    for ident in NATIVE:
        folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];assert len(parse(p.read_text(encoding='utf-8')))==f['instructions']
            functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=f['instructions']))
    for ident in SAFETY:assert read(ATT/ident/'result.json')['tests']==20
    image=ROOT/'Original Translated Game/age.exe';assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
    Pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))['Pe'];imports={x['iat']:x for x in Pe(image.read_bytes()).imports()};assert imports['0057417c']['symbol']=='HeapAlloc'
    create(OUT/'normal-review-A.json',dict(status='SCOPED_NORMAL_PREFIX_ALLOCATION',functions=functions,instructions=sum(x['instructions'] for x in functions),safetyChecks=40,ownedProcessesRetired=8,importHeapAlloc=imports['0057417c'],findings=dict(prefix='558368reads/writesCRTthreadstate+14,LCG214013/2531011,SHR16/AND7FFF:normalreturnedprefix0..32767. No new gameRNGowner or nativeRNGdraw introduced.',allocation='556878tailjumps55768D;firstnonzero55C713resultreturnsimmediately.55C713checksunsignedsize<=FFFFFFE0,requiresinitializedheap5CD5E0,passesmax(size,1)/flags0/heaptoHeapAlloc57417C. Successfulresultskips55848Fnewhandler/errno/TLS/initbranches. Zeroresult/oversize/uninitializedheapremainexplicitboundaries.',TLS='55DB0Fcall55DA96,returnnonnullESI;nullcalls55C488with16.55DA96/55C488unreviewed. No claimthatTLSseed/CRTstateisprivate,persisted,orownedbyGameSession;R09/U04/G08retainlife-cyclequestions.',capacity='Allprefixvalues0..32767are nonnegative. Given753admittedlogicalbankbytes<=Int32Max,even32767*28prefix+4header remainswithinuint32. Alias+suffix=requestedextent. Actualheap/lifetime/nonalias/nativecallerpreservation remainsconditional,notprovedfromsyntheticaddresses.'),scope='327958syntheticassertions/295061cases:327750prefix/capacity and208allocationABI/boundarychecks. SyntheticTLSgetter/APIresults,notnativeCPU/OS/heap. Runtime753Bunchanged;no newUnity/frames/adoption/B7 grant.'))
    create(OUT/'official-api-observations.json',dict(url='https://learn.microsoft.com/en-us/windows/win32/api/heapapi/nf-heapapi-heapalloc',observed='2026-10-27',source='Microsoftprimarydocumentation',paraphrase='Successallocatesatleastrequestedbytes,returningapointervaliduntilfreedorreallocated. Theheapmustbevalid. Zero-initializationrequiresHEAP_ZERO_MEMORY;flags0alone doesnotrequestit. Heapcreationflagsmayaffectexceptionbehavior.',scope='APIcontractonly;doesnotproveactual5CD5E0initialization/liveownership/nonalias/errorstate or nativepreservation.'))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    events=[('completed-terminal','write_stdin incorrectlyqueriedcompleted754Bsession52516andreturnedUnknownprocessid. Completion/evidencehadalreadybeenreceived;no repeatedqueryorprocesscontrol.','Queried an already completed terminal session',None),('model-sub','AllocationAfailedoncebecauseverificationmodeldidnotadmitSUB ESP,10. Fullfailure/sourcepreserved;correctedstackarithmeticthenfreshAllocationBpassed208checks. Nativejob/runtimewerenotfailed.','Synthetic allocation model omitted stack SUB','Tools/Artifacts/Save754/AllocationA/failure.txt')]
    for key,raw,norm,evidence in events:
        p=OUT/(key+'-failure.json');create(p,dict(raw=raw));ep=ROOT/evidence if evidence else p
        h['record_failure'](ROOT,dict(test='Save754 '+key,build='754tooling',subsystem='verification/workflow',classification='Retained corrected tooling/model failure',normalized_signature=norm,raw_signature=raw,evidence=dict(path=ep.relative_to(ROOT).as_posix(),sha256=sha(ep))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==61
    d.update(document_version=62,session_status='754normalprefixdomain0..32767/nativeHeapAllocsuccessroute narrowed;327958syntheticassertions/295061cases,2fixedjobs4exports/40safetychecks/all8ownedprocessesretired. Validheap/TLS55DA96/ownership/alias/error/nativepreservationremainopen. Runtime753Bunchanged/no newframes.120known/38scopedDONE/82outstanding/15blocked;82+0new-0closed=82;graphunestablished.')
    for row in d['requirements']:
        if row['id'] in ('A16','R02','R09','G08','U03','U04','X08'):
            row['evidence'].append('Doc/NativeLoadAllocation754.md')
            row['stages']['component']+=';754prefixreturned15bitdomainprovedbynativemask/all32768inversewitnesses;admittedbankallocationprefix/suffixnonoverflow narrowed.208numericallocationchecks/80cases verifyABI/actualAPIargs/first-successpath;null/oversize/uninitializedheapstopbeforeunknownhandlers.327958assertions/295061cases total;2fixedstaticjobs4exports/40safetychecks/all8processesretired'
            row['stages']['implementation']+=';754verificationtoolingonly,753Bpreflight/runtimeunchanged. Native55C713callsHeapAlloc57417Cwithflags0andmax(size,1);successskipsnewhandler/errno/init/TLSerrorbranches. Actualheapinitialization/TLS55DA96/ownedlifetime/nonalias/error/callerclock/backend semantics remainopen;no newgameRNGowner or randomdraw'
            row['stages']['integration']+=';no newUnity/frame run;753Bsource/binarypinsverified,prior13-siteplan/privateprefix/B7refusal scope retained. Notactualnativeheap/APIexecution or adoption'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save754.md').open('a',encoding='utf-8') as f:f.write('\n754A/Bpassed:4exports/40safetychecks/all8ownedprocessesretired. Prefix0..32767andnormalHeapAllocargs/controlroute narrowed;TLS55DA96/heapinit/ownership/nonalias/error/nativepreservationremainopen.327958syntheticchecks/295061cases,no actualnativeRNG/APIexecution. See [754](../../../NativeLoadAllocation754.md).\n')
    print(json.dumps(dict(status='PREPARED_V62',functions=len(functions),instructions=sum(x['instructions'] for x in functions),checks=327958)))
def seal():
    prior=verify();n=read(OUT/'normal-review-A.json');d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==62
    a={x['id']:x for x in before['requirements']};b={x['id']:x for x in d['requirements']};assert set(a)==set(b) and len(b)==120
    assert all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    for x in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/x['path'])==x['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DATfullhash/STH54byteheader+length/INI+slotpins;noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadAllocation754.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save754')};create(OUT/'ReviewA/failures754.json',failures)
    scope='754nativebankprefixnormalreturn0..32767andHeapAllocsuccessargs/ABI/controlpath narrowed;327958syntheticchecks/295061cases;2fixedstaticjobs4exports/40safetychecks/all8ownedprocessesretired. Validheap/TLS/alias/lifetime/error/callerpreservation remainsconditional;no nativeCPU/API/RNGexecution.'
    limits='No runtimechange/newUnity/frames;753Bcurrent13-sitepreflight/privateprefix/B7guard proofretainedbystablesource/binarypins. TLS55DA96/null55C488/heapinitialization/nonalias/retirement/source/graphics/clock/backend/R08/R09/R10/fullcallback/AE/outcome/adoption/gameplay/writes/2s/hard33msgatesopen.120known/38scopedDONE/82outstanding/15blocked;82+0new-0closed=82;graphunestablished;allIDs/states/targets/parentsretained. Three754tool/modelhandlefailuresretained;nativejobs/prefix/fixedmodelpassed. User709Cunchanged.'
    refs=[p for p in OUT.iterdir() if p.is_file()]
    for folder in ('ChecklistA','ReviewA','PrefixA','AllocationA','AllocationB'):refs+=list((OUT/folder).iterdir())
    refs += [ROOT/x['path'] for x in n['functions']]+[ATT/i/'result.json' for i in NATIVE+SAFETY]+[Path(__file__),ROOT/'Tools/Artifacts/Save753/component-result-A.json']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_PREFIX_ALLOCATION',scope=scope,limitations=limits,checks=dict(prefix=327750,allocation=208,nativeSafety=40),cases=295061,nativeInstructions=n['instructions'],headlessAssemblySha256=prior['headlessAssemblySha256'],unityAssemblySha256=prior['unityAssemblySha256'],metrics=dict(known=120,scopedDone=38,outstandingStart=82,outstandingEnd=82,new=0,closed=0,blocked=15,retainedFailures=len(failures)),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(refs)]))
    rel=p.relative_to(ROOT).as_posix();identity=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save754 normal bank prefix and allocation',manifest=rel,sha256=identity,scope=scope,stages=dict(native='Fourfixedexports;domain/normalAPIsuccesseffectsreviewed,conditionalownership',oracle='Numericprojection/affineinverse/suffixalgebra/syntheticAPI;notnativeCPU',managed='Verificationtoolingonly;runtime753Bunchanged',unity='Notrerun;753Bsource/binarypinsverified',production='Shippingload/writes/adoptiondisabled',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save754 normal prefix/allocation',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',sha256=identity,retainedFailures=len(failures))))
def publish():
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/x['path'])==x['sha256'] for x in d['evidence']);identity=sha(p)
    line='Codex754 (2026-10-27): '+d['scope']+' '+d['limitations']+' Agent test:bounded numericprefix/allocation projection and two staticnativejobs;notnativeCPU/heapexecution. Current User test optional:existing709C Workshop Mode→System→Save/Loadpages→Return,menuonly. Next:resolve55DA96threadstate/heapinitialization and bindnormalallocationownership/nonalias to the proven753suffixes beforecallerpreservation/B7. See Doc/NativeLoadAllocation754.md and full Doc/SaveLoadChecklist.md.'
    for rel,marker,text in [('Doc/Plan.md','Codex754 (',line),('Doc/Game Systems/ResearchIndex.md','Normal prefix and allocation754','[Normal prefix and allocation754](../NativeLoadAllocation754.md): '+line)]:
        path=ROOT/rel;s=path.read_text(encoding='utf-8-sig');assert marker not in s;first,_,rest=s.partition('\n');path.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
        record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='327958syntheticassertions/295061cases;40safetychecks/twofixednativejobs/fourfunctions/all8ownedprocessesretired. No newruntime/Unity;753Bpinsstable. v62all120IDs/statesretained;38scopedDONE/82outstanding/15blocked;82+0new-0closed=82.',unknowns=d['limitations'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
        with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
        r=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
        for suffix,raw in [('stdout',r.stdout),('stderr',r.stderr)]:
            with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
        if r.returncode:raise RuntimeError('Publicationfailed:'+ident)
        receipts.append(dict(response=ident,request=request,exit=r.returncode));print(ident,flush=True)
    create(OUT/'exchange-receipts-A.json',receipts)
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
elif sys.argv[1:]==['publish']:publish()
else:raise ValueError('Use prepare/seal/publish')
