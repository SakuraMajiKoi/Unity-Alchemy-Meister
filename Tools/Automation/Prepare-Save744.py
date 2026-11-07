"""Version the retained ledger and derive fresh pre/post D5input stages."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save744';OUT.mkdir(exist_ok=False)
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==39
with (OUT/'checklist-before.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
d.update(document_version=40,session='20261026-744',session_status='Native D5initial input flush omission reproduction and correction;79inherited outstanding;B7/adoption guards retained.')
d['requirements'].append(dict(id='I06',group='input',state='unfinished',requirement='Native-input D5initialization consumes pending keyboard/mouse/controller/skip edges,queries raw mouse held state,arms one-event suppression when held,and clears pending mask before operand evaluation/timer restart;once per wait,not every managed reentry.',target_level='integration',stages=dict(implementation='ExistingFlushNativeInputowner is available but missing fromTryWaitTimedBranch;native425FFB/426011/42602Adirect evidence',component='pre-fix reproduction pending',integration='fresh exactUnity TitleLoadprelude proof pending',gameplay='not accepted;full timed-manager cancel/input/preservation/gameplay gates separate'),evidence=['Doc/NativeTimedInput744.md'],introduced_session='20261026-744',revealed_by=['A18','I01','V08'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
s=(ROOT/'Tools/Automation/Run-TimedOrigin742.py').read_text(encoding='utf-8').replace('Save742','Save744').replace('742stage','744stage').replace('frozen742','frozen744')
s=s.replace("[('origin742'", "[('input744','--timed-input744'),('origin742'")
s=s.replace('Fresh D5timer origin and existing timed wait/callback/journal/native clock plus prepared Sound/boundary/guard regressions. B7/full load/adoption/gameplay remain blocked.','D5initial input flush/suppression/ordering;742origin/553timed/journal/callback plus preparedSound/boundary/guard regressions. B7/full load/adoption/gameplay remain blocked.')
with (ROOT/'Tools/Automation/Run-TimedInput744.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared744baseline and exclusive HeadlessA/B runner;no build or native process.')
