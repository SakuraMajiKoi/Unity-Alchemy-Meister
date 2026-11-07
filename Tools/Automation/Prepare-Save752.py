"""Fixed array-unwind walker and registered-handler batch; no arbitrary targets."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';OUT.mkdir(exist_ok=False)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==56
create(OUT/'checklist-before.json',d);d.update(document_version=57,session='20261026-752',session_status='R09array-unwind walker/registeredhandler audit in progress;81inheritedoutstanding;nativecallerpreservation/B7/adoption unchanged.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/89b633be5cf24b83afb9993120d0d12c/exports'
sources=[base/'function-005582d9.txt',base/'function-005605c0.txt']
assert 'CALL 0x00558230' in sources[0].read_text(encoding='utf-8') and 'PUSH 0x560620' in sources[1].read_text(encoding='utf-8')
targets=['00558230','00560620'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x558230L,0x560620L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','752a').replace('749A','752A').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed array unwind walker and registered handler')
    with (HERE/name.replace('749a','752a').replace('749A','752A')).open('x',encoding='utf-8') as f:f.write(s)
assert new in (HERE/'NativeSave752A.java').read_text(encoding='utf-8')
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save752a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save752a.py','owned_job.py','NativeSave752A.java')};create(HERE/'profile_save752a.json',profile)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Fixednames/targets/scope only from749A;558230directcall and560620registeredcodepointer fromcompleted751D. No arbitrarytargets/scripts/tables/metadata reads.8192byte/4096instruction,2x30sC-hash-only,numeric-only,freshproject/exclusiveoutput,25percentCPU/2GiBjob/1GiBheap/600stimeout,source/input/install/researchpins,ownership/quarantine unchanged.20safetychecks required beforejob.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save752a.py','NativeSave752A.java','test_save752a.py','profile_save752a.json','owned_job.py')]))
with (HERE/'Save752.md').open('x',encoding='utf-8') as f:f.write('# Fixed array-unwind/registered-handler dependency752\n\nExactly558230and560620derive fromcompleted751Dcleanupdirectcall/prologueregisteredcodepointer. Reviewed749Atemplate fixedname/target/scope delta retainsallsource/input/install/research/resource/ownership/numeric-output/quarantine/fresh-project gates;20safetychecks required beforeexecution. No arbitrarytarget/table/script or nativepreservation/adoption acceptance. Review:Tools/Artifacts/Save752/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save752a.py" --owner codex-save752a --operation native-save752a --timeout 600 --execute`\n\nNo GameSystems metadata edits or Unityperformance runs while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save752a`** array-unwind/handler operation is allowlisted under [Save752](Save752.md). Exactly558230/560620derive fromcompleted751Ddirectcall/registeredcodepointer;ownreviewedsource/profile/test/launcher retain749Acompletegates. Twenty safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared752A two fixed R09dependencies;v57baseline;no execution.')
