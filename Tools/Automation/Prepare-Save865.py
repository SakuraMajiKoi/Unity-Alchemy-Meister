"""Correct864diagnostic's unproved backdrop membership assumption."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save865';OUT.mkdir(exist_ok=False)
for kind in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{kind}-Save864.py';new=ROOT/f'Tools/Automation/{kind}-Save865.py'
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(old.read_text().replace('864','865'))
p=ROOT/'Tools/Artifacts/Save864/VerifiedA/failure.json'
with (OUT/'diagnostic-correction-A.json').open('x',encoding='utf-8') as f:json.dump(dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()),observation='864diagnostic assumed live backgroundrecord0must exist because authored DRAWMAPcreatesit;actualregistry hasno0andthe precondition fails. No renderer semantics changed.865records originalsaved membership and live membership independently,doesnot fabricate the missing record. Canvas inspection only when content defined.',scope='Diagnostic correction only;missing-background cause/native restore boundary not yet established.'),f,indent=2)
print('Prepared865 records actual saved/live backdrop membership;no production renderer correction.')
