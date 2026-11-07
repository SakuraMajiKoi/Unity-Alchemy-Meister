"""Fix897probe to traverse the existing production input-admission release latch."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save898';OUT.mkdir(exist_ok=False)
p=ROOT/'Tools/Artifacts/Save897/VerifiedA/failure.json';assert p.is_file()
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(cause='897newGameSession probe called Tick(idle) without the production RestoreInputBridge.Observe step. The entering-confirm suppression latch correctly stayed armed and filtered the test click,causing native-message-wait-pending timeout. The productionUnitycapture already callsObserve;its guard is not relaxed.',correction='Shared diagnostic GameSession branch now passes fresh snapshots through the same Observe admission. Budget continuations still receive no fresh input;native bindings/latch/guards unchanged. Retain897failure and costs,do not repeat it unchanged.',evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()),scope='898newownedGameSession+privatecontinuation/fullapplicable16-stage batch;actualUnityadoption/normaluser/native/2s/C3acceptance pending.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save897.py').read_text(encoding='utf-8').replace('Save897','Save898').replace('BUILT897','BUILT898').replace('frozen897','frozen898').replace('Frozen897','Frozen898')
    with (ROOT/f'Tools/Automation/{kind}-Save898.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared898production Observe admission for GameSession probe;no guard/latch weakening.')
