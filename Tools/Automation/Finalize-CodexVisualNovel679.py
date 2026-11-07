"""Adopt only a completed exact-binary controls tour and independent state reader."""
from pathlib import Path
import hashlib,json,re,sys
r=Path.cwd();letter=sys.argv[1]
assert re.fullmatch('[A-Z]',letter)
base=r/'Tools/Artifacts/Frontend576'
b=base/('CodexVisualNovel679'+letter);tour=base/('CodexVisualNovel679Player'+letter);reader=base/('CodexVisualNovel679StateRead'+letter)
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
for proof in ('Auto callback on and autonomous message completion PASS','Auto authored callback off PASS','Hide return completed through07C','All-text fast-forward authored88','All-text fast-forward local click cancel PASS','Backlog authored HISTORY entry','Backlog authored cancel and original message return PASS'):
 assert proof in events,proof
state=reader/'Reference/workshop675-result.txt'
assert 'action=verified-reconstruct' in state.read_text(encoding='utf-8')
slot=r/('Ported Game/Saves/DevelopmentWorkshop675/reference679'+letter+'.wds');assert slot.is_file()
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
fixture=[r/x['path'] for x in read(r/'Tools/Artifacts/Workshop678/user-launch-pins.json') if '/DebugField669/' in x['path']]
pin=lambda p:dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
out=r/'Tools/Artifacts/VisualNovel679'
for name,paths in (('user-launch-pins.json',[b/'execution.json',tour/'execution.json',*fixture]),('state-launch-pins.json',[b/'execution.json',reader/'execution.json',slot,*fixture])):
 assert not (out/name).exists(),'Never overwrite published launcher pins'
for name,paths in (('user-launch-pins.json',[b/'execution.json',tour/'execution.json',*fixture]),('state-launch-pins.json',[b/'execution.json',reader/'execution.json',slot,*fixture])):
 with (out/name).open('x',encoding='utf-8') as f:json.dump([pin(p) for p in paths],f,indent=2)
for name in ('Launch-CodexWorkshop673.py','Launch-CodexWorkshop675State.py'):
 p=r/'Tools/Automation'/name;s=p.read_text(encoding='utf-8');assert 'CodexWorkshop678A' in s
 s=s.replace('CodexWorkshop678A','CodexVisualNovel679'+letter).replace('CodexWorkshop678PlayerA','CodexVisualNovel679Player'+letter).replace('CodexWorkshop678StateReadA','CodexVisualNovel679StateRead'+letter).replace('Workshop678/','VisualNovel679/').replace('CodexWorkshop678TownUser-','CodexVisualNovel679TownUser-').replace('CodexWorkshop678User-','CodexVisualNovel679User-')
 p.write_text(s,encoding='utf-8',newline='\r\n')
print('PASS adopted exact679'+letter+' controls tour and independently reconstructed initial Workshop state; shipping save/load disabled.')
