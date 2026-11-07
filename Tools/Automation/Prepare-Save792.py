"""Prepare792 typed configuration/string/pointer continuation and exact regressions."""
from pathlib import Path
import uuid,json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save792'
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save791.py').read_text().replace('Save791/','Save792/').replace('Save791 ','Save792 ').replace('BUILT791','BUILT792').replace('frozen791','frozen792')
    with (ROOT/f'Tools/Automation/{name}-Save792.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*792.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='PowerShell rg used literal Doc/Readable_BIN_Files/Docs/* and failed OS123 during791 source lookup; corrected rg scope is the existing directory with -g patterns. Also792 numeric Readable INITCONFIG hash f56d77d14fd1ac8b25b1b3efcac4fd9bdc1dc546431b089627d29efa4cf0c4c9 differs from effective auxiliary791 hash74fb09712622b2d267f3491258f2b7313e490d5e916a2667d3fe36396f1e08ac. Numeric Readable offsets are not used for execution; runtime packets/handlers use guarded effective VFS bytes. Record mismatch instead of assuming equivalence.'
p=OUT/'source-provenance-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_WORKFLOW_AND_PROVENANCE_LIMIT',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save791 source discovery/provenance',build='791A',subsystem='native-save-load',classification='Retained lookup/source identity mismatch',normalized_signature='791-shell-glob-readable-effective-initconfig-mismatch',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared792 typed memory/shared config continuation;source identities remain separate.')

