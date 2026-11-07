"""Reuse the frozen shared-route definitions with fresh709 evidence and state slots."""
from pathlib import Path
source=Path('Tools/Automation/Run-Unified708Acceptance.py').read_text(encoding='utf-8')
source=source.replace('CodexUnified708','CodexSave709').replace('Tools/Artifacts/Unified708','Tools/Artifacts/Save709').replace("slot='reference708'","slot='reference709'")
exec(compile(source,__file__,'exec'),dict(__file__=__file__,__name__='__main__'))
