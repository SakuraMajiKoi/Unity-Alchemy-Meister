"""Fixed cleanup/allocation/error batch after complete accepted evidence reuse."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save772';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['0044c8b0','00561c4e','005604ac','0055e25f'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets)
assert lookup['acceptedJobs']==64
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:matches[a].append(dict(path=job['export']['path'],sha256=sha(p),start=w['start']))
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches))
assert count==137 and not any(lookup['addresses'].values()) and not any(matches.values()),'Reuse accepted matches before collecting'
old='0x412cf0L,0x561b7eL,0x561b95L,0x55c488L,0x55c998L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save771a.py','NativeSave771A.java','test_save771a.py'):
    s=(HERE/name).read_text().replace('771a','772a').replace('771A','772A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed VM retirement and CRT registration dependencies','fixed Data-array retirement and CRT cleanup allocation error conversion')
    with (HERE/name.replace('771a','772a').replace('771A','772A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save771a.json').read_text());p['operation']='native-save772a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save772a.py','owned_job.py','NativeSave772A.java')};create(HERE/'profile_save772a.json',p)
scope='Exactly44C8B0callbackPUSHat412F6B/call55828Eat412F7B;561C4Efrom561B95;5604ACfrom561B95;55E25Ffrom55C998. All64acceptedjobs288listings/137olderwindowscheckedfirst;MCP20catalogdoesnotinclude4targets. Reviewed771Afixednames/array/scopeonly;8192bytes/4096instructions/two30sdecompile/hash-onlyC/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownedprocess/quarantinegatesunchanged. No arbitrarytarget/originalexecution/APIinvocation/contentorsemanticgrant;20safetychecksbeforelive. NoGameSystemsmetadatawriterwhilelive. Cold/errorCRTclosuresmustnotbeinventedasnormal-successB7prerequisites.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save772a.py','NativeSave772A.java','test_save772a.py','profile_save772a.json','owned_job.py')]))
with (HERE/'Save772.md').open('x',encoding='utf-8') as f:f.write('# Data-array and registration cleanup dependencies772\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save772a`** under [Save772](Save772.md):44C8B0/561C4E/5604AC/55E25F, reviewed771Anames/array/scopeonly;fullaccepted/windowreuse/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('772fixed4prepared;64acceptedjobs288listings/137windowsreused;20safetychecksrequired.')
