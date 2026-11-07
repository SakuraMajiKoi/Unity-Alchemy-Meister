"""Prepare fixed dependencies reached by748A; no execution or gate change."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['0042fc30','0042fcc0','0042ffc0','0042fff0','0042fbf0','0055b992','0055b9cb']
old='0x42fe00L,0x42fc20L,0x42f540L,0x42fdb0L,0x42fd60L,0x42fef0L,0x42fae0L,0x55ba8bL';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save748a.py','NativeSave748A.java','test_save748a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('748a','748b').replace('748A','748B').replace(old,new).replace('fixed eight numbered-load transform/checksum dependencies','fixed seven numbered-load table/buffer/destructor dependencies')
    with (HERE/name.replace('748a','748b').replace('748A','748B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save748a.json').read_text(encoding='utf-8'));profile['operation']='native-save748b'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save748b.py','owned_job.py','NativeSave748B.java')};create(HERE/'profile_save748b.json',profile)
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/5abd8e6a87a04ee1b84187d90485e970/exports'
sources=[base/'function-0042fdb0.txt',base/'function-0055ba8b.txt',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/b76e75dc1e584854ac30ff86c4b22173/exports/function-004309c0.txt',OUT/'fixed-vtable-A.json']
for value in ('0042fc30','0042fcc0'):assert 'CALL 0x'+value in sources[0].read_text(encoding='utf-8')
for value in ('0055b992','0055b9cb'):assert value in sources[1].read_text(encoding='utf-8')
assert 'CALL 0x0042ffc0' in sources[2].read_text(encoding='utf-8')
v=json.loads(sources[3].read_text(encoding='utf-8'));assert {r['target'] for r in v['rows']}=={'0042fff0','0042fbf0'}
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixednames/scope/targetlist differ from748A;all8192byte/4096instruction,two30sdecompile/Cdiscarded,numeric-output,freshproject/exclusiveoutput,resource/job/timeout/ownedretirement/input/install/source/baseline gates unchanged.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save748b.py','NativeSave748B.java','test_save748b.py','profile_save748b.json','owned_job.py')]))
with (HERE/'Save748.md').open('a',encoding='utf-8') as f:f.write('\nSeparately reviewed fixed748B:42FC30/42FCC0tableinitializers,42FFC0bufferconstructor,42FFF0/42FBF0literal-vtabletargets,and55B992/55B9CBcomparisonbranches derive from completed748A/747Adirectcalls and two fixedPEcodepointers. Same complete gates/limits,ownsource/profile/test/launcher;twenty safetychecks precede a separate fresh job. Review:Tools/Artifacts/Save748/native-operation-review-B.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save748b.py" --owner codex-save748b --operation native-save748b --timeout 600 --execute`\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save748b`** table/buffer/destructor operation is allowlisted under [Save748](Save748.md). Exactly42FC30/42FCC0/42FFC0/42FFF0/42FBF0/55B992/55B9CBderive from completed748A/747Adirectcalls and two fixed constructor-vtable codepointers. Own reviewed source/profile/test/launcher retain748Acomplete gates;twenty safetychecks precede the freshjob. Collection is not native preservation/B7/gameplay acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared748Bsevenfixed dependencytargets;no execution.')
