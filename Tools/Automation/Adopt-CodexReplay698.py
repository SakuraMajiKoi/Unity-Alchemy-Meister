from pathlib import Path
import json,hashlib,difflib,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room698';suffix=sys.argv[1];assert suffix in ('A','B','C','D','E','F')
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
b=r/('Tools/Artifacts/Frontend576/CodexReplay698'+suffix);identity=read(b/'execution.json');assert identity['status']=='PASS'
runs={k:'Tools/Artifacts/Frontend576/CodexReplay698Player'+n+suffix for k,n in [('entryRun','Entry'),('galleryRun','Gallery'),('titleRun','Title'),('musicRun','Music'),('appendixRun','Appendix'),('extraRun','Extra')]}
assert len(read(a/('Acceptance'+suffix)/'stages.json'))==6 and all(s['exit']==0 for s in read(a/('Acceptance'+suffix)/'stages.json'))
paths=[b.relative_to(r).as_posix()+'/execution.json',b.relative_to(r).as_posix()+'/intent.json','Tools/Artifacts/Room698/PolicyD/replay-policy.json','Tools/Artifacts/Room698/MetadataD/replay-metadata.json','Tools/Artifacts/Room698/HeaderD/collection-header.json','Tools/Artifacts/Room698/RevealD/native-reveal.json','Tools/Artifacts/Room698/TransitionsD/native-target-transition-tests.json','Tools/Artifacts/Room698/native21-correction.json','Tools/Artifacts/Room698/AuditA/replay-control.json','Tools/Artifacts/Room698/Acceptance'+suffix+'/stages.json']
for name in runs.values():
 q=r/name;e=read(q/'execution.json');i=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 # Default-off Extra route can retain its prior safe-field frame convention.
 if name!=runs['extraRun']:assert all(f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' and Path(f['path']).name=='title688.png' for f in e['frames'])
 paths.extend([name+'/execution.json',name+'/intent.json'])
 for p in q.glob('Reference*/*events.txt'):paths.append(p.relative_to(r).as_posix())
assert all(sha(r/p['path'])==p['sha256'] for p in read(b/'intent.json')['sources'])
events=(r/runs['entryRun']/'Reference/replay698-events.txt').read_text(encoding='utf-8');assert all(x in events for x in ('yielded before first opcode PASS','first native message ID-only/black publication/voice PASS','opaque native progression returned HMODE PASS','authored right cancel clean ROOM return PASS'))
cmd=r/'Play Eushully Room Development.cmd';old=cmd.read_text(encoding='utf-8');assert 'Launch-CodexReplay697.py' in old;(a/'prior-room-wrapper.cmd').write_text(old,encoding='utf-8');cmd.write_text(old.replace('Launch-CodexReplay697.py','Launch-CodexReplay698.py'),encoding='utf-8')
paths+=['Tools/Automation/Launch-CodexReplay698.py','Tools/Automation/Launch-CodexReplay697.py','Tools/Automation/Test-CodexReplay698.py','Tools/Automation/Test-CodexReplay696.py','Tools/Automation/Test-CodexRoom694.py','Tools/Automation/Test-CodexTitle688.py','Play Eushully Room Development.cmd']
p=a/'adopted-room.json';assert not p.exists();p.write_text(json.dumps(dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Explicit first registered Replay capability and ID-only/black/voice-suppressed native progression/return plus same-binary Room/default-off regressions; other registered entries and shipping persistence refused.'),indent=2),encoding='utf-8')
changes=[];diff=[]
for pin in read(b/'intent.json')['sources']:
 if not pin['path'].startswith('Ported Game/Assets/Scripts/'):continue
 p=r/pin['path'];prior=r/'Tools/Artifacts/Frontend576/CodexReplay697A/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='697A/'+pin['path'],tofile='698'+suffix+'/'+pin['path']))
(a/'runtime-changes-vs697A.json').write_text(json.dumps(changes,indent=2),encoding='utf-8');(a/'runtime-vs697A.diff').write_text(''.join(diff),encoding='utf-8');print('PASS adopted698'+suffix,'runtime delta',len(changes))
