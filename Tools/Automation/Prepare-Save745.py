"""Begin745with unchanged114prior scopes plus timed-manager poll discovery."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save745';OUT.mkdir(exist_ok=False)
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==41
create(OUT/'checklist-before.json',d)
d.update(document_version=42,session='20261026-745',session_status='Timed host-manager input/fresh elapsed/cancel ordering reproduction and native sort helper audit;79 inherited outstanding;B7/adoption guards retained.')
d['requirements'].append(dict(id='I07',group='input',state='unfinished',requirement='Native-input timed manager consumes/clears pending actions before each fresh elapsed observation;cancel redirect precedes the still-required timer/sleep/due callback and becomes that callback return address.',target_level='integration',stages=dict(implementation='4085D0direct input→cancel→elapsed→sleep/callback ordering absent from managed native-input wait path;reproduction pending',component='pending native-input poll/cancel/clock/return/journal checks',integration='pending fresh exactUnityTitleprelude proof',gameplay='not accepted;full nativeinput/controller/sort/host/caller preservation/load gates separate'),evidence=['Doc/NativeTimedManager745.md'],introduced_session='20261026-745',revealed_by=['A18','I01','R03','V08'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
s=(ROOT/'Tools/Automation/Run-TimedInput744.py').read_text(encoding='utf-8').replace('Save744','Save745').replace('744stage','745stage').replace('frozen744','frozen745')
s=s.replace("[('input744'", "[('manager745','--timed-manager745'),('input744'")
with (ROOT/'Tools/Automation/Run-TimedManager745.py').open('x',encoding='utf-8') as f:f.write(s)
HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
old='0x407ab0L,0x44ed50L,0x476ef0L,0x476f30L';new='0x424c90L,0x423830L,0x423720L,0x425070L'
for name in ('launcher_save743a.py','NativeSave743A.java','test_save743a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('743a','745a').replace('743A','745A').replace(old,new).replace('fixed four native loader/present dependencies','fixed four native timed-sort dependencies')
    with (HERE/name.replace('743a','745a').replace('743A','745A')).open('x',encoding='utf-8') as f:f.write(s)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
profile=json.loads((HERE/'profile_save743a.json').read_text(encoding='utf-8'));profile['operation']='native-save745a'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save745a.py','owned_job.py','NativeSave745A.java')}
create(HERE/'profile_save745a.json',profile)
source=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/7b5d2c964cdd44f1b5f706200395127d/exports/function-00425450.txt';text=source.read_text(encoding='utf-8')
for address in ('00424c90','00423830','00423720','00425070'):assert 'CALL 0x'+address in text
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=['00424c90','00423830','00423720','00425070'],source=dict(path=source.relative_to(ROOT).as_posix(),sha256=sha(source)),delta='Only fixed operation/class/export names,scope wording and four literal targets differ from743A. Same8192byte/4096instruction caps,twice30s decompile,C discarded/numeric only,fresh UUID/exclusive outputs,input/install/source/baseline/ownedjob pins,25percentCPU/2GiBjob/1GiBheap/600s timeout/owned cleanup;no arbitrary arguments or original execution.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save745a.py','NativeSave745A.java','test_save745a.py','profile_save745a.json','owned_job.py')]))
print('Prepared745baseline/runner/fixed sort operation;no process launched.')
