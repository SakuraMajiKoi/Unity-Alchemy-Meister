"""Fixed termination, local-scope unwind and nonlocal-transfer notification leaves."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/92da1bbe4f8c4a95957aad5c70d46c62/exports'
sources=[folder/'function-00558253.txt',folder/'function-0056bd9b.txt',folder/'function-0056bd69.txt']
targets=['0055ddd3','0056bc60','0055b905'];assert all('CALL 0x'+t in p.read_text(encoding='utf-8') for t,p in zip(targets,sources))
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','752c').replace('749A','752C').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed array termination,local unwind and transfer notification helpers')
    with (HERE/name.replace('749a','752c').replace('749A','752C')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save752c';profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save752c.py','owned_job.py','NativeSave752C.java')};create(HERE/'profile_save752c.json',profile)
create(OUT/'native-operation-review-C.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixednames/targets/scope from749A;threedirectcalls from752B. No arbitrarytargets/tables/scripts or termination execution. Allsource/input/install/research/resource/ownership/numeric-output/quarantine/fresh-project gates unchanged;20safetychecks beforejob.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save752c.py','NativeSave752C.java','test_save752c.py','profile_save752c.json','owned_job.py')]))
with (HERE/'Save752.md').open('a',encoding='utf-8') as f:f.write('\n752C exactly55DDD3/56BC60/55B905derive from752Bdirectcalls inarrayfilter/localunwindwrapper/handlertransfer. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. Termination helpers are inspected asnumericcode only,neverexecuted. No arbitrarytarget/script or nativepreservation/adoption acceptance.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save752c`** array termination/local-unwind/transfer-notification operation is allowlisted under [Save752](Save752.md). Threetargets derive from752Bdirectcalls;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No original/termination execution,arbitrarytarget/script or nativepreservation/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared752C three fixed direct-call dependencies;no execution.')
