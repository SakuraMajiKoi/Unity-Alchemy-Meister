"""Two fixed unexported resource callees from pinned40FAA0; reuse existing exports."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save763'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
targets=['0044eab0','0047e4f0'];g=json.loads((ROOT/'Doc/SaveLoadRestorationGraph.json').read_text())
assert all(any(n['address']==a and n['state']=='missing-native-export' for n in g['nodes']) for a in targets)
old='0x471270L,0x48f110L,0x424550L,0x46ef50L';array='0x44eab0L,0x47e4f0L'
for name in ('launcher_save761a.py','NativeSave761A.java','test_save761a.py'):
    s=(HERE/name).read_text().replace('761a','763a').replace('761A','763A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed startup/settings/shared-lookup dependencies','fixed source-open and secondary-resource restoration callees')
    with (HERE/name.replace('761a','763a').replace('761A','763A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save761a.json').read_text());p['operation']='native-save763a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save763a.py','owned_job.py','NativeSave763A.java')}
with (HERE/'profile_save763a.json').open('x',encoding='utf-8') as f:json.dump(p,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Doc/SaveLoadRestorationGraph.json',sha256=sha(ROOT/'Doc/SaveLoadRestorationGraph.json')),
    provenance='40FAA0@410B5B/410C90 calls44EAB0;410CC9 calls47E4F0. Both missing accepted exports. Existing44E650/44ED50/44E170/40A790/476650 reused,not re-exported.',
    delta='761A fixed names/targetarray/scope only. Same8192byte/4096instruction/two30sdecompile/numeric-output/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/source/input/install/quarantine/ownership limits.20 safetychecks required. Partial CFG remains frontier; no native/resource payload execution or protected content.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save763a.py','NativeSave763A.java','test_save763a.py','profile_save763a.json','owned_job.py')])
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
with (HERE/'Save763.md').open('x',encoding='utf-8') as f:f.write('# Resource restoration763\n\nTwo fixed40FAA0directcallees44EAB0and47E4F0. Reviewed761Afixednames/array/scope delta only;all20safetychecks and8192bytes/4096instructions/two30sdecompiles/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/quarantine/processownership limits retained. No arbitrarytargets/nativeexecution/resourcepayload/semanticadoption grant. Metadata must stay unchanged while live. Review:Tools/Artifacts/Save763/native-operation-review-A.json.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s
p.write_text(s.replace(mark,mark+'\nFixed **`native-save763a`** source-open/secondary-resource restoration callees under [Save763](Save763.md):exact44EAB0/47E4F0frompinned40FAA0. Reviewed761Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('763A fixed operation prepared; safety checks required before live export.')
