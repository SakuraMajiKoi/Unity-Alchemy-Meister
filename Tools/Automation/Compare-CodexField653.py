"""Read-only evidence comparison; no state restoration or formal acceptance."""
from pathlib import Path
import json,hashlib
r=Path.cwd();base=r/'Tools/Artifacts/Frontend576'
ref=base/'CodexFieldDevelopment652ReferenceA';fast=base/'CodexFieldDevelopment653PartyA'
def load(p):return json.loads(p.read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert load(ref/'execution.json')['status']=='REFERENCE_READY'
assert load(fast/'execution.json')['status']=='PARTY_READY'
def fields(p):
    return dict(line.split('=',1) for line in p.read_text(encoding='utf-8').splitlines() if '=' in line)
a=fields(ref/'Reference/field-readiness.txt');b=fields(fast/'Reference/field-readiness.txt')
keys=['globalsSha256','script','depth','rng','inputCallback','bgm','advLatch','moviePending']
checks={k:a[k]==b[k] for k in keys}
checks['closureAndPartySources']=a['closure'].split(' publications=')[0]==b['closure'].split(' publications=')[0]
checks['exactGlobalBytes']=(ref/'Reference/field-globals.tsv').read_bytes()==(fast/'Reference/field-globals.tsv').read_bytes()
assert all(checks.values()),json.dumps(checks)
intent=load(fast/'intent.json');delta=load(base/'CodexFieldDevelopment653A/reference-source-delta.json')
assert delta['changedSources']==['Ported Game/Assets/Scripts/Sys4CanonicalDevelopmentInput.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs']
result=dict(status='OBSERVED_SEMANTIC_STATE_MATCH_VISUAL_AND_LIFETIME_GATES_OPEN',developmentProfileApproved=True,
    scope='Admission for persistent development user test only; not native pixel/timing/resource-lifetime/C3 or complete Party acceptance. Reference652A route/clock/resources remain unchanged;653 corrects FIELD zero-inset reads and activates the same guard before staged menu input. Physical boundary remains unverified.',
    targetAssemblySha256=intent['buildIdentity']['assemblySha256'],checks=checks,
    globalsRows=len((fast/'Reference/field-globals.tsv').read_text(encoding='utf-8').splitlines()),
    reference=a,accelerated=b,pixelsEqual=a['fieldPixelsSha256']==b['fieldPixelsSha256'],
    unknowns=['Pixel difference location/cause; older reference stored hashes only','Complete caller/context PC and per-resource/lifetime graph','Readmarks/detailed Sound state','Physical mouse/keyboard and user close','Full character/item/equipment interactions','Native timing and all C3/performance gates'],
    evidence=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in [ref/'execution.json',ref/'supplementary-review.json',ref/'Reference/field-globals.tsv',ref/'Reference/field-readiness.txt',fast/'execution.json',fast/'Reference/field-globals.tsv',fast/'Reference/field-readiness.txt',base/'CodexFieldDevelopment653A/reference-source-delta.json']])
with (fast/'reference-comparison.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps(dict(status=result['status'],checks=checks,globalsRows=result['globalsRows'],pixelsEqual=result['pixelsEqual'])))
