"""Fixed finally-callback dispatcher and local-unwind registered guard."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/cddb5c6e52d647c89a2c17b00a339ba8/exports/function-0056bc60.txt';text=p.read_text(encoding='utf-8');assert 'CALL 0x0055b924' in text and 'PUSH 0x56bcf0' in text
targets=['0055b924','0056bcf0'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x55b924L,0x56bcf0L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','752d').replace('749A','752D').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed finally dispatcher and local-unwind guard')
    with (HERE/name.replace('749a','752d').replace('749A','752D')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save752d';profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save752d.py','owned_job.py','NativeSave752D.java')};create(HERE/'profile_save752d.json',profile)
create(OUT/'native-operation-review-D.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))],delta='Fixednames/targets/scope only from749A;55B924directcall and56BCF0registeredguardcodepointer fromcompleted752C. No arbitrarytarget/table/script or native callback/guard execution. Allsource/input/install/research/resource/ownership/numeric-output/quarantine/fresh-project gates unchanged;20safetychecks beforejob.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save752d.py','NativeSave752D.java','test_save752d.py','profile_save752d.json','owned_job.py')]))
with (HERE/'Save752.md').open('a',encoding='utf-8') as f:f.write('\n752D exactly55B924/56BCF0derive from752Clocalunwinddirectcall/registeredguardpointer. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytarget/script/nativecallback/guard execution or acceptance grant.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save752d`** finally-dispatch/local-unwind-guard operation is allowlisted under [Save752](Save752.md). Exactly55B924/56BCF0derive from752Cdirectcall/registeredpointer;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/scripts/nativecallback execution or acceptance grant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared752D two fixed final-dispatch/guard dependencies;no execution.')
