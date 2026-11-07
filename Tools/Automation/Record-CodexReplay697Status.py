from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8').replace('693','697').replace('FB-058','FB-062').replace('CodexRoom697Player','CodexReplay697Player')
exec(compile(source,str(Path(__file__)),'exec'))
source=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8').replace('694','697').replace('CodexRoom697Player','CodexReplay697Player')
exec(compile(source,str(Path(__file__)),'exec'))
