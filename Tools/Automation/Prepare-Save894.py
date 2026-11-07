"""Correct893diagnostic poll pacing and outcome expectation; retain its failure."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save894';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
failed=ROOT/'Tools/Artifacts/Save893/VerifiedA/storyAction/story893-costs.json';d=json.loads(failed.read_text());assert d['queued'] and d['completed'] and not d['settled']
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(cause='893diagnostic acknowledged one dialogue and reached BUNKIMOVE,but it assumed another message wait and busy-polled1,978,623times in2063.88ms until4millionhost observations exhausted. No native journal bound is changed.',evidence=dict(path=failed.relative_to(ROOT).as_posix(),sha256=sha(failed)),correction='Validate/reuse the current preparedBUNKI C8@CC8 authored choice wait already used by canonicaldrivers. Accept only nextdialogue/choice readiness after exactlyone native completion and a freshguardedframe. Pace completed/blocked diagnostic polls1ms;pure instructionbudget continuations remain immediate. Runtime892unchanged.',limits='No actualUnity/Title/adoption/native/user/persistence/2s/C3 acceptance;original failure/samples retained. A later pass alone doesnotestablish native timing or eliminate journalcapacity acceptance.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save893.py').read_text(encoding='utf-8').replace('Save893','Save894').replace('BUILT893','BUILT894').replace('frozen893','frozen894').replace('Frozen893','Frozen894')
    with (ROOT/f'Tools/Automation/{kind}-Save894.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared894paced diagnostic and source-validated choice outcome;runtime/journal bounds unchanged.')
