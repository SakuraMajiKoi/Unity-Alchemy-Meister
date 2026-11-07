"""Prepare fresh verification tools; no player, source, ledger or registry mutation."""
from pathlib import Path
import ast

ROOT = Path(__file__).resolve().parents[2]

def fresh(name, text):
    ast.parse(text)
    with (ROOT / 'Tools/Automation' / name).open('x', encoding='utf-8', newline='\n') as f:
        f.write(text)

test = (ROOT / 'Tools/Automation/Test-TitleRestore841Map.py').read_text(encoding='utf-8')
anchor = "                    outcome['coldFontExtensions']=int(services[1]);outcome['lateFontExtensions']=0;outcome['freshAllocations']=int(services[2])"
assert test.count(anchor) == 1
test = test.replace(anchor, anchor + "\n                    policy=re.search(r'CANONICAL_RESTORE849_SAVE_POLICY refusals=(\\d+) beforeIoGuardBound=True shippingSave=False guarded=True',log);assert policy\n                    outcome['conditionalSaveRefusals']=int(policy[1]);outcome['beforeIoSaveGuardBound']=True")
test = test.replace("Actual original-save841 ", "Actual original-save849 ")
fresh('Test-TitleRestore849Map.py', test)

ledger = (ROOT / 'Tools/Automation/Ledger-Save848.py').read_text(encoding='utf-8')
ledger = ledger.replace('Save848/BudgetA', 'Save849/BudgetA').replace("milestone='848'", "milestone='849'")
ledger = ledger.replace("'846','847','848']", "'846','847','848','849']")
ledger = ledger.replace('CodexLoad848MapPlayerA', 'CodexLoad849MapPlayerA').replace('CodexLoad848TownPlayerA', 'CodexLoad849TownPlayerA')
assert "'848','849']" in ledger and 'CodexLoad848' not in ledger
fresh('Ledger-Save849.py', ledger)
print('Prepared fresh849 player verifier and retained-frame ledger collector; no execution claim.')
