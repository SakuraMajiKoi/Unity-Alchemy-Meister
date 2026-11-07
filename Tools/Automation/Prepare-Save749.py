"""Prepare fixed temporary-cleanup/locale/callback dependency collection."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749';OUT.mkdir(exist_ok=False)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==49
create(OUT/'checklist-before.json',d);d.update(document_version=50,session='20261026-749',session_status='Temporaryreader cleanup/locale/callback owner audit in progress;79inheritedoutstanding;transfer/B7/adoption remainguarded.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
targets=['0042fe20','0042f560','005585e6','0055bad2','0055e2a1','0055e24f','0040e380','00431090']
old='0x42fc30L,0x42fcc0L,0x42ffc0L,0x42fff0L,0x42fbf0L,0x55b992L,0x55b9cbL';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save748b.py','NativeSave748B.java','test_save748b.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('748b','749a').replace('748B','749A').replace(old,new).replace('fixed seven numbered-load table/buffer/destructor dependencies','fixed eight cleanup/locale/callback dependencies')
    with (HERE/name.replace('748b','749a').replace('748B','749A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save748b.json').read_text(encoding='utf-8'));profile['operation']='native-save749a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save749a.py','owned_job.py','NativeSave749A.java')};create(HERE/'profile_save749a.json',profile)
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/c906465ab9bb43168f4c1951f2373ecd/exports'
sources=[base/('function-'+a+'.txt') for a in ('0042fff0','0042fbf0','0055b9cb')]
sources += [ROOT/'Tools/Artifacts/OpcodeBatch/native-call-script/helper-0040e6b0.txt',ROOT/'Tools/Artifacts/OpcodeBatch/native-context-006-00B/loader-40f0c0.txt']
for target,index in [('0042fe20',0),('0042f560',1),('005585e6',2),('0055bad2',2),('0055e2a1',2),('0055e24f',2),('0040e380',3),('00431090',4)]:assert 'CALL 0x'+target in sources[index].read_text(encoding='utf-8').split('\nDECOMPILATION',1)[0]
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixednames/scope/targetlist differ from748B;all8192byte/4096instruction,two30sdecompile/Cdiscarded,numeric-only,freshproject/exclusiveoutput,25percentCPU/2GiBjob/1GiBheap/600stimeout/ownedretirement/input/install/source/baseline gatesunchanged. No arbitrarytarget/script/originalexecution.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py','profile_save749a.json','owned_job.py')]))
with (HERE/'Save749.md').open('x',encoding='utf-8') as f:f.write('# Fixed cleanup/locale/callback owner dependencies749\n\nExactly42FE20/42F560/5585E6/55BAD2/55E2A1/55E24Fderive from748Bdirectcalls;40E380/431090from retained callback/source-entry numericcalls. Reviewed748Btemplate fixed-name/target/scope delta retains8192bytes/4096instructions,two30sdecompiles/hash-onlyC,numeric-onlyoutput,freshproject/exclusiveoutputs,source/input/install/baselinepins,25%CPU/2GiBjob/1GiBheap/600stimeout/ownedretirement. Twenty safetychecks precede execution. No arbitrary target/script,original game/content or semantic/runtime/adoption grant. Review:Tools/Artifacts/Save749/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save749a.py" --owner codex-save749a --operation native-save749a --timeout 600 --execute`\n\nNo GameSystems metadata edits or Unityperformance runs while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save749a`** cleanup/locale/callback operation is allowlisted under [Save749](Save749.md). Exactly42FE20/42F560/5585E6/55BAD2/55E2A1/55E24F/40E380/431090derive from retained numericdirectcalls. Own reviewed source/profile/test/launcher retain748Bcomplete gates;twenty safetychecks precede the freshjob. Collection is not callerpreservation/B7/gameplay acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared749eightfixed targets/v50baseline;no execution.')
