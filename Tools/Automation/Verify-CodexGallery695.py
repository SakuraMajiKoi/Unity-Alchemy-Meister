from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room695';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8'))
old=read(r/'Tools/Artifacts/Frontend576/CodexRoom694E/intent.json')
changed=[x['path'] for x in old['sources'] if x['path'].endswith('.cs') and sha(r/x['path'])!=x['sha256']]
assert changed==['Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'],changed
h=read(a/'HeaderB/oversized-header.json');assert h['status']=='PASS_NO_BASE_OVERSIZE' and h['dimensions']=={'1024x576':1114}
paths=['Tools/Artifacts/Room694/finalized.json','Tools/Artifacts/Room693/HeaderI/collection-header.json','Tools/Artifacts/Room695/HeaderB/oversized-header.json']
(a/'navigation-dependencies.json').write_text(json.dumps(dict(status='PASS_SCOPED',changedExisting=changed,reused=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Production owners unchanged from694E; bounded1114 base full-source headers all1024x576, current fitted-image pan must clamp. No live add-on/all-gallery/Unity/native/performance acceptance.'),indent=2),encoding='utf-8');print('PASS695 source identity and bounded header inventory')
