from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room695';read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=read(r/'Tools/Artifacts/Frontend576/CodexRoom694E/intent.json')
changed=[x['path'] for x in old['sources'] if x['path'].endswith('.cs') and sha(r/x['path'])!=x['sha256']]
assert set(changed)=={'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/Sys4CanonicalGallerySources693.cs','Ported Game/Assets/Scripts/Sys4CanonicalGallery693.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.cs'},changed
paths=['Tools/Artifacts/Room695/PresentationD/collection-header.json','Tools/Artifacts/Room695/PresentationD/presentation-ids.json','Tools/Artifacts/Room695/categories-source.json','Tools/Artifacts/Room695/portrait-flow.json','Tools/Artifacts/Room695/actor-rows-source.json','Tools/Artifacts/Room695/thumbnail-position-source.json','Tools/Artifacts/Room695/HeaderB/oversized-header.json']
assert read(r/paths[0])['status']=='PASS' and read(r/paths[0])['checks']==37 and 50332358 in read(r/paths[1])
(a/'final-dependencies.json').write_text(json.dumps(dict(status='PASS_SCOPED',changedExisting=changed,headlessChecks=37,evidence=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Final opt-in classifier/record predicate/preparation order/diagnostic delta. Image pixel decoder, cache, raw physical renderer, input/voice owners and default-off flag guards unchanged. Reuses existing format/native contracts; exact current integration tests separate. Earlier dependency files remain historical pre-correction scopes.'),indent=2),encoding='utf-8');print('PASS695 final dependency scope,37 focused checks')
