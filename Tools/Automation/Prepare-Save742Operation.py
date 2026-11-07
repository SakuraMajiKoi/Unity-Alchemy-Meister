"""Prepare a fixed pre-load control/host-pump collection,never execute it."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save742'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old='0x403680L,0x403a70L,0x4348f0L,0x434760L';new='0x411a40L,0x425450L,0x425320L,0x418ec0L,0x4236b0L'
for name in ('launcher_save741a.py','NativeSave741A.java','test_save741a.py'):
    s=(HERE/name).read_text().replace('741a','742a').replace('741A','742A').replace(old,new).replace('fixed four native image teardown/error dependencies','fixed five native control/host-pump dependencies')
    with (HERE/name.replace('741a','742a').replace('741A','742A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save741a.json').read_text());profile['operation']='native-save742a'
profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save742a.py','owned_job.py','NativeSave742A.java')}
with (HERE/'profile_save742a.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
inputs=['Tools/Artifacts/OpcodeBatch/native-sc2500-d4-d6/opcode-0D4.txt','Tools/Artifacts/OpcodeBatch/native-sc2500-d4-d6/opcode-0D5.txt','Tools/Artifacts/OpcodeBatch/native-d5-manager/input-manager-4085d0.txt','Tools/Artifacts/OpcodeBatch/Transition025Pump/function-00411a40.txt']
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PRIMARY_FIXED_SOURCE_DELTA_REVIEWED',targets={'00411a40':'host pump observed4085D0caller at412738;retained numeric listing ends before this call','00425450':'D5sort call426085','00425320':'D4reserve calls4296E2/42973C','00418ec0':'D4copy call4296F8','004236b0':'D4copy call42974C'},delta='Only fixed names/targets/export paths differ from reviewed741Atemplate. Same8192byte/4096instruction bounds,two30second decompiles,numeric-only exports/C hashes,fresh UUID projects,exclusive writes,unchanged baseline/owned-job/input/install/resource/quarantine gates. No arbitrary target/script/native original game execution.20safetytests precede live run.',inputs=[dict(path=p,sha256=sha(ROOT/p)) for p in inputs],sources=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save742a.py','NativeSave742A.java','test_save742a.py','profile_save742a.json','owned_job.py')]),f,indent=2);f.write('\n')
print('Prepared fixed742control/host operation;no process launched.')
