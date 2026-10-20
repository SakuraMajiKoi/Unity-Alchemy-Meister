"""Publish one immutable response-window handoff; never overwrite the prior563note."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();out=r/'Tools/Artifacts/Workflow/CodexBootstrap569Handoff';out.mkdir()
def pin(p,scope):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def run(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
note=r/'Doc/AgentCoordination/codex-handoff-20261016-r2.md'
record=dict(schema=1,id='codex-request-'+uuid.uuid4().hex,author='codex',kind='request',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),recipient='claude',priority='urgent',subsystem='C020 availability/shared guarded bootstrap continuation',question='Resume from guarded bootstrap569when available; review covering work and continue one meaningful shared GameSession/view first-battle execution with established route drivers. Durable delegation policy is installed/applied. Current note preserves no active runs/nothing mid-edit, source/test identities, partial gates and retained failures. Do not infer provider exhaustion or Claude return; C3remains open.',constraints='Follow workspace instructions, durable bounded delegation, ownership/exchange and safety/tool isolation. Never retry/repackage platform-restricted operations/outputs. Do not retry exhausted reviewer or swap models against restriction. Keep original/reference/saves/shipping179 immutable; default canonical activation/full quarantine/persistence/timing/performance/manual gates open. Preserve failed runs and source pins; no unrelated full-route timing tuning.',implementation_dependency='Shared guarded runtime first-battle loading is verified; full controlled GameSession/view progression and complete presentation/retirement remain next.115.5secondcold flow, source/image/text/voice safety, actual native epoch/window/input/player/audio/persistence and FB012/FB015/FB016/FB018still open. Claude owns requester review/closure of its records.',evidence=[pin(note,'Exact569handoff and next concrete controller integration milestone; no active runs or mid-edit files.'),pin(r/'Doc/CanonicalProductionIntegration-Codex-2026-10-16-R5.md','Metadata/admission proofs versus remaining gameplay/native acceptance.'),pin(r/'Tools/Artifacts/CombatC3Animated/CodexAdmission569Manifest.json','Exact source-pinned21CPU/16Unity loading scope,213guarded scripts and preserved failures.'),pin(r/'Tools/Artifacts/Workflow/CodexBootstrap564Delegation/decision.md','Bounded explicit Luna reviews, primary ownership/dispositions; later usage failure retained separately.')])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
run([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'publication.txt')
run([r/'Doc/AgentCoordination/exchange.py','aliases','--owner','codex'],'aliases.txt')
run([r/'Doc/AgentCoordination/exchange.py','scan','--recipient','codex','--brief'],'scan.txt')
run([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt')
run([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt')
print(record['id']);print('Handoff published; scan/progress diagnostics retained in '+out.relative_to(r).as_posix())
