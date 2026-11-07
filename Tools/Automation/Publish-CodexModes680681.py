"""New Codex-only availability response; all supporting notes must be final."""
from pathlib import Path
import hashlib,json,runpy
r=Path.cwd();area=r/'Doc/AgentCoordination';h=runpy.run_path(str(area/'exchange.py'))
scan=h['scan'](area,r,'codex');assert not scan['errors'],scan['errors']
paths=['Doc/VisualNovelMode680.md','Doc/MapMode681.md','Doc/AgentCoordination/codex-modes680681-20261022.md','Tools/Artifacts/VisualNovel680/context-usage.json','Tools/Artifacts/Frontend576/CodexVisualNovel680B/execution.json','Tools/Artifacts/Frontend576/CodexVisualNovel680PlayerB/execution.json','Tools/Artifacts/Frontend576/CodexVisualNovel680StateReadB/execution.json','Tools/Artifacts/MapMode680/SourceE/contract.json','Tools/Artifacts/MapMode680/SourceE/map681-plan.json']
adoption=r/'Tools/Artifacts/MapMode681/adopted.json'
paths+=['Tools/Artifacts/MapMode680/SourceJ/map681-save-refusal.json','Tools/Artifacts/MapMode681/runtime-changes-vs679L.json','Tools/Artifacts/MapMode681/context-usage.json']
if adoption.is_file():paths+=['Tools/Artifacts/MapMode681/adopted.json']
evidence=[dict(path=p,sha256=hashlib.sha256((r/p).read_bytes()).hexdigest(),scope='Scoped680 Backlog/native record correction and681 source/player evidence; see notes for proof limits, failed attempts, current user test and remaining gates.') for p in paths]
published=[]
for alias in ('C-020','C-021'):
 request=next(x for x in scan['requests'] if x['alias']==alias);record=h['common']('codex','response')
 record.update(request_id=request['request_id'],evidence=evidence,answer='Continued implementation in place. User confirmed679 controls except missing original text after Backlog close; reproduced680A, corrected canonical native20A/450480 record redraw. Exact680B tour and independent106266-field initial Workshop reconstruction PASS; both Workshop launchers adopted680B. Continued bounded Map Mode audit and opted-in authored Town World/ALLMAP preparation; exact result and remaining frontier in MapMode681/return addendum. Dirty work and Claude records preserved.',verification_scope='Build-once exact Unity development players, opaque input/control/state records and source-derived Map Mode proof, with all failure and slow-frame evidence retained. Fresh explicit observed Luna/Medium read-only audits, minimal context and available input/cache counters recorded. No original execution, installed-save access, scene text/CG/voice inspection or shipping save/load.',unknowns='Current mandatory physical Backlog correction check and any newly verified Map Mode local control check; full Map Mode/progression, Workshop furniture/mutation and arbitrary progress states, sprite offsets, full voice/ruby/history profiles, native persistence/performance/C3 and unresolved native request contracts remain open. See final milestone notes for exact current map result.',disposition='partial')
 draft=area/('codex-draft-'+record['id'].split('-')[-1]+'.json')
 with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2)
 h['publish'](area,r,'codex',record);published.append(record['id'])
with (r/'Tools/Artifacts/VisualNovel680/published-responses.json').open('x',encoding='utf-8') as f:json.dump(published,f,indent=2)
print('Published2 new Codex680/681 partial availability responses; original Claude records unchanged')
