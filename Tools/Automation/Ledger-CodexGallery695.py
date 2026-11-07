"""Retain every over-target Gallery695 attempt and reset epoch."""
from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8')
source=source.replace('693','695').replace('FB-058','FB-060').replace('CodexRoom695Player','CodexGallery695Player')
exec(compile(source,str(Path(__file__)), 'exec'))
