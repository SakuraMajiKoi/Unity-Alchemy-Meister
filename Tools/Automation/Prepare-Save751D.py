"""Fixed compiler-array EH dependency batch, derived from completed751A."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['005605c0','00560605','005582d9','0055833e']
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/d9a3f02054554c62b046ea790ea40103/exports'
sources=[base/'function-0055828e.txt',base/'function-005582f1.txt']
assert all(any('CALL 0x'+t in p.read_text(encoding='utf-8') for p in sources) for t in targets)
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','751d').replace('749A','751D').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed four compiler array EH helpers')
    with (HERE/name.replace('749a','751d').replace('749A','751D')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save751d'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save751d.py','owned_job.py','NativeSave751D.java')};create(HERE/'profile_save751d.json',profile)
create(OUT/'native-operation-review-D.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixed operation names/targets/scope changed from749A. No tables/arbitrarytargets/scripts/metadata reads added.8192byte/4096instruction,2x30sC-hash-only,numeric-output,source/input/install,freshproject,resource/ownership/quarantine gates unchanged.20safetychecks required beforejob.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save751d.py','NativeSave751D.java','test_save751d.py','profile_save751d.json','owned_job.py')]))
with (HERE/'Save751.md').open('a',encoding='utf-8') as f:f.write('\n751D R09follow-up exactly5605C0/560605/5582D9/55833Efromcompleted751Aarrayhelperdirectcalls;ownreviewedsource/profile/test/launcher retain749Acompletegates. No arbitrarytargets/tables/scripts or nativepreservation acceptance.20safetychecks precede freshjob. Existing751Asealedresults remainimmutable.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save751d`** compiler-array EH operation is allowlisted under [Save751](Save751.md). Exactly5605C0/560605/5582D9/55833Ederive fromcompleted751A. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared751D four fixed R09dependencies;no native execution.')
