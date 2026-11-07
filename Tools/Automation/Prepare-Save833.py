"""Correct the headless caller-profile oracle;retain832 failure and never rerun its unchanged binary."""
from pathlib import Path
import json,hashlib,ast,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save833';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=ROOT/'Tools/Artifacts/Save831/VerifiedA/townGame831/restore-session788-boundary.json'
d=json.loads(baseline.read_text());assert d['sourceSteps792']==308311 and d['stop']=='SequenceComplete806'
proof=OUT/'caller-profile-oracle-correction-A.json';proof.write_text(json.dumps(dict(status='CORRECTED_PROFILE_EXPECTATION_PENDING_VERIFICATION',
    previousFailure='Tools/Artifacts/Save832/VerifiedA/failure.json',oldExpected=304123,oldExpectedScope='Real Title caller,verified830/831Unity',
    correctIndependentBaseline=dict(path=baseline.relative_to(ROOT).as_posix(),sha256=sha(baseline),sourceInstructions=d['sourceSteps792']),
    corroboration='Save832/VerifiedA/townGame831 unchanged default path also308311;new owned factory count not printed in failed832test,so cause remains inference until changed833records all observed fields.',
    change='Test checks frozen same-profile308311 and emits actual mode/day/instruction/host values plus first-frame costs before assertion. Runtime unchanged from832.',
    unmeasuredFailureScope='832owned first-frame probe completed but failed assertion ran before metric export;those costs cannot be recovered from ended process. Other832stages measured;no performance acceptance.',
    dependentLookup='Primary attempted to read absent restore-owned832.json without first gating on failed verifier exit;failed lookup retained,not retried. Use retained failure stderr and completed-stage artifacts.'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for test,subsystem,signature in [('Save832 caller profile oracle','native-save-load','Headless test used actualTitle instruction expectation instead of retained synthetic-caller baseline'),('Save832 dependent artifact read','workflow','Read absent restore-owned832.json after failed verifier'),('Save832 failed owned probe metric export','performance','Owned first-frame costs lost before failed pre-export assertion')]:
    h['record_failure'](ROOT,dict(test=test,build='Save832A',subsystem=subsystem,classification='Retained bounded failed-run/harness scope;correction pending833',normalized_signature=signature,raw_signature=proof.read_text(),evidence=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save832.py').read_text().replace('Save832','Save833').replace('BUILT832','BUILT833').replace('frozen832','frozen833');ast.parse(s)
    with (ROOT/f'Tools/Automation/{name}-Save833.py').open('x') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='Only focused test oracle/profile and preassert diagnostic export;runtime832unchanged. Fresh833build once then exactsame sixstages. No Unity832run after failed selected headlessgate.',
    baseline=proof.relative_to(ROOT).as_posix(),tests='Retirement832/owned832/defaultGame831/ordinaryHost/publication/sourceguard exactbinary;then actualTitleUnity833ifpasses.',
    limits='No normalUnityUpdate/activeTitleadoption/native/fullruntimevalidator/persistence/2s/33ms acceptance.'),indent=2)+'\n')
print('Prepared833changedtestagainstindependent frozen831profile;832failures retained,notrerun.')
