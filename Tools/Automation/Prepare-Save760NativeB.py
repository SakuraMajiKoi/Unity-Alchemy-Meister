"""Fixed map-reset, growth, copy and lookup dependencies from completed760A."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save760'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
job=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/fcc3427008c142e09c97fdf28e7bb5de'
d=json.loads((job/'result.json').read_text());assert d['status']=='PASS' and d['process']['active_processes_after']==0
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];calls=set()
for f in d['acceptance']['functions']:
    p=job/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256']
    calls|={v[2:].zfill(8) for _,op,v in parse(p.read_text()) if op=='CALL' and v.startswith('0x')}
targets=['0042cd60','0040aeb0','00413b80','0046f420','0046f4f0','0046f1f0','0042db70','0040a940']
assert set(targets[1:])<=calls
catalog=ROOT/'Doc/Game Systems/OpcodeInventory.json';ops=json.loads(catalog.read_text())['rows']
assert any(r['opcode']==0x1aa and r['native_handler'].lower()=='0x0042cd60' for r in ops)
old='0x46f690L,0x46f570L,0x42de80L,0x413d40L,0x42dfe0L,0x428bd0L,0x42e060L'
array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save760a.py','NativeSave760A.java','test_save760a.py'):
    s=(HERE/name).read_text().replace('760a','760b').replace('760A','760B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    with (HERE/name.replace('760a','760b').replace('760A','760B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save760a.json').read_text());p['operation']='native-save760b'
p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save760b.py','owned_job.py','NativeSave760B.java')}
with (HERE/'profile_save760b.json').open('x',encoding='utf-8') as f:json.dump(p,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sourceJob=dict(path=(job/'result.json').relative_to(ROOT).as_posix(),sha256=sha(job/'result.json')),catalogSha256=sha(catalog),
    delta='Reviewed760A names/array only. Seven pinned direct callees plus catalog1AAhandler. All existing source/input/install/quarantine/ownership/freshproject/25percentCPU/2GiBjob/1GiBheap/600s/8192byte/4096instruction/two30sdecompile limits retained.20 safety checks required. No arbitrary targets/native execution.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save760b.py','NativeSave760B.java','test_save760b.py','profile_save760b.json','owned_job.py')])
with (OUT/'native-operation-review-C.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
p=HERE/'Save760.md';p.write_text(p.read_text()+'\n760B fixes42CD60catalog1AAlookup plus seven760A direct map/string/reset callees40AEB0/413B80/46F420/46F4F0/46F1F0/42DB70/40A940. Reviewed names/array delta only;all preceding limits/20 safetychecks unchanged. ReviewC pins in Save760.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save760b`** map/string/lifetime dependencies under [Save760](Save760.md): sevenpinned760Adirectcallees plus catalog1AAlookup;reviewed760A names/array delta,all limits/20safetychecks unchanged. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('760B prepared; eight fixed shared/read-text map dependencies, safety checks required.')
