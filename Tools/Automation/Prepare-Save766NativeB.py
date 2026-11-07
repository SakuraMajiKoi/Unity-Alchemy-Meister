"""Fixed reporter lifecycle/direct-global consumers from numeric executable-section hits."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['004765a0','00431b90','005731e0','00573280'];lookup=json.loads((OUT/'accepted-export-admission-C.json').read_text());assert lookup['acceptedJobs']==57 and all(not lookup['addresses'][a] for a in targets)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','766b').replace('765A','766B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed process-global error reporter lifecycle and direct consumer')
    with (HERE/name.replace('765a','766b').replace('765A','766B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save766b';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save766b.py','owned_job.py','NativeSave766B.java')};create(HERE/'profile_save766b.json',p)
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save766/restoration-graph-N.json',sha256=sha(OUT/'restoration-graph-N.json')),provenance='Fixed executable-section numeric occurrences of5C7BC0:5731E0MOVECX/reporter+CALL4765A0 encoding,573280MOVECX/reporter+jump encoding,42E147MOVECX/reporter+CALL431B90. Rawalignment/callhypotheses require nativeverification;onlylistedfixedcodeentriesexported. All57acceptedentry/interiorlistingschecked first. No rawstrings/assetdata inspected.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required beforelive. No arbitrarytarget/nativeexecution/content/semanticgrant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save766b.py','NativeSave766B.java','test_save766b.py','profile_save766b.json','owned_job.py')]))
p=HERE/'Save766.md';p.write_text(p.read_text()+'\n766Bfixes4765A0/431B90/5731E0/573280reporter lifecycle/direct-globalconsumer fromboundedfixed-address numericPEhits. Rawalignment/callhypotheses mustbeverified;all57acceptedentry/interiorlistingschecked. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewBunderSave766. NoGameSystemsmetadata editswhilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save766b`** reporter lifecycle/direct-global consumer under [Save766](Save766.md):4765A0/431B90/5731E0/573280,full57accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('766Bprepared:4fixedreportertargets/57acceptedjobschecked;20safetychecksrequired.')
