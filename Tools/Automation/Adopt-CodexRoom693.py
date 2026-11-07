from pathlib import Path
import json,hashlib,difflib
r=Path.cwd();a=r/'Tools/Artifacts/Room693';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8'))
build=r/'Tools/Artifacts/Frontend576/CodexRoom693D';identity=read(build/'execution.json');assert identity['status']=='PASS'
runs={k:'Tools/Artifacts/Frontend576/CodexRoom693Player'+v+'D' for k,v in [('titleRun','Title'),('musicRun','Music'),('appendixRun','Appendix'),('galleryRun','Gallery'),('extraRun','Extra')]}
paths=['Tools/Artifacts/Frontend576/CodexRoom693D/execution.json','Tools/Artifacts/Frontend576/CodexRoom693D/intent.json','Tools/Artifacts/Room693/HeaderI/collection-header.json','Tools/Artifacts/Room693/RegressionsD/stages.json']
assert all(x['exit']==0 for x in read(r/paths[-1]))
for name in runs.values():
 q=r/name;e=read(q/'execution.json');intent=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert all(f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' and Path(f['path']).name=='title688.png' for f in e['frames'])
 paths.extend([name+'/execution.json',name+'/intent.json'])
 for p in sorted(q.glob('Reference*/*events.txt')):paths.append(p.relative_to(r).as_posix())
assert all(sha(r/x['path'])==x['sha256'] for x in read(build/'intent.json')['sources'])
cmd=r/'Play Eushully Room Development.cmd';old=cmd.read_text(encoding='utf-8');assert 'Launch-CodexRoom691.py' in old
cmd.write_text(old.replace('Launch-CodexRoom691.py','Launch-CodexRoom693.py'),encoding='utf-8')
paths.extend(['Tools/Automation/Launch-CodexRoom693.py','Play Eushully Room Development.cmd'])
p=a/'adopted-room.json';assert not p.exists();p.write_text(json.dumps(dict(build=build.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Exact693D verified scoped Room/Gallery entry/cancel, Appendix opaque tour, Music/reset/normal Title and default-profile Extra boundary. Not full Gallery viewer/Replay/native/loading/performance acceptance.'),indent=2)+'\n',encoding='utf-8')
changes=[];diff=[]
for pin in read(build/'intent.json')['sources']:
 if not pin['path'].startswith('Ported Game/Assets/Scripts/'):continue
 p=r/pin['path'];prior=r/'Tools/Artifacts/Frontend576/CodexRoom692A/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='692A/'+pin['path'],tofile='693D/'+pin['path']))
(a/'runtimeD-changes-vs692A.json').write_text(json.dumps(changes,indent=2)+'\n',encoding='utf-8');(a/'runtimeD-vs692A.diff').write_text(''.join(diff),encoding='utf-8')
print('PASS adopted exact693D; runtime files changed:',len(changes))
