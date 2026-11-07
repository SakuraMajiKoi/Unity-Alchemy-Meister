"""Fixed reporter base/destructor and two nested device-format helpers."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00431b60','00476600','0049079a','0049083c'];lookup=json.loads((OUT/'accepted-export-admission-D.json').read_text());assert lookup['acceptedJobs']==58 and all(not lookup['addresses'][a] for a in targets)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','766c').replace('765A','766C')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed reporter base destructor and device format helpers')
    with (HERE/name.replace('765a','766c').replace('765A','766C')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save766c';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save766c.py','owned_job.py','NativeSave766C.java')};create(HERE/'profile_save766c.json',p)
create(OUT/'native-operation-review-C.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save766/restoration-graph-O.json',sha256=sha(OUT/'restoration-graph-O.json')),provenance='766B4765A0direct431B60;573280directtail476600.766A490A22direct49079A/49083C. All58acceptedentry/interiorlistingschecked first. No rawstrings/assetdata inspected.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required beforelive. No arbitrarytarget/nativeexecution/content/semanticgrant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save766c.py','NativeSave766C.java','test_save766c.py','profile_save766c.json','owned_job.py')]))
p=HERE/'Save766.md';p.write_text(p.read_text()+'\n766Cfixes431B60/476600reporterbase/destructor and49079A/49083Cdeviceformat helpers from766A/Bdirectcalls. All58acceptedentry/interiorlistingschecked. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewBunderSave766. NoGameSystemsmetadata editswhilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save766c`** reporter base/destructor and device format helpers under [Save766](Save766.md):431B60/476600/49079A/49083C,full58accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('766Cprepared:4fixedreportertargets/58acceptedjobschecked;20safetychecksrequired.')
