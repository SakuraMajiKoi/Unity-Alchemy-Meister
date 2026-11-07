"""Batch TLS lookup selector, startup initializer and thread-state initializer."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/e33482cc3d154746a2e78a127504b949/exports';sources=[folder/'function-0055da96.txt',folder/'function-0055a4b4.txt']
assert all(s in sources[0].read_text(encoding='utf-8') for s in ('CALL 0x0055d971','CALL 0x0055d9e2')) and 'CALL 0x0055dc58' in sources[1].read_text(encoding='utf-8')
targets=['0055d971','0055dc58','0055d9e2'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x55d971L,0x55dc58L,0x55d9e2L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','755b').replace('749A','755B').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed TLS lookup selector and startup/thread-state initializers')
    with (HERE/name.replace('749a','755b').replace('749A','755B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save755b';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save755b.py','owned_job.py','NativeSave755B.java')};create(HERE/'profile_save755b.json',profile)
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Fixednames/targets/scope onlyfrom749A;allthree755Adirectcalls. Batch lookupselector/startup/threadinitializer;no actualTLS/nativeRNG/APIexecution. Allsource/input/install/research/resource/ownership/numeric/quarantine/freshprojectgatesretained;20safetychecks required.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save755b.py','NativeSave755B.java','test_save755b.py','profile_save755b.json','owned_job.py')]))
with (HERE/'Save755.md').open('a',encoding='utf-8') as f:f.write('\n755B exactly55D971/55DC58/55D9E2derivefrom755Adirectcalls. Batchedlookupselector/startup/threadinitializer;ownfixedsource/profile/test/launcherretain749Acompletegates,20safetychecks beforefreshjob. No actualTLS/nativeRNG/APIexecution or acceptance grant.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save755b`** TLS lookup/startup/thread initialization operation is allowlisted under [Save755](Save755.md). Exactly55D971/55DC58/55D9E2from755Adirectcalls;ownsource/profile/test/launcherretain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytargets or actualTLS/nativeRNG/APIexecution/acceptance grant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared755B threefixedTLSfamily targets;no execution.')
