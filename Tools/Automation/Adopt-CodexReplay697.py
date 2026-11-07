from pathlib import Path
import json,hashlib,difflib,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room697';suffix=sys.argv[1];assert suffix in ('A','B','C','D')
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
b=r/('Tools/Artifacts/Frontend576/CodexReplay697'+suffix);identity=read(b/'execution.json');assert identity['status']=='PASS'
runs={k:'Tools/Artifacts/Frontend576/CodexReplay697Player'+n+suffix for k,n in [('navigationRun','Navigation'),('titleRun','Title')]}
assert all(s['exit']==0 for s in read(a/('Acceptance'+suffix)/'stages.json'))
paths=[b.relative_to(r).as_posix()+'/execution.json',b.relative_to(r).as_posix()+'/intent.json','Tools/Artifacts/Room697/MetadataA/replay-metadata.json','Tools/Artifacts/Room697/Acceptance'+suffix+'/stages.json']
for name in runs.values():
 q=r/name;e=read(q/'execution.json');i=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert all(f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' and Path(f['path']).name=='title688.png' for f in e['frames'])
 paths.extend([name+'/execution.json',name+'/intent.json'])
 for p in q.glob('Reference*/*events.txt'):paths.append(p.relative_to(r).as_posix())
assert all(sha(r/p['path'])==p['sha256'] for p in read(b/'intent.json')['sources'])
changes=[];diff=[]
for pin in read(b/'intent.json')['sources']:
 if not pin['path'].startswith('Ported Game/Assets/Scripts/'):continue
 p=r/pin['path'];prior=r/'Tools/Artifacts/Frontend576/CodexReplay696A/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='696A/'+pin['path'],tofile='697'+suffix+'/'+pin['path']))
assert {p['path'] for p in changes}=={'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay697.cs'}
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs';s=p.read_text(encoding='utf-8')
s=s.replace('    private static CanonicalReplay697? replay697;\n','').replace(' and not "replaynavigation"','').replace('(roomTest689=="replayshell"||roomTest689=="replaynavigation")','roomTest689=="replayshell"')
start=s.index('        if(roomTest689=="replaynavigation"&&');end=s.index('        if(roomTest689=="replayshell"&&',start);s=s[:start]+s[end:]
assert s==(r/'Tools/Artifacts/Frontend576/CodexReplay696A/Sources'/p.relative_to(r)).read_text(encoding='utf-8'),'Production dispatch differs beyond diagnostic-only edits'
(a/'runtime-changes-vs696A.json').write_text(json.dumps(changes,indent=2),encoding='utf-8');(a/'runtime-vs696A.diff').write_text(''.join(diff),encoding='utf-8')
prior=read(r/'Tools/Artifacts/Room696/adopted-room.json')
reuse=[]
for key in ('galleryRun','musicRun','appendixRun'):
 q=r/prior[key];e=read(q/'execution.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins'];reuse.append(dict(path=(q/'execution.json').relative_to(r).as_posix(),sha256=sha(q/'execution.json'),scope='Historical696A production dependency regression, not a same697 binary run. All production C# dependencies unchanged; dispatch changes isolated to explicit diagnostic mode.'))
(a/'dependency-audit.json').write_text(json.dumps(dict(status='PASS_SCOPED',changes=changes,productionDispatchReconstructionEquals696A=True,reused=reuse,scope='697 input-only Replay navigation/diagnostic dispatch. All other canonical C# production sources match696A. No default-off profile, full playback, native/performance/loading acceptance.'),indent=2),encoding='utf-8')
events=(r/runs['navigationRun']/'Reference/replay697-events.txt').read_text(encoding='utf-8');assert all(x in events for x in ('Left/Right page wrap PASS','all-category backward cycle PASS','wheel both directions and initial category restored PASS','authored right cancel clean ROOM return PASS'))
cmd=r/'Play Eushully Room Development.cmd';old=cmd.read_text(encoding='utf-8');assert 'Launch-CodexReplay696.py' in old;(a/'prior-room-wrapper.cmd').write_text(old,encoding='utf-8');cmd.write_text(old.replace('Launch-CodexReplay696.py','Launch-CodexReplay697.py'),encoding='utf-8')
paths+=['Tools/Automation/Launch-CodexReplay697.py','Tools/Automation/Test-CodexReplay697.py','Tools/Automation/Test-CodexReplay696.py','Tools/Automation/Test-CodexRoom694.py','Play Eushully Room Development.cmd','Tools/Artifacts/Room697/dependency-audit.json']
p=a/'adopted-room.json';assert not p.exists();p.write_text(json.dumps(dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Actual697 native page/category input under unchanged696 production quarantine; scene playback still refused.'),indent=2),encoding='utf-8');print('PASS adopted697'+suffix+'; exact diagnostic-only delta reviewed')
