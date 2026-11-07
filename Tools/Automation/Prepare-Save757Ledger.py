"""Fresh757 ledger derivative; keep every frame and historical ledger entry."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Automation/Ledger-Save753.py';s=p.read_text().replace('Save753','Save757').replace('CodexLoad753PlayerA','CodexLoad757PlayerA').replace('CodexLoad753PlayerB','CodexLoad757PlayerB').replace('753UnityA','757UnityA').replace('measured753','measured757')
with (ROOT/'Tools/Automation/Ledger-Save757.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared757ledger;run only after player retires.')
