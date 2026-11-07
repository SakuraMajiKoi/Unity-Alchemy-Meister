"""Fixed VM vtable receiver and CRT registration callees; no guessed entries."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
targets=['00413c40','0055c207','00561c57','0056058b','0056053d']
lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets,OUT/'restoration-graph-S.json')
assert lookup['acceptedJobs']==62 and not any(lookup['addresses'].values())
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:matches[a].append(dict(path=job['export']['path'],start=w['start']))
assert count==137 and not any(matches.values())
create(OUT/'accepted-export-admission-C.json',dict(full=lookup,windowMatches=matches,numericWindows=count))
old='0x55c1feL,0x557dcaL,0x557ee7L,0x41a0b0L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save769b.py','NativeSave769B.java','test_save769b.py'):
    s=(HERE/name).read_text().replace('769b','769c').replace('769B','769C')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    with (HERE/name.replace('769b','769c').replace('769B','769C')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save769b.json').read_text());p['operation']='native-save769c';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save769c.py','owned_job.py','NativeSave769C.java')};create(HERE/'profile_save769c.json',p)
scope='Exactly413C40fromconstructorprovenVMvtable5761ECslot0;55C207from557EE7;561C57from55C1FE;56058B/56053Dfrom557DCA. All62acceptedjobs278listingsand137olderwindowscheckedfirst;rawinterioraddressesnotfunctionstarts. Reviewed769Bfixednames/arrayonly;8192bytes/4096instructions/two30sdecompile/hash-onlyC/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownedprocess/quarantinegatesunchanged. No arbitrarytarget/originalexecution/APIinvocationorsemanticgrant;20safetychecksbeforelive.'
create(OUT/'native-operation-review-C.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save769c.py','NativeSave769C.java','test_save769c.py','profile_save769c.json','owned_job.py')]))
p=HERE/'Save769.md';p.write_text(p.read_text()+'\n\nFixed769C: '+scope+'\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save769c`** under [Save769](Save769.md):413C40/55C207/561C57/56058B/56053D, reviewed769Bnames/arrayonly;fullaccepted/windowadmission/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('769Cfixed5prepared;all62acceptedjobs/137windowsreused;20safetychecksrequired.')
