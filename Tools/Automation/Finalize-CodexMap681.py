"""Publish immutable admission only for an exact successful Map Mode tour."""
from pathlib import Path
import hashlib,json,re,sys
r=Path.cwd();build,run,returned=sys.argv[1:];assert all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (build,run,returned))
b=r/'Tools/Artifacts/Frontend576'/build;a=r/'Tools/Artifacts/Frontend576'/run
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');result=read(a/'execution.json');intent=read(a/'intent.json')
assert identity['status']=='PASS' and not identity['violations'] and result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
events=(a/'Reference/map681-entry-events.txt').read_text(encoding='utf-8');assert 'debug-full-map-idle mode=2' in events
assert 'CANONICAL_MAP681_READY' in (a/'Player.log').read_text(encoding='utf-8',errors='replace')
back=r/'Tools/Artifacts/Frontend576'/returned;br=read(back/'execution.json');bi=read(back/'intent.json')
assert br['status']=='PASS' and br['ownedProcessRetired'] and not br['changedPins']
assert all(bi['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
back_events=(back/'Reference/map681-events.txt').read_text(encoding='utf-8');assert back_events.count('Map Mode interactive ALLMAP entry PASS')==1 and 'Map Mode authored Town return PASS' in back_events
assert 'CANONICAL_MAP681_RETURN_READY' in (back/'Player.log').read_text(encoding='utf-8',errors='replace')
paths=[b/'execution.json',a/'execution.json',a/'Reference/map681-entry-events.txt',back/'execution.json',back/'Reference/map681-events.txt',r/'Tools/Automation/Launch-CodexMap681.py',*[Path(p) for p in intent['pins']]]
out=r/'Tools/Artifacts/MapMode681';out.mkdir(exist_ok=True)
with (out/'adopted.json').open('x',encoding='utf-8') as f:json.dump(dict(build=b.relative_to(r).as_posix(),run=a.relative_to(r).as_posix(),returnRun=back.relative_to(r).as_posix(),pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in paths]),f,indent=2)
cmd=r/'Play Map Mode Development.cmd';assert not cmd.exists()
cmd.write_text('@echo off\r\ncd /d "%~dp0"\r\nC:\\Python314\\python.exe -I -S -B Tools\\Automation\\Launch-CodexMap681.py\r\nif errorlevel 1 pause\r\n',encoding='ascii',newline='')
print('PASS adopted exact verified Map Mode build; persistent local input after fixture detach; shipping save/load disabled')
