"""Prepare fixed numbered-load caller/stream effects collection; never execute it."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save747';OUT.mkdir(exist_ok=False)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==45
create(OUT/'checklist-before.json',d)
d.update(document_version=46,session='20261026-747',session_status='Numbered-load caller/stream receiver and audio-timer preservation audit in progress;79inheritedoutstanding;no load/adoption permit.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
old='0x4244c0L,0x418f30L';new='0x4309c0L,0x403ea0L,0x44e1d0L,0x44e710L,0x478590L'
for name in ('launcher_save746a.py','NativeSave746A.java','test_save746a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('746a','747a').replace('746A','747A').replace(old,new).replace('fixed two native timed-sort dependencies','fixed five numbered-load stream/receiver dependencies')
    with (HERE/name.replace('746a','747a').replace('746A','747A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save746a.json').read_text(encoding='utf-8'));profile['operation']='native-save747a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save747a.py','owned_job.py','NativeSave747A.java')};create(HERE/'profile_save747a.json',profile)
sources=[ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/933efaa197bc448a9b8c5833dbdcd55b/exports/function-0044db20.txt']
review=json.loads((ROOT/'Tools/Artifacts/Save743/native-review-B.json').read_text(encoding='utf-8'))
sources += [ROOT/r['path'] for r in review['functions'] if '44ed50' in r['path']]
assert len(sources)==3
for token in ('CALL 0x004309c0','CALL 0x00403ea0','CALL 0x0044e1d0'):assert token in sources[0].read_text(encoding='utf-8')
assert 'CALL 0x00478590' in sources[1].read_text(encoding='utf-8') and 'CALL 0x0044e710' in sources[2].read_text(encoding='utf-8')
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=['004309c0','00403ea0','0044e1d0','0044e710','00478590'],sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Only fixed names/scope/targetlist differ from746A;unchanged8192byte/4096instruction bounds,twice30sdecompile/Cdiscarded,numeric-only,freshUUID/exclusive outputs,25percentCPU/2GiBjob/1GiBheap/timeout600,ownedretirement,input/install/source/baseline pins. No original execution/arbitrary addresses/host changes.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save747a.py','NativeSave747A.java','test_save747a.py','profile_save747a.json','owned_job.py')]))
note=HERE/'Save747.md'
with note.open('x',encoding='utf-8') as f:f.write('# Fixed numbered-load stream/receiver effects747\n\nExactly4309C0/403EA0/44E1D0derive from retained40FAA0calls,44E710from743streamrelease,and478590from730catalogupdates. Reviewed746Atemplate fixed-name/target/scope delta retains all original gates:8192bytes/4096instructions,two30sdecompiles/hash-onlyC,numeric output,fresh project/exclusive outputs,source/input/install/baselinepins,25%CPU/2GiBjob/1GiBheap/600stimeout/ownedretirement. Twenty safety tests precede execution. No original game/arbitrary targets/scripts/protected content or semantic/runtime/adoption grant. Review:Tools/Artifacts/Save747/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save747a.py" --owner codex-save747a --operation native-save747a --timeout 600 --execute`\n\nNo GameSystems metadata edits or Unity performance runs while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save747a`** numbered-load stream/receiver operation is allowlisted under [Save747](Save747.md). Exactly4309C0/403EA0/44E1D0/44E710/478590derive from retained direct calls;own reviewed source/profile/test/launcher retain746Afixed-target,resource,ownership,pin,quarantine,numeric-output and fresh-project gates. Twenty safety tests precede execution;collection is not caller preservation,B7or gameplay acceptance.\n',1);p.write_text(s,encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'tooling-failure-1.json';raw='rg Tools/Automation/Prepare-Save710*:Windowsliteralwildcardpath invalid(error123);documentation matches returned,but failedtoolpath not repeated.'
create(p,dict(diagnostic=raw,correction='Discovered actual Prepare-NativeSave710Operation.py with rg --files;no native/runtime effect.'))
h['record_failure'](ROOT,dict(test='Save747 source discovery wildcard path',build='747tooling',subsystem='workflow',classification='Avoidable Windows path lookup error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Prepared747fivefixed targets andv46baseline;no native execution.')
