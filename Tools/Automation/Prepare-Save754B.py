"""Fixed normal TLS/allocator receivers from completed754A."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a860620fa8714201abf01669cc25bccc/exports';sources=[folder/'function-00558368.txt',folder/'function-00556878.txt']
assert 'CALL 0x0055db0f' in sources[0].read_text(encoding='utf-8') and 'CALL 0x0055c713' in sources[1].read_text(encoding='utf-8')
targets=['0055db0f','0055c713'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x55db0fL,0x55c713L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','754b').replace('749A','754B').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed thread-state getter and normal allocation receiver')
    with (HERE/name.replace('749a','754b').replace('749A','754B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save754b';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save754b.py','owned_job.py','NativeSave754B.java')};create(HERE/'profile_save754b.json',profile)
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Fixednames/targets/scope onlyfrom749A;two754Adirectcalls. NormalTLSandallocationreceivers only;no nativeCPU/RNG/allocator execution. Allsource/input/install/research/resource/ownership/numeric/quarantine/freshprojectgates unchanged;20safetychecks required.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save754b.py','NativeSave754B.java','test_save754b.py','profile_save754b.json','owned_job.py')]))
with (HERE/'Save754.md').open('a',encoding='utf-8') as f:f.write('\n754B exactly55DB0F/55C713derivefromcompleted754Agetter/allocator calls. Separatefixedreview/profile/source/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. No original/nativeRNG/allocator execution,arbitrarytargets or semantic/adoption grant.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save754b`** normalTLS/allocation operation is allowlisted under [Save754](Save754.md). Exactly55DB0F/55C713from754Adirectcalls;ownreviewedsource/profile/test/launcherretain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytargets or nativeCPU/RNG/allocator execution/acceptance grant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared754B twofixednormalreceivers;no execution.')
