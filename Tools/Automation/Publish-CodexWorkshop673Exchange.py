from pathlib import Path
import json,hashlib,runpy
root=Path.cwd();area=root/'Doc/AgentCoordination';h=runpy.run_path(str(area/'exchange.py'))
scan=json.loads((root/'Tools/Artifacts/Workshop673/exchange-scan.json').read_text(encoding='utf-8-sig'));assert not scan['errors']
reviewed=[]
for r in sorted(scan['requests'],key=lambda x:x['alias']):
 if r['alias'] in ('C-015','C-017','C-020','C-021'):continue
 if r['state'] not in ('open','needs-followup','open-corrected','awaiting-acceptance'):continue
 current=[json.loads((area/'responses'/(i+'.json')).read_text()) for i in r['responses'] if i not in r['withdrawn']]
 assert current,r['alias'];latest=max(current,key=lambda x:x['created_utc']);reviewed.append((r,latest))
note=area/'codex-request-review-20261021.md'
with note.open('x',encoding='utf-8',newline='\r\n') as f:
 f.write('# Codex availability dependency review — 2026-10-21\n\nExplicit user request: publish follow-ups to outstanding Claude requests during C-021 implementation takeover. New evidence is Workshop673 reachable-transition integration, not new native opcode evidence. Existing native completion gaps remain open; partial answers cannot honestly become resolved or requester-closed records. Claude ownership never transfers. C-015/C-017 are already accepted, so no duplicates are published for them.\n\nInitial scanner: zero errors,30 stale evidence pins. Historical stale records remain unchanged; the new records pin this review and immutable prior responses plus exact new integration evidence. Their scope does not adopt stale native evidence.\n\n')
 for r,last in reviewed:f.write('## '+r['alias']+'\n\nPrior active response: `'+last['id']+'`. Remaining contract carried forward verbatim from that response (no new native claim):\n\n'+last['unknowns']+'\n\n')
 f.write('## Implementation ordering\n\n673C verifies Field Mode victory→town on the canonical graph, with source image closure and same-frame town publication. It does not prove STUDIO, arbitrary saves, complete native ABI/timing or any missing native producer. First major Workshop Mode entry requires current user confirmation. Home/STUDIO preparation and development-state candidate verification follow; Map Mode, then Visual Novel Mode. Performance hard gate remains open (FB-038), despite functional town entry.\n')
def pin(path,scope):
 p=root/path;return dict(path=path,sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
common=[pin(note.relative_to(root).as_posix(),'Current handoff dependency reconciliation; exact remaining native contracts, no new native proof.'),pin('Doc/WorkshopMode673.md','Bounded audit, functional transition and explicit remaining gates.'),pin('Tools/Artifacts/Frontend576/CodexWorkshop673PlayerC/execution.json','Exact final673C player integration; functional pass only, not native/performance acceptance.')]
published=[]
for r,last in reviewed:
 rec=h['common']('codex','response');rec.update(request_id=r['request_id'],evidence=common+[pin('Doc/AgentCoordination/responses/'+last['id']+'.json','Immutable prior active response; its stated unknowns carried forward, no acceptance of stale dependencies.')],answer='Availability takeover review for '+r['alias']+': the current canonical development route now reaches town after an authored Field Mode victory (673C). This supplies a concrete implementation reachability update and does not close this native contract. The missing native producer/ownership/ABI/timing boundaries remain exactly as listed in the prior active response and the pinned request review. No requester-owned closure or native acceptance is inferred.',verification_scope='Read-only exchange/source dependency reconciliation plus separately pinned exact673C integration. No new native execution, protected content or native opcode proof.',unknowns=last['unknowns'],disposition='partial')
 draft=area/('codex-draft-'+rec['id'].split('-')[-1]+'.json')
 with draft.open('x',encoding='utf-8') as f:json.dump(rec,f,indent=2)
 h['publish'](area,root,'codex',rec);published.append(rec['id'])
for alias in ('C-020','C-021'):
 r=next(x for x in scan['requests'] if x['alias']==alias);rec=h['common']('codex','response')
 rec.update(request_id=r['request_id'],evidence=common+[pin('Doc/AgentCoordination/codex-return-20261021.md','Changed files, verification, recorded failures and remaining work for Claude return.'),pin('Tools/Artifacts/Frontend576/CodexWorkshop673C/execution.json','Fresh successful build and exact binary identity.'),pin('Tools/Artifacts/Workshop673/performance-summary.json','Retained performance failure; no hard-gate acceptance.')],answer='Implementation takeover continued in place with dirty work preserved. Completed the bounded Workshop Mode/native save audit and an opt-in authored Field Mode victory→town transition. Exact673C Unity player and13 headless/39 layer checks pass; separate persistent user launcher admission passes. Return note published. Current stop is mandatory first major-system town entry/hover confirmation. This is partial implementation handoff completion; no full C3/native/performance/save closure.',verification_scope='Exact Unity6000.5.8f1 build673C, playerC82.62s, two mission visits, ordinary victory→TOWN G0=3, game-owned frame hash and local-input handoff; same frame hash inspected once on673B. No native save adoption or STUDIO proof.',unknowns='Mandatory user town entry confirmation; Home/STUDIO first interactive boundary; development-only state reconstruction verified before session replacement; missing gameplay owners; Map Mode then Visual Novel Mode; native request contracts in the review; Field Mode performance FB-037/038. Shipping save/load disabled. Mixed673C route still has54 retained frames>=33ms.',disposition='partial')
 draft=area/('codex-draft-'+rec['id'].split('-')[-1]+'.json')
 with draft.open('x',encoding='utf-8') as f:json.dump(rec,f,indent=2)
 h['publish'](area,root,'codex',rec);published.append(rec['id'])
(root/'Tools/Artifacts/Workshop673/published-responses.json').write_text(json.dumps(published,indent=2))
print('Published '+str(len(published))+' Codex partial follow-ups; Claude records untouched; no false native closure.')
