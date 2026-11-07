"""Reuse admitted audio evidence, then fixed missing wrapper/decoder batch."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save779';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['0048c070','0048bab0','0048ba50','004901f0','0046d840','0046cc50','0048c120'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets+['0044ed50'])
assert lookup['addresses']['0044ed50'] and all(not lookup['addresses'][a] for a in targets)
old=read(ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json');jobs=[j['export'] for j in old['jobs']]
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/337f8c4f77324d898e826b6b986e5cd1/result.json';d=read(p);jobs.append(dict(path=p.parent.relative_to(ROOT).as_posix()+'/exports/save776b.json',sha256=d['export_sha256']))
matches={a:[] for a in targets};count=0
for pin in jobs:
    p=ROOT/pin['path'];assert sha(p)==pin['sha256']
    for w in read(p)['windows']:
        count+=1;seen={i['address'] for i in w['instructions']}
        for a in targets:
            if int(a,16) in seen:matches[a].append(dict(path=pin['path'],start=w['start']))
assert lookup['acceptedJobs']==67 and count==141 and not any(matches.values())
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches))
reused=['Tools/Artifacts/CombatC3Animated/'+r for r in ('BgmFadeStart/function-00469f80.txt','BgmFadeOwnerContract/function-0041e550.txt','BgmVolumeDetails/function-0046a0c0.txt','BgmVolumeDetails/function-00469e90.txt')]
create(OUT/'historical-fade-reuse-A.json',dict(scope='Earlierpinned144/nativebodyprovenanceleads;notnewnativeacceptanceoraddedsourceJob. 469F80writes418=0/41C=stepand424=targetbeforevirtualbackendcalls.41E550bindsVM+A4C2C;46A0C0updates418using41C. This narrowsA08laterproducerquestion,notloadcallerpreservation/privateknownness. No freshdefault or newexportassumed.',sources=[dict(path=r,sha256=sha(ROOT/r)) for r in reused]))
before='0x541ee0L,0x46ac10L,0x48b400L,0x48bb00L,0x48acd0L,0x404100L,0x4663a0L,0x46dd50L';after=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save777a.py','NativeSave777A.java','test_save777a.py'):
    s=(HERE/name).read_text().replace('777a','779a').replace('777A','779A')
    if not name.startswith('launcher_'):assert before in s;s=s.replace(before,after)
    s=s.replace('fixed normal native audio owners and FilterMapper helper','fixed native audio wrapper and decoder receivers')
    with (HERE/name.replace('777a','779a').replace('777A','779A')).open('x',encoding='utf-8') as f:f.write(s)
p=read(HERE/'profile_save777a.json');p['operation']='native-save779a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save779a.py','owned_job.py','NativeSave779A.java')};create(HERE/'profile_save779a.json',p)
scope='Exactly7proven776/777directCALLtargets:48C070@48B429,48BAB0@48BB17,48BA50@48AD60/48AD8D,4901F0@48B0F6/46D840@48B121/46CC50@48B150,48C120@48BB8B/48BBE5/48BCB5. All67acceptedjobs302listings/141numericwindowscheckedfirst;44ED50alreadyacceptedandREUSED,oldfade144evidencereusedwithoutnativepromotion. Primaryreviewsfixednames/array/scopeonlyfrom777;8192bytes4096instructions/function/two30sC-hashonly/25percentCPU/2GiBjob/1GiBheap/600s/freshattempts.20safetychecksrequired;no metadatawriterwhileGhidralive. No nativeAPI/device/COM/registry/original/media/contentexecutionorsemantic/adoption/B7grant. ErrorbranchhelpersnotautomaticallysuccessfulB7prerequisites.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save779a.py','NativeSave779A.java','test_save779a.py','profile_save779a.json','owned_job.py')]))
with (HERE/'Save779.md').open('x',encoding='utf-8') as f:f.write('# Audio wrapper/decoder receivers779\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save779a`** under [Save779](Save779.md):7provenaudioCALLtargets;67jobs/141windowsreuse/20safetychecks/alllimits.No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');raw="Get-Content guessed Doc/NativeDataLifetime771.md failed:Cannot find path. Actual discovered document Doc/NativeRetirementDependencies771.md. No unchanged retry or source mutation.";p=OUT/'guessed-771-doc-A.json';create(p,dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw));h['record_failure'](ROOT,dict(test='Save779 guessed771doc',build='none',subsystem='workflow',classification='Failed guessed evidence path',normalized_signature='guessed-771-doc',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('PREPARED779fixed7;44ED50reused;20safetychecksrequired')
