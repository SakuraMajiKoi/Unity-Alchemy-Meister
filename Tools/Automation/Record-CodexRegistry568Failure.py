"""Preserve failed metadata fixture prerequisites and lost-partial-result limitation."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexRegistry568AFailure';out.mkdir();failed=a/'CodexRegistry568AuditA'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
source=r/'Tools/Probes/CombatBoundaryProbe/CanonicalRegistry568Audit.cs';intent=json.loads((failed/'intent.json').read_text(encoding='utf-8'))
expected=next(x['sha256'] for x in intent['sources'] if x['path']==source.relative_to(r).as_posix());assert sha(source)==expected
with (out/'CanonicalRegistry568Audit.failed.cs').open('xb') as f:f.write(source.read_bytes())
raw=(failed/'test.stdout.log').read_bytes()+(failed/'test.stderr.log').read_bytes()
with (out/'full-diagnostics.bin').open('xb') as f:f.write(raw)
event=dict(test='Opaque registry568 guarded metadata closure fixture',build=sha(failed/'Build/CombatBoundaryProbe.dll'),subsystem='C020 cold/cached source admission audit',classification='fixture missing canonical input/range prerequisite',normalized_signature='metadata-only VM lacks recorded input callbacks and range ownership required by cold preload',raw_signature=raw.decode('utf-8',errors='replace'),evidence=dict(path=(out/'full-diagnostics.bin').relative_to(r).as_posix(),sha256=sha(out/'full-diagnostics.bin')),measurements=dict(buildExit=0,testExit=1,metadataResultPersisted=False,gameplayStepAttempted=False),manifests=[])
save(out/'failure-event.json',event)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/'registration.txt').write_bytes(p.stdout+p.stderr)
if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
save(out/'analysis.json',dict(status='RETAINED_FIXTURE_FAILURE',cause='Bare VM initialization omitted recorded input/range owners. Runtime prerequisite correctly refused preloader attachment; no runtime guard was relaxed.',evidenceLimit='Metadata rows existed only in memory when the closure phase failed. No partial JSON was written; do not reconstruct it as an A result. Corrected B writes a data-phase checkpoint then uses existing canonical core and recorded fixture host attachments, with no StepFrame or GPU.'))
print(p.stdout.decode('utf-8'))
