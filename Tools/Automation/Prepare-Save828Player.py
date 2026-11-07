"""Create a fresh actual Unity Title-load verifier requiring the private Town framebuffer witness."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleRestore794.py').read_text()
s=s.replace("'scope='", "'scope='")
s=s.replace("capturePolicy='No screenshot/readback requested;only existing safe TITLE capture would be allowed. All agent guards retained.'",
    "capturePolicy='Existing safe TITLE PNG plus exact private guarded Town first framebuffer restore828.rgba; no registered scene entry/CG/voice/desktop output. All guards retained.'")
needle="                    boundary['restore']=dict(zip(('opcode','offset','executed','blockResets'),joined.groups()))"
assert needle in s
s=s.replace(needle,needle+r'''
                    first=re.search(r'CANONICAL_RESTORE828_FRAME presents=(\d+) polls=(\d+) complete=(\d+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) sha256=([0-9a-f]{64}) width=(\d+) height=(\d+) milliseconds=([0-9.]+) guarded=True adoption=False shippingLoad=False',log)
                    if first is None or int(first[1])<1 or first[4]!='TOWN.BIN':
                        status='FAIL_FIRST_PRIVATE_FRAME';break
                    boundary['frame828']=dict(zip(('presents','polls','complete','source','opcode','byte','sha256','width','height','milliseconds'),first.groups()))
                    raw=OUT/'Reference/restore828.rgba'
                    if not raw.is_file() or raw.stat().st_size!=int(first[8])*int(first[9])*4 or sha(raw)!=first[7]:
                        status='FAIL_FRAMEBUFFER_WITNESS';break
''')
s=s.replace("No normal frames/adoption/resumed gameplay or performance/native parity acceptance.",
    "First private canonical frame/native Present+same owned framebuffer verified. No ordinary action/Title adoption/resumed-player/native/performance acceptance.")
with (ROOT/'Tools/Automation/Test-TitleRestore828.py').open('x',encoding='utf-8') as f:f.write(s)
ledger=(ROOT/'Tools/Automation/Ledger-Save818.py').read_text().replace('Save818','Save828').replace('CodexLoad818','CodexLoad828').replace('818UnityA','828UnityA')
with (ROOT/'Tools/Automation/Ledger-Save828.py').open('x',encoding='utf-8') as f:f.write(ledger)
print('Prepared828player verifier: actual Title/Town first owned native framebuffer plus caller/retirement proof; no adoption.')
