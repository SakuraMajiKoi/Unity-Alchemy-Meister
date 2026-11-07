"""Pin the existing guarded player driver with only the fresh shared-import diagnostic added."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save767';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
s=(ROOT/'Tools/Automation/Test-TitleLoad764.py').read_text()
s=s.replace("cmd.append('--canonical-title-load750-test' if mode=='load' else '--canonical-title-reject736-test')","cmd.append('--canonical-title-load750-test' if mode=='load' else '--canonical-title-reject736-test')\nassert mode=='load' and '--canonical-user-room-presentation700' not in cmd\ncmd.append('--canonical-shared-startup767-test')")
old="                    if not re.search(r'CANONICAL_TITLE_LOAD764_OWNERS"
new="                    if not re.search(r'CANONICAL_SHARED_STARTUP767 source=Primary sha256=[0-9a-f]{64} integers=[1-9]\\d* strings=\\d+ beforeRoot=True canonicalMaps=True backupRefreshPending=True guarded=True shippingLoad=False',log) or not re.search(r'CANONICAL_TITLE_LOAD764_OWNERS"
assert old in s;s=s.replace(old,new,1).replace('Owned hidden764canonicalTitle-load sameReadTextDB/privatecopy/resource-metadata diagnostic;allguardsretained.','Owned hidden767fresh shared-map startup and existing guarded private Title-load diagnostic;allguardsretained.')
s=s.replace("scope='Actual canonical fresh startup;","scope='767opt-in immutable shared-map packet bound before root installation;backup refresh retained pending and never written;not full native startup/lifecycle or M09 closure. Actual canonical fresh startup;")
p=ROOT/'Tools/Automation/Test-TitleLoad767.py'
with p.open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save764.py').read_text().replace('Save764','Save767').replace('CodexLoad764PlayerA','CodexLoad767PlayerA').replace('CodexLoad764PlayerB','CodexLoad767PlayerB').replace('764UnityA','767UnityA').replace('measured764','measured767')
q=ROOT/'Tools/Automation/Ledger-Save767.py'
with q.open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'player-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='REVIEWED_FIXED_DRIVER_DELTA',scope='Existing guarded input-onlyTitle-slot5/privateprefix/refusal driver unchanged. One explicit fresh shared-map flag and numeric source/count/owner marker added. No protected display/capture,focus/globalinput,normalcandidateexecution/adoption/write grant. All complete slowframes ledgered;>=33 remainsunaccepted. One frozenUnitybuild after focused component pass;current764A is historical unchanged baseline until newbuildverified.',pins=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (p,q)]),f,indent=2)
print('Prepared guarded767driver and frame ledger; wait for fresh exact build success before execution.')
