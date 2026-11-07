"""Version the retained save/load inventory and pin the current native question."""
from pathlib import Path
import hashlib,json,runpy

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save734'
OUT.mkdir(exist_ok=False)
def save(name,d):
    with (OUT/name).open('x',encoding='utf-8') as stream:json.dump(d,stream,indent=2);stream.write('\n')
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text())
assert d['document_version']==19
save('checklist-before.json',d)
d.update(document_version=20,session='20261026-734',session_status='Canonical Title-load route dependency work in progress; original-save listing and preview admission precede actual1A1 caller. No acceptance change.')
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
for n,raw in enumerate([
    "Get-Content: Cannot find path 'Ported Game/Assets/Scripts/Sys4NativeSaveHeader710.cs' because it does not exist.",
    "Get-Content: Cannot find path 'Ported Game/Assets/Scripts/Sys4NativeIdentity710.cs' because it does not exist.",
    "rg: Tools/Probes/CombatBoundaryProbe/NativeSave710Tests.cs: IO error for operation on Tools/Probes/CombatBoundaryProbe/NativeSave710Tests.cs: The system cannot find the file specified. (os error 2)",
],1):
    name='lookup-failure-'+str(n)+'.json';save(name,dict(raw=raw,scope='Read-only guessed filename failed; no mutation or runtime test. Later symbol/file discovery used.'))
    p=OUT/name
    event=dict(test='Save734 discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Undiscovered source path',raw_signature=raw,
        evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
    print(h['record_failure'](ROOT,event,registry))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
save('route-risk.json',dict(question='Earliest real Title-load dependency: existing1A0owner refuses every existing DAT before thumbnail1AF and1A1 are reachable. Recover/implement native numeric header outputs without touching thumbnails or relaxing load/write guards.',
    scope='Opt-in existing-slot metadata owner plus actual VM output order. Default empty-root listing behavior unchanged. No original/UI/protected preview content exposed; no shipping write/adoption/normal candidate activation.',
    native=['Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-1A0.txt','Doc/Game Systems/ToolingIsolation/Attempts/8b3a5cb93ef34e64b8477a11c0c14c81/exports/function-004310c0.txt'],
    delegation='Primary owns native/caller integration and acceptance; no new subagent session.',
    remaining='F07existing preview/global presentation;A16/A17/A18initializedcaller preservation;fullcallback/AE/services/adoption/readiness remain open.'))
