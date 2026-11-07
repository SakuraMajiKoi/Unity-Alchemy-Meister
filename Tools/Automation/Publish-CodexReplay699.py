"""Finish metadata/exchange only; preserve already finalized runtime evidence."""
from pathlib import Path
import json,hashlib,runpy,ast
r=Path.cwd();a=r/'Tools/Artifacts/Room699';p=a/'publication-helper-failure.json'
failure=dict(status='FAIL_PUBLICATION_HELPER',diagnostic="Finish-CodexReplay699.py line33 exec(Finalize699-resume): line23 TypeError: 'float' object is not callable",cause='Ledger executed in finalizer globals: its per-row update=float(...) shadowed the update(path,data) function. Runtime finalization/Plan succeeded, metadata update failed before writing; no exchange published.',correction='Isolated both helper exec namespaces in original finalizer. Resume only metadata/metrics/exchange in fresh globals; preserve prior artifacts and reviewed runtime results.')
with p.open('x',encoding='utf-8') as f:json.dump(failure,f,indent=2)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
h['record_failure'](r,dict(test='Replay699-publication-helper',subsystem='Room699',build='CodexReplay699D',classification='observed-failure',normalized_signature='Publication helper exec shadowed update function with float',raw_signature=json.dumps(failure),evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
final=read(a/'finalized.json');adopt=read(a/'adopted-room.json')
for pin in final['pins']+adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/adopt['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for pin in read(b/'intent.json')['sources']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
runs={k:adopt[k] for k in ('repeatRun','titleRun')}
assert all(read(r/path/'execution.json')['status']=='PASS' for path in runs.values())
assert read(a/'launcher-check.json')['status']=='PASS'
source=(r/'Tools/Automation/Finalize-CodexReplay699.py').read_text(encoding='utf-8')
summary=next(ast.literal_eval(n.value) for n in ast.parse(source).body if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='summary' for t in n.targets))
namespace={};exec(compile(source[:source.index("assert not (a/'finalized.json').exists()")],'Finalize699-prefix','exec'),namespace)
namespace.update(identity=identity,runs=runs,scope=final['scope'],summary=summary,fail={k:v for k,v in reg['entries'].items() if '699' in v.get('test','')})
exec(compile(source[source.index("p=r/'Doc/ProjectProgress.metadata.json';d=read(p)"):],'Finalize699-publication-only','exec'),namespace)
