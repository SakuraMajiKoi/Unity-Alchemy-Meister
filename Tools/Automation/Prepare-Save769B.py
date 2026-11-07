"""Fixed CRT registration and preload status consumers after complete reuse lookup."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['0055c1fe','00557dca','00557ee7','0041a0b0']
lookup=json.loads((OUT/'remaining-export-admission-A.json').read_text())
assert lookup['full']['acceptedJobs']==61 and lookup['numericWindows']==137
assert all(not lookup['full']['addresses'][a] and not lookup['matches'][a] for a in targets)
old='0x4165c0L,0x557eb1L,0x49610fL,0x40bba0L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save769a.py','NativeSave769A.java','test_save769a.py'):
    s=(HERE/name).read_text().replace('769a','769b').replace('769A','769B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    with (HERE/name.replace('769a','769b').replace('769A','769B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save769a.json').read_text());p['operation']='native-save769b';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save769b.py','owned_job.py','NativeSave769B.java')};create(HERE/'profile_save769b.json',p)
scope='Exactly55C1FE/557DCA/557EE7directcalleesofaccepted557EB1;41A0B0preloadentryidentifiedinDarkshadedocstoverify,notrawinterioraddresses41EFD1/424673/412D91. All61acceptedjobs274listings/137olderwindowscheckedfirst. Reviewed769Afixednames/arrayonly;8192bytes/4096instructions/two30sdecompile/hash-onlyC/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownedprocess/quarantinegatesunchanged. No arbitrarytarget,originalexecution,APIexecutionorsemanticgrant;20safetychecksbeforelive.'
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save769b.py','NativeSave769B.java','test_save769b.py','profile_save769b.json','owned_job.py')]))
p=HERE/'Save769.md';p.write_text(p.read_text()+'\n\nFixed769B: '+scope+'\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save769b`** under [Save769](Save769.md):55C1FE/557DCA/557EE7/41A0B0, reviewed769A names/array only;accepted-entry/interior/windowreuse admission andall20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('769B fixed4prepared;all61acceptedjobs/137windowsreused;20safetychecksrequired.')
