"""Prepare fixed741 teardown/error helpers from reviewed740 template."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save741'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
pe=json.loads((OUT/'native-fixed-pe-B.json').read_text());assert pe['imageHelperVtable']['firstTarget']=='00403a70'
old='0x403650L,0x4036d0L,0x403950L,0x435e90L';new='0x403680L,0x403a70L,0x4348f0L,0x434760L'
for name in ('launcher_save740a.py','NativeSave740A.java','test_save740a.py'):
    source=(HERE/name).read_text()
    assert old in source or name.startswith('launcher')
    source=source.replace('740a','741a').replace('740A','741A').replace(old,new).replace('fixed four native image-file/transfer dependencies','fixed four native image teardown/error dependencies')
    with (HERE/name.replace('740a','741a').replace('740A','741A')).open('x',encoding='utf-8') as f:f.write(source)
profile=json.loads((HERE/'profile_save740a.json').read_text());profile['operation']='native-save741a'
profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save741a.py','owned_job.py','NativeSave741A.java')}
create(HERE/'profile_save741a.json',profile)
paths=['Tools/Artifacts/Save741/native-fixed-pe-B.json','Doc/Game Systems/ToolingIsolation/Attempts/3597d4dc74634d4a902d6637eacf294b/exports/function-00435e90.txt','Tools/Artifacts/CombatC3Animated/NativeStartup336LegacyDescriptors/function-00435b80.txt']
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_SOURCE_DELTA_REVIEWED',targets={'00403680':'435F5B private image cleanup','00403a70':'574850image-helper vtable first slot, fixedPEread','004348f0':'435F3C/435CF8renderer result formatter','00434760':'435CE8renderer surface-format formatter'},delta='Only fixed addresses,names,exports differ from reviewed740A;unchanged8192byte/4096instruction caps,two30s decompiles,numeric exports/C hashes,exclusive fresh projects,pinned input/install/baseline/ownedjob and resource/quarantine gates. No arbitrary targets/script/flags/native game execution;20safetychecks required first.',inputs=[dict(path=n,sha256=sha(ROOT/n)) for n in paths],sources=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save741a.py','NativeSave741A.java','test_save741a.py','profile_save741a.json','owned_job.py')]))
print('Prepared fixed741operation;no process launched.')
