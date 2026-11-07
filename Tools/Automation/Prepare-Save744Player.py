"""Derive exclusive guarded744player and frame-ledger runners."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleLoad742.py').read_text(encoding='utf-8')
s=s.replace("if not re.search(r'CANONICAL_TITLE_LOAD742_CLOCK", "if 'CANONICAL_TITLE_LOAD744_INPUT flushes=1 pending=0 inputSlot=2 guarded=True shippingLoad=False' not in log or not re.search(r'CANONICAL_TITLE_LOAD742_CLOCK")
s=s.replace('PASS_FRESH_ORIGIN_PRIVATE_PREFIX','PASS_INPUT_FLUSH_PRIVATE_PREFIX')
with (ROOT/'Tools/Automation/Test-TitleLoad744.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save742.py').read_text(encoding='utf-8').replace('742','744')
with (ROOT/'Tools/Automation/Ledger-Save744.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared744exact-binary player/ledger runners;no process launched.')
