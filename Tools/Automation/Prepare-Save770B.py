"""Fresh frozen stage for the raw-only retirement correction; preserve770A."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
s=(ROOT/'Tools/Automation/Run-Save770.py').read_text().replace('Save770/HeadlessA','Save770/HeadlessB').replace('frozen770HeadlessA','frozen770HeadlessB')
p=ROOT/'Tools/Automation/Run-Save770B.py'
with p.open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'correction-review-B.json').open('x',encoding='utf-8') as f:json.dump(dict(scope='FreshB source changes only rawTimingHostfactory callback nowgate/retirement/readiness checked;newretired-hostrefusal testsretainjournal/rawsample/virtualclock andrefusefreshfactory. ExistingSample/Recordunchanged;Acomponentpasses/frozenexactsourceandprimaryreviewgapremainretained. Sameaffectedtestchainonnewexactbinary,notunchangedfailure retry. No nativeData/candidate/Unity/fullresumeacceptance.',runner=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),f,indent=2)
print('770Bprepared:raw-onlyretirementcorrection/regression;onefreshfrozenbinary.')
