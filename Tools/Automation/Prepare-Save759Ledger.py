"""Dedicated759 frame ledger; run only after the exact player route retires."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];s=(ROOT/'Tools/Automation/Ledger-Save757.py').read_text().replace('Save757','Save759').replace('CodexLoad757PlayerA','CodexLoad759PlayerA').replace('CodexLoad757PlayerB','CodexLoad759PlayerB').replace('757UnityA','759UnityB').replace('measured757','measured759')
with (ROOT/'Tools/Automation/Ledger-Save759.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared759frameledger;no frame samples omitted.')
