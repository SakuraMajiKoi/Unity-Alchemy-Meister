"""Correct the historical reset oracle using the pinned native helper contract."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save867';OUT.mkdir(exist_ok=False)
failure=ROOT/'Tools/Artifacts/Save866/VerifiedA/failure.json'
with (OUT/'adv-oracle-correction-A.json').open('x',encoding='utf-8') as f:json.dump(dict(evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest()),observation='866pure native span/opcode/actualADVreset tests pass123checks. Historical336startup fixture then asserts the same incorrect assumption:zero-count glyphrange musterase record0. The native454B72→4843C0 proof shows an empty range is a no-op;only1F7wrapper haszero-countsingle-keyfallback.',correction='Change that one historical expectation to preserve both preexisting records0and1. Preserve every other state/descriptor/pixel/guard check. Original866failure and336evidence remain retained;this corrects an invalid oracle,not a golden update to fit runtime. No production runtime change since866.',limits='Historical336empty-range claim invalidated. Other scoped336checks remain separate;no native/fullgraph/corpus/persistence/2s/C3promotion.'),f,indent=2)
for kind in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{kind}-Save866.py';new=ROOT/f'Tools/Automation/{kind}-Save867.py'
    text=old.read_text().replace('Save866','Save867').replace('BUILT866','BUILT867').replace('frozen866','frozen867')
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
print('Prepared867 with corrected empty-span native oracle;production correction remains866.')
