"""Create exclusive exact-binary742 player/ledger runners."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleLoad740.py').read_text()
s=s.replace("if 'CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT", "if not re.search(r'CANONICAL_TITLE_LOAD742_CLOCK originSamplesDelta=1 observedPortTick=\\d+ originalEpochKnown=False guarded=True shippingLoad=False',log) or 'CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT")
s=s.replace('PASS_COHERENT_CALLER_PRIVATE_PREFIX','PASS_FRESH_ORIGIN_PRIVATE_PREFIX')
with (ROOT/'Tools/Automation/Test-TitleLoad742.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save740.py').read_text().replace('740','742')
with (ROOT/'Tools/Automation/Ledger-Save742.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared exclusive742player/ledger runners;no process launched.')
