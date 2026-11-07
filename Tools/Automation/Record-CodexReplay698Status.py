from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8').replace('693','698').replace('FB-058','FB-063').replace('CodexRoom698Player','CodexReplay698Player')
exec(compile(source,str(Path(__file__)),'exec'))
source=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8').replace('694','698').replace('CodexRoom698Player','CodexReplay698Player')
exec(compile(source,str(Path(__file__)),'exec'))
