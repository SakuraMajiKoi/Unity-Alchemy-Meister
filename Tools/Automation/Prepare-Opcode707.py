from pathlib import Path
import hashlib,json,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707';a.mkdir(exist_ok=True)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
p=a/'path-discovery-failure.json';p.write_text(json.dumps(dict(failure='Guessed Doc/Shop682.md and Doc/Town683.md absent. Discovered actual ShopMode682.md/TownMenus683.md with rg --files; no reference changes.'),indent=2));s=json.loads(p.read_text())['failure'];h['record_failure'](r,dict(test='Opcode707-discovery',subsystem='Opcode707',build=None,classification='observed-failure',normalized_signature=s,raw_signature=s,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
roll=Path('C:/Users/patri/.codex/sessions/2026/10/24/rollout-2026-10-24T16-04-51-01a16e3a-8559-7371-8e7a-c9669845d843.jsonl');data=roll.read_bytes();rows=[(n,json.loads(s)) for n,s in enumerate(data.splitlines(),1)];turns=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context'];assert turns and all(t['model']=='gpt-6-luna' and t['effort']=='medium' for t in turns)
(a/'delegation-preflight.json').write_text(json.dumps(dict(requestedModel='gpt-6-luna',requestedEffort='medium',contextInheritance='none',sessionId='01a16e3a-8559-7371-8e7a-c9669845d843',observed=dict(file=str(roll),turns=turns,prefixBytes=len(data),prefixSha256=hashlib.sha256(data).hexdigest())),indent=2))
for name in ['Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalSession.cs','Sys4CanonicalScriptClosure.cs','Sys4CanonicalSessionCore.cs','Sys4Vm.cs','DevelopmentFixtures/CanonicalMap681.cs']:
 p=r/'Ported Game/Assets/Scripts'/name;(a/(p.name+'.before')).write_bytes(p.read_bytes())
print('707 preflight/model/source/failure evidence retained')
