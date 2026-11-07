"""Fixed shared/read-text dependency batch; retain all trusted-mode limits."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2]
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
OUT=ROOT/'Tools/Artifacts/Save760'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
targets=['0046f690','0046f570','0042de80','00413d40','0042dfe0','00428bd0','0042e060']
graph=OUT/'restoration-graph-D.json';d=json.loads(graph.read_text())
assert all(any(n['address']==a for n in d['nodes']) for a in targets)
assert all(any(e.get('target')==a for e in d['edges']) or any(r['address']==a for r in d['roots']) for a in targets)
array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
old='0x428900L,0x428a70L,0x428c50L,0x428d30L,0x428e80L,0x428fb0L,0x418360L,0x416f10L'
for name in ('launcher_save758a.py','NativeSave758A.java','test_save758a.py'):
    s=(HERE/name).read_text().replace('758a','760a').replace('758A','760A')
    if name.endswith('.java'):
        assert old in s;s=s.replace(old,array)
    with (HERE/name.replace('758a','760a').replace('758A','760A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save758a.json').read_text());p['operation']='native-save760a'
p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save760a.py','owned_job.py','NativeSave760A.java')}
with (HERE/'profile_save760a.json').open('x',encoding='utf-8') as f:json.dump(p,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path=graph.relative_to(ROOT).as_posix(),sha256=sha(graph)),
    delta='758A fixed names/target array only. Shared map reserve/update handlers and read-text constructor/insertion from retained pinned root/direct-call provenance. No dynamic targets/native execution. Same8192byte/4096instruction/two30sdecompile/source/install/input/research/quarantine/freshjob/resource limits;20safetychecks required.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save760a.py','NativeSave760A.java','test_save760a.py','profile_save760a.json','owned_job.py')])
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
with (HERE/'Save760.md').open('x',encoding='utf-8') as f:f.write('# Shared/read-text domain investigation760\n\nFixed760A roots46F690/46F570/42DE80/413D40/42DFE0/428BD0/42E060 from graphD native constructor/direct-call and retained710shared-key provenance. Reviewed758A names/target-array-only delta retains every trusted-mode gate,20 safety checks,8192bytes/4096instructions perfunction,two30sdecompiles,numeric output only,fresh bounded owned job. No arbitrary target, original execution, semantic or adoption grant. Review pins:Tools/Artifacts/Save760/native-operation-review-A.json. No GameSystemsmetadata edits while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nFixed **`native-save760a`** shared/read-text dependency batch is allowlisted under [Save760](Save760.md). Sevenfixed retainedgraph/constructor/shared-key targets;758A names/array-only reviewed delta,allgates/20safetychecks unchanged. No arbitrarytarget/nativeexecution/semanticgrant.\n',1)
p.write_text(s,encoding='utf-8')
print('760A prepared; seven fixed shared/read-text dependencies, safety checks required.')
