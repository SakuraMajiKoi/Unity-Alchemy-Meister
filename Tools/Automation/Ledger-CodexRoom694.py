"""Room694: preserve every over-target journal row, including failures."""
from pathlib import Path
r=Path.cwd()
source=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8')
source=source.replace('693','694').replace('FB-058','FB-059')
exec(compile(source,str(Path(__file__)), 'exec'))
