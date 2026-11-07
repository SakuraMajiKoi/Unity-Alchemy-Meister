"""Version retained requirements, seal scoped helper evidence, publish own records."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
JOBS=('f179960892d54dbd9dcd5a1fa49b034d','521ab4d41dd440a2a21944d58cf783cc');SAFETY=('3ad0bcfa483246099da4c0bc9f9f5651','5b0e89d1f13d497e93772cba373becde');STAGES=('HelpersA','GrowthA','GrowthB','AllocatorA')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    prior=read(ROOT/'Tools/Artifacts/Save755/component-result-A.json');assert all(sha(ROOT/e['path'])==e['sha256'] for e in prior['evidence'])
    for stage in (ROOT/'Tools/Artifacts/Save753/HeadlessA',ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B'):
        assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(stage/'intent.json')['sources'])
    assert sha(ROOT/'Tools/Artifacts/Save753/HeadlessA/Build/CombatBoundaryProbe.dll')==prior['headlessAssemblySha256']
    assert sha(ROOT/'Tools/Artifacts/Frontend576/CodexLoad753B/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==prior['unityAssemblySha256']
    for stage in STAGES:
        assert read(OUT/stage/'result.json')['status'].startswith('PASS_SCOPED')
        assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(OUT/stage/'intent.json')['pins'])
    return prior
def prepare():
    verify();review=read(OUT/'native-review-A.json');functions=review['functions'];folder=ATT/JOBS[1];job=read(folder/'result.json');parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
    for f in job['acceptance']['functions']:
        p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches'];functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c))
    for ident in JOBS:
        d=read(ATT/ident/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4
    for ident in SAFETY:assert read(ATT/ident/'result.json')['status']=='PASS' and read(ATT/ident/'result.json')['tests']==20
    results=[read(OUT/stage/'result.json') for stage in STAGES];checks=sum(d['checks'] for d in results);cases=sum(d['cases'] for d in results);assert checks==257825 and cases==7121
    create(OUT/'native-review-B.json',dict(status='PASS_SCOPED_NORMAL_STRING_TREE',functions=functions,instructions=sum(f['instructions'] for f in functions),newInstructions=127,safetyChecks=40,retiredProcesses=8,checks=checks,cases=cases,visitedInstructions=len({a for d in results for a in d['visited']}),joins=review['findings'],scope='Ninefunctions;normal numeric contracts withsyntheticallocation/free/copy;notliveheap/CPU/allaliases/error/lifetime/wholecallerpreservation. Aretained;Baddsactual408F40andnullfrontiers.'))
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==64 and len(d['requirements'])==121;d['document_version']=65;d['session']='20261027-756'
    for row in d['requirements']:
        if row['id'] in ('M05','M07','X08','R02','A16','L03','U04'):
            row['stages']['component']+=';756normal string/tree helpercontracts:257825syntheticassertions/7121cases,9numericfunctions675instructions(127new),40safetychecks/all8ownedprocessesretired. Mode3clearedstringaliasbranch empty;capacity/terminator/allocationwrapper andsignedtree/rawpayload/duplicate-retention verified withininitializedsyntheticownership. Actualheapaliases/lifetime/caller/resource/virtual/clock/backend/error closure remainseparate;no requirementclosed'
            row['evidence'].append('Doc/NativeStringRecord756.md')
    d['session_status']='756normal string/growth/record/tree contracts narrowed;257825assertions/7121cases,2freshstaticjobs127newinstructions/40safetychecks/all8processesretired.121known/38scopedDONE/83outstanding/15blocked;83+0new-0closed=83. All prior states/targets/discoveryparents retained;graphunestablished. Runtime753B/B7unchanged;candidate/caller ownership binding stillrequired.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('PREPARED v65;all121requirements retained;83outstanding/0new/0closed.')
def seal():
    prior=verify();before=read(OUT/'checklist-before.json');d=read(ROOT/'Doc/SaveLoadChecklist.json');a={x['id']:x for x in before['requirements']};b={x['id']:x for x in d['requirements']};assert d['document_version']==65 and set(a)==set(b)
    assert all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    for e in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/e['path'])==e['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for e in sth:
        p=ROOT/e['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==e['headerSha256']
        assert p.stat().st_size==e['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DAT fullhash;STH54header+lengthonly;INI/slotpins;no thumbnailpixels.'))
    for directory,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeStringRecord756.md',))]:
        dest=OUT/directory;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save756')};assert len(failures)==1;create(OUT/'ReviewA/failures756.json',failures)
    scope='756normalmode3stringassignment/growthandgraphicsrecordconstruction/signedtreeinsertion narrowed.257825syntheticassertions/7121cases;747treeorders;9functions675listed/597visitedinstructions,127new. Twofixedstaticjobs/40safetychecks/all8ownedprocessesretired. Loaderbool0/185DWORDpayload/stackABIjoined. Clearedstringaliasbranch empty;actual408F40normalwrapperbodytested;nullallocationstopsexplicitlybeforeexceptionconstruction.'
    limits='Initializedsyntheticallocator/free/copy contracts do not prove actualheapalias/lifetime/error/unwind orwholecallerpreservation. Currentduplicate refusalretained. No runtimechange/newUnity/frames;753Bsource/binarypinsstable,private12instruction/B7guard scopeonly. Candidate/callerownership,remainingvirtual/resource/clock/backend/fullcallback/AE/outcome/adoption/resumedgameplay/writes/2s/hard33msremainopen. All121IDs/states/targets/discoveryparentsretained;v65:38scopedDONE/83outstanding/15blocked;83+0new-0closed=83;graphunestablished. Oneavoidableread-onlymissingfilenamefailurepreserved;nativejobs/numericsuitespassed. User709Cunchanged.'
    paths=[p for p in OUT.iterdir() if p.is_file()]
    for directory in (*STAGES,'ChecklistA','ReviewA'):paths+=list((OUT/directory).iterdir())
    paths += [ROOT/e['path'] for e in read(OUT/'native-review-B.json')['functions']]+[ATT/i/'result.json' for i in JOBS+SAFETY]+[ROOT/'Tools/Artifacts/Save755/component-result-A.json']
    paths += list((ROOT/'Tools/Automation').glob('*756*.py'))
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_STRING_RECORD',scope=scope,limitations=limits,checks=257825,cases=7121,safetyChecks=40,headlessAssemblySha256=prior['headlessAssemblySha256'],unityAssemblySha256=prior['unityAssemblySha256'],metrics=dict(known=121,scopedDone=38,outstandingStart=83,outstandingEnd=83,new=0,closed=0,blocked=15,retainedFailures=1),evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in dict.fromkeys(paths)]))
    identity=sha(p);rel=p.relative_to(ROOT).as_posix();meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta);m['boundaries'].append(dict(id='Save756 normal string/tree effects',manifest=rel,sha256=identity,scope=scope,stages=dict(native='Ninefunctionsnumeric;twofreshjobs/127newinstructions',oracle='257825assertions/7121cases;syntheticmemory/allocator/free/copy,notnativeCPU',managed='Verificationtoolingonly;753Bruntimeunchanged',unity='Notrerun;753Bsource/binarypinsverified',production='Shippingload/writes/adoptiondisabled;user709Cunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save756 normal string/tree effects',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8');print(json.dumps(dict(status='SEALED_SCOPED',sha256=identity,outstanding=83,new=0)))
def publish():
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence']);identity=sha(p)
    line='Codex756 (2026-10-27): '+d['scope']+' '+d['limitations']+' Agent test:257825numericassertions/7121cases+40safetychecks/twofixednativejobs. Current User test optional:existing709C Workshop Mode→System→Save/Loadpages→Return,menusonly. Next:bindnormalstring/treewrites toprivatecandidate/retainedcallerowners andresolve nextunprovednormal40FAA0receiverbeforeB7;retaincoldCRT/errorgraphsseparately. See Doc/NativeStringRecord756.md andfull Doc/SaveLoadChecklist.md.'
    for rel,marker,text in [('Doc/Plan.md','Codex756 (',line),('Doc/Game Systems/ResearchIndex.md','Normal string and record writes756','[Normal string and record writes756](../NativeStringRecord756.md): '+line)]:
        path=ROOT/rel;s=path.read_text(encoding='utf-8-sig');assert marker not in s;first,_,rest=s.partition('\n');path.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='257825syntheticassertions/7121cases,40safetychecks/twofixednativejobs/127newinstructions/all8processesretired. Ninefunctions675listedinstructions;597visited. All121priorstates/targets/parentsretained;83outstanding/0new/0closed.753Bsource/binarypinsstable.',unknowns=d['limitations']+' No subagent spawned.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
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
