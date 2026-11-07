"""Prepare a separately reviewed fixed operation; never executes Ghidra."""
from pathlib import Path
import hashlib,json
r=Path(__file__).resolve().parents[2];h=r/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';a=r/'Tools/Artifacts/Save710'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
oldtargets='0x451f00L,0x456490L,0x450280L,0x450340L,0x44ca20L,0x44ca30L'
targets='0x40c7c0L,0x40cbb0L,0x46fe80L,0x470400L,0x472530L,0x473780L'
rows=[]
for old,new in [('NativeHistory679.java','NativeSave710.java'),('launcher_history679.py','launcher_save710.py'),('test_history679.py','test_save710.py')]:
    original=(h/old).read_text(encoding='utf-8')
    text=original.replace('History679','Save710').replace('history679','save710').replace('HISTORY679','SAVE710').replace(oldtargets,targets).replace('fixed six history/timer helpers','fixed six shared-save/read-text/configuration candidate helpers')
    with (h/new).open('x',encoding='utf-8') as f:f.write(text)
    rows.append(dict(reference=old,referenceSha256=sha(h/old),new=new,sha256=sha(h/new)))
profile=json.loads((h/'profile_history679.json').read_text(encoding='utf-8'))
profile['operation']='native-save710'
profile['user_authorization']='2026-10-25 explicit original-save import target and existing trusted Ghidra exception/new-operation review procedure. Fixed six candidate helpers, source-reviewed before execution. No arbitrary addresses/arguments or original execution.'
profile['source_sha256']={name:sha(h/name) for name in ['NativeSave710.java','launcher_save710.py','owned_job.py']}
with (h/'profile_save710.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2)
with (a/'native-operation-derivation.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PREPARED_NOT_EXECUTED',references=rows,profileSha256=sha(h/'profile_save710.json'),changes='Names/export/profile/operation and fixed target list only, plus scoped result description. Resource limits, Job Object ownership, allowlisted environment, pin checks, noanalysis, no script/address passthrough and exclusive writers unchanged.',targetProvenance={'0040c7c0':'Native40D1E0 tail calls40C7C0;40B680 refs show40C7C0/40CBB0 shared path callers.','0040cbb0':'Native40B680 references40CC08 caller40CBB0.','0046fe80':'Retained native-save-path-caller-46fe80.txt.','00470400':'Same export references470A82 caller470400.','00472530':'Same export references4727E5 caller472530; existing native-savepath-settings-472530.txt.','00473780':'Existing native-savepath-settings-473780.txt.'},scope='Candidate role/schema investigation only; no native executable execution, asset/string output or runtime integration.'),f,indent=2)
print('Prepared separate fixed save710 operation; review/tests required before launch')
