"""Retain a narrowly selected build/test batch; no player or native collection."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
s=(ROOT/'Tools/Automation/Run-Save768B.py').read_text()
s=s.replace('Save768/HeadlessB','Save770/HeadlessA').replace('frozen768HeadlessB','frozen770HeadlessA')
s=s.replace('Save768 canonical shared text component batch','Save770 raw Data-clock component batch')
old="[('sharedText768','--native-shared-text768'),('workshop677','--workshop677-text'),('startup767','--native-shared-startup767'),('shared762','--native-shared762'),('boundary737','--native-boundary737'),('preparation733','--native-load-preparation733'),('owners764','--native-owners764'),('guard','--canonical-guard567')]"
assert old in s;s=s.replace(old,"[('raw770','--raw-data-clock770'),('clock558','--live-clock558'),('guard','--canonical-guard567')]")
s=s.replace('768canonicalsharedtextvocabulary/glyphplanninginputs;767fresh canonical shared-map import; four immutable original/shared inputs admitted with effective S4IC, exact byte strings, source-selection/fresh/thread/one-shot/consumer proof. Affected737/733/762/764/guard regressions on same binary. No OS/GPU/Unity/profile-completeness/adoption/writer/gameplay/performance acceptance. Primary integration and test ownership; bounded Luna source review retained separately.',
    '770opt-inrawData-clock/journal2/provenance/refusal,legacyjournal1byteidentity andmixednormalized/rawtime;actualownedWinMMsource/journalcomponent. Affectedclock558manager/timer/wait/callback/sleep/replayandnativeaudio/developmenttiming/guardregressionsonsamefrozenbinary. No Dataowner/restoration/resume/adoption/Unity/gameplay/performance acceptance. Prior unchanged shared-map tests reused by pinned768B rather than repeated.')
s=s.replace('PASS_SCOPED_SHARED_STARTUP','PASS_SCOPED_RAW_DATA_CLOCK770').replace('PASS768 frozen component binary','PASS770 frozen component binary')
s=s.replace('Fresh shared-map components and affected private-load/refusal regressions only;M09 integration remains open pending full caller/lifecycle and actual Unity proof.',
    'Opt-in rawclock and affected normal-clock/audio/development/guard components only;R15 Dataowner/privatecandidate/fullnativeepochresume/persistenceintegrationandactualUnityremainunfinished. Defaultpolicy1/nativebootstrapselectionunchanged.')
p=ROOT/'Tools/Automation/Run-Save770.py'
with p.open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'run-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(scope='Buildonce/freezeallaffectedsource;one newrawsuite plus clock558existingnormalclock/read-onlyBTLheader timer/wait/callback andguardregressions. Rawmodereusesexistingaudio/developmentclocktests;no duplicatehostjournalsuite. Existing768shared/import/regressions unchanged/dependencyreused,no broadUnity/playerproofclaimed.',runner=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),f,indent=2)
print('770narrowbatchprepared:raw/journal/audio/development+clock558+guard;onefrozenbuild.')
