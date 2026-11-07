"""Retain845liveness evidence;align headless frames with ordinary Unity host."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save846';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
with (OUT/'host-pipeline-investigation-A.json').open('x') as f:json.dump(dict(status='RETAINED_MAP_ACTION_TIMEOUT_UNDER_INVESTIGATION',failure=dict(path='Tools/Artifacts/Save845/VerifiedA/failure.json',sha256=sha(ROOT/'Tools/Artifacts/Save845/VerifiedA/failure.json')),
    observation='845poll throttle avoids journal exhaustion;route offers Town region/selector click then ends at ALLMAPidle without settlingTown. No successful transition claim. Investigate full host frame pipeline and source/mode/return metadata before changing runtime return semantics.',
    correction='Headless test must call ordinary PresentCanonicalFrame on every eligible waiting pass as Unity does,including empty short-sleep polls. Keep diagnostic1ms scheduling yield outside measured frame work. Retain bounded numeric mode-write/rootcall/return flow and raw saved root resume instruction. Runtime remains844unchanged; no guessed resume increments or native timing changes.'),f,indent=2);f.write('\n')
for src,dest in [('Build-Save845.py','Build-Save846.py'),('Verify-Save845.py','Verify-Save846.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save845','Save846').replace('BUILT845','BUILT846').replace('frozen845','frozen846')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared846faithful headless frame pipeline/return-flow evidence;runtime unchanged,all prior failures retained.')
