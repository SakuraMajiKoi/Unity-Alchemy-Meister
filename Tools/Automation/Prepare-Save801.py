"""Prepare801 signature correction and prevent verification after an unsuccessful build."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save801';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save800.py').read_text().replace('Save800/','Save801/').replace('Save800 ','Save801 ').replace('BUILT800','BUILT801').replace('frozen800','frozen801')
    if name=='Verify':
        s=s.replace("OUT.mkdir(exist_ok=False)","buildResult=json.loads((BUILD/'execution.json').read_text());assert buildResult['status']=='BUILT_ONLY' and buildResult['sourcePinsStable']\nOUT.mkdir(exist_ok=False)")
        s=s.replace("assembly=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)","assembly=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);assert identity==buildResult['assemblySha256']")
    with (ROOT/f'Tools/Automation/{name}-Save801.py').open('x') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='800build failed CS1501: TryIndexPointer2D takes instruction/out-error,not script/instruction/out-error. Full failed compiler stdout/stderr and frozen sources retained;one-line call corrected in801. Primary then mistakenly invoked800verification without branching on build failure;preflight FileNotFoundError stopped before any process because DLL absent. Empty failed VerifiedA retained.801verifier now requires a successful BUILT_ONLY/exact-assembly manifest before stage creation/execution;primary checks completion/exit sequentially. Optional read of absent failed verifier intent also rejected;no acceptance inferred.'
p=OUT/'build-and-verification-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_BUILD_AND_RUNNER_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save800 helper signature and verification sequencing',build='failed800A',subsystem='native-save-load',classification='Compile/signature and workflow failure;no runtime launched',normalized_signature='800-CS1501-verify-after-failed-build',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared801 correction/build-success verifier gate;800failures retained.')

