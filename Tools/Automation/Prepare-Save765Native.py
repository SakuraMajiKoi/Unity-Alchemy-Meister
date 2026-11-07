"""Three missing resource constructors/error receiver; retain existing full patch export."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
targets=['004334f0','0046af00','00431c00'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets+['0044ec27'])
assert all(not lookup['addresses'][a] for a in targets) and lookup['addresses']['0044ec27']
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create(OUT/'accepted-export-admission-A.json',lookup)
old='0x44eab0L,0x47e4f0L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save763a.py','NativeSave763A.java','test_save763a.py'):
    s=(HERE/name).read_text().replace('763a','765a').replace('763A','765A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed source-open and secondary-resource restoration callees','fixed secondary-surface constructors and error receiver')
    with (HERE/name.replace('763a','765a').replace('763A','765A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save763a.json').read_text());p['operation']='native-save765a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save765a.py','owned_job.py','NativeSave765A.java')};create(HERE/'profile_save765a.json',p)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,admission=dict(path='Tools/Artifacts/Save765/accepted-export-admission-A.json',sha256=sha(OUT/'accepted-export-admission-A.json')),
    provenance='47B700@47B9DB/47BA1Fdirect constructorcalls4334F0/46AF00;476650@476673/47668Edirect errorreceiver431C00. All51acceptedjobs/entries/containednumericaddresseschecked;noneaccepted. Reuse102instruction630000exportincluding44EC27;no duplicatecollection.',
    delta='763A fixed names/targetarray/scope only;8192bytes/4096instructions perfunction,two30sdecompilehashes,25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownership/numeric-output/quarantine unchanged.20safetychecks required. No nativeexecution/assetpayload/semantic/runtimeadoptiongrant.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py','profile_save765a.json','owned_job.py')]))
with (HERE/'Save765.md').open('x',encoding='utf-8') as f:f.write('# Resource constructors and error receiver765\n\nExactly4334F0/46AF00from47B700and431C00from476650. Fullacceptedentry/interiorlookup retained underSave765;reuse630000largerexport. Reviewed763Afixednames/array/scope only. All8192byte/4096instruction/two30sdecompile/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/quarantine limits retained.20safetychecks required beforelive. No arbitrarytargets/nativeexecution/assetpayload/semanticacceptance. No GameSystemsmetadata edits whilelive.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save765a`** secondary-surface constructors/errorreceiver under [Save765](Save765.md):exact4334F0/46AF00/431C00frompinnedcallers;allacceptedentries/interiorscheckedfirst. Reviewed763Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('765A prepared:3fixedmissingtargets,51acceptedjobschecked;20safetychecks required.')
