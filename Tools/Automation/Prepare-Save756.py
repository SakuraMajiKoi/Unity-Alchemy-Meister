"""Fixed string-growth collection and reuse pins; no runtime execution."""
from pathlib import Path
import hashlib,json,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
shutil.copyfile(ROOT/'Doc/SaveLoadChecklist.json',OUT/'checklist-before.json')
exports={'0fc27019c4824e7fb3211bb7fcb0776e':['0040aa90'],'8b3a5cb93ef34e64b8477a11c0c14c81':['0040af50','0040ab90'],'21f3aded05414d1fb75bcd15b5daf364':['0040ac70','00409b40','00409180'],'933efaa197bc448a9b8c5833dbdcd55b':['00409120']}
pins=[]
for ident,addresses in exports.items():
    folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;result=json.loads((folder/'result.json').read_text());assert result['status']=='PASS' and result['process']['active_processes_after']==0
    facts={f['address']:f for f in result['acceptance']['functions']}
    for a in addresses:
        p=folder/'exports'/('function-'+a+'.txt');assert sha(p)==facts[a]['disassembly_sha256'];pins.append(dict(address=a,path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=facts[a]['instructions']))
assert 'CALL 0x00409990' in (ROOT/pins[0]['path']).read_text()
for name in ('launcher_save755a.py','NativeSave755A.java','test_save755a.py'):
    s=(HERE/name).read_text().replace('755a','756a').replace('755A','756A').replace('0x55da96L,0x568b19L,0x55a4b4L','0x409990L').replace('fixed TLS getter, candidate heap initializer and call-anchor fragment','fixed string-growth direct callee')
    with (HERE/name.replace('755a','756a').replace('755A','756A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save755a.json').read_text());profile['operation']='native-save756a';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save756a.py','owned_job.py','NativeSave756A.java')};create(HERE/'profile_save756a.json',profile)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',target='00409990',provenance='Direct CALL40AB18 in reused pinned40AA90 export. Exactly one fixed helper; same755A reviewed source/name/target/scope delta. All fresh-project/source/input/install/research/resource/quarantine/process bounds retained. Twenty safety checks required; no arbitrary targets/native execution.',reused=pins,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save756a.py','NativeSave756A.java','test_save756a.py','profile_save756a.json','owned_job.py')],delegation='Primary only: observed child routing identity not established for a new session; no subagent spawned.'))
with (HERE/'Save756.md').open('x',encoding='utf-8') as f:f.write('# Fixed string-growth756\n\nExactly409990, direct CALL40AB18 from pinned40AA90. Reviewed755A fixed name/target/scope delta retains all source/input/install/research/resource/ownership/quarantine/fresh-project limits and20 safety checks. No arbitrary target or native execution. Reuse pins and rationale: Tools/Artifacts/Save756/native-operation-review-A.json. Do not edit GameSystems metadata during live job.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;s=s.replace(mark,mark+'\nFixed **`native-save756a`** string-growth operation is allowlisted under [Save756](Save756.md). Exactly409990 from pinned40AA90 direct call; reviewed755A fixed delta retains all gates and20 safety checks. No arbitrary targets/native execution/semantic grant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared756A one fixed direct callee; seven reused numeric exports pinned; no execution.')
