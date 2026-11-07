"""Fixed resource-open continuation/registration and secondary loader batch."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save763'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
job=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/431502b3d6a147f58541ef5ed6cee07c';d=json.loads((job/'result.json').read_text());assert d['status']=='PASS' and d['process']['active_processes_after']==0
targets=['00630000','0044db20','0044e510','0047b700']
old='0x44eab0L,0x47e4f0L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save763a.py','NativeSave763A.java','test_save763a.py'):
    s=(HERE/name).read_text().replace('763a','763b').replace('763A','763B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed source-open and secondary-resource restoration callees','fixed source-open continuation, stream registration and secondary loader')
    with (HERE/name.replace('763a','763b').replace('763A','763B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save763a.json').read_text());p['operation']='native-save763b';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save763b.py','owned_job.py','NativeSave763B.java')}
with (HERE/'profile_save763b.json').open('x',encoding='utf-8') as f:json.dump(p,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,provenance=dict(path=(job/'result.json').relative_to(ROOT).as_posix(),sha256=sha(job/'result.json')),
    delta='763A fixed names/targetarray/scope only;630000direct external jump continuation,not presumed function entry. 44DB20/44E510 direct source-open callees;47B700direct secondary resource loader.8192windowmapped checked read-only. Same8192byte/4096instruction/two30sdecompile/numeric-output/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/source/input/install/quarantine/ownership limits.20safetychecks required. Fragment/partial CFG remainsfrontier;no native/resource payload execution.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save763b.py','NativeSave763B.java','test_save763b.py','profile_save763b.json','owned_job.py')])
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
p=HERE/'Save763.md';p.write_text(p.read_text()+'\n763Bfixed630000jumpcontinuation/44DB20/44E510source-open callees/47B700secondaryloader. 630000isafragment,notfunction-entryproof. Reviewed763A names/array/scope only;allpreviouslimits/20safetychecks retained. ReviewBunderSave763. NoGameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s
p.write_text(s.replace(mark,mark+'\nFixed **`native-save763b`** resource continuation batch under [Save763](Save763.md):630000jumpfragment,44DB20/44E510/47B700from763Adirectsites. Reviewed763Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('763B prepared; fixed continuation/callees,20safetychecks required.')
