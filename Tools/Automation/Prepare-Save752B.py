"""Fixed scope-selected failure callbacks and registered-handler callees."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
metadata=OUT/'fixed-scope-metadata-A.json';scopes=json.loads(metadata.read_text(encoding='utf-8'));assert scopes['scopes'][0]['levelZero']['filter']=='00558253' and scopes['scopes'][0]['levelZero']['handler']=='0055827c'
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/93decd6477b44a54b1e5de55bc6c9d4c/exports/function-00560620.txt';text=p.read_text(encoding='utf-8')
targets=['00558253','0055827c','00556eae','0056bd52','0056bd69','0056bd82','0056bd9b','0056a950']
assert all('CALL 0x'+t in text for t in targets[2:])
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','752b').replace('749A','752B').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed scope-selected failure and handler-dispatch helpers')
    with (HERE/name.replace('749a','752b').replace('749A','752B')).open('x',encoding='utf-8') as f:f.write(s)
assert new in (HERE/'NativeSave752B.java').read_text(encoding='utf-8')
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save752b';profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save752b.py','owned_job.py','NativeSave752B.java')};create(HERE/'profile_save752b.json',profile)
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in (metadata,p)],delta='Only fixedname/target/scope from749A;two codepointers from84bytefixedscope metadata,sixdirectcalls from752Ahandler. No arbitrarytables/targets/scripts/new export mechanism. All8192byte/4096instruction/2x30sC-hash-only/source/input/install/research/resource/ownership/numeric-output/quarantine/fresh-project gates retained;20safetychecks beforejob. Prior-export discovery found none of these eight under approvedattempt exports.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save752b.py','NativeSave752B.java','test_save752b.py','profile_save752b.json','owned_job.py')]))
with (HERE/'Save752.md').open('a',encoding='utf-8') as f:f.write('\n752B exactly558253/55827Cfromfixedlevel-zero scope filter/handler pointers;556EAE/56BD52/56BD69/56BD82/56BD9B/56A950from752Aregisteredhandlerdirectcalls. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytargets/tables/scripts or nativepreservation acceptance. Review:Tools/Artifacts/Save752/native-operation-review-B.json.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save752b`** failure-callback/handler-dispatch operation is allowlisted under [Save752](Save752.md). Eightfixedtargets derive from752A/directcalls andthreefixedlevel-zero scope records. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared752B eight fixed targets;no native execution.')
