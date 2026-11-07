"""Pin the VM retirement receiver and selected CRT registration wrappers."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/18f0a3c7807e4959abcc88ec7c236537';p=base/'result.json';d=read(p)
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/fed49e4f20634434aa86096dcb9fb44c/result.json';s=read(safety);g=read(OUT/'restoration-graph-S.json')
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['acceptance']['ghidra_version']=='12.1' and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];text=q.read_text();rows=parse(text);c=coverage(text)
    assert len(rows)==f['instructions'] and not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==88
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
assert not any(r['address']=='00413c40' for r in g['roots'])
g['roots'].append(dict(address='00413c40',role='VM constructor-proven vtable5761ECslot0 retirement receiver;deleting flagbit0',requirements=['R02','R04','R17','U03','U04']))
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-T.json',g)
create(OUT/'native-review-C.json',dict(status='PASS_SCOPED_COLLECTION_ONLY',functions=functions,instructions=88,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),findings=['413C40calls412CF0thenoptional556960deallocationifcallerflagbit0;returnsoriginalobject/ret4.', '55C207forwardslock8release561B7E;561C57locateslockslot5C69E8+8*index,conditionallyinitializes561B95/failure55C488,thenIAT574078.', '56058Bnullbasecalls55E2A1/errno16/55E24F,otherwiseIAT574190withheap5CD5E0/flags0/base.', '56053Dcalls55C998thenconditionalsleep/retrypolicy5CCD2C;notpureoneshotallocator.'],scope='Numeric normal CFG/pins only;nativeCRT/heap/locking/retry/exception/alias/caller/gameplayclosure remainsunproved. Runtimeunchanged.'))
print(json.dumps(dict(status='PASS_SCOPED_COLLECTION_ONLY',instructions=88,stats=g['indexStats'])))
