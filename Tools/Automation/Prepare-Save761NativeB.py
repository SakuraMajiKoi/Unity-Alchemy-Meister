"""Fixed shared-string fallback cleanup/registration and destination writer."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save761'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a91d4fa8d45f408c8cab925ddd1f49a6/exports/function-00424550.txt'
rows=parse(p.read_text());assert ('00424595','PUSH','0x573290') in rows and ('004245b5','CALL','0x00557eed') in rows
q=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/dc66d4d1089b402bade1d33623591330/exports/function-0042cd60.txt';assert ('0042cd97','CALL','0x0042c600') in parse(q.read_text())
targets=['00573290','00557eed','0042c600'];old='0x471270L,0x48f110L,0x424550L,0x46ef50L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save761a.py','NativeSave761A.java','test_save761a.py'):
    s=(HERE/name).read_text().replace('761a','761b').replace('761A','761B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed startup/settings/shared-lookup dependencies','fixed shared-string fallback and destination dependencies')
    with (HERE/name.replace('761a','761b').replace('761A','761B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save761a.json').read_text());profile['operation']='native-save761b';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save761b.py','owned_job.py','NativeSave761B.java')}
with (HERE/'profile_save761b.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
review=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sourcePins=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (p,q)],
    delta='761A names/targetarray/scope only;two direct callees plus fixed registered cleanup pointer. Same20safetychecks/freshproject/input/source/install/quarantine/resource/process/numeric limits;no arbitrarytarget/nativeexecution/fullsemanticgrant.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save761b.py','NativeSave761B.java','test_save761b.py','profile_save761b.json','owned_job.py')])
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:json.dump(review,f,indent=2);f.write('\n')
p=HERE/'Save761.md';p.write_text(p.read_text()+'\n761Bfixes573290registered cleanup pointer,557EEDregistration directcallee and42C600destination writer from pinned761A/760Bnumeric sites. Reviewed761A names/array/scope only;20safetychecks andallprecedinglimits retained. ReviewBpins underSave761. NoGameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save761b`** shared-string fallback/registration/destination batch under [Save761](Save761.md),threefixed761A/760Bsites;reviewed761Anames/array/scope delta only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('Prepared761B; fixed fallback callback/registration and destination writer;20safetychecks required.')
