"""Diagnose the source-backed Field background without changing renderer semantics."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save864';OUT.mkdir(exist_ok=False)
for kind in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{kind}-Save863.py';new=ROOT/f'Tools/Automation/{kind}-Save864.py'
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(old.read_text().replace('863','864'))
print('Prepared864 source/record background diagnostics;no production renderer correction yet.')
