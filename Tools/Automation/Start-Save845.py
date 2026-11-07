"""Retain844headless busy-poll limit;throttle diagnostics without changing game clocks."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save845';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
with (OUT/'polling-correction-A.json').open('x') as f:json.dump(dict(status='RETAINED_HEADLESS_POLLING_LIMIT',
    failure=dict(path='Tools/Artifacts/Save844/VerifiedA/failure.json',sha256=sha(ROOT/'Tools/Artifacts/Save844/VerifiedA/failure.json')),
    observation='844headless test performs3982747Ticks/2144complete frames and exhausts the existing4000000observation journal limit. No journal limit/native clock/VM timing change is authorized or needed for this diagnostic correction.',
    correction='Headless harness yields the host scheduler for1ms only on blocked/budget/empty-short-sleep polls. This is a diagnostic throttle,not an authored wait or native constant. Continue sampling the same physical clock/ordinary GameSession. Export numeric last source/opcode/label and input-tour events even on failure;do not infer gameplay completion.'),f,indent=2);f.write('\n')
for src,dest in [('Build-Save844.py','Build-Save845.py'),('Verify-Save844.py','Verify-Save845.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save844','Save845').replace('BUILT844','BUILT845').replace('frozen844','frozen845')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared845diagnostic polling correction;runtime844unchanged;no new requirement/native constant or acceptance claim.')
