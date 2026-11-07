"""Retain preparation oracle and lookup failures; no test rerun or acceptance."""
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save733'


def save(name,value):
    with (OUT/name).open('x',encoding='utf-8') as stream:
        json.dump(value,stream,indent=2);stream.write('\n')


items=[
    ('source-path-3',"Get-Content: Cannot find path 'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalBootstrapRoute570.cs' because it does not exist.",None),
    ('source-path-4',"Get-Content: Cannot find path 'Ported Game/Assets/Scripts/Sys4Vm.NativeSaveSequence713.cs' because it does not exist.",None),
    ('protected-oracle-A','HeadlessA expected every original save to prepare; actual registered-source guard refused a saved scene frame. Guard retained; oracle now distinguishes protected refusals from safe candidates.',OUT/'HeadlessA/preparation.stderr.log'),
]
for name,raw,log in items:
    save(name+'-finding.json',dict(status='RETAINED_FAILURE',raw=raw,
        correction='Source discovery used before subsequent reads.' if log is None else 'Preflight all saved source IDs before callback resolution; retain protected-origin requirement G10 and count guarded refusals separately. No quarantine relaxation.'))
    if log is None: log=OUT/(name+'-finding.json')
    save(name+'-event.json',dict(test='Save733 preparation' if name=='protected-oracle-A' else 'Save733 investigation',build='733A' if name=='protected-oracle-A' else None,
        subsystem='load-preparation' if name=='protected-oracle-A' else 'workflow',
        classification='Test assumption failure; expected protected-content refusal retained' if name=='protected-oracle-A' else 'Tool invocation failure; not runtime behavior',
        normalized_signature='Oracle assumed every original saved source was admitted' if name=='protected-oracle-A' else 'Undiscovered source path',
        raw_signature=raw,evidence=dict(path=log.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(log.read_bytes()).hexdigest()),measurements={},manifests=[]))
