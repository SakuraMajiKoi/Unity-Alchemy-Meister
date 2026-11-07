"""Begin746and prepare fixed remaining sort-helper collection;no execution."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save746';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==43
create(OUT/'checklist-before.json',d)
d.update(document_version=44,session='20261026-746',session_status='Native timed-row secondary comparison/algorithm reconstruction in progress;80 inherited outstanding;B7/adoption guards retained.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
old='0x424c90L,0x423830L,0x423720L,0x425070L';new='0x4244c0L,0x418f30L'
for name in ('launcher_save745a.py','NativeSave745A.java','test_save745a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('745a','746a').replace('745A','746A').replace(old,new).replace('fixed four native timed-sort dependencies','fixed two native timed-sort dependencies')
    with (HERE/name.replace('745a','746a').replace('745A','746A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save745a.json').read_text(encoding='utf-8'));profile['operation']='native-save746a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save746a.py','owned_job.py','NativeSave746A.java')}
create(HERE/'profile_save746a.json',profile)
sources=[ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/8943c7b2c5a14ee98626f989a4937406/exports'/name for name in ('function-00424c90.txt','function-00425070.txt')]
assert 'CALL 0x004244c0' in sources[0].read_text(encoding='utf-8') and 'CALL 0x00418f30' in sources[1].read_text(encoding='utf-8')
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=['004244c0','00418f30'],sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only operation/class/export names,scope wording and two fixed targets differ from745A. Same8192byte/4096instruction bounds,twice30sdecompile,Cdiscarded/numericonly,freshUUID/exclusive outputs,input/install/source/baseline/ownedjob pins,25percentCPU/2GiBjob/1GiBheap/timeouts/ownedretirement. No arbitrary target/script or original execution.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save746a.py','NativeSave746A.java','test_save746a.py','profile_save746a.json','owned_job.py')]))
print('Prepared746baseline/fixedremaining sort collection;no process launched.')
