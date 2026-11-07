"""Adopt680 only after message-record restoration and independent recipe proof."""
from pathlib import Path
import hashlib,json,re,sys
r=Path.cwd();letter=sys.argv[1];assert re.fullmatch('[A-Z]',letter)
base=r/'Tools/Artifacts/Frontend576';b=base/('CodexVisualNovel680'+letter)
tour=base/('CodexVisualNovel680Player'+letter);reader=base/('CodexVisualNovel680StateRead'+letter)
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
build=read(b/'execution.json');assert build['status']=='PASS' and not build['violations']
assert sha(b/'Build/KamidoriPort.exe')==build['executableSha256']
assert sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
for run,marker in ((tour,'CANONICAL_WORKSHOP676_READY'),(reader,'CANONICAL_WORKSHOP675_READY')):
 result=read(run/'execution.json');intent=read(run/'intent.json')
 assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
 assert marker in (run/'Player.log').read_text(encoding='utf-8',errors='replace')
 assert all(intent['buildIdentity'][k]==build[k] for k in ('assemblySha256','executableSha256'))
events=(tour/'Reference/visual-novel679-events.txt').read_text(encoding='utf-8')
for proof in ('Auto callback on and autonomous message completion PASS','Hide return completed through07C','All-text fast-forward local click cancel PASS','Backlog680 original message numeric records equal PASS'):
 assert proof in events,proof
assert 'action=verified-reconstruct' in (reader/'Reference/workshop675-result.txt').read_text(encoding='utf-8')
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
slot=r/('Ported Game/Saves/DevelopmentWorkshop675/reference680'+letter+'.wds');assert slot.is_file()
fixture=[r/x['path'] for x in read(r/'Tools/Artifacts/VisualNovel679/user-launch-pins.json') if '/DebugField669/' in x['path']]
pin=lambda p:dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
out=r/'Tools/Artifacts/VisualNovel680'
for name in ('user-launch-pins.json','state-launch-pins.json'):assert not (out/name).exists()
for name in ('Launch-CodexWorkshop673.py','Launch-CodexWorkshop675State.py'):
 assert 'CodexVisualNovel679L' in (r/'Tools/Automation'/name).read_text(encoding='utf-8')
for name,paths in (('user-launch-pins.json',[b/'execution.json',tour/'execution.json',*fixture]),('state-launch-pins.json',[b/'execution.json',reader/'execution.json',slot,*fixture])):
 with (out/name).open('x',encoding='utf-8') as f:json.dump([pin(p) for p in paths],f,indent=2)
for name in ('Launch-CodexWorkshop673.py','Launch-CodexWorkshop675State.py'):
 p=r/'Tools/Automation'/name;s=p.read_text(encoding='utf-8')
 for old,new in (('CodexVisualNovel679L','CodexVisualNovel680'+letter),('CodexVisualNovel679PlayerL','CodexVisualNovel680Player'+letter),('CodexVisualNovel679StateReadL','CodexVisualNovel680StateRead'+letter),('VisualNovel679/','VisualNovel680/'),('CodexVisualNovel679TownUser-','CodexVisualNovel680TownUser-'),('CodexVisualNovel679User-','CodexVisualNovel680User-')):s=s.replace(old,new)
 p.write_text(s,encoding='utf-8',newline='\r\n')
print('PASS adopted680'+letter+'; authored Backlog message-record restoration and independent initial recipe proof; shipping save/load disabled')
