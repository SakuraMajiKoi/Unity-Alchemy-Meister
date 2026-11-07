"""Read-only audit of the rejected proposal; never execute its mutations."""
from pathlib import Path
import ast,hashlib,json,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Room700Review';a.mkdir()
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proposal=r/'Tools/Automation/Prepare-Room700.py';tree=ast.parse(proposal.read_text(encoding='utf-8'))
planned=[]
for node in ast.walk(tree):
 if isinstance(node,ast.Call) and isinstance(node.func,ast.Name) and node.func.id=='change' and isinstance(node.args[0],ast.BinOp):planned.append('Ported Game/Assets/Scripts/'+ast.literal_eval(node.args[0].right))
pins=json.loads((r/'Tools/Artifacts/Frontend576/CodexReplay699D/intent.json').read_text(encoding='utf-8'))['sources']
delta=[p['path'] for p in pins if p['path'].endswith('.cs') and sha(r/p['path'])!=p['sha256']]
assert not delta,delta
assert 'Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs' not in planned
assert 'Ported Game/Assets/Scripts/Sys4CanonicalScenarioSourceGuard.cs' not in planned
guard=r/'Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs'
text=guard.read_text(encoding='utf-8')
assert 'id!=Sys4ReplayPlaybackPolicy698.FirstScene' in text and 'AF9E7BB1C00A443360E7AA1DECEEB44F033E1050D6BF383AE5B7220202D79BB0' in text
report=dict(status='PASS_STATIC_PROPOSAL_AUDIT',existingRuntimeDelta=delta,plannedSharedPaths=sorted(set(planned)),proposedSourceAdmission='Exact first-scene698 ID/hash/origin gate unchanged; ordinary registered source reader and scenario dependency guard unchanged. New manual preparation consumes only an already capability-admitted root, and ordinary children retain the same source guard.',manualIsolation='Explicit manual-only flag; complete Room profile required; diagnostics/report capture/reference/batch rejected. Agents must never supply it or inspect the user process protected logs/pixels/audio.',defaultPath='All new profile bits false unless explicit user flag; guard constructor defaults true. Fresh user cache avoids generated-black source substitution. No cache toggle on an active agent session.',unknowns='Static proposal audit and pure argument tests do not verify runtime preparation, native parity or user output. Proposed changes have not run.',pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in (proposal,guard,r/'Ported Game/Assets/Scripts/Sys4CanonicalScenarioSourceGuard.cs',r/'Ported Game/Assets/Scripts/Sys4UserRoomPresentation700.cs')])
(a/'proposal-audit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
rejection=dict(status='AUTO_REVIEW_REJECTED',action='Execute Tools/Automation/Prepare-Room700.py after creating proposal and pure policy source',reason='The patch persistently weakens protected-content quarantine and registered Replay source admission across many production paths; the user authorized a guard-free launcher, but not this broad unverified security-boundary change.',effects='Preparation script did not execute. Existing699D production C# unchanged; only unused pure policy class, proposal tool and explicit user-decision documentation were created. No guard-free process launched.',next='Retain rejection; static audit records unchanged source admission and exact user-only scope. No workaround or indirect execution of rejected mutations.')
p=a/'automatic-approval-rejection.json';p.write_text(json.dumps(rejection,indent=2),encoding='utf-8')
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](r,'Doc/WorkflowFailures.json')
h['record_failure'](r,dict(test='Room700-automatic-approval',subsystem='Room700',build=None,classification='observed-failure',normalized_signature='Automatic approval rejected broad shared user-only presentation proposal',raw_signature=json.dumps(rejection),evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),d);h['save'](r,'Doc/WorkflowFailures.json',d)
print('PASS static audit; existing699D runtime unchanged; proposal not executed')
