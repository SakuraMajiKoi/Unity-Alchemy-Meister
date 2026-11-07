"""Seal numeric array-unwind findings without promoting native-load acceptance."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
native=['93decd6477b44a54b1e5de55bc6c9d4c','92da1bbe4f8c4a95957aad5c70d46c62','cddb5c6e52d647c89a2c17b00a339ba8','de0020cd04c84d12b3195bcd2e5f57a5']
safety=['01758654748541c7aef743d4b8285cdc','514cbf3f3acd4486beae6d7a393e8f22','fc1fc3143de345d9b2cef82ae58cb895','172eb60832514f41bae39990dd036909']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];functions=[];unique={};retired=0
for ident in native:
    folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['acceptance']['repeat_equal']
    retired+=d['process']['total_owned_processes']
    for f in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text(encoding='utf-8'));assert len(rows)==f['instructions']
        for a,op,v in rows:
            if a in unique:assert unique[a]==(op,v),'Native overlapping instructions disagree'
            unique[a]=(op,v)
        functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
for ident in safety:assert read(ATT/ident/'result.json')['tests']==20
tests={}
for stage in ('UnwindA','DispatchA','LocalUnwindA'):
    d=read(OUT/stage/'result.json');assert d['status'].startswith('PASS_SCOPED')
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(OUT/stage/'intent.json')['sources'])
    tests[stage]={k:d[k] for k in ('status','checks','cases','scope')}
assert sum(x['checks'] for x in tests.values())==143301 and sum(x['cases'] for x in tests.values())==20710
create(OUT/'native-review-A.json',dict(status='SCOPED_ARRAY_UNWIND_REVIEW',functions=functions,listedInstructions=sum(x['instructions'] for x in functions),distinctInstructions=len(unique),nativeJobs=native,safetyJobs=safety,safetyChecks=80,ownedProcessesRetired=retired,tests=tests,
    findings={
    'scopes':'Exactly84bytes/three7DWORDrecords. HeaderGSoffset-2 bypassesGScheck;EHcookieoffsets-52/-44/-48match actual numericprologues. Level0parent-2;walkerfilter558253,ctorfinally55833E,dtorfinally5582D9. Metadata isnot arbitraryprocessmemory.',
    'search':'560620 tests flagbyte&66;nonunwind search skipsfilter0,andwalker nonCPP filterreturns0. CPPcodeE06D7363reaches55DDD3termination-intent helper. No positivefilter for these fixedscopes before unknowntermination;generic59ED80callback/56A950/56BD82/56BD69 not reached,not assumedzero/harmless.',
    'localunwind':'56BC60 publishesparentlevel beforefinally;filter-nonzero scope skipsfinally. Filter0 dispatches55B905withphase101 then55B924CALL EAX. Knownfinally calls558230reversewalker;remainingcount/pointer advancebeforedestructor. Temporarylocalguard andwalker FSchain restoreon modeledsuccessfulcleanup.',
    'processglobal':'55B905writes5C6808=phase,5C6804=code,5C680C=frame. No consumer/lifetime/privateownership proof. NEW R10 revealedbyR09/R02/U04/A16;exception-route dependency,not automatically anothernormal-success B7prerequisite.',
    'guard':'56BCF0 checks recordflags&6;matchingroute validatescookie and recursivelycalls56BC60usingtemporaryguardstoredarguments,thenwritesdispatcheroutput/disposition3. Reviewednumeric21rows;not exercisedbyLocalUnwindA or claimed OSexceptiondelivery.',
    'termination':'55DDD3callsTLS55DB0F,optionalTLS+78callback,then566C02fallback. Nonreturn/sideeffects not proven. Cookiefailure556EAEjumps55DEBC. Neverexecute realtermination or inventsuccessfulfailurecontinuation.',
    'sectionvalidation':'56A950usesimage/sectionhelpers56A8C0/56A900. Successfulsectionlookup eventuallyMOV EAX1afterSHR;do not inferreadonlyvalidation fromCRTnaming.'},
    remaining={'R09':['Actual409850/409870allocation/alias/lifetime/failureeffects','OSexceptiondelivery and56BCF0reentry','55DDD3 TLS55DB0F/callbackslot78/fallback566C02 andcookiefailure55DEBC','Genericpositivefilter validation/globalunwind/handlertransfer remainoutsidefixedscopeproof'],
    'R10':['Consumers/owner/lifetime of5C6800record','Exceptional/privatecandidate failureisolation andnative-vs-port policy','Persistence relevance unknown;do notinvent GameSessionowner'],
    'A16':['Twelve remaining normal-loader bufferextent/aliaspreconditions','Othernormalcallees/resource/backend/clock preservation','B7/AE/fullcallback/privatevalidation/adoption/gameplay/writer/performance gates']},
    scope='FourfixedstaticGhidrajobs/numericexports/decompilerhashes;syntheticinstructionprojection,not originalCPU/OS/fullerrorgraph/nativecallerpreservation or actual resumedgameplay. R09notclosed;no runtimeC#change/newUnity/newframes.'))
print(json.dumps(dict(status='REVIEWED_SCOPED',functions=len(functions),listedInstructions=sum(x['instructions'] for x in functions),distinctInstructions=len(unique),checks=143301,cases=20710,safety=80,ownedProcessesRetired=retired)))
