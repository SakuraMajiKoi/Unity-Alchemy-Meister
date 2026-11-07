"""Fixed related normal-audio owner batch after complete accepted/window reuse."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save777';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['00541ee0','0046ac10','0048b400','0048bb00','0048acd0','00404100','004663a0','0046dd50'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets)
old=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());jobs=[j['export'] for j in old['jobs']]
result=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/337f8c4f77324d898e826b6b986e5cd1/result.json';b=json.loads(result.read_text());assert b['status']=='PASS';jobs.append(dict(path=result.parent.relative_to(ROOT).as_posix()+'/exports/save776b.json',sha256=b['export_sha256']))
matches={a:[] for a in targets};count=0
for pin in jobs:
    p=ROOT/pin['path'];assert sha(p)==pin['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;seen={i['address'] for i in w['instructions']}
        for a in targets:
            if int(a,16) in seen:matches[a].append(dict(path=pin['path'],start=w['start']))
assert lookup['acceptedJobs']==66 and count==141 and not any(lookup['addresses'].values()) and not any(matches.values())
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches))
oldArray='0x44c8b0L,0x561c4eL,0x5604acL,0x55e25fL';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save772a.py','NativeSave772A.java','test_save772a.py'):
    s=(HERE/name).read_text().replace('772a','777a').replace('772A','777A')
    if not name.startswith('launcher_'):assert oldArray in s;s=s.replace(oldArray,array)
    s=s.replace('fixed Data-array retirement and CRT cleanup allocation error conversion','fixed normal native audio owners and FilterMapper helper')
    with (HERE/name.replace('772a','777a').replace('772A','777A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save772a.json').read_text());p['operation']='native-save777a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save777a.py','owned_job.py','NativeSave777A.java')};create(HERE/'profile_save777a.json',p)
scope='Exactly8targetsfrompinned776directCALLinstructions:541EE0@54217B/5421EEfragments;46AC10@469C7B;404100@469CC7;4663A0@469CF3;46DD50@469D1F;48B400@48B078;48BB00@48B211;48ACD0@48B23D. All66acceptedjobs294listings/141numericwindowscheckedfirst;MCP20outside. Reviewed772Afixednames/array/scopeonly,normalgetFunctionAt/createfromprovenCALLtargets,no-containing-functionassumption/auto-analysischange.8192bytes4096instructions/two30sC-hashonly/25percentCPU/2GiBjob/1GiBheap/600s/freshinput/source/installpins/quarantine/ownedprocessgatesunchanged.20safetychecksfirst;noGameSystemsmetadatawriterwhilelive. No originalexecution/API/COM/registry/media/content/semantic/adoption/B7grant. FilterMapperhelpernotautomaticallyloadprerequisite;child/audioalias/lifetime/error/source-clockcompletenessremainsunknown.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save777a.py','NativeSave777A.java','test_save777a.py','profile_save777a.json','owned_job.py')]))
with (HERE/'Save777.md').open('x',encoding='utf-8') as f:f.write('# Normal audio owner and FilterMapper helper batch777\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save777a`** under [Save777](Save777.md):8pinned776directCALLtargets,66fulljobs/141windowsreuse,20safetychecks/reviewedfixedarray/alllimits. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('777fixed8prepared;66acceptedjobs294listings/141windows reused;20 safety checks required.')
