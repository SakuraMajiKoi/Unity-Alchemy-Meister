"""Verify scoped unchanged runtime dependencies and bounded viewer control evidence."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/Room694';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((r/'Tools/Artifacts/Frontend576/CodexRoom693D/intent.json').read_text(encoding='utf-8'))
changed=[x['path'] for x in old['sources'] if x['path'].endswith('.cs') and sha(r/x['path'])!=x['sha256']]
assert changed==['Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'],changed
data=json.loads((a/'control-audit.json').read_text(encoding='utf-8'));ins={i['at']:i for i in data['instructions']}
checks={0x4A84:(0xC8,[0]),0x49C4:(0xFB,[4,5849]),0x49D8:(0xFB,[5,5893]),0x48A4:(0x1F7,[90000,1]),0x45AC:(0x208,[42,612,613])}
for at,(op,args) in checks.items():
 assert ins[at]['op']==op and [v['value'] for v in ins[at]['args']]==args,(at,ins[at])
evidence=['Tools/Artifacts/Room693/HeaderI/collection-header.json','Tools/Artifacts/Frontend576/CodexRoom693PlayerAppendixD/execution.json','Tools/Artifacts/Frontend576/CodexRoom693PlayerMusicD/execution.json','Tools/Artifacts/Frontend576/CodexRoom693PlayerExtraD/execution.json']
out=dict(status='PASS_SCOPED_DEPENDENCY_IDENTITY',changedExistingRuntime=changed,newFixture='Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalGallery694.cs',checks=len(checks),reused=[dict(path=p,sha256=sha(r/p)) for p in evidence],scope='All previous693D C# runtime files except opt-in development dispatch unchanged. Reuses28 header/parser checks and unaffected Appendix/Music/default Extra proof scopes; not new player/frame/native/performance acceptance.')
(a/'dependency-verification.json').write_text(json.dumps(out,indent=2),encoding='utf-8');print(out['status'],len(checks))
