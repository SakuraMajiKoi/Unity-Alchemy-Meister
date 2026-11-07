from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8')
source=source.replace('693','696').replace('FB-058','FB-061').replace('CodexRoom696Player','CodexReplay696Player')
exec(compile(source,str(Path(__file__)), 'exec'))
