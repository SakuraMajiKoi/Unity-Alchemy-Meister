"""Fresh base-game named recipe on one binary; shipping save/load remains refused."""
from pathlib import Path
import sys
p=Path('Tools/Automation/Test-CodexWorkshop675.py')
source=p.read_text(encoding='utf-8')
old="if action=='read-base':cmd+=['--canonical-workshop-base-game']"
assert source.count(old)==1
source=source.replace(old,"cmd+=['--canonical-workshop-base-game','--canonical-opcode-audit707']")
sys.argv[0]=str(p)
exec(compile(source,str(p),'exec'),dict(__file__=str(p),__name__='__main__'))
