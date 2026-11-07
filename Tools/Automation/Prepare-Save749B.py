"""Fresh full callback and fixed resource helpers after legacy500-row truncation."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x40e6b0L,0x44e650L,0x44e170L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','749b').replace('749A','749B').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed three full-callback/resource dependencies')
    with (HERE/name.replace('749a','749b').replace('749A','749B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save749b'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save749b.py','owned_job.py','NativeSave749B.java')};create(HERE/'profile_save749b.json',profile)
sources=[ROOT/'Tools/Artifacts/OpcodeBatch/native-call-script/helper-0040e6b0.txt',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt']
assert all('CALL 0x'+a in sources[0].read_text(encoding='utf-8').split('\nDECOMPILATION',1)[0] for a in ('0044e650','0044e170'));assert 'CALL 0x0040e6b0' in sources[1].read_text(encoding='utf-8')
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=['0040e6b0','0044e650','0044e170'],sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],reason='Legacycallbacknumericlisting caps500rows/ends40EDE6beforedeclared40F06B;full fresh4096instruction/8192byte export required before tail effectsaccepted.',delta='Only fixednames/scope/targetlist differ from749A;all body/instruction/two30sdecompile/Cdiscarded/numericoutput/freshproject/exclusiveoutput/resource/job/timeout/ownedretirement/input/install/source/baseline gatesunchanged.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save749b.py','NativeSave749B.java','test_save749b.py','profile_save749b.json','owned_job.py')]))
with (HERE/'Save749.md').open('a',encoding='utf-8') as f:f.write('\nFixed749B separatelyallowlisted:full40E6B0and its44E650/44E170resource helpers,derived from retained loader/callbackdirectcalls. Legacy500rownumericexport ends40EDE6beforebody40F06B;freshcompletecollectionneeded. Own reviewed source/profile/test/launcher retain749Acomplete gates/limits,twenty safetychecks beforefreshjob. Review:Tools/Artifacts/Save749/native-operation-review-B.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save749b.py" --owner codex-save749b --operation native-save749b --timeout 600 --execute`\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save749b`** full-callback/resource operation is allowlisted under [Save749](Save749.md). Exactly40E6B0/44E650/44E170derive from retained loader/callbackdirectcalls;freshfullcallback required afterlegacy500-row truncation. Own reviewed source/profile/test/launcher retain749Acomplete gates;twenty safetychecks precede freshjob. No arbitrarytargets/scripts or nativepreservation/B7/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared749Bfullcallback/2resourcehelpers;no execution.')
