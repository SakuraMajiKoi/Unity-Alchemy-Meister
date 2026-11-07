"""Four fixed startup/configuration/shared lookup dependencies; reuse other exports."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save761'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
OUT.mkdir(exist_ok=False);shutil.copyfile(ROOT/'Doc/SaveLoadChecklist.json',OUT/'checklist-before.json')
targets=['00471270','0048f110','00424550','0046ef50']
g=json.loads((ROOT/'Tools/Artifacts/Save760/restoration-graph-F.json').read_text());assert all(any(n['address']==a and n['state']=='missing-native-export' for n in g['nodes']) for a in targets)
old='0x46f690L,0x46f570L,0x42de80L,0x413d40L,0x42dfe0L,0x428bd0L,0x42e060L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save760a.py','NativeSave760A.java','test_save760a.py'):
    s=(HERE/name).read_text().replace('760a','761a').replace('760A','761A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed shared/read-text owner and map dependencies','fixed startup/settings/shared-lookup dependencies')
    with (HERE/name.replace('760a','761a').replace('760A','761A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save760a.json').read_text());p['operation']='native-save761a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save761a.py','owned_job.py','NativeSave761A.java')}
with (HERE/'profile_save761a.json').open('x',encoding='utf-8') as f:json.dump(p,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save760/restoration-graph-F.json',sha256=sha(ROOT/'Tools/Artifacts/Save760/restoration-graph-F.json')),
    delta='Reviewed760A fixed names/array/scope only. Constructor471270/startup48F110 retained provenance;424550direct1AAlookup;46EF50directReadTextmapvalue-vectorresize. Same8192byte/4096instruction/two30sdecompile/numeric-output/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/source/input/install/quarantine/ownership limits.20 safetychecks required. Missing/partial numeric listing stays frontier,never fullfunction acceptance.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save761a.py','NativeSave761A.java','test_save761a.py','profile_save761a.json','owned_job.py')])
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
with (HERE/'Save761.md').open('x',encoding='utf-8') as f:f.write('# Startup/settings/shared-lookup investigation761\n\nFixed471270/48F110 constructors/startup from retained provenance and424550/46EF50direct760callees. Reviewed760A fixed names/array/scope delta only. Allfreshproject/source/input/install/quarantine/resource/process/numeric limits retained,20safetychecks beforefreshjob.8192bytes/4096instructions perfunction,two30sdecompiles;partial CFG cannot certify whole function. No arbitrary target/native execution/semantic/adoption grant. Reviewpins:Tools/Artifacts/Save761/native-operation-review-A.json. No GameSystemsmetadata edits while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save761a`** startup/settings/shared-lookup dependency batch under [Save761](Save761.md),four fixed760graph/provenance targets;reviewed760A names/array/scope delta only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('761A prepared; four fixed dependencies, reuse existing registry/caller exports; safety checks required.')
