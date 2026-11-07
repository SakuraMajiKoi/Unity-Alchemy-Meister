"""Retain new selected CRT seed dependency and seal scoped heap/lookup proof."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
NATIVE=('e33482cc3d154746a2e78a127504b949','9a576e181da241dcbbb45008fb142e9b');SAFETY=('7c4e091e43fd4c2ab79d8a29c3b57691','ab6e333300384f7ab63f356546107d44')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    prior=read(ROOT/'Tools/Artifacts/Save754/component-result-A.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in prior['evidence'])
    for stage in (ROOT/'Tools/Artifacts/Save753/HeadlessA',ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B'):
        assert all(sha(ROOT/x['path'])==x['sha256'] for x in read(stage/'intent.json')['sources'])
    assert sha(ROOT/'Tools/Artifacts/Save753/HeadlessA/Build/CombatBoundaryProbe.dll')==prior['headlessAssemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==prior['unityAssemblySha256']
    for stage in ('ThreadHeapA','StartupA'):
        assert read(OUT/stage/'result.json')['status'].startswith('PASS_SCOPED') and all(sha(ROOT/x['path'])==x['sha256'] for x in read(OUT/stage/'intent.json')['sources'])
    return prior
def prepare():
    verify();functions=[];parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    for ident in NATIVE:
        folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];assert len(parse(p.read_text(encoding='utf-8')))==f['instructions']
            functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=f['instructions'],kind='callsitefragment' if f['address']=='0055a4b4' else 'function'))
    for ident in SAFETY:assert read(ATT/ident/'result.json')['tests']==20
    Pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))['Pe'];image=ROOT/'Original Translated Game/age.exe';assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
    raw=Pe(image.read_bytes()).va_bytes(0x59eda0,26)
    if raw not in {x.encode('utf-16le') for x in ('KERNEL32.DLL\0','kernel32.dll\0','Kernel32.dll\0')}:raise ValueError('FixedCRTmoduleunverified;unknownbytesneveremit')
    consumers=[]
    for relative in ('Doc/Game Systems/ToolingIsolation/Attempts/f429d0a91c5044bd9507c2f5367b6489/exports/function-00409d50.txt','Doc/Game Systems/ToolingIsolation/Attempts/c5f0ca02516f42d2a45fdfe68e5947d2/exports/function-00413e50.txt','Doc/Game Systems/ToolingIsolation/Attempts/7b5d2c964cdd44f1b5f706200395127d/exports/function-00411a40.txt'):
        p=ROOT/relative;rows=parse(p.read_text(encoding='utf-8'));calls=[a for a,op,v in rows if op=='CALL' and v=='0x00558368'];assert calls
        consumers.append(dict(path=relative,sha256=sha(p),generatorCalls=calls,seedSetterCalls=[a for a,op,v in rows if op=='CALL' and v=='0x00558356']))
    create(OUT/'native-review-A.json',dict(status='SCOPED_HEAP_SELECTED_STORAGE_REVIEW',functions=functions,instructions=sum(x['instructions'] for x in functions),safetyChecks=40,ownedProcessesRetired=8,crtModule='KERNEL32.DLL',seedConsumers=consumers,
        findings=dict(heap='568B19HeapCreate(0,1000hex,0)->5CD5E0/boolean;55A4B4callercheck validatedfrompreviousbytecandidates.55A417error/nonreturnunproved;fragmentnotfullCRTentryproof.',lookup='55DA96capturesGetLastError,55D971TLS-cachedgetterthenFLS/TLSobjectlookup,normalSetLastErrorrestoresoriginal. Cacheholdsfunction,notPTD. NullPTDstopsbeforecalloc1x214;actualcreation/error/lifetimeunproved.',startup='55DC58requiresallfourFLSsymbolsotherwiseTLSfallback. SeparateTLSfunctioncacheindex5C6834andselectedobjectindex5C6830;EncodePointersequence andstartupPTDinit reviewednotfullyexecuted.55C210/561ADD/calloc/cleanup/locks/destructors explicitunknowns.',seed='55D9E2explicitseed+14=1initializationwrite;notfinalresume-stateknownness. Generatorconsumersindexallocation/VMconstruction/hostpumpentry andconstructorseedsetter. NEW R11selectedfiber/threadownercontinuity,notnewserializationowner orautomaticB7prerequisite.'),
        verification=dict(implementation='Verificationtoolingonly;runtime753Bunchanged',component='533numericassertions/105cases:292warmthread/heap and241startupselection;syntheticAPIs,notOS/nativeCPU',integration='No newUnity;753Bsource/binarypinsretained',gameplay='Notaccepted;B7/adoption/writes/performancegatesremainopen'),
        remaining=['Normalmode3stringassignment/graphicsinsertion/othercallee effectjoin','ColdCRT55C210/561ADD/calloc/init/locks/cleanup/error/nonreturn/lifetime','R11actualseedowner/consumerordering/continuation/persistencerelevance','R08/R09/R10/source/resource/graphics/clock/backend/B7/AE/fulloutcome/adoption/gameplay/writes/2s/hard33ms']))
    create(OUT/'official-api-observations.json',dict(observed='2026-10-27',sources=[dict(url='https://learn.microsoft.com/en-us/windows/win32/api/fibersapi/nf-fibersapi-flsgetvalue',claim='FLSreturns a callingfiber slot;doesnotestablish activegamefiberuse.'),dict(url='https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-tlsgetvalue',claim='TLSreturns a callingthread slot andsets last-error;normalnativegetter explicitly restores its captured value.'),dict(url='https://learn.microsoft.com/en-us/windows/win32/api/heapapi/nf-heapapi-heapcreate',claim='Creates privateheap;maximum0 permitsgrowth. APIcontractdoesnotprove actualhandle/lifetime/nonalias or completeCRTstartup.')],scope='PrimaryMicrosoftdocs;shortparaphrasesonly,no originalprocess/APIexecution.'))
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==63
    d.update(document_version=64,session_status='755heapproducer/selectedFLS-TLSlookup validated:533syntheticassertions/105cases,2fixednativejobs6exports(5functions+1callerfragment)/40safetychecks/all8ownedprocessesretired. NEW R11selectedCRTseedownercontinuity unfinished;R09/R10retained.121known/38scopedDONE/83outstanding/15blocked;82+1new-0closed=83;graphunestablished. Runtime753Bunchanged;normalstring/recordeffects next,notwholegenerationfailuregraph.')
    for row in d['requirements']:
        if row['id'] in ('A16','A18','M02','G08','R02','R03','R09','U03','U04','X08'):
            row['evidence'].append('Doc/NativeThreadHeap755.md')
            row['stages']['component']+=';755533numericassertions/105cases verifywarmselectedFLS/TLSlookup/cachefill/last-error/ABI andheapwordpublication/checkedfrontiers;all16startupavailabilitymasks.2fixedjobs6exports(fivefunctions+callerfragment)/40safetychecks/all8ownedprocessesretired. SyntheticAPIs,notliveOS/heap/CRTbootstrap/wholecallerpreservation'
            row['stages']['implementation']+=';755heap5CD5E0producer568B19andcallercheck located;55DA96normalwarmlookup preserveslast-error. TLSfunctioncache differsfromselectedFLS/TLSobjectslot. NEW R11seed+14initialization/consumers andnative-vs-canonicalRNGcontinuityunfinished;M02pureencodingproofunchanged,notRNGcontinuitygrant. ColdCRT/error/destructor/lifetime graphseparatefromnormal-path effectjoin'
            row['stages']['integration']+=';runtime753Bunchanged/source-binarypinsstable;no newUnity/frames. Normalstringassignment40AA90/recordinsertion40AF50/40AB90callee effectsremainbeforefullcallerpreservation/B7;no adoption/gameplay grant'
    assert not any(x['id']=='R11' for x in d['requirements'])
    d['requirements'].append(dict(id='R11',group='runtime ownership',state='unfinished',target_level='integration',introduced_session=d['session'],revealed_by=['G08','M02','R02','R03','U03','A18'],blocking_dependencies=[],requirement='Establish ownership, seed/draw ordering and continuation/persistence relevance of the selected fiber/thread CRT state+14 consumed by index allocation409D50, VM construction413E50 and host-pump entry411A40; distinguish TLS getter-function cache from FLS/TLS data and canonical RandomState. Do not invent a serializer owner, substitute seed1 after startup, add draws or assume this is automatically a B7 prerequisite.',stages=dict(implementation='New concrete selected-storage RNG dependency.55D9E2writes1at+14;558368updates it;413E50also calls558356seedsetter. No runtimeowner introduced or unsupportedstateapplied',component='755nativeproducer/selector/consumerjoin andkernel/FLSmetadata verified;533testscoverlookup/selection/heap,not actualRNGcontinuity. Earlier75415bitdomainproofretained;TLS/FLSmode/currentfiber/lifetime notobserved',integration='Unverified. NativeCRTseed/sharedconsumers andcanonicalRandomState relationship,bootstrapdraws andloadcontinuation remainunestablished. RawM02integerprojectionDONEdoesnotclosethisrow',gameplay='Notaccepted;deterministicresumedRNG/timing/gameplay remainsG08/E04gated'),evidence=['Doc/NativeThreadHeap755.md','Doc/NativeLoadAllocation754.md']))
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save755.md').open('a',encoding='utf-8') as f:f.write('\n755A/Bpassed:6exports(fivefunctions+callerfragment),40safetychecks/all8ownedprocessesretired.533syntheticassertions/105cases verifywarmlookup/last-error/heappublication/selectedFLS-TLSmatrix,notactualOS/heap/fullCRTstartup. NEW R11seedowner/continuityunfinished. See [755](../../../NativeThreadHeap755.md).\n')
    print(json.dumps(dict(status='PREPARED_V64',exports=len(functions),instructions=sum(x['instructions'] for x in functions),checks=533,known=121,outstanding=83,new=1)))
def seal():
    prior=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'checklist-before.json');assert d['document_version']==64
    a={x['id']:x for x in before['requirements']};b={x['id']:x for x in d['requirements']};assert set(b)-set(a)=={'R11'} and set(a)<=set(b)
    assert all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    for x in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/x['path'])==x['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DATfullhash/STH54byteheader+length/INI+slotpins only;noSTHpixels.'))
    for folder,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeThreadHeap755.md',))]:
        dest=OUT/folder;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save755')};assert len(failures)==1;create(OUT/'ReviewA/failures755.json',failures)
    scope='755fixednativeheapproducer/callercheck andselectedFLS-TLSwarmlookup/cache/last-error contracts narrowed.533syntheticassertions/105cases;2staticjobs6exports(fivefunctions+onecallerfragment)/40safetychecks/all8ownedprocessesretired. Actualcodevalidatespreviousheapbytecandidates;unknownCRTbootstrap/error/destructor/OS/lifetime remainsseparate.'
    limits='NEW R11selectedfiber/threadCRTseedowner/consumerordering/continuationunfinished;notinventedGameSessionstate/serializationordraws/automaticB7prerequisite. All120oldIDs/states/targets/discoveryparentsretained;v64:121known/38scopedDONE/83outstanding/15blocked;82+1new-0closed=83;graphunestablished. No runtimechange/newUnity/frames;753Bsource/binarypinsstable withprior13-siteplan/privateprefix/B7guard scopeonly. R08/R09/R10/string/record/resource/graphics/clock/backend/fullcallback/AE/outcome/adoption/gameplay/writes/2s/hard33msgatesopen. Oneimport-preflightfailurepreserved/corrected;nativejobs/numericsuitespassed. User709Cunchanged.'
    n=read(OUT/'native-review-A.json');refs=[p for p in OUT.iterdir() if p.is_file()]
    for folder in ('ChecklistA','ReviewA','ThreadHeapA','StartupA'):refs+=list((OUT/folder).iterdir())
    refs += [ROOT/x['path'] for x in n['functions']+n['seedConsumers']]+[ATT/i/'result.json' for i in NATIVE+SAFETY]+[Path(__file__),ROOT/'Tools/Artifacts/Save754/component-result-A.json']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_HEAP_SELECTED_STORAGE',scope=scope,limitations=limits,checks=dict(warmThreadHeap=292,startupSelection=241,nativeSafety=40),cases=105,nativeInstructions=n['instructions'],headlessAssemblySha256=prior['headlessAssemblySha256'],unityAssemblySha256=prior['unityAssemblySha256'],metrics=dict(known=121,scopedDone=38,outstandingStart=82,outstandingEnd=83,new=1,closed=0,blocked=15,retainedFailures=1),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(refs)]))
    rel=p.relative_to(ROOT).as_posix();identity=sha(p);meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save755 heap and selected CRT storage',manifest=rel,sha256=identity,scope=scope,stages=dict(native='Sixexports/fivefunctions+callerfragment;heap/TLS/FLSproducers/selectors/seedconsumersreviewed',oracle='Numericprojection/syntheticAPIs andall16availabilitymasks;notnativeCPU/OS',managed='Verificationtoolingonly;runtime753Bunchanged',unity='Notrerun;753Bsource/binarypinsverified',production='Shippingload/writes/adoptiondisabled;user709Cunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save755 heap/selected CRT storage',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',sha256=identity,metrics=dict(known=121,outstanding=83,new=1))))
def publish():
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/x['path'])==x['sha256'] for x in d['evidence']);identity=sha(p)
    line='Codex755 (2026-10-27): '+d['scope']+' '+d['limitations']+' Agent test:533numericassertions/105cases andtwofixednativejobs;notliveheap/TLS/nativeCPU. Current User test optional:existing709C Workshop Mode→System→Save/Loadpages→Return,menusonly. Next:joinnormalheap/lookupcontractstomode3stringassignment40AA90/recordinsertion40AF50/40AB90effects,keepingcoldCRT/R11separate. See Doc/NativeThreadHeap755.md andfull Doc/SaveLoadChecklist.md.'
    for rel,marker,text in [('Doc/Plan.md','Codex755 (',line),('Doc/Game Systems/ResearchIndex.md','Heap and selected CRT storage755','[Heap and selected CRT storage755](../NativeThreadHeap755.md): '+line)]:
        path=ROOT/rel;s=path.read_text(encoding='utf-8-sig');assert marker not in s;first,_,rest=s.partition('\n');path.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
        record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='533syntheticassertions/105cases,40safetychecks/twofixednativejobs/sixexports/fivefunctions+callerfragment/all8ownedprocessesretired.121known/38scopedDONE/83outstanding/15blocked;82+1new-0closed=83. All120priorrequirementstates/targets/parentsretained;753Bsource/binarypinsstable.',unknowns=d['limitations']+' Earlierthread-stateshorthandrefined:selectedFLS/TLSobjectvsTLSfunctioncache;nogamefiberuseassumed. No subagent used.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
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
