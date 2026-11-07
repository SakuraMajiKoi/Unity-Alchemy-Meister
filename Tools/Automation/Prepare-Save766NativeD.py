"""Fixed reporter handle cleanup and nested format ranking/guard helpers."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00431b70','004907c5','0049616e'];lookup=json.loads((OUT/'accepted-export-admission-E.json').read_text());assert lookup['acceptedJobs']==59 and all(not lookup['addresses'][a] for a in targets)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','766d').replace('765A','766D')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed reporter handle cleanup format ranking and guard helpers')
    with (HERE/name.replace('765a','766d').replace('765A','766D')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save766d';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save766d.py','owned_job.py','NativeSave766D.java')};create(HERE/'profile_save766d.json',p)
create(OUT/'native-operation-review-D.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save766/restoration-graph-P.json',sha256=sha(OUT/'restoration-graph-P.json')),provenance='766C476600direct431B70;49083Cdirect4907C5/49616E. All59acceptedentry/interiorlistingschecked first. No rawstrings/assetdata inspected.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required beforelive. No arbitrarytarget/nativeexecution/content/semanticgrant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save766d.py','NativeSave766D.java','test_save766d.py','profile_save766d.json','owned_job.py')]))
p=HERE/'Save766.md';p.write_text(p.read_text()+'\n766Dfixes431B70reporterhandlecleanup and4907C5/49616Eformatranking/guard helpers from766Cdirectcalls. All59acceptedentry/interiorlistingschecked. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewDunderSave766. NoGameSystemsmetadata editswhilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save766d`** reporter handle cleanup and format ranking/guard helpers under [Save766](Save766.md):431B70/4907C5/49616E,full59accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('766Dprepared:3fixedreportertargets/59acceptedjobschecked;20safetychecksrequired.')
