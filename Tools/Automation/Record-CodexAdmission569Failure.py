"""Retain a compound metadata-profile assertion failure; unretained actual values stay unknown."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexAdmission569AFailure';out.mkdir();failed=a/'CodexAdmission569ManagedA'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
intent=json.loads((failed/'intent.json').read_text(encoding='utf-8'));pins={x['path']:x['sha256'] for x in intent['sources']}
paths=['Tools/Probes/CombatBoundaryProbe/CanonicalAdmission569Tests.cs','Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs','Ported Game/Assets/Scripts/ReadOnlyVfs.cs','Ported Game/Assets/Scripts/Sys4CanonicalBootstrapClient.cs','Ported Game/Assets/Scripts/Sys4CanonicalScriptClosure.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.cs']
for name in paths:
    assert sha(r/name)==pins[name];dest=out/'Sources'/name;dest.parent.mkdir(parents=True,exist_ok=True)
    with dest.open('xb') as f:f.write((r/name).read_bytes())
raw=(failed/'test.stdout.log').read_bytes()+(failed/'test.stderr.log').read_bytes()
with (out/'full-diagnostics.bin').open('xb') as f:f.write(raw)
event=dict(test='Canonical source admission569 data fixture',build=sha(failed/'Build/CombatBoundaryProbe.dll'),subsystem='C020 registered source/cached admission',classification='test oracle compound metadata profile assertion failure',normalized_signature='assert expected4metadata sources52registered46aliases; actual failing field not retained',raw_signature=raw.decode('utf-8',errors='replace'),evidence=dict(path=(out/'full-diagnostics.bin').relative_to(r).as_posix(),sha256=sha(out/'full-diagnostics.bin')),measurements=dict(buildExit=0,testExit=1,actualMetadataCountsRetained=False,gameplayStepAttempted=False),manifests=[])
save(out/'failure-event.json',event)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/'registration.txt').write_bytes(p.stdout+p.stderr)
if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
save(out/'analysis.json',dict(status='RETAINED_FIXTURE_FAILURE',scope='First compound assertion failed after registry creation; no guarded asset tests or CPU closure reached. No metadata-count JSON was written; do not reconstruct an A result.',hypothesis='Fixture assumed non-effective Readable Append candidates were runtime sources. B must retain actual counts and compare identities/presence to independent metadata rather than assert optional source count. Exact mismatching A field remains unknown.'))
print(p.stdout.decode('utf-8'))
