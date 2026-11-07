"""Add the missing test-helper namespace after retained894compile failure."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save895';OUT.mkdir(exist_ok=False)
failure=ROOT/'Tools/Artifacts/Save894/HeadlessA/failure.json';assert failure.is_file()
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(cause='894test-only compilation failedCS0103 because the established CanonicalRoutePass570 helper lives in Kamidori.Runtime.Fixtures. No894test/player ran.',correction='Add the helper namespace only. Keep893failure and894compile diagnostics;native runtime/journal bounds unchanged.',evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest()),scope='Same894paced source-validated dialogue/choice acknowledgement;892fullshared runtime regression reused. No actualTitle/Unity/adoption/native/user/2s/C3 acceptance.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save894.py').read_text(encoding='utf-8').replace('Save894','Save895').replace('BUILT894','BUILT895').replace('frozen894','frozen895').replace('Frozen894','Frozen895')
    with (ROOT/f'Tools/Automation/{kind}-Save895.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared895test helper namespace correction;no runtime change.')
