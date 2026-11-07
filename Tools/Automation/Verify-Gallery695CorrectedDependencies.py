from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room695';read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=read(r/'Tools/Artifacts/Frontend576/CodexRoom694E/intent.json')
changed=[x['path'] for x in old['sources'] if x['path'].endswith('.cs') and sha(r/x['path'])!=x['sha256']]
assert set(changed)=={'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/Sys4CanonicalGallerySources693.cs'},changed
paths=['Tools/Artifacts/Room695/HeaderRegressionC/collection-header.json','Tools/Artifacts/Room695/thumbnail-position-source.json','Tools/Artifacts/Room695/HeaderB/oversized-header.json']
assert read(r/paths[0])['status']=='PASS' and read(r/paths[0])['checks']==33
(a/'corrected-dependencies.json').write_text(json.dumps(dict(status='PASS_SCOPED',changedExisting=changed,headlessChecks=33,evidence=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Corrected later-page classification is covered by33 focused checks. Header/cache/pixel/record/voice and default-off session owners unchanged; actual corrected runtime is separate. Earlier navigation-dependencies.json is pre-correction historical evidence, not current unchanged-production claim.'),indent=2),encoding='utf-8');print('PASS695 corrected classifier dependency scope')
