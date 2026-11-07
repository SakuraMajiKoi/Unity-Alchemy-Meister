"""Admit completed fixed creation/destruction export and explicit creation vtable roots."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=read(OUT/'restoration-graph-J.json');base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/80f22ce3f9264f239415eac3b7c01a23'
d=read(base/'result.json');s=read(base.parent/'8a7786bd1fbb455d9dbb82ef1a1dd9b0/result.json')
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions']
    c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],globalOperands=sorted(set(v for _,_,v in rows if '[0x' in v))))
vt=OUT/'native-vtables-A.json'
for table in read(vt)['tables']:
    address=table['targets'][3];g['virtualBindings'].append(dict(table=table['address'],slotByteOffset=12,target=address,evidence=dict(path=vt.relative_to(ROOT).as_posix(),sha256=sha(vt)),scope='Creation slot pointer only; full external surface/device/global/exception contracts remain open.'))
    if not any(r['address']==address for r in g['roots']):g['roots'].append(dict(address=address,role='765secondarysurface creation receiver',requirements=['X04','X10','R02','R04','U03','U04'],provenance=vt.relative_to(ROOT).as_posix()))
g['scope']+=' 765Cfourcreation/destructionbodies516instructions:externaldevice/globalcounters/vector/cleanupdependenciesremainopen.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create('restoration-graph-K.json',g)
create('native-review-C.json',dict(status='PASS_SCOPED_CREATION_DESTRUCTION_INVENTORY',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=20,ownedProcessesRetired=4,
    derivedDestructor='433560iterates450..454 child pointers, invokes deleting slot0(1), nulls slots, frees vector450 and zeros450/454/458 before46CB70. Signed count arithmetic, vector mutation/reentrancy/unwind still require preconditions.',
    baseDestructor='46CB70calls46B1B0, releases interfaces43C/444 through slot8, deletes448 via557251, zeros these pointers then4034D0. Actual external release/accounting/error behavior unproved.',
    baseCreation='46B020calls ownslot10 before490DFE surface creation. Nonzero490DFEresult exits;zero reads createdinterface slot44 metadata, sets dimensions410/414/type418/rect41C..428/pitch430/434, increments process-global5C97A8 for modes1/2 else5C97AC by signed-truncated product/8, resets42C. 490DFE ABI, output initialization, slot44 return handling and counters need separate proof.',
    derivedCreation='433670deletes old children then partitions dimensions using signedIDIVglobal5B552C, allocates450-byte basechildren, computes slot408*10000+tileordinal, appends vector and calls childslot0C(width,height,0). Nonzerochildresultreturns immediately leavingpartialvector. Overflow/allocation/zero-divisor/negativeinput/vector/unwind/globalinit notaccepted.',
    scope='Four pinned bounded numeric exports and direct CFG inventory only; no native device API/resource payload/runtime load execution or semantic completeness claim.'))
find=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find']
create('accepted-export-admission-D.json',find(['0046b1b0','00490dfe','004034d0','00557251','0040a4c0','00433490','0046a3d0'],OUT/'restoration-graph-K.json'))
print(json.dumps(dict(status='PASS_SCOPED_CREATION_DESTRUCTION_INVENTORY',instructions=sum(f['instructions'] for f in functions),roots=len(g['roots']),stats=g['indexStats'])))
