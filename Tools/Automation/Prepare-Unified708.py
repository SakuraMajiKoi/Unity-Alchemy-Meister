"""Preserve the prior input fixture and record this bounded integration's provenance."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/Unified708';a.mkdir(exist_ok=True)
p=r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalArenaExchange684.cs'
with (a/'CanonicalArenaExchange684.cs.before').open('xb') as f:f.write(p.read_bytes())
roll=Path('C:/Users/patri/.codex/sessions/2026/10/24/rollout-2026-10-24T17-00-13-01a16e6d-350e-7811-ada1-270d72aad5d0.jsonl')
records=[(n,json.loads(l)) for n,l in enumerate(roll.read_text(encoding='utf-8').splitlines(),1)]
turns=[dict(line=n,model=x['payload'].get('model'),effort=x['payload'].get('effort')) for n,x in records if x.get('type')=='turn_context']
assert turns and all(t['model']=='gpt-6-luna' and t['effort'] in ('medium','low') for t in turns)
d=dict(requestedModel='gpt-6-luna',requestedEffort='medium',contextInheritance='none',observed=turns,rollout=str(roll),prefixBytes=roll.stat().st_size,prefixSha256=hashlib.sha256(roll.read_bytes()).hexdigest(),ownership='Luna read-only Shop state investigation; primary owns runtime input driver, shared-build adoption, testing and acceptance.',userConfirmation='707C Church entry, Sell/Uncurse and return confirmed; Workshop Buy empty compared with Map Mode. Preserve source-derived profile state until explained.')
with (a/'delegation-preflight.json').open('x') as f:json.dump(d,f,indent=2)
print('708 provenance preserved')
