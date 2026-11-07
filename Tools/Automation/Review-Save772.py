"""Collect fixed native evidence without promoting semantic acceptance."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save772';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/36d74c414e234014870cf03d434f33d6';p=base/'result.json';d=read(p)
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51d8dde757fa445a95daaee3de22bfa5/result.json';s=read(safety);g=read(OUT/'before-SaveLoadRestorationGraph.json')
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions']
    functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==63
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create('restoration-graph-V.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_COLLECTION_ONLY',functions=functions,instructions=63,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),scope='Fixed numeric bodies/pins only. 44C8B0 sets vtable;561C4E releases lock10 via561B7E;5604AC allocation retry;55E25F error conversion table remains data dependency. No native API execution, cold/error closure, runtime adoption or gameplay acceptance.'))
print(json.dumps(dict(status='PASS_SCOPED_COLLECTION_ONLY',instructions=63,stats=g['indexStats'])))
