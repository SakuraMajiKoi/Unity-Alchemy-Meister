from pathlib import Path
import json,hashlib,difflib,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room696';suffix=sys.argv[1];assert suffix in ('A','B','C','D')
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
b=r/('Tools/Artifacts/Frontend576/CodexReplay696'+suffix);identity=read(b/'execution.json');assert identity['status']=='PASS'
runs={k:'Tools/Artifacts/Frontend576/CodexReplay696Player'+n+suffix for k,n in [('replayRun','Shell'),('galleryRun','Gallery'),('titleRun','Title'),('musicRun','Music'),('appendixRun','Appendix')]}
assert all(x['exit']==0 for x in read(a/('Acceptance'+suffix)/'stages.json'))
paths=[b.relative_to(r).as_posix()+'/execution.json',b.relative_to(r).as_posix()+'/intent.json','Tools/Artifacts/Room696/MetadataA/replay-metadata.json','Tools/Artifacts/Room696/HeaderRegressionA/collection-header.json','Tools/Artifacts/Room696/Acceptance'+suffix+'/stages.json']
for name in runs.values():
 q=r/name;e=read(q/'execution.json');i=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert all(x['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' and Path(x['path']).name=='title688.png' for x in e['frames'])
 paths.extend([name+'/execution.json',name+'/intent.json'])
 for p in q.glob('Reference*/*events.txt'):paths.append(p.relative_to(r).as_posix())
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
events=(r/runs['replayRun']/'Reference/replay696-events.txt').read_text(encoding='utf-8');assert 'initial shell all8 opaque black centers PASS' in events and 'authored right cancel clean ROOM return PASS' in events
cmd=r/'Play Eushully Room Development.cmd';old=cmd.read_text(encoding='utf-8');assert 'Launch-CodexGallery695.py' in old
(a/'prior-room-wrapper.cmd').write_text(old,encoding='utf-8');cmd.write_text(old.replace('Launch-CodexGallery695.py','Launch-CodexReplay696.py'),encoding='utf-8')
paths+=['Tools/Automation/Launch-CodexReplay696.py','Tools/Automation/Launch-CodexRoom694.py','Tools/Automation/Test-CodexReplay696.py','Tools/Automation/Test-CodexRoom694.py','Play Eushully Room Development.cmd']
p=a/'adopted-room.json';assert not p.exists();p.write_text(json.dumps(dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Exact696 Replay shell/all8 opaque centers/optional black presentation/cancel plus joined Gallery/Music/reset/Appendix/normal Title. Registered scene entry still refused; shipping persistence disabled.'),indent=2),encoding='utf-8')
changes=[];diff=[]
for pin in read(b/'intent.json')['sources']:
 if not pin['path'].startswith('Ported Game/Assets/Scripts/'):continue
 p=r/pin['path'];prior=r/'Tools/Artifacts/Frontend576/CodexGallery695F/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='695F/'+pin['path'],tofile='696'+suffix+'/'+pin['path']))
(a/'runtime-changes-vs695F.json').write_text(json.dumps(changes,indent=2),encoding='utf-8');(a/'runtime-vs695F.diff').write_text(''.join(diff),encoding='utf-8');print('PASS adopted696'+suffix,'runtime delta',len(changes))
