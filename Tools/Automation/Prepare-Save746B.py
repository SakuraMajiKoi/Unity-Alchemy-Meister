"""Prepare newly exposed median-three/push-heap leaf batch;no execution."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save746'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old='0x4244c0L,0x418f30L';new='0x423940L,0x418150L'
for name in ('launcher_save746a.py','NativeSave746A.java','test_save746a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('746a','746b').replace('746A','746B').replace(old,new).replace('fixed two native timed-sort dependencies','fixed two native timed-sort leaf dependencies')
    with (HERE/name.replace('746a','746b').replace('746A','746B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save746a.json').read_text(encoding='utf-8'));profile['operation']='native-save746b'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save746b.py','owned_job.py','NativeSave746B.java')}
with (HERE/'profile_save746b.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
paths=[ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/9f826bdb3e6d4195bb575d8ec28444d9/exports'/name for name in ('function-004244c0.txt','function-00418f30.txt')]
assert 'CALL 0x00423940' in paths[0].read_text(encoding='utf-8') and 'CALL 0x00418150' in paths[1].read_text(encoding='utf-8')
record=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=['00423940','00418150'],sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],delta='Only fixed names/targets/scope wording differ from746A;all resource/pin/ownership/numeric/quarantine/fresh-project restrictions retained. New dependencies exposed by completed746Aand745heapbody;not inferred from helper labels.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save746b.py','NativeSave746B.java','test_save746b.py','profile_save746b.json','owned_job.py')])
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
print('Prepared746Btwo exposed leaves;no process launched.')
