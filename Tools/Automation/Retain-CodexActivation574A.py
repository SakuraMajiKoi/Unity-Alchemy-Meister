from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexActivation574FailureA';out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
plan=json.loads((r/'Tools/Artifacts/Workflow/Plans/codex-activation-574-unity.json').read_text(encoding='utf-8-sig'))
for x in plan['sourcePins']:
    p=r/x['path'];assert sha(p)==x['sha256'].lower();q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
raw=(a/'CodexActivation574UnityA/canonical-activation574.json').read_bytes()+b'\nFULL UNITY LOG\n'+(a/'CodexActivation574UnityA/unity.log').read_bytes()+b'\nFULL RUNNER LOG\n'+(r/'Tools/Artifacts/Workflow/CodexActivation574UnityStagesA/unity-activation-lifetime.log').read_bytes()
(out/'diagnostics.bin').write_bytes(raw)
event=dict(test='574activation numeric actual Unity lifetime A',build=json.loads((a/'CodexActivation574UnityA/identity.json').read_text(encoding='utf-8-sig'))['assemblies'],subsystem='Canonical activation lifecycle fixture',classification='actual Unity destruction contract failed; fixture lifecycle hypothesis unverified',normalized_signature='phase1 destroy joins owners once before releasing authority after phase0 passed; coordinator not runInEditMode',raw_signature=raw.decode('utf-8',errors='replace'),evidence=dict(path=(out/'diagnostics.bin').relative_to(r).as_posix(),sha256=sha(out/'diagnostics.bin'),scope='Complete failed report and Unity/runner diagnostics; source snapshot retained.'),measurements=dict(checks=23,phases=1,fixtureCoordinatorRunInEditMode=False,fixtureViewRunInEditMode=True),manifests=[])
(out/'failure-event.json').write_text(json.dumps(event,indent=2)+'\n',encoding='utf-8')
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/'registration.txt').write_bytes(p.stdout+p.stderr);print((p.stdout+p.stderr).decode('utf-8',errors='replace'));sys.exit(p.returncode)
