from pathlib import Path
import json,hashlib,difflib
r=Path.cwd();a=r/'Tools/Artifacts/Room694';read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
b=r/'Tools/Artifacts/Frontend576/CodexRoom694E';identity=read(b/'execution.json');assert identity['status']=='PASS'
runs=dict(viewerRun='Tools/Artifacts/Frontend576/CodexRoom694PlayerViewerE',titleRun='Tools/Artifacts/Frontend576/CodexRoom694PlayerTitleE')
assert all(x['exit']==0 for x in read(a/'AcceptanceE/stages.json'))
paths=['Tools/Artifacts/Frontend576/CodexRoom694E/execution.json','Tools/Artifacts/Frontend576/CodexRoom694E/intent.json','Tools/Artifacts/Room694/dependency-verification.json','Tools/Artifacts/Room694/AcceptanceE/stages.json']
for name in runs.values():
 q=r/name;e=read(q/'execution.json');i=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert all(x['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' and Path(x['path']).name=='title688.png' for x in e['frames'])
 paths.extend([name+'/execution.json',name+'/intent.json'])
 for p in q.glob('Reference*/*events.txt'):paths.append(p.relative_to(r).as_posix())
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
events=(r/runs['viewerRun']/'Reference/gallery694-events.txt').read_text(encoding='utf-8');assert events.count('full viewer opaque PASS')==2 and 'Confirm next entry and Cancel to shell PASS' in events
cmd=r/'Play Eushully Room Development.cmd';old=cmd.read_text(encoding='utf-8');assert 'Launch-CodexRoom693.py' in old
(a/'prior-room-wrapper.cmd').write_text(old,encoding='utf-8');cmd.write_text(old.replace('Launch-CodexRoom693.py','Launch-CodexRoom694.py'),encoding='utf-8')
paths+=['Tools/Automation/Launch-CodexRoom694.py','Play Eushully Room Development.cmd']
p=a/'adopted-room.json';assert not p.exists();p.write_text(json.dumps(dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Exact694E Gallery first hover/Confirm, two opaque full entries, authored viewer right release→shell→Room and normal local Title admission; reused unchanged693D dependencies. Replay refused, shipping save/load disabled.'),indent=2),encoding='utf-8')
changes=[];diff=[]
for pin in read(b/'intent.json')['sources']:
 if not pin['path'].startswith('Ported Game/Assets/Scripts/'):continue
 p=r/pin['path'];prior=r/'Tools/Artifacts/Frontend576/CodexRoom693D/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='693D/'+pin['path'],tofile='694E/'+pin['path']))
(a/'runtimeE-changes-vs693D.json').write_text(json.dumps(changes,indent=2),encoding='utf-8');(a/'runtimeE-vs693D.diff').write_text(''.join(diff),encoding='utf-8')
print('PASS adopted694E; runtime delta',len(changes))
