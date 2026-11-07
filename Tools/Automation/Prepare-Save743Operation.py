"""Fixed loader/present dependency batch derived from retained direct calls."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save743'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old='0x411a40L,0x425450L,0x425320L,0x418ec0L,0x4236b0L'
new='0x407ab0L,0x44ed50L,0x476ef0L,0x476f30L'
for name in ('launcher_save742a.py','NativeSave742A.java','test_save742a.py'):
    text=(HERE/name).read_text().replace('742a','743a').replace('742A','743A').replace(old,new).replace('fixed five native control/host-pump dependencies','fixed four native loader/present dependencies')
    with (HERE/name.replace('742a','743a').replace('742A','743A')).open('x',encoding='utf-8') as f:f.write(text)
profile=json.loads((HERE/'profile_save742a.json').read_text());profile['operation']='native-save743a'
profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save743a.py','owned_job.py','NativeSave743A.java')}
with (HERE/'profile_save743a.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
graph=ROOT/'Tools/Artifacts/Save737/native-load-observed-callgraph.json'
observed=json.loads(graph.read_text())
assert {'00407ab0','0044ed50'} <= {r['target'] for r in observed['calls']}
present=ROOT/'Tools/Artifacts/OpcodeBatch/native-20C-20E/callee-489c40.txt'
text=present.read_text()
assert '00489c55  CALL 0x00476ef0' in text and '00489d9b  CALL 0x00476f30' in text
record=dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets={'00407ab0':'40FAA0 direct call from retained737graph','0044ed50':'40FAA0 direct call from retained737graph','00476ef0':'489C40 presentation entry at489C55','00476f30':'489C40 presentation end at489D9B'},delta='Only fixed operation/class/export names,scope wording and literal targets differ from742A. All bounds,fresh UUID/exclusive writes,pins,process ownership,25%CPU/2GiB memory,1GiB Java heap,numeric-only output,C discarded/twice-hashed,30s decompile and timeout gates retained. No arbitrary targets/scripts or original execution.',inputs=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (graph,present)],sources=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save743a.py','NativeSave743A.java','test_save743a.py','profile_save743a.json','owned_job.py')])
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
print('Prepared fixed743four-target operation;no process launched.')
