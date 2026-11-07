"""Join fixed startup/settings exports and retain the discovered fallback owner."""
from pathlib import Path
import hashlib,json,runpy,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
job=ATT/'a91d4fa8d45f408c8cab925ddd1f49a6';d=read(job/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
assert read(ATT/'2a22f34b011a409a9c99da5a8e74ca94'/'result.json')['tests']==20
g=read(ROOT/'Tools/Artifacts/Save760/restoration-graph-F.json');assert d['protected_input_sha256_after']==g['nativeImageSha256'];functions=[]
for f in d['acceptance']['functions']:
    p=job/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=coverage(p.read_text()),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
g['sourceJobs'].append(dict(path=(job/'result.json').relative_to(ROOT).as_posix(),sha256=sha(job/'result.json')))
prior=ATT/'4a3107e8147c4037b0dcf62f93d0bac2'/'result.json';assert any(j['path']==prior.relative_to(ROOT).as_posix() and j['sha256']==sha(prior) for j in g['sourceJobs'])
for address,role,requirements in [
    ('00472530','Native settings registry/source reader; retained complete numeric export',['M13','A04','F06','U02']),
    ('0046fe80','Native settings/path helper; semantic coverage pending',['M13','U02','U03']),
    ('00470400','Native settings export helper; semantic coverage pending',['M13','W06','U02']),
    ('0040c7c0','Shared/read-text writer and temporary/backup rotation caller',['W06','W08','U02']),
]:
    if not any(r['address']==address for r in g['roots']):g['roots'].append(dict(address=address,role=role,requirements=requirements,provenance=prior.relative_to(ROOT).as_posix()))
g.update(version=7,session='20261027-761');g['scope']+=' 761joins fourfreshstartup/configuration/lookup/vector functions andexistingregistry/path/writer roots. Processglobal shared-string fallback discovered;R12pending. No semantic/runtime/adoption acceptance.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-G.json',g)
startup=next(f for f in functions if f['address']=='0048f110');rows=parse((ROOT/startup['path']).read_text())
calls=[]
for i,(a,op,v) in enumerate(rows):
    if op=='CALL':calls.append(dict(at=a,operand=v,prior=[dict(at=x,op=o,operand=q) for x,o,q in rows[max(0,i-5):i]]))
create(OUT/'startup-call-inventory-A.json',dict(status='NUMERIC_CALL_INVENTORY_NOT_SEMANTIC_PROOF',source=startup,callSites=calls,scope='Bounded numeric setup rows only;arguments,virtual receivers,branch feasibility,resource lifetimes and actual startup still require review.'))
lookup=next(f for f in functions if f['address']=='00424550');by={a:(op,v) for a,op,v in parse((ROOT/lookup['path']).read_text())}
expected={'00424580':('TEST','byte ptr [0x005c8c58],AL'),'00424588':('OR','dword ptr [0x005c8c58],EAX'),
 '0042459a':('MOV','dword ptr [0x005c8c50],0xf'),'004245a4':('MOV','dword ptr [0x005c8c4c],0x0'),
 '004245ae':('MOV','byte ptr [0x005c8c3c],0x0'),'004245b5':('CALL','0x00557eed'),
 '004245e2':('LEA','ECX,[ESI + 0x464]'),'004245e8':('CALL','0x00424040'),'004245f1':('MOV','EAX,0x5c8c3c')}
assert all(by[k]==v for k,v in expected.items())
create(OUT/'native-review-A.json',dict(status='PASS_SCOPED_FIXED_EXPORT_REVIEW',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=20,ownedProcessesRetired=4,
    newRequirement=dict(id='R12',revealedBy=['M09','R02','R04','U03','U04','V10'],evidence=lookup,
        contract='Establish shared-string missing-value singleton/guard5C8C3C/5C8C58 cold/warm initialization,atexit registration557EED/573290,consumer alias/read-only behavior and retirement before using lookup in private-candidate caller-isolation proof. Do not invent a persisted owner or substitute initialized-global knownness.'),
    observations='424550formats typed key andqueriescontext+464;missingentry returnsprocessglobalCString5C8C3C. Guardlowbit initializedonce;length0/capacity15/terminator0;557EEDregisters573290 cleanup. Coldfirstusehasprocesswidewrites distinctfromR10unwindnotifications. Warmlookupstill usesnative map/string helpercontracts. No actual atexit/OS/nativeCPU execution.',
    scope='Fourstaticnumericexports1998instructions. Wholeconstructor/defaults/startup/configuration/registry/lookup semantics remain unassessed beyond explicit pinned observations;graphGnotcomplete. Runtime759B/user709Cunchanged.'))
print(json.dumps(dict(status='PASS_SCOPED_FIXED_EXPORT_REVIEW',instructions=sum(f['instructions'] for f in functions),roots=len(g['roots']),stats=g['indexStats'],newRequirement='R12',coverage=[dict(address=f['address'],fallOff=f['coverage']['fallOff'],outside=f['coverage']['outsideConditionalBranches'],indirect=len(f['coverage']['indirectBranches'])) for f in functions])))
