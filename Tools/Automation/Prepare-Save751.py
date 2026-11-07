"""Prepare fixed loader buffer/allocation dependencies, preserving prior evidence."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751';OUT.mkdir(exist_ok=False)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==53
create(OUT/'checklist-before.json',d);d.update(document_version=54,session='20261026-751',session_status='Normal numbered-load buffer/allocation/cleanup effect audit in progress;80inheritedoutstanding;B7/nativepreservation/adoption remain guarded.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
targets=['00556a50','00556ef0','00557260','00557251','00556960','0055828e','005582f1','005568f2']
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','751a').replace('749A','751A').replace(old,new)
    with (HERE/name.replace('749a','751a').replace('749A','751A')).open('x',encoding='utf-8') as f:f.write(s)
assert new in (HERE/'NativeSave751A.java').read_text(encoding='utf-8')
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save751a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save751a.py','owned_job.py','NativeSave751A.java')};create(HERE/'profile_save751a.json',profile)
source=ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json';loader=json.loads(source.read_text(encoding='utf-8'))
review=json.loads((ROOT/'Tools/Artifacts/Save749/native-review-A.json').read_text(encoding='utf-8'))
sources=[ROOT/loader['source']['path']]+[ROOT/x['path'] for x in review['functions'] if x['address'] in ('0040e380','0040e6b0')]
for target in targets:
    assert any('CALL 0x'+target in p.read_text(encoding='utf-8').split('\nDECOMPILATION',1)[0] for p in sources),target
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixed operation names/targets differ from749A; unchanged8192byte/4096instruction,2x30sdecompile/Cdiscarded,numeric-only,freshproject/exclusiveoutput,25percentCPU/2GiBjob/1GiBheap/600stimeout/ownedretirement/input/install/source/baseline gates. No arbitrarytarget/script/originalexecution or semantic permit.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save751a.py','NativeSave751A.java','test_save751a.py','profile_save751a.json','owned_job.py')]))
with (HERE/'Save751.md').open('x',encoding='utf-8') as f:f.write('# Fixed numbered-load buffer/allocation/cleanup dependencies751\n\nExactly556A50/556EF0/557260/557251/556960derive from loader40FAA0directcalls;55828E/5582F1/5568F2from full749context cleanup40E380/callback40E6B0. Reviewed749Atemplate fixedname/target delta retains all code/instruction/resource/source/input/install/numeric-output/quarantine/fresh-project gates. Twenty safetychecks precede execution. No arbitrary target/script,original process/content,native preservation/B7/adoption/gameplay grant. Review:Tools/Artifacts/Save751/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save751a.py" --owner codex-save751a --operation native-save751a --timeout 600 --execute`\n\nNo GameSystems metadata edits or Unityperformance run while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save751a`** loader buffer/allocation/cleanup operation is allowlisted under [Save751](Save751.md). Eight exacttargets derive from retained loader/fullcontextcleanupdirectcalls;own reviewed source/profile/test/launcher retain749Acomplete gates. Twenty safetychecks precede freshjob. Collection is not native preservation/B7/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'tooling-failure-1.json';raw='Read guessed Tools/Artifacts/Save728/native-review-A.json failed FileNotFoundError;actual728review is native-source-review-B.json.'
create(p,dict(diagnostic=raw,correction='Discovered actual artifact names through bounded rg--files--no-ignore;failed lookup not repeated;no runtime impact.'))
h['record_failure'](ROOT,dict(test='Save751 historical review path lookup',build='751tooling',subsystem='workflow',classification='Avoidable tooling path error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Prepared751eight fixed targets;v54 baseline;no native execution.')
