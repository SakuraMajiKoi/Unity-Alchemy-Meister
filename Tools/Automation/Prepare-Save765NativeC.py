"""Related slot0C creation and destructor bodies, from fixed prior calls/vtables."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00433560','0046cb70','00433670','0046b020'];g=OUT/'restoration-graph-J.json';lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets,g);assert lookup['acceptedJobs']==53 and all(not lookup['addresses'][a] for a in targets)
create(OUT/'accepted-export-admission-C.json',lookup)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','765c').replace('765A','765C')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed secondary-surface creation and destruction bodies')
    with (HERE/name.replace('765a','765c').replace('765A','765C')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save765c';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save765c.py','owned_job.py','NativeSave765C.java')};create(HERE/'profile_save765c.json',p)
create(OUT/'native-operation-review-C.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path=g.relative_to(ROOT).as_posix(),sha256=sha(g)),
    provenance='433640@433646calls433560;46CC20@46CC26calls46CB70. Fixed5782B4/57E420vtableslot0C targets433670/46B020arecalledbyupload4321D0/46B470. All53acceptedjobentry/interiorlistingschecked;nonepresent.',
    delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks beforelive. No arbitrarytarget/nativeexecution/resourcepixels/semanticgrant.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save765c.py','NativeSave765C.java','test_save765c.py','profile_save765c.json','owned_job.py')]))
p=HERE/'Save765.md';p.write_text(p.read_text()+'\n765Cfixes433560/46CB70destructorbodies from765Bdirectcalls and433670/46B020slot0Ccreation targetsfromfixedvtables/765Buploadcalls. All53acceptedentry/interiorlistingschecked first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewCunderSave765. NoGameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save765c`** relatedsurfacecreate/destructbodies under [Save765](Save765.md):433560/46CB70/433670/46B020from765Bcalls/fixedtables. Full53acceptedentry/interioradmissionfirst;reviewed765Anames/array/scope only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('765Cprepared:4fixed create/destructreceivers,53acceptedjobschecked;20safetychecks required.')
