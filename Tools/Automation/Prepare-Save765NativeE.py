"""Fixed Data lifecycle bodies plus the nested surface argument adjuster."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00431800','004304c0','00430500','00431690','00490dd7'];lookup=json.loads((OUT/'accepted-export-admission-E.json').read_text());assert lookup['acceptedJobs']==55 and all(not lookup['addresses'][a] for a in targets)
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','765e').replace('765A','765E')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed Data lifecycle and nested surface argument adjuster')
    with (HERE/name.replace('765a','765e').replace('765A','765E')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save765e';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save765e.py','owned_job.py','NativeSave765E.java')};create(HERE/'profile_save765e.json',p)
create(OUT/'native-operation-review-E.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,graph=dict(path='Tools/Artifacts/Save765/restoration-graph-L.json',sha256=sha(OUT/'restoration-graph-L.json')),provenance='Accepted413E50constructsDataVM+4D7Cvia431800;accepted40D1E0writer calls430500;Darkshade195035bytehand-writtenkamidori-scenes-analysis.md identifies4304C0reset/431690destructor as secondary hypotheses requiring native verification;765D490DFEdirect490DD7. All55acceptedentry/interiorlistingschecked first.',delta='765Afixednames/targetarray/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine bounds retained.20safetychecks required before live. No arbitrary target/native execution/content/semantic grant.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save765e.py','NativeSave765E.java','test_save765e.py','profile_save765e.json','owned_job.py')]))
p=HERE/'Save765.md';p.write_text(p.read_text()+'\n765Efixes431800/4304C0/430500/431690Data lifecycle bodies and490DD7nested surface adjuster. Accepted nativecallers plus boundedDarkshadehand-written lifecyclehypotheses;all55acceptedentry/interiorlistingschecked. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewEunderSave765. NoGameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save765e`** Data lifecycle/nested surface argument adjuster under [Save765](Save765.md):431800/4304C0/430500/431690/490DD7;full55accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('765Eprepared:5fixedtargets;55acceptedjobschecked;20safetychecks required.')
