"""Prepare fixed transform/checksum/caller dependency batch; no execution."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748';OUT.mkdir(exist_ok=False)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==47
create(OUT/'checklist-before.json',d);d.update(document_version=48,session='20261026-748',session_status='Native parser transform/checksum/caller dependency batch in progress;79inheritedoutstanding;no load/adoption permit.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
targets=['0042fe00','0042fc20','0042f540','0042fdb0','0042fd60','0042fef0','0042fae0','0055ba8b']
old='0x4309c0L,0x403ea0L,0x44e1d0L,0x44e710L,0x478590L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save747a.py','NativeSave747A.java','test_save747a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('747a','748a').replace('747A','748A').replace(old,new).replace('fixed five numbered-load stream/receiver dependencies','fixed eight numbered-load transform/checksum dependencies')
    with (HERE/name.replace('747a','748a').replace('747A','748A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save747a.json').read_text(encoding='utf-8'));profile['operation']='native-save748a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save748a.py','owned_job.py','NativeSave748A.java')};create(HERE/'profile_save748a.json',profile)
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/b76e75dc1e584854ac30ff86c4b22173/exports'
sources=[base/'function-004309c0.txt',base/'function-0044e1d0.txt']
assert all('CALL 0x'+x in sources[0].read_text(encoding='utf-8') for x in targets[:-1]);assert 'CALL 0x'+targets[-1] in sources[1].read_text(encoding='utf-8')
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixed names/scope/targetlist differ from747A;unchanged8192byte/4096instruction bounds,twice30sdecompile/Cdiscarded,numeric-only,freshUUID/exclusive outputs,25percentCPU/2GiBjob/1GiBheap/timeout600,ownedretirement,input/install/source/baseline pins. No original execution/arbitrary addresses/host changes.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save748a.py','NativeSave748A.java','test_save748a.py','profile_save748a.json','owned_job.py')]))
with (HERE/'Save748.md').open('x',encoding='utf-8') as f:f.write('# Fixed parser transform/checksum dependencies748\n\nExactly42FE00/42FC20/42F540/42FDB0/42FD60/42FEF0/42FAE0/55BA8Bderive from747A4309C0/44E1D0directcalls. Reviewed747Atemplate fixed-name/target/scope delta retains8192bytes/4096instructions,two30sdecompiles/hash-onlyC,numeric output,fresh project/exclusive outputs,source/input/install/baselinepins,25%CPU/2GiBjob/1GiBheap/600stimeout/ownedretirement. Twenty safety tests precede execution. No original game/arbitrary target/script/content or semantic/runtime/adoption grant. Review:Tools/Artifacts/Save748/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save748a.py" --owner codex-save748a --operation native-save748a --timeout 600 --execute`\n\nNo GameSystems metadata edits or Unity performance runs while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save748a`** parser transform/checksum operation is allowlisted under [Save748](Save748.md). Exactly42FE00/42FC20/42F540/42FDB0/42FD60/42FEF0/42FAE0/55BA8Bderive from completed747Adirectcalls;own reviewed source/profile/test/launcher retain747Afixed-target,resource,ownership,pin,quarantine,numeric-output and fresh-project gates. Twenty safety tests precede execution;collection is not caller preservation,B7or gameplay acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared748eightfixed targets/v48baseline;no execution.')
