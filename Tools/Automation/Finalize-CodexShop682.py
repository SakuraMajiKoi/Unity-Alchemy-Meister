"""Adopt only completed exact-binary Map entry and Church Shop/cancel proof."""
from pathlib import Path
import hashlib,json,re,sys
r=Path.cwd();build,entry,shop=sys.argv[1:];assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,entry,shop))
base=r/'Tools/Artifacts/Frontend576';b=base/build;a=base/entry;c=base/shop
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
for run in (a,c):
 result=read(run/'execution.json');intent=read(run/'intent.json')
 assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
 assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
assert 'CANONICAL_MAP681_READY' in (a/'Player.log').read_text(encoding='utf-8')
assert 'CANONICAL_SHOP682_READY' in (c/'Player.log').read_text(encoding='utf-8')
events=(c/'Reference/map681-events.txt').read_text(encoding='utf-8')
assert all(x in events for x in ('Map Mode authored Town return PASS','Church choice caller=428C row=1 count=2','Shop Mode authored Church entry PASS','Shop Mode authored cancel/Town return PASS'))
paths=[b/'execution.json',a/'execution.json',a/'Reference/map681-entry-events.txt',c/'execution.json',c/'Reference/map681-events.txt',r/'Tools/Automation/Launch-CodexMap682.py']+[Path(p) for p in read(a/'intent.json')['pins']]
out=r/'Tools/Artifacts/ShopMode682'
with (out/'adopted.json').open('x',encoding='utf-8') as f:json.dump(dict(build=b.relative_to(r).as_posix(),run=a.relative_to(r).as_posix(),shopRun=c.relative_to(r).as_posix(),pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in paths]),f,indent=2)
cmd=r/'Play Map Mode Development.cmd'
with (out/'previous-map-command.cmd').open('xb') as f:f.write(cmd.read_bytes())
cmd.write_text('@echo off\r\ncd /d "%~dp0"\r\nC:\\Python314\\python.exe -I -S -B Tools\\Automation\\Launch-CodexMap682.py\r\nif errorlevel 1 pause\r\n',encoding='ascii',newline='')
print('PASS adopted verified Church Shop correction and Map local-input build; previous launcher/evidence retained')
