"""Prepare fresh742 evidence and focused origin-reproduction stages."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742';OUT.mkdir(exist_ok=False)
def create(p,v):
    with p.open('x',encoding='utf-8') as f:json.dump(v,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==35
create(OUT/'checklist-before.json',d)
d.update(document_version=36,session='20261026-742',session_status='Native pre-load control audit and reproduction of stale managed D5origin;79 inherited outstanding;gates retained.')
d['requirements'].append(dict(id='A21',group='audio',state='unfinished',requirement='Recorded-clock D5 initialization must sample its own fresh native timer origin after operand evaluation and before timed-row sorting,once per wait;previous host-pass time must not shorten the pre-load control wait or replay.',target_level='integration',stages=dict(implementation='742stale host-pass origin identified from native425FC0→44C8F0versus managedTryWaitTimedBranch;reproduction pending',component='pending stale-host/same-wait/wrap/empty-list/journal and timing regressions',integration='pending exact Unity Title-load prelude proof',gameplay='not accepted;this narrow origin gate is separate from A16/A18/R03/full resumed gameplay'),evidence=['Doc/NativeLoadClock742.md'],introduced_session='20261026-742',revealed_by=['A18','R03','V08'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
s=(ROOT/'Tools/Automation/Run-PreparedSound740.py').read_text().replace("ROOT/'Tools/Artifacts/Save740'","ROOT/'Tools/Artifacts/Save742'")
start=s.index('    for name,mode in [');end=s.index(']:',start)+2
s=s[:start]+"    for name,mode in [('origin742','--timed-origin742'),('timed553','--timed-manager553'),('timingRegression','--timed-manager553-regression'),('prepared740','--native-prepared-sound740'),('boundary737','--native-boundary737'),('guard','--canonical-guard567')]:"+s[end:]
s=s.replace('frozen740','frozen742').replace("raise ValueError('Unreviewed735stage')","raise ValueError('Unreviewed742stage')")
s=s.replace('Stored original gains on same private VM/SE/Sound graph, failed setup consumed, actual admitted prefix/B7 guard;boundary/preparation/726boot regressions. No native preservation, B7, full configuration or gameplay acceptance.','Fresh D5timer origin and existing timed wait/callback/journal/native clock plus prepared Sound/boundary/guard regressions. B7/full load/adoption/gameplay remain blocked.')
with (ROOT/'Tools/Automation/Run-TimedOrigin742.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared742baseline and fresh-stage runner;no build or native process.')
