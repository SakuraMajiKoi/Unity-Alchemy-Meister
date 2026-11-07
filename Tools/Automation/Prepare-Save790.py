"""Prepare790 exact component run and guarded actual Title integration driver."""
from pathlib import Path
import json,hashlib,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save790';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save789.py').read_text().replace('Save789/','Save790/').replace('Save789 ','Save790 ').replace('BUILT789','BUILT790').replace('frozen789','frozen790')
    with (ROOT/f'Tools/Automation/{name}-Save790.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*790.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
s=(ROOT/'Tools/Automation/Test-TitleLoad768.py').read_text()
s=s.replace("cmd.append('--canonical-title-load750-test' if mode=='load' else '--canonical-title-reject736-test')","cmd.append('--canonical-title-restore790-test' if mode=='load' else '--canonical-title-reject736-test')")
begin=s.index('                    if not re.search(')
end=s.index("            elif 'CANONICAL_TITLE_LOAD736_DEFAULT_DENIED'",begin)
s=s[:begin]+"""                    joined=re.search(r'CANONICAL_RESTORE790_ENTRY opcode=([0-9A-F]+) byte=(\\d+) executed=(\\d+) blockResets=(\\d+) sameVmRegistry=True actualTitleCaller=True recordedSound=True callbackReturned=True callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if joined is None or int(joined[4])!=9 or int(joined[2])<1604:
                        status='FAIL_RESTORE_BOUNDARY';break
                    boundary['restore']=dict(zip(('opcode','offset','executed','blockResets'),joined.groups()))
                    if 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' not in log:
                        status='FAIL_RESTORE_RETIREMENT';break
                    if 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in log:
                        status='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION';break
"""+s[end:]
s=s.replace("'PASS_OBSERVED_BINDING_PRIVATE_PREFIX','PASS_DEFAULT_ROW_REJECTED'","'PASS_ACTUAL_CALLER_PRIVATE_RESTORATION','PASS_DEFAULT_ROW_REJECTED'")
s=s.replace('Guarded pre1A1caller or default rejection only;no native load execution,callback/adoption,resumed gameplay,real pixels/native acceptance or performance acceptance.','Actual canonical Title caller to private saved VM/device/input/ADV/font/Sound graph; authored callback return/source initialization until first unadmitted operation. No normal frames/adoption/resumed gameplay or performance/native parity acceptance.')
with (ROOT/'Tools/Automation/Test-TitleRestore790.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save768.py').read_text().replace('Save768','Save790').replace('CodexLoad768PlayerA','CodexLoad790PlayerA').replace('CodexLoad768PlayerB','CodexLoad790PlayerB').replace('768UnityA','790UnityA').replace('measured768','measured790')
with (ROOT/'Tools/Automation/Ledger-Save790.py').open('x') as f:f.write(s)
with (OUT/'run-review-A.json').open('x') as f:json.dump(dict(scope='Changed contracts: native caller snapshot, canonical private device/input/ADV/image/font owners, recorded Sound and preattached raw clock; actual authored callback return/source entry, shared-map opcodes and terminal retirement. Reuse788A/789A private physical evidence, 768A actual Title caller baseline and guard. New exact component binary then ONE fresh Unity6000.5.8f1 guarded actual input-only Title slot5 run. No protected capture/global input/focus/writes/adoption/normal candidate frame. Ledger all slow complete active frames;hard33ms and2s stay unaccepted. Native preservation/font fresh-profile equivalence and complete closure remain open.',reviewFinding='Luna identified disposed graph references retained by incomplete candidate after construction failure. Primary adds terminal quarantine before retirement plus refusal regression; duplicate construction rejects before affecting existing graph.'),f,indent=2)
print('Prepared790 build/actual guarded Title driver/ledger; no acceptance yet.')

