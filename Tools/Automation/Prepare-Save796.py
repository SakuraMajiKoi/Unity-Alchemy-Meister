"""Prepare796 inline-array/input/background family continuation."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save796').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save795.py').read_text().replace('Save795/','Save796/').replace('Save795 ','Save796 ').replace('BUILT795','BUILT796').replace('frozen795','frozen796')
    with (ROOT/f'Tools/Automation/{name}-Save796.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save795.py').read_text().replace('Save795','Save796').replace('CodexLoad795PlayerA','CodexLoad796PlayerA').replace('CodexLoad795PlayerB','CodexLoad796PlayerB').replace('795UnityA','796UnityA')
with (ROOT/'Tools/Automation/Ledger-Save796.py').open('x') as f:f.write(s)
print('Prepared796 source-inline/input/background continuation;one exact build.')

