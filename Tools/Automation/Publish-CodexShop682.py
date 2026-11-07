"""Publish new Codex-only partial availability updates with final pinned proof."""
from pathlib import Path
import hashlib,json,runpy
r=Path.cwd();area=r/'Doc/AgentCoordination';h=runpy.run_path(str(area/'exchange.py'));scan=h['scan'](area,r,'codex');assert not scan['errors'],scan['errors']
paths=['Doc/ShopMode682.md','Doc/AgentCoordination/codex-shop682-20261022.md','Tools/Artifacts/ShopMode682/SourceD/shop682-plan.json','Tools/Artifacts/ShopMode682/SourceD/run.json','Tools/Artifacts/ShopMode682/adopted.json','Tools/Artifacts/ShopMode682/runtime-changes-vs681E.json']
adopt=json.loads((r/paths[4]).read_text(encoding='utf-8'))
paths += [adopt['build']+'/execution.json',adopt['run']+'/execution.json',adopt['shopRun']+'/execution.json',adopt['shopRun']+'/Reference/map681-events.txt']
evidence=[dict(path=p,sha256=hashlib.sha256((r/p).read_bytes()).hexdigest(),scope='Scoped exact682 Church Shop correction and direct Map entry proof; native/performance/C3 and transaction acceptance remain open.') for p in paths]
ids=[]
for alias in ('C-020','C-021'):
 request=next(x for x in scan['requests'] if x['alias']==alias);record=h['common']('codex','response')
 record.update(request_id=request['request_id'],evidence=evidence,answer='User confirmed680 Backlog correction and681 Map Mode zoom/movement/Town entry; reported sole Church event stop before Shop. Input-only driver reproduced missing resource17480 after authored selector1300/BUNKI428C row1. Corrected explicit Map development Shop cold closure from actual SC1300 call and four authored normal UI image loads. Exact corrected binary passes direct Map local input and separate Church Shop entry/cancel/Town return; root Map launcher adopted. All failed attempts and measured slow frames retained; existing dirty work and Claude records preserved.',verification_scope='Headless guarded source/closure/image coverage plus exact build-once hidden Unity players, input snapshots and safe menu frames. No transactions, scene text/CG/voice inspection, installed-save access, global input/focus/desktop capture or native save IO. No new subagents; exclusive Luna<=Medium/fresh context gates remain unchanged.',unknowns='Corrected physical Shop entry/cancel confirmation is required. Transactions, remaining Map destinations, Workshop furniture/mutation/arbitrary-progress states, sprite offsets, full voice/ruby/history, native saves/performance/C3 and unresolved native request contracts remain open.',disposition='partial')
 draft=area/('codex-draft-'+record['id'].split('-')[-1]+'.json')
 with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2)
 h['publish'](area,r,'codex',record);ids.append(record['id'])
with (r/'Tools/Artifacts/ShopMode682/published-responses.json').open('x',encoding='utf-8') as f:json.dump(ids,f,indent=2)
print('Published2 scoped Codex682 availability updates; no Claude records modified')
