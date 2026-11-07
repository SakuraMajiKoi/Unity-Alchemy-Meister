"""Prepare795 final font-layout family continuation on a frozen exact binary."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save795').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save794.py').read_text().replace('Save794/','Save795/').replace('Save794 ','Save795 ').replace('BUILT794','BUILT795').replace('frozen794','frozen795')
    with (ROOT/f'Tools/Automation/{name}-Save795.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save794.py').read_text().replace('Save794','Save795').replace('CodexLoad794PlayerA','CodexLoad795PlayerA').replace('CodexLoad794PlayerB','CodexLoad795PlayerB').replace('794UnityA','795UnityA')
with (ROOT/'Tools/Automation/Ledger-Save795.py').open('x') as f:f.write(s)
print('Prepared795 font-layout prefix checks.')

