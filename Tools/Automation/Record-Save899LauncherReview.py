"""Retain the corrected existing-launcher pin review; no user process launch."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save899/launcher-pin-review-A.json'
d=json.loads(p.read_text(encoding='utf-8'));old=ROOT/'Tools/Automation/Launch-OriginalSaveProfiles.py'
assert hashlib.sha256(old.read_bytes()).hexdigest()==d['expected875HelperSha256']
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='899existing launcher helper pin review',build='current875userlaunchers',subsystem='workflow',classification='Prelaunch helper compatibility correction',normalized_signature='Extending shared helper invalidates immutable875launcherpin',raw_signature=p.read_text(encoding='utf-8'),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
proof=ROOT/'Tools/Artifacts/Save899/launcher-pin-correction-A.json'
with proof.open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_EXISTING875_HELPER_PIN_RESTORED',sha256=d['expected875HelperSha256'],newHelper='Tools/Automation/Launch-OriginalSaveProfiles899.py',scope='Only own small extension reversed from oldhelper;new helper preserved separately. ExistingWorkshop875check-only passed,no userplayer launched. No newstorymanifest/launcher adopted yet.'),f,indent=2)
print('Recorded launcher pin correction;current875commands remain intact.')
