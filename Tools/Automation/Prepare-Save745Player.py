from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleLoad744.py').read_text(encoding='utf-8')
s=s.replace("if 'CANONICAL_TITLE_LOAD744_INPUT", "if not re.search(r'CANONICAL_TITLE_LOAD745_MANAGER polls=[1-9]\\d* cursor=\\d+ pending=0 guarded=True shippingLoad=False',log) or 'CANONICAL_TITLE_LOAD744_INPUT")
s=s.replace('PASS_INPUT_FLUSH_PRIVATE_PREFIX','PASS_MANAGER_INPUT_PRIVATE_PREFIX')
with (ROOT/'Tools/Automation/Test-TitleLoad745.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save744.py').read_text(encoding='utf-8').replace('744','745')
with (ROOT/'Tools/Automation/Ledger-Save745.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared745player/ledger runners;no process launched.')
