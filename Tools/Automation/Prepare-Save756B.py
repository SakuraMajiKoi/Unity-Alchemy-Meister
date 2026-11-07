"""One fixed direct string-allocation callee, unchanged trusted boundaries."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save756'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/f179960892d54dbd9dcd5a1fa49b034d/exports/function-00409990.txt';assert 'CALL 0x00408f40' in p.read_text()
for n in ('launcher_save756a.py','NativeSave756A.java','test_save756a.py'):
    s=(HERE/n).read_text().replace('756a','756b').replace('756A','756B').replace('0x409990L','0x408f40L').replace('fixed string-growth direct callee','fixed string-allocation direct callee')
    with (HERE/n.replace('756a','756b').replace('756A','756B')).open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((HERE/'profile_save756a.json').read_text());d['operation']='native-save756b';d['source_sha256']={n:sha(HERE/n) for n in ('launcher_save756b.py','owned_job.py','NativeSave756B.java')}
with (HERE/'profile_save756b.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PRIMARY_FIXED_DELTA_REVIEWED',target='00408f40',source=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),delta='Reviewed756A names/target/scope only. Direct CALL409A06;all source/input/install/research/resource/quarantine/freshproject/numeric/process gates unchanged.20safetychecks required. No arbitrarytarget/nativeexecution/semanticgrant.'),f,indent=2);f.write('\n')
with (HERE/'Save756.md').open('a',encoding='utf-8') as f:f.write('\n756B exactly408F40 from756AdirectCALL409A06, reviewed756A fixed-name/target/scope delta retaining all gates. Twenty safety checks before fresh job. No semantic acceptance grant.\n')
p=HERE/'OperatingMode.md';s=p.read_text();s=s.replace('Safe static/synthetic checks:\n','Safe static/synthetic checks:\n\nFixed **`native-save756b`** string-allocation operation under [Save756](Save756.md) exactly408F40from756Adirectcall;reviewedfixedtargetdelta retainsall gates/20safetychecks. No arbitrarytarget/nativeexecution/semanticgrant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared756B one fixed direct allocation callee; no execution.')
