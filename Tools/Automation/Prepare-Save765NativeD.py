"""Fixed direct callees revealed by the completed surface create/destruct audit."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save765'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['0046b1b0','00490dfe','004034d0','0040a4c0','00433490','0046a3d0']
lookup=json.loads((OUT/'accepted-export-admission-D.json').read_text());assert lookup['acceptedJobs']==54 and all(not lookup['addresses'][a] for a in targets)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','765d').replace('765A','765D')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed surface retirement creation and child-vector callees')
    with (HERE/name.replace('765a','765d').replace('765A','765D')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save765d';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save765d.py','owned_job.py','NativeSave765D.java')};create(HERE/'profile_save765d.json',p)
create(OUT/'native-operation-review-D.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save765/restoration-graph-K.json',sha256=sha(OUT/'restoration-graph-K.json')),provenance='46CB70direct46B1B0/4034D0;46B020direct490DFE;433670direct40A4C0/433490/46A3D0. All54acceptedjobentry/interiorlistingschecked;557251alreadyaccepted and reused.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required before live. No arbitrary target/native execution/content/semantic grant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save765d.py','NativeSave765D.java','test_save765d.py','profile_save765d.json','owned_job.py')]))
p=HERE/'Save765.md';p.write_text(p.read_text()+'\n765Dfixes46B1B0/490DFE/4034D0/40A4C0/433490/46A3D0directcalleesfrom765Ccreation/destruction. All54acceptedentry/interiorlistingschecked;557251reused. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewDunderSave765. NoGameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save765d`** surface retirement/creation/vector callees under [Save765](Save765.md):46B1B0/490DFE/4034D0/40A4C0/433490/46A3D0,full54accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('765Dprepared:6fixeddirectcallees;54acceptedjobschecked;20safetychecks required.')
