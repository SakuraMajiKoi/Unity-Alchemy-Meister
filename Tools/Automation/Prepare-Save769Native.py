"""Fixed startup/shared/error/platform frontier batch after full accepted-evidence reuse checks."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['004165c0','00557eb1','0049610f','0040bba0']
lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets);assert lookup['acceptedJobs']==60 and not any(lookup['addresses'].values())
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256'];d=json.loads(p.read_text())
    for w in d['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:matches[a].append(dict(path=job['export']['path'],sha256=job['export']['sha256'],start=w['start']))
assert count==137 and not any(matches.values())
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindowJobs=len(windows['jobs']),numericWindows=count,windowMatches=matches,scope='All60acceptedfunction-arrayresults/270listings entries AND interiors, plus58oldernumericwindowjobs/137windows checked. No matching export;summary/invalid/oversize unassessedmetadata is not a match or full evidence.'))
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','769a').replace('765A','769A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed startup shared exit-registration error-path and platform configuration helpers')
    with (HERE/name.replace('765a','769a').replace('765A','769A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save765a.json').read_text());profile['operation']='native-save769a';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save769a.py','owned_job.py','NativeSave769A.java')};create(HERE/'profile_save769a.json',profile)
scope='Exactly4165C0from48F110startuparound40CBB0;557EB1from557EEDregisteredexit wrapper;49610Ffrom49616ED3Dcallbackconfiguration;40BBA0from431B90log-pathcaller. All60acceptedentries/interiors and58olderjobs137numericwindows checked,none matches. Reviewed765Afixednames/array/scope delta only;8192bytes/4096instructions/two30sdecompile/hash-only/noC/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/ownership/quarantine gates retained.20safetychecks beforelive. No arbitrarytarget/script/nativeexecution/stringdecode/OScallback/semanticclosure grant. NoGameSystemsmetadata editswhilelive.'
with (HERE/'Save769.md').open('x',encoding='utf-8') as f:f.write('# Startup/shared/error/platform frontier helpers769\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save769a`** under [Save769](Save769.md):4165C0/557EB1/49610F/40BBA0,allacceptedentry/interiorandnumericwindowreusechecksfirst. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',scope=scope,targets=targets,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save769a.py','NativeSave769A.java','test_save769a.py','profile_save769a.json','owned_job.py')]))
print('769fixed4helperbatch prepared;60fulljobs/137olderwindows no match;20safetychecks required before live.')
