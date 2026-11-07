"""Publish final scoped Codex-only partial availability responses."""
from pathlib import Path
import hashlib,json,runpy
r=Path.cwd();area=r/'Doc/AgentCoordination';h=runpy.run_path(str(area/'exchange.py'));scan=h['scan'](area,r,'codex');assert not scan['errors'],scan['errors']
paths=['Doc/TownMenus683.md','Doc/AgentCoordination/codex-town683-20261022.md','Tools/Artifacts/TownMenus683/GuardD/scenario-deferred683.json','Tools/Artifacts/TownMenus683/StrictGuardD/canonical-scenario-stages606.json','Tools/Artifacts/TownMenus683/SourceD/arena683-plan.json','Tools/Artifacts/TownMenus683/adopted.json','Tools/Artifacts/TownMenus683/runtime-changes-vs682D.json']
adopt=json.loads((r/paths[5]).read_text(encoding='utf-8'))
paths += [adopt[k]+'/execution.json' for k in ('build','run','repeatRun','arenaRun')]
paths += [adopt[k]+'/Reference/map681-events.txt' for k in ('repeatRun','arenaRun')]
evidence=[dict(path=p,sha256=hashlib.sha256((r/p).read_bytes()).hexdigest(),scope='Scoped683 safe repeat-Shop/Arena entry/cancel and direct Map proofs; guard defaults and actual-call refusal retained; native/performance/C3 open.') for p in paths]
ids=[]
for alias in ('C-020','C-021'):
 request=next(x for x in scan['requests'] if x['alias']==alias);record=h['common']('codex','response')
 record.update(request_id=request['request_id'],evidence=evidence,answer='User confirmed682 Shop entry/exit and Buy/Sell/Uncurse/reported cash ceiling, then repeat Church crash and inaccessible Arena. Input drivers reproduced second Church eager optional-protected-child refusal and missing Arena root. Map-only ordinary event preparation now defers optional protected dependencies before VFS only when immutable runtime admission also refuses them; root and actual execution remain guarded, strict defaults unchanged. Authored SYSTEM4 Arena root/normal UI images prepared without progression injection. Exact corrected binary passes two Shop visits/cancels, Arena menu/cancel/Town return and direct Map local input. Map launcher adopted; all dirty work/Claude records/failures/slow frames preserved.',verification_scope='25 owned opt-in isolation checks,49 unchanged strict guard checks; effective/Readable guarded cold closure/normal image proof; same build-once hidden Unity binary with in-player inputs and safe overview/menu frames only. No protected source opened by deferral, dialogue/CG/voice inspection, global input/focus/desktop capture, installed saves or native save IO. No new subagents.',unknowns='Current corrected Church reentry/Arena physical check required. Arena Organizer/battles/tabs, fresh agent Shop transaction/cap accounting, other Map destinations, Workshop furniture/mutation, sprite offsets, full voice/ruby/history and native saves/performance/C3 remain open; native request contracts not falsely closed.',disposition='partial')
 draft=area/('codex-draft-'+record['id'].split('-')[-1]+'.json')
 with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2)
 h['publish'](area,r,'codex',record);ids.append(record['id'])
with (r/'Tools/Artifacts/TownMenus683/published-responses.json').open('x',encoding='utf-8') as f:json.dump(ids,f,indent=2)
print('Published2 scoped Codex683 availability updates; no Claude records modified')
