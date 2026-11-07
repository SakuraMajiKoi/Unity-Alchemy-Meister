"""Join fixed direct surface helpers without promoting semantic coverage."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=json.loads((OUT/'restoration-graph-K.json').read_text());base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/3b4c8d7ddf7e4d1da112d6c17624510e'
d=json.loads((base/'result.json').read_text());s=json.loads((base.parent/'5d7748e346674d15933b166ac1ade003/result.json').read_text())
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
g['scope']+=' 765D210numericinstructions:46B1B0counterdecrement/COMrelease,4034D0vtablereset,490DFEnestedcreationandthreevectorhelpers;externaldevice/counters/allocation/exceptiondependenciesremainopen.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-L.json',g)
create('native-review-D.json',dict(status='PASS_SCOPED_SURFACE_HELPERS',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=20,ownedProcessesRetired=4,scope='46B1B0conditionally subtracts same signed-truncated product/8 from5C97A8(modes1/2)else5C97AC,then interface40Cslot8 release/zero. Uses currentglobal5B5828,so creation/retirementdepthchanges require ownership proof.4034D0onlyresetsvtable574848.490DFEvalidatesdevice/outputpointers,normalizesusage-1to0,calls490DD7argumentadjusterthen deviceslot5C;negativeHRESULTpropagates,nonnegativenormalizeszero. Threevectorhelpersretainedforpreconditions/aliasreview. No nativeGPU/actualcounterlifetime/nativealias/unwind/CPUorloadacceptance.'))
find=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'];admission=find(['00431800','004304c0','00430500','00431690','00490dd7'],OUT/'restoration-graph-L.json');create('accepted-export-admission-E.json',admission)
print(json.dumps(dict(status='PASS_SCOPED_SURFACE_HELPERS',instructions=sum(f['instructions'] for f in functions),stats=g['indexStats'],nextAdmission=admission['addresses'])))
