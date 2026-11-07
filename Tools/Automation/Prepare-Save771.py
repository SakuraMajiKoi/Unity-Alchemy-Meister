"""Batch VM retirement and CRT registration dependencies from pinned769 calls."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['00412cf0','00561b7e','00561b95','0055c488','0055c998']
lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets)
assert lookup['acceptedJobs']==63
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:matches[a].append(dict(path=job['export']['path'],sha256=sha(p),start=w['start']))
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches))
assert count==137 and not any(lookup['addresses'].values()) and not any(matches.values()),'Accepted evidence found:reuse before any new collection'
old='0x413c40L,0x55c207L,0x561c57L,0x56058bL,0x56053dL';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save769c.py','NativeSave769C.java','test_save769c.py'):
    s=(HERE/name).read_text().replace('769c','771a').replace('769C','771A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed startup shared exit-registration error-path and platform configuration helpers','fixed VM retirement and CRT registration dependencies')
    with (HERE/name.replace('769c','771a').replace('769C','771A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save769c.json').read_text());p['operation']='native-save771a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save771a.py','owned_job.py','NativeSave771A.java')};create(HERE/'profile_save771a.json',p)
scope='Exactly412CF0fromVMvtable5761ECslot0receiver413C40;561B7Efrom55C207;561B95/55C488from561C57;55C998from56053D. All63acceptedjobs283listingsand137olderwindowscheckedfirst. Reviewed769Cfixednames/array/scopeonly;8192bytes/4096instructions/two30sdecompile/hash-onlyC/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownedprocess/quarantinegatesunchanged. No arbitrarytarget/originalexecution/APIinvocation/contentorsemanticgrant;20safetychecksbeforelive. NoGameSystemsmetadatawriterwhilelive.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save771a.py','NativeSave771A.java','test_save771a.py','profile_save771a.json','owned_job.py')]))
with (HERE/'Save771.md').open('x',encoding='utf-8') as f:f.write('# VM retirement and CRT registration dependencies771\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save771a`** under [Save771](Save771.md):412CF0/561B7E/561B95/55C488/55C998, reviewed769Cnames/array/scopeonly;fullaccepted/windowadmission/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('771fixed5prepared;all63acceptedjobs283listings/137windowsreused;20safetychecksrequired.')
