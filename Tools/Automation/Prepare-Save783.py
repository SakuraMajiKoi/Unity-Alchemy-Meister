"""Persist the user's critical path and prepare isolated integration evidence."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save783'
OUT.mkdir(exist_ok=False)
attachment=Path('C:/Users/patri/.codex/attachments/9ad3bf48-06f9-4e76-b332-8c7ba4e101ca/Pasted text.txt')
with (ROOT/'Doc/SaveLoadCriticalPathDirective20261028.md').open('xb') as f:f.write(attachment.read_bytes())
p=ROOT/'.github/workspace.instructions.md';s=p.read_text(encoding='utf-8')
s=s.replace('### Gameplay reconstruction before save/load (user decision 2026-10-18)\n\n','',1)
p.write_text(s,encoding='utf-8')
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());(OUT/'before-checklist.json').write_text(json.dumps(d,indent=2))
d['document_version']+=1;d['session']='20261028-783';d['session_status']='in progress: critical-path construction before exhaustive adjacent research'
p0={'L03','L04','V06','V07','A16','R02','R04','R05'}
p3={'R09','R10','R11','R12','R13','R14','R16','R17','R18','R19','U01','U05','U06'}
p2={'F06','F07','F08','M13','G10','U02','U03','U04','W01','W02','W03','W04','W05','W06','W07','W08','W09'}
for row in d['requirements']:
    row['selected_route_priority']='P0' if row['id'] in p0 else 'P3' if row['id'] in p3 else 'P2' if row['id'] in p2 else 'P1'
    row['priority_scope']='Initial admitted ordinary SYSTEM4/TOWN construction and continuation; provisional pending corpus ranking. Proof stages and dependencies retained. P2 conditional/later writing; P3 adjacent/broad audit, not waived.'
d['critical_path']={'directive':'Doc/SaveLoadCriticalPathDirective20261028.md','selected_route':'Metadata-ranked corpus representative; known current SYSTEM4/TOWN callback closure retained until ranking','milestones':{f'L{i}':'not completed' for i in range(1,7)},'first_concrete_failure':'CALLBACK_LOAD B7@228 after12 instructions; incomplete canonical session/services, no adoption','outstanding_p0':sum(r['state']!='done' and r['selected_route_priority']=='P0' for r in d['requirements'])}
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for name in ('Sys4Vm.NativeRestoreCore783.cs',):
    p=ROOT/'Ported Game/Assets/Scripts'/name
    # Stable Unity GUID derived from owned source path, not game state.
    with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(name.encode()).hexdigest()[:32]+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [('ignored-artifact-discovery','rg --files without --no-ignore on ignored Save733 artifact directory returned no matches/exit1. Corrected artifact discovery uses --no-ignore; no evidence absent claim.'),('guessed-evidence-paths','Read attempted guessed Doc/NativeSaveLoad712.md and Sys4Vm.NativeSaveInitialization724.cs, both nonexistent. Subsequent rg --files found NativeSaveCandidate712.md and rg located executor in Sys4Vm.NativeSaveMusic724.cs. Retained path discovery failure; no repeated unchanged command.')]:
    p=OUT/(name+'.json');p.write_text(json.dumps(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw)))
    h['record_failure'](ROOT,dict(test='Save783 '+name,build='none',subsystem='native-save-load',classification='Evidence discovery failure',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared critical-path directive/checklist priorities; original requirement stages unchanged.')
