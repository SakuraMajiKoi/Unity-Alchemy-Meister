"""Counts independent of whether discovery precedes first publication."""
from pathlib import Path
import runpy,copy,json
ROOT=Path(__file__).resolve().parents[2]
api=runpy.run_path(str(ROOT/'Tools/Automation/Update-SaveLoadChecklist.py'))
rows=[dict(id='old-open',state='unfinished',introduced_session='old'),dict(id='old-done',state='done',introduced_session='old'),dict(id='new-open',state='unfinished',introduced_session='current')]
d=dict(session='current',requirements=rows);h=[dict(snapshot=copy.deepcopy(d))]
c=api['counts'](d,h);assert (c['session_start_outstanding'],c['outstanding'],c['new'],c['newly_done'])==(1,2,1,0)
d['requirements'][2]['state']='done';c=api['counts'](d,h)
assert (c['session_start_outstanding'],c['outstanding'],c['new'],c['newly_done'])==(1,1,1,1)
d['requirements'][0]['state']='done';c=api['counts'](d,h)
assert (c['session_start_outstanding'],c['outstanding'],c['new'],c['newly_done'])==(1,0,1,2)
OUT=ROOT/'Tools/Artifacts/Save736/ChecklistMetricsA';OUT.mkdir(exist_ok=False)
with (OUT/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS',checks=3,scope='Known-start count excludes current-session discoveries even when first snapshot already includes them;new and completion counts independent. Prior history not rewritten.'),f,indent=2)
print('PASS3checklist metric cases')
