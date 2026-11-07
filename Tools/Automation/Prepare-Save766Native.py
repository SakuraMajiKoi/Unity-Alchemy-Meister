"""Fixed direct dependencies of765Data lifecycle and resource allocation."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00490a22','00431700','00431730','00431590','00431d30','00409ae0','00413c70','0040e270'];lookup=json.loads((OUT/'accepted-export-admission-A.json').read_text());assert lookup['acceptedJobs']==56 and all(not lookup['addresses'][a] for a in targets)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):create(OUT/('before-'+name),json.loads((ROOT/'Doc'/name).read_text()))
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','766a').replace('765A','766A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed Data map lifecycle and surface allocation dependencies')
    with (HERE/name.replace('765a','766a').replace('765A','766A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save766a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save766a.py','owned_job.py','NativeSave766A.java')};create(HERE/'profile_save766a.json',p)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Doc/SaveLoadRestorationGraph.json',sha256=sha(ROOT/'Doc/SaveLoadRestorationGraph.json')),provenance='765E490DD7direct490A22;431800direct431730/413C70;431690direct431590/40E270;765D40A4C0direct431D30/409AE0;fixed578204confirmedslot0=>431700. All56acceptedentry/interiorlistingschecked first. Adjacentvtablewordsfrom765Aprobenotused.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required beforelive. No arbitrarytarget/nativeexecution/content/semanticgrant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save766a.py','NativeSave766A.java','test_save766a.py','profile_save766a.json','owned_job.py')]))
with (HERE/'Save766.md').open('x',encoding='utf-8') as f:f.write('# Data lifecycle and surface dependencies766\n\nExactly490A22/431700/431730/431590/431D30/409AE0/413C70/40E270from765nativecalls andtheconfirmed578204slot0. Full56acceptedentry/interioradmissionretained. Reviewed765Afixednames/array/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/quarantinelimits retained.20safetychecksrequiredbeforelive. No arbitrarytargets/nativeexecution/assetpayload/semanticacceptance. No GameSystemsmetadata editswhilelive.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save766a`** Data map lifecycle/surface allocation under [Save766](Save766.md):490A22/431700/431730/431590/431D30/409AE0/413C70/40E270,full56accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('766Aprepared:8fixeddependencies/56acceptedjobschecked;20safetychecksrequired.')
