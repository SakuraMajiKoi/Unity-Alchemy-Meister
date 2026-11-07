"""Exact binary, guarded input only; no save commit, payload adoption or global input."""
from pathlib import Path
source=Path('Tools/Automation/Test-Enhance705.py').read_text(encoding='utf-8')
source=source.replace('--canonical-workshop-enhance705-tour','--canonical-workshop-save709-tour').replace('CANONICAL_ENHANCE705_READY','CANONICAL_SAVE709_READY').replace('Native input Workshop/Sale/Enhance entry reproduction','Native input Workshop/System/Save/Load listing, all pages, denied mutation and clean return')
exec(compile(source,__file__,'exec'),dict(__file__=__file__,__name__='__main__'))
