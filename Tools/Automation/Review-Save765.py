"""Join accepted constructor/upload/log exports and explicit numeric vtable roots."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts';read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=read(OUT/'before-SaveLoadRestorationGraph.json');parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for job,safety in [('91ed0f7238ff424698b42ca6582d52dd','2cf6b9ce6b9c4a0b96df29de8458ff2e'),('ae9dcafb3f384a28a4d94db174aeec6b','9e0b7838e6d64c1793ab9d418baf3065')]:
    p=ATT/job/'result.json';d=read(p);s=read(ATT/safety/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0 and s['status']=='PASS' and s['tests']==20 and d['protected_input_sha256_after']==g['nativeImageSha256']
    g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    for f in d['acceptance']['functions']:
        q=p.parent/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions']
        c=coverage(q.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
        functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],globalOperands=sorted(set(v for _,_,v in rows if '[0x' in v))))
vt=OUT/'native-vtables-A.json';bindings=[]
for table in read(vt)['tables']:
    for slot,role in [(0,'deleting destructor'),(7,'47B700 virtual upload receiver')]:
        address=table['targets'][slot]
        bindings.append(dict(table=table['address'],slotByteOffset=slot*4,target=address,evidence=dict(path=vt.relative_to(ROOT).as_posix(),sha256=sha(vt)),scope='Fixedtablepointer only;receiver/ABI/type/lifetime/error contracts independently unverified.'))
        if not any(r['address']==address for r in g['roots']):g['roots'].append(dict(address=address,role='765secondarysurface '+role,requirements=['X04','X10','R02','R04','U03','U04'],provenance=vt.relative_to(ROOT).as_posix()))
g.update(version=10,session='20261027-765');g['virtualBindings']=g.get('virtualBindings',[])+bindings
g['scope']+=' 765eightconstructor/upload/errorreceiverexports andfourfixedvtablebindings;normal-call graph still overapproximate,virtual/alias/error/OS semantics notclosed. Full102instruction630000export reused;prior44EC27missingclaimremainswithdrawn.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-J.json',g)
create('native-review-AB.json',dict(status='PASS_SCOPED_CONSTRUCTOR_UPLOAD_ERROR_INVENTORY',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=40,ownedProcessesRetired=8,virtualBindings=bindings,
    constructor='46AF00calls4034C0,sets57E420vtable,retainsrenderer438/slot408andzeros40C/43C/440/444/448/44C;otherobjectbytesnotinitialized by these bodies.4334F0derivesit,sets5782B4andzeros450/454/458.4034C0sets574848andprocessglobalerror-reporterpointer5C7BC0atobject+4.',
    destructors='433640/46CC20call433560/46CB70thenfree556960onlywhenlowflagbit1;actualdestructor bodies stillmissing. Constructor/unwind/heapaliases remainexplicit.',
    uploads='4321D0(1137instructions)/46B470(1029)callslot0Ccreate,consultglobal5B5828pixeldepth,palette/bit-depth/conversionloops,copy556EF0andvirtualsurface-lock/unlock calls. Fullbranch/width/pitch/alpha/error/receiver/effectsemantics unreviewed;notnativeuploadorclockpreservationacceptance. Largebodycoverage isnotsemanticcoverage.',
    errors='4034E0dereferencesobject+4then tails476650. New4034C0pins thatpointerto5C7BC0globalreporter.476650mayinvokehook410/flag420;431C00logs throughreporter+4WriteFileunlesshandle-1. Globalreporterinitialization/consumers/callback/handlelifetime anderror-pathprivateisolation are a newlydistinctR14dependency;no persistedgameowner inferred.',
    newRequirement=dict(id='R14',revealedBy=['R04','X10','R13','U03','U04'],contract='Establish process-global error-reporter5C7BC0 initialization,callback410/flag420/file-handle+4 ownership and consumers/retirement;bound error-path writes/notifications andprivate-candidate failureisolation. Do not infer defaults,no-operrors,noreturn behavior or a persistedgameplayowner.'),
    existingDependencies=['R13canonicalVFSopenfailurefallback and globalpatchscratch','R08source-reader410/40C/408clockowner','X10surfacevirtualABI/pixel/allocation/error/alias effects'],
    scope='NativeA/B100+2198=2298numericinstructions;40safetychecks/all8ownedprocessesretired.240patch+128logsyntheticchecks pass;no nativeAPI/resourcepayload/renderer/clock/Unity/runtimeadoption execution. Runtime764A/user709Cunchanged. RequirementR14mustbeversionedbeforeacceptance;alloldrequirementsretained.'))
print(json.dumps(dict(status='PASS_SCOPED_CONSTRUCTOR_UPLOAD_ERROR_INVENTORY',instructions=sum(f['instructions'] for f in functions),roots=len(g['roots']),stats=g['indexStats'],newDependency='R14')))
